# 07 — Cura preview (`3D Preview Software.exe`)

`3D Preview Software.exe` is **not** written by the ZCCAD author. It is
a PyInstaller x64 bundle of **Ultimaker Cura 4.10.0** (Python 3.8),
re-branded and patched with vendor hooks.

## 1. Identity

| Property | Value |
|---|---|
| File | `S528/3D Preview Software.exe` |
| Size | 272,327,453 bytes (not committed) |
| PE | x64 (`0x8664`), timestamp `2024-06-17T06:19:26` |
| File version | `3.6.0.22` |
| Product | `3D Word Slicer` |
| Company | `Beijing ThumbPrintTechnology Co., Ltd` |
| Bundle | PyInstaller, CPython 3.8 |
| Embedded Cura version | `CuraVersion = "4.5.5"` |
| Build source path | `F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\...` |
| Bytecode compiled | `2024-04-17 21:12:04` |
| App name | `ZhenCaiKeJi` |
| Display name | `3D View` |
| Vendor site | `http://zzzzzz.qicp.vip:6680/CuraStatus/2/` |

The `4.5.5` label is the vendor's rebrand, not an upstream Cura
release. The bytecode source path and module set identify it as
**Cura 4.10.0**. The PE product string (`3D Word Slicer`) is a wrapper
identity, probably Beijing ThumbPrint's original host app.

## 2. What is in this repo

The 272 MB EXE is not committed. Instead:

```
preview-cura/
├── cura/                  decompiled core Cura modules (27 files)
├── plugins/               decompiled vendor/selected plugins
├── resources/
│   ├── definitions/       m1/m2/m3 custom machine defs
│   ├── extruders/         left/right extruder defs
│   ├── quality/           7 quality presets
│   ├── materials/         29 generic material profiles
│   └── bundled_packages/  cura.json, uranium.json
└── plugins-compiled.tsv   all compiled plugin modules + sizes
```

`evidence/svgreader-strings.txt` contains the printable strings of the
custom `SVGReader.cp38-win_amd64.pyd`.

### 2.1 Decompilation quality

All 356 `cura/` + `UM/` `.pyc` files were extracted and decompiled with
`decompyle3`. The output had parser debug noise, which was stripped.
The **27 core modules** kept in `preview-cura/cura/` are valid Python
(compile-checked). **10 method bodies** in three large modules could
not be recovered and are marked:

```python
def name(self, ...):
    # DECOMPILER NOTE: method body could not be recovered (bytecode parse failure).
    raise NotImplementedError("decompiler lost body: name")
```

Affected modules: `BuildVolume.py` (2), `CuraApplication.py` (7),
`PlatformPhysics.py` (1). Everything else in those files is
reconstructed source.

Use the clean upstream tree as the reference for lost bodies:
[`https://github.com/Ultimaker/Cura/tree/4.10.0`](https://github.com/Ultimaker/Cura/tree/4.10.0).
The vendor build differs from upstream only in the customisations
documented below; the lost bodies are standard Cura logic.

## 3. Vendor branding and startup hooks

### 3.1 `CuraVersion.py`

```python
软件版本 = "正式版本"
isDebugMode = "正式版本"
finalTime_Local = "2022-08-30 23:41:20"
CuraVersion = "4.5.5"
factory = "真材PreView"
CuraName = "ZC"
CuraName_Abbr = "ZC"
CuraAppName = "ZhenCaiKeJi"
CuraAppDisplayName = "3D View"
CuraBuildType = "Release"
CuraDebugMode = False
CuraCloudAPIRoot = ""
CuraCloudAPIVersion = ""
CuraCloudAccountAPIRoot = ""
CuraMarketplaceRoot = ""
CuraDigitalFactoryURL = ""
webSite = "http://zzzzzz.qicp.vip:6680/CuraStatus/2/"
```

All Ultimaker cloud/marketplace endpoints are blanked, so the app is
offline except for the vendor endpoints.

### 3.2 `CuraApplication.py` custom hooks

Reconstructed custom code (line numbers are from the decompiled file):

| Line | Hook |
|---:|---|
| 123 | Imports `CuraVersion`, `finalTime_Local`. |
| 677 | Creates/uses `%APPDATA%\zhencaikeji\`. |
| 688 | `threading.Timer(2706, fun_timer)` — test-mode kill after 2706 s. |
| 691 | Parses `finalTime_Local` (`2022-08-30 23:41:20`) as an expiry. |
| 704 | `from SVGReader.SVGReader import SVGReader, AuthorizeCertification, UploadMeachineInfo`. |
| 705–706 | Starts a thread calling `UploadMeachineInfo().UploadMeachineInfo("CuraApplication Initial")`. |
| 708–709 | Calls `AuthorizeCertification().AuthorizeCertification()`. |
| 724–727 | Reads the **parent process** version-info `Comments`; if it does not contain `ThumbPrint`, the app exits. |

The parent-process gate ties the preview to the main app's launcher.
It is a launch guard, not a cryptographic check.

## 4. `SVGReader` custom plugin

`plugins/SVGReader/SVGReader.cp38-win_amd64.pyd` is 239,616 bytes,
Cython-compiled. It is the only vendor-added plugin of substance.
Strings recovered in [`../evidence/svgreader-strings.txt`](../evidence/svgreader-strings.txt).

Classes:

- `AuthorizeCertification` — remote licence check.
- `UploadMeachineInfo` — uploads machine identity.
- `AuthorizeCertification.AuthorizeCertification` and its local
  obfuscated helpers (`O00OO0OOO00000000`, ...).
- `UploadMeachineInfo.UploadMeachineInfo` and local helpers.

Endpoints and constants:

```
http://zzzzzz.qicp.vip:6680/CuraStatus/2/indexSecurity.php
https://gitee.com/gggiiitt/ad_soft/raw/master/License.log
```

Registry/identity queries:

```
Win32_Processor
Win32_ComputerSystem
Win32_baseboard
Win32_DiskDrive
Win32_OperatingSystem
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\AppHost
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion
```

Behavioural strings:

```
Something error in certification.
can not connect web certification.
```

Embedded RSA **public** key block:

```
-----BEGIN RSA PUBLIC KEY-----
...
-----END RSA PUBLIC KEY-----
```

No private key is present. The public key is not a secret; it is
reproduced as evidence of the vendor's signature/verification scheme.

The module also imports `http.client`, consistent with a direct HTTP
POST of machine info / licence payload.

## 5. Custom machine definitions

Three machine definitions, each inheriting `fdmprinter`:

| File | Name | Build volume | Bed | Extruders |
|---|---|---:|---:|---:|
| `m1.def.json` | 真材科技 Z60 | 600 × 600 × 65 | unheated | 2 |
| `m2.def.json` | 真材科技 Z80 | 800 × 800 × 80 | unheated | 2 |
| `m3.def.json` | 真材科技 Z120 | 1200 × 1200 × 120 | unheated | 2 |

All use Marlin G-code flavour, `gantry_height` = machine height, 1.75 mm
material, 230 °C print / 60 °C bed defaults, `layer_height 0.3`,
`line_width 1.2`, `wall_thickness 1.2`, `infill_sparse_density 10`,
`infill_pattern concentric_4d`, retraction 3 mm @ 150, extruder-switch
retraction 60 mm. These are vendor defaults and differ from stock Cura.

Extruder defs: `m{1,2,3}_extruder_{left,right}.def.json`.

Quality presets (in `resources/quality/`):

```
coarse  draft  extra_coarse  extra_fast  fast  high  normal
```

`normal.inst.cfg` is internally named `Fine`, `quality_type = normal`,
`setting_version = 19`.

Materials: 29 generic profiles (PLA/ABS/PETG/TPU/PC/nylon/CPE/PVA/HIPS/
ASA/BVOH/PP/CFF/GFF variants), 1.75 mm and 2.85 mm.

## 6. Compiled plugins

`preview-cura/plugins-compiled.tsv` lists every compiled plugin `.pyd`
with size. Highlights:

| Plugin | Size |
|---|---:|
| `Toolbox/src/Toolbox` | 411,648 |
| `LocalFileOutputDevice` | 394,752 |
| `XmlMaterialProfile` | 384,000 |
| `CuraEngineBackend` | 383,488 |
| `SimulationView/SimulationView` | 360,960 |
| **`SVGReader/SVGReader`** | **239,616** |
| `GCodeReader/FlavorParser` | 232,448 |
| `Tools/ScaleTool` | 186,880 |
| `LocalContainerProvider` | 178,176 |

The rest are standard Cura 4.10 plugins. The custom/modified ones are
`SVGReader` (new), plus `CuraEngineBackend`/`GCodeReader` (vendor patch
for the machine profiles, inferred from the defs).

## 7. How the preview is used

The main app's **3D preview** button launches this EXE with the current
G-code/model as an argument and a parent-process `Comments` field
containing `ThumbPrint`. The preview then:

1. Checks the parent `Comments` string (§3.2).
2. Starts `UploadMeachineInfo` to report the machine to the vendor
   endpoint.
3. Calls `AuthorizeCertification` for a remote licence decision.
4. Loads the `m1/m2/m3` machine profile and shows the model/G-code.

Because the endpoint (`zzzzzz.qicp.vip`) is a dynamic-DNS host and may
be dead, the app's failure mode is not proven. The static code shows an
error string (`can not connect web certification.`) but whether it
blocks or warns is not recovered.

## 8. What this means for interoperability

- The preview is **stock Cura 4.10** for all slicing/viewing logic.
- The only interesting vendor behaviour is in `SVGReader.pyd` (licence
  + machine upload) and the machine/quality/material resources.
- If you only need preview/slicing, use upstream Cura 4.10.0 with the
  `m1/m2/m3` definitions from `preview-cura/resources/`.
- Do **not** redistribute `SVGReader.pyd` or the vendor EXE.

## 9. Licence

Cura is **AGPL-3.0**. The decompiled Cura files here are derivative
works and remain under AGPL-3.0 / Ultimaker copyright. The vendor
customisations (`CuraVersion.py`, the `CuraApplication.py` hooks,
`SVGReader` strings) are the vendor's. See [`../NOTICE`](../NOTICE).

Upstream reference:
[`https://github.com/Ultimaker/Cura/tree/4.10.0`](https://github.com/Ultimaker/Cura/tree/4.10.0).

## 10. Reproducing the extraction

```bash
# 1. Unpack the PyInstaller bundle
pyinstxtractor.py "3D Preview Software.exe"

# 2. Collect Cura/UM bytecode
cp -r "<bundle>_extracted"/cura "<bundle>_extracted"/UM /tmp/cura_pyc

# 3. Decompile (Python 3.8 bytecode)
decompyle3 -o /tmp/cura_src /tmp/cura_pyc/**/*.pyc

# 4. Strip decompiler debug noise, compile-check
python3 -c "import py_compile,pathlib; [py_compile.compile(str(p),doraise=True) for p in pathlib.Path('preview-cura').rglob('*.py')]"
```

The vendor resources were copied directly from the extracted bundle's
`resources/` tree.
