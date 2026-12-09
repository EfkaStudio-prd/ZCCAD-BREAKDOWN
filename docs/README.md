# Documentation index

Current analysis (2026-12-08):

| Document | Contents |
|---|---|
| [`01-architecture.md`](01-architecture.md) | Product identity, process layout, managed layer graph, entry point, UI forms, execution/data flow. |
| [`02-feature-model.md`](02-feature-model.md) | The 14 INI sections / 230 keys, model classes, UI labels, feature status. |
| [`03-gcode-engine.md`](03-gcode-engine.md) | `OutPutG.OutKF` deep dive: pipeline, tool changes, E formula, header/footer, captured output. |
| [`04-file-formats.md`](04-file-formats.md) | `.litcad`, `.dxf`, `ParaData.dat`, `Serial.ini`, `GcodePara.ini`, `.gcode`, `.ssp`, maps. |
| [`05-protection-and-licensing.md`](05-protection-and-licensing.md) | Virbox, SuperDog, Dotfuscator, runtime logs, Cura licence hooks. No bypass details. |
| [`06-symbol-recovery.md`](06-symbol-recovery.md) | Dotfuscator maps, string-decryption algorithm, seeds, coverage, limits. |
| [`07-cura-preview.md`](07-cura-preview.md) | Cura 4.10 repack, branding, custom plugin endpoints/RSA key, machine resources. |
| [`08-build-provenance.md`](08-build-provenance.md) | PDB source tree, timestamps, assembly versions, compiler/runtime evidence. |
| [`09-native-binaries.md`](09-native-binaries.md) | SamGeom, SuperDog, POCO, FreeImage, preview EXE. |
| [`10-reproduction.md`](10-reproduction.md) | Exact tool commands and expected outputs. |
| [`11-gaps-and-open-questions.md`](11-gaps-and-open-questions.md) | What is not proven, decompiler limits, unexecuted branches. |
| [`12-orca-litcad-profiles.md`](12-orca-litcad-profiles.md) | Proven LitCAD settings translated to stock OrcaSlicer profiles (installed + CLI-slice verified): parameter-by-parameter mapping, E/mm flow calibration, deviations (wall band, pangkon), usage. |
| [`13-litcad-studio.md`](13-litcad-studio.md) | LitCAD Studio web app (`litcad-studio/`): slider/numeric UI replacing WinForms, live 3D preview, DXF/text sources, LitCAD-dialect G-code/INI generation, verification and deviations. |
| [`14-letter-styles.md`](14-letter-styles.md) | Letter style templates in LitCAD Studio (18 styles), preset⇄style composition rule (presets stay 25 mm/15 mm), separate_parts template index and STL preview. |
| [`15-bkk-letterlabs-plan.md`](15-bkk-letterlabs-plan.md) | Plan for BKK LetterLabs Studio: recommended stack (no Prusa/Orca fork, clean-room dialect core + Orca CLI), phased roadmap, and the ZCCAD golden-capture list (E1–E13, M1–M2) still needed. |

Earlier reconnaissance notes, kept for history:

| Document | Status |
|---|---|
| [`zccad-static-findings.md`](zccad-static-findings.md) | Earlier high-level pass. Partially superseded by `01`–`11`; some paths refer to an external LetterLab workspace and do not exist in this repo. |
| [`zccad-feature-status.md`](zccad-feature-status.md) | Earlier feature/gap table. Useful as a checklist, but values and claims must be checked against `inventory/ini-*.csv` and the decompiled code. |
| [`zccad-ui-observation-2026-11-18.md`](zccad-ui-observation-2026-11-18.md) | One-screenshot UI observation. Still useful for visible labels. |
| [`orca-source-map.md`](orca-source-map.md) | Unrelated OrcaSlicer reconnaissance from the same workstation. Not part of the S528 breakdown. |
