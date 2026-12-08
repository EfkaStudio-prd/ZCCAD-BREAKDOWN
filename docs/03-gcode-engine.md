# 03 — G-code engine (`OutPutG.OutKF`)

`OutPutG.dll` is the manufacturing output layer. The main class is
`OutPutG.OutKF` — a WinForms `UserControl` of **14,663 lines** that owns
the parameter model, the geometry pipeline, the tool-change logic, and
the G-code writer. The main app instantiates it as an output tab.

Source: [`../decompiled/OutPutG/OutPutG/OutKF.cs`](../decompiled/OutPutG/OutPutG/OutKF.cs)
Method index: [`../inventory/method-index.csv`](../inventory/method-index.csv) (128 methods).

## 1. Class structure

`OutKF` keeps a large set of parallel state objects:

| Object | Purpose |
|---|---|
| `mWorkD` | Primary geometry + current pointer + calibration (`cal`) + parameters (`pri`). |
| `mWorkDG` | Secondary/general work stream. |
| `mWorkRect` | Rectangle/bounding work stream. |
| `mWorkPin` | Pin/frame work stream. |
| `mWorkFrame` | Frame work stream. |
| `mWorkTC1..6` | Colour/tool-zone work streams (up to 6). |
| `mWorkFootStep1..7` | Footstep slots (up to 7). |
| `mWorkPreSide` | Pre-side shell frame. |
| `mWorkSpecial` | Special-shape (custom DXF outline) stream. |
| `mWorkSupport`, `mWorkBottom`, `mWorkPanel`, ... | Feature-specific streams. |

`mWorkD` contains three sub-objects:

- `cal` — calibration/geometry result (`let` = `letterShell` state,
  `col` = `colorControl`, plus computed paths).
- `pri` — parameters (`pri` = `printf3D_base`, `glu` = `gluePara`,
  `let`/`col`/`foo`/... feature configs).
- `cur` — current runtime cursor (current position, current E, current
  glue/tool, current layer).

Because every feature family has its own `WorkData`, the engine is
**stateful and order-dependent**, not a pure function from config to
G-code.

## 2. Parameter loading

| Method | Role |
|---|---|
| `readMachineP()` | Read machine size/offsets from `Serial.ini` / `MachinePara`. |
| `readGcodePara()` | Read all `GcodePara.ini` sections into `WorkData` parameter classes. |
| `writeGcodePara()` | Persist the parameter classes back to `GcodePara.ini`. |
| `TextComponentGet()/Set()` | Sync UI controls ↔ parameter fields. |
| `getParaOutputG()` | Return the populated `WorkData`. |
| `FuncInCall()` | Entry wrapper used by the host app. |

`readGcodePara` is the authoritative mapper. Key literal reads are
captured in [`../inventory/ini-reads.csv`](../inventory/ini-reads.csv);
the write side is in [`../inventory/ini-writes.csv`](../inventory/ini-writes.csv).

## 3. Output pipeline

```
thread_pro_func()
  ├─ writeGcodeHead(sw)           fixed header + tool prime
  ├─ build geometry streams       (shell, colour, footstep, ...)
  ├─ writeGcodeCoordinate(sw)     dispatch by iSideLineSel
  │     └─ sortPrint3D(sw)        layer/zone loop → G1 moves
  └─ writeGcodeTear(sw)           park, retract, cooldown, end
```

`thread_pro_func` runs on a worker thread and updates a progress
control. It opens a `StreamWriter` to `printf3D_base.strCurFilePath`.

### 3.1 Header — `writeGcodeHead`

Exact emitted sequence (from
[`../decompiled/OutPutG/OutPutG/OutKF.cs`](../decompiled/OutPutG/OutPutG/OutKF.cs)):

```gcode
;This G_Code provided by DongGuan ZhenCai Lmt
;G code start
M104 S{T0} T0
M109 S{T0} T0
M104 S{T1} T1
M109 S{T1} T1
G21
G90
G82
G28
G1 Z15 F{SpeedWork}
```

Then (always):

```gcode
G92 E0
T0
G1 E-{dbDisColorBack} F{iSpeedColorBack}
G92 E0
T1
G1 E{dbDisColorBack} F{iSpeedWork/2}
G92 E0
T1
G1 E-{dbDisColorBack} F{iSpeedColorBack}
G92 E0
T0
G1 E{dbDisColorBack} F{iSpeedWork/2}
G92 E0
T0
M117 Printing...
M106 S255
```

If `colorControl.bNozzleUsed` is true, an extra block runs first:

```gcode
G92 E0
T2
G1 E{dbDisColorBack} F{iSpeedWork/2}
G92 E0
G1 E-{dbDisColorBack} F{iSpeedColorBack}
```

With the captured profile (`iT0=iT1=220`, `iSpeedWork=3000`,
`iSpeedColorBack=1200`, `dbDisColorBack=85`) this reproduces the first
lines of every captured sample exactly.

### 3.2 Coordinate dispatch — `writeGcodeCoordinate`

```csharp
switch (mWorkD.cal.let.iSideLineSel) {
  case 0: case 1: case 2: case 3: sortPrint3D(sw); break;
}
```

`iSideLineSel` selects the side-line / outline mode. `sortPrint3D` is
the main layer/zone scheduler; it walks the points, emits `G1` moves,
switches tools, and inserts filler/glue paths.

### 3.3 Footer — `writeGcodeTear`

Exact emitted sequence:

```gcode
;G code end
G91
G0 X5 Y5 F{iSpeedIdle}
[G0 F{iSpeedIdle} Z{dbEndPosGluePoint}]   ; if dbEndPosGluePoint < dbHeightShell
G90
[G0 F{iSpeedIdle} Z{dbEndPosGluePoint}]   ; if dbEndPosGluePoint > dbHeightShell
G0 X{PARK} Y{PARK} F{iSpeedIdle}
G92 E0
G91
[G1 F{iSpeedColorBack} E-{dbDisColorBack}] ; if !bNonPullback
M84
G90
M107
M104 S30 T0
M104 S30 T1
M106 S0
;End of Gcode
```

`PARK` depends on `printf3D_base.iMachineSel`:

| `iMachineSel` | Park position |
|---:|---|
| 0 | `X550 Y550` |
| 1 | `X750 Y750` |
| other | `X1150 Y1150` |

The captured samples use `X750 Y750` (`iMachineSel=1`). This is
**profile-derived**, not a universal firmware constant.

### 3.4 Long idle moves — `writeGcode_G00`

If an idle move is longer than `dbDisIdle` (captured: 1200 mm), the
writer splits it into equal segments and inserts `G4 P100` dwells between
them:

```gcode
;G00 length=...
G1 F{iSpeedIdle} X... Y...
G4 P100
G1 F{iSpeedIdle} X... Y...
G4 P100
G0 F{iSpeedIdle} X... Y...
```

`bStartV=true` halves the idle feed (`iSpeedIdle/2`) for the approach.
This is a glue/cooling dwell behaviour, not a standard slicer feature.

## 4. Extrusion model — `getCurGlueDistance`

The E increment is computed from a **volume** model, not a flat
multiplier:

```csharp
private double getCurGlueDistance(int f, double d, double dbGlueWidth)
{
    mWorkD.cur.dbDistanceCur += Math.Abs(d);
    double num  = 40.0;
    double num2 = 8.75;
    double num3 = 1.75;
    double num4 = 1.2;
    double num5 = 2.4010421189752496;

    num  = (double)f / 60.0;                 // feed mm/min → mm/s
    num3 = mWorkD.pri.glu.dbStuffWidth;      // filament diameter
    num4 = dbGlueWidth;                      // bead width
    num2 = num * num4 * num4 / (num5 * num3 * num3);
    double num6 = Math.Abs(d) / num;         // seconds
    return num2 * num6 * (num4 / num3);
}
```

Reduces to:

```
E_per_mm = bead_width^3 / (2.4010421189752496 * filament_diameter^3)
```

At the shipped defaults (bead 1.2 mm, filament 1.75 mm):

```
E_per_mm = 1.2^3 / (2.4010421189752496 * 1.75^3)
         = 0.1342857142857...
```

That value appears verbatim in the captured G-code
(`E8.06714285714286`, `E8.13428571428571`, ... — steps of
0.0671428571 mm per 0.5 mm X move, i.e. 0.1342857143 E/mm).

### 4.1 Tool-change / retract constants

- Prime/retract distance: `gluePara.dbDisColorBack` (captured: 85 mm).
- Retract speed: `gluePara.iSpeedColorBack` (captured: 1200).
- Prime speed: `printf3D_base.iSpeedWork/2` (captured: 1500).
- Travel-retract before end: `G1 F{iSpeedColorBack} E-{dbDisColorBack}`
  unless `printf3D_base.bNonPullback`.

These are **profile values**, not firmware constants. A different
profile will produce different header/footer numbers.

## 5. Header/footer vs. captured output

All three captured samples share the same header and footer:

| Sample | Header | Footer park | Notes |
|---|---|---|---|
| `IM3TEST.gcode` | standard | `X750 Y750` | 4.4 MB, large multi-colour job |
| `KKFXTEST.gcode` | standard | `X750 Y750` | 3.3 MB |
| `temp.gcode` | standard | `X750 Y750` | 573 KB, simple rectangle test |

The mid-file feed rates differ (`F12000` vs `F18000` idle, `F3600` vs
`F18000` Z), which means the samples were produced with **different
`printf3D_base` profiles**. Do not assume one sample is canonical.

## 6. Feature branches inside `sortPrint3D`

`sortPrint3D` is a dispatcher over the enabled feature objects. The
major sub-processes (method names preserved from the PDB/decompiler):

| Method | Feature |
|---|---|
| `calculateSideSlope` | Compute shell side slope/offset from layer height and wall width. |
| `thichnessProcess` | Multi-pass wall thickness (vendor spelling). |
| `getPreSideFrame`, `calculatePreSide` | Pre-side shell frame. |
| `getCurLayerNum`, `setColorLayerGlue`, `extruderProcess` | Colour/tool-zone layer assignment. |
| `footStepProcess`, `footStepProcess_horizontal` | Footstep/pangkon slots. |
| `surroundSideProcess_flat`, `_sharp`, `_old` | Surround/hem/lip. |
| `fillLineProcess`, `fillLineProcess_2` | Bottom fill. |
| `panelProcess` | Panel/flower fill. |
| `connectWordProcess`, `connectWordProcess_rhombus` | Connect-letter bridges. |
| `getBasePlate` | Automatic baseplate. |
| `getSpecialShape`, `GetVectorDXF` | Custom outline from `special_shape/*.dxf`. |
| `preventCurl*` | Anti-curl pressure/skirt. |

Each `*Process` method consumes its `mWork*` stream and emits `G1`
segments. They are **not** independent: they share `mWorkD.cur`
position/E state, so order matters.

## 7. `iSideLineSel` mode values

Observed cases in `writeGcodeCoordinate` are `0..3`. The semantic names
are not fully proven, but the code path shows:

- `2` → `getSpecialShape` / custom DXF outline (`sCurFileName`).
- `0/1/3` → standard outline / line mode branches.

`letterShell.iSideLineSel` is the controlling INI key. Treat the exact
numeric meaning as **partially mapped**.

## 8. Reproducing the E formula from captured output

Take any `G1` pair in `temp.gcode`:

```gcode
G1 X301.224386883256 Y587.314754193386 E8.06714285714286
G1 X301.714273766511 Y587.414808386772 E8.13428571428571
```

ΔXY = 0.5 mm (pure X). ΔE = 0.06714285714285.
`ΔE/ΔXY = 0.1342857142857`, which equals
`1.2^3 / (2.4010421189752496 * 1.75^3)`. This confirms the volume
model and the two captured constants.

## 9. What is *not* a slicer

The engine does **not** slice a mesh. It consumes 2D outlines/DXF
contours and builds a **single-wall letter shell** with optional
feature passes. There is no layer-by-layer infill of a 3D solid in the
Cura sense. The "3D preview" is a separate Cura app.

## 10. Open questions

- Exact semantics of `iSideLineSel = 0/1/3`.
- Full mapping of `ThousandColor`, `surfaceCalculate`,
  `boardCompensate` (no literal `OutPutG` reads).
- Whether some `*_old` branches are dead code or profile-selected.
- How `NestingLibPort` placement feeds `OutKF` (layout vs. output).
