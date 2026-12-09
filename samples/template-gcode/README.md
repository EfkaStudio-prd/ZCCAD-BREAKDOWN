# samples/template-gcode/

Salinan utuh folder `C:\Users\Pongo\Documents\template gcode`
(setting teruji + hasil G-code + panduan), atas permintaan pemilik
mesin. Ini **bukan** output vendor — ini preset & hasil cetak
ZCCAD/LitCAD yang terbukti berhasil di mesin Iguana 800, dipakai
sebagai sumber kebenaran untuk terjemahan ke OrcaSlicer
(`docs/12-orca-litcad-profiles.md`, `orca-profiles/`).

| Pasangan terbukti | INI | G-code | Shell |
|---|---|---|---|
| A | `fix.ini` | `Advertisingfix.gcode` (+ `.data`) | 15 mm, 1 dinding |
| B | `listsamping.ini` | `ListSampingfix.gcode` (+ `.data`) | 15 mm, 1 dinding |
| C | `FRAME INFINITY .ini` (≈ `config/GcodePara.ini` live) | `T.gcode` | 25 mm, 3 dinding @0,9 |

Lainnya:

- `01_PRESET/KITAKITAFIX_RE.ini` — rekonstruksi (status RE di `README.txt`
  folder aslinya: belum round-trip ZCCAD), selaras dengan `fix.ini`.
- `03_DATA/audit.json`, `51_layers.csv`, `seam_wall.csv` — bedah statis
  `Kitakitafix.gcode` (51 lapis @0,3; lip/pangkon di Z 2,4 & 12,9;
  seam tetap per kontur).
- `00_PREVIEW/*.png`, `02_PANDUAN/*.pdf` — preview & panduan bedah
  (render analisis, bukan screenshot mesin).
- `sign.dxf` — outline DXF contoh (belum ada konverter DXF→STL untuk Orca).
- `README.txt` — catatan folder asli (bahasa Indonesia).
