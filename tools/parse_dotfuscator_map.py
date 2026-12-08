#!/usr/bin/env python3
"""Turn Dotfuscator's Map*.xml files into flat CSV symbol tables.

Dotfuscator ships an XML map that records the pre-obfuscation names of every
renamed type, method, field, property and event. The maps in `config/maps/`
are the vendor's own maps for the assemblies shipped with ZCCAD S528.

Usage:
  python3 tools/parse_dotfuscator_map.py [config/maps]
"""
import csv
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "symbols"


def rows_for(path: Path):
    root = ET.parse(path).getroot()
    header = root.find("header")
    stamp = header.findtext("timestamp") if header is not None else ""
    product = header.findtext("product") if header is not None else ""
    for module in root.findall(".//mapping/module"):
        module_name = module.findtext("name")
        for t in module.findall("type"):
            original_type = t.findtext("name")
            renamed_type = t.findtext("newname")
            yield {
                "map": path.name,
                "map_timestamp": stamp,
                "map_product": product,
                "module": module_name,
                "kind": "type",
                "parent_type": "",
                "signature": "",
                "original": original_type,
                "renamed": renamed_type or "",
            }
            for kind, tag, list_tag in (
                ("method", "method", "methodlist"),
                ("field", "field", "fieldlist"),
                ("property", "property", "propertylist"),
                ("event", "event", "eventlist"),
            ):
                container = t.find(list_tag)
                if container is None:
                    continue
                for item in container.findall(tag):
                    yield {
                        "map": path.name,
                        "map_timestamp": stamp,
                        "map_product": product,
                        "module": module_name,
                        "kind": kind,
                        "parent_type": original_type,
                        "signature": item.findtext("signature") or "",
                        "original": item.findtext("name") or "",
                        "renamed": item.findtext("newname") or "",
                    }


def main() -> None:
    src = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "config" / "maps"
    OUT.mkdir(parents=True, exist_ok=True)
    all_rows = []
    for path in sorted(src.glob("Map*.xml")):
        rows = list(rows_for(path))
        out = OUT / f"{path.stem}.csv"
        with out.open("w", newline="", encoding="utf-8") as fh:
            writer = csv.DictWriter(fh, fieldnames=list(rows[0]))
            writer.writeheader()
            writer.writerows(rows)
        all_rows += rows
        modules = sorted({r["module"] for r in rows})
        print(f"{path.name}: {len(rows)} renamed symbols across {modules}")

    # A merged, latest-map-wins view keyed by (module, kind, renamed).
    latest = {}
    for r in sorted(all_rows, key=lambda x: x["map_timestamp"]):
        latest[(r["module"], r["kind"], r["renamed"], r["parent_type"], r["signature"])] = r
    merged = list(latest.values())
    with (OUT / "symbols-merged.csv").open("w", newline="", encoding="utf-8") as fh:
        writer = csv.DictWriter(fh, fieldnames=list(merged[0]))
        writer.writeheader()
        writer.writerows(merged)
    print(f"symbols-merged.csv: {len(merged)} rows")


if __name__ == "__main__":
    main()
