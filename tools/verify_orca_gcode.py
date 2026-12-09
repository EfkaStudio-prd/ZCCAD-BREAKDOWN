#!/usr/bin/env python3
"""Compare G-code extrusion behaviour between LitCAD (absolute E, G82)
and OrcaSlicer (relative E, M83) outputs.

Reports, per file: layer count / Z range, temperatures, extrusion
feeds by feature type, E-per-mm samples, travel feeds, first-layer
vs body XY length, and total filament.  Standard library only.

Usage:
    python3 tools/verify_orca_gcode.py ORCA.gcode LITCAD.gcode [...]
"""
import collections
import math
import re
import statistics
import sys
from pathlib import Path


def word(line, letter):
    m = re.search(rf"\b{letter}(-?[\d.]+)", line)
    return float(m.group(1)) if m else None


def analyse(path):
    lines = Path(path).read_text(errors="ignore").splitlines()
    temps = collections.Counter()
    feeds = collections.Counter()
    travels = collections.Counter()
    e_per_mm = collections.defaultdict(list)
    per_z = collections.defaultdict(float)
    x = y = z = None
    e_abs = 0.0
    e_max = 0.0
    e_total_rel = 0.0
    feed = None
    relative = False
    cur_type = "LitCAD"
    footer_filament = None

    for raw in lines:
        s = raw.strip()
        if s.startswith(";TYPE:"):
            cur_type = s[5:].strip().lstrip(":")
            continue
        if "filament used [mm]" in s:
            m = re.search(r"=\s*([\d.]+)", s)
            if m:
                footer_filament = float(m.group(1))
            continue
        if s.startswith(";"):
            continue
        if s.startswith("M83"):
            relative = True
            continue
        if s.startswith("M82"):
            relative = False
            continue
        if re.match(r"M10[49]\b", s):
            temps[s] += 1
            continue
        if not re.match(r"G[01]\b", s):
            continue
        f = word(s, "F")
        nx, ny, nz, ne = word(s, "X"), word(s, "Y"), word(s, "Z"), word(s, "E")
        if f:
            feed = int(f)
        if nx is not None and x is not None:
            d = math.hypot(nx - x, (ny if ny is not None else y) - y)
            if ne is not None:
                de = ne if relative else ne - e_abs
            else:
                de = 0.0
            if de > 0 and d > 0.05:
                feeds[(cur_type, feed)] += 1
                if d > 5.0:
                    e_per_mm[cur_type].append(de / d)
                per_z[round(nz if nz is not None else (z or 0.0), 2)] += d
                e_total_rel += de
            elif d > 0.05:
                travels[feed] += 1
        if nx is not None:
            x = nx
        if ny is not None:
            y = ny
        if nz is not None:
            z = nz
        if ne is not None:
            e_abs = ne
            e_max = max(e_max, ne)

    print(f"\n===== {path} ({len(lines)} lines) =====")
    zs = sorted(k for k in per_z if k > 0)
    if zs:
        vals = [per_z[k] for k in zs]
        print(f"layers: {len(zs)}  Z {zs[0]}..{zs[-1]}  "
              f"XY/layer first={vals[0]:.0f} median={statistics.median(vals):.0f}")
    print("temps:", dict(temps.most_common(6)))
    for t in sorted(e_per_mm):
        v = e_per_mm[t]
        if v:
            print(f"E/mm {t:20s} median={statistics.median(v):.6f} n={len(v)}")
    print("extrusion feeds:", feeds.most_common(8))
    print("travel feeds:", travels.most_common(4))
    total = footer_filament if footer_filament is not None else (
        e_total_rel if relative else e_max)
    print(f"filament total [mm]: {total:.1f}")


def main(argv):
    if len(argv) < 2:
        print(__doc__)
        return 2
    for p in argv[1:]:
        analyse(p)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
