# 01 — Architecture

## 1. Product identity

| Property | Main app | Preview app |
|---|---|---|
| File | `S528/3D Print Software S528.exe` | `S528/3D Preview Software.exe` |
| Runtime | .NET Framework 4.7, x86 (`0x014c`) | PyInstaller, CPython 3.8, x64 (`0x8664`) |
| Framework | WinForms + LitCAD + SharpGL | Qt 5 / PyQt5 + Cura 4.10.0 |
| Assembly / product | `LitCAD 1.0.0.0` | `3D Word Slicer 3.6.0.22` |
| Visible brand | **ZCCAD** / 真材科技 | **3D View** / `ZhenCaiKeJi` |
| Main role | CAD editing + letter G-code generation | Model/G-code preview + slicing |
| Native kernel | SamGeom 7.3 (optional), Clipper, FreeImage | CuraEngine 4.10 |

The two programs are independent. The main app is not a wrapper around
Cura, and the preview app is not required for G-code generation.

## 2. Process and folder layout

The vendor folder mixes both programs and their data:

```
S528/
├─ 3D Print Software S528.exe     main .NET app
├─ 3D Preview Software.exe        PyInstaller/Cura preview (272 MB)
├─ LitCAD.exe.ssp                 Virbox Protector project config
├─ LitCAD.pdb, OutPutG.pdb, ...   vendor PDBs
├─ ParaData.dat                   BinaryFormatter MachinePara
├─ Serial.ini                     machine parameters
├─ GcodePara.ini                  230-key process parameters
├─ log.txt                        vendor serial/verification log
├─ log                            large runtime log (2.9 MB)
├─ Languages/{ChineL,EnglishL}.txt
├─ Map.xml, Map.0.xml, Map.1.xml  Dotfuscator rename maps
├─ dog*.dll, dogdnert*.dll        SuperDog runtime
├─ SamGeom*.dll                   geometry kernel
├─ Poco*.dll, FreeImage.dll       support libraries
├─ lib/                           preview Python runtime/plugins
├─ cura/                          preview Python modules
├─ resources/                     preview Cura machine/material defs
├─ plugins/                       preview compiled plugins
├─ special_shape/                 vendor special-shape DXF/JPG sets
└─ *.gcode                        captured output samples
```

The main app writes `log.txt` and a `log` runtime file. The captured
`log.txt` shows a serial-verification attempt followed by normal app
start and exit:

```
2024-06-17 14:07:59: 开始验证序列号
2024-06-17 14:08:01: 本地序列号不存在
2024-06-17 14:08:01: 即将销毁verif
2024-06-17 14:08:01: 程序启动
...
```

The meaning of the serial check is covered in
[`05-protection-and-licensing.md`](05-protection-and-licensing.md).

## 3. Managed assembly graph

The main executable is a single large assembly (`LitCAD`) plus 20
managed dependencies. The dependency direction is:

```
                         ┌──────────────────────────────┐
                         │ 3D Print Software S528.exe   │
                         │ (LitCAD, WinForms, 251 types)│
                         └──────────────┬───────────────┘
        ┌───────────────┬───────────────┼───────────────┬────────────────┐
        │               │               │               │                │
   lcdb (CAD DB)   lcinterface     LitMath        clipper_library   OutPutG
        │               │               │               │          (OutKF)
        │               │               │               │                │
   DXFLib/DXFLibrary/netDxf     MatterLib        NestingLibPort     ParaMeter
        │                                                               │
   SharpGL (OpenGL)                                             IniFile/password
```

Exact references (from `inventory/assemblies.json`):

- `3D Print Software S528.exe` → `mscorlib`, `System`,
  `System.Drawing`, `System.Windows.Forms`, `lcdb`, `lcinterface`,
  `LitMath`, `clipper_library`, `OutPutG`, `NestingLibPort`,
  `MatterLib`, `DXFLib`, `netDxf`, `SharpGL.SceneGraph`.
- `OutPutG` → `lcdb`, `lcinterface`, `LitMath`, `clipper_library`,
  `MatterLib`, `NestingLibPort`, `ParaMeter`, `DXFLib`, `netDxf`,
  `System.Windows.Forms`, `System.Drawing`.
- `MatterLib` → `clipper_library`, `Newtonsoft.Json`.
- `NestingLibPort` → `clipper_library`, `MatterLib`, `Newtonsoft.Json`.

Full graph: [`../inventory/reference-graph.md`](../inventory/reference-graph.md).

## 4. Roles of the main libraries

| Assembly | Role | Notable types |
|---|---|---|
| `lcdb.dll` | LitCAD document database: entities, layers, blocks, colours, XML filer | `Database`, `Entity`, `Line`, `Arc`, `Circle`, `Polyline`, `PolySline`, `Text`, `Block`, `Layer`, `XmlFiler` |
| `lcinterface.dll` | CAD UI interfaces | `ICanvas`, `ICommand`, `IDocument`, `IPresenter`, `IGraphicsDraw` |
| `LitMath.dll` | 2D/3D math | `Vector2`, `Vector3`, `Matrix3`, `Matrix4`, `Line2`, `Circle2`, `Rectangle2`, `Quaternion` |
| `clipper_library.dll` | Clipper polygon offset/boolean library | `Clipper`, `ClipperOffset`, `IntPoint`, `PolyTree` |
| `DXFLib.dll` | Low-level DXF reader/writer | `DXFDocument`, `DXFEntity`, `DXFLine`, `DXFArc`, `DXFCircle`, `DXFPolyline`, `DXFText`, `DXFHatch`, ... |
| `DXFLibrary.dll` | Second DXF writer/reader (older/simpler) | `Document`, `Writer`, `Entity`, `Line`, `PolyLine`, `Insert`, `Block` |
| `netDxf.dll` | Third DXF library (v2.0.1) | `DxfDocument`, `EntityObject`, `Spline`, `Hatch`, ... |
| `MatterLib.dll` | Mesh/geometry/infill helpers | `Infill`, `Triangulate`, `PolygonHelper`, `Aabb`, `Ray`, `Vector2/3`, `Matrix4X4` |
| `NestingLibPort.dll` | HP-origin nesting engine (genetic algorithm) | `Nest`, `NestPath`, `PlacementWorker`, `GeneticAlgorithm`, `Individual`, `NfpUtil` |
| `ParaMeter.dll` | INI and password helpers | `IniFile`, `password`, `Key`, `UserControlPara` |
| `INDALLB.dll` | Industrial HMI-style controls / lamp/button/status widgets | `Lamp`, `Button`, `Numerical`, `StatusShow`, `CADShow` |
| `OutPutG.dll` | Letter path and G-code engine | `OutKF`, `WorkData`, `letterShell`, `colorControl`, `footStep`, `preventCurl`, `surroundSide`, `bottomFill`, `panelFill`, `connectWord`, `baseplateGet`, `printf3D_base`, `gluePara`, `printf3D_Para`, `currentPara` |
| `SharpGL*.dll` | OpenGL scene graph / WinForms control | `OpenGLControl`, `Scene`, `Polygon`, `Light`, shaders |
| `Newtonsoft.Json.dll` | JSON serialization | standard Json.NET 13.0.3 |

## 5. Entry point and startup

The entry point is in the file `decompiled/3D Print Software S528/-.cs`
(class `_173B`):

```csharp
internal static class _173B
{
    [STAThread]
    private static void ᜀ()
    {
        _341060266._52341825();                 // Dotfuscator/licence runtime init
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(MainWin.Instance);     // LitCAD.Windows.MainWin singleton
        _341060266._52341826();                 // runtime cleanup
    }
}
```

`_341060266` is the Dotfuscator-generated runtime/licence class
(359 KB). `_52341825` initializes the obfuscation/licence context and
can call `Environment.Exit(-1)` on failure. `_52341826` releases it.
The class also contains the `haspdnert_dispatch_ctx` P/Invoke wrappers
for `dogdnert*.dll` (SuperDog). See
[`05-protection-and-licensing.md`](05-protection-and-licensing.md).

`MainWin` is a WinForms MDI container (`MainWin.Instance`). On startup
it:

1. Loads `ParaData.dat` into a `MachinePara` object via
   `SerialWorkData.UnSerializeCalibWorkData`.
2. Loads/creates `Serial.ini` (`[MachineP]`) through `IniFile`.
3. Loads the language file (`Languages/EnglishL.txt` or `ChineL.txt`).
4. Creates the MDI child `DocumentForm` for CAD documents.
5. Wires the menu/toolbars and the letter-output UI (`OutKF`).

Relevant methods in `decompiled/3D Print Software S528/LitCAD.Windows/MainWin.cs`:
`SavePara`, `FileSaveDxf`, `OnFileSaveF`, `SetControl*`, `GetDYModeFun`,
`GetMarkAxisPosF`, `DispYdxP`, and the `_173*` event handlers.

## 6. Main UI form inventory

The main assembly contains these WinForms types:

| Form / control | Role |
|---|---|
| `LitCAD.Windows.MainWin` | MDI main window, menu, machine size, toolbar, language, 3D preview/WiFi buttons. |
| `LitCAD.Windows.DocumentForm` | CAD document editor: draw/modify/mirror/rotate/combine/break, layer and colour menus, array/sequence editor. |
| `LitCAD.Windows.LayersManagementForm` | Layer manager. |
| `LitCAD.Windows.PLPara` | Parameter form. |
| `LitCAD.Windows.ScaleF` | Scale dialog. |
| `LitCAD.Windows.Language` | Language selection. |
| `LitCAD.Windows.AutoGenDB` | Automatic base-plate generation. |
| `_3dsimu` | 3D simulation/preview window. |
| `dispKJ` | Toolpath/space display. |
| `inFill` | Infill settings. |
| `a` | Colour selection form (LitCAD colour table). |
| `b` | User control (likely colour/line-style palette). |
| `_341060317` | Generic `WaitMessageBox` with Cancel button. |
| `OutPutG.OutKF` | UserControl hosting the output tab, progress, view, file output. |
| `OutPutG.FormView` | Output preview window. |
| `OutPutG.FormFileOutput` | G-code file/output settings form. |

The `resx` resources preserve the original form layouts, images, and
control names (`LitCAD.Windows.MainWin.resx` is 2.6 MB). The main icon is
`app.ico` (1.9 MB); `Resource1.resx` is 247 KB.

Visible UI labels (decrypted from `MainWin.cs` and
`Languages/EnglishL.txt`):

- Top actions: **Open, Import, Export, Save, Combine, Break Up, floor,
  To page, Machine layout size, OK, Horizontal mirroring, 3D preview,
  WiFi transmission, Language, Print Order Editing, Layout, Fill,
  Panel selection, Auto generate base plate, bottom outlet, panel,
  Rotate**.
- Right-hand tabs: **Surround Side, Fill Panel, Baseplate, Letter
  Shell, Color Switch, Footstep, Prevent Curl, Connect Letter**.
- Menu groups: **文件 / File**, **排列 / arrange**,
  **文字 / characters**, **绘图编辑 / Drawing Editing**,
  **输出 / output**.

A screenshot is in
[`../assets/zccad-ui-lettershell.png`](../assets/zccad-ui-lettershell.png),
with earlier notes in
[`zccad-ui-observation-2026-11-18.md`](zccad-ui-observation-2026-11-18.md).

## 7. Document and output data flow

```
DXF / LITCAD file
      │
      ▼
DXFLib / netDxf / XmlFiler
      │
      ▼
lcdb.Database (entities, layers, blocks)
      │
      ▼
DocumentForm / presenter (select, combine, mirror, rotate, offset)
      │
      ▼
OutKF.getParaOutputG()  ← GcodePara.ini + MachinePara + Serial.ini
      │
      ▼
WorkData geometry (mWorkD, mWorkDG, mWorkTC1..6,
                   mWorkFootStep1..7, mWorkPreSide, mWorkSpecial, ...)
      │
      ▼
calculateSideSlope / layer + zone loops / tool changes
      │
      ▼
StreamWriter → .gcode (vendor dialect)
```

`OutKF` keeps a large set of parallel `WorkData` objects for different
feature families (shell, colour/tool zones, footsteps, pre-side frame,
special shapes, pin/frame/support). This is why the engine is stateful
and hard to reduce to a pure function. Details in
[`03-gcode-engine.md`](03-gcode-engine.md).

## 8. Configuration precedence

The main app reads machine parameters from two places:

1. `ParaData.dat` — a serialized `LitCAD.MachinePara` object
   (BinaryFormatter).
2. `Serial.ini` — the same 33 fields under `[MachineP]`.

`MainWin.SavePara` writes both. `ParaData.dat` is authoritative at
startup; `Serial.ini` is kept in sync for human-readable editing. The
process parameters are separate: `GcodePara.ini` is read by `OutKF`
(`readGcodePara`) and written by its UI/settings code (`writeGcodePara`).

The 33 `MachinePara` fields and the 230 process keys are documented in
[`02-feature-model.md`](02-feature-model.md) and
[`04-file-formats.md`](04-file-formats.md).

## 9. Why the code is hard to read

- **Dotfuscator control-flow obfuscation**: many methods are compiled
  into `while/switch` state machines with junk arithmetic predicates
  that are always true/false at runtime. The decompiled source shows
  these as `if (45 - 45 == 0)` wrappers.
- **Numeric type/method names**: the shipped build uses names such as
  `_341060266`, `_52341825`, `ᜀ`, `ᜁ`.
- **String encryption**: most user-visible strings are passed through
  `Selections.b(cipher, key)` / `IniFile.b(...)` / `Vector3FloatEx.b(...)`.
  The decoder and seeds are recovered in
  [`06-symbol-recovery.md`](06-symbol-recovery.md).
- **PDB-assisted original names**: the PDBs retain original source paths
  and some method names, which makes the decompiled tree much easier to
  navigate.

## 10. Related documents

- Feature schema → [`02-feature-model.md`](02-feature-model.md)
- G-code engine → [`03-gcode-engine.md`](03-gcode-engine.md)
- File formats → [`04-file-formats.md`](04-file-formats.md)
- Protection → [`05-protection-and-licensing.md`](05-protection-and-licensing.md)
- Cura preview → [`07-cura-preview.md`](07-cura-preview.md)
