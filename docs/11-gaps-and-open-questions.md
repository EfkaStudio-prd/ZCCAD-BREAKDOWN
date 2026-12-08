# 11 — Gaps and open questions

This is the honest boundary of what is proven. Use it to decide what to
investigate next.

## 1. Proven vs. inferred

| Area | Status |
|---|---|
| File inventory, hashes, PE/assembly metadata | **Proven** (`inventory/`). |
| Entry point and startup order | **Proven** (decompiled `-.cs`). |
| String decryption algorithm + seeds | **Proven** (1,612 literals reproduce UI text). |
| `ParaData.dat` type + 33 fields | **Proven** (decoded via .NET). |
| INI → code target mapping (196 keys) | **Proven** from literal reads/writes. |
| G-code header/footer/E formula | **Proven** from source + captured samples. |
| Cura = 4.10.0 rebrand | **Proven** from bytecode source path/version. |
| Cura custom endpoints/classes | **Proven** from `.pyd` strings + `CuraApplication.py`. |
| Exact Virbox licence gate | **Inferred** (wrapped EXE absent). |
| Whether output is unlimited without a licence | **Unknown**. |
| Cura remote check behaviour when endpoint is down | **Unknown**. |
| Semantics of many `MachinePara` abbreviations | **Partial**. |
| Physical print correctness | **Not tested**. |

## 2. Decompilation limits

### 2.1 Dotfuscator control flow

Many methods are `while/switch` state machines with junk predicates.
The decompiled code is behaviourally correct but not idiomatic. No
automated state-machine simplification was done.

### 2.2 Renamed private members

Private types/methods remain numeric (`_341060266`, `_52341825`). The
shipped Dotfuscator maps do **not** match this build, so we cannot
recover most private original names. Public names (WinForms, DXF types,
`OutKF`) survive.

### 2.3 Cura `decompyle3` loss

10 method bodies were lost and are marked `NotImplementedError`:

| File | Lost methods |
|---|---|
| `preview-cura/cura/BuildVolume.py` | `updateNodeBoundaryCheck`, `checkBoundsAndUpdate` |
| `preview-cura/cura/CuraApplication.py` | `resetAllTranslation`, `resetAll`, `arrangeObjectsToAllBuildPlates`, `arrangeAll`, `mergeSelected`, `func`, `checkIsValidProjectFile` |
| `preview-cura/cura/PlatformPhysics.py` | `_onChangeTimerFinished` |

These bodies are standard Cura 4.10 logic; use upstream Cura 4.10.0
to recover them. Everything else in the kept modules compiles as valid
Python (56/56 remaining after stub insertion).

### 2.4 Not all Cura modules kept

356 `.pyc` files were decompiled, but only 27 core modules + selected
plugins are curated in the repo. The rest (Qt bindings, UI widgets,
UM internals) are standard Cura 4.10 and were not needed for the
breakdown. `plugins-compiled.tsv` inventories all compiled plugins.

## 3. Behavioural gaps in the G-code engine

- **`iSideLineSel = 0/1/3`**: exact mode semantics not proven; only
  `2` (special shape) is clearly identified.
- **`ThousandColor` (3 keys)**, **`surfaceCalculate` (11 keys)**,
  **`boardCompensate` (6 keys)**: no literal `OutPutG` reads. They are
  handled in UI code, generated key names, or a branch not reached in
  the decompiled literal scan. Not mapped.
- **`preventCurl` grid/V-curl keys**: only the pressure/skirt path has
  literal reads. The 16 extra keys are partially mapped.
- **`*_old` branches** (`surroundSideProcess_old`, ...): dead code vs.
  profile-selected is not proven.
- **Tool mapping**: `colorControl.iLayerGlueNo[]` is 1-based in the INI
  and 0-based internally; the exact `T` mapping for multi-colour jobs
  needs a physical test.
- **Nesting → output coupling**: `NestingLibPort` produces placements;
  how exactly they feed `OutKF` coordinates (vs. the CAD layout) is not
  fully traced.
- **`MachinePara` abbreviations** (`TCBJ*`, `LJCYN*`, `MB*`, `DB*`):
  names are preserved but their physical meaning is inferred, not
  documented by the vendor.

## 4. Missing artefacts

| Artefact | Why it matters |
|---|---|
| `protected\LitCAD.exe` (Virbox-wrapped) | The actual licence gate. Not in the capture. |
| SuperDog dongle / feature data | Needed to confirm runtime licensing. |
| Full `cura`+`UM` decompiled tree | Only curated subset kept; rest is standard Cura. |
| Vendor build scripts (`.csproj`/`.sln`) | Would confirm targets/compiler; only PDBs remain. |
| Firmware / printer definition | Would confirm `G82`, park positions, tool-change semantics. |
| Test corpus / expected outputs | Only three captured `.gcode` files. |

## 5. Questions worth chasing

1. **Does the shipped (Virbox-wrapped) app limit output without a
   licence?** Only the wrapped binary can answer this.
2. **What is the exact `iSideLineSel` state machine?** Trace
   `sortPrint3D` for each value with a small DXF.
3. **Are `ThousandColor`/`surfaceCalculate`/`boardCompensate` used at
   all?** Search the main app UI code, not just `OutPutG`.
4. **How does `NestingLibPort` placement reach the G-code?** Trace the
   `WorkData` population from `DocumentForm`.
5. **What do the `MachinePara` fields do physically?** Compare two
   machine profiles and diff the output.
6. **Is the Cura endpoint live?** (Do not send data; just note the
   static evidence. The host is a dynamic-DNS name.)
7. **What does `G82` mean to the vendor firmware?** It is non-standard
   Marlin; likely "dwell at end of move".

## 6. Things that could be wrong in this repo

- **Values are observations.** `GcodePara.ini` is a live user profile,
  not vendor defaults. Do not ship these numbers as defaults.
- **Samples are not one profile.** The three `.gcode` files use
  different feed rates; don't treat one as canonical.
- **PDB paths are lowercase** (`outputg/outkf.cs`) while decompiled
  files are PascalCase; this is expected, not an error.
- **The Dotfuscator maps are stale.** Do not assume a map entry
  corresponds to the same numeric name in the shipped binary.
- **`netstandard2.1/` and Newtonsoft PE timestamps are future-dated**
  (deterministic build artefact), not real dates.
- **Cura version label `4.5.5` is a rebrand**, not upstream 4.5.5.

## 7. Suggested next steps

1. Run the **original** (non-Virbox) managed EXE in a VM with a fake
   dongle absence to observe the licence path (only if legally allowed
   in your jurisdiction; do not bypass).
2. Build a **golden corpus**: same DXF, vary one INI key at a time,
   diff the G-code. This turns inferred mappings into proven ones.
3. Recover the 10 Cura bodies from upstream 4.10.0 and diff against
   the vendor bytecode to isolate true vendor patches.
4. Trace `DocumentForm → WorkData → OutKF` to close the nesting/
   layout gap.
5. If you need a clean-room parser, target the documented formats
   (`.litcad` XML, DXF R12, `ParaData.dat` fields, `GcodePara.ini`
   keys), not the obfuscated code.
