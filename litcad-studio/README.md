# LitCAD Studio — pengganti UI LitCAD/ZCCAD

Aplikasi web satu halaman untuk membuat huruf sign (channel letter)
dengan **slider yang bisa digeser + kotak angka yang bisa diketik**,
**live 3D preview** yang berubah mengikuti slider, dan **Export
G-code dialek LitCAD** yang siap cetak di mesin Iguana 800 — tanpa
perlu membuka LitCAD asli sama sekali.

Konsepnya seperti Letra Maker (letter sign generator), tapi semua
parameternya adalah parameter LitCAD asli yang sudah terbukti dari
`../samples/template-gcode/` (preset `fix.ini` 15 mm dan
`FRAME INFINITY.ini` 25 mm). Dokumentasi teknis: `../docs/13-litcad-studio.md`.

## Cara membuka

Cukup **double-click `index.html`** — semua library & font sudah
tertanam (folder `vendor/`), tidak perlu internet/server.
(Alternatif: `python -m http.server` di folder ini lalu buka
`http://localhost:8000`.)

## Cara pakai

1. **Sumber Huruf** — ketik teks (default `SIGN`), pilih font
   (4 font bawaan: Archivo Black, Bebas Neue, Bungee, Titan One,
   atau import `.ttf` sendiri), atur **Lebar total huruf di bed**.
   Tab **File DXF**: jatuhkan file `.dxf` (outline dari Corel/CAD)
   — sudah teruji pada `../samples/template-gcode/sign.dxf`.
2. **Geser slider** di panel — preview 3D (oranye) langsung berubah:
   tinggi huruf, jumlah dinding, pangkon, frame luar, dst.
   Kotak angka di kanan slider bisa diketik untuk nilai persis.
3. **Preset** di atas: `25 mm · 3 dinding` (FRAME INFINITY) atau
   `15 mm · 1 dinding` (fix.ini) mengisi semua slider sekaligus.
4. **Export G-code** — unduh `.gcode` dialek LitCAD untuk mesin
   (header 220 °C, retract 85 mm, parkir X750 Y750 — sama seperti
   G-code teruji). **Simpan INI LitCAD** mengunduh `GcodePara.ini`
   dengan nilai slider saat ini bila mau dibuka di LitCAD asli.
   **Screenshot 3D** menyimpan gambar preview.
5. Panel **Preview**: slider "Potong preview di Z" memotong model
   per ketinggian (cek pangkon di tengah huruf), centang "Garis
   lapis" untuk garis-garis lapis 0,3 mm.

Statistik di bawah viewport: jumlah lapis, panjang filamen (m & gram),
estimasi waktu (tanpa percepatan), dan dimensi huruf. Peringatan
kuning muncul bila frame preside/anti-curl keluar bed 800×800.

## Sync langsung dari ZCCAD (live preview dari setting aslinya)

ZCCAD asli tidak diubah sama sekali (binary-nya terproteksi
Virbox + dongle). Sebagai gantinya ada **bridge** kecil yang membaca
`GcodePara.ini` milik ZCCAD secara live:

1. Double-click **`bridge/start-bridge.bat`** (jendela hitam tetap
   terbuka selama bridge jalan; isinya `bridge/watch_ini.py`,
   murni Python standard library).
2. Buka Studio ini lalu klik **Sync ZCCAD** (badge hijau
   “LIVE ZCCAD · INI hh:mm:ss” = tersambung).
3. Ubah angka di **ZCCAD**, lalu klik **get path** atau **Save** di
   ZCCAD — di situlah ZCCAD menyimpan parameternya ke
   `GcodePara.ini` (folder `S528`). Dalam ±1 detik slider Studio
   mengikuti dan **preview 3D berubah sendiri** (`preview-sync.png`).
4. Opsional centang **Tulis balik ke INI**: slider Studio menulis
   balik ke `GcodePara.ini` ZCCAD (backup `.bridge-backup` dibuat
   otomatis; matikan centang ini bila hanya mau membaca).

Shortcut: buka Studio dengan `?sync=1` di belakang URL untuk
langsung sync. Tanpa bridge, tombol Sync hanya menampilkan status
“bridge mati” dan Studio tetap bisa dipakai normal (export G-code
langsung dari slider).

## Letter Style (preset ≠ style)

Preset dasar tetap dua: **25 mm** (3 dinding) dan **15 mm**
(1 dinding) — preset lain menyusul nanti. Urutannya bebas:
pilih preset dulu atau style dulu, keduanya saling menempel
(preset tidak menghapus style, style tidak mengubah tinggi/passes
preset). Lalu semua slider tetap bisa diubah bebas (custom).

Galeri **Letter Style** berisi 18 template gaya huruf
(Acrylic Face Printed Back / Hollow Back / Fit / Back Fit /
Frame-Fit, Single/Dual Support, Retroiluminado, Printed Face-Fit,
Double LED, Neon LED, Curva, Inclinada, Parametric Cutout,
Organic, Fundo Inclinado, Lightbox Multicolorido, Luminoso) —
masing-masing mengubah konstruksi huruf di preview **dan**
G-code-nya (alas cetak, muka cetak berlubang, rib dalam, kanal LED,
huruf melengkung/miring, dasar wedge, box bundar). Muka akrilik
bisa diunduh sebagai **Face SVG** untuk laser cutting.
Detail: `../docs/14-letter-styles.md`. Index part template
LetraMaker (`separate_parts*.zip` kamu): `templates/`.

Tab **Template STL**: jatuhkan `box_*.stl`/`lid_*.stl` dari zip
template untuk preview part aslinya (slice-nya di OrcaSlicer).

## Slider ↔ parameter LitCAD (ringkasan)

| Slider UI | INI LitCAD | Preset 25 mm | Preset 15 mm |
|---|---|---|---|
| Tinggi huruf | `dbHeightShell` | 25 | 15 |
| Tinggi lapis | `dbHeightLayer` | 0.3 | 0.3 |
| Lebar dinding | `dbThicknessOrigin` | 1.2 | 1.2 |
| Jumlah dinding | `iThichnessCount` | 3 | 1 |
| Jarak antar dinding | `dbThichnessOffset` | 0.9 | 0.8 |
| Kompensasi dinding | `dbThicknessCompensate` | 0 | 0 |
| Kemiringan sisi | `dbWidthSide` | 0 | 0 |
| Pangkon: posisi/tebal/lebar/kecepatan | `footStep.*` | 8 / 22 · 0.9 · 2.4 · 30 mm/s | 2 / 12.5 · 0.3 · 1.2 · 40 mm/s |
| Jarak frame preside / jumlah loop | `dbOffsetPreSide` / `iNumPreSide` | 15 / 2 | 15 / 2 |
| Jarak loop anti-curl | `dbCurlWidth` | 3 | 3 |
| Suhu / kecepatan dinding / lapis-1 / travel | `iT0,iT1` / `iSpeedWork` / `iSpeedFirstLayer` / `iSpeedIdle` | 220 · 50 · 21 · 300 mm/s | 220 · 50 · 21 · 200 mm/s |

Semua kecepatan di UI dalam mm/s; di G-code/INI otomatis ×60 (mm/min),
persis format LitCAD.

## Catatan jujur (deviasi dari LitCAD asli)

- **Frame preside** digambar sebagai outline gabungan huruf yang
  di-offset (loop kuning di preview). LitCAD asli loop-nya mengikuti
  bentuk huruf per kontur — hasilnya beda jalur, tapi fungsinya sama
  (frame buangan pembersih nozzle). Selisih filamen total ≈1,3% pada
  huruf tunggal (`T`) dibanding G-code LitCAD.
- Ritual travel antar-loop disederhanakan (LitCAD mengulang perintah
  yang sama beberapa kali). Hasil cetak sama.
- **Alas grid** (`bottomFill`) di preset teruji ternyata tidak
  menghasilkan grid di G-code (kemungkinan butuh objek floor di UI
  asli), jadi default-nya **mati** di sini — nyalakan bila mau alas
  grid sungguhan di lapis bawah.
- Warna oranye = dinding huruf 25 mm (3 pass), kuning = preside,
  merah muda = anti-curl, biru = alas grid. Warna bukan warna spool.

## Untuk pengembang

- `js/geometry.js` — offset/union/difference poligon (ClipperLib).
- `js/dxf.js` — parser DXF (LINE/LWPOLYLINE/ARC/CIRCLE/ELLIPSE/SPLINE).
- `js/gcode.js` — mesin toolpath + emitter G-code + INI. Dipakai juga
  untuk statistik live (estimasi perimetrik).
- `js/app.js` — UI + Three.js preview. `js/fonts.js` — font base64.
- Test tanpa browser: `node tests/run-tests.js` (63 assertion:
  geometri, font, DXF sign.dxf, G-code vs T.gcode, INI).

Lisensi library pihak ketiga: `vendor/NOTICE-vendor.txt`.
