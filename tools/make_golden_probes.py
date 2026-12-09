#!/usr/bin/env python3
"""Generate DXF probe files for the ZCCAD golden-capture session (E1-E13).

Each probe isolates one feature/entity so the resulting LitCAD G-code
tells us exactly how the original engine handles it.  Coordinates in mm,
origin-centred.  Requires ezdxf (pip install ezdxf).

Usage:  python3 tools/make_golden_probes.py [out_dir]
Default out: samples/golden-capture/probes/
"""
import math
import sys
from pathlib import Path

import ezdxf
from ezdxf.enums import InsertUnits


def new_doc():
    doc = ezdxf.new("R2010")
    doc.header["$INSUNITS"] = 4  # mm
    return doc


def save(doc, outdir, name):
    p = outdir / name
    doc.saveas(str(p))
    print("wrote", p)


def lwpoly(msp, pts, close=True, bulges=None):
    if bulges:
        fmt = [(x, y, b) for (x, y), b in zip(pts, bulges)]
        msp.add_lwpolyline(fmt, close=close, format="xyb")
    else:
        msp.add_lwpolyline(pts, close=close)


def main():
    outdir = Path(sys.argv[1]) if len(sys.argv) > 1 else (
        Path(__file__).resolve().parent.parent / "samples/golden-capture/probes")
    outdir.mkdir(parents=True, exist_ok=True)

    # rect_100x60 — baseline rectangle for surround/fill/extremes
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(350, 370), (450, 370), (450, 430), (350, 430)])
    save(doc, outdir, "rect_100x60.dxf")

    # t_letter — T contour (same proportions as proven T.gcode pass-1)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(365.7373, 274.0309), (434.2626, 274.0309), (434.2626, 463.6718),
                 (487.5332, 463.6718), (487.5332, 525.9689), (312.4667, 525.9689),
                 (312.4667, 463.6718), (365.7373, 463.6718)])
    save(doc, outdir, "t_letter.dxf")

    # arc_c — C shape from 2 ARC + 2 LINE (arc coverage + chaining)
    doc = new_doc(); msp = doc.modelspace()
    msp.add_arc((400, 400), 50, -55, 235)
    msp.add_arc((400, 400), 34, -55, 235)
    a1 = math.radians(-55); a2 = math.radians(235)
    msp.add_line((400 + 50 * math.cos(a1), 400 + 50 * math.sin(a1)), (400 + 34 * math.cos(a1), 400 + 34 * math.sin(a1)))
    msp.add_line((400 + 34 * math.cos(a2), 400 + 34 * math.sin(a2)), (400 + 50 * math.cos(a2), 400 + 50 * math.sin(a2)))
    save(doc, outdir, "arc_c.dxf")

    # circle_probe — single CIRCLE entity
    doc = new_doc(); msp = doc.modelspace()
    msp.add_circle((400, 400), 30)
    save(doc, outdir, "circle_probe.dxf")

    # spline_s — closed smooth blob via SPLINE fit points
    doc = new_doc(); msp = doc.modelspace()
    fit = [(450, 400), (435, 432), (400, 442), (362, 428), (352, 400), (370, 366), (405, 356), (440, 372)]
    msp.add_spline(fit, dxfattribs={"flags": 1})  # closed
    save(doc, outdir, "spline_s.dxf")

    # bulge_probe — rounded rectangle via LWPOLYLINE bulges
    doc = new_doc(); msp = doc.modelspace()
    b = math.tan(math.pi / 8)  # 90-degree arc bulge
    lwpoly(msp, [(365, 370), (435, 370), (450, 385), (450, 415), (435, 430), (365, 430), (350, 415), (350, 385)],
           close=True, bulges=[0, b, 0, b, 0, b, 0, b])
    save(doc, outdir, "bulge_probe.dxf")

    # multi_3letters — 3 scattered closed shapes (print order / seams)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(260, 380), (300, 380), (300, 420), (260, 420)])
    lwpoly(msp, [(383, 337), (417, 337), (417, 432), (444, 432), (444, 463), (356, 463), (356, 432), (383, 432)])
    lwpoly(msp, [(480, 440), (520, 400), (480, 360), (440, 400)])
    save(doc, outdir, "multi_3letters.dxf")

    # connect_letters — two rects 12 mm apart (connect-word bridges)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(344, 375), (394, 375), (394, 425), (344, 425)])
    lwpoly(msp, [(406, 375), (456, 375), (456, 425), (406, 425)])
    save(doc, outdir, "connect_letters.dxf")

    # insert_probe — BLOCK + INSERT (normal + scaled/rotated)
    doc = new_doc(); msp = doc.modelspace()
    blk = doc.blocks.new(name="RECT100")
    blk.add_lwpolyline([(-50, -25), (50, -25), (50, 25), (-50, 25)], close=True)
    msp.add_blockref("RECT100", (400, 400))
    msp.add_blockref("RECT100", (560, 460), dxfattribs={"xscale": 0.5, "yscale": 0.5, "rotation": 30})
    save(doc, outdir, "insert_probe.dxf")

    # text_probe — TEXT entity + small rect (does LitCAD rasterize TEXT?)
    doc = new_doc(); msp = doc.modelspace()
    msp.add_text("A", dxfattribs={"height": 60, "insert": (400, 430)})
    lwpoly(msp, [(370, 310), (430, 310), (430, 330), (370, 330)])
    save(doc, outdir, "text_probe.dxf")

    print("done:", len(list(outdir.glob('*.dxf'))), "probes in", outdir)


if __name__ == "__main__":
    main()
