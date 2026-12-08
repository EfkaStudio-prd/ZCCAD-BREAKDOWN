# 06 — Symbol and string recovery

The main assemblies are obfuscated with **PreEmptive Dotfuscator**. Two
artefacts survive in the vendor folder:

1. Dotfuscator **rename maps** (`Map.xml`, `Map.0.xml`, `Map.1.xml`).
2. The injected **runtime + string decryptor** in each assembly.

This document covers both, plus what they do and do not recover.

## 1. What Dotfuscator did

- **Renaming**: most non-public types/methods/fields became numeric
  (`_341060266`, `_52341825`, `_173B`) or Unicode (`ᜀ`, `ᜁ`). Public
  WinForms members keep their names because the designer/serializer
  needs them.
- **String encryption**: literal strings are stored as UTF-16 cipher
  text and decoded by a per-assembly routine at runtime.
- **Control-flow obfuscation**: many methods are compiled into
  `while/switch` state machines with always-true/always-false junk
  predicates (visible in decompiled code as `if (45 - 45 == 0)`).
- **Asset embedding**: some resources are embedded/compressed.

## 2. Rename maps are from an older build

`Map*.xml` contain Unicode identifiers (`ᜀ`, `᜸`, `ᝃ`, ...) and
original names. But the **shipped build uses numeric names**
(`341060266`, ...). The maps are therefore from a **different
(older) Dotfuscator pass** and do **not** map 1:1 onto this binary.

They are still useful because:

- original type/method names (e.g. `DXFDocument`, `OutKF`) often survive
  as public names and appear in both;
- the name vocabulary tells you what the vendor called internal things;
- cross-referencing public members with map entries can confirm intent.

Parsed outputs:

| File | Contents |
|---|---|
| [`../symbols/Map.csv`](../symbols/Map.csv) | `Map.xml` flattened. |
| [`../symbols/Map.0.csv`](../symbols/Map.0.csv) | `Map.0.xml` flattened. |
| [`../symbols/Map.1.csv`](../symbols/Map.1.csv) | `Map.1.xml` flattened. |
| [`../symbols/symbols-merged.csv`](../symbols/symbols-merged.csv) | Union of all maps. |

Tool: [`../tools/parse_dotfuscator_map.py`](../tools/parse_dotfuscator_map.py).

## 3. String decryption algorithm

Each assembly has one decryptor method. The recovered algorithm is:

```
seed = seed0 + key
i = 0
out = []
while i < len(cipher):
    low  = cipher[i]     ^ (seed & 0xFF); seed += 1
    high = cipher[i + 1] ^ (seed & 0xFF); seed += 1
    out.append(chr((low << 8) | high))
    i += 2
```

Notes:

- Cipher text is read as **UTF-16 code units**, two bytes per output
  character.
- `key` is the integer argument passed at each call site (often a
  literal `a_` local).
- `seed0` is a fixed constant per decryptor.
- The `low << 8 | high` order is the reverse of little-endian; the
  decoder was validated against known plaintext (UI labels, headers).

## 4. Seeds and coverage

| Decryptor | `seed0` | Owning assembly | Literals |
|---|---:|---|---:|
| `Selections.b` | `1037016161` | `3D Print Software S528.exe` | 757 |
| `IniFile.b` | `232796093` | `ParaMeter.dll` | 656 |
| `Vector3FloatEx.b` | `1902820814` | `MatterLib.dll` | 116 |
| `Individual.b` | `465059797` | `NestingLibPort.dll` | 83 |
| `TextReaderExtensions.c` | `786560533` | `DXFLib.dll` | 7 |

**Total: 1,619 call sites, 1,612 decoded, 13 skipped.**

Skipped cases are non-printable results (0.00–0.67 printability) in
`DXFLib` and one in `ParaMeter/password.cs`. They are probably:

- binary/encoded constants, not user strings;
- calls whose key argument is computed at runtime;
- malformed cipher text from a different decryptor overload.

They are listed verbatim in
[`../symbols/decryption-report.txt`](../symbols/decryption-report.txt).

## 5. Outputs

| File | Contents |
|---|---|
| [`../symbols/decrypted-strings.csv`](../symbols/decrypted-strings.csv) | `file,line,decoder,owning_assembly,seed,key,cipher,plaintext` for 1,612 literals. |
| [`../symbols/decrypted-strings.txt`](../symbols/decrypted-strings.txt) | Human-readable dump. |
| [`../symbols/decryption-report.txt`](../symbols/decryption-report.txt) | Seeds, hit counts, skipped cases. |

Tool: [`../tools/decrypt_strings.py`](../tools/decrypt_strings.py).

## 6. High-value strings recovered

Representative strings (full set in the CSV):

- Window/menu: `文件`, `排列`, `文字`, `绘图编辑`, `输出`.
- Actions: `打开`, `保存`, `导入`, `导出`, `结合`, `打散`, `排版`,
  `填充`, `旋转`, `水平镜像`, `页面中心`, `面板选择`, `底板`,
  `自动生成底板`, `底孔`, `打印顺序编辑`, `起始点编辑`, `菜单隐藏`,
  `语言`, `三维预览`, `WIFI传输`.
- Machine: `800*800`, `3号`, `2号`.
- G-code header: `;This G_Code provided by DongGuan ZhenCai Lmt`.
- Fonts: `Arial`, and other face names.
- File dialogs/filters: `*.dxf`, `*.litcad`, `*.gcode`, and Chinese
  descriptions.

These strings were used to reconstruct the UI/feature inventory in
[`02-feature-model.md`](02-feature-model.md) and the G-code header in
[`03-gcode-engine.md`](03-gcode-engine.md).

## 7. Method-level index

The decompiler output retains public method names. `tools/extract_code_map.py`
indexes `OutPutG.OutKF`:

- [`../inventory/method-index.csv`](../inventory/method-index.csv) —
  128 methods with signatures and line numbers.

This is the fastest way to navigate the 14,663-line `OutKF.cs`.

## 8. PDB-assisted recovery

The vendor PDBs are present and retain **original source paths**. This
is the single biggest readability win, because it confirms the project
layout independent of the obfuscated names:

```
lcdb/entity/line.cs
lcdb/filer/xmlfiler.cs
OutPutG/OutKF.cs
OutPutG/letterShell.cs
MatterLib/...
NestingLibPort/...
```

Full list: [`../evidence/pdb-source-files.txt`](../evidence/pdb-source-files.txt).
PDBs: [`../binaries/pdb/`](../binaries/pdb/).

See [`08-build-provenance.md`](08-build-provenance.md).

## 9. Limits

- Renamed **private** members remain opaque (`_341060266`); the maps do
  not match this build.
- The value of `a_` / `key` is not always a literal; some call sites
  could not be resolved (13 skipped).
- Control-flow junk is still present in the decompiled source; it does
  not affect behaviour but slows reading.
- No full deobfuscation (state-machine simplification) was performed.
  The code is readable enough for behavioural analysis but is not a
  clean reconstruction.

## 10. Reproducing

```bash
# rename maps
python3 tools/parse_dotfuscator_map.py \
    config/maps/Map.xml config/maps/Map.0.xml config/maps/Map.1.xml symbols

# string decryption (reads decompiled/ and writes symbols/)
python3 tools/decrypt_strings.py decompiled symbols

# method index
python3 tools/extract_code_map.py decompiled inventory
```

The scripts are standalone Python 3 and operate on the checked-in
`decompiled/` tree.
