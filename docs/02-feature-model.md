# 02 — Feature and parameter model

The main application is configured through **`GcodePara.ini`**. The file
is not a generic settings dump: it has a stable 14-section schema that
mirrors the manufacturing feature set and the `OutPutG` model classes.

Complete data:

- All 230 keys with observed values and reference status:
  [`../inventory/ini-all-keys.csv`](../inventory/ini-all-keys.csv)
- 196 keys resolved to literal code targets/types:
  [`../inventory/ini-schema.csv`](../inventory/ini-schema.csv)
- Every read/write site:
  [`../inventory/ini-reads.csv`](../inventory/ini-reads.csv),
  [`../inventory/ini-writes.csv`](../inventory/ini-writes.csv)
- Keys with no literal reference (mostly indexed/dynamic):
  [`../inventory/ini-orphans.csv`](../inventory/ini-orphans.csv)

> **Values are observations, not defaults.** The captured
> `GcodePara.ini` is a live user profile. Do not treat its numbers as
> product defaults or recommended settings.

## 1. Section overview

| Section | Keys | Literal refs | Model class / target | Meaning |
|---|---:|---:|---|---|
| `letterShell` | 20 | 18 | `OutPutG.letterShell` | Shell height, wall/knife width, layer height, pre-side frame, pins. |
| `colorControl` | 21 | 21 | `colorControl` | Colour/tool zones: layer boundaries, tool numbers, nozzle options, speed/width. |
| `footStep` | 38 | 32 | `footStep` | Up to 7 "footstep"/pangkon slots: position, height, top/bottom widths, glue. |
| `preventCurl` | 25 | 9 | `preventCurl` | Anti-curl pressure/skirt, grid, V-curl. |
| `surroundSide` | 19 | 16 | `surroundSide` | Surround/hem/lip, flat/sharp modes, board position. |
| `ThousandColor` | 3 | 0 | (UI-only / dynamic) | Thousand-colour/gradient mode. |
| `bottomFill` | 19 | 17 | `bottomFill` | Bottom fill passes, grid, two configs. |
| `surfaceCalculate` | 11 | 0 | (UI-only / dynamic) | Light/bottom/glue surface calculation. |
| `printf3D_base` | 19 | 18 | `printf3D_base` | Machine/output: speeds, first layer, temperatures, park/idle, machine selector. |
| `gluePara` | 20 | 16 | `gluePara` | Extrusion/glue/tool-change: filament width, retract, compensation, purge. |
| `panelFill` | 13 | 9 | `panelFill` | Panel/flower fill, line side, spacing, extruder. |
| `connectWord` | 8 | 7 | `connectWord` | Connect-letter bridges (rect/rhombus), width/height/row. |
| `boardCompensate` | 6 | 0 | (UI-only / dynamic) | Top/bottom board compensation. |
| `baseplateGet` | 8 | 8 | `baseplateGet` | Automatic baseplate: used/outside/alignment/path per slot. |

`196 + dynamic` does not equal 230 because many keys are indexed
(`dbLayerHeight[0..6]`, `bUsed[0..6]`, `strCurPathBasplate[0..1]`) and
because three whole sections are not referenced through literal
`readIni("section","key")` calls in the decompiled `OutPutG` code. The
engine reads them through generated/indexed names or the main UI.

## 2. Model classes and fields

### `letterShell` — shell / wall

```csharp
public int iSideLineSel;              // side-line mode (0=line, 1=?, 2=special shape)
public bool bPrintDir;                // print direction
public double dbHeightShell;          // shell height (mm)
public double dbWidthSide;            // side width
public double dbHeightTop;            // top height
public double dbHeightLow;            // low height
public double dbHeightLayer;          // layer height (mm)
public double dbOffsetPreSide;        // pre-side frame offset
public int iNumPreSide;               // pre-side passes
public double dbWidthKnife;           // knife/bead width
public double dbThicknessOrigin;      // original wall thickness
public double dbThicknessCompensate;  // thickness compensation (extra key)
public int iThichnessCount;           // wall pass count (vendor typo "Thichness")
public double dbThichnessHeight;      // wall height (vendor typo)
public double dbThichnessOffset;      // wall offset (vendor typo)
public double dbHeightPin;            // pin height
public double dbWidthSidePin;         // pin side width
public string sCurFileName;           // current DXF/JPG special shape
```

The vendor spelling `Thichness` is preserved in the INI and source. Do
not "fix" it when building compatibility code.

### `colorControl` — colour/tool zones

```csharp
public int iLayerNum;                 // number of colour zones
public double dbLayerOffset;          // zone boundary offset
public bool bNozzleUsed;              // second nozzle used
public double dbNozzleOffset;
public int iNozzleCount;
public int iSpeed;                    // zone print speed
public double dbGlueWidth;            // bead width for zones
// plus indexed dbLayerHeight[0..6], iLayerGlueNo[0..6]
```

`iLayerGlueNo` is a **1-based tool index in the INI**; the engine writes
`T(iLayerGlueNo - 1)` after adapting its internal 0-based index. See
[`03-gcode-engine.md`](03-gcode-engine.md).

### `footStep` — foot / pangkon

```csharp
public int iSpeed;
public double dbGlueOffsetXY;
public double dbGlueWidth;
public double dbGlueThickness;
// plus indexed bUsed[0..6], dbPos[0..6], dbHeight[0..6],
// dbWtop[0..6], dbWbottom[0..6], dbWidth[0..6]
```

The contract uses **up to seven slots** (`0..6`). The captured profile
enables slots 0 and 1 and disables slot 2; slots 3–6 are also disabled.
Do not assume all seven are always active.

### `preventCurl` — anti-curl

```csharp
public double dbCurlPressureWidth;
public double dbCurlGlueWidth;
public int iSpeed;
public bool bCurlUsedOut;
public bool bCurlUsedIn;
public double dbCurlHeight;
public double dbCurlLong;
public double dbCurlWidth;
public double dbCurlGap;
// extra INI keys: dbCurlBaseOffset, iCurlSpeed, bGridUsed, dbGridDisX/Y,
// dbGridWidth, dbGridAngle, bGridAllConnect, bVcurlUsedOut/In,
// dbVcurlDis, dbVcurlGap, ...
```

The `preventCurl` class covers the pressure/skirt path. The grid and
V-curl keys exist in the INI but have no literal read/write reference
in the decompiled `OutPutG`; they may be handled in UI code or in
branches whose key names are built dynamically. Treat them as
**partially mapped**.

### `surroundSide` — surround/hem/lip

```csharp
public bool bUsedFlat;
public bool bUsedSharp;
public bool bOutside;
public double dbHeight1;
public double dbHeight2;
public double dbWidth;
public double dbWtop;
public double dbWbottom;
public int iSpeed;
public double dbOffsetFlat;
public double dbOffsetSharp;
public double dbGlueWidth;
public bool bUsedBoard;
public double dbBoardPosX, dbBoardPosY, dbBoardHeight;
```

`surroundSideProcess_flat`, `surroundSideProcess_sharp`, and
`surroundSideProcess_old` are separate branches. They are not
interchangeable; the `bUsedFlat` / `bUsedSharp` flags select behaviour.

### `bottomFill`

```csharp
public bool bUsed;
public bool bBottUsed;
public bool bGridUsed;
public double dbHeight;
public double dbDistance;
public int iType;
public double dbGlueWidth;
public int iSpeed;
public int iExtruder;
public double dbInWidth;
// second config: dbHeight2, dbDistance2, iType2, dbGlueWidth2,
//                iSpeed2, iExtruder2, dbInWidth2
```

The engine supports two parallel bottom-fill configurations. The
`iType`/`iType2` values select the fill pattern.

### `panelFill`

```csharp
public bool bUsedFlower;
public bool bUsedFill;
public bool bLineSide;
public double dbHeight;
public double dbWidth;
public double dbThickBot;
public int iSpeed;
public double dbGlueWidth;
public int iExtruder;
// extra INI keys: iColourType, dbInterval, dbDistance, dbAngle
```

### `connectWord`

```csharp
public bool bUsed;
public bool bType;          // rectangle vs rhombus
public double dbWidth;
public double dbHeight;
public double dbHeightLow;
public double dbOffsetSupport;
public double dbRow;
// extra: dbExtra
```

`connectWordProcess` and `connectWordProcess_rhombus` are separate
implementations.

### `printf3D_base` — machine/output

```csharp
public string strCurFilePath;
public int iSpeedWork;
public int iSpeedZ;
public int iSpeedGlueAhead;
public int iSpeedGlueBack;
public int iSpeedFirstLayer;
public double dbDisClear;
public int iSpeedIdle;
public double dbHeightIdleSta;
public double dbHeightIdle;
public double dbDisIdle;
public double dbEndPosGluePoint;
public int iT0;
public int iT1;
public bool bHeadTear;
public bool bNonPullback;
public int iMachineSel;
public double dbDisEarlyOff;
```

`iMachineSel` changes footer/park coordinates. The captured profile and
sample output use `X750 Y750`; this is **profile-derived**, not a
universal constant.

### `gluePara` — extrusion/tool change

```csharp
public double dbStuffWidth;       // filament diameter
public double dbDisGlueBack;
public int iSpeedColorSwitch;
public int iSpeedColorBack;
public double dbDisColorBack;
public double dbCompensateColor;
public double dbPointGap;
// extra: dbCompensateNear, dbCompensateFar, dbCompensateDis,
// dbDisOriginBack, dbGlueWidth? (see INI)
```

The critical extrusion field is `dbStuffWidth` (filament diameter). The
E-per-mm formula uses it directly; see
[`03-gcode-engine.md`](03-gcode-engine.md).

### `currentPara`, `currentMachineP`, `WorkData`

These are runtime state, not INI sections:

- `currentPara` tracks current glue/tool index, current speed, fill
  switches, current offset, language flag, etc.
- `currentMachineP` holds the active machine profile.
- `WorkData` holds a `GroupPoint` list plus current/previous state for
  one geometry stream. `OutKF` creates many `WorkData` instances
  (`mWorkD`, `mWorkDG`, `mWorkRect`, `mWorkPin`, `mWorkFrame`,
  `mWorkTC1..6`, `mWorkFootStep1..7`, `mWorkPreSide`,
  `mWorkSpecial`, ...).

## 3. Feature status

The table below is a **source-derived** status, not a physical print
validation.

| Feature | Status | Evidence / caveat |
|---|---|---|
| Shell outline + layer height + wall count | Implemented | `calculateSideSlope`, `thichnessProcess`, `writeGcode*`; captured sample matches basic shell. |
| Pre-side frame | Implemented | `getPreSideFrame`, `calculatePreSide`; `dbOffsetPreSide`, `iNumPreSide`. |
| Colour/tool zones | Implemented | `getCurLayerNum`, `setColorLayerGlue`, `extruderProcess`; tool mapping needs physical confirmation. |
| Footstep (up to 7 slots) | Implemented, partially mapped | `footStepProcess`, `footStepProcess_horizontal`; indexed keys. |
| Surround side flat/sharp | Implemented, branches | `surroundSideProcess_flat`, `_sharp`, `_old`. |
| Bottom fill | Implemented | `fillLineProcess`, `fillLineProcess_2`, grid helpers. |
| Panel fill | Implemented, partially mapped | `panelProcess`; several INI keys are dynamic. |
| Connect letter | Implemented | `connectWordProcess`, `_rhombus`. |
| Prevent curl | Partially mapped | Pressure/skirt path present; grid/V-curl keys not literal-referenced in `OutPutG`. |
| Thousand colour | UI/data only | 3 INI keys; no literal `OutPutG` reference. |
| Surface calculation | UI/data only | 11 INI keys; no literal `OutPutG` reference. |
| Board compensation | UI/data only | 6 INI keys; no literal `OutPutG` reference. |
| Baseplate generation | Implemented | `getBasePlate`, `baseplateGet` fields. |
| Special shape DXF | Implemented | `getSpecialShape`, `GetVectorDXF`, `iSideLineSel == 2`; assets `异型边*.dxf`. |
| 3D preview / WiFi | External | Main UI launches/communicates; preview is the separate Cura build. |

The earlier feature table in
[`zccad-feature-status.md`](zccad-feature-status.md) contains additional
UX-oriented notes and a manual/golden-corpus perspective. It is kept for
history but its status vocabulary differs.

## 4. Machine parameters (`MachinePara`)

`ParaData.dat` / `Serial.ini` contain 33 fields. The observed decoded
values are:

| Field | Value | Field | Value |
|---|---:|---|---:|
| `MachineSizeX` | 800 | `MachineSizeY` | 800 |
| `xBJJL` | 30 | `yBJJL` | 30 |
| `xTXJJ` | 80 | `yTXJJ` | 80 |
| `dyDir` | 1 | `TCBJ` | 1.4 |
| `TCBJDis` | 1.2 | `TCBJDis2` | 0.9 |
| `TCJD` | 10 | `LJCYN` | 1 |
| `MBCYN` | 1 | `TCBJMB` | 0.3 |
| `TCBJDisMB` | 8 | `TCBJDis2MB` | 8 |
| `TCJDMB` | 45 | `LJCYNMB` | 1 |
| `MBCYNMB` | 1 | `TCBJDB` | 1.4 |
| `TCBJDisDB` | 10 | `TCBJDis2DB` | 10 |
| `TCJDDB` | 45 | `LJCYNDB` | 1 |
| `MBCYNDB` | 1 | `InfillType` | 0 |
| `MBChoose` | 1 | `MBWKNS` | 0 |
| `MBOffset` | 5 | `DBChoose` | 0 |
| `DBWKNS` | 0 | `DBOffset` | 2 |
| `mLanguage` | 1 | | |

The field names are opaque vendor abbreviations. The type is
`LitCAD.MachinePara`; serialization is .NET `BinaryFormatter`. The
complete machine-readable dump is
[`../config/ParaData.decoded.tsv`](../config/ParaData.decoded.tsv).

## 5. UI labels vs. source IDs

The UI uses friendly Chinese/English labels; the INI uses stable source
IDs. Examples:

| UI label (English file) | Source key | Section |
|---|---|---|
| Letter Shell | `dbHeightShell` etc. | `letterShell` |
| Color Switch | `iLayerGlueNo[]`, `dbLayerHeight[]` | `colorControl` |
| Footstep | `bUsed[]`, `dbPos[]`, `dbHeight[]` | `footStep` |
| Prevent Curl | `bCurlUsedOut/In`, `dbCurl*` | `preventCurl` |
| Surround Side | `bUsedFlat`, `bUsedSharp`, `dbHeight1/2` | `surroundSide` |
| Connect Letter | `bUsed`, `bType`, `dbWidth` | `connectWord` |
| Fill Panel | `bUsedFill`, `bUsedFlower` | `panelFill` |
| Baseplate | `bUsed[]`, `strCurPathBasplate[]` | `baseplateGet` |

When building compatibility code, keep the exact original key as a
stable `source_id`; do not silently rename vendor typos
(`Thichness`, `Comensate`, `Meachine`).

## 6. Unmapped / suspicious keys

`inventory/ini-orphans.csv` lists 67 keys with no literal
`readIni`/`writeIni` reference. They fall into these groups:

- Indexed keys whose names are built at runtime
  (`dbWtop[0..2]`, `dbWbottom[0..2]`, etc.).
- Features handled only in the main UI or in an un-decompiled branch
  (`ThousandColor`, `surfaceCalculate`, `boardCompensate`, grid/V-curl).
- Duplicate/legacy fields kept for compatibility
  (`dbThicknessCompensate` vs `dbThichnessCompensate`,
  `dbGlueWidth` vs `dbGlueWidth2`).

Do not discard them: a file round-trip must preserve all 230 keys.
