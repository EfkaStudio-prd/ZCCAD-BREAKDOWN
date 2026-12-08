#!/usr/bin/env python3
"""Extract the INI schema, orphan keys and a method index from the decompiled tree.

The ZCCAD engine (`OutPutG`) persists settings through `IniFile.readIni` /
`IniFile.writeIni`. This script records every literal INI access with its source
line, resolves the obvious `Convert.To<T>(...)` target field, and lists keys that
exist in the shipped INI but are never referenced by a literal access (legacy /
other-profile keys).

Outputs:
  inventory/ini-schema.csv     section+key -> converted CLR type + target field + observed value
  inventory/ini-reads.csv      every literal readIni call
  inventory/ini-writes.csv     every literal writeIni call
  inventory/ini-orphans.csv    shipped keys without a literal reader or writer
  inventory/method-index.csv   methods in OutKF.cs with source line numbers
"""
import csv
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUTG = ROOT / "decompiled" / "OutPutG" / "OutPutG"
OUTKF = OUTG / "OutKF.cs"

CALL_RE = re.compile(r"(?P<call>readIni|writeIni)\(\s*\"(?P<section>[^\"]+)\"\s*,\s*\"(?P<key>[^\"]+)\"")
CONVERT_RE = re.compile(
    r"^(?P<target>[\w\.\[\]]+)\s*=\s*Convert\.To(?P<ctype>\w+)\(\s*(?:\w+\.)?(?P<call>readIni)\(\s*\"(?P<section>[^\"]+)\"\s*,\s*\"(?P<key>[^\"]+)\"\s*\)\s*\)"
)
METHOD_RE = re.compile(r"^\s*(?:public|private|internal|protected)[^=;]*?\b(?P<name>[A-Za-z_]\w*)\s*\([^;]*?\)\s*$")


def parse_ini(path: Path) -> dict:
    values = {}
    section = None
    if not path.exists():
        return values
    for raw in path.read_text(encoding="utf-8-sig", errors="replace").splitlines():
        line = raw.strip()
        if not line or line.startswith(";") or line.startswith("#"):
            continue
        if line.startswith("[") and line.endswith("]"):
            section = line[1:-1]
            continue
        if "=" in line and section:
            key, value = line.split("=", 1)
            values[(section, key.strip())] = value.strip()
    return values


def main() -> None:
    gcode = parse_ini(ROOT / "config" / "GcodePara.ini")
    serial = parse_ini(ROOT / "config" / "Serial.ini")
    fixtures = {k: (v, "GcodePara.ini") for k, v in gcode.items()}
    fixtures.update({k: (v, "Serial.ini") for k, v in serial.items()})

    reads, writes, schema = [], [], {}
    for path in sorted(OUTG.glob("*.cs")):
        for number, line in enumerate(path.read_text(encoding="utf-8", errors="replace").splitlines(), 1):
            cm = CONVERT_RE.match(line.strip())
            if cm:
                key = (cm.group("section"), cm.group("key"))
                observed, source = fixtures.get(key, ("", ""))
                schema[key] = {
                    "ini_section": cm.group("section"),
                    "ini_key": cm.group("key"),
                    "convert_type": cm.group("ctype"),
                    "target_field": cm.group("target"),
                    "observed_value": observed,
                    "observed_in": source,
                }
            for m in CALL_RE.finditer(line):
                row = {
                    "file": path.name,
                    "line": number,
                    "ini_section": m.group("section"),
                    "ini_key": m.group("key"),
                    "context": line.strip()[:240],
                }
                (reads if m.group("call") == "readIni" else writes).append(row)

    with (ROOT / "inventory" / "ini-schema.csv").open("w", newline="", encoding="utf-8") as fh:
        w = csv.DictWriter(fh, fieldnames=list(next(iter(schema.values()))))
        w.writeheader()
        w.writerows(schema.values())
    for name, rows in (("ini-reads.csv", reads), ("ini-writes.csv", writes)):
        with (ROOT / "inventory" / name).open("w", newline="", encoding="utf-8") as fh:
            w = csv.DictWriter(fh, fieldnames=list(rows[0]))
            w.writeheader()
            w.writerows(rows)

    referenced = {(r["ini_section"], r["ini_key"]) for r in reads + writes}
    orphans = []
    for (section, key), (value, source) in fixtures.items():
        if (section, key) not in referenced:
            orphans.append(
                {
                    "ini_section": section,
                    "ini_key": key,
                    "observed_value": value,
                    "source_file": source,
                    "reason": "no literal readIni/writeIni reference in decompiled OutPutG",
                }
            )
    with (ROOT / "inventory" / "ini-orphans.csv").open("w", newline="", encoding="utf-8") as fh:
        w = csv.DictWriter(fh, fieldnames=list(orphans[0]))
        w.writeheader()
        w.writerows(orphans)

    text = OUTKF.read_text(encoding="utf-8", errors="replace")
    method_rows, current_class = [], None
    for number, line in enumerate(text.splitlines(), 1):
        cm = re.match(r"^(?:public|internal)\s+(?:sealed\s+)?(?:partial\s+)?(?:class|struct|enum|interface)\s+(\w+)", line)
        if cm:
            current_class = cm.group(1)
        mm = METHOD_RE.match(line)
        if mm and mm.group("name") not in {"if", "for", "while", "switch", "using", "lock", "catch"}:
            method_rows.append(
                {
                    "assembly": "OutPutG.dll",
                    "class": current_class or "",
                    "method": mm.group("name"),
                    "line": number,
                    "signature": line.strip(),
                }
            )
    with (ROOT / "inventory" / "method-index.csv").open("w", newline="", encoding="utf-8") as fh:
        w = csv.DictWriter(fh, fieldnames=list(method_rows[0]))
        w.writeheader()
        w.writerows(method_rows)

    print(
        f"schema={len(schema)} reads={len(reads)} writes={len(writes)} "
        f"orphans={len(orphans)} methods={len(method_rows)}"
    )


if __name__ == "__main__":
    main()
