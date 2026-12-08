# 10 — Reproduction steps

Everything in this repository is produced by the commands below. The
scripts are standalone Python 3 and live in [`../tools/`](../tools/).
Some steps require Windows/.NET; those are marked.

## 0. Prerequisites

**Linux/WSL:**

- Python 3.8+ with `pefile`, `dnfile` (`pip install pefile dnfile`).
- `ilspycmd` (`dotnet tool install -g ilspycmd`) or any ILSpy install.
- `strings` (binutils), `git`, `gh` (GitHub CLI).
- `pyinstxtractor.py`, `decompyle3` (for the Cura preview).
- Clean upstream Cura 4.10.0 source for reference (optional):
  `https://github.com/Ultimaker/Cura/archive/refs/tags/4.10.0.tar.gz`.

**Windows (for `.NET Framework` assemblies):**

- `ilspycmd` built for .NET Framework, or ILSpy GUI.
- A .NET Framework 4.x console project for the `ParaData.dat`
  `BinaryFormatter` decoder.
- `git.exe` / `gh.exe` for pushing (if working from `/mnt/c`).

## 1. Locate the vendor tree

```bash
VENDOR="/mnt/c/Users/Pongo/Downloads/3D Print Software S528/3D Print Software S528"
ls "$VENDOR/S528"
```

The main target is `S528/` (not the parent folder). The capture contains
both the main app and the Cura preview.

## 2. File inventory + hashes + PE/assembly metadata

```bash
python3 tools/inventory.py "$VENDOR/S528"
```

Outputs:

```
inventory/files.csv
inventory/hashes.sha256
inventory/assemblies.json
inventory/type-lists/*.txt
inventory/pe/*.txt
```

This is the ground truth for sizes, hashes, PE machine/timestamp,
assembly versions, types, and references.

## 3. Decompile the managed assemblies

Use `ilspycmd -p` (whole-project) into one folder per assembly:

```bash
mkdir -p decompiled
for dll in "$VENDOR/S528"/*.dll "$VENDOR/S528/3D Print Software S528.exe"; do
    name=$(basename "$dll" .dll)
    name=${name%.exe}
    ilspycmd -p -o "decompiled/$name" "$dll"
done
```

The repo's `decompiled/` has **423 `.cs` files / 440 total files**
across 11 assemblies. Third-party libraries (`Newtonsoft.Json`,
`SharpGL*`, `netDxf`) are inventory-only and are **not** decompiled.

Notable outputs:

```
decompiled/3D Print Software S528/-.cs          entry point + WinForms
decompiled/3D Print Software S528/341060266.cs  Dotfuscator runtime + SuperDog
decompiled/OutPutG/OutPutG/OutKF.cs             14,663-line G-code engine
decompiled/lcdb/...                             CAD database
decompiled/NestingLibPort/...                   nesting engine
```

## 4. Parse Dotfuscator rename maps

```bash
python3 tools/parse_dotfuscator_map.py \
    "$VENDOR/S528/Map.xml" \
    "$VENDOR/S528/Map.0.xml" \
    "$VENDOR/S528/Map.1.xml" \
    symbols
```

Outputs: `symbols/Map.csv`, `Map.0.csv`, `Map.1.csv`,
`symbols-merged.csv`. These maps are from an **older build**; see
[`06-symbol-recovery.md`](06-symbol-recovery.md).

## 5. Decrypt Dotfuscator strings

```bash
python3 tools/decrypt_strings.py decompiled symbols
```

Reads the decompiled tree, resolves each call to its owning decryptor,
and writes:

```
symbols/decrypted-strings.csv   1,612 literals
symbols/decrypted-strings.txt
symbols/decryption-report.txt   seeds, hit counts, 13 skips
```

The seeds are embedded in the script (recovered from
`341060266.cs`):

```
Selections.b          1037016161
IniFile.b              232796093
Vector3FloatEx.b      1902820814
Individual.b           465059797
TextReaderExtensions.c 786560533
```

## 6. Extract INI reads/writes + method index

```bash
python3 tools/extract_code_map.py decompiled inventory
```

Outputs:

```
inventory/ini-schema.csv      196 keys → type/target/observed value
inventory/ini-reads.csv       367 read sites
inventory/ini-writes.csv      342 write sites
inventory/ini-orphans.csv      67 keys with no literal reference
inventory/method-index.csv    128 OutKF methods
```

`inventory/ini-all-keys.csv` and `inventory/reference-graph.md` were
generated from these plus the config files (see the ad-hoc snippets in
git history / `tools/`; the canonical data is the CSVs).

## 7. Decode `ParaData.dat` (Windows, .NET Framework)

`ParaData.dat` is a `BinaryFormatter` stream, so it needs .NET to
deserialize safely. A minimal C# harness:

```csharp
// paradump.cs — compile as x86 .NET Framework 4.x console
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Reflection;

class P {
    static void Main(string[] args) {
        var bf = new BinaryFormatter();
        // The serialized type lives in the vendor assembly; load it so
        // BinaryFormatter can resolve the type.
        var asm = Assembly.LoadFrom(args[1]); // e.g. 3D Print Software S528.exe
        using (var fs = File.OpenRead(args[0])) {
            var obj = bf.Deserialize(fs);
            foreach (var f in obj.GetType().GetFields(
                     BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                Console.WriteLine($"{f.Name}\t{f.GetValue(obj)}");
        }
    }
}
```

Build x86 (the vendor EXE is x86) and run from Windows:

```bat
csc /platform:x86 /r:System.Runtime.Serialization.Formatters.dll paradump.cs
paradump.exe ParaData.dat "3D Print Software S528.exe"
```

Output: `config/ParaData.decoded.tsv` (33 fields) and
`config/ParaData.decoded.json`. If the type cannot be resolved, load
the assembly into the same `AppDomain` first, or use the vendor's own
`SerialWorkData.UnSerializeCalibWorkData` method.

## 8. Copy configs / assets / samples

These are plain files copied from the vendor tree (not generated):

```bash
cp -r "$VENDOR/S528/Languages"            config/languages
cp    "$VENDOR/S528/GcodePara.ini"        config/
cp    "$VENDOR/S528/Serial.ini"           config/
cp    "$VENDOR/S528/ParaData.dat"         config/
cp    "$VENDOR/S528/LitCAD.exe.ssp"       config/
cp    "$VENDOR/S528/LitCAD.exe.config"    config/
cp    "$VENDOR/S528/MatterLib.deps.json"  config/
cp    "$VENDOR/S528/Map"*.xml             config/maps/
cp    "$VENDOR/S528/log.txt"              config/vendor-log.txt
cp    "$VENDOR/S528/log"                  config/log-runtime.txt
cp    "$VENDOR/S528"/*.gcode              samples/gcode/
cp -r "$VENDOR/S528/special_shape"        assets/special_shape
cp    "$VENDOR/S528"/*.ico "$VENDOR/S528"/*.jpg assets/icons
cp    "$VENDOR/S528"/*.pdb                binaries/pdb/
```

## 9. Cura preview extraction

```bash
# Unpack the PyInstaller bundle
python3 pyinstxtractor.py "3D Preview Software.exe"
BUNDLE="3D Preview Software.exe_extracted"

# Collect Cura + UM bytecode
mkdir -p /tmp/cura_pyc
cp -r "$BUNDLE/cura" "$BUNDLE/UM" /tmp/cura_pyc/

# Decompile (Python 3.8 bytecode)
decompyle3 -o /tmp/cura_src /tmp/cura_pyc

# Copy core modules + selected plugins into preview-cura/
# (the repo's preview-cura/ is a curated, compile-checked subset)

# Copy custom resources
cp "$BUNDLE"/resources/definitions/m{1,2,3}.def.json          preview-cura/resources/definitions/
cp "$BUNDLE"/resources/extruders/*.json                        preview-cura/resources/extruders/
cp "$BUNDLE"/resources/quality/*.cfg                           preview-cura/resources/quality/
cp "$BUNDLE"/resources/materials/*                             preview-cura/resources/materials/
cp "$BUNDLE"/resources/bundled_packages/{cura,uranium}.json    preview-cura/resources/bundled_packages/

# Plugin sizes
find "$BUNDLE/plugins" -name '*.pyd' -printf '%s\t%p\n' > preview-cura/plugins-compiled.tsv

# SVGReader strings
strings -n 5 "$BUNDLE/plugins/SVGReader/SVGReader.cp38-win_amd64.pyd" \
    > evidence/svgreader-strings.txt
```

The decompiled Cura output contains parser noise and 10 lost method
bodies. The repo copy is cleaned/repaired and compile-checked:

```bash
python3 -c "import py_compile,pathlib; [py_compile.compile(str(p),doraise=True) for p in pathlib.Path('preview-cura').rglob('*.py')]"
```

Use upstream Cura 4.10.0 for the lost bodies; see
[`07-cura-preview.md`](07-cura-preview.md).

## 10. Verify the repository

```bash
# No file over GitHub's 100 MB hard limit
find . -path ./.git -prune -o -type f -size +100M -print

# Cura Python compile check
python3 -c "import py_compile,pathlib; [py_compile.compile(str(p),doraise=True) for p in pathlib.Path('preview-cura').rglob('*.py')]"

# INI key count
python3 - <<'EOF'
import configparser
c=configparser.ConfigParser(); c.optionxform=str
c.read('config/GcodePara.ini', encoding='latin-1')
print(sum(len(c[s]) for s in c.sections()), 'keys in', len(c.sections()), 'sections')
EOF
# expect: 230 keys in 14 sections
```

## 11. Commit and push (Windows git)

From Windows `cmd.exe` (not WSL `git`, to keep `core.autocrlf` sane):

```bat
cd /d C:\Users\Pongo\zccad-clone
git status
git add -A
git commit -m "Full ZCCAD / LitCAD breakdown: decompiled, configs, symbols, Cura preview, docs"
git push origin main
```

`gh` can be used for repo settings:

```bat
gh repo view EfkaStudio-prd/ZCCAD-BREAKDOWN
gh repo edit EfkaStudio-prd/ZCCAD-BREAKDOWN --visibility private
```

## 12. Tool reference

| Script | Purpose |
|---|---|
| `tools/inventory.py` | File hashes, PE/assembly metadata, type lists. |
| `tools/parse_dotfuscator_map.py` | Flatten Dotfuscator rename maps. |
| `tools/decrypt_strings.py` | Recover Dotfuscator-encrypted literals. |
| `tools/extract_code_map.py` | INI read/write map + `OutKF` method index. |

All operate on the checked-in tree; only `inventory.py` needs the
original vendor folder.
