# symbols/

Obfuscation artifacts and recovered literals for the main assemblies.

| File | Contents |
|---|---|
| `Map.csv` | `Map.xml` flattened (Dotfuscator rename map). |
| `Map.0.csv` | `Map.0.xml` flattened. |
| `Map.1.csv` | `Map.1.xml` flattened. |
| `symbols-merged.csv` | Union of all maps. |
| `decrypted-strings.csv` | 1,612 decoded string literals: `file,line,decoder,owning_assembly,seed,key,cipher,plaintext`. |
| `decrypted-strings.txt` | Human-readable dump (grouped). |
| `decryption-report.txt` | Seeds, hit counts, 13 skipped cases. |

## Decryption seeds

| Decryptor | `seed0` | Assembly |
|---|---:|---|
| `Selections.b` | `1037016161` | `3D Print Software S528.exe` |
| `IniFile.b` | `232796093` | `ParaMeter.dll` |
| `Vector3FloatEx.b` | `1902820814` | `MatterLib.dll` |
| `Individual.b` | `465059797` | `NestingLibPort.dll` |
| `TextReaderExtensions.c` | `786560533` | `DXFLib.dll` |

## Important caveat

`Map*.xml` are from an **older Unicode-renamed build**. The shipped
binary uses numeric names (`_341060266`). The maps are a vocabulary
reference, **not** a 1:1 rename map for this build.

## Reproduce

```bash
python3 tools/parse_dotfuscator_map.py config/maps/Map*.xml symbols
python3 tools/decrypt_strings.py decompiled symbols
```

See [`../docs/06-symbol-recovery.md`](../docs/06-symbol-recovery.md).
