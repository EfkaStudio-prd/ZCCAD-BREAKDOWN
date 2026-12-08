# 08 — Build provenance

## 1. Why provenance is unusually good

The vendor shipped **PDB files** for the managed assemblies and did not
strip original source paths. That gives us the project tree, file names,
and (for public members) method names, even though Dotfuscator renamed
the shipped types.

## 2. Managed assemblies

| Assembly | Size | PE timestamp | Assembly ver | Product |
|---|---:|---|---:|---|
| `3D Print Software S528.exe` | 4,749,568 | epoch 0 (deterministic) | 1.0.0.0 | LitCAD |
| `OutPutG.dll` | 381,952 | 2024-05-29 | 1.0.0.0 | OutPutG |
| `MatterLib.dll` | 219,136 | 2024-05-26 | 1.0.0.0 | MatterLib |
| `NestingLibPort.dll` | 112,640 | 2024-05-26 | 1.0.0.0 | NestingLibPort |
| `lcdb.dll` | 61,952 | 2024-05-26 | 1.0.0.0 | lcdb |
| `lcinterface.dll` | 6,656 | 2024-05-26 | 1.0.0.0 | lcinterface |
| `clipper_library.dll` | 72,704 | 2024-05-07 | 1.0.0.0 | clipper_library |
| `ParaMeter.dll` | 103,424 | 2023-05-07 | 1.0.0.0 | ParaMeter |
| `DXFLib.dll` | 540,672 | 2023-11-27 | 1.0.0.0 | DXFLib |
| `DXFLibrary.dll` | 17,920 | 2024-05-22 | 1.0.0.0 | DXFLibrary |
| `INDALLB.dll` | 38,400 | 2021-11-02 | 0.0.0.2 | INDALLB |
| `LitMath.dll` | 25,600 | 2017-08-19 | 0.0.1.0 | LitMath |
| `netDxf.dll` | 604,672 | 2016-11-08 | 2.0.1.0 | netDxf |
| `Newtonsoft.Json.dll` | 711,952 | (future date) | 13.0.0.0 | Json.NET 13.0.3 |
| `SharpGL*.dll` | 4 files | 2023-09-18 | 2.4.0.0 | SharpGL |

The main EXE has a **zero PE timestamp**, which is typical of
deterministic builds. The dependency timestamps cluster in
**2024-05-07 .. 2024-05-29**, so this is a May 2024 build of a project
whose last major edits were 2023–2024.

`netstandard2.1/` contains parallel copies (`MatterLib`,
`clipper_library`, `Newtonsoft.Json`) for the .NET Standard target.
Their PE timestamps are also post-dated / future (a known PE quirk with
some deterministic build tooling); do not use them as real dates.

`Newtonsoft.Json` reports `13.0.3.27908`; the PE timestamp is a future
date (2067), another deterministic-build artefact.

## 3. PDB source tree

`binaries/pdb/` contains:

```
LitCAD.pdb
lcdb.pdb
lcinterface.pdb
LitMath.pdb
OutPutG.pdb
MatterLib.pdb
NestingLibPort.pdb
clipper_library.pdb
ParaMeter.pdb
DXFLib.pdb
```

The full source list (228 entries) is in
[`../evidence/pdb-source-files.txt`](../evidence/pdb-source-files.txt).
Representative paths:

```
lcdb/database.cs
lcdb/entity/{arc,circle,line,polyline,polysline,text,...}.cs
lcdb/filer/xmlfiler.cs
lcdb/table/{layertable,blocktable,dbtable}.cs

outputg/outkf.cs
outputg/outkf.designer.cs
outputg/workdata.cs
outputg/formview.cs
outputg/formfileoutput.cs
outputg/class1.cs

nestinglibport/nest.cs
nestinglibport/util/{placementworker,nfputil,svgutil,geometryutil,...}.cs
nestinglibport/data/{placement,result,segment,...}.cs

clipper_library/{clipper,intpointsorter,polygonextensions,...}.cs
```

This confirms:

- The main project is **`LitCAD`** (namespace/folder), with `lcdb`,
  `lcinterface`, `LitMath` as the CAD layers.
- The output engine is a separate project **`OutPutG`** with
  `OutKF.cs` as the single large class.
- The nesting engine is **`NestingLibPort`**, a port of an
  HP-origin placement library (files `nfputil.cs`, `placementworker.cs`,
  `svgutil.cs`).
- `clipper_library` is a C# port of Angus Johnson's Clipper.

Note the source files use **lowercase** names (`outkf.cs`) while the
classes are PascalCase (`OutKF`). The decompiled files are named after
the classes.

## 4. Native components

| Component | Version | Date | Notes |
|---|---|---|---|
| `SamGeomCore.dll` | 7.3.0 | 2014-01-09 | Geometry kernel (20.5 MB). |
| `SamGeomExchange.dll` | 7.3.0 | 2014-01-09 | Exchange/IO. |
| `SamGeomApp.dll` | 7.3.0 | 2014-01-09 | Application layer. |
| `dog_windows*.dll` | 2.52.1.128338 | 2022-06-14 | SuperDog. |
| `dogdnert*.dll` | 4.10 | — | .NET envelope. |
| `FreeImage.dll` | 3.15.4 | 2013-07-22 | Image IO. |
| `Poco*.dll` | 1.5.0 | — | C++ support. |
| `3D Preview Software.exe` | 3.6.0.22 | 2024-06-17 | PyInstaller/Cura. |

Full table with hashes: [`09-native-binaries.md`](09-native-binaries.md)
and [`../inventory/native-binaries.md`](../inventory/native-binaries.md).

## 5. Preview build provenance

The Cura bytecode retains:

```
Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\...
Compiled at: 2024-04-17 21:12:04
Python 3.8.20 (Clang 18.1.8)
```

So the preview was built on **2024-04-17** from a Cura **4.10.0** tree
at `F:\Cura410\Build\cura-build-4.10.0`, using Python 3.8.20, then
frozen with PyInstaller. The wrapper PE timestamp is **2024-06-17**,
the same day as the vendor log — i.e. the package was assembled/tested
on that date.

## 6. Timeline (inferred)

| Date | Event |
|---|---|
| 2017-08-19 | `LitMath` build. |
| 2021-11-02 | `INDALLB` build. |
| 2023-05-07 | `ParaMeter` build. |
| 2023-09-18 | SharpGL build. |
| 2023-11-27 | `DXFLib` build. |
| 2024-04-17 | Cura preview bytecode compiled. |
| 2024-05-07 | `clipper_library` build. |
| 2024-05-22 | `DXFLibrary` build. |
| 2024-05-26 | `lcdb`, `lcinterface`, `MatterLib`, `NestingLibPort`. |
| 2024-05-29 | `OutPutG` build. |
| 2024-06-17 | Preview EXE, package assembly, vendor log. |

This is consistent with a **May 2024 code freeze** and a **June 2024
packaging** of an app whose CAD base dates back to ~2017.

## 7. Caveats

- PE timestamps can be forged or deterministic; use them as ordering
  hints, not proof.
- The `netstandard2.1/` copies and `Newtonsoft.Json` future timestamps
  are build-tool artefacts.
- The Virbox-wrapped `protected\LitCAD.exe` is absent; we only see the
  unprotected managed assembly.
- We did not recover the exact compiler version for the C# assemblies;
  the PDB format and `.NET 4.7` target are the reliable signals.
