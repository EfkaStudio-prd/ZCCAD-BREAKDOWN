# Checklist Sesi Dongle — Golden Capture ZCCAD (E1–E13, M1, M2)

Dongle SuperDog sudah tercolok = LitCAD bisa dibuka. Sesi ini ±1 jam:
kamu yang klik di LitCAD, file uji sudah disiapkan di folder `probes/`.
Setiap eksperimen menghasilkan **trio file**: DXF input (dari `probes/`)
+ `GcodePara.ini` hasil + G-code output. Setelah tiap eksperimen,
simpan ke folder `out/` dengan nama sesuai checklist, lalu bilang
“E## selesai” di chat — sisanya saya yang menganalisis.

## Persiapan (sekali saja, sebelum E1)

1. Buat folder `samples/golden-capture/out/` (sudah ada dari kit).
2. Buka LitCAD (dongle tercolok). Baseline yang dipakai semua
   eksperimen (preset teruji 15 mm — sama dengan screenshot ZCCAD,
   tab **Letter Shell**): letter height 15 · layer height 0.3 ·
   knife width 0.4 · wall thickness 1.2 · wall compensate 0 ·
   line count 1 · line height 0 · line offset 0.8 · oblique width 0 ·
   panel height 0 · bottom height 0 · inner height 0 ·
   around offset 15 · around count 2 · regular printf terpilih.
3. Copy baseline: salin file
   `...\S528\S528\GcodePara.ini` → `out/BASELINE.ini`.

## Protokol tiap eksperimen (selalu sama)

1. Import DXF probe (tombol **Import**) → atur nilai sesuai kartu E##.
2. Klik **get path** (kanan bawah), tunggu progress 100%.
3. Klik **file output** (biru) → simpan G-code ke `out/` dengan nama kartu.
4. Copy `S528\GcodePara.ini` → `out/<nama sama>.ini`.
5. Chat: “E## selesai”.

Bila UI tidak sama dengan kartu (label beda, dialog muncul, error):
**foto layarnya, kirim ke chat, jangan lanjut menebak.**

## Kartu eksperimen

### E1 — Bevel / slope (DXF: t_letter.dxf)
- E1a: tab Letter Shell → **oblique width = 2** (sisanya baseline). → `out/E1a_oblique2.gcode` + `.ini`
- E1b: oblique width = 2 **dan panel height = 3**. → `out/E1b_oblique2_panel3.gcode` + `.ini`

### E2 — Surround side flat (DXF: rect_100x60.dxf)
Tab **Surround Side** → centang/nilai **Flat** ON (biarkan angka default:
height1 0.9, height2 3, width 3, wtop 2, wbottom 2, offsetFlat 0.8). → `out/E2_surround_flat.*`

### E3 — Surround side sharp (DXF: rect_100x60.dxf)
Tab **Surround Side** → **Sharp** ON (offsetSharp 0.4, sisanya default). → `out/E3_surround_sharp.*`

### E4 — Panel fill (DXF: rect_100x60.dxf)
Tab **Fill Panel** → **Fill** ON (Flower tetap OFF, LineSide tetap ON). → `out/E4_panelfill.*`

### E5 — Bottom fill + floor asli (DXF: rect_100x60.dxf) — EKSPLORASI
Klik tombol **floor** di toolbar atas dan ikuti alurnya (pilih area/panel
dari DXF yang sama bila diminta), lalu aktifkan bottom fill sesuai UI.
Foto setiap langkah/dialog yang muncul dan kirim ke chat sebelum
get path pertama. Nama output: `out/E5_bottomfill.*`

### E6 — Reverse print (DXF: t_letter.dxf)
Tab Letter Shell → pilih radio **reverse printf**. → `out/E6_reverse.*`

### E7 — Color zones 3 warna (DXF: t_letter.dxf)
Tab **Color Switch** → jumlah zona = 3, tinggi zona 5 / 5 / 5,
glue/tool per zona = 1 / 2 / 3 (sesuaikan label UI: dbLayerHeight[0..2],
iLayerGlueNo[0..2]). → `out/E7_color3.*`
Catat dari G-code nanti: urutan M104/T/purge — tidak perlu dicetak.

### E8 — Multi-huruf & print order (DXF: multi_3letters.dxf)
- E8a: baseline apa adanya → `out/E8a_multi_default.*`
- E8b: klik tombol **Print Order** (toolbar), ubah urutannya bila bisa
  (foto dialognya dulu), lalu get path lagi → `out/E8b_multi_order.*`

### E9 — Connect letter (DXF: connect_letters.dxf)
Tab **Connect Letter** → Used ON (nilai default). → `out/E9_connect.*`

### E10 — Letter type / iSideLineSel (DXF: t_letter.dxf) — EKSPLORASI
Di tab Letter Shell ada dropdown **letter type** (sekarang: line).
Foto daftar opsinya dulu, kirim ke chat. Lalu untuk tiap opsi:
pilih opsi → get path → simpan `out/E10_<opsi>.*`.

### E11 — Probe cakupan DXF asli (import saja, tanpa get path kecuali sukses)
Untuk tiap file: **Import** di LitCAD → catat sukses / gagal / hasil
tampilannya salah (foto bila error):
arc_c.dxf · spline_s.dxf · bulge_probe.dxf · circle_probe.dxf ·
insert_probe.dxf · text_probe.dxf.
Yang sukses import: lanjut get path + file output
(`out/E11_<nama>.*`). Yang gagal: cukup catat pesan errornya.

### E12 — Ekstrem (DXF: rect_100x60.dxf, tiga putaran)
- E12a: **layer height = 0.2** → `out/E12a_layer02.*`
- E12b: **wall thickness = 0.8, line count = 2, line offset = 0.7** → `out/E12b_bead08.*`
- E12c: **layer height = 0.5** → `out/E12c_layer05.*`
(Suhu tetap 220.)

### E13 — Glue compensation (DXF: spline_s.dxf) — EKSPLORASI
Cari field compensate near/far (kemungkinan di tab output/advanced —
foto tab yang berisi field itu dulu). Bila ketemu: set **0.3 / 0.3**
(Dis 30), get path → `out/E13_gluecomp.*`. Bila tidak ketemu di UI:
foto semua tab yang ada isinya field tersebut, kirim ke chat.

### M1 — Dump M503 Marlin (tanpa LitCAD)
1. Install/jalankan **Pronterface** (gratis), colok USB printer,
   pilih COM port Iguana (cek Device Manager), baud 115200
   (bila gagal coba 250000), klik Connect.
2. Kirim perintah `M503`, simpan seluruh respon ke `out/M1_M503.txt`.
Alternatif tanpa Pronterface: foto halaman menu Option di display
yang berisi Steps / Max feedrate / Acceleration (navigasi Machine
Settings) — kirim fotonya ke chat.

### M2 — Diameter filamen aktual
Ukur filamen yang terpasang di 5 titik berbeda (jangka sorong),
kirim 5 angka itu ke chat (saya hitung rata-ratanya untuk
`dbStuffWidth`).

## Selesai sesi
Bila E1–E13 + M1 + M2 beres (atau berhenti di mana pun), tulis
“sesi selesai” di chat — saya bedah semua trio file, kunci
paritas engine per fitur, dan lanjutkan build BKK LetterLabs Studio.
