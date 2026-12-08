# binaries/

Vendor build artefacts. This folder intentionally contains **only
PDBs**; large native/PE binaries are not committed.

## `pdb/`

Vendor PDB files for the main managed assemblies:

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

They retain original source paths (e.g. `outputg/outkf.cs`,
`lcdb/entity/line.cs`) and are the main reason the decompiled tree is
navigable. The full source list is in
[`../evidence/pdb-source-files.txt`](../evidence/pdb-source-files.txt).

## Not committed

The 272 MB `3D Preview Software.exe` and the large SamGeom/POCO/
FreeImage/SuperDog DLLs are **not** in this repository (GitHub's hard
file limit is 100 MB). Their hashes and metadata are in:

- [`../inventory/native-binaries.md`](../inventory/native-binaries.md)
- [`../inventory/files.csv`](../inventory/files.csv)

## Why PDBs matter

- Confirm project layout and file names independent of obfuscation.
- Provide method/source hints for the decompiled code.
- Prove build provenance (see
  [`../docs/08-build-provenance.md`](../docs/08-build-provenance.md)).

## Legal

PDBs are vendor build artefacts containing proprietary symbol/source
metadata. They are included for interoperability research only. See
[`../NOTICE`](../NOTICE).
