# ZCCAD static reverse-engineering findings

> **Superseded (2026-12-08).** This is an earlier high-level pass. The
> current analysis is `01-architecture.md` .. `11-gaps-and-open-questions.md`.
> Some paths here refer to an external LetterLab workspace and do not
> exist in this repo. Kept for history only.

Date: 2026-11-18. Scope: local S528 vendor installation, supplied manuals/config/G-code and prior LetterLab analysis. Read-only. No vendor binary/settings were modified and no license mechanism was bypassed.

## Artifact identity

| Artifact | SHA-256 |
|---|---|
| `S528/3D Print Software S528.exe` | `c5e71d26e50d55ee10d8c8b483b98e293d930899f69140f1c090fa4bdacc7490` |
| `S528/OutPutG.dll` | `b0bf0bb1941223bd90806ac3f75d7600165457f21fcc02c4a19118d63a3d05d6` |
| `S528/GcodePara.ini` (observed copy) | `9ec814f346ed5b65013c51e1cf4514c23c34ccf92acb5d892e82d5e55478bf22` |
| `S528/temp.gcode` (observed scratch output) | `df044104f29b261a8c351b1053b70aa143efc7d92489386715ceefe480b80741` |
| `work/corpus/arr.gcode` | `772df62b58edc78edc2711d534ce2fdfafb4ea6b74ea017be1a2e72ca84c4ec8` |
| `work/corpus/TES .gcode` | `59e763af123202a7762ec0ad5d2399cd8f019ad32c8de88fee298a0d9fb14018` |

Binary identification: main EXE is a .NET Framework 4.7 Windows GUI application. `OutPutG.dll` is managed .NET and lists types for UI output, geometry/path generation, machine/letter/color/footstep/panel settings. Native geometry, licensing and other vendor components are not exhaustively analyzed.

## Feature/parameter model recovered

Managed types include `letterShell`, `colorControl`, `footStep`, `preventCurl`, `connectWord`, `surroundSide`, `bottomFill`, `panelFill`, `baseplateGet`, `calculatePathPara`, `printf3D_base`, `gluePara`, `printf3D_Para`, `currentPara`, and machine/work-state types. The UI and `GcodePara.ini` expose sections:

`[letterShell]`, `[colorControl]`, `[footStep]`, `[preventCurl]`, `[surroundSide]`, `[ThousandColor]`, `[bottomFill]`, `[surfaceCalculate]`, `[printf3D_base]`, `[gluePara]`, `[panelFill]`, `[connectWord]`, `[boardCompensate]`, `[baseplateGet]`.

Use `.qoder/skills/letterlab-skill/reference/parameters.md` for the field-by-field ledger already compiled. Preserve vendor names including typos; display a friendly label separately in the new UI.

## G-code control flow/equations (decompiled evidence)

- Path generation starts in `calculateSideSlope`; it normalizes/splits work geometry, calculates initial coordinates and pre-side frame, then loops over layers and configured color zones, processing thickness/walls and switching tool as zones change.
- G-code output has dedicated `writeGcodeHead`, `writeGcodeTear`, coordinate/travel and contour emitters. It uses `G21`, absolute XYZ (`G90`), absolute E (`G82`), homes (`G28`), and explicit E resets (`G92 E0`). G91 sections make E relative too and are restored to G90; validators must model modes.
- Tool identity is selected from zone glue index; source switch logic sets active internal glue index to `iLayerGlueNo - 1` and emits `T<index>`.
- `getCurGlueDistance` reduces to `E = d * (width / filament_diameter)^3 / 2.4010421189752496` (with the configured width and filament diameter); existing reference analysis measures 0.134285714286 E/mm at 1.2 mm bead/1.75 mm filament.
- Footer park coordinates depend on machine selection (including X750 Y750 for selector 1); bed limits must be profile-derived, not hardcoded from one export.
- Header sequence/source has special handling for nozzle configuration and purge choreography. Avoid inferring a clean generic two-tool startup from the source subset alone; verify against corpus and intended machine profile.

These are behavioral findings only. Do not reuse decompiled method bodies in the independent product.

## Reference-generator baseline

Ran `.qoder/skills/letterlab-skill/scripts/selftest.py --quick` against existing fixture without product edits: **10/10 checks passed**. It explicitly skips slow golden-reference checks T6/T7 under `--quick`. It validates block/INSERT DXF, E/mm equation, zones-to-layers, hem layers, parser modal F, tool mapping, single-colour heater behavior and PNG generation. This does not prove all features or production readiness.

The current independent engine accepts DXF only. SVG and STL/STEP Letter input, some vendor sections and whole UI remain to implement. Known unresolved evidence (including bevel/top band and nozzle/filament details) is recorded in `reference/findings.md`.

## Runtime observation limits

The active ZCCAD window was observed once with accessibility tree and screenshot. A subsequent tab inspection timed out before action delivery; no settings were changed. Current Orca install is present but the located `AppData/Local/OrcaSlicer` folder is runtime/browser data, not source. No Orca source checkout or user custom-profile source was found in searched local paths. Fork implementation needs a clean source checkout and pinned base.

## Workspace preservation

At time of audit, S528 worktree is on `main`, HEAD `e6888a374442bb3e965ac15962b18b905ac49c64`, with 39 dirty/untracked entries. Do not reset, clean, checkout, or overwrite these. No implementation code was added in this continuation; only design/plan and this findings document are new.
