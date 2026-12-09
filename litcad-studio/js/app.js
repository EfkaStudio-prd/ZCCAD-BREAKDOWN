/*
 * app.js — LitCAD Studio UI: sliders + numeric inputs with live 3D preview.
 * Parameter set mirrors the proven LitCAD INI (see docs/12 & docs/13).
 * Z-up world: bed XY = (x, y), height = z. Camera up is +Z.
 */
(function () {
  "use strict";
  var G = window.LitGeom, GC = window.LitGcode, DXF = window.LitDXF;
  var BED = 800;

  var state = {
    P: GC.cloneParams(GC.PRESETS.frame25),
    layoutWidth: 600,
    clipZ: null, // null = full height
    source: { kind: "text", text: "SIGN", fontIdx: 0, customFont: null, customName: "", dxfPolys: null, dxfName: "" },
    placedCache: { key: "", polys: null }
  };

  /* ---------- parameter definitions (UI <-> P) ---------- */
  // scale: UI value * scale = P value (speeds are shown in mm/s, stored mm/min)
  var GROUPS = [
    { id: "shell", title: "Huruf & Dinding", sub: "Letter Shell · GcodePara.ini",
      params: [
        { p: "height", label: "Tinggi huruf", ini: "dbHeightShell", unit: "mm", min: 3, max: 65, step: 0.5, fmt: 1 },
        { p: "layerH", label: "Tinggi lapis", ini: "dbHeightLayer", unit: "mm", min: 0.1, max: 0.6, step: 0.05, fmt: 2 },
        { p: "bead", label: "Lebar dinding (bead)", ini: "dbThicknessOrigin", unit: "mm", min: 0.6, max: 2.4, step: 0.1, fmt: 1 },
        { p: "passes", label: "Jumlah dinding", ini: "iThichnessCount", unit: "pass", min: 1, max: 5, step: 1, fmt: 0 },
        { p: "passOffset", label: "Jarak antar dinding", ini: "dbThichnessOffset", unit: "mm", min: 0.3, max: 1.5, step: 0.05, fmt: 2 },
        { p: "compensate", label: "Kompensasi dinding", ini: "dbThicknessCompensate", unit: "mm", min: -0.5, max: 0.5, step: 0.05, fmt: 2 },
        { p: "slope", label: "Kemiringan sisi (oblique)", ini: "dbWidthSide", unit: "mm", min: 0, max: 4, step: 0.1, fmt: 1 },
        { p: "panelH", label: "Panel atas lurus", ini: "dbHeightTop", unit: "mm", min: 0, max: 20, step: 0.5, fmt: 1 },
        { p: "bottomH", label: "Dasar lurus", ini: "dbHeightLow", unit: "mm", min: 0, max: 20, step: 0.5, fmt: 1 }
      ],
      toggles: [
        { p: "reverse", label: "Cetak terbalik (reverse print)", ini: "bPrintDir" }
      ] },
    { id: "foot", title: "Pangkon / Footstep", sub: "Footstep · ledge penahan huruf",
      toggles: [{ p: "footstep.on", label: "Aktifkan pangkon", ini: "bUsed[0..1]" }],
      params: [
        { p: "footstep.posLow", label: "Posisi pangkon bawah", ini: "dbPos[0]", unit: "mm", min: 0, max: 65, step: 0.5, fmt: 1 },
        { p: "footstep.posHigh", label: "Posisi pangkon atas", ini: "dbPos[1]", unit: "mm", min: 0, max: 65, step: 0.5, fmt: 1 },
        { p: "footstep.thickness", label: "Tebal pangkon", ini: "dbGlueThickness", unit: "mm", min: 0.3, max: 2.1, step: 0.3, fmt: 1 },
        { p: "footstep.extension", label: "Lebar pangkon (ke dalam)", ini: "dbWidth", unit: "mm", min: 0, max: 4, step: 0.2, fmt: 1 },
        { p: "footstep.feed", label: "Kecepatan pangkon", ini: "iSpeed", unit: "mm/s", min: 10, max: 80, step: 1, fmt: 0, scale: 60 }
      ] },
    { id: "frame", title: "Frame Luar & Anti-Curl", sub: "PreSide + PreventCurl · lapis pertama",
      toggles: [
        { p: "preside.on", label: "Frame luar (preside)", ini: "iNumPreSide" },
        { p: "curl.on", label: "Loop anti-curl luar", ini: "bCurlUsedOut" }
      ],
      params: [
        { p: "preside.offset", label: "Jarak frame dari huruf", ini: "dbOffsetPreSide", unit: "mm", min: 3, max: 35, step: 0.5, fmt: 1 },
        { p: "preside.count", label: "Jumlah loop frame", ini: "iNumPreSide", unit: "loop", min: 0, max: 3, step: 1, fmt: 0 },
        { p: "curl.width", label: "Jarak loop anti-curl", ini: "dbCurlWidth", unit: "mm", min: 0.5, max: 8, step: 0.5, fmt: 1 }
      ] },
    { id: "fill", title: "Alas Grid (Bottom Fill)", sub: "Opsional · tidak aktif di preset teruji",
      toggles: [
        { p: "bottomFill.bottUsed", label: "Alas lantai (floor fill)", ini: "bottomFill.bBottUsed" },
        { p: "bottomFill.gridUsed", label: "Grid penuh (grid fill)", ini: "bottomFill.bGridUsed" }
      ],
      params: [
        { p: "bottomFill.bottDistance", label: "Jarak garis alas", ini: "TCBJDisDB", unit: "mm", min: 3, max: 24, step: 1, fmt: 0 },
        { p: "bottomFill.distance2", label: "Jarak grid penuh", ini: "dbDistance2", unit: "mm", min: 3, max: 24, step: 1, fmt: 0 },
        { p: "bottomFill.height", label: "Tinggi alas", ini: "dbHeight", unit: "mm", min: 0.3, max: 3, step: 0.3, fmt: 1 }
      ] },
    { id: "surround", title: "Surround Side", sub: "Band dalam di dasar huruf · E2/E3",
      toggles: [
        { p: "surround.flat", label: "Surround flat (dasar)", ini: "bUsedFlat" },
        { p: "surround.sharp", label: "Surround sharp (taper)", ini: "bUsedSharp" }
      ],
      params: [
        { p: "surround.height1", label: "Tinggi flat", ini: "dbHeight1", unit: "mm", min: 0.3, max: 3, step: 0.3, fmt: 1 },
        { p: "surround.height2", label: "Tinggi sharp", ini: "dbHeight2", unit: "mm", min: 0.5, max: 6, step: 0.5, fmt: 1 },
        { p: "surround.width", label: "Lebar band", ini: "dbWidth", unit: "mm", min: 1, max: 8, step: 0.5, fmt: 1 },
        { p: "surround.speed", label: "Kecepatan surround", ini: "surroundSide.iSpeed", unit: "mm/s", min: 10, max: 80, step: 1, fmt: 0, scale: 60 }
      ] },
    { id: "styleadv", title: "Style Lanjutan", sub: "Sesuai style terpilih di atas",
      params: [
        { p: "style.topLip", label: "Bib bibir muka (face rebate)", ini: "style.topLip", unit: "mm", min: 0, max: 6, step: 0.3, fmt: 1 },
        { p: "style.ribs", label: "Jumlah rib support", ini: "style.ribs", unit: "rib", min: 0, max: 2, step: 1, fmt: 0 },
        { p: "style.ledDepth", label: "Kedalaman kanal LED", ini: "style.ledDepth", unit: "mm", min: 1, max: 12, step: 0.5, fmt: 1 },
        { p: "style.curve", label: "Radius lengkung (0 = lurus)", ini: "style.curve", unit: "mm", min: 0, max: 2000, step: 20, fmt: 0 },
        { p: "style.incline", label: "Miring puncak (incline)", ini: "style.incline", unit: "mm", min: 0, max: 30, step: 0.5, fmt: 1 },
        { p: "style.wedge", label: "Kemiringan dasar (wedge)", ini: "style.wedge", unit: "mm/m", min: 0, max: 0.4, step: 0.01, fmt: 2 }
      ] },
    { id: "machine", title: "Mesin & Kecepatan", sub: "printf3D_base + gluePara",
      params: [
        { p: "temp", label: "Suhu nozzle", ini: "iT0/iT1", unit: "°C", min: 180, max: 260, step: 1, fmt: 0 },
        { p: "work", label: "Kecepatan dinding", ini: "iSpeedWork", unit: "mm/s", min: 10, max: 80, step: 1, fmt: 0, scale: 60 },
        { p: "first", label: "Kecepatan lapis pertama", ini: "iSpeedFirstLayer", unit: "mm/s", min: 5, max: 40, step: 1, fmt: 0, scale: 60 },
        { p: "travel", label: "Kecepatan travel", ini: "iSpeedIdle", unit: "mm/s", min: 50, max: 350, step: 5, fmt: 0, scale: 60 },
        { p: "retract", label: "Retract ganti tool", ini: "dbDisColorBack", unit: "mm", min: 0, max: 120, step: 1, fmt: 0 }
      ] }
  ];

  function getPath(obj, path) {
    return path.split(".").reduce(function (o, k) { return o[k]; }, obj);
  }
  function setPath(obj, path, val) {
    var parts = path.split("."), o = obj;
    for (var i = 0; i < parts.length - 1; i++) o = o[parts[i]];
    o[parts[parts.length - 1]] = val;
  }
  function fmtVal(v, fmt) {
    var s = Number(v).toFixed(fmt || 0);
    if (s.indexOf(".") >= 0) s = s.replace(/0+$/, "").replace(/\.$/, "");
    return s;
  }

  /* ---------- controls ---------- */
  var boundInputs = []; // {path, range, number, def, scale}
  function buildControls() {
    var host = document.getElementById("groups");
    GROUPS.forEach(function (grp) {
      var sec = document.createElement("section");
      sec.className = "group";
      sec.innerHTML = "<h2></h2><div class=\"sub\"></div>";
      sec.querySelector("h2").textContent = grp.title;
      sec.querySelector(".sub").textContent = grp.sub;
      (grp.toggles || []).forEach(function (t) {
        var lab = document.createElement("label");
        lab.className = "tgl";
        lab.innerHTML = "<input type=\"checkbox\"> <span></span>";
        var box = lab.querySelector("input");
        lab.querySelector("span").textContent = t.label + "  ·  " + t.ini;
        box.checked = !!getPath(state.P, t.p);
        box.addEventListener("change", function () {
          setPath(state.P, t.p, box.checked);
          scheduleRebuild();
        });
        sec.appendChild(lab);
        t._box = box;
      });
      (grp.params || []).forEach(function (d) {
        var scale = d.scale || 1;
        var row = document.createElement("div");
        row.className = "ctl";
        row.innerHTML =
          "<div class=\"row\"><span class=\"name\"></span><span class=\"ini\"></span></div>" +
          "<div class=\"inputs\"><input type=\"range\"><input type=\"number\"><span class=\"unit\"></span></div>";
        row.querySelector(".name").textContent = d.label;
        row.querySelector(".ini").textContent = d.ini;
        row.querySelector(".unit").textContent = d.unit;
        var range = row.querySelector("input[type=range]");
        var number = row.querySelector("input[type=number]");
        range.min = d.min; range.max = d.max; range.step = d.step;
        number.min = d.min; number.max = d.max; number.step = d.step;
        var uiVal = function () { return getPath(state.P, d.p) / scale; };
        function show() {
          var v = uiVal();
          range.value = v;
          number.value = fmtVal(v, d.fmt);
        }
        range.addEventListener("input", function () {
          setPath(state.P, d.p, parseFloat(range.value) * scale);
          number.value = range.value;
          scheduleRebuild();
        });
        number.addEventListener("change", function () {
          var v = parseFloat(number.value);
          if (isNaN(v)) { show(); return; }
          v = Math.max(d.min, Math.min(d.max, v));
          setPath(state.P, d.p, v * scale);
          show();
          scheduleRebuild();
        });
        number.addEventListener("input", function () {
          var v = parseFloat(number.value);
          if (isNaN(v)) return;
          v = Math.max(d.min, Math.min(d.max, v));
          setPath(state.P, d.p, v * scale);
          range.value = v;
          scheduleRebuild();
        });
        show();
        boundInputs.push({ p: d.p, range: range, number: number, def: d, scale: scale, show: show });
        sec.appendChild(row);
      });
      host.appendChild(sec);
    });
    // layout width + clip controls (outside P)
    makeSimpleCtl("ctl-layoutwidth", "Lebar total huruf di bed", "layout", "mm", 60, 780, 5, 0, function () { return state.layoutWidth; }, function (v) { state.layoutWidth = v; invalidatePlaced(); scheduleRebuild(); });
    makeSimpleCtl("ctl-clipz", "Potong preview di Z", "preview", "mm", 0, 65, 0.3, 1, function () { return state.clipZ === null ? state.P.height : state.clipZ; }, function (v) { state.clipZ = v >= state.P.height ? null : v; applyClip(); });
  }

  var simpleBound = [];
  function makeSimpleCtl(elId, label, ini, unit, min, max, step, fmt, get, set) {
    var host = document.getElementById(elId);
    host.innerHTML =
      "<div class=\"row\"><span class=\"name\"></span><span class=\"ini\"></span></div>" +
      "<div class=\"inputs\"><input type=\"range\"><input type=\"number\"><span class=\"unit\"></span></div>";
    host.querySelector(".name").textContent = label;
    host.querySelector(".ini").textContent = ini;
    host.querySelector(".unit").textContent = unit;
    var range = host.querySelector("input[type=range]"), number = host.querySelector("input[type=number]");
    range.min = min; range.max = max; range.step = step; number.min = min; number.max = max; number.step = step;
    function show() { var v = get(); range.value = v; number.value = fmtVal(v, fmt); }
    range.addEventListener("input", function () { set(parseFloat(range.value)); number.value = range.value; });
    number.addEventListener("change", function () {
      var v = parseFloat(number.value);
      if (isNaN(v)) { show(); return; }
      v = Math.max(min, Math.min(max, v)); set(v); show();
    });
    show();
    simpleBound.push({ show: show, updateMax: function (mx) { range.max = mx; number.max = mx; } });
  }

  function refreshControls() {
    boundInputs.forEach(function (b) { b.show(); });
    GROUPS.forEach(function (grp) {
      (grp.toggles || []).forEach(function (t) { if (t._box) t._box.checked = !!getPath(state.P, t.p); });
    });
    simpleBound.forEach(function (s) { s.show(); });
  }

  /* ---------- fonts & source polys ---------- */
  var fontCache = {};
  function getFont(idx) {
    var key = "bundled" + idx;
    if (fontCache[key]) return fontCache[key];
    var b64 = LITCAD_FONTS[idx].data;
    var bin = atob(b64), bytes = new Uint8Array(bin.length);
    for (var i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
    var font = opentype.parse(bytes.buffer);
    fontCache[key] = font;
    return font;
  }
  function currentFont() {
    if (state.source.customFont) return state.source.customFont;
    return getFont(state.source.fontIdx);
  }

  function fontPolys(font, text, fontSize) {
    var path = font.getPath(text || " ", 0, 0, fontSize);
    var raw = [], ring = null, cur = null;
    function cubic(p0, p1, p2, p3) {
      var approx = Math.hypot(p3[0] - p0[0], p3[1] - p0[1]);
      var steps = Math.max(8, Math.min(72, Math.ceil(approx / (fontSize * 0.02))));
      var pts = [];
      for (var i = 1; i <= steps; i++) {
        var t = i / steps, m = 1 - t;
        pts.push([
          m * m * m * p0[0] + 3 * m * m * t * p1[0] + 3 * m * t * t * p2[0] + t * t * t * p3[0],
          m * m * m * p0[1] + 3 * m * m * t * p1[1] + 3 * m * t * t * p2[1] + t * t * t * p3[1]
        ]);
      }
      return pts;
    }
    function quad(p0, p1, p2) {
      var pts = [], steps = 20;
      for (var i = 1; i <= steps; i++) {
        var t = i / steps, m = 1 - t;
        pts.push([m * m * p0[0] + 2 * m * t * p1[0] + t * t * p2[0],
                  m * m * p0[1] + 2 * m * t * p1[1] + t * t * p2[1]]);
      }
      return pts;
    }
    path.commands.forEach(function (c) {
      if (c.type === "M") { if (ring && ring.length > 2) raw.push(ring); ring = [[c.x, -c.y]]; cur = [c.x, -c.y]; }
      else if (c.type === "L") { ring.push([c.x, -c.y]); cur = [c.x, -c.y]; }
      else if (c.type === "C") { cubic(cur, [c.x1, -c.y1], [c.x2, -c.y2], [c.x, -c.y]).forEach(function (p) { ring.push(p); }); cur = [c.x, -c.y]; }
      else if (c.type === "Q") { quad(cur, [c.x1, -c.y1], [c.x, -c.y]).forEach(function (p) { ring.push(p); }); cur = [c.x, -c.y]; }
      else if (c.type === "Z") { if (ring && ring.length > 2) raw.push(ring); ring = null; }
    });
    if (ring && ring.length > 2) raw.push(ring);
    return G.unionPolys(G.pathsToPolys(raw));
  }

  var rawCache = { key: "", polys: null };
  function rawPolys() {
    var key, polys;
    if (state.P.style && state.P.style.lightbox) {
      return G.circlePoly(0, 0, 500, 128);
    }
    if (state.source.kind === "dxf") {
      polys = state.source.dxfPolys || [];
      return polys;
    }
    if (state.source.kind === "stl") return [];
    var fontName = state.source.customFont ? ("file:" + state.source.customName) : LITCAD_FONTS[state.source.fontIdx].name;
    key = fontName + "|" + state.source.text;
    if (rawCache.key === key && rawCache.polys) return rawCache.polys;
    polys = fontPolys(currentFont(), state.source.text, 1000);
    rawCache = { key: key, polys: polys };
    return polys;
  }

  function invalidatePlaced() { state.placedCache.key = ""; }

  function placedPolys() {
    var st = state.P.style || {};
    var key = state.source.kind + "|" + Math.round(state.layoutWidth) +
      "|style:" + (st.id || "") + "|" + (st.curve || 0) + "|" + (st.organic || 0) + "|" + (st.lightbox ? 1 : 0);
    if (state.source.kind === "text") key += "|" + state.source.text + "|" + (state.source.customFont ? state.source.customName : state.source.fontIdx);
    else if (state.source.kind === "dxf") key += "|" + (state.source.dxfName || "") + "|" + (state.source.dxfPolys ? state.source.dxfPolys.length : 0);
    if (state.placedCache.key === key && state.placedCache.polys) return state.placedCache.polys;
    var raw = rawPolys();
    if (!raw.length) { state.placedCache = { key: key, polys: [] }; return []; }
    var bb = G.bboxOfPolys(raw);
    var w = bb.maxX - bb.minX;
    var s = w > 0 ? state.layoutWidth / w : 1;
    var polys = G.scalePolys(raw, s, s, bb.minX, bb.minY);
    var bb2 = G.bboxOfPolys(polys);
    var cx = (bb2.minX + bb2.maxX) / 2, cy = (bb2.minY + bb2.maxY) / 2;
    polys = G.translatePolys(polys, BED / 2 - cx, BED / 2 - cy);
    if (st.organic > 0) polys = G.smoothPolys(polys, Math.round(st.organic));
    if (st.curve > 0) polys = G.bendPolys(polys, st.curve, BED / 2, BED / 2);
    polys = G.simplifyPolys(polys, 0.2);
    state.placedCache = { key: key, polys: polys };
    return polys;
  }

  /* ---------- three.js preview ---------- */
  var renderer, scene, camera, controls, letterGroup = null, stlGroup = null;
  var clipPlane = new THREE.Plane(new THREE.Vector3(0, 0, -1), 1e9);
  var letterMats = [];

  function initThree() {
    var host = document.getElementById("viewport");
    renderer = new THREE.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true });
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
    renderer.localClippingEnabled = true;
    host.appendChild(renderer.domElement);
    scene = new THREE.Scene();
    scene.background = new THREE.Color(0x0e1319);
    scene.fog = new THREE.Fog(0x0e1319, 1400, 3200);
    camera = new THREE.PerspectiveCamera(42, 1, 1, 6000);
    camera.up.set(0, 0, 1);
    camera.position.set(520, -640, 520);
    controls = new THREE.OrbitControls(camera, renderer.domElement);
    controls.target.set(400, 400, 12);
    controls.enableDamping = true;
    controls.dampingFactor = 0.12;
    controls.maxDistance = 3000;

    var amb = new THREE.AmbientLight(0xffffff, 0.55);
    scene.add(amb);
    var hemi = new THREE.HemisphereLight(0xdfefff, 0x30241a, 0.5);
    scene.add(hemi);
    var dir = new THREE.DirectionalLight(0xffffff, 0.95);
    dir.position.set(500, -300, 900);
    scene.add(dir);
    var dir2 = new THREE.DirectionalLight(0xffe0b8, 0.3);
    dir2.position.set(900, 700, 400);
    scene.add(dir2);

    // bed
    var bed = new THREE.Mesh(
      new THREE.PlaneGeometry(BED, BED),
      new THREE.MeshStandardMaterial({ color: 0x18222e, roughness: 0.95 })
    );
    scene.add(bed);
    var grid = new THREE.GridHelper(BED, 80, 0x35506a, 0x223242);
    grid.rotation.x = Math.PI / 2;
    grid.position.set(BED / 2, BED / 2, 0.15);
    grid.material.transparent = true;
    grid.material.opacity = 0.75;
    scene.add(grid);
    var borderPts = [
      new THREE.Vector3(0, 0, 0.3), new THREE.Vector3(BED, 0, 0.3),
      new THREE.Vector3(BED, BED, 0.3), new THREE.Vector3(0, BED, 0.3),
      new THREE.Vector3(0, 0, 0.3)
    ];
    var border = new THREE.Line(
      new THREE.BufferGeometry().setFromPoints(borderPts),
      new THREE.LineBasicMaterial({ color: 0x25b3a0 }));
    scene.add(border);
    stlGroup = new THREE.Group();
    stlGroup.visible = false;
    scene.add(stlGroup);

    onResize();
  }
  window.addEventListener("resize", onResize);
  function onResize() {
    if (!renderer) return;
    var host = document.getElementById("viewport");
    var w = host.clientWidth || 600, h = host.clientHeight || 400;
    renderer.setSize(w, h);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  }

  function applyClip() {
    var z = state.clipZ === null ? 1e9 : state.clipZ;
    clipPlane.constant = z;
  }

  function frameCamera(polys) {
    var bb = G.bboxOfPolys(polys);
    if (!isFinite(bb.minX)) return;
    var cx = (bb.minX + bb.maxX) / 2, cy = (bb.minY + bb.maxY) / 2;
    var diag = Math.max(bb.maxX - bb.minX, bb.maxY - bb.minY, state.P.height);
    controls.target.set(cx, cy, state.P.height / 2);
    var d = diag * 1.15;
    camera.position.set(cx - d * 0.55, cy - d * 0.95, d * 0.75 + state.P.height);
  }

  function shapeFromPoly(poly) {
    var shape = new THREE.Shape();
    poly.outer.forEach(function (p, i) {
      if (i === 0) shape.moveTo(p[0], p[1]); else shape.lineTo(p[0], p[1]);
    });
    shape.closePath();
    poly.holes.forEach(function (hole) {
      var path = new THREE.Path();
      hole.forEach(function (p, i) {
        if (i === 0) path.moveTo(p[0], p[1]); else path.lineTo(p[0], p[1]);
      });
      path.closePath();
      shape.holes.push(path);
    });
    return shape;
  }

  function buildPreview(polys, keepCamera) {
    if (letterGroup) {
      letterGroup.traverse(function (o) {
        if (o.geometry) o.geometry.dispose();
      });
      letterMats.forEach(function (m) { m.dispose(); });
      letterMats = [];
      scene.remove(letterGroup);
    }
    letterGroup = new THREE.Group();
    var P = state.P;
    if (!polys.length) {
      letterGroup.visible = state.source.kind !== "stl";
      scene.add(letterGroup);
      return;
    }

    // slab boundaries (footstep ranges, 0, H)
    var bounds = [0, P.height];
    if (P.footstep.on) {
      [P.footstep.posLow, P.footstep.posHigh].forEach(function (pos) {
        bounds.push(Math.max(0, Math.min(P.height, pos)));
        bounds.push(Math.max(0, Math.min(P.height, pos + P.footstep.thickness)));
      });
    }
    bounds = bounds.filter(function (v, i, a) { return a.indexOf(v) === i; }).sort(function (a, b) { return a - b; });
    var slabs = [];
    for (var bi = 0; bi + 1 < bounds.length; bi++) {
      var z0 = bounds[bi], z1 = bounds[bi + 1];
      if (z1 - z0 < 1e-9) continue;
      var subs = P.slope > 0 ? Math.max(1, Math.ceil((z1 - z0) / 1.5)) : 1;
      for (var si = 0; si < subs; si++) {
        slabs.push([z0 + (z1 - z0) * si / subs, z0 + (z1 - z0) * (si + 1) / subs]);
      }
    }

    var span = (P.passes - 1) * P.passOffset;
    var st = P.style || {};
    var matBody = new THREE.MeshStandardMaterial({ color: 0xff8c42, roughness: 0.55, metalness: 0.05, clippingPlanes: [clipPlane] });
    var matLip = new THREE.MeshStandardMaterial({ color: 0xff6b35, roughness: 0.55, metalness: 0.05, clippingPlanes: [clipPlane] });
    letterMats.push(matBody, matLip);
    var showLines = document.getElementById("chk-layerlines").checked;
    var lineMat = new THREE.LineBasicMaterial({ color: 0xffffff, transparent: true, opacity: 0.16, clippingPlanes: [clipPlane] });
    letterMats.push(lineMat);
    var zs = GC.layerZs(P);
    var lineStep = zs.length > 140 ? 2 : 1;

    slabs.forEach(function (slab) {
      var za = slab[0], zb = slab[1], zm = (za + zb) / 2;
      var layerAtMid = Math.min(zs.length, Math.max(1, Math.round(zm / P.layerH)));
      var isLip = GC.isLipLayer(layerAtMid * P.layerH, P);
      var lean = (P.compensate || 0) + GC.slopeOffset(P, zm);
      var outerOff, innerOff;
      outerOff = lean + P.bead / 2;
      innerOff = lean - span - P.bead / 2 - (isLip ? P.footstep.extension : 0);
      if (st.topLip > 0 && zm > P.height - st.topLipThick) innerOff -= st.topLip;
      if (st.frameLip && zm > P.height - 0.6) outerOff += P.bead;
      if (st.retro && zm <= st.flangeH) outerOff += st.flange;
      var outerSet = G.offsetPolys(polys, outerOff);
      var innerSet = G.offsetPolys(polys, innerOff);
      var band = G.differencePolys(outerSet, innerSet);
      var xShift = st.incline ? st.incline * zm / P.height : 0;
      band.forEach(function (poly) {
        var shape = shapeFromPoly(poly);
        var geo = new THREE.ExtrudeGeometry(shape, { depth: zb - za, bevelEnabled: false });
        geo.translate(xShift, 0, za);
        var mesh = new THREE.Mesh(geo, isLip ? matLip : matBody);
        letterGroup.add(mesh);
      });
      if (st.ribs) {
        GC.ribRects(polys, P, zm).forEach(function (rc) {
          var rshape = new THREE.Shape();
          rshape.moveTo(rc[0], rc[1]); rshape.lineTo(rc[2], rc[1]);
          rshape.lineTo(rc[2], rc[3]); rshape.lineTo(rc[0], rc[3]); rshape.closePath();
          var rgeo = new THREE.ExtrudeGeometry(rshape, { depth: zb - za, bevelEnabled: false });
          rgeo.translate(xShift, 0, za);
          letterGroup.add(new THREE.Mesh(rgeo, matBody));
        });
      }
      if (showLines) {
        // layer lines on the outer surface within this slab
        G.outerRings(outerSet).forEach(function (ring) {
          for (var li = Math.floor(za / P.layerH); li * P.layerH < zb; li++) {
            var idx = li; // zs index = layer number -1
            if (idx < 0 || idx >= zs.length || (idx % lineStep) !== 0) continue;
            var z = zs[idx];
            if (z < za - 1e-9 || z > zb + 1e-9) continue;
            var pts = ring.concat([ring[0]]).map(function (p) { return new THREE.Vector3(p[0] + xShift, p[1], z); });
            var lg = new THREE.BufferGeometry().setFromPoints(pts);
            letterGroup.add(new THREE.Line(lg, lineMat));
          }
        });
      }
    });

    // --- style parts: printed floor/cap, acrylic face, LED, halo, lightbox ---
    function xShiftAt(z) { return st.incline ? st.incline * z / P.height : 0; }
    function solidSlab(polysIn, z0, z1, mat, holesList) {
      polysIn.forEach(function (poly) {
        var shape = shapeFromPoly(poly);
        if (holesList) holesList.forEach(function (h) {
          if (G.pointInRing([h.x, h.y], poly.outer)) {
            var hp = new THREE.Path();
            hp.absarc(h.x, h.y, h.r, 0, Math.PI * 2, true);
            shape.holes.push(hp);
          }
        });
        var geo = new THREE.ExtrudeGeometry(shape, { depth: Math.max(0.01, z1 - z0), bevelEnabled: false });
        geo.translate(xShiftAt(z0), 0, z0);
        letterGroup.add(new THREE.Mesh(geo, mat));
      });
    }
    var matFloor = new THREE.MeshStandardMaterial({ color: 0xd96c27, roughness: 0.7, clippingPlanes: [clipPlane] });
    var matCap = new THREE.MeshStandardMaterial({ color: 0xffa25e, roughness: 0.6, clippingPlanes: [clipPlane] });
    letterMats.push(matFloor, matCap);
    if (st.back === "printed") solidSlab(GC.cavityPolys(polys, P, P.layerH), 0, st.floorH, matFloor, null);
    if (st.face === "printed" && !st.lightbox) {
      solidSlab(GC.cavityPolys(polys, P, Math.max(P.layerH, P.height - P.layerH)), P.height - st.capH, P.height, matCap,
        st.cutout && st.cutout.on ? GC.cutoutHoles(polys, P) : null);
    }
    if (st.face === "acrylic") {
      var leanTop = (P.compensate || 0) + GC.slopeOffset(P, P.height);
      var faceOff = leanTop + P.bead / 2;
      if (st.frameLip) faceOff -= P.bead * 0.6;
      var matFace = new THREE.MeshStandardMaterial({ color: 0x3a7bff, roughness: 0.15, metalness: 0.1, transparent: true, opacity: 0.55, depthWrite: false, clippingPlanes: [clipPlane] });
      letterMats.push(matFace);
      var fz = st.facePos === "back" ? 0 : P.height - (st.topLip > 0 ? st.topLipThick : 0);
      solidSlab(G.offsetPolys(polys, faceOff), fz, fz + 2, matFace, null);
    }
    var ledDepthsP = GC.ledDepths(P);
    if (ledDepthsP.length) {
      var matLed = new THREE.MeshStandardMaterial({ color: 0x06333d, emissive: 0x00e5ff, emissiveIntensity: 1.4, roughness: 0.4, clippingPlanes: [clipPlane] });
      letterMats.push(matLed);
      var zc = st.led === "neon" ? P.height - 2 : P.height * 0.55;
      ledDepthsP.forEach(function (depth) {
        var baseL = (P.compensate || 0) + GC.slopeOffset(P, zc);
        var innerEdgeL = baseL - (span + P.bead / 2);
        var ribOut = G.offsetPolys(polys, innerEdgeL);
        var ribIn = G.offsetPolys(polys, innerEdgeL - depth - P.bead);
        G.differencePolys(ribOut, ribIn).forEach(function (poly) {
          var geo = new THREE.ExtrudeGeometry(shapeFromPoly(poly), { depth: 2.5, bevelEnabled: false });
          geo.translate(xShiftAt(zc), 0, zc);
          letterGroup.add(new THREE.Mesh(geo, matLed));
        });
      });
    }
    if (st.retro) {
      var bbAll = G.bboxOfPolys(polys);
      var haloR = Math.max(bbAll.maxX - bbAll.minX, bbAll.maxY - bbAll.minY) * 0.62;
      var matHalo = new THREE.MeshBasicMaterial({ color: 0x36e2ff, transparent: true, opacity: 0.28, side: THREE.DoubleSide, clippingPlanes: [clipPlane] });
      letterMats.push(matHalo);
      var halo = new THREE.Mesh(new THREE.CircleGeometry(haloR, 48), matHalo);
      halo.position.set((bbAll.minX + bbAll.maxX) / 2, (bbAll.minY + bbAll.maxY) / 2, 0.4);
      letterGroup.add(halo);
    }
    if (st.lightbox) {
      var rDisc = state.layoutWidth / 2 - P.bead;
      var discGeo = new THREE.CylinderGeometry(rDisc, rDisc, st.capH, 72);
      discGeo.rotateX(Math.PI / 2);
      var posA = discGeo.attributes.position;
      var colors = new Float32Array(posA.count * 3);
      var palette = [[0.23, 0.49, 1], [0.94, 0.32, 0.72], [1, 0.55, 0.15], [0.2, 0.9, 0.6]];
      for (var vi = 0; vi < posA.count; vi++) {
        var vx = posA.getX(vi), vy = posA.getY(vi);
        var secIdx = Math.abs(Math.floor((Math.atan2(vy, vx) + Math.PI) / (Math.PI / 2))) % 4;
        var cc = palette[secIdx];
        colors[vi * 3] = cc[0]; colors[vi * 3 + 1] = cc[1]; colors[vi * 3 + 2] = cc[2];
      }
      discGeo.setAttribute("color", new THREE.BufferAttribute(colors, 3));
      var matDisc = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.35, clippingPlanes: [clipPlane] });
      letterMats.push(matDisc);
      var disc = new THREE.Mesh(discGeo, matDisc);
      disc.position.set(BED / 2, BED / 2, P.height - st.capH / 2);
      letterGroup.add(disc);
      if (st.id === "luminoso-avanco") {
        var matRing = new THREE.MeshStandardMaterial({ color: 0x2266ff, emissive: 0x1144aa, emissiveIntensity: 0.7, roughness: 0.3, clippingPlanes: [clipPlane] });
        letterMats.push(matRing);
        var ringM = new THREE.Mesh(new THREE.TorusGeometry(rDisc * 0.55, 2, 10, 64), matRing);
        ringM.position.set(BED / 2, BED / 2, P.height + 1);
        letterGroup.add(ringM);
      }
    }
    if (st.wedge) {
      var bbW2 = G.bboxOfPolys(polys);
      var sMin2 = Math.min(st.wedge * (bbW2.minX - 400), st.wedge * (bbW2.maxX - 400));
      var lift2 = -Math.min(0, sMin2);
      letterGroup.traverse(function (o) {
        if (o.isMesh && o.geometry && o.geometry.attributes.position) {
          var pa = o.geometry.attributes.position;
          for (var i3 = 0; i3 < pa.count; i3++) {
            pa.setZ(i3, pa.getZ(i3) + st.wedge * (pa.getX(i3) - 400) + lift2);
          }
          pa.needsUpdate = true;
          o.geometry.computeVertexNormals();
        }
      });
    }

    // preside + curl loops on first layer
    function flatRings(polysIn) {
      var rings = [];
      polysIn.forEach(function (poly) { rings.push(poly.outer); poly.holes.forEach(function (h) { rings.push(h); }); });
      return rings;
    }
    function loopLines(polysIn, color, z) {
      var m = new THREE.LineBasicMaterial({ color: color, transparent: true, opacity: 0.9, clippingPlanes: [clipPlane] });
      letterMats.push(m);
      flatRings(polysIn).forEach(function (ring) {
        var pts = ring.concat([ring[0]]).map(function (p) { return new THREE.Vector3(p[0], p[1], z); });
        letterGroup.add(new THREE.Line(new THREE.BufferGeometry().setFromPoints(pts), m));
      });
    }
    if (P.preside.on) {
      for (var i = 0; i < P.preside.count; i++) {
        var off = (P.preside.offset - span) - i * P.bead + (P.compensate || 0);
        loopLines(G.offsetPolys(polys, off), 0xffd166, P.layerH);
      }
    }
    if (P.curl.on) loopLines(G.offsetPolys(polys, P.curl.width + (P.compensate || 0)), 0xef476f, P.layerH);
    if (P.bottomFill.gridUsed || P.bottomFill.bottUsed || P.bottomFill.on) {
      var m2 = new THREE.LineBasicMaterial({ color: 0x4cc9f0, transparent: true, opacity: 0.85, clippingPlanes: [clipPlane] });
      letterMats.push(m2);
      zs.forEach(function (z, li) {
        if (z > P.bottomFill.height + 1e-9) return;
        var fillLoops = [];
        if (P.bottomFill.gridUsed) {
          fillLoops = fillLoops.concat(GC.fillGridLoops(polys, P, z, P.bottomFill.feed,
            { distance: P.bottomFill.distance2 || 8, feature: "grid" }));
        }
        if (P.bottomFill.bottUsed || (P.bottomFill.on && !P.bottomFill.gridUsed)) {
          fillLoops = fillLoops.concat(GC.fillHatchLoops(polys, P, z, P.bottomFill.feed,
            { angle: (P.bottomFill.bottAngle != null ? P.bottomFill.bottAngle : 45) + (li % 2 ? 90 : 0),
              distance: P.bottomFill.bottDistance || 10, feature: "bottfill" }));
        }
        fillLoops.forEach(function (loop) {
          var pts = loop.pts.map(function (p) { return new THREE.Vector3(p[0], p[1], z); });
          letterGroup.add(new THREE.Line(new THREE.BufferGeometry().setFromPoints(pts), m2));
        });
      });
    }
    letterGroup.visible = state.source.kind !== "stl";
    scene.add(letterGroup);
    if (!keepCamera) frameCamera(polys);
  }

  /* ---------- letter styles gallery ---------- */
  function applyStyleUI(id, refit) {
    state.P = GC.applyStyle(state.P, id);
    invalidatePlaced();
    document.querySelectorAll(".style-card").forEach(function (c) {
      c.classList.toggle("active", c.dataset.style === id);
    });
    var st = GC.styleById(id);
    var d = document.getElementById("style-desc");
    if (d && st) d.textContent = st.name + " — " + st.desc;
    refreshControls();
    rebuild(!refit);
  }
  function buildStyleGallery() {
    var grid = document.getElementById("style-grid");
    GC.STYLES.forEach(function (st) {
      var b = document.createElement("button");
      b.className = "style-card" + (state.P.style && state.P.style.id === st.id ? " active" : "");
      b.dataset.style = st.id;
      b.innerHTML = "<span class=\"nm\"></span><span class=\"ds\"></span>";
      b.querySelector(".nm").textContent = st.name;
      b.querySelector(".ds").textContent = st.desc;
      b.addEventListener("click", function () { applyStyleUI(st.id, true); });
      grid.appendChild(b);
    });
    var cur = GC.styleById(state.P.style && state.P.style.id);
    var d = document.getElementById("style-desc");
    if (d && cur) d.textContent = cur.name + " — " + cur.desc;
  }

  /* ---------- STL template preview ---------- */
  function loadSTLFile(file) {
    var url = URL.createObjectURL(file);
    new THREE.STLLoader().load(url, function (geo) {
      URL.revokeObjectURL(url);
      while (stlGroup.children.length) {
        var old = stlGroup.children.pop();
        if (old.geometry) old.geometry.dispose();
        stlGroup.remove(old);
      }
      var mat = new THREE.MeshStandardMaterial({ color: 0x9fb4c7, roughness: 0.6, metalness: 0.1 });
      var mesh = new THREE.Mesh(geo, mat);
      stlGroup.add(mesh);
      stlGroup.visible = state.source.kind === "stl";
      if (letterGroup) letterGroup.visible = false;
      geo.computeBoundingBox();
      var bb = geo.boundingBox;
      var size = new THREE.Vector3(); bb.getSize(size);
      var center = new THREE.Vector3(); bb.getCenter(center);
      document.getElementById("stl-info").textContent =
        file.name + " · " + size.x.toFixed(1) + " × " + size.y.toFixed(1) + " × " + size.z.toFixed(1) + " mm — slice di OrcaSlicer (profil Channel Letter).";
      controls.target.copy(center);
      var d = Math.max(size.x, size.y, size.z) * 1.4;
      camera.position.set(center.x - d * 0.6, center.y - d * 0.9, center.z + d * 0.7);
      camera.up.set(0, 0, 1);
    }, undefined, function (err) {
      document.getElementById("stl-info").textContent = "STL gagal dibaca: " + err;
    });
  }

  /* ---------- face SVG export (laser cutting outline) ---------- */
  function faceSVG() {
    var polys = placedPolys();
    if (!polys.length) { alert("Tidak ada kontur huruf."); return; }
    var P = state.P, st = P.style || {};
    var span = (P.passes - 1) * P.passOffset;
    var leanTop = (P.compensate || 0) - (P.slope || 0);
    var faceOff = leanTop + P.bead / 2;
    if (st.frameLip) faceOff -= P.bead * 0.6;
    var facePolys = G.offsetPolys(polys, faceOff);
    var paths = "";
    facePolys.forEach(function (poly) {
      [poly.outer].concat(poly.holes).forEach(function (ring) {
        paths += "M" + ring.map(function (p) { return p[0].toFixed(2) + " " + (800 - p[1]).toFixed(2); }).join("L") + "Z";
      });
    });
    var svg = '<svg xmlns="http://www.w3.org/2000/svg" width="800mm" height="800mm" viewBox="0 0 800 800">' +
      '<path d="' + paths + '" fill="none" stroke="black" stroke-width="0.3"/></svg>';
    download("face-" + sourceLabel() + ".svg", svg, "image/svg+xml");
  }

  /* ---------- stats & warnings ---------- */
  function fmtTime(sec) {
    sec = Math.round(sec);
    var h = Math.floor(sec / 3600), m = Math.floor((sec % 3600) / 60);
    return h > 0 ? (h + "j " + m + "m") : (m + " mnt");
  }
  function updateStats(polys, est) {
    document.getElementById("st-layers").textContent = est.layers;
    var grams = est.filamentMm * Math.PI * Math.pow(state.P.filamentD / 2, 2) * 1.24 / 1000;
    document.getElementById("st-filament").textContent =
      (est.filamentMm / 1000).toFixed(1) + " m · " + grams.toFixed(0) + " g";
    document.getElementById("st-time").textContent = fmtTime(est.estSeconds);
    var bb = G.bboxOfPolys(polys);
    var dims = isFinite(bb.minX)
      ? Math.round(bb.maxX - bb.minX) + " × " + Math.round(bb.maxY - bb.minY) + " × " + fmtVal(state.P.height, 1) + " mm"
      : "–";
    document.getElementById("st-dims").textContent = dims;
    // warnings
    var host = document.getElementById("warnings");
    host.innerHTML = "";
    function warn(msg) {
      var d = document.createElement("div");
      d.className = "warn"; d.textContent = "⚠ " + msg;
      host.appendChild(d);
    }
    if (isFinite(bb.minX)) {
      if (state.P.preside.on && state.P.preside.count > 0) {
        var mgn = state.P.preside.offset;
        if (bb.minX - mgn < 2 || bb.minY - mgn < 2 || bb.maxX + mgn > BED - 2 || bb.maxY + mgn > BED - 2) {
          warn("Frame preside keluar bed — kecilkan jarak frame atau lebar huruf.");
        }
      }
      if (state.P.curl.on && (bb.minX - state.P.curl.width < 0 || bb.minY - state.P.curl.width < 0 || bb.maxX + state.P.curl.width > BED || bb.maxY + state.P.curl.width > BED)) {
        warn("Loop anti-curl keluar bed.");
      }
    }
    if (state.P.footstep.on && (state.P.footstep.posHigh >= state.P.height || state.P.footstep.posLow >= state.P.height)) {
      warn("Posisi pangkon di luar tinggi huruf — pangkon atas/bawah tidak akan terbentuk.");
    }
    if (state.P.slope > 0 && state.P.slope > state.P.height * 0.2) {
      warn("Kemiringan besar: huruf menyusut kuat di puncak. Periksa preview.");
    }
  }

  /* ---------- rebuild plumbing ---------- */
  var rebuildTimer = null, lastPolys = null;
  function scheduleRebuild() {
    if (rebuildTimer) clearTimeout(rebuildTimer);
    rebuildTimer = setTimeout(function () { rebuild(true); }, 90);
  }
  function rebuild(keepCamera) {
    var polys = placedPolys();
    lastPolys = polys;
    var est = GC.estimate(polys, state.P);
    buildPreview(polys, keepCamera);
    updateStats(polys, est);
    applyClip();
    simpleBound.forEach(function (s) { s.show(); });
    postToBridge();
  }

  /* ---------- ZCCAD bridge sync (live dari GcodePara.ini) ---------- */
  var sync = { on: false, timer: null, lastMtime: 0, applying: false, writeTimer: null, write: false, connected: false };
  var BRIDGE = "http://127.0.0.1:8766/api/params";
  function setSyncStatus(kind, msg) {
    var st = document.getElementById("sync-status");
    var tx = document.getElementById("sync-text");
    if (!st || !tx) return;
    st.className = kind === "live" ? "live" : (kind === "error" ? "error" : "");
    tx.textContent = msg;
  }
  function applyRemoteParams(sections) {
    sync.applying = true;
    state.P = GC.paramsFromINI(sections);
    refreshControls();
    rebuild(true);
    sync.applying = false;
  }
  function postToBridge() {
    if (!sync.on || !sync.write || sync.applying) return;
    if (sync.writeTimer) clearTimeout(sync.writeTimer);
    sync.writeTimer = setTimeout(function () {
      fetch(BRIDGE, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ sections: GC.sectionsFromParams(state.P, sourceLabel() + ".dxf") })
      }).then(function (r) { return r.json(); }).then(function (data) {
        if (data && data.mtime) sync.lastMtime = data.mtime; // jangan pantulkan tulisan sendiri
      }).catch(function () { setSyncStatus("error", "bridge mati — jalankan bridge/start-bridge.bat"); });
    }, 600);
  }
  function pollBridge() {
    if (!sync.on) return;
    fetch(BRIDGE, { cache: "no-store" })
      .then(function (r) { if (!r.ok) throw new Error("http " + r.status); return r.json(); })
      .then(function (data) {
        sync.connected = true;
        if (data.mtime && data.mtime !== sync.lastMtime) {
          sync.lastMtime = data.mtime;
          applyRemoteParams(data.sections);
        }
        var t = new Date(data.mtime * 1000);
        var hh = ("0" + t.getHours()).slice(-2), mm = ("0" + t.getMinutes()).slice(-2), ss = ("0" + t.getSeconds()).slice(-2);
        setSyncStatus("live", "LIVE ZCCAD · INI " + hh + ":" + mm + ":" + ss);
      })
      .catch(function () {
        sync.connected = false;
        setSyncStatus("error", "bridge mati — jalankan bridge/start-bridge.bat");
      });
  }
  function setSyncOn(on) {
    sync.on = on;
    var btn = document.getElementById("btn-sync");
    if (btn) btn.classList.toggle("active", on);
    if (on) {
      sync.lastMtime = 0; // paksa aplikasi pertama
      pollBridge();
      sync.timer = setInterval(pollBridge, 800);
      setSyncStatus("error", "menghubungkan ke bridge…");
    } else {
      if (sync.timer) clearInterval(sync.timer);
      sync.timer = null;
      setSyncStatus("", "sync mati");
    }
  }

  /* ---------- exports ---------- */
  function download(name, text, mime) {
    var blob = new Blob([text], { type: mime || "text/plain" });
    var a = document.createElement("a");
    a.href = URL.createObjectURL(blob);
    a.download = name;
    document.body.appendChild(a);
    a.click();
    setTimeout(function () { URL.revokeObjectURL(a.href); a.remove(); }, 400);
  }
  function safeName(s) {
    return (s || "letter").replace(/[^a-zA-Z0-9_-]+/g, "-").replace(/^-+|-+$/g, "") || "letter";
  }
  function sourceLabel() {
    return state.source.kind === "dxf" ? safeName(state.source.dxfName.replace(/\.dxf$/i, "")) : safeName(state.source.text);
  }

  /* ---------- wiring ---------- */
  function init() {
    initThree();
    buildControls();
    buildStyleGallery();
    // font select
    var sel = document.getElementById("in-font");
    LITCAD_FONTS.forEach(function (f, i) {
      var opt = document.createElement("option");
      opt.value = i; opt.textContent = f.name;
      sel.appendChild(opt);
    });
    sel.addEventListener("change", function () {
      state.source.fontIdx = parseInt(sel.value, 10);
      state.source.customFont = null;
      invalidatePlaced();
      rebuild(false);
    });
    document.getElementById("in-fontfile").addEventListener("change", function (ev) {
      var file = ev.target.files[0];
      if (!file) return;
      file.arrayBuffer().then(function (buf) {
        try {
          state.source.customFont = opentype.parse(buf);
          state.source.customName = file.name;
          invalidatePlaced();
          rebuild(false);
        } catch (e) { alert("Font tidak terbaca: " + e.message); }
      });
    });
    document.getElementById("in-text").addEventListener("input", function (ev) {
      state.source.text = ev.target.value.toUpperCase();
      invalidatePlaced();
      scheduleRebuild();
    });
    // source tabs
    document.querySelectorAll(".tab").forEach(function (tab) {
      tab.addEventListener("click", function () {
        document.querySelectorAll(".tab").forEach(function (t) { t.classList.remove("active"); });
        tab.classList.add("active");
        state.source.kind = tab.dataset.source;
        document.getElementById("src-text").hidden = state.source.kind !== "text";
        document.getElementById("src-dxf").hidden = state.source.kind !== "dxf";
        document.getElementById("src-stl").hidden = state.source.kind !== "stl";
        invalidatePlaced();
        rebuild(false);
      });
    });
    // dxf input + drop
    document.getElementById("in-dxffile").addEventListener("change", function (ev) {
      if (ev.target.files[0]) loadDXFFile(ev.target.files[0]);
    });
    var dz = document.getElementById("dropzone");
    var dzStl = document.getElementById("dropzone-stl");
    var vp = document.getElementById("viewport");
    document.getElementById("in-stlfile").addEventListener("change", function (ev) {
      if (ev.target.files[0]) loadSTLFile(ev.target.files[0]);
    });
    [dz, dzStl, vp].forEach(function (el) {
      el.addEventListener("dragover", function (e) { e.preventDefault(); dz.classList.add("drag"); dzStl.classList.add("drag"); });
      el.addEventListener("dragleave", function () { dz.classList.remove("drag"); dzStl.classList.remove("drag"); });
      el.addEventListener("drop", function (e) {
        e.preventDefault(); dz.classList.remove("drag"); dzStl.classList.remove("drag");
        var f = e.dataTransfer.files && e.dataTransfer.files[0];
        if (!f) return;
        if (/\.stl$/i.test(f.name)) loadSTLFile(f);
        else loadDXFFile(f);
      });
    });
    document.getElementById("chk-layerlines").addEventListener("change", function () { scheduleRebuild(); });
    document.getElementById("btn-sync").addEventListener("click", function () { setSyncOn(!sync.on); });
    document.getElementById("chk-syncwrite").addEventListener("change", function (ev) {
      sync.write = ev.target.checked;
      if (sync.write) postToBridge();
    });
    // presets
    document.querySelectorAll("#preset-chips .chip").forEach(function (chip) {
      chip.addEventListener("click", function () {
        document.querySelectorAll("#preset-chips .chip").forEach(function (c) { c.classList.remove("active"); });
        chip.classList.add("active");
        state.P = GC.applyPreset(state.P, chip.dataset.preset); // preset baru + style aktif tetap dipakai
        refreshControls();
        scheduleRebuild();
      });
    });
    // exports
    document.getElementById("btn-face").addEventListener("click", function () { faceSVG(); });
    document.getElementById("btn-gcode").addEventListener("click", function () {
      if (state.source.kind === "stl") { alert("Mode Template STL hanya preview. Slice part ini di OrcaSlicer dengan profil Channel Letter (docs/12)."); return; }
      var polys = placedPolys();
      var out = GC.emitGcode(polys, state.P);
      download("litcad-" + sourceLabel() + "-" + state.P.height + "mm.gcode", out.gcode);
    });
    document.getElementById("btn-ini").addEventListener("click", function () {
      download("GcodePara.ini", GC.emitINI(state.P, sourceLabel() + ".dxf"));
    });
    document.getElementById("btn-png").addEventListener("click", function () {
      renderer.render(scene, camera);
      var a = document.createElement("a");
      a.href = renderer.domElement.toDataURL("image/png");
      a.download = "litcad-studio-preview.png";
      a.click();
    });
    var qp = new URLSearchParams(window.location.search);
    if (qp.get("preset") && GC.PRESETS[qp.get("preset")]) {
      state.P = GC.applyPreset(state.P, qp.get("preset"));
      document.querySelectorAll("#preset-chips .chip").forEach(function (c) {
        c.classList.toggle("active", c.dataset.preset === qp.get("preset"));
      });
      refreshControls();
    }
    if (qp.get("text")) {
      state.source.text = qp.get("text").toUpperCase();
      document.getElementById("in-text").value = state.source.text;
      invalidatePlaced();
    }
    if (qp.get("style") && GC.styleById(qp.get("style"))) applyStyleUI(qp.get("style"), false);
    rebuild(false);
    if (qp.get("sync") === "1") setSyncOn(true);
    (function animate() {
      requestAnimationFrame(animate);
      controls.update();
      renderer.render(scene, camera);
    })();
  }

  function loadDXFFile(file) {
    file.text().then(function (text) {
      try {
        var res = DXF.parseDXF(text);
        if (!res.polys.length) {
          document.getElementById("dxf-info").textContent =
            "Tidak ada loop tertutup terbaca. " + (res.warnings.join(" ") || "");
          return;
        }
        state.source.dxfPolys = res.polys;
        state.source.dxfName = file.name;
        var bb = res.bbox;
        if (bb) {
          var w = bb.maxX - bb.minX;
          state.layoutWidth = Math.round(Math.max(60, Math.min(780, w)));
        }
        document.getElementById("dxf-info").textContent =
          file.name + " · " + res.polys.length + " kontur · " +
          (bb ? Math.round(bb.maxX - bb.minX) + "×" + Math.round(bb.maxY - bb.minY) + " mm asli" : "") +
          (res.warnings.length ? " · " + res.warnings.join(" ") : "");
        invalidatePlaced();
        rebuild(false);
      } catch (e) {
        document.getElementById("dxf-info").textContent = "DXF gagal dibaca: " + e.message;
      }
    });
  }

  init();
})();
