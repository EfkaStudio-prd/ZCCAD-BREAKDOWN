# 09 — Native binaries

All native PE metadata and hashes are in
[`../inventory/native-binaries.md`](../inventory/native-binaries.md) and
[`../inventory/files.csv`](../inventory/files.csv). This document
explains what each component is.

> **Not committed:** the 272 MB preview EXE and the large SamGeom
> DLLs. Only hashes/metadata are in this repo. The preview's extracted
> Python/resources are in [`../preview-cura/`](../preview-cura/).

## 1. Summary

| File | Arch | Size | Version | Role |
|---|---|---:|---|---|
| `3D Preview Software.exe` | x64 | 272,327,453 | 3.6.0.22 | PyInstaller/Cura preview. |
| `SamGeomCore.dll` | x86 | 20,468,224 | 7.3.0 | Geometry kernel. |
| `SamGeomExchange.dll` | x86 | 8,394,240 | 7.3.0 | Geometry exchange/IO. |
| `SamGeomApp.dll` | x86 | 4,269,568 | 7.3.0 | Geometry application layer. |
| `SamGeomViz.dll` | x86 | 2,758,656 | 7.3.0 | Visualisation. |
| `FreeImage.dll` | x86 | 2,888,192 | 3.15.4 | Image IO. |
| `PocoFoundation.dll` | x86 | 1,392,640 | 1.5.0 | POCO runtime. |
| `PocoZip.dll` | x86 | 216,064 | 1.5.0 | ZIP support. |
| `dog_windows_3155242.dll` | x86 | 4,669,440 | 2.52.1 | SuperDog API. |
| `dog_windows_x64_3155242.dll` | x64 | 5,728,768 | 2.52.1 | SuperDog API (x64). |
| `dogdnert.dll` | x86 | 276,764 | 4.10 | SuperDog .NET envelope. |
| `dogdnert_x64.dll` | x64 | 402,716 | 4.10 | SuperDog .NET envelope (x64). |

## 2. SamGeom 7.3.0

A commercial 3D geometry kernel (2014). Four modules:

- **Core** — B-rep/solid modelling, booleans, fillets.
- **Exchange** — import/export (STEP/IGES/other).
- **App** — higher-level application services.
- **Viz** — rendering.

The managed app links it for heavy 3D/geometry operations (likely mesh
generation for the 3D simulation and DXF/SVG processing). The exact
API surface is native and was not reversed.

Licensing: proprietary; treat as a third-party component with its own
terms.

## 3. SuperDog (Thales/SafeNet)

`dog_windows*` implements the dongle API; `dogdnert*` is the .NET
envelope runtime. The managed side calls
`haspdnert_dispatch_ctx` from `341060266.cs` (see
[`05-protection-and-licensing.md`](05-protection-and-licensing.md)).

These DLLs are the **runtime**, not the protection logic. The feature
checks live in the protected executable and/or the dongle.

## 4. POCO 1.5.0

`PocoFoundation.dll` + `PocoZip.dll` provide C++ runtime utilities
(strings, filesystem, threads, ZIP). They are dependencies of another
native component (likely SamGeom or FreeImage) rather than the managed
app.

## 5. FreeImage 3.15.4

Image import/export (JPG/PNG/TIFF/BMP). Used for the special-shape JPG
assets and possibly thumbnails/preview. Old (2013) build.

## 6. `3D Preview Software.exe`

PyInstaller one-file/one-dir bundle. It extracts a Python 3.8 runtime,
Cura/UM modules, Qt/PyQt5, and compiled plugins to a temp directory at
launch. The PyInstaller archive was unpacked and the Cura modules
decompiled; see [`07-cura-preview.md`](07-cura-preview.md).

The PE metadata (company `Beijing ThumbPrintTechnology`, product
`3D Word Slicer`, version `3.6.0.22`) differs from the embedded Cura
branding (`4.5.5`, `3D View`, `ZhenCaiKeJi`). The wrapper identity is
the vendor's host product; the content is Cura.

## 7. Managed native-ish companions

Although not native PE, these are worth noting:

- `Newtonsoft.Json 13.0.3` — JSON.
- `netDxf 2.0.1` — DXF.
- `SharpGL 2.4.0` — OpenGL.
- `clipper_library` — Clipper port.
- `NestingLibPort` — HP-origin nesting.

Their managed metadata is in
[`../inventory/assemblies.md`](../inventory/assemblies.md).

## 8. Hashes

The full SHA-256 manifest is
[`../inventory/hashes.sha256`](../inventory/hashes.sha256). Every native
file's hash and PE fields are in
[`../inventory/native-binaries.md`](../inventory/native-binaries.md).

## 9. Legal

All native components are proprietary third-party products. They are
**not** included in this repository (except PDBs, which are vendor build
artefacts). Only metadata/hashes and analysis are published. See
[`../NOTICE`](../NOTICE).
