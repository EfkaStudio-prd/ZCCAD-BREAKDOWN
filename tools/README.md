# tools/

Standalone Python 3 scripts used to build this repository. They operate
on the checked-in `decompiled/` tree and config files; only
`inventory.py` needs the original vendor folder.

| Script | Purpose | Outputs |
|---|---|---|
| `inventory.py` | Hash every vendor file; read PE + managed metadata. | `inventory/files.csv`, `hashes.sha256`, `assemblies.json`, `type-lists/`, `pe/` |
| `parse_dotfuscator_map.py` | Flatten Dotfuscator rename maps. | `symbols/Map*.csv`, `symbols-merged.csv` |
| `decrypt_strings.py` | Decode Dotfuscator string literals (5 seeds). | `symbols/decrypted-strings.csv/.txt`, `decryption-report.txt` |
| `extract_code_map.py` | Map INI reads/writes + index `OutKF` methods. | `inventory/ini-*.csv`, `method-index.csv` |
| `verify_orca_gcode.py` | Compare extrusion behaviour (layers, E/mm, feeds, temps) of LitCAD vs OrcaSlicer G-code. | stdout report (used for `docs/12-orca-litcad-profiles.md`) |

## Dependencies

```bash
pip install pefile dnfile
```

`inventory.py` needs `pefile` and `dnfile`. The other scripts only use
the standard library (plus `dnfile`-free regex parsing of decompiled C#).

## Usage

```bash
python3 tools/inventory.py "/path/to/S528"
python3 tools/parse_dotfuscator_map.py config/maps/Map.xml config/maps/Map.0.xml config/maps/Map.1.xml symbols
python3 tools/decrypt_strings.py decompiled symbols
python3 tools/extract_code_map.py decompiled inventory
python3 tools/verify_orca_gcode.py path/to/orca.gcode path/to/litcad.gcode
```

## Notes

- `decrypt_strings.py` resolves each call to its owning decryptor by
  class name (`Selections.b`, `IniFile.b`, ...), so it does not guess.
- `extract_code_map.py` only matches **literal**
  `readIni("section","key")` / `writeIni(...)` calls. Indexed/dynamic
  keys are reported as orphans, not "unused".
- Full reproduction (including Cura and `ParaData.dat`) is in
  [`../docs/10-reproduction.md`](../docs/10-reproduction.md).
