#!/usr/bin/env node
/*
 * run-tests.js — headless tests for LitCAD Studio core (geometry/dxf/gcode).
 * Run:  node tests/run-tests.js
 * Golden references: samples/template-gcode (T.gcode / Advertisingfix.gcode).
 */
"use strict";
const fs = require("fs");
const path = require("path");
const G = require("../js/geometry.js");
const GC = require("../js/gcode.js");
const DXF = require("../js/dxf.js");
const opentype = require("../vendor/opentype.min.js");
const FONTS = require("../js/fonts.js");

let pass = 0, fail = 0;
function ok(cond, msg) {
  if (cond) { pass++; console.log("  ok  " + msg); }
  else { fail++; console.log("FAIL  " + msg); }
}
function near(a, b, tol) { return Math.abs(a - b) <= tol; }

console.log("== geometry: offset direction with hole ==");
{
  const polys = [{ outer: [[0, 0], [20, 0], [20, 20], [0, 20]], holes: [[[5, 5], [5, 15], [15, 15], [15, 5]]] }];
  const inward = G.offsetPolys(polys, -1);
  const bb = G.bboxOfPolys(inward);
  ok(near(bb.minX, 1, 0.01) && near(bb.maxX, 19, 0.01), "outer shrinks by 1 (minX=" + bb.minX + ")");
  ok(inward[0].holes.length === 1, "hole preserved");
  const hb = { minX: 1e9, maxX: -1e9 };
  inward[0].holes[0].forEach(p => { hb.minX = Math.min(hb.minX, p[0]); hb.maxX = Math.max(hb.maxX, p[0]); });
  ok(near(hb.minX, 4, 0.01) && near(hb.maxX, 16, 0.01), "hole grows by 1 (minX=" + hb.minX + ")");
}

console.log("== fonts ==");
function fontPolys(font, text, fontSize) {
  const p = font.getPath(text, 0, 0, fontSize);
  let raw = [], ring = null, cur = null;
  const cubic = (p0, p1, p2, p3) => {
    const pts = []; const approx = Math.hypot(p3[0] - p0[0], p3[1] - p0[1]);
    const steps = Math.max(8, Math.min(72, Math.ceil(approx / (fontSize * 0.02))));
    for (let i = 1; i <= steps; i++) { const t = i / steps, m = 1 - t; pts.push([m*m*m*p0[0]+3*m*m*t*p1[0]+3*m*t*t*p2[0]+t*t*t*p3[0], m*m*m*p0[1]+3*m*m*t*p1[1]+3*m*t*t*p2[1]+t*t*t*p3[1]]); }
    return pts;
  };
  const quad = (p0, p1, p2) => { const pts = []; for (let i = 1; i <= 20; i++) { const t = i / 20, m = 1 - t; pts.push([m*m*p0[0]+2*m*t*p1[0]+t*t*p2[0], m*m*p0[1]+2*m*t*p1[1]+t*t*p2[1]]); } return pts; };
  for (const c of p.commands) {
    if (c.type === "M") { if (ring && ring.length > 2) raw.push(ring); ring = [[c.x, -c.y]]; cur = [c.x, -c.y]; }
    else if (c.type === "L") { ring.push([c.x, -c.y]); cur = [c.x, -c.y]; }
    else if (c.type === "C") { cubic(cur, [c.x1, -c.y1], [c.x2, -c.y2], [c.x, -c.y]).forEach(pt => ring.push(pt)); cur = [c.x, -c.y]; }
    else if (c.type === "Q") { quad(cur, [c.x1, -c.y1], [c.x, -c.y]).forEach(pt => ring.push(pt)); cur = [c.x, -c.y]; }
    else if (c.type === "Z") { if (ring && ring.length > 2) raw.push(ring); ring = null; }
  }
  if (ring && ring.length > 2) raw.push(ring);
  return G.unionPolys(G.pathsToPolys(raw));
}
function b64ToAB(b64) { const bin = Buffer.from(b64, "base64"); return bin.buffer.slice(bin.byteOffset, bin.byteOffset + bin.byteLength); }
FONTS.forEach((f, i) => {
  const font = opentype.parse(b64ToAB(f.data));
  const polys = fontPolys(font, "Ag", 1000);
  ok(polys.length >= 2, f.name + " 'Ag' -> " + polys.length + " polys");
  ok(polys.some(p => p.holes.length > 0), f.name + " has counter hole(s): " + polys.map(p => p.holes.length).join(","));
});

console.log("== DXF sign.dxf ==");
{
  const p = path.join(__dirname, "../../samples/template-gcode/sign.dxf");
  const res = DXF.parseDXF(fs.readFileSync(p, "utf8"));
  ok(res.polys.length === 4, "4 spline loops -> " + res.polys.length + " polys");
  const bb = G.bboxOfPolys(res.polys);
  ok(near(bb.maxX - bb.minX, 693.06, 1.5), "width matches header EXTMAX (" + (bb.maxX - bb.minX).toFixed(2) + ")");
  ok(near(bb.maxY - bb.minY, 199.01, 1.5), "height matches header EXTMAX (" + (bb.maxY - bb.minY).toFixed(2) + ")");
}

console.log("== gcode engine: T frame (25mm/3-wall) vs T.gcode ==");
{
  const T = [{ outer: [[365.7373, 274.0309], [434.2626, 274.0309], [434.2626, 463.6718], [487.5332, 463.6718], [487.5332, 525.9689], [312.4667, 525.9689], [312.4667, 463.6718], [365.7373, 463.6718]], holes: [] }];
  const P = GC.cloneParams(GC.PRESETS.frame25);
  ok(GC.layerZs(P).length === 84, "84 layers (like T.gcode)");
  const lips = GC.layerZs(P).filter(z => GC.isLipLayer(z, P));
  ok(JSON.stringify(lips) === JSON.stringify([8.4, 8.7, 9, 22.5, 22.8, 23.1]), "lip layers " + lips.join(","));
  const out = GC.emitGcode(T, P);
  ok(out.gcode.includes("M104 S220 T0"), "header 220C");
  ok(out.gcode.includes("G1 E-85 F1200"), "toolchange retract 85 @F1200");
  ok(out.gcode.includes("G0 X750 Y750 F18000"), "park 750,750 @F18000");
  ok(Math.abs(out.stats.filamentMm - 32497.8) / 32497.8 < 0.02, "filament " + out.stats.filamentMm.toFixed(0) + " vs LitCAD 32498 (within 2%)");
  // E/mm spot check on body segments (track ALL E words incl. retracts/primes)
  const lines = out.gcode.split("\n");
  let x = null, y = null, e = 0, good = 0, bad = 0, dirty = true;
  for (const l of lines) {
    if (/^G92 E0/.test(l)) { e = 0; dirty = true; continue; }
    const m0 = l.match(/^G0 .*X([\d.]+) Y([\d.]+)/);
    if (m0) { x = +m0[1]; y = +m0[2]; dirty = true; continue; }
    const mE = l.match(/^G1 .*E(-?[\d.]+)/);
    const m = l.match(/^G1 .*X([\d.]+) Y([\d.]+) E(-?[\d.]+)/);
    if (m) {
      const nx = +m[1], ny = +m[2], ne = +m[3];
      if (x !== null && !dirty) {
        const d = Math.hypot(nx - x, ny - y), de = ne - e;
        if (d > 5 && de > 0) { (Math.abs(de / d - 0.13428571428571429) < 1e-9 ? good++ : bad++); }
      }
      x = nx; y = ny; e = ne; dirty = false;
    } else if (mE) {
      e = +mE[1]; dirty = true; // retract/prime-only line: next segment catches up
    }
  }
  ok(good > 100 && bad === 0, "E/mm exact on " + good + " long segments (bad=" + bad + ")");
}

console.log("== gcode engine: box fix15 (15mm/1-wall) ==");
{
  const box = G.rectPoly(340, 370, 460, 430);
  const P = GC.cloneParams(GC.PRESETS.fix15);
  ok(GC.layerZs(P).length === 51, "51 layers (like Advertisingfix)");
  const lips = GC.layerZs(P).filter(z => GC.isLipLayer(z, P));
  ok(JSON.stringify(lips) === JSON.stringify([2.4, 12.9]), "lip layers " + lips.join(","));
  const est = GC.estimate(box, P);
  ok(est.layers === 51 && est.filamentMm > 2000, "estimate filament " + est.filamentMm.toFixed(0) + " mm");
  ok(near(est.ePerMm, 0.13428571428571429, 1e-12), "ePerMm formula");
}

console.log("== INI export ==");
{
  const ini = GC.emitINI(GC.cloneParams(GC.PRESETS.frame25), "SIGN.dxf");
  for (const frag of ["[letterShell]", "dbHeightShell=25", "iThichnessCount=3", "dbThichnessOffset=0.9",
    "iSpeedWork=3000", "iSpeedFirstLayer=1260", "iSpeedIdle=18000", "iT0=220", "dbDisColorBack=85",
    "[footStep]", "dbPos[0]=8", "dbPos[1]=22", "[preventCurl]", "dbCurlWidth=3", "[printf3D_base]", "[gluePara]"]) {
    ok(ini.includes(frag), "INI contains " + frag);
  }
}

console.log("== INI round-trip & paramsFromINI (bridge sync) ==");
{
  const P0 = GC.cloneParams(GC.PRESETS.frame25);
  const ini = GC.emitINI(P0, "SIGN.dxf");
  const sections = {}; let cur = null;
  ini.split("\r\n").forEach(l => {
    const m = l.match(/^\[(.+)\]$/);
    if (m) { cur = m[1]; sections[cur] = {}; }
    else if (cur && l.includes("=")) { const i = l.indexOf("="); sections[cur][l.slice(0, i)] = l.slice(i + 1); }
  });
  const P2 = GC.paramsFromINI(sections);
  ok(P2.height === 25 && P2.passes === 3 && P2.travel === 18000 && P2.temp === 220, "round-trip frame25 core values");
  ok(P2.footstep.posLow === 8 && P2.footstep.posHigh === 22 && P2.footstep.extension === 2.4, "round-trip footstep");
  ok(P2.curl.width === 3 && P2.preside.offset === 15 && P2.preside.count === 2, "round-trip preside/curl");
  const sections2 = GC.sectionsFromParams(P2, "SIGN.dxf");
  ok(sections2.letterShell.iThichnessCount === "3" && sections2.printf3D_base.iSpeedWork === "3000", "sectionsFromParams shape");
  const P3 = GC.paramsFromINI({ letterShell: { dbHeightShell: "15", iThichnessCount: "1", dbThicknessOrigin: "1.2" } });
  ok(P3.height === 15 && P3.passes === 1 && P3.travel === 18000, "partial INI keeps defaults elsewhere");
}

console.log("\n" + pass + " passed, " + fail + " failed");
process.exit(fail ? 1 : 0);
