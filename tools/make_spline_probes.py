#!/usr/bin/env python3
"""Generate SPLINE-entity DXF probes that follow the structure of the
owner's Corel exports (SPLINE with control points + clamped knots),
because the LitCAD presenter only vectorizes SPLINE-style entities
(LWPOLYLINE/POLYLINE imports render on canvas but produce an empty
get-path).  Template: CHEST.dxf header/tables/blocks are reused and
only the ENTITIES section is replaced.

Usage: python3 tools/make_spline_probes.py [template_dxf] [out_dir]
"""
import math
import sys
from pathlib import Path


def densify(pts, step=12.0):
    out = []
    n = len(pts)
    for i in range(n):
        x1, y1 = pts[i]
        x2, y2 = pts[(i + 1) % n]
        seg = math.hypot(x2 - x1, y2 - y1)
        k = max(1, int(seg // step))
        for j in range(k):
            t = j / k
            out.append((x1 + (x2 - x1) * t, y1 + (y2 - y1) * t))
    return out


def clamped_knots(n_ctrl, degree=3):
    if n_ctrl <= degree:
        return [0.0] * (n_ctrl + degree + 1)
    interior = [j / (n_ctrl - degree) for j in range(1, n_ctrl - degree)]
    return [0.0] * (degree + 1) + interior + [1.0] * (degree + 1)


def pair(code, value):
    return f"{code:>3}\n{value}"


def spline_entity(handle, owner, layer, ctrl_pts):
    degree = 3
    pts = ctrl_pts + [ctrl_pts[0]]  # close geometrically (duplicate first)
    knots = clamped_knots(len(pts), degree)
    L = []
    L.append(pair(0, "SPLINE"))
    L.append(pair(5, handle))
    L.append(pair(330, owner))
    L.append(pair(100, "AcDbEntity"))
    L.append(pair(8, layer))
    L.append(pair(370, "     9"))
    L.append(pair(100, "AcDbSpline"))
    L.append(pair(210, "0.0")); L.append(pair(220, "0.0")); L.append(pair(230, "1.0"))
    L.append(pair(70, "    8"))  # planar, not closed-flagged (geometry closed)
    L.append(pair(71, f"     {degree}"))
    L.append(pair(72, f"    {len(knots)}"))
    L.append(pair(73, f"    {len(pts)}"))
    L.append(pair(74, "     0"))
    L.append(pair(42, "0.0000000001"))
    L.append(pair(43, "0.0000000001"))
    for k in knots:
        L.append(pair(40, repr(float(k))))
    for (x, y) in pts:
        L.append(pair(10, repr(float(x))))
        L.append(pair(20, repr(float(y))))
        L.append(pair(30, "0.0"))
    return "\n".join(L)


def build(template_text, shapes, out_path):
    lines = template_text.splitlines()
    # locate ENTITIES section content: after the "ENTITIES" name pair, before ENDSEC 0-entry
    ent_start = None
    for i, l in enumerate(lines):
        if l.strip() == "ENTITIES":
            ent_start = i + 1  # first pair line after the (2,ENTITIES) value
            break
    ent_end = None
    for i in range(ent_start, len(lines)):
        if lines[i].strip() == "0" and lines[i + 1].strip() == "ENDSEC":
            ent_end = i
            break
    # grab a handle+owner+layer from the template's first SPLINE entity
    handle, owner, layer = "2A0", "1F", "0"
    for i, l in enumerate(lines):
        if l.strip() == "SPLINE":
            for j in range(i, min(i + 30, len(lines))):
                c = lines[j].strip()
                if c == "5":
                    handle = lines[j + 1].strip()
                elif c == "330":
                    owner = lines[j + 1].strip()
                elif c == "8" and layer == "0":
                    layer = lines[j + 1].strip()
            break
    ents = []
    for idx, shape in enumerate(shapes):
        h = f"{int(handle, 16) + idx:X}"
        ents.append(spline_entity(h, owner, layer, densify(shape)))
    new_lines = lines[:ent_start] + ["\n".join(ents).split("\n")] + lines[ent_end:]
    flat = []
    for part in new_lines:
        if isinstance(part, list):
            flat.extend(part)
        else:
            flat.append(part)
    out_path.write_text("\n".join(flat) + "\n", encoding="latin-1")
    print("wrote", out_path)


def main():
    template = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(
        "/mnt/c/Users/Pongo/Downloads/SIGNAGE/CHEST.dxf")
    outdir = Path(sys.argv[2]) if len(sys.argv) > 2 else Path(
        "/mnt/c/Users/Pongo/zccad-clone/samples/golden-capture/probes")
    text = template.read_text(encoding="latin-1")
    T = [(365.7373, 274.0309), (434.2626, 274.0309), (434.2626, 463.6718),
         (487.5332, 463.6718), (487.5332, 525.9689), (312.4667, 525.9689),
         (312.4667, 463.6718), (365.7373, 463.6718)]
    build(text, [T], outdir / "t_letter_spline.dxf")
    build(text, [[(350, 370), (450, 370), (450, 430), (350, 430)]],
          outdir / "rect_spline.dxf")
    build(text, [
        [(260, 380), (300, 380), (300, 420), (260, 420)],
        [(383, 337), (417, 337), (417, 432), (444, 432), (444, 463), (356, 463), (356, 432), (383, 432)],
        [(480, 440), (520, 400), (480, 360), (440, 400)],
    ], outdir / "multi_spline.dxf")
    build(text, [
        [(344, 375), (394, 375), (394, 425), (344, 425)],
        [(406, 375), (456, 375), (456, 425), (406, 425)],
    ], outdir / "connect_spline.dxf")
    print("done")


if __name__ == "__main__":
    main()
