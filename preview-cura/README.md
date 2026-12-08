# preview-cura/

The bundled **3D Preview Software** is a PyInstaller x64 bundle of
**Ultimaker Cura 4.10.0**, re-branded `4.5.5` / `3D View` /
`ZhenCaiKeJi`. The 272 MB EXE is **not** committed; this folder holds
the decompiled Python, the vendor resources, and the plugin inventory.

## Contents

```
cura/                  decompiled core Cura modules (27 files, valid Python)
plugins/               decompiled selected plugins
resources/
  definitions/         m1/m2/m3 custom machine defs
  extruders/           left/right extruder defs
  quality/             7 quality presets
  materials/           29 generic material profiles
  bundled_packages/    cura.json, uranium.json
plugins-compiled.tsv   every compiled plugin .pyd + size
```

## Identity

| Property | Value |
|---|---|
| Embedded Cura version | `4.5.5` (vendor rebrand of 4.10.0) |
| Bytecode source path | `F:\Cura410\Build\cura-build-4.10.0\...` |
| Compiled | `2024-04-17 21:12:04`, Python 3.8.20 |
| App name | `ZhenCaiKeJi` / `3D View` |
| Vendor site | `http://zzzzzz.qicp.vip:6680/CuraStatus/2/` |

## Custom machine profiles

| Def | Name | Build volume | Extruders |
|---|---|---:|---:|
| `m1.def.json` | 真材科技 Z60 | 600 × 600 × 65 | 2 |
| `m2.def.json` | 真材科技 Z80 | 800 × 800 × 80 | 2 |
| `m3.def.json` | 真材科技 Z120 | 1200 × 1200 × 120 | 2 |

All Marlin flavour, unheated bed, 1.75 mm, 230 °C, layer 0.3,
line width 1.2, infill 10 % `concentric_4d`.

## Vendor hooks

- `cura/CuraVersion.py` — brand/version/endpoints.
- `cura/CuraApplication.py` — `%APPDATA%\zhencaikeji`, test kill timer
  (2706 s), expiry `2022-08-30`, `SVGReader` import, parent-process
  `Comments` must contain `ThumbPrint`.
- `plugins/SVGReader/` — `AuthorizeCertification` +
  `UploadMeachineInfo`, endpoint
  `http://zzzzzz.qicp.vip:6680/CuraStatus/2/indexSecurity.php`,
  fallback log `https://gitee.com/gggiiitt/ad_soft/raw/master/License.log`,
  embedded RSA public key, WMI registry queries.
- Strings: [`../evidence/svgreader-strings.txt`](../evidence/svgreader-strings.txt).

## Decompilation quality

All 356 Cura/UM `.pyc` were decompiled with `decompyle3`; output was
stripped of parser noise. **10 method bodies** could not be recovered
and are marked `NotImplementedError("decompiler lost body: ...")` in
`BuildVolume.py`, `CuraApplication.py`, `PlatformPhysics.py`. Every
other kept module compiles as valid Python.

Use upstream Cura 4.10.0 for the lost bodies:
`https://github.com/Ultimaker/Cura/tree/4.10.0`.

## Licence

Cura is **AGPL-3.0**. These decompiled files are derivative works and
remain under AGPL-3.0 / Ultimaker copyright. See
[`../NOTICE`](../NOTICE) and [`../docs/07-cura-preview.md`](../docs/07-cura-preview.md).
