# 12 — LitCAD/ZCCAD settings translated to OrcaSlicer profiles

Date: 2026-12-09. Status: **installed into the live OrcaSlicer user
profile and verified by headless CLI slices** (stock OrcaSlicer
2.5.0-dev, no fork). This document maps every proven LitCAD parameter
to its OrcaSlicer equivalent, records the calibration that makes
Orca's extrusion match LitCAD's, and lists the features that have no
Orca equivalent (they must be modelled into the 3D file instead).

User-facing quick start: [`../orca-profiles/README.md`](../orca-profiles/README.md).
Golden G-code/INI pairs used as source of truth:
[`../samples/template-gcode/`](../samples/template-gcode/).

## 1. Proven source pairs

| LitCAD profile (INI) | Proven G-code | Shell height | Wall passes (`iThichnessCount`) | Footstep Z | Travel (`iSpeedIdle`) |
|---|---|---|---|---|---|
| `fix.ini` | `Advertisingfix.gcode` | 15 mm | 1 | 2.4, 12.9 (1 layer each) | 12000 (200 mm/s); G-code travels at 18000 — see §5 |
| `listsamping.ini` | `ListSampingfix.gcode` | 15 mm | 1 | 2.4, 12.9 | 12000 |
| `FRAME INFINITY .ini` = live `config/GcodePara.ini` | `T.gcode` | 25 mm | 3 @ offset 0.9 | 8.4–9.0, 22.5–23.1 (3 layers each) | 18000 (300 mm/s) |
| screenshot (this machine, 2026-12-09) | — | 25 mm | 3 @ 0.9 | 8 / 22 | 18000 |

Common proven values in all three pairs: layer height **0.3 mm**
(`dbHeightLayer`), bead/wall width **1.2 mm** (`dbThicknessOrigin`,
`dbGlueWidth`), knife width 0.4 mm (acrylic tool — not extrusion),
temps **220 °C** on T0/T1 (`iT0`/`iT1`), work speed 3000 mm/min,
first-layer speed 1260 mm/min, filament 1.75 mm (`dbStuffWidth`),
toolchange retract/prime 85 mm (`dbDisColorBack`).

`KITAKITAFIX_RE.ini` is a reconstruction (see its README) — it agrees
with `fix.ini` on all shell parameters and is not used as a separate
source here.

## 2. What was installed

Live location: `%APPDATA%\OrcaSlicer\user\default\` (originals backed
up to `orca-profiles/original/` in this repo).

| File | Change |
|---|---|
| `machine/Iguana 800 - 1.2 Nozzle.json` | Start/end G-code temperatures 230 → **220 °C**; retract feeds F1800 → **F1200** (20 mm/s). Everything else (800×800×65, 3× 1.2 mm nozzles, 85 mm toolchange retract, park X750 Y750) unchanged. |
| `filament/Iguana PLA @Iguana.json` | Nozzle temps 230 → **220/220**; **flow calibration** below; volumetric cap 2 → **20 mm³/s**; density 1.24; zero travel retraction (LitCAD never retracts between loops); Z-hop 0.3. |
| `process/0.30mm Channel Letter @Iguana.json` | Rewritten as the faithful **25 mm / 3-wall** profile (keeps the existing preset name + `setting_id`, and remains the machine `default_print_profile`). |
| `process/0.30mm Channel Letter 15mm 1-Wall @Iguana.json` | **New**: faithful 15 mm / 1-wall profile. |
| `process/0.40mm General 3D @Iguana.json` | **Untouched** (verified byte-identical). Use it with the Iguana PLA filament for solid parts; with Generic PLA it inherits that filament's 2 mm³/s cap and prints ~6 mm/s (see §4). |

Pairing (important): Channel Letter processes need the
**Iguana PLA @Iguana** filament — flow, volumetric cap and
zero-retraction live there. Generic PLA @System will slice, but at
the wrong extrusion amount and crawled speeds.

## 3. Extrusion calibration (why flow = 0.948073)

LitCAD computes E per mm from a cubic bead model
(`docs/03-gcode-engine.md` §4):

```
E/mm = bead^3 / (2.4010421189752496 * filament^3)
     = 1.2^3 / (2.4010421189752496 * 1.75^3) = 0.1342857142857
```

independent of layer height. Measured in all three proven G-codes:
median **0.134286 E/mm** on every feature.

OrcaSlicer at `filament_flow_ratio = 1`, line width 1.2, layer 0.3
measured (headless slice, outer-wall segments > 5 mm):

```
E/mm = 0.141640620      (its internal area factor is ~0.94633 × rect)
flow_ratio = 0.1342857142857 / 0.141640620 = 0.948073
```

After setting `filament_flow_ratio = "0.948073"`, verification
slices measure **0.134286 E/mm on Outer wall, Inner wall, Brim and
Skirt** — identical to LitCAD at 6-decimal precision (script:
`tools/verify_orca_gcode.py`).

Volumetric cap: LitCAD deposits cross-section
0.134286 × π·1.75²/4 = 0.323 mm², i.e. 16.2 mm³/s at 50 mm/s walls.
Generic PLA @System caps `filament_max_volumetric_speed` at 2,
which throttles every feature to F352 (5.87 mm/s) in Orca. The
Iguana filament therefore sets **20 mm³/s** (≈59 mm/s ceiling at
this bead — above the proven 50, below anything risky).

## 4. Parameter mapping (LitCAD INI → Orca)

Speeds: LitCAD stores mm/min; Orca stores mm/s (= ÷60).

| Orca key | 25 mm value | 15 mm value | LitCAD source | Notes / deviation |
|---|---|---|---|---|
| `layer_height`, `initial_layer_print_height` | 0.3 / 0.3 | 0.3 / 0.3 | `dbHeightLayer` | LitCAD always emits ceil(height/0.3) layers (51 for 15 mm, 84 for 25 mm); Orca floors (50 / 83) → −0.3 mm. Scale model Z +0.3 mm if exact LitCAD height matters. |
| `line_width` + all feature widths | 1.2 | 1.2 | `dbThicknessOrigin`, `dbGlueWidth` | See wall-band note below. |
| `wall_loops` | **3** | **1** | `iThichnessCount` | Orca band = 3×1.2 = **3.6 mm** vs LitCAD 3 passes @0.9 spacing = **3.0 mm** (+0.6 mm). Mass/E-per-pass faithful; for nominal 3.0 mm band set `inner_wall_line_width = 0.9` (≈19 % less filament/layer, inner passes then under-extrude vs LitCAD's width-independent formula). |
| `bottom_shell_layers/thickness` | 0 / 0 | 0 / 0 | `bottomFill` | `bUsed=True` in `fix.ini`, yet proven G-code layers 2–4 are pure body (identical XY every layer) — the grid never appears without a floor object. Faithful = open bottom. For a closed floor: set layers 4 / thickness 1.2. |
| `top_shell_layers/thickness` | 0 / 0 | 0 / 0 | (open channel letter) | Acrylic face is a separate part, as in LitCAD. |
| `sparse_infill_density` | 0% | 0% | — | Shell only, like LitCAD. |
| `outer_wall_speed`, `inner_wall_speed` | 50 | 50 | `iSpeedWork` 3000 | Verified F3000. |
| `initial_layer_speed`, `initial_layer_infill_speed` | 21 | 21 | `iSpeedFirstLayer` 1260 | Verified F1260 on first-layer walls + brim. |
| `top_surface_speed`, `internal_solid_infill_speed`, `sparse_infill_speed` | 40 | 40 | 2400 mm/min family (`footStep`, `surroundSide`, `panelFill`) | Inert (shells/infill off); kept for consistency. |
| `travel_speed` | **300** | **200** | `iSpeedIdle` 18000 / 12000 | Verified F18000 / F12000. Anomaly: `Advertisingfix.gcode` travels at 18000 although `fix.ini` says 12000 (`listsamping.ini` pair is consistent at 12000). 200 is the INI value; raise to 300 if desired — both are machine-proven. |
| `enable_support`, `spiral_mode` | 0 / 0 | 0 / 0 | — | Discrete layers with fixed seam, not vase mode. |
| `enable_prime_tower` | 0 | 0 | single printing tool | Prime/purge is the 85 mm move in machine start G-code. |
| `seam_position` | aligned | aligned | fixed seam per contour | `seam_wall.csv`: seam XY identical on all 51 layers. |
| `wall_generator` | classic | classic | fixed offset passes | Arachne (inherited default) varies width in thin strokes; LitCAD passes are fixed-width offsets. |
| `skirt_loops/distance/height` | 2 / 15 / 1 | 2 / 15 / 1 | `iNumPreSide` / `dbOffsetPreSide` ("around") | Preside frame ≈ skirt. Measured effective gap from model edge: Orca ≈18.5 mm (15 + brim 3 + bead) vs LitCAD T.gcode ≈12.6 mm. Keep ≥20 mm bed margin around the part or reduce `skirt_distance`. Orca prints skirt at F3000; LitCAD preside at F1260 (deviation, harmless waste frame). |
| `brim_type/width` | outer_only / 3 | outer_only / 3 | `preventCurl` (`dbCurlWidth` 3, outer) | Curl loop ≈ brim. Measured: LitCAD curl centreline 3.0 mm beyond pass-1 centreline; Orca brim extends ≈2.4–3 mm beyond model edge. Printed at F1260 like LitCAD. |
| machine start/end G-code | 220 °C, E∓85 @F1200/F1500 | same | `iT0/iT1`, `dbDisColorBack` 85, `iSpeedColorBack` 1200 | Byte-identical structure to the user's previous start/end except temps and retract feed. Fan: Orca emits `M106 S0` after start, `S255` from first layer (`fan_min 100`); LitCAD holds S255 throughout. |
| filament retraction | length 0, 20 / 25 mm/s | same | (none in LitCAD body) | Zero mid-print retracts verified (no negative-E moves in body). Toolchange 85 mm stays in start/end G-code. |
| `filament_z_hop` | 0.3 | 0.3 | travel Z +0.3 in tails | Minor. |

### No Orca equivalent — model-side or inactive

| LitCAD feature | Proven behaviour | Orca handling |
|---|---|---|
| `footStep` (pangkon) | Inward ledge passes (spacing 0.6 mm) at fixed Z, speed 2400 (15 mm) / 1800 (25 mm). 25 mm: Z 8.4–9.0 & 22.5–23.1, band grows 3.0 → 6.0 mm. 15 mm: Z 2.4 & 12.9, 1 layer each. | **None.** Model the ledge into the STL (narrow the cavity by the protrusion at those Z ranges), or accept a plain shell. Profile cannot add it. |
| `surroundSide` | `bUsedFlat/bUsedSharp = False` in all proven INIs | Inactive; nothing to map. |
| `panelFill` | `bUsedFill=False` (`bLineSide=True` = the wall itself) | Inactive. |
| `colorControl` zones | Single zone (`iLayerNum=1`, tool 3 = T2 replies) in proven pairs | Multi-colour by height = Orca filament painting (separate workflow, not in these profiles). |
| `connectWord`, `baseplateGet` | Off in proven INIs | Model-side (bridges/baseplate geometry). |
| `dbWidthKnife` 0.4 ("knife width") | Acrylic cutting tool width | No extrusion meaning; ignore in Orca. |
| `dbWidthSide/dbHeightTop/dbHeightLow` (oblique/panel/bottom) | 0 = straight wall | `wall_generator classic` straight walls match. |
| `dbThicknessCompensate` 0 ("wall compensate") | 0 in proven INIs | Orca `xy_contour_compensation` exists (=0 default). Set there if ever needed. |
| `ThousandColor`, `surfaceCalculate`, `boardCompensate` | Absent/off in proven template INIs | Out of scope; see `docs/11-gaps-and-open-questions.md`. |

## 5. Verification (headless CLI slices, 2026-12-09)

Method: `orca-slicer.exe --slice=1 --datadir <Roaming\OrcaSlicer>
--outputdir <dir> --logfile <log> --load-settings machine.json;process.json
--load-filaments filament.json model.stl` (Windows .bat wrapper).
CLI quirks found: `--slice` needs `=1`; preset resolution is by
basename in the loaded bundle from `--datadir`; user presets whose
`compatible_printers` lists the printer **by name** fail CLI
compatibility (`process not compatible with printer`, exit −17) —
hence `compatible_printers: []` in the installed profiles (GUI shows
them for all printers; there is one printer). GUI-created presets
with named compatibility still work in the GUI as before.

Test models: `T25.stl` (T prism 176×253×25 mm matching `T.gcode`
pass-1 centreline expanded 0.6 mm) and `Box15.stl` (120×60×15 mm).
Analyser: `tools/verify_orca_gcode.py`.

| Metric | V1 Orca 25 mm/3-wall | LitCAD `T.gcode` | V2 Orca 15 mm/1-wall | LitCAD `Advertisingfix.gcode` |
|---|---|---|---|---|
| Layers (Z max) | 83 (24.9) | 84 (25.2) | 50 (15.0) | 51 (15.3) |
| Body XY/layer median | 2533 mm | 2540 mm | 355 mm (box) | 1743 mm (word) |
| First layer XY | 6029 mm | 6123 mm | 2042 mm (box) | 7100 mm (word) |
| E/mm (all wall types) | **0.134286** | 0.134286 | **0.134286** | 0.134286 |
| Wall / first / travel feeds | F3000 / F1260 / F18000 | F3000 / F1260 / F18000 | F3000 / F1260 / F12000 | F3000 / F1260 / F18000* |
| Temps | 220 (no 230 anywhere) | 220 | 220 | 220 |
| Mid-print retracts | none | none | none | none |
| Filament total | 28705 mm | 32498 mm (incl. pangkon ≈3320 mm) | 2611 mm (box) | 14233 mm (word) |
| Outer-wall centreline bbox (T) | X312.47…487.53 | X312.47…487.53 (pass 1) | — | — |
| Wall band | 3.6 mm | 3.0 mm | 1.2 mm | 1.2 mm |
| Estimated time | 1 h 15 m | ≈1 h 25 m ideal (no accel.) | 7 m 39 s (box) | — |

\* `Advertisingfix.gcode` travel anomaly noted in §4.

Regression: `0.40mm General 3D` + Generic PLA still slices normally
(38 layers on the 15 mm box); its only behavioural change is the
machine start now heats to 220 °C instead of 230 °C.

## 6. Using 3D files (the point of this translation)

1. Restart OrcaSlicer so it reloads the updated presets from disk.
2. Printer: **Iguana 800 - 1.2 Nozzle**. Filament: **Iguana PLA
   @Iguana**. Process: **0.30mm Channel Letter @Iguana** (25 mm
   letters / 3-wall) or **0.30mm Channel Letter 15mm 1-Wall
   @Iguana** (15 mm letters / 1-wall). Match wall count to the
   LitCAD job the design came from.
3. Import STL/3MF/STEP letter solids. Orca does not import DXF —
   DXF letter outlines still go through LitCAD (or convert
   DXF → SVG/STL in CAD first; see `sign.dxf` in samples — a
   converter is future work, §7).
4. Keep ≥20 mm from bed edges (skirt frame + brim), or reduce
   `skirt_distance`. Letters print as open shells (no top, no
   floor, no infill) — glue the acrylic face separately, exactly
   like LitCAD output. Add pangkon ledges in the model if needed
   (§4 table gives Z ranges and protrusions).
5. For solid/general parts use **0.40mm General 3D @Iguana** with
   the Iguana PLA filament (correct cap/flow/temps), not Generic
   PLA.

## 7. Open items / future work

- DXF → STL/SVG converter for letter outlines (input `sign.dxf`
  is in `samples/template-gcode/`; Orca SVG import path unchecked).
- Pangkon modelling guide / script (cavity narrowing at footstep Z).
- Multi-colour zones (`colorControl` > 1 zone) via Orca painting.
- A GUI "Letter Mode" fork remains a separate project
  (`docs/orca-source-map.md`); these profiles deliberately need no
  fork and no Orca source changes.
- Physical print test of V1/V2 profiles on the Iguana 800 (static
  G-code equivalence is proven above; adhesion of open shells and
  the +0.6 mm wall band should be eyeballed on a first article).
