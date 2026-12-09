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
      compensate: 0, slope: 0, panelH: 0, bottomH: 0, reverse: false,
      sideType: 0,
      preside: { on: true, offset: 15, count: 2 },
      curl: { on: true, width: 3 },
      footstep: { on: true, posLow: 8, posHigh: 22, thickness: 0.9, extension: 2.4, feed: 1800 },
      bottomFill: { on: false, bottUsed: false, gridUsed: false, distance: 8, height: 1.2,
        feed: 1260, sideOffset: 0.8, angle: 45, bottDistance: 10, bottAngle: 45,
        height2: 1.5, distance2: 8, feed2: 3000 },
      panelFill: { on: false },
      surround: { flat: false, sharp: false, outside: false, height1: 0.9, height2: 3,
        width: 3, speed: 2400, offsetFlat: 0.8, offsetSharp: 0.4 },
      colorZones: null, colorCompensate: 5,
      glueComp: { near: [0.1, 0.1, 0.1], far: [0.1, 0.1, 0.1], dis: [30, 30, 30] },
      connect: { on: false },
      temp: 220, work: 3000, first: 1260, travel: 18000,
      retract: 85, filamentD: 1.75,
      style: {
        id: "hollow-back", face: "acrylic", facePos: "top", back: "hollow",
        floorH: 1.2, capH: 1.2, topLip: 0, topLipThick: 0.6, frameLip: false,
        ribs: 0, led: "none", ledDepth: 5, retro: false, flange: 2.4, flangeH: 1.2,
        curve: 0, incline: 0, wedge: 0, organic: 0,
        cutout: { on: false, spacing: 12, dia: 6 }, lightbox: false
      }
    };
  }

  /* Letter-style templates (LetraMaker gallery names kept in EN;
     desc in Indonesian).  applyStyle() merges a style definition onto
     the current parameters — user sliders for speeds/temps survive,
     construction features come from the style. */
  var STYLES = [
    { id: "printed-back", name: "Acrylic Face - Printed Back", desc: "Muka akrilik + alas cetak penuh",
      style: { face: "acrylic", facePos: "top", back: "printed", topLip: 3 } },
    { id: "hollow-back", name: "Acrylic Face - Hollow Back", desc: "Muka akrilik, belakang terbuka (preset teruji)",
      style: { face: "acrylic", facePos: "top", back: "hollow", topLip: 1.5 } },
    { id: "dual-support", name: "Acrylic Face - Dual Support", desc: "Dua rib penahan di dalam huruf",
      style: { face: "acrylic", facePos: "top", back: "hollow", ribs: 2 } },
    { id: "frame-fit", name: "Frame-Fit", desc: "Bibir frame luar memeluk tepi muka akrilik",
      style: { face: "acrylic", facePos: "top", back: "hollow", frameLip: true } },
    { id: "single-support", name: "Acrylic Face - Single Support", desc: "Satu rib penahan di tengah huruf",
      style: { face: "acrylic", facePos: "top", back: "hollow", ribs: 1 } },
    { id: "back-fit", name: "Acrylic Face - Back Fit", desc: "Panel akrilik dipasang dari belakang + alas cetak",
      style: { face: "acrylic", facePos: "back", back: "printed", topLip: 0 } },
    { id: "retro", name: "Retroiluminado (Halo Backlit)", desc: "Flange bawah + halo cahaya belakang",
      style: { face: "printed", facePos: "top", back: "hollow", retro: true, led: "single", ledDepth: 2 } },
    { id: "acrylic-fit", name: "Acrylic Face - Fit", desc: "Muka akrilik masuk ke rebatan bibir atas (dalam)",
      style: { face: "acrylic", facePos: "top", back: "hollow", topLip: 4.5 } },
    { id: "printed-face-fit", name: "Printed Face - Fit", desc: "Muka cetak penuh duduk di bibir dalam",
      style: { face: "printed", facePos: "top", back: "hollow", topLip: 2.4 } },
    { id: "double-led", name: "Double LED", desc: "Dua kanal LED di dalam huruf",
      style: { face: "acrylic", facePos: "top", back: "hollow", led: "double" } },
    { id: "curva", name: "Letra Curva", desc: "Huruf melengkung mengikuti busur",
      style: { face: "acrylic", facePos: "top", back: "hollow", curve: 600 } },
    { id: "inclinada", name: "Letra Inclinada", desc: "Huruf miring (geser puncak)",
      style: { face: "acrylic", facePos: "top", back: "hollow", incline: 10 } },
    { id: "parametric-cutout", name: "Parametric Cutout", desc: "Muka cetak dengan pola lubang parametrik",
      style: { face: "printed", facePos: "top", back: "hollow", cutout: { on: true, spacing: 12, dia: 6 } } },
    { id: "neon", name: "Neon LED 2a Geracao", desc: "Kanal neon di bibir dalam atas",
      style: { face: "acrylic", facePos: "top", back: "hollow", led: "neon", ledDepth: 3 } },
    { id: "organic", name: "Organic", desc: "Kontur halus membulat (haluskan sudut huruf)",
      style: { face: "acrylic", facePos: "top", back: "hollow", organic: 2 } },
    { id: "fundo-inclinado", name: "Fundo Inclinado", desc: "Dasar miring (wedge) + alas cetak",
      style: { face: "acrylic", facePos: "top", back: "printed", wedge: 0.12 } },
    { id: "lightbox-multicolor", name: "Lightbox Multicolorido", desc: "Box lampu bundar, muka bundar warna-warni",
      style: { face: "printed", facePos: "top", back: "printed", lightbox: true } },
    { id: "luminoso-avanco", name: "Luminoso de Avanco", desc: "Lightbox bundar dengan ring logo di muka",
      style: { face: "printed", facePos: "top", back: "printed", lightbox: true } }
  ];

  function styleById(id) {
    for (var i = 0; i < STYLES.length; i++) if (STYLES[i].id === id) return STYLES[i];
    return null;
  }

  /* SEMANTICS (owner rule): the base preset (frame25 / fix15 — more may
     come later) owns machine/shell parameters (height, passes, speeds,
     footstep...).  A style only sets construction features (face/back,
     ribs, LED, curve...).  Switching preset re-applies the current
     style on top, so preset and style compose in either order. */
  function applyStyle(P, id) {
    var st = styleById(id);
    var out = cloneParams(P);
    if (!st) return out;
    var base = defaultParams().style;
    out.style = JSON.parse(JSON.stringify(base));
    Object.keys(st.style || {}).forEach(function (k) {
      var v = st.style[k];
      if (v && typeof v === "object" && !Array.isArray(v) && out.style[k] && typeof out.style[k] === "object") {
        Object.keys(v).forEach(function (kk) { out.style[k][kk] = v[kk]; });
      } else {
        out.style[k] = v;
      }
    });
    out.style.id = id;
    return out;
  }

  /* Switch base preset while preserving the currently chosen style. */
  function applyPreset(P, presetId) {
    var base = PRESETS[presetId] ? cloneParams(PRESETS[presetId]) : cloneParams(P);
    var styleId = P && P.style && P.style.id;
    if (styleId && styleById(styleId)) return applyStyle(base, styleId);
    return base;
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

  /* Lip passes from the innermost body pass toward the cavity (-),
     every 0.6 mm, until the lip band edge reaches
     span + bead/2 + extension.  Used for footstep and top face-fit. */
  function lipPasses(base, span, extension, bead, feed, feature) {
    var out = [];
    var limit = span + extension + bead / 2;
    for (var j = 1; ; j++) {
      var rel = span + LIP_SPACING * j;
      if (rel > limit + 1e-9) break;
      out.push({ offset: base - rel, feed: feed, feature: feature });
    }
    return out;
  }

  function isTopLipLayer(layerIndex, layerCount, P) {
    var st = P.style;
    if (!st || !st.topLip || st.topLip <= 0 || !layerCount) return false;
    var n = Math.max(1, Math.round(st.topLipThick / P.layerH));
    return layerIndex >= layerCount - n;
  }

  /* Oblique (dbWidthSide) outward offset at height z — golden-capture
     E1 (2026-12-09): LitCAD expands the contour by the full oblique
     width at the bottom, tapering linearly to zero at
     z = height - panelH (dbHeightTop), held constant below bottomH
     (dbHeightLow).  Measured on CHEST: oblique=2 -> width +4.00mm at
     z=0.6 shrinking to +0.16mm at z=15.3; with panelH=3 the top band
     is exactly the unexpanded contour. */
  function slopeOffset(P, z) {
    var s = P.slope || 0;
    if (!s) return 0;
    var H = P.height || 0;
    var top = Math.max(0, P.panelH || 0);
    var bot = Math.max(0, Math.min(P.bottomH || 0, H));
    var taperH = Math.max(0.0001, H - top - bot);
    var t = (H - top - z) / taperH;
    if (t < 0) t = 0;
    if (t > 1) t = 1;
    return s * t;
  }

  /* Wall-pass centreline offsets (mm from contour; +outward, -inward).
     Reverse print (bPrintDir, golden E6): same offset set, printed
     innermost-first — LitCAD flips print order, not the geometry. */
  function passCenters(z, P, layerIndex, layerCount) {
    var base = (P.compensate || 0) + slopeOffset(P, z);
    var feed = layerIndex === 0 ? P.first : P.work;
    var out = [];
    var span = (P.passes - 1) * P.passOffset;
    var k;
    for (k = 0; k < P.passes; k++) {
      out.push({ offset: base - k * P.passOffset, feed: feed, feature: "wall" });
    }
    if (P.reverse) out.reverse();
    if (isLipLayer(z, P)) {
      out = out.concat(lipPasses(base, span, P.footstep.extension, P.bead, P.footstep.feed, "lip"));
    }
    if (isTopLipLayer(layerIndex, layerCount, P)) {
      out = out.concat(lipPasses(base, span, P.style.topLip, P.bead, feed, "toplip"));
    }
    if (P.style && P.style.frameLip && !P.reverse && layerCount &&
        layerIndex >= layerCount - Math.max(1, Math.round(0.6 / P.layerH))) {
      out.push({ offset: base + P.bead * 0.6, feed: feed, feature: "framelip" });
      out.push({ offset: base + P.bead * 1.2, feed: feed, feature: "framelip" });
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

  function cavityPolys(polys, P, z) {
    var span = (P.passes - 1) * P.passOffset;
    var inset = span + P.bead / 2;
    return G.offsetPolys(polys, -inset + (P.compensate || 0) + slopeOffset(P, z));
  }

  /* Cutout hole centres on a grid over the placed bbox. */
  function cutoutHoles(polys, P) {
    var st = P.style;
    if (!st || !st.cutout || !st.cutout.on) return [];
    var bb = G.bboxOfPolys(polys);
    if (!isFinite(bb.minX)) return [];
    var holes = [];
    var sp = Math.max(2, st.cutout.spacing);
    for (var x = bb.minX + sp / 2; x < bb.maxX; x += sp) {
      for (var y = bb.minY + sp / 2; y < bb.maxY; y += sp) {
        holes.push({ x: Math.round(x * 10) / 10, y: Math.round(y * 10) / 10, r: st.cutout.dia / 2 });
      }
    }
    return holes;
  }

  /* Scanline spans of a vertical line x=const through cavity rings. */
  function scanlineYs(cavity, x) {
    var ys = [];
    cavity.forEach(function (poly) {
      [poly.outer].concat(poly.holes).forEach(function (ring) {
        for (var i = 0; i < ring.length; i++) {
          var p = ring[i], q = ring[(i + 1) % ring.length];
          if ((p[0] <= x && q[0] > x) || (q[0] <= x && p[0] > x)) {
            var t = (x - p[0]) / (q[0] - p[0]);
            ys.push(p[1] + (q[1] - p[1]) * t);
          }
        }
      });
    });
    ys.sort(function (a, b) { return a - b; });
    var spans = [];
    for (var s = 0; s + 1 < ys.length; s += 2) spans.push([ys[s], ys[s + 1]]);
    return spans;
  }

  /* Internal support rib rectangles [[x0,y0,x1,y1],...] at height z. */
  function ribRects(polys, P, z) {
    var st = P.style;
    if (!st || !st.ribs) return [];
    var cavity = cavityPolys(polys, P, z);
    var bb = G.bboxOfPolys(cavity);
    if (!isFinite(bb.minX)) return [];
    var fracs = st.ribs === 1 ? [0.5] : [1 / 3, 2 / 3];
    var rects = [];
    fracs.forEach(function (f) {
      var x = bb.minX + (bb.maxX - bb.minX) * f;
      scanlineYs(cavity, x).forEach(function (sp) {
        var y1 = sp[0] + P.bead / 2, y2 = sp[1] - P.bead / 2;
        if (y2 - y1 > P.bead) rects.push([x - P.bead / 2, y1, x + P.bead / 2, y2]);
      });
    });
    return rects;
  }

  function ledDepths(P) {
    var st = P.style;
    if (!st || !st.led || st.led === "none") return [];
    if (st.led === "double") return [4, 9];
    if (st.led === "neon") return [3];
    return [st.ledDepth || 5];
  }

  function fillGridLoops(polys, P, z, feed, opts) {
    opts = opts || {};
    var distance = opts.distance || P.bottomFill.distance;
    var feature = opts.feature || "fill";
    var holes = opts.holes || [];
    var cavity = cavityPolys(polys, P, z);
    var loops = [];
    [0, 1].forEach(function (axis) {
      var bb = G.bboxOfPolys(cavity);
      if (!isFinite(bb.minX)) return;
      var lo = axis === 0 ? bb.minY : bb.minX;
      var hi = axis === 0 ? bb.maxY : bb.maxX;
      var spans = [];
      for (var c = Math.ceil(lo / distance) * distance; c <= hi + 1e-9; c += distance) {
        // intersect scanline with cavity rings (even-odd) -> x/y intervals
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
        var intervals = [];
        for (var s = 0; s + 1 < xs.length; s += 2) intervals.push([xs[s], xs[s + 1]]);
        // subtract cutout circles intersecting this scanline
        holes.forEach(function (h) {
          var cc = axis === 0 ? h.y : h.x, along = axis === 0 ? h.x : h.y;
          var dd = Math.abs(c - cc);
          if (dd >= h.r) return;
          var dx = Math.sqrt(h.r * h.r - dd * dd);
          var cut = [along - dx, along + dx];
          var next = [];
          intervals.forEach(function (iv) {
            if (cut[1] <= iv[0] || cut[0] >= iv[1]) { next.push(iv); return; }
            if (cut[0] > iv[0]) next.push([iv[0], cut[0]]);
            if (cut[1] < iv[1]) next.push([cut[1], iv[1]]);
          });
          intervals = next;
        });
        intervals.forEach(function (iv) {
          if (iv[1] - iv[0] <= 0.01) return;
          var pt1 = axis === 0 ? [iv[0], c] : [c, iv[0]];
          var pt2 = axis === 0 ? [iv[1], c] : [c, iv[1]];
          spans.push([pt1, pt2]);
        });
      }
      spans.forEach(function (sp) { loops.push({ feature: feature, z: z, feed: feed, pts: sp }); });
    });
    return loops;
  }

  /* Single-direction hatch at angleDeg (LitCAD floor fill: TC1/TC2
     alternate direction per layer; spacing from Serial.ini TCBJDisDB). */
  function fillHatchLoops(polys, P, z, feed, opts) {
    opts = opts || {};
    var distance = opts.distance || 10;
    var feature = opts.feature || "bottfill";
    var ang = (opts.angle || 45) * Math.PI / 180;
    var cavity = cavityPolys(polys, P, z);
    var bb = G.bboxOfPolys(cavity);
    if (!isFinite(bb.minX)) return [];
    var cx = (bb.minX + bb.maxX) / 2, cy = (bb.minY + bb.maxY) / 2;
    var cos = Math.cos(-ang), sin = Math.sin(-ang);
    function rot(p) {
      var dx = p[0] - cx, dy = p[1] - cy;
      return [cx + dx * cos - dy * sin, cy + dx * sin + dy * cos];
    }
    var cosB = Math.cos(ang), sinB = Math.sin(ang);
    function unrot(p) {
      var dx = p[0] - cx, dy = p[1] - cy;
      return [cx + dx * cosB - dy * sinB, cy + dx * sinB + dy * cosB];
    }
    var rotCavity = cavity.map(function (poly) {
      var o = { outer: poly.outer.map(rot), holes: poly.holes.map(function (h) { return h.map(rot); }) };
      return o;
    });
    var rbb = G.bboxOfPolys(rotCavity);
    var loops = [];
    for (var c = Math.ceil(rbb.minY / distance) * distance; c <= rbb.maxY + 1e-9; c += distance) {
      var xs = [];
      rotCavity.forEach(function (poly) {
        [poly.outer].concat(poly.holes).forEach(function (ring) {
          for (var i = 0; i < ring.length; i++) {
            var p = ring[i], q = ring[(i + 1) % ring.length];
            if ((p[1] <= c && q[1] > c) || (q[1] <= c && p[1] > c)) {
              var t = (c - p[1]) / (q[1] - p[1]);
              xs.push(p[0] + (q[0] - p[0]) * t);
            }
          }
        });
      });
      xs.sort(function (a, b) { return a - b; });
      for (var s = 0; s + 1 < xs.length; s += 2) {
        if (xs[s + 1] - xs[s] <= 0.01) continue;
        loops.push({
          feature: feature, z: z, feed: feed,
          pts: [unrot([xs[s], c]), unrot([xs[s + 1], c])], layerEnd: false
        });
      }
    }
    return loops;
  }

  /* Surround side band loops (golden E2 flat / E3 sharp; decompile
     surroundSideProcess_flat/_sharp in OutKF.cs).  Offsets are from
     the contour base (compensate+slope), inward unless outside. */
  function surroundLoops(polys, P, z, li) {
    var S = P.surround;
    if (!S) return [];
    var out = [];
    var base = (P.compensate || 0) + slopeOffset(P, z);
    var h = P.layerH;
    var sgn = S.outside ? 1 : -1;
    if (S.flat && S.height1 >= h && li * h <= S.height1 + 1e-9) {
      var cnt = Math.floor((S.width - P.bead) / S.offsetFlat);
      var feedF = li === 0 ? P.first : S.speed;
      for (var i = 1; i <= cnt; i++) {
        ringsOf(G.offsetPolys(polys, base + sgn * i * S.offsetFlat)).forEach(function (ring) {
          out.push({ feature: "surroundFlat", z: z, feed: feedF, pts: ring, layerEnd: false });
        });
      }
    }
    if (S.sharp && S.width >= h && li >= 2) {
      var num = S.height2 / h + 1;
      if (li * h < num * h - 1e-9) {
        var step = S.width / num;
        var extra = sgn * (step * Math.max(0, li - 1) + S.offsetSharp);
        ringsOf(G.offsetPolys(polys, base + extra)).forEach(function (ring) {
          out.push({ feature: "surroundSharp", z: z, feed: S.speed, pts: ring, layerEnd: false });
        });
      }
    }
    return out;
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

    var st = P.style || defaultParams().style;
    var layerCount = zs.length;
    var floorLayers = st.back === "printed" ? Math.max(1, Math.round(st.floorH / P.layerH)) : 0;
    var capLayers = st.face === "printed" ? Math.max(1, Math.round(st.capH / P.layerH)) : 0;
    var flangeLayers = st.retro ? Math.max(1, Math.round(st.flangeH / P.layerH)) : 0;
    var holes = cutoutHoles(polys, P);
    zs.forEach(function (z, li) {
      var layerLoops = [];
      var wfeed = li === 0 ? P.first : P.work;
      var base = (P.compensate || 0) + slopeOffset(P, z);
      if (li < floorLayers) {
        layerLoops = layerLoops.concat(fillGridLoops(polys, P, z, wfeed, { distance: P.bead * 0.9, feature: "floor" }));
      }
      if (P.bottomFill && P.bottomFill.on && z <= P.bottomFill.height + 1e-9) {
        layerLoops = layerLoops.concat(fillGridLoops(polys, P, z, P.bottomFill.feed));
      }
      passCenters(z, P, li, layerCount).forEach(function (pc) {
        var offPolys = G.offsetPolys(polys, pc.offset);
        ringsOf(offPolys).forEach(function (ring) {
          layerLoops.push({ feature: pc.feature, z: z, feed: pc.feed, pts: ring, layerEnd: false });
        });
      });
      if (st.retro && li < flangeLayers) {
        [0.5, 1.5].forEach(function (k) {
          var off = base + (P.reverse ? -1 : 1) * P.bead * k;
          ringsOf(G.offsetPolys(polys, off)).forEach(function (ring) {
            layerLoops.push({ feature: "flange", z: z, feed: wfeed, pts: ring, layerEnd: false });
          });
        });
      }
      ribRects(polys, P, z).forEach(function (rc) {
        var ring = [[rc[0], rc[1]], [rc[2], rc[1]], [rc[2], rc[3]], [rc[0], rc[3]]];
        layerLoops.push({ feature: "rib", z: z, feed: wfeed, pts: ring, layerEnd: false });
      });
      ledDepths(P).forEach(function (depth) {
        var innerEdge = base + (P.reverse ? -P.bead / 2 : -(span + P.bead / 2));
        ringsOf(G.offsetPolys(polys, innerEdge - depth)).forEach(function (ring) {
          layerLoops.push({ feature: "led", z: z, feed: wfeed, pts: ring, layerEnd: false });
        });
      });
      if (capLayers > 0 && li >= layerCount - capLayers) {
        layerLoops = layerLoops.concat(fillGridLoops(polys, P, z, wfeed,
          { distance: P.bead * 0.9, feature: "cap", holes: holes }));
      }
      if (st.incline) {
        var sx = st.incline * (P.height ? z / P.height : 0);
        layerLoops.forEach(function (lp) {
          lp.pts = lp.pts.map(function (p) { return [p[0] + sx, p[1]]; });
        });
      }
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
    // wedge (fundo inclinado): per-point Z shift, lifted so min Z = layer z
    var wedge = (P.style && P.style.wedge) || 0;
    var BEDC = 400, wLift = 0;
    if (wedge) {
      var bbW = G.bboxOfPolys(polys);
      if (isFinite(bbW.minX)) {
        var sMin = Math.min(wedge * (bbW.minX - BEDC), wedge * (bbW.maxX - BEDC));
        wLift = -Math.min(0, sMin);
      }
    }
    function zOut(x, z) { return wedge ? z + wedge * (x - BEDC) + wLift : z; }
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
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(zOut(x0 - 3, loop.z + 0.1)));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0 - 3) + " Y" + fmtCoord(y0 - 3));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0 - 3) + " Y" + fmtCoord(y0 - 3) + " Z" + fmtCoord(zOut(x0 - 3, loop.z + 0.6)));
        curE += 8; stats.filamentMm += 8;
        L("G1 F" + fmtFeed(loop.feed) + " E" + fmtE(curE));
        L("G1 F" + fmtFeed(loop.feed) + " Z" + fmtCoord(zOut(x0, loop.z)));
        curZ = zOut(x0, loop.z);
        L("G1 F" + fmtFeed(loop.feed) + " X" + fmtCoord(x0) + " Y" + fmtCoord(y0));
        firstLoop = false;
      } else {
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(Math.max(curZ, zOut(x0, loop.z)) + 0.1));
        L("G0 F" + fmtFeed(P.travel) + " X" + fmtCoord(x0) + " Y" + fmtCoord(y0));
        L("G0 F" + fmtFeed(P.travel) + " Z" + fmtCoord(zOut(x0, loop.z)));
        curZ = zOut(x0, loop.z);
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
        var zw = wedge ? " Z" + fmtCoord(zOut(pt[0], loop.z)) : "";
        L("G1" + fb + zw + " X" + fmtCoord(pt[0]) + " Y" + fmtCoord(pt[1]) + " E" + fmtE(curE));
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
    var stE = P.style || defaultParams().style;
    var floorLayersE = stE.back === "printed" ? Math.max(1, Math.round(stE.floorH / P.layerH)) : 0;
    var capLayersE = stE.face === "printed" ? Math.max(1, Math.round(stE.capH / P.layerH)) : 0;
    var flangeLayersE = stE.retro ? Math.max(1, Math.round(stE.flangeH / P.layerH)) : 0;
    var ribPerim = 0;
    ribRects(polys, P, P.layerH).forEach(function (rc) { ribPerim += 2 * ((rc[2] - rc[0]) + (rc[3] - rc[1])); });
    zs.forEach(function (z, li) {
      passCenters(z, P, li, zs.length).forEach(function (pc) { add(perAt(pc.offset), pc.feed); });
      var wfeed = li === 0 ? P.first : P.work;
      var baseE = (P.compensate || 0) + slopeOffset(P, z);
      if (li < floorLayersE) add(fillApprox(polys, P, z, P.bead * 0.9), wfeed);
      if (P.bottomFill && P.bottomFill.on && z <= P.bottomFill.height + 1e-9) {
        add(fillApprox(polys, P, z, P.bottomFill.distance), P.bottomFill.feed);
      }
      if (ribPerim) add(ribPerim, wfeed);
      ledDepths(P).forEach(function (depth) {
        var innerEdge = baseE + (P.reverse ? -P.bead / 2 : -(span + P.bead / 2));
        add(perAt(innerEdge - depth), wfeed);
      });
      if (stE.retro && li < flangeLayersE) {
        [0.5, 1.5].forEach(function (k) { add(perAt(baseE + (P.reverse ? -1 : 1) * P.bead * k), wfeed); });
      }
      if (capLayersE > 0 && li >= zs.length - capLayersE) add(fillApprox(polys, P, z, P.bead * 0.9), wfeed);
    });
    return {
      layers: zs.length,
      totalLenMm: totalLen,
      filamentMm: totalLen * epm + 8,
      estSeconds: seconds,
      ePerMm: epm
    };
  }

  function fillApprox(polys, P, z, dist) {
    var cavity = cavityPolys(polys, P, z);
    var area = 0;
    cavity.forEach(function (poly) {
      area += Math.abs(G.signedArea(poly.outer));
      poly.holes.forEach(function (h) { area -= Math.abs(G.signedArea(h)); });
    });
    return 2 * Math.max(0, area) / Math.max(0.1, dist);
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
    kv("dbHeightTop", n(P.panelH || 0)); kv("dbHeightLow", n(P.bottomH || 0));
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
    P.panelH = clamp(num("letterShell", "dbHeightTop", P.panelH || 0), 0, 200);
    P.bottomH = clamp(num("letterShell", "dbHeightLow", P.bottomH || 0), 0, 200);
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
    sectionsFromParams: sectionsFromParams, paramsFromINI: paramsFromINI,
    STYLES: STYLES, styleById: styleById, applyStyle: applyStyle, applyPreset: applyPreset,
    ribRects: ribRects, ledDepths: ledDepths, cavityPolys: cavityPolys, slopeOffset: slopeOffset,
    fillHatchLoops: fillHatchLoops, surroundLoops: surroundLoops,
    cutoutHoles: cutoutHoles, isTopLipLayer: isTopLipLayer
  };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  global.LitGcode = api;
})(typeof window !== "undefined" ? window : globalThis);
