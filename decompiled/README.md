# decompiled/

ILSpy (`ilspycmd -p`) output for the vendor managed assemblies.

- **423 `.cs` files / 440 total files** across 11 assemblies.
- Names reflect the shipped (Dotfuscated) type names, so many are
  numeric (`_341060266.cs`) or Unicode (`ᜀ.cs`).
- Third-party libraries (`Newtonsoft.Json`, `SharpGL*`, `netDxf`) are
  **inventory-only** and are not decompiled here.

## Assemblies

| Folder | Assembly | What to look at |
|---|---|---|
| `3D Print Software S528/` | `LitCAD 1.0.0.0` | Entry point (`-.cs`), Dotfuscator runtime + SuperDog (`341060266.cs`), WinForms (`LitCAD.Windows/...`). |
| `OutPutG/` | `OutPutG 1.0.0.0` | The G-code engine. Start at `OutPutG/OutKF.cs` (14,663 lines). |
| `MatterLib/` | `MatterLib 1.0.0.0` | Mesh/infill/geometry helpers. |
| `NestingLibPort/` | `NestingLibPort 1.0.0.0` | HP-origin nesting engine. |
| `lcdb/` | `lcdb 1.0.0.0` | CAD document DB, entities, XML filer. |
| `lcinterface/` | `lcinterface 1.0.0.0` | CAD UI interfaces. |
| `LitMath/` | `LitMath 0.0.1.0` | 2D/3D math. |
| `clipper_library/` | `clipper_library 1.0.0.0` | Clipper polygon boolean/offset. |
| `DXFLib/` | `DXFLib 1.0.0.0` | Low-level DXF. |
| `DXFLibrary/` | `DXFLibrary 1.0.0.0` | Second DXF writer/reader. |
| `ParaMeter/` | `ParaMeter 1.0.0.0` | INI + password helpers. |
| `INDALLB/` | `INDALLB 0.0.0.2` | Industrial HMI-style controls. |

## Entry points

- `3D Print Software S528/-.cs` — `_173B` `[STAThread] Main`, runs
  `MainWin.Instance`.
- `3D Print Software S528/341060266.cs` — Dotfuscator runtime, string
  decrypt, `haspdnert_dispatch_ctx` P/Invokes.
- `OutPutG/OutPutG/OutKF.cs` — `thread_pro_func` → `writeGcodeHead`
  → `writeGcodeCoordinate` → `writeGcodeTear`.

## Caveats

- Dotfuscator control-flow junk (`if (45 - 45 == 0)`) is preserved.
- Private names are numeric/Unicode; the shipped rename maps do not
  match this build.
- String literals appear as cipher arguments; decoded strings are in
  [`../symbols/decrypted-strings.csv`](../symbols/decrypted-strings.csv).

See [`../docs/01-architecture.md`](../docs/01-architecture.md) and
[`../docs/06-symbol-recovery.md`](../docs/06-symbol-recovery.md).
