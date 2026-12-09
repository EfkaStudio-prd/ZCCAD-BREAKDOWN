# 13 — LitCAD Studio: slider UI with live 3D preview

Date: 2026-12-09. Deliverable: [`../litcad-studio/`](../litcad-studio/)
— a self-contained web app (`index.html`, no server/network needed)
that replaces the LitCAD WinForms UI with slider + numeric-input
controls, a live Three.js 3D preview, DXF/text/font sources, and
LitCAD-dialect G-code + INI export. User guide:
[`../litcad-studio/README.md`](../litcad-studio/README.md).

## 1. Why this exists

The original UI (screenshot in `docs/zccad-ui-observation-2026-11-18.md`)
requires a dongle/licence, exposes 230 raw INI fields, and gives no
3D feedback before export. The owner asked for a friendly
letter-sign-generator UI (concept reference: letramaker.comunicacao3d.com):
drag-only sliders mirrored by typeable numbers, with the 3D shell
updating live. All controls map 1:1 to proven INI keys
(`samples/template-gcode/`), so a job designed here prints with the
proven process (docs/12 covers the OrcaSlicer translation; this app
goes directly to the machine in LitCAD dialect).

## 2. Architecture

| File | Role |
|---|---|
| `index.html`, `css/style.css` | Dark single-page shell: source card, generated param groups, viewport, stats bar, warnings |
| `js/app.js` | UI binding (range⇄number sync), source handling (text/font/DXF), Three.js Z-up preview (slab-extruded wall bands via Clipper difference, layer lines, preside/curl/fill overlays, bed 800×800, Z clip plane), stats/warnings, exports, PNG screenshot |
| `js/geometry.js` | Polygon model `{outer, holes[]}` (CCW outers / CW holes, mm). ClipperLib offset (jtRound, 0.05 mm arc tol), union, difference, nesting classification, simplify, bbox/perimeter. Dual browser/Node |
| `js/dxf.js` | ASCII DXF parser: LINE, LWPOLYLINE (bulge arcs), POLYLINE/VERTEX, ARC, CIRCLE, ELLIPSE, SPLINE (de Boor sampling, rational weights, Catmull-Rom fallback for fit-only), one-level BLOCKS+INSERT, $INSUNITS→mm, endpoint chaining + nesting classify + union clean-up |
| `js/gcode.js` | Clean-room engine: `layerZs`, `isLipLayer`, `passCenters`, `buildLoops`, LitCAD-dialect emitter, perimeter-based live `estimate()`, INI emitter. Dual browser/Node |
| `js/fonts.js` | 4 OFL display fonts embedded base64 (sources in `fonts/`) so `file://` works |
| `vendor/` | three r128 + OrbitControls, ClipperLib 6.4.2, opentype.js 1.3.4 (`NOTICE-vendor.txt`) |
| `tests/run-tests.js` | 46 Node assertions (see §4) |
| `bridge/watch_ini.py` (+ `start-bridge.bat`) | ZCCAD INI live-sync bridge: serves `GcodePara.ini` as JSON on 127.0.0.1:8766 (GET), accepts partial section updates (POST, latin-1 byte-preserving, `.bridge-backup` before first write). Studio polls it when **Sync ZCCAD** is on (§7) |

Preview geometry is slab-based: height is split at footstep
boundaries (and subdivided when side slope > 0); each slab extrudes
`difference(offset(+outer), offset(−inner))` with
ExtrudeGeometry, so pangkon ledges and taper appear as real steps.
Statistics come from `gcode.js` perimeters (pass offsets cached at
0.05 mm quantization), not from the preview mesh.

## 3. Toolpath semantics replicated (from proven G-code)

- Layer Z: 0.3, 0.6, … while `z < height + layerH` → 51 layers @15 mm,
  84 @25 mm (matches `Advertisingfix`/`T` exactly).
- Wall passes: centreline offsets `compensate − slope·z/H − k·offset`
  (reverse print flips the sign); E/mm =
  `bead³ / (2.4010421189752496 · filamentD³)` — width-dependent,
  layer-height-independent, verbatim from `getCurGlueDistance`.
- Pangkon lips: layers whose *bottom* `zb ∈ [pos, pos+thickness)`
  (25 mm preset → Z 8.4–9.0 & 22.5–23.1; 15 mm → 2.4 & 12.9, verified
  against `T.gcode`/`Advertisingfix.gcode`); extra passes every
  0.6 mm (`dbGlueOffsetXY`) toward the cavity until the lip band
  edge reaches `span + bead/2 + extension` (`dbWidth`) — reproduces
  the measured pass counts (25 mm: 5 lip passes, band 6.0 mm;
  15 mm: 3 lip passes).
- Preside loops (`calculatePreSide`) at layer 1, outermost first:
  union-outline offsets at `offset − span − i·bead` (see §5).
- Anti-curl loop: full contour set offset `+dbCurlWidth`, layer 1.
- Header/footer byte-structure of proven output (220 °C params,
  E∓85 @F1200/F1500, `E-42.5` switch retract, prime `E8` blob,
  layer-end `G1 F3600 E−3`, park X750 Y750, `M104 S30` cooldowns).
- Bottom fill grid (optional, default off): crosshatch scanline
  spans clipped to the cavity at `dbDistance`, first
  `dbHeight` millimetres. Proven INIs enable the section yet emit no
  grid (no floor object selected) — faithful default is off.

## 4. Verification

`node tests/run-tests.js` — **46 passed, 0 failed** (incl. INI
round-trip `emitINI → paramsFromINI` and partial-INI defaults):

- Offset direction with holes (outer shrinks, hole grows).
- All 4 bundled fonts: "Ag" → counters preserved (Archivo Black
  A:1 hole, g:2 holes; Bebas A counter < 1 mm² at test scale is
  dropped by the 0.004 mm² noise filter — known minor).
- `sign.dxf` (4 SPLINEs, degree 3): 4 polys, bbox 692.76 × 198.92 mm
  vs header EXTMIN/MAX 693.06 × 199.01 mm (±0.3 mm sampling).
- T-prism + `frame25` preset → G-code: 84 layers, lip layers exact,
  header/park strings exact, filament 32060 mm vs LitCAD 32498 mm
  (−1.3 %), E/mm exact on 2196 long segments (0 bad).
- Box + `fix15`: 51 layers, lips [2.4, 12.9].
- INI export contains all key sections/values for the 25 mm preset.

Cross-checked with `tools/verify_orca_gcode.py` on the generated
T.gcode: layers/Z, temps, E/mm median 0.134286, travel F18000 —
all identical; body XY/layer 2538 vs 2540 mm; first layer
5252 vs 6123 mm (preside approximation, §5).

Browser check: headless Chrome screenshot (local HTTP) renders the
app correctly — sliders/numbers in sync (600 mm width), SIGN shell
with cavity, preside loops, stats 84 layers · 116.1 m · 346 g ·
5j15m · 600×161×25 mm.

## 5. Deviations from LitCAD (honest list)

1. **Preside frame**: LitCAD traces per-contour offset paths
   (dense, length 1232 mm for the T at nominal 15 mm — implying
   ~13.2 mm centreline gap from pass 1, not a plain union offset).
   Studio uses union-outline offsets at `offset − span − i·bead`.
   First-layer XY −14 %, total filament −1.3 % on the T test.
   Cosmetic (sacrificial frame); bed-margin warning covers fit.
2. **Travel ritual** shortened (LitCAD repeats Z/XY moves and adds
   a no-E `G1` positioning move). Motion-equivalent.
3. **Pass order** outer→inner per layer (LitCAD order varies by
   branch; top-layer evidence suggests inner→outer in places).
   No effect on geometry/stats.
4. **Bottom fill** is a real crosshatch grid implementation where
   LitCAD's proven outputs show none (§3). Default off.
5. **Bebas Neue 'A' counter** may vanish at small sizes (noise
   filter). Archivo Black/Bungee/Titan One unaffected.
6. Preview layer lines are slab-boundary approximations under
   slope (subdivided ≤1.5 mm slabs); the G-code itself is exact
   per layer.

## 6. Not covered (future work)

- Multi-colour zones (`colorControl` > 1), panel/flower fill,
  surround side, connect-word bridges, baseplate fetch — all
  inactive in proven pairs; see `docs/11-gaps-and-open-questions.md`.
- Nesting/layout of multiple words, DXF layers filtering,
  SVG import (DXF covers the proven workflow).
- Physical first-print validation of Studio-generated G-code
  (T-test equivalence is static; run one 15 mm job and compare
  against `Advertisingfix.gcode` behaviour on the machine).

## 7. Live sync from the original ZCCAD (bridge)

The owner asked for preview *inside* the original software
("modifikasi langsung dari softwarenya"). The protected binary
(Virbox Protector 3 + SuperDog dongle, `docs/05`) cannot be safely
UI-patched — editing it risks breaking licence/protection checks.
Instead Studio mirrors ZCCAD's own parameter file live:

- Decompiled evidence: `OutKF.writeGcodePara()` writes
  `Application.StartupPath + "\GcodePara.ini"` (the vendor `S528`
  folder); it is called from the get-path thread
  (`thread_pro_func`: `TextComponentGet()` → `writeGcodePara()` →
  compute) and from Save/parameter-apply handlers. So a value
  typed in ZCCAD reaches disk when the user clicks **get path**
  or **Save** there.
- `bridge/watch_ini.py` (stdlib only) serves that file:
  `GET /api/params` → `{mtime, sections}` (CORS `*`),
  `POST /api/params {sections}` merges partial updates
  byte-preserving (latin-1; `.bridge-backup` once per file).
- Studio **Sync ZCCAD** (or `?sync=1`) polls every 800 ms,
  applies `paramsFromINI` (both compensate spellings handled,
  clamped), refreshes all sliders and rebuilds the preview with
  camera kept; header shows `LIVE ZCCAD · INI hh:mm:ss`.
  Optional **Tulis balik ke INI** posts `sectionsFromParams`
  (debounced) back; own-write echoes are suppressed via mtime.
- Verified: bridge curl test on a *copy* of the vendor INI
  (GET 25/3/18000 → POST `dbHeightShell=33` → file + GET updated,
  vendor original untouched), and a headless-Chrome screenshot
  (`litcad-studio/preview-sync.png`) with sync applied from an INI
  edited to height 40 / 1 pass — badge LIVE, sliders at 40/1,
  preview rebuilt (134 layers, 600×161×40 mm).

Workflow that results: edit numbers in ZCCAD as before → click
get path → watch the Studio preview change. Studio sliders can
also drive ZCCAD's INI when write-back is enabled.
