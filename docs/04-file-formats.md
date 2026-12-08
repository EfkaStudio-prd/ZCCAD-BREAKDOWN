# 04 — File formats and configuration

## 1. Overview

| File | Format | Producer / consumer | Purpose |
|---|---|---|---|
| `*.litcad` | XML (LitCAD `XmlFiler`) | main app | Native CAD document. |
| `*.dxf` | ASCII/binary DXF (R12–R2018) | main app, `special_shape/` | Import/export of contours. |
| `*.gcode` | Text, vendor Marlin dialect | `OutKF` → printer | Output. |
| `ParaData.dat` | .NET `BinaryFormatter` | main app | `LitCAD.MachinePara` object. |
| `Serial.ini` | INI | main app | Machine parameters (`[MachineP]`). |
| `GcodePara.ini` | INI | `OutPutG` | 230 process parameters in 14 sections. |
| `Languages/*.txt` | `key=value` flat text | main app | UI translation. |
| `*.ssp` | Virbox Protector project (XML/binary) | Virbox tooling | Protection config for `LitCAD.exe`. |
| `Map*.xml` | Dotfuscator rename maps | build tooling | Obfuscation symbol maps. |
| `log.txt`, `log` | Timestamped text | main app | Runtime logs. |
| `MatterLib.deps.json` | JSON (NuGet) | .NET runtime | Dependency manifest. |
| `*.pdb` | Portable/Windows PDB | vendor build | Symbols + source paths. |

## 2. LitCAD document (`.litcad`, XML)

`lcdb.dll` contains `XmlFiler` / `XmlFilerImpl` and the object database.
The native document is XML-serialized. The class model:

```
Database
 ├─ LayerTable   → Layer
 ├─ BlockTable   → Block
 ├─ ColorTable   → Color
 └─ Entity list  → Line, Arc, Circle, Polyline, PolySline,
                    Text, BlockReference, Ray, XLine, Combination
```

PDB source paths confirm the design
([`../evidence/pdb-source-files.txt`](../evidence/pdb-source-files.txt)):

```
lcdb/database.cs
lcdb/entity/{arc,circle,line,polyline,polysline,text,...}.cs
lcdb/filer/xmlfiler.cs
lcdb/filer/xmlfilerimpl.cs
lcdb/table/{layertable,blocktable,dbtable}.cs
lcdb/colors/color.cs
```

Entity classes implement grip points, object snap, bounding boxes, and
`IGraphicsDraw`. The exact XML element/attribute names were not
recovered field-by-field; use `decompiled/lcdb/` for the serializer.

## 3. DXF

Three DXF implementations are present, which matters for compatibility:

1. **`DXFLib.dll`** — low-level reader/writer. Types include
   `DXFDocument`, `DXFEntity`, `DXFLine`, `DXFArc`, `DXFCircle`,
   `DXFPolyline`, `DXFText`, `DXFHatch`, `DXF3DFace`, `DXFInsert`,
   `DXFDimension`, `DXFBlock`, `DXFLayer`, ... (106 types).
2. **`DXFLibrary.dll`** — older/simpler writer:
   `Document`, `Writer`, `Entity`, `Line`, `PolyLine`, `Insert`,
   `Block` (43 types).
3. **`netDxf.dll`** — third-party netDxf 2.0.1 (`DxfDocument`,
   `Spline`, `Hatch`, ...).

The main app references all three. When building interoperability code,
the safest target is **DXF R12 ASCII** with `LINE`, `ARC`, `CIRCLE`,
`LWPOLYLINE`, and `TEXT`, which all three can read.

The `special_shape/` assets are the vendor's own DXF/JPG pairs used by
the `iSideLineSel == 2` special-shape path. See
[`../assets/special_shape/`](../assets/special_shape/). File names appear
in both GBK-mojibake and UTF-8 forms (`ÒìÐÍ±ß*` and `异型边*`) because
the vendor folder was captured twice with different encodings. They are
the same logical set.

## 4. `ParaData.dat` — BinaryFormatter `MachinePara`

`ParaData.dat` is a raw .NET `BinaryFormatter` stream. It deserializes
to `LitCAD.MachinePara` with **33 fields**. It was decoded with a
Windows C# harness (`C:\Users\Pongo\paradump32.exe`), not by guessing
the binary layout.

Decoded output:

- [`../config/ParaData.decoded.tsv`](../config/ParaData.decoded.tsv)
- [`../config/ParaData.decoded.json`](../config/ParaData.decoded.json)

Observed values (also mirrored into `Serial.ini`):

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

The abbreviations are opaque (`TCBJ` ≈ bump/compensation distance,
`LJCYN` ≈ connect-letter enable, `MBCYN` ≈ baseplate enable, `DB*` ≈
baseplate variants). They are **not** renamed in this repo; treat them
as stable source IDs.

`MainWin.SavePara` writes both `ParaData.dat` and `Serial.ini`, so the
INI is a human-readable mirror of the binary object.

## 5. `Serial.ini`

Single section `[MachineP]` with the 33 fields above. Simple
`key=value` INI, read by `IniFile` (`ParaMeter.dll`). This is the file
to edit when you want to change machine size/offsets without touching
the binary blob.

## 6. `GcodePara.ini`

The process parameter store. 14 sections, 230 keys. Full data:

- [`../inventory/ini-all-keys.csv`](../inventory/ini-all-keys.csv)
- [`../inventory/ini-schema.csv`](../inventory/ini-schema.csv)
- [`../inventory/ini-reads.csv`](../inventory/ini-reads.csv)
- [`../inventory/ini-writes.csv`](../inventory/ini-writes.csv)

Section list:

```
letterShell  colorControl  footStep  preventCurl  surroundSide
ThousandColor  bottomFill  surfaceCalculate  printf3D_base  gluePara
panelFill  connectWord  boardCompensate  baseplateGet
```

Notable observed values (live profile, **not defaults**):

```ini
[printf3D_base]
iSpeedWork=3000        ; prime/initial speed
iSpeedZ=1200
iSpeedIdle=18000       ; travel
iSpeedFirstLayer=1260
iSpeedGlueAhead=3600
iSpeedGlueBack=3600
iT0=220
iT1=220
iMachineSel=1          ; → park X750 Y750
dbDisIdle=1200         ; split long moves
dbEndPosGluePoint=0

[gluePara]
dbStuffWidth=1.75      ; filament diameter
dbDisColorBack=85      ; prime/retract distance
iSpeedColorBack=1200
dbCompensateColor=5
iSpeedColorSwitch=1200
dbDisGlueBack=3
```

Indexed keys (`dbLayerHeight[0..6]`, `bUsed[0..6]`,
`strCurPathBasplate[0..1]`, ...) are real INI keys with bracket
suffixes. A file round-trip must preserve them verbatim.

## 7. G-code dialect

The output is Marlin-flavoured with vendor extensions:

- `G82` — dwell at end of each move (interpreted by the vendor
  firmware).
- `M104`/`M109` with `T0`/`T1` — per-nozzle temperature.
- `T0`, `T1`, `T2` — tool selection.
- `M117` — status text.
- `M106 S255` / `M107` / `M106 S0` — fan.
- `M84` — disable motors at end.
- `G4 P100` — dwell inserted between split idle moves.
- Long idle move splitting with `;G00 length=` comments.

See [`03-gcode-engine.md`](03-gcode-engine.md) for the full header and
footer and the E formula.

## 8. Languages

`Languages/EnglishL.txt` and `ChineL.txt` are flat `key=value` files.
Keys are control identifiers (`Controls=button1=Import`,
`Controls=label1=Width`, ...). They cover the main window, toolbars,
dialogs, and output tabs. Captured copies are in
[`../config/languages/`](../config/languages/).

## 9. Virbox `.ssp`

`LitCAD.exe.ssp` is the **Virbox Protector 3 (LM) Standard** project
file for `protected\LitCAD.exe`. Captured fields:

- Tool version `3.1.0.18367`.
- Developer id `08000000000022B4`.
- License mode 1.
- Serial `533152484307e30a1e0002010030000c`.
- Cloud login `auth.senseyun.com`.
- Chinese UI/licence messages.

This is **configuration evidence**, not a key. See
[`05-protection-and-licensing.md`](05-protection-and-licensing.md).

## 10. Dotfuscator maps

`Map.xml`, `Map.0.xml`, `Map.1.xml` are rename maps from an **older
Unicode-renamed build**, not the shipped numeric-name build. They are
still useful as a symbol reference. Parsed output:

- [`../symbols/Map.csv`](../symbols/Map.csv)
- [`../symbols/Map.0.csv`](../symbols/Map.0.csv)
- [`../symbols/Map.1.csv`](../symbols/Map.1.csv)
- [`../symbols/symbols-merged.csv`](../symbols/symbols-merged.csv)

## 11. Logs

| File | Contents |
|---|---|
| `log.txt` | Serial-verification attempt + start/exit. Copied as `config/vendor-log.txt`. |
| `log` | 2.9 MB runtime log. Copied as `config/log-runtime.txt` (5.9 MB with encoding conversion). |

Both are vendor-generated and should be treated as untrusted input when
parsing (arbitrary encoding/locale).

## 12. `MatterLib.deps.json`

Standard NuGet runtime dependency manifest. Confirms `MatterLib`'s
managed dependencies (`Newtonsoft.Json`, `System.*`). Copied to
[`../config/MatterLib.deps.json`](../config/MatterLib.deps.json).
