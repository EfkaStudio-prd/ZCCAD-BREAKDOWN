/*
 * gcode.js — clean-room LitCAD-dialect toolpath + G-code generator.
 *
 * Behaviour replicated from proven template G-code / INI pairs
 * (samples/template-gcode/) and docs/03-gcode-engine.md:
 *  - E/mm = bead^3 / (2.4010421189752496 * filamentD^3)
 *  - header/footer with 85 mm toolchange retract/prime, park X750 Y750
 *  - layer count: z = layerH, 2*layerH, ... while z < height + layerH
 *    (15 mm -> 51 layers @0.3; 25 mm -> 84 layers)
 *  - preside frame loops, anti-curl loop, wall passes, pangkon (footstep)
 *    lip passes every 0.6 mm, 3 mm retract at layer ends, E+8 prime blob
 * Simplifications vs LitCAD (documented in docs/13-litcad-studio.md):
 *  travel ritual is shortened; preside follows the union outline offset
 *  (LitCAD's exact frame generator is only partially mapped).
 *
 * Works in browser (window.LitGcode) and Node (module.exports).
 */
(function (global) {
  "use strict";

  var G = (typeof module !== "undefined" && module.exports)
    ? require("./geometry.js") : global.LitGeom;
  if (!G) throw new Error("LitGeom (geometry.js) not loaded");

  var E_CONST = 2.4010421189752496;
  var LIP_SPACING = 0.6; // dbGlueOffsetXY in proven INIs

  function defaultParams() {
    return {
      height: 25, layerH: 0.3, bead: 1.2, passes: 3, passOffset: 0.9,
      compensate: 0, slope: 0, reverse: false,
      preside: { on: true, offset: 15, count: 2 },
      curl: { on: true, width: 3 },
      footstep: { on: true, posLow: 8, posHigh: 22, thickness: 0.9, extension: 2.4, feed: 1800 },
      bottomFill: { on: false, distance: 8, height: 1.2, feed: 1260 },
      temp: 220, work: 3000, first: 1260, travel: 18000,
      retract: 85, filamentD: 1.75
    };
  }

  var PRESETS = {
    frame25: defaultParams(),
    fix15: (function () {
      var p = defaultParams();
      p.height = 15; p.passes = 1; p.passOffset = 0.8;
      p.footstep = { on: true, posLow: 2, posHigh: 12.5, thickness: 0.3, extension: 1.2, feed: 2400 };
      p.travel = 12000;
      return p;
    })()
  };

  function cloneParams(p) { return JSON.parse(JSON.stringify(p)); }

  function ePerMm(P) {
    return Math.pow(P.bead, 3) / (E_CONST * Math.pow(P.filamentD, 3));
  }

  function layerZs(P) {
    var zs = [];
    for (var i = 1; ; i++) {
      var z = i * P.layerH;
      if (z > P.height + P.layerH + 1e-9) break;
      zs.push(Math.round(z * 1000) / 1000);
    }
    return zs;
  }

  function isLipLayer(z, P) {
    if (!P.footstep || !P.footstep.on) return false;
    var zb = z - P.layerH;
    var poss = [P.footstep.posLow, P.footstep.posHigh];
    for (var i = 0; i < poss.length; i++) {
      var pos = poss[i];
      if (zb >= pos - 1e-9 && zb < pos + P.footstep.thickness - 1e-9) return true;
    }
    return false;
  }

  /* Wall-pass centreline offsets (mm from contour; +outward, -inward). */
  function passCenters(z, P, layerIndex) {
    var base = (P.compensate || 0) - (P.slope || 0) * (P.height ? z / P.height : 0);
    var dir = P.reverse ? 1 : -1;
    var feed = layerIndex === 0 ? P.first : P.work;
    var out = [];
    var span = (P.passes - 1) * P.passOffset;
    var k;
    for (k = 0; k < P.passes; k++) {
      out.push({ offset: base + dir * k * P.passOffset, feed: feed, feature: "wall" });
    }
    if (isLipLayer(z, P)) {
      // Lip passes continue from the innermost body pass toward the
      // letter cavity (negative offset direction) every 0.6 mm, until
      // the lip band edge reaches span + bead/2 + extension.
      var limit = span + P.footstep.extension + P.bead / 2;
      for (var j = 1; ; j++) {
        var rel = span + LIP_SPACING * j;
        if (rel > limit + 1e-9) break;
        out.push({ offset: base - rel, feed: P.footstep.feed, feature: "lip" });
      }
    }
    return out;
  }

  function ringsOf(polys) {
    var rings = [];
    polys.forEach(function (poly) {
      rings.push(poly.outer);
      poly.holes.forEach(function (h) { rings.push(h); });
    });
    return rings;
  }

  function fillGridLoops(polys, P, z, feed) {
    // cavity = polys inset past the inner wall edge (toward interior)
    var span = (P.passes - 1) * P.passOffset;
    var inset = span + P.bead / 2;
    var cavity = G.offsetPolys(polys, -inset + (P.compensate || 0) - (P.slope || 0) * (P.height ? z / P.height : 0));
    var loops = [];
    [0, 1].forEach(function (axis) {
      var bb = G.bboxOfPolys(cavity);
      if (!isFinite(bb.minX)) return;
      var lo = axis === 0 ? bb.minY : bb.minX;
      var hi = axis === 0 ? bb.maxY : bb.maxX;
      var spans = [];
      for (var c = Math.ceil(lo / P.bottomFill.distance) * P.bottomFill.distance; c <= hi + 1e-9; c += P.bottomFill.distance) {
        // intersect scanline with cavity rings (even-odd)
        var xs = [];
        cavity.forEach(function (poly) {
          [poly.outer].concat(poly.holes).forEach(function (ring) {
            for (var i = 0; i < ring.length; i++) {
              var p = ring[i], q = ring[(i + 1) % ring.length];
              var pc = axis === 0 ? p[1] : p[0], qc = axis === 0 ? q[1] : q[0];
              if ((pc <= c && qc > c) || (qc <= c && pc > c)) {
                var t = (c - pc) / (qc - pc);
                xs.push(axis === 0 ? p[0] + (q[0] - p[0]) * t : p[1] + (q[1] - p[1]) * t);
              }
            }
          });
        });
        xs.sort(function (a, b) { return a - b; });
        for (var s = 0; s + 1 < xs.length; s += 2) {
          var pt1 = axis === 0 ? [xs[s], c] : [c, xs[s]];
          var pt2 = axis === 0 ? [xs[s + 1], c] : [c, xs[s + 1]];
          if (Math.hypot(pt2[0] - pt1[0], pt2[1] - pt1[1]) > 0.01) spans.push([pt1, pt2]);
        }
      }
      spans.forEach(function (sp) { loops.push({ feature: "fill", z: z, feed: feed, pts: sp }); });
    });
    return loops;
  }

  /* Build ordered loops: {feature, z, feed, pts} pts[0] ~ start point. */
  function buildLoops(polys, P) {
    var loops = [];
    var zs = layerZs(P);
    var span = (P.passes - 1) * P.passOffset;

    if (P.preside && P.preside.on && P.preside.count > 0) {
      for (var i = 0; i < P.preside.count; i++) {
        var off = (P.preside.offset - span) - i * P.bead + (P.compensate || 0);
        var frame = G.offsetPolys(polys, off);
        G.outerRings(frame).forEach(function (ring) {
          loops.push({ feature: "preside", z: P.layerH, feed: P.first, pts: ring, layerEnd: false });
        });
      }
    }
    if (P.curl && P.curl.on) {
      var curlPolys = G.offsetPolys(polys, P.curl.width + (P.compensate || 0));
      ringsOf(curlPolys).forEach(function (ring) {
        loops.push({ feature: "curl", z: P.layerH, feed: P.first, pts: ring, layerEnd: false });
      });
    }

    zs.forEach(function (z, li) {
      var layerLoops = [];
      if (P.bottomFill && P.bottomFill.on && z <= P.bottomFill.height + 1e-9) {
        layerLoops = layerLoops.concat(fillGridLoops(polys, P, z, P.bottomFill.feed));
      }
      passCenters(z, P, li).forEach(function (pc) {
        var offPolys = G.offsetPolys(polys, pc.offset);
        ringsOf(offPolys).forEach(function (ring) {
          layerLoops.push({ feature: pc.feature, z: z, feed: pc.feed, pts: ring, layerEnd: false });
        });
      });
      if (layerLoops.length) layerLoops[layerLoops.length - 1].layerEnd = true;
      loops = loops.concat(layerLoops);
    });
    return loops;
  }

  function fmtCoord(n) { return String(Math.round(n * 10000) / 10000); }
  function fmtE(n) { return String(Number(n.toPrecision(15))); }
  function fmtFeed(n) { return String(Math.round(n)); }

  function emitGcode(polys, P) {
    var loops = buildLoops(polys, P);
    var epm = ePerMm(P);
    var lines = [];
    var curE = 0, curZ = 0;
    var stats = { layers: layerZs(P).length, filamentMm: 0, estSeconds: 0, loops: loops.length };
    function L(s) { lines.push(s); }

    L(";This G_Code provided by DongGuan ZhenCai Lmt");
    L(";G code start");
    L("M104 S" + P.temp + " T0");
    L("M109 S" + P.temp + " T0");
    L("M104 S" + P.temp + " T1");
    L("M109 S" + P.temp + " T1");
    L("G21"); L("G90"); L("G82");
    L("G28");
    L("G1 Z15 F3000");
    L("G92 E0");
    L("T0");
    L("G1 E-" + P.retract + " F1200");
    L("G92 E0");
    L("T1");
    L("G1 E" + P.retract + " F1500");
    L("G92 E0");
    L("T1");
    L("G1 E-" + P.retract + " F1200");
    L("G92 E0");
    L("T0");
    L("G1 E" + P.retract + " F1500");
    L("G92 E0");
    L("T0");
    L("M117 Printing...");
    L("M106 S255");
    L(";extruder switch");
    L("G92 E0");
    L("G91");
    L("G0 X5 Y5 F" + fmtFeed(P.travel));
    L("G0 F" + fmtFeed(P.travel) + " Z0");
    L("G90");
    L("G1 F1200 E-" + (P.retract / 2));
    L("M104 S" + P.temp + " T0");
    L("T2");
    L("G92 E0");
    L("G90");
    if (P.preside && P.preside.on) L(";calculatePreSide start");

    var firstLoop = true;
    var lastStart = null;
    loops.forEach(function (loop) {
      var ring = G.cleanRing(loop.pts);
      if (ring.length < 2) return;
      var x0 = ring[0][0], y0 = ring[0][1];
      L(";start printf");
      if (firstLoop) {
        L("G0 F" + fmtFeed(P.travel / 2) + " X" + fmtCoord(x0 - 3) + " Y" + fmtCoord(y0 - 3));
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(loop.z + 0.1));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0 - 3) + " Y" + fmtCoord(y0 - 3));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0 - 3) + " Y" + fmtCoord(y0 - 3) + " Z" + fmtCoord(loop.z + 0.6));
        curE += 8; stats.filamentMm += 8;
        L("G1 F" + fmtFeed(loop.feed) + " E" + fmtE(curE));
        L("G1 F" + fmtFeed(loop.feed) + " Z" + fmtCoord(loop.z));
        curZ = loop.z;
        L("G1 F" + fmtFeed(loop.feed) + " X" + fmtCoord(x0) + " Y" + fmtCoord(y0));
        firstLoop = false;
      } else {
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(Math.max(curZ, loop.z) + 0.1));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0) + " Y" + fmtCoord(y0));
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(loop.z));
        curZ = loop.z;
      }
      var prev = [x0, y0];
      var seq = ring.slice(1).concat([ring[0]]);
      seq.forEach(function (pt, idx) {
        var d = Math.hypot(pt[0] - prev[0], pt[1] - prev[1]);
        if (d < 1e-9) return;
        curE += d * epm;
        stats.filamentMm += d * epm;
        stats.estSeconds += d / loop.feed * 60;
        var fb = idx === 0 ? " F" + fmtFeed(loop.feed) : "";
        L("G1" + fb + " X" + fmtCoord(pt[0]) + " Y" + fmtCoord(pt[1]) + " E" + fmtE(curE));
        prev = pt;
      });
      lastStart = [x0, y0];
      if (loop.layerEnd) {
        curE -= 3; stats.filamentMm -= 3;
        L("G1 F3600 E" + fmtE(curE));
      }
    });

    var zs = layerZs(P);
    var lastZ = zs.length ? zs[zs.length - 1] : P.layerH;
    if (lastStart) {
      L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(lastZ + 0.3));
      L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(lastZ + 0.3));
      L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(lastStart[0]) + " Y" + fmtCoord(lastStart[1]));
      L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(lastStart[0]) + " Y" + fmtCoord(lastStart[1]) + " Z" + fmtCoord(lastZ + 0.3));
    }
    L(";G code end");
    L("G91");
    L("G0 X5 Y5 F" + fmtFeed(P.travel));
    L("G0 F" + fmtFeed(P.travel) + " Z0");
    L("G90");
    L("G0 X750 Y750 F" + fmtFeed(P.travel));
    L("G92 E0");
    L("G91");
    L("G1 F1200 E-" + P.retract);
    L("M84");
    L("G90");
    L("M107");
    L("M104 S30 T0");
    L("M104 S30 T1");
    L("M106 S0");
    L(";End of Gcode");
    return { gcode: lines.join("\n") + "\n", stats: stats, loops: loops };
  }

  /* Fast perimeter-based estimate for live UI stats (no segment emission). */
  function estimate(polys, P) {
    var zs = layerZs(P);
    var epm = ePerMm(P);
    var perCache = {};
    function perAt(off) {
      var key = Math.round(off * 20) / 20; // quantize 0.05 mm
      if (perCache[key] === undefined) {
        perCache[key] = G.polysPerimeter(G.offsetPolys(polys, key));
      }
      return perCache[key];
    }
    var totalLen = 0, seconds = 0;
    function add(len, feed) { totalLen += len; seconds += len / feed * 60; }
    var span = (P.passes - 1) * P.passOffset;
    if (P.preside && P.preside.on) {
      for (var i = 0; i < P.preside.count; i++) {
        var off = (P.preside.offset - span) - i * P.bead + (P.compensate || 0);
        add(G.polysPerimeter(G.outerRings(G.offsetPolys(polys, off)).map(function (r) { return { outer: r, holes: [] }; })), P.first);
      }
    }
    if (P.curl && P.curl.on) {
      add(G.polysPerimeter(G.offsetPolys(polys, P.curl.width + (P.compensate || 0))), P.first);
    }
    zs.forEach(function (z, li) {
      passCenters(z, P, li).forEach(function (pc) { add(perAt(pc.offset), pc.feed); });
      if (P.bottomFill && P.bottomFill.on && z <= P.bottomFill.height + 1e-9) {
        add(perAt(-(span + P.bead / 2)) * 0 + fillApprox(polys, P, z), P.bottomFill.feed);
      }
    });
    return {
      layers: zs.length,
      totalLenMm: totalLen,
      filamentMm: totalLen * epm + 8,
      estSeconds: seconds,
      ePerMm: epm
    };
  }

  function fillApprox(polys, P, z) {
    var span = (P.passes - 1) * P.passOffset;
    var cavity = G.offsetPolys(polys, -1 * (span + P.bead / 2));
    var area = 0;
    cavity.forEach(function (poly) {
      area += Math.abs(G.signedArea(poly.outer));
      poly.holes.forEach(function (h) { area -= Math.abs(G.signedArea(h)); });
    });
    return 2 * Math.max(0, area) / Math.max(0.1, P.bottomFill.distance);
  }

  /* Sections object for the LitCAD INI (single source for emitINI and
     the ZCCAD bridge write-back).  Values are strings, insertion order
     preserved. */
  function sectionsFromParams(P, srcName) {
    var S = {};
    function sec(s) { S[s] = {}; }
    function kv(k, v) { S[cur][k] = String(v); }
    var cur = null;
    function SEC(s) { sec(s); cur = s; }
    function b(v) { return v ? "True" : "False"; }
    function n(v) { return String(Math.round(v * 1000) / 1000); }
    SEC("letterShell");
    kv("iSideLineSel", 0);
    kv("bPrintDir", b(P.reverse));
    kv("dbHeightShell", n(P.height));
    kv("dbWidthSide", n(P.slope || 0));
    kv("dbHeightTop", 0); kv("dbHeightLow", 0);
    kv("dbHeightLayer", n(P.layerH));
    kv("dbOffsetPreSide", n(P.preside.on ? P.preside.offset : 0));
    kv("iNumPreSide", P.preside.on ? P.preside.count : 0);
    kv("dbWidthKnife", 0.4);
    kv("dbThicknessOrigin", n(P.bead));
    kv("iThichnessType", 0);
    kv("dbThichnessCompensate", n(P.compensate || 0));
    kv("dbThicknessCompensate", n(P.compensate || 0));
    kv("iThichnessCount", P.passes);
    kv("dbHeightPin", 0); kv("dbWidthSidePin", 0);
    kv("dbThichnessHeight", 0);
    kv("dbThichnessOffset", n(P.passOffset));
    kv("sCurFileName", srcName || "");
    SEC("colorControl");
    kv("iLayerNum", 1); kv("dbLayerOffset", 0);
    kv("dbLayerHeight[0]", n(P.height));
    for (var i = 1; i < 7; i++) kv("dbLayerHeight[" + i + "]", i === 1 ? 10 : i === 2 || i === 3 ? 5 : 8);
    for (var j = 0; j < 7; j++) kv("iLayerGlueNo[" + j + "]", 3);
    kv("bNozzleUsed", "False"); kv("dbNozzleOffset", 1); kv("iNozzleCount", 1);
    kv("iSpeed", 2400); kv("dbGlueWidth", n(P.bead));
    SEC("footStep");
    var fs = P.footstep;
    kv("bUsed[0]", b(fs.on)); kv("bUsed[1]", b(fs.on));
    for (var q = 2; q < 7; q++) kv("bUsed[" + q + "]", "False");
    kv("dbPos[0]", n(fs.posLow)); kv("dbPos[1]", n(fs.posHigh));
    for (var r = 2; r < 7; r++) kv("dbPos[" + r + "]", r === 2 ? 22 : 55);
    for (var s2 = 0; s2 < 7; s2++) kv("dbHeight[" + s2 + "]", 0);
    kv("dbWidth[0]", n(fs.extension)); kv("dbWidth[1]", n(fs.extension)); kv("dbWidth[2]", n(fs.extension));
    for (var s3 = 3; s3 < 7; s3++) kv("dbWidth[" + s3 + "]", 1.2);
    kv("iSpeed", Math.round(fs.feed));
    kv("dbGlueOffsetXY", 0.6); kv("dbGlueWidth", n(P.bead));
    kv("dbGlueThickness", n(fs.thickness));
    SEC("preventCurl");
    kv("dbCurlWidth", n(P.curl.on ? P.curl.width : 0));
    kv("dbCurlPressureWidth", 0.2); kv("dbCurlGlueWidth", n(P.bead));
    kv("iSpeed", 1260); kv("dbCurlHeight", n(P.layerH));
    kv("bCurlUsedOut", b(P.curl.on)); kv("bCurlUsedIn", "False");
    kv("dbCurlLong", 8); kv("dbCurlGap", 3);
    SEC("surroundSide");
    kv("bUsedFlat", "False"); kv("bUsedSharp", "False"); kv("bOutside", "False");
    kv("dbHeight1", 0.9); kv("dbHeight2", 3); kv("dbWidth", 3);
    kv("dbWtop", 2); kv("dbWbottom", 2); kv("iSpeed", 2400);
    kv("dbOffsetFlat", 0.8); kv("dbOffsetSharp", 0.4); kv("dbGlueWidth", n(P.bead));
    kv("bUsedBoard", "False"); kv("dbBoardPosX", 300); kv("dbBoardPosY", 300); kv("dbBoardHeight", 5);
    SEC("bottomFill");
    kv("bUsed", b(P.bottomFill.on)); kv("bBottUsed", b(P.bottomFill.on)); kv("bGridUsed", "False");
    kv("dbHeight", n(P.bottomFill.height)); kv("dbDistance", n(P.bottomFill.distance));
    kv("iType", 1); kv("dbGlueWidth", n(P.bead)); kv("iSpeed", Math.round(P.bottomFill.feed));
    kv("iExtruder", 0); kv("dbInWidth", 0.8);
    kv("dbHeight2", 1.5); kv("dbDistance2", 8); kv("iType2", 1);
    kv("dbGlueWidth2", n(P.bead)); kv("iSpeed2", 3000); kv("iExtruder2", 0); kv("dbInWidth2", 0.8);
    SEC("panelFill");
    kv("bUsedFlower", "False"); kv("bUsedFill", "False"); kv("bLineSide", "True");
    kv("dbHeight", 0.2); kv("dbWidth", n(P.bead)); kv("dbThickBot", 0.6);
    kv("iSpeed", 2400); kv("dbGlueWidth", n(P.bead)); kv("iExtruder", 0);
    SEC("baseplateGet");
    kv("bUsed[0]", "False"); kv("bOutside[0]", "False"); kv("dbAlignment[0]", 0);
    kv("strCurPathBasplate[0]", "D:\\baseplate.dxf");
    kv("bUsed[1]", "False"); kv("bOutside[1]", "False"); kv("dbAlignment[1]", 0);
    kv("strCurPathBasplate[1]", "D:\\panel.dxf");
    SEC("connectWord");
    kv("bUsed", "False"); kv("bType", "False"); kv("dbWidth", 10); kv("dbHeight", 10);
    kv("dbHeightLow", 5); kv("dbOffsetSupport", 2.5); kv("dbRow", 0);
    SEC("printf3D_base");
    kv("strCurFilePath", "");
    kv("iSpeedWork", Math.round(P.work)); kv("iSpeedZ", 1200);
    kv("iSpeedGlueAhead", 3600); kv("iSpeedGlueBack", 3600);
    kv("iSpeedFirstLayer", Math.round(P.first));
    kv("dbDisClear", 8); kv("iSpeedIdle", Math.round(P.travel));
    kv("dbHeightIdle", 0.3); kv("dbHeightIdleSta", 0.3); kv("dbDisIdle", 1200);
    kv("dbEndPosGluePoint", 0);
    kv("iT0", Math.round(P.temp)); kv("iT1", Math.round(P.temp));
    kv("bHeadTear", "False"); kv("bNonPullback", "False"); kv("dbDisEarlyOff", 0);
    kv("iMachineSel", 1);
    SEC("gluePara");
    kv("dbStuffWidth", n(P.filamentD)); kv("dbDisGlueBack", 3);
    for (var t = 0; t < 3; t++) {
      kv("dbCompensateNear[" + t + "]", 0.1);
      kv("dbCompensateFar[" + t + "]", 0.1);
      kv("dbCompensateDis[" + t + "]", 30);
    }
    kv("iSpeedColorSwitch", 1200); kv("iSpeedColorBack", 1200);
    kv("dbDisColorBack", n(P.retract)); kv("dbCompensateColor", 5); kv("dbPointGap", 0);
    return S;
  }

  /* LitCAD-compatible INI (GcodePara.ini shape) with current parameters. */
  function emitINI(P, srcName) {
    var S = sectionsFromParams(P, srcName);
    var L = [];
    Object.keys(S).forEach(function (s) {
      L.push("[" + s + "]");
      Object.keys(S[s]).forEach(function (k) { L.push(k + "=" + S[s][k]); });
    });
    return L.join("\r\n") + "\r\n";
  }

  /* Inverse of sectionsFromParams: build P from parsed INI sections
     (missing keys keep defaults; values clamped to sane ranges). */
  function paramsFromINI(sections) {
    var P = defaultParams();
    function get(sec, key) {
      var o = sections && sections[sec];
      if (!o) return undefined;
      if (o[key] !== undefined) return o[key];
      var lk = key.toLowerCase();
      for (var k in o) if (k.toLowerCase() === lk) return o[k];
      return undefined;
    }
    function num(sec, key, fallback) {
      var v = get(sec, key);
      var x = v === undefined ? NaN : parseFloat(v);
      return isNaN(x) ? fallback : x;
    }
    function bool(sec, key, fallback) {
      var v = get(sec, key);
      if (v === undefined) return fallback;
      return /true/i.test(String(v));
    }
    function clamp(v, lo, hi) { return Math.min(hi, Math.max(lo, v)); }
    P.reverse = bool("letterShell", "bPrintDir", P.reverse);
    P.height = clamp(num("letterShell", "dbHeightShell", P.height), 1, 200);
    P.slope = clamp(num("letterShell", "dbWidthSide", P.slope), 0, 20);
    P.layerH = clamp(num("letterShell", "dbHeightLayer", P.layerH), 0.05, 2);
    P.preside.count = clamp(Math.round(num("letterShell", "iNumPreSide", P.preside.count)), 0, 10);
    P.preside.on = P.preside.count > 0;
    P.preside.offset = clamp(num("letterShell", "dbOffsetPreSide", P.preside.offset), 0, 100);
    P.bead = clamp(num("letterShell", "dbThicknessOrigin", P.bead), 0.1, 5);
    var compRaw = get("letterShell", "dbThicknessCompensate");
    if (compRaw === undefined) compRaw = get("letterShell", "dbThichnessCompensate");
    var comp = compRaw === undefined ? NaN : parseFloat(compRaw);
    P.compensate = clamp(isNaN(comp) ? P.compensate : comp, -5, 5);
    P.passes = clamp(Math.round(num("letterShell", "iThichnessCount", P.passes)), 1, 20);
    P.passOffset = clamp(num("letterShell", "dbThichnessOffset", P.passOffset), 0.05, 5);
    P.footstep.on = bool("footStep", "bUsed[0]", P.footstep.on);
    P.footstep.posLow = clamp(num("footStep", "dbPos[0]", P.footstep.posLow), 0, 500);
    P.footstep.posHigh = clamp(num("footStep", "dbPos[1]", P.footstep.posHigh), 0, 500);
    P.footstep.thickness = clamp(num("footStep", "dbGlueThickness", P.footstep.thickness), 0.05, 10);
    P.footstep.extension = clamp(num("footStep", "dbWidth[0]", P.footstep.extension), 0, 20);
    P.footstep.feed = clamp(num("footStep", "iSpeed", P.footstep.feed), 60, 12000);
    P.curl.on = bool("preventCurl", "bCurlUsedOut", P.curl.on);
    P.curl.width = clamp(num("preventCurl", "dbCurlWidth", P.curl.width), 0, 30);
    P.bottomFill.on = bool("bottomFill", "bUsed", P.bottomFill.on);
    P.bottomFill.distance = clamp(num("bottomFill", "dbDistance", P.bottomFill.distance), 0.5, 100);
    P.bottomFill.height = clamp(num("bottomFill", "dbHeight", P.bottomFill.height), 0.05, 20);
    P.bottomFill.feed = clamp(num("bottomFill", "iSpeed", P.bottomFill.feed), 60, 12000);
    P.work = clamp(num("printf3D_base", "iSpeedWork", P.work), 60, 12000);
    P.first = clamp(num("printf3D_base", "iSpeedFirstLayer", P.first), 60, 12000);
    P.travel = clamp(num("printf3D_base", "iSpeedIdle", P.travel), 60, 30000);
    P.temp = clamp(Math.round(num("printf3D_base", "iT0", P.temp)), 0, 350);
    P.retract = clamp(num("gluePara", "dbDisColorBack", P.retract), 0, 300);
    P.filamentD = clamp(num("gluePara", "dbStuffWidth", P.filamentD), 0.5, 4);
    return P;
  }

  var api = {
    E_CONST: E_CONST, LIP_SPACING: LIP_SPACING,
    defaultParams: defaultParams, PRESETS: PRESETS, cloneParams: cloneParams,
    ePerMm: ePerMm, layerZs: layerZs, isLipLayer: isLipLayer,
    passCenters: passCenters, buildLoops: buildLoops, fillGridLoops: fillGridLoops,
    emitGcode: emitGcode, estimate: estimate, emitINI: emitINI,
    sectionsFromParams: sectionsFromParams, paramsFromINI: paramsFromINI
  };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  global.LitGcode = api;
})(typeof window !== "undefined" ? window : globalThis);
