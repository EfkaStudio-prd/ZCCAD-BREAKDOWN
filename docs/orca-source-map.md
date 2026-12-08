# OrcaSlicer source and installed profile reconnaissance

> **Not part of this breakdown.** This is unrelated OrcaSlicer
> reconnaissance from the same workstation. Kept for reference only.

Date: 2026-11-18. Source branch and profile inspection only; no Orca source files modified.

## Source baseline

- Repo: `https://github.com/OrcaSlicer/OrcaSlicer`
- Local source clone: `C:/Users/Pongo/Downloads/OrcaSlicer-LetterMode`
- Isolated worktree: `C:/Users/Pongo/Downloads/OrcaSlicer-LetterMode/.worktrees/letter-mode`
- Branch: `feat/letter-mode-ui`
- Pinned base: `12c9ee813b0c85a776a7dfdb2d1fcb8729f526b0` (`Brim filament for features (#17655)`, 2026-11-17)
- Worktree clean at reconnaissance start; no source code changes in this task.
- License: AGPL-3.0. Fork distribution requires following its license obligations.

## Existing native features relevant to Letter Mode

- Main Prepare/Preview and model import/export are centered in `src/slic3r/GUI/Plater.cpp` and `Plater.hpp`.
- `GUI_App.cpp` already advertises imported `.stl`, `.step`, `.stp`, `.svg`, and other mesh/project formats. The normal mesh path already loads model formats through `Model::read_from_file`.
- Existing experimental CAD tab is compiled behind `SLIC3R_CAD` (`CMakeLists.txt` option enabled by default in this checkout). `MainFrame.cpp` adds a Design tab when enabled.
- `src/slic3r/GUI/CAD/DesignPanel.cpp` already imports SVG sketches, STEP solids using `GeometryEngine::read_step_solids`, and STL/OBJ meshes using Orca's `TriangleMesh` reader. This is a distinct CAD authoring workflow, not proof that every imported item can be sent through ordinary FDM slicing as a letter outline.
- Existing CAD sources are substantial and enabled with OCCT requirements; reusing this tab directly would couple Letter Mode to broad parametric CAD behavior. Prefer Plater preview/viewport and shared import/geometry primitives where feasible.
- DXF import was not found in the standard open-file supported formats or inspected CAD import handlers. DXF support is a new import/conversion task.
- G-code generation/export path is in `src/libslic3r/GCode.cpp`; UI/background export is in `src/slic3r/GUI/BackgroundSlicingProcess.cpp`, with ordinary slicer toolpath generation. Letter Mode should be an isolated path and not route through standard FDM slicing by accident.
- Likely UI integration files: `src/slic3r/GUI/MainFrame.cpp/.hpp` for view/nav, `Plater.cpp/.hpp` for viewport/model state, `GUI_App.cpp` for file support, plus a new settings/letter module. Exact modification choices need prototype/build constraints.
- Windows build entry is `build_win.bat`; it expects MSVC/Visual Studio and dependencies and can download/build many native dependencies. No native build was attempted during reconnaissance.

## Existing user machine profile (Roaming data; read-only)

Path: `C:/Users/Pongo/AppData/Roaming/OrcaSlicer/user/default`

- Machine: `machine/Iguana 800 - 1.2 Nozzle.json`
  - inherits `MyMarlin 0.4 nozzle`; generic Marlin model
  - nozzle diameter `[1.2, 1.2, 1.2]`, 800x800 printable area, printable height 65
  - custom machine start/end G-code includes `G82`, tool T0/T1, 85 mm purge/retract, park X750 Y750, shutdown; preserve exactly as user-managed profile, do not overwrite.
- Process: `process/0.30mm Channel Letter @Iguana.json`, inherits `0.20mm Standard @MyMarlin`, layer_height 0.3. This is an ordinary Orca process preset, not proven ZCCAD-equivalent.
- Filament: `filament/Iguana PLA @Iguana.json`, inherits Generic PLA, PLA, nozzle temp 230.
- The profile values are useful machine metadata but not evidence that Orca's regular slicer produces the ZCCAD letter path.

## Integration implications / rulings

- Preserve existing custom Orca profile and install data; new Letter Mode should use a separately named/identified profile or template and not mutate the user's presets automatically.
- Reuse Orca import support for STL/STEP/SVG only after imposing the letter-only input contract; implement DXF separately.
- Don't fork the CAD Design tab wholesale. Letter Mode needs task-oriented sliders, templates, shell/zone/pangkon controls and a ZCCAD-dialect generator, not generic CAD operations.
- Geometry previews should use Orca viewport where possible; preview agreement with the distinct Letter Mode toolpath is a separate acceptance criterion.
