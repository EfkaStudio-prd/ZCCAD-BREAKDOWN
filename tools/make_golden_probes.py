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
    lwpoly(msp, [(-50, -30), (50, -30), (50, 30), (-50, 30)])
    save(doc, outdir, "rect_100x60.dxf")

    # t_letter — T contour (same proportions as proven T.gcode pass-1)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(-34.2627, -125.9691), (34.2626, -125.9691), (34.2626, 63.6718),
                 (87.5332, 63.6718), (87.5332, 125.9689), (-87.5332, 125.9689),
                 (-87.5332, 63.6718), (-34.2627, 63.6718)])
    save(doc, outdir, "t_letter.dxf")

    # arc_c — C shape from 2 ARC + 2 LINE (arc coverage + chaining)
    doc = new_doc(); msp = doc.modelspace()
    msp.add_arc((0, 0), 50, -55, 235)
    msp.add_arc((0, 0), 34, -55, 235)
    a1 = math.radians(-55); a2 = math.radians(235)
    msp.add_line((50 * math.cos(a1), 50 * math.sin(a1)), (34 * math.cos(a1), 34 * math.sin(a1)))
    msp.add_line((34 * math.cos(a2), 34 * math.sin(a2)), (50 * math.cos(a2), 50 * math.sin(a2)))
    save(doc, outdir, "arc_c.dxf")

    # circle_probe — single CIRCLE entity
    doc = new_doc(); msp = doc.modelspace()
    msp.add_circle((0, 0), 30)
    save(doc, outdir, "circle_probe.dxf")

    # spline_s — closed smooth blob via SPLINE fit points
    doc = new_doc(); msp = doc.modelspace()
    fit = [(50, 0), (35, 32), (0, 42), (-38, 28), (-48, 0), (-30, -34), (5, -44), (40, -28)]
    msp.add_spline(fit, dxfattribs={"flags": 1})  # closed
    save(doc, outdir, "spline_s.dxf")

    # bulge_probe — rounded rectangle via LWPOLYLINE bulges
    doc = new_doc(); msp = doc.modelspace()
    b = math.tan(math.pi / 8)  # 90-degree arc bulge
    lwpoly(msp, [(15, 0), (85, 0), (100, 15), (100, 45), (85, 60), (15, 60), (0, 45), (0, 15)],
           close=True, bulges=[0, b, 0, b, 0, b, 0, b])
    save(doc, outdir, "bulge_probe.dxf")

    # multi_3letters — 3 scattered closed shapes (print order / seams)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(-140, -20), (-100, -20), (-100, 20), (-140, 20)])
    lwpoly(msp, [(-17, -63), (17, -63), (17, 32), (44, 32), (44, 63), (-44, 63), (-44, 32), (-17, 32)])
    lwpoly(msp, [(80, 40), (120, 0), (80, -40), (40, 0)])
    save(doc, outdir, "multi_3letters.dxf")

    # connect_letters — two rects 12 mm apart (connect-word bridges)
    doc = new_doc(); msp = doc.modelspace()
    lwpoly(msp, [(-56, -25), (-6, -25), (-6, 25), (-56, 25)])
    lwpoly(msp, [(6, -25), (56, -25), (56, 25), (6, 25)])
    save(doc, outdir, "connect_letters.dxf")

    # insert_probe — BLOCK + INSERT (normal + scaled/rotated)
    doc = new_doc(); msp = doc.modelspace()
    blk = doc.blocks.new(name="RECT100")
    blk.add_lwpolyline([(-50, -25), (50, -25), (50, 25), (-50, 25)], close=True)
    msp.add_blockref("RECT100", (0, 0))
    msp.add_blockref("RECT100", (160, 60), dxfattribs={"xscale": 0.5, "yscale": 0.5, "rotation": 30})
    save(doc, outdir, "insert_probe.dxf")

    # text_probe — TEXT entity + small rect (does LitCAD rasterize TEXT?)
    doc = new_doc(); msp = doc.modelspace()
    msp.add_text("A", dxfattribs={"height": 60, "insert": (0, 0)})
    lwpoly(msp, [(-30, -90), (30, -90), (30, -70), (-30, -70)])
    save(doc, outdir, "text_probe.dxf")

    print("done:", len(list(outdir.glob('*.dxf'))), "probes in", outdir)


if __name__ == "__main__":
    main()
