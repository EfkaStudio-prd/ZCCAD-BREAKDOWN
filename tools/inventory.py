#!/usr/bin/env python3
"""Inventory every file shipped with ZCCAD S528.

Outputs (relative to the repository root):
  inventory/files.csv             one row per file: size, sha256, type, PE/assembly metadata
  inventory/hashes.sha256         sha256sum-compatible manifest
  inventory/assemblies.json       managed-assembly details (name, version, types, references)
  inventory/type-lists/*.txt      type dump per managed assembly
  inventory/pe/*.txt              human-readable PE summary per native/managed PE

Usage:
  python3 tools/inventory.py "/path/to/3D Print Software S528"
"""
import csv
import datetime as dt
import hashlib
import json
import os
import sys
from pathlib import Path

try:
    import pefile
    import dnfile
except ImportError as exc:  # pragma: no cover
    sys.exit(f"missing dependency: {exc}. pip install pefile dnfile")

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "inventory"


def sha256(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as fh:
        for chunk in iter(lambda: fh.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def version_info(pe) -> dict:
    info = {}
    if not hasattr(pe, "FileInfo"):
        return info
    for entry in pe.FileInfo or []:
        for item in entry:
            if getattr(item, "Key", b"") != b"StringFileInfo":
                continue
            for table in item.StringTable:
                for key, value in table.entries.items():
                    info[key.decode("utf-8", "replace")] = value.decode("utf-8", "replace")
    return info


def managed_info(path: Path) -> dict | None:
    try:
        pe = dnfile.dnPE(str(path))
    except Exception:
        return None
    if not getattr(pe, "net", None) or not pe.net.mdtables:
        return None
    tables = pe.net.mdtables
    asm = tables.Assembly.rows[0] if tables.Assembly else None
    result = {
        "assembly": str(asm.Name) if asm else None,
        "assembly_version": None,
        "module": None,
        "types": [],
        "references": [],
    }
    if asm:
        result["assembly_version"] = ".".join(
            str(x) for x in (asm.MajorVersion, asm.MinorVersion, asm.BuildNumber, asm.RevisionNumber)
        )
    if tables.Module:
        result["module"] = str(tables.Module.rows[0].Name)
    for row in tables.TypeDef or []:
        name = str(row.TypeName)
        ns = str(row.TypeNamespace) if row.TypeNamespace else ""
        result["types"].append(f"{ns}.{name}" if ns else name)
    for row in getattr(tables, "AssemblyRef", []) or []:
        result["references"].append(f"{row.Name} {row.MajorVersion}.{row.MinorVersion}.{row.BuildNumber}.{row.RevisionNumber}")
    return result


def pe_summary(path: Path, pe) -> str:
    lines = [f"### {path.name}", ""]
    lines.append(f"SHA-256: {sha256(path)}")
    lines.append(f"Size:    {path.stat().st_size} bytes")
    lines.append(f"Machine: 0x{pe.FILE_HEADER.Machine:04x} ({pefile.MACHINE_TYPE.get(pe.FILE_HEADER.Machine, 'unknown')})")
    lines.append(f"Timestamp: {dt.datetime.utcfromtimestamp(pe.FILE_HEADER.TimeDateStamp).isoformat()} UTC")
    lines.append(f"Subsystem: {pe.OPTIONAL_HEADER.Subsystem}")
    lines.append(f"ImageBase: 0x{pe.OPTIONAL_HEADER.ImageBase:x}")
    lines.append(f"EntryPoint: 0x{pe.OPTIONAL_HEADER.AddressOfEntryPoint:x}")
    lines.append(f"Characteristics: 0x{pe.FILE_HEADER.Characteristics:04x}")
    lines.append("")
    lines.append("Sections:")
    for s in pe.sections:
        lines.append(
            f"  {s.Name.rstrip(chr(0).encode()).decode('utf-8', 'replace'):8} "
            f"VA=0x{s.VirtualAddress:08x} VSize=0x{s.Misc_VirtualSize:08x} "
            f"Raw=0x{s.PointerToRawData:08x} RawSize=0x{s.SizeOfRawData:08x} "
            f"Flags=0x{s.Characteristics:08x}"
        )
    if hasattr(pe, "DIRECTORY_ENTRY_IMPORT"):
        lines += ["", "Imports:"]
        for entry in pe.DIRECTORY_ENTRY_IMPORT:
            names = [imp.name.decode("utf-8", "replace") for imp in entry.imports if imp.name][:40]
            lines.append(f"  {entry.dll.decode('utf-8', 'replace')}: {', '.join(names)}")
    exports = getattr(pe, "DIRECTORY_ENTRY_EXPORT", None)
    if exports:
        lines += ["", f"Exports ({len(exports.symbols)}):"]
        for sym in exports.symbols[:400]:
            lines.append(f"  {sym.ordinal:4d} 0x{sym.address:08x} {sym.name.decode('utf-8', 'replace') if sym.name else ''}")
        if len(exports.symbols) > 400:
            lines.append(f"  ... {len(exports.symbols) - 400} more")
    info = version_info(pe)
    if info:
        lines += ["", "VersionInfo:"]
        for key in sorted(info):
            lines.append(f"  {key}: {info[key]}")
    if getattr(pe, "net", None) and pe.net.mdtables:
        tables = pe.net.mdtables
        lines += ["", "CLR:"]
        if tables.Assembly:
            a = tables.Assembly.rows[0]
            lines.append(f"  Assembly: {a.Name} {a.MajorVersion}.{a.MinorVersion}.{a.BuildNumber}.{a.RevisionNumber}")
        lines.append(f"  TypeDefs: {len(tables.TypeDef.rows) if tables.TypeDef else 0}")
        lines.append(f"  MethodDefs: {len(tables.MethodDef.rows) if tables.MethodDef else 0}")
        if tables.AssemblyRef:
            lines.append("  References:")
            for r in tables.AssemblyRef:
                lines.append(f"    {r.Name} {r.MajorVersion}.{r.MinorVersion}.{r.BuildNumber}.{r.RevisionNumber}")
    return "\n".join(lines) + "\n"


def classify(path: Path) -> tuple[str, object | None, dict | None]:
    if path.suffix.lower() in {".exe", ".dll", ".pyd", ".node"}:
        try:
            pe = pefile.PE(str(path), fast_load=False)
        except pefile.PEFormatError:
            return "binary", None, None
        mi = managed_info(path)
        return ("managed-pe" if mi else "native-pe"), pe, mi
    if path.suffix.lower() in {".ini", ".txt", ".xml", ".json", ".config", ".ssp", ".csv", ".md", ".gcode", ".svg"}:
        return "text", None, None
    return "data", None, None


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    src = Path(sys.argv[1]).resolve()
    if not src.is_dir():
        sys.exit(f"not a directory: {src}")

    for sub in ("pe", "type-lists"):
        (OUT / sub).mkdir(parents=True, exist_ok=True)

    rows = []
    assemblies = {}
    hashes = []
    for path in sorted(src.rglob("*")):
        if not path.is_file():
            continue
        rel = path.relative_to(src).as_posix()
        size = path.stat().st_size
        digest = sha256(path)
        hashes.append(f"{digest} *{rel}")
        kind, pe, mi = classify(path)
        row = {
            "path": rel,
            "size": size,
            "sha256": digest,
            "kind": kind,
            "machine": "",
            "pe_timestamp": "",
            "assembly": "",
            "assembly_version": "",
            "company": "",
            "product": "",
            "file_version": "",
        }
        if pe is not None:
            row["machine"] = f"0x{pe.FILE_HEADER.Machine:04x}"
            row["pe_timestamp"] = dt.datetime.utcfromtimestamp(pe.FILE_HEADER.TimeDateStamp).isoformat()
            vi = version_info(pe)
            row["company"] = vi.get("CompanyName", "")
            row["product"] = vi.get("ProductName", "")
            row["file_version"] = vi.get("FileVersion", "")
            safe = rel.replace("/", "__")
            (OUT / "pe" / f"{safe}.txt").write_text(pe_summary(path, pe), encoding="utf-8")
            if mi:
                row["assembly"] = mi["assembly"] or ""
                row["assembly_version"] = mi["assembly_version"] or ""
                assemblies[rel] = mi
                tl = OUT / "type-lists" / f"{path.name}.types.txt"
                tl.write_text("\n".join(mi["types"]) + "\n", encoding="utf-8")
        rows.append(row)

    with (OUT / "files.csv").open("w", newline="", encoding="utf-8") as fh:
        writer = csv.DictWriter(fh, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)
    (OUT / "hashes.sha256").write_text("\n".join(hashes) + "\n", encoding="utf-8")
    (OUT / "assemblies.json").write_text(json.dumps(assemblies, indent=2) + "\n", encoding="utf-8")
    print(f"wrote {len(rows)} rows, {len(assemblies)} managed assemblies")


if __name__ == "__main__":
    main()
