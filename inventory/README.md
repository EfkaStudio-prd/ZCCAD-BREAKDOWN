# inventory/

Machine-readable evidence for every vendor file, plus derived maps.
This is the ground truth for sizes, hashes, PE/assembly metadata, and
INI/code mapping.

## Files

| File | Contents |
|---|---|
| `files.csv` | One row per vendor file: size, SHA-256, kind, PE machine/timestamp, assembly version, company, product, file version. |
| `hashes.sha256` | `sha256sum`-compatible manifest. |
| `assemblies.json` | Managed assemblies: version, types, references. |
| `assemblies.md` | Human-readable assembly table. |
| `reference-graph.md` | Assembly reference graph. |
| `native-binaries.md` | Native PE inventory with versions and hashes. |
| `ini-schema.csv` | 196 keys resolved to type + code target + observed value. |
| `ini-all-keys.csv` | All 230 keys with values and reference status. |
| `ini-reads.csv` | 367 literal `readIni` sites. |
| `ini-writes.csv` | 342 literal `writeIni` sites. |
| `ini-orphans.csv` | 67 keys with no literal read/write reference. |
| `method-index.csv` | 128 `OutPutG.OutKF` methods with signatures/line numbers. |
| `type-lists/*.txt` | Type dump per managed assembly. |
| `pe/*.txt` | Human-readable PE summary per native/managed PE. |

## Numbers

- 156 vendor files inventoried.
- 21 managed assemblies, 12 native PEs, 107 data, 16 text.
- `GcodePara.ini`: 230 keys / 14 sections; 196 resolved.

## Reproduce

```bash
python3 tools/inventory.py "/path/to/S528"   # files, hashes, PE, assemblies
python3 tools/extract_code_map.py decompiled inventory  # INI + method maps
```

## Caveats

- Values in `ini-schema.csv` are **observed**, not defaults.
- `ini-orphans.csv` does not mean "unused": indexed/dynamic keys have no
  literal reference but are still real.
- PE timestamps can be deterministic/forged; use as ordering hints.

See [`../docs/04-file-formats.md`](../docs/04-file-formats.md) and
[`../docs/02-feature-model.md`](../docs/02-feature-model.md).
