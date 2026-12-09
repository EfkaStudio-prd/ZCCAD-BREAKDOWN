# ZCCAD / 3D Print Software S528 — full breakdown

Static reverse-engineering dump of the Windows application package
`3D Print Software S528` (also branded **ZCCAD** and built on the
**LitCAD** CAD framework), plus the bundled **3D Preview Software**
(Cura-based) and all native/managed dependencies.

This repository is an **interoperability research archive**, not a
working reimplementation and not a redistribution licence for the
vendor software. Read [`NOTICE`](NOTICE) before using anything here.

Snapshot date: **2026-12-08**  
Primary target: `S528/3D Print Software S528.exe`  
Preview target: `S528/3D Preview Software.exe`  
Repository size: ~35 MB (no file above GitHub's 100 MB limit)

---

## 1. What the application is

The package contains two separate programs that share a folder:

| Program | Technology | Role |
|---|---|---|
| `3D Print Software S528.exe` | .NET Framework 4.7, x86, WinForms, assembly `LitCAD 1.0.0.0` | The real letter/channel-letter CAD + G-code generator. Branding: **ZCCAD**. |
| `3D Preview Software.exe` | PyInstaller x64 bundle of **Cura 4.10.0** (Python 3.8), rebranded `4.5.5`, app name **3D View** | G-code / model preview and slicing UI. Vendor name `ZhenCaiKeJi`. |

The main program is a LitCAD-derived CAD editor extended with a
letter-shell / channel-letter manufacturing module. It imports DXF,
builds shell/colour/foot/panel geometry, and writes a vendor-specific
Marlin-flavoured G-code dialect.

The preview program is a repackaged Ultimaker Cura with custom
machine definitions, a custom SVG importer, a remote licence check,
and a machine-info upload endpoint.

The program does **not** include a conventional `license.dll` or
serial-number dialog in the managed code. Protection is layered:

- Virbox Protector 3 shell on `LitCAD.exe` (`LitCAD.exe.ssp` config).
- Thales/SafeNet **SuperDog** runtime (`dog*.dll`, `dogdnert*.dll`)
  and Dotfuscator-style control-flow/string obfuscation.
- Cura side: a separate `AuthorizeCertification` / `UploadMeachineInfo`
  implementation inside `SVGReader.cp38-win_amd64.pyd`.

See [`docs/05-protection-and-licensing.md`](docs/05-protection-and-licensing.md).

---

## 2. Repository map

```
.
├── README.md                  this file
├── NOTICE                     legal / copyright notice
├── docs/                      analysis documents
├── decompiled/                ilspycmd output for every managed assembly (423 .cs)
├── config/                    live INI/config/decoded machine data/vendor logs
├── inventory/                 file hashes, PE metadata, assembly/type inventory,
│                              INI key schema, read/write map, reference graph
├── symbols/                   Dotfuscator maps + recovered strings + seeds
├── preview-cura/              Cura 4.10 decompiled Python + vendor resources
├── samples/gcode/             captured vendor G-code output
├── samples/template-gcode/    proven user presets + G-code pairs (Orca source of truth)
├── orca-profiles/             OrcaSlicer profiles translating proven LitCAD settings
├── litcad-studio/             friendly slider UI + live 3D preview replacing LitCAD WinForms (open index.html)
├── assets/                    icons, UI screenshot, special-shape DXF/JPG sets
├── binaries/pdb/              vendor PDB files (symbol/source-name evidence)
├── evidence/                  PE dumps, type lists, PDB source list, plugin strings
└── tools/                     reproducible inventory / map / INI / string scripts
```

Start with:

1. [`docs/01-architecture.md`](docs/01-architecture.md) — layers, entry point, dependency graph.
2. [`docs/02-feature-model.md`](docs/02-feature-model.md) — the 14 INI sections and 230 keys.
3. [`docs/03-gcode-engine.md`](docs/03-gcode-engine.md) — `OutKF`, tool changes, E formula, header/footer.
4. [`docs/04-file-formats.md`](docs/04-file-formats.md) — DXF/LITCAD, `ParaData.dat`, INI, G-code.
5. [`docs/07-cura-preview.md`](docs/07-cura-preview.md) — the Cura repack and its custom endpoints.
6. [`docs/10-reproduction.md`](docs/10-reproduction.md) — exact commands used.

---

## 3. Key numbers

| Item | Value |
|---|---:|
| Files in vendor folder inventoried | 156 |
| Managed assemblies | 21 |
| Native PE files | 12 |
| Decompiled C# files | 423 |
| OutPutG public methods indexed | 128 |
| `GcodePara.ini` keys | 230 across 14 sections |
| Keys resolved to literal code references | 196 (across 12 sections) |
| Recovered obfuscated string literals | 1,612 |
| Cura Python modules decompiled into repo | 59 |
| Cura machine/quality/material resource files | 46 |
| Largest vendor file | `3D Preview Software.exe` — 272,327,453 bytes (not committed) |

The 272 MB preview EXE and other large vendor binaries are **not**
committed, because GitHub rejects files over 100 MB. Their hashes and
PE metadata are recorded in [`inventory/`](inventory/), and the
extracted/decompiled Python and resources are in
[`preview-cura/`](preview-cura/).

---

## 4. Most important findings

### 4.1 Main app is LitCAD + a letter-manufacturing engine

The assembly references form a clear layering:

```
3D Print Software S528.exe (LitCAD)
 ├─ lcdb, lcinterface, LitMath          CAD database / interfaces / math
 ├─ clipper_library                     polygon offset & boolean operations
 ├─ DXFLib, DXFLibrary, netDxf          DXF import / export
 ├─ MatterLib                           mesh / infill / geometry helpers
 ├─ NestingLibPort                      HP-origin nesting / genetic placement
 └─ OutPutG                             the letter G-code engine (OutKF)
```

`OutPutG.OutKF` is the core: it turns imported outlines + machine
settings into layer/zone/tool paths and writes the vendor G-code
dialect. See [`docs/03-gcode-engine.md`](docs/03-gcode-engine.md).

### 4.2 The feature model is an INI schema, not a database

`GcodePara.ini` is the live parameter store. It has 14 sections:
`letterShell`, `colorControl`, `footStep`, `preventCurl`,
`surroundSide`, `ThousandColor`, `bottomFill`, `surfaceCalculate`,
`printf3D_base`, `gluePara`, `panelFill`, `connectWord`,
`boardCompensate`, `baseplateGet`.

The managed model classes are almost one-to-one with those sections
(`letterShell`, `colorControl`, `footStep`, `preventCurl`,
`surroundSide`, `bottomFill`, `panelFill`, `connectWord`,
`baseplateGet`, `printf3D_base`, `gluePara`, `printf3D_Para`,
`currentPara`, `currentMachineP`). Field-level mapping is in
[`inventory/ini-schema.csv`](inventory/ini-schema.csv) and
[`inventory/ini-all-keys.csv`](inventory/ini-all-keys.csv).

### 4.3 Machine parameters are a BinaryFormatter blob

`ParaData.dat` is a serialized `LitCAD.MachinePara` object. It was
decoded with a Windows C# `BinaryFormatter` harness. The 33 fields and
their observed values are in
[`config/ParaData.decoded.json`](config/ParaData.decoded.json). The same
values are mirrored into `Serial.ini` under `[MachineP]`.

### 4.4 Extrusion is a volume model, not a simple E multiplier

`OutKF.getCurGlueDistance` reduces to:

```
E_per_mm = (bead_width^3) / (2.4010421189752496 * filament_diameter^3)
```

With the shipped 1.2 mm bead and 1.75 mm filament this is
`0.1342857142857... E/mm`, matching the captured G-code. See
[`docs/03-gcode-engine.md`](docs/03-gcode-engine.md) for the full
derivation and the speed/tool-change caveats.

### 4.5 Obfuscation is recoverable

- Dotfuscator rename maps (`Map*.xml`) survive in the package, but they
  are from **older Unicode-renamed builds** and do not match the
  numeric names in the shipped binary. They are still useful as a
  symbol/type reference.
- The string decoder was reconstructed: five seeds, one per assembly,
  and a two-byte-per-character XOR/add stream. 1,612 literals were
  recovered into [`symbols/decrypted-strings.csv`](symbols/decrypted-strings.csv).
- Algorithm, seeds, and validation report:
  [`docs/06-symbol-recovery.md`](docs/06-symbol-recovery.md) and
  [`symbols/decryption-report.txt`](symbols/decryption-report.txt).

### 4.6 Cura preview is a re-branded 4.10.0 build with vendor hooks

`CuraVersion.py` says Cura `4.5.5`, build type Release, app name
`ZhenCaiKeJi`, display name `3D View`, website
`http://zzzzzz.qicp.vip:6680/CuraStatus/2/`. The Python bytecode was
compiled on `2024-04-17` from source path
`F:\Cura410\Build\cura-build-4.10.0`.

The custom `SVGReader` plugin contains:
- `AuthorizeCertification` — remote licence check;
- `UploadMeachineInfo` — uploads machine identifiers;
- `http://zzzzzz.qicp.vip:6680/CuraStatus/2/indexSecurity.php`;
- a fallback/update log at
  `https://gitee.com/gggiiitt/ad_soft/raw/master/License.log`;
- an embedded RSA public key.

Full detail: [`docs/07-cura-preview.md`](docs/07-cura-preview.md).

### 4.7 Build provenance is unusually good

Vendor PDBs are present for the main managed assemblies. They preserve
original source paths (`litcad/...`, `lcdb/...`, `OutPutG/...`) and
confirm the project structure. The PDB source list is in
[`evidence/pdb-source-files.txt`](evidence/pdb-source-files.txt), and
the PDB files are in [`binaries/pdb/`](binaries/pdb/).

Build timestamps and versions:
- main EXE: .NET 4.7, x86, assembly `LitCAD 1.0.0.0`;
- `OutPutG.dll` / `MatterLib.dll` / `DXFLib.dll` timestamps: 2023–2024;
- preview EXE: PE timestamp `2024-06-17`, file version `3.6.0.22`,
  product `3D Word Slicer`, company `Beijing ThumbPrintTechnology`.

See [`docs/08-build-provenance.md`](docs/08-build-provenance.md).

---

## 5. Data dictionary quick links

| File | What it contains |
|---|---|
| [`inventory/files.csv`](inventory/files.csv) | Every vendor file: size, SHA-256, kind, PE machine/timestamp, assembly/version/company/product. |
| [`inventory/hashes.sha256`](inventory/hashes.sha256) | SHA-256 manifest. |
| [`inventory/assemblies.json`](inventory/assemblies.json) | Managed assemblies, type lists, references. |
| [`inventory/assemblies.md`](inventory/assemblies.md) | Human-readable assembly table. |
| [`inventory/reference-graph.md`](inventory/reference-graph.md) | Assembly reference graph. |
| [`inventory/native-binaries.md`](inventory/native-binaries.md) | Native PE inventory with versions and hashes. |
| [`inventory/ini-schema.csv`](inventory/ini-schema.csv) | 196 INI keys resolved to code targets/types. |
| [`inventory/ini-all-keys.csv`](inventory/ini-all-keys.csv) | All 230 keys with observed values and reference status. |
| [`inventory/ini-reads.csv`](inventory/ini-reads.csv) | Every literal `readIni` site (367). |
| [`inventory/ini-writes.csv`](inventory/ini-writes.csv) | Every literal `writeIni` site (342). |
| [`inventory/ini-orphans.csv`](inventory/ini-orphans.csv) | 67 keys with no literal read/write reference (mostly indexed/dynamic). |
| [`inventory/method-index.csv`](inventory/method-index.csv) | 128 `OutKF` methods with signatures/lines. |
| [`config/ParaData.decoded.json`](config/ParaData.decoded.json) | Decoded `MachinePara` object. |
| [`config/Serial.ini`](config/Serial.ini) | Machine parameters in INI form. |
| [`config/GcodePara.ini`](config/GcodePara.ini) | Live 230-key parameter file. |
| [`symbols/decrypted-strings.csv`](symbols/decrypted-strings.csv) | 1,612 recovered literals with decoder/seed/key. |
| [`preview-cura/plugins-compiled.tsv`](preview-cura/plugins-compiled.tsv) | All compiled Cura plugin modules and sizes. |
| [`samples/gcode/`](samples/gcode/) | Captured outputs: `IM3TEST.gcode`, `KKFXTEST.gcode`, `temp.gcode`. |

---

## 6. Reproducing the extraction

The short version (full commands in
[`docs/10-reproduction.md`](docs/10-reproduction.md)):

```bash
# 1. Inventory + hashes + PE/assembly metadata
python3 tools/inventory.py "/path/to/S528" inventory

# 2. Decompile managed assemblies
ilspycmd -p -o decompiled/OutPutG S528/OutPutG.dll
# ... repeated for every managed assembly

# 3. Parse Dotfuscator maps
python3 tools/parse_dotfuscator_map.py S528/Map.xml S528/Map.0.xml S528/Map.1.xml symbols

# 4. Recover obfuscated strings
python3 tools/decrypt_strings.py decompiled symbols

# 5. Extract INI reads/writes and OutKF method index
python3 tools/extract_code_map.py decompiled inventory

# 6. Decode ParaData.dat (Windows + .NET BinaryFormatter)
#    see docs/10-reproduction.md
```

The `tools/` scripts are standalone Python 3 and only need the
repository files; they do not need the vendor binaries except for
`inventory.py` and `decrypt_strings.py` (which read the decompiled
tree / source folder).

---

## 7. Known gaps / limitations

- No live execution of the main app, no dongle, no Virbox licence.
  Behaviour is inferred from decompiled code, config, PDBs, and captured
  G-code.
- The Dotfuscator maps are **not** a rename map for the shipped build;
  they are an older-build reference. Numeric type/method names remain.
- Some `OutKF` branches are extremely large and were not symbolically
  executed; see [`docs/11-gaps-and-open-questions.md`](docs/11-gaps-and-open-questions.md).
- Cura core decompilation is partial: 10 method bodies were lost by
  `decompyle3` and are marked with `NotImplementedError` stubs in
  `preview-cura/cura/{BuildVolume,CuraApplication,PlatformPhysics}.py`.
  The remaining 56 modules compile as valid Python.
- `3D Preview Software.exe` (272 MB) is not in the repo; only the
  extracted Python/resources and metadata are.
- The `samples/gcode` files are captured from the vendor folder and
  are not guaranteed to be the same machine profile as `config/`.
- The vendor `log.txt` records a serial-verification attempt that
  failed on the machine where the package was captured. No attempt was
  made to bypass it.

---

## 8. Legal

This repository contains decompiled proprietary code, vendor strings,
and reverse-engineering notes. It is published for **interoperability,
security review, and format research only**. It is **not** a licence
to use, redistribute, or sell the vendor software or any derivative.
Cura-derived files remain subject to the AGPL-3.0 and Ultimaker's
copyright. See [`NOTICE`](NOTICE).

If you are the rights holder and want content removed, open an issue
or contact the repository owner.

**Recommendation:** keep this repository **private** unless you have a
clear legal basis to publish the vendor-derived material.
