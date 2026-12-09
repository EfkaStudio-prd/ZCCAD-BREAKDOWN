# Checklist Sesi Dongle — Langkah Rinci Per Klik (E1–E13, M1, M2)

Dongle SuperDog **harus tercolok sebelum LitCAD dibuka** (kalau tidak,
LitCAD menolak jalan sama sekali). Sesi ini ±1 jam. File uji ada di
folder `probes/`, hasil simpan ke folder `out/`. Setelah tiap
eksperimen bilang “E## selesai” di chat — saya bedah hasilnya langsung.

---

## 0. Peta layar ZCCAD (3 zona)

1. **Toolbar atas** — tombol Open, **Import**, Combine, floor, panel,
   Machine layout size (Wid 800 / High 800), Page Center, Horizontal,
   Layout, Print Order, dll.
2. **Kanvas tengah (putih besar)** — bentuk huruf/DXF yang di-import
   muncul di sini (garis merah). Di sinilah kamu mengecek hasil import.
3. **Panel kanan “output”** — tab-tabnya (baris atas: Surround Side,
   Fill Panel, Baseplate; baris bawah: **Letter Shell**, Color Switch,
   Footstep, Prevent Curl, Connect Letter). Kotak angka parameter ada
   di sini. Di **bawah panel kanan** ada tombol:
   **get path** (kecil, teks merah, kiri) + kotak abu-abu panjang
   di kanannya (tempat path file tujuan), tombol **view** (kuning),
   tombol **file output** (biru, paling bawah kanan).

## 1. Persiapan sekali saja (±5 menit)

1. Pastikan dongle SuperDog tercolok ke USB. Buka LitCAD dari
   shortcut/foldernya: `C:\Users\Pongo\Downloads\3D Print Software S528\3D Print Software S528\S528\`
   (file exe di folder itu). Tunggu sampai jendela utama ZCCAD terbuka penuh.
2. Cek toolbar atas: **Machine layout size → Wid 800, High 800**. Bila
   bukan 800/800, ketik ulang 800 keduanya lalu klik **OK**. Jangan diubah lagi.
3. Buka **File Explorer**, buat dua jendela berdampingan:
   - Jendela A: `C:\Users\Pongo\zccad-clone\samples\golden-capture\out`
   - Jendela B: folder S528 di atas (tempat `GcodePara.ini` tinggal)
4. Baseline: di Jendela B klik kanan `GcodePara.ini` → **Copy**, ke
   Jendela A → **Paste**, lalu **F2** (rename) → `BASELINE.ini`.
5. Di LitCAD buka tab **Letter Shell** (kanan atas), pastikan isinya
   baseline teruji 15 mm: letter height **15**, layer height **0.3**,
   knife width **0.4**, wall thickness **1.2**, wall compensate **0**,
   line count **1**, line height **0**, line offset **0.8**,
   oblique width **0**, panel height **0**, bottom height **0**,
   inner height **0**, around offset **15**, around count **2**,
   radio **regular printf** terpilih. Yang berbeda, ketik ulang.

## 2. Ritual umum tiap eksperimen (selalu urutan ini!)

1. **Import DXF**: klik tombol **Import** (toolbar atas, tombol ke-2
   dari kiri). Di dialog Open: klik address bar atas dialog, ketik
   `C:\Users\Pongo\zccad-clone\samples\golden-capture\probes` tekan
   Enter, klik dua kali file probe sesuai kartu. 
   → Cek kanvas tengah: bentuk harus muncul. Bila bentuk di sudut/aneh,
   klik **Page Center** (toolbar atas). Bila dialog error muncul:
   **foto layarnya, kirim ke chat, berhenti** — jangan lanjut.
2. **Atur nilai** di tab yang disebut kartu (klik nama tab di panel kanan).
3. Klik **get path** (kanan bawah, teks merah). Tunggu progress jalan
   sampai selesai — **jangan klik apa-apa dulu**. (Di tahap ini LitCAD
   menghitung jalur + menulis `GcodePara.ini` — inilah yang kita tangkap.)
4. **Isi tujuan file**: klik kotak abu-abu panjang di kanan tombol
   get path (atau tombol `...` di sisinya) → dialog Save muncul →
   di address bar dialog ketik
   `C:\Users\Pongo\zccad-clone\samples\golden-capture\out` Enter →
   ketik **File name** persis seperti di kartu (mis. `E1a_oblique2.gcode`)
   → **Save**. Kotak abu-abu sekarang berisi path lengkap tujuan.
5. Klik **file output** (biru, kanan bawah). Dialog tertutup — file
   G-code sudah tersalin ke folder `out/`. (Urutan 3→4→5 penting:
   file output hanya menyalin hasil get path terakhir.)
6. **Copy INI hasil**: ke Jendela B (folder S528), klik kanan
   `GcodePara.ini` → Copy, ke Jendela A → Paste, **F2** rename menjadi
   nama yang sama dengan G-code tapi `.ini` (mis. `E1a_oblique2.ini`).
7. Chat: “E1a selesai”. Lanjut eksperimen berikutnya.

Baseline selalu dikembalikan sebelum eksperimen berikutnya bila kartu
tidak bilang lain: import ulang tidak perlu — huruf di kanvas tetap,
cukup ketik ulang nilai di tab sesuai kartu berikutnya.

---

## 3. Kartu eksperimen

### E1 — Bevel / kemiringan sisi (DXF: t_letter.dxf) ← mulai di sini
Tujuan: rumus persis kemiringan dinding (oblique) + panel height.
1. Ritual umum langkah 1–2 dengan `t_letter.dxf`. Bentuk T harus muncul di kanvas.
2. Tab **Letter Shell**: ubah **oblique width = 2** (saja).
3. Ritual langkah 3–6. Simpan sebagai **`E1a_oblique2`**.
4. Kembali ke tab Letter Shell: **panel height = 3** (oblique tetap 2).
5. Ritual langkah 3–6. Simpan sebagai **`E1b_oblique2_panel3`**.
6. Kembalikan oblique width = 0, panel height = 0. Chat “E1 selesai”.

### E2 — Surround side flat (DXF: rect_100x60.dxf)
1. Import `rect_100x60.dxf`, baseline apa adanya.
2. Klik tab **Surround Side** (baris atas panel kanan).
3. Aktifkan **Flat** (centang/kolom flat-nya; biarkan angka default:
   height1 0.9, height2 3, width 3, wtop 2, wbottom 2, offsetFlat 0.8).
   Bila UI-nya bukan centang tapi tombol/checkbox lain: ikuti label
   “flat” di tab itu; foto tab-nya bila ragu.
4. Ritual get path → file output → copy INI. Simpan **`E2_surround_flat`**.

### E3 — Surround side sharp (DXF: rect_100x60.dxf)
Sama persis E2, tapi aktifkan **Sharp** (offsetSharp 0.4, Flat dimatikan lagi).
Simpan **`E3_surround_sharp`**. Kembalikan keduanya OFF.

### E4 — Panel fill (DXF: rect_100x60.dxf)
1. Import rect, baseline.
2. Tab **Fill Panel** → aktifkan **Fill** (bUsedFill). Flower tetap OFF,
   LineSide biarkan ON (seperti screenshot). Angka lain biarkan default.
3. Ritual umum. Simpan **`E4_panelfill`**; kembalikan Fill OFF.

### E5 — Bottom fill + floor asli (DXF: rect_100x60.dxf) — EKSPLORASI
Bagian ini alur UI-nya kita pelajari bareng (belum diketahui persis):
1. Import rect, baseline.
2. Klik tombol **floor** di toolbar atas (dekat panel). **Foto layarnya**
   (dialog/panel apa yang muncul) dan kirim ke chat sebelum melanjutkan.
3. Ikuti petunjuk di layar (kemungkinan: pilih area/panel dari DXF yang
   sama) sampai floor/base terpilih. Foto lagi bila ada dialog baru.
4. Aktifkan bottom fill sesuai UI yang terbuka, get path, file output.
   Simpan **`E5_bottomfill`**. Kembalikan seperti semula bila bisa.

### E6 — Reverse print (DXF: t_letter.dxf)
1. Import T, baseline.
2. Tab Letter Shell → klik radio **reverse printf** (atas kiri panel).
3. Ritual umum. Simpan **`E6_reverse`**. Kembalikan ke regular printf.

### E7 — Color zones 3 warna (DXF: t_letter.dxf)
1. Import T, baseline.
2. Tab **Color Switch**: set jumlah zona/layer group = **3**;
   tinggi zona (dbLayerHeight) = **5, 5, 5**;
   tool per zona (glueNo) = **1, 2, 3**.
   (Label persisnya ikuti UI tab itu; foto tabnya bila beda.)
3. Ritual umum. Simpan **`E7_color3`**. G-code-nya cukup disimpan,
   **tidak perlu dicetak** — yang dibaca urutan M104/T/purge-nya.

### E8 — Multi-huruf & urutan cetak (DXF: multi_3letters.dxf)
1. Import multi (3 bentuk terpisah), baseline.
2. Ritual umum tanpa mengubah apa pun → **`E8a_multi_default`**.
3. Klik tombol **Print Order** (toolbar atas, ikon 1234). Foto dialognya.
   Bila bisa mengubah urutan: buat urutannya terbalik dari default,
   get path lagi → **`E8b_multi_order`**. Bila tidak bisa diubah, catat di chat.

### E9 — Connect letter (DXF: connect_letters.dxf)
1. Import connect (2 kotak berjarak 12 mm), baseline.
2. Tab **Connect Letter** → **Used** ON (nilai lain default).
3. Ritual umum → **`E9_connect`**. Kembalikan Used OFF.

### E10 — Letter type / mode khusus (DXF: t_letter.dxf) — EKSPLORASI
1. Tab Letter Shell: klik dropdown **letter type** (sekarang “line”).
   **Foto daftar opsinya**, kirim ke chat.
2. Untuk tiap opsi di daftar: pilih opsi → ritual umum →
   simpan `E10_<nama-opsi>` (contoh `E10_line`, `E10_...`).

### E11 — Probe cakupan DXF (import satu per satu)
Untuk tiap file berikut: **Import** → lihat kanvas.
- Berhasil tampil wajar → lanjut ritual umum (get path + file output +
  copy INI), nama `E11_<nama-probe>`.
- Gagal / bentuk salah / error → **foto layarnya**, catat pesan errornya
  di chat, lanjut file berikutnya (tidak perlu get path).
Urutan file: `arc_c.dxf` → `spline_s.dxf` → `bulge_probe.dxf` →
`circle_probe.dxf` → `insert_probe.dxf` → `text_probe.dxf`.

### E12 — Ekstrem (DXF: rect_100x60.dxf, tiga putaran)
- E12a: tab Letter Shell → **layer height = 0.2** → ritual → `E12a_layer02`
- E12b: **wall thickness = 0.8, line count = 2, line offset = 0.7** → `E12b_bead08`
- E12c: **layer height = 0.5** → `E12c_layer05`
Setelah tiap putaran kembalikan nilai baseline. Suhu tetap 220.

### E13 — Glue compensation (DXF: spline_s.dxf) — EKSPLORASI
1. Cari field **compensate near/far** (kemungkinan di panel output bagian
   bawah/advanced — ada tombol untuk membuka kelompok machine parameter).
   Foto area field itu dulu bila ketemu.
2. Bila ketemu: set **near 0.3, far 0.3** (dis biarkan 30) → ritual umum
   dengan `spline_s.dxf` → **`E13_gluecomp`**.
3. Bila tidak ketemu: foto semua tab yang ada, kirim ke chat.

### M1 — Dump M503 firmware (tanpa LitCAD)
1. Colok USB printer ke PC. Buka **Device Manager** → catat nomor COM
   port printer (mis. COM5) di bagian Ports.
2. Buka **Pronterface** (bila belum terinstall: Printrun dari
   github.com/kliment/Printrun → unduh installer Windows → install).
3. Di Pronterface: pilih **COM port** tadi, baud **115200**, klik **Connect**.
   Tunggu sampai tersambung (bila gagal: coba baud **250000**).
4. Di kotak perintah bawah, ketik `M503` lalu Enter **sekali saja**.
   (M503 hanya membaca setting — aman, printer tidak bergerak.)
5. Blokir seluruh teks respon di panel kanan → Copy → paste ke Notepad →
   Save As `out/M1_M503.txt`.
Alternatif tanpa Pronterface: di display printer buka menu
**Option → Machine Settings** dan foto halaman Steps/Feedrate/Accel
yang ada — kirim fotonya ke chat.

### M2 — Diameter filamen aktual
1. Ambil jangka sorong (caliper). Ukur filamen yang terpasang di mesin
   di **5 titik berbeda** sepanjang ±1 meter dari ujung spool.
2. Kirim kelima angka itu ke chat (mm, apa adanya — saya ratakan).

---

## 4. Bila ada masalah

| Gejala | Tindakan |
|---|---|
| Import berhasil tapi bentuk tidak muncul / sangat kecil | Klik **Page Center**; foto kanvasnya; lanjut catat di chat (kemungkinan soal satuan DXF — itu temuan E11 yang sah) |
| Dialog error saat import/get path | Foto dialognya persis, kirim ke chat, **berhenti di eksperimen itu**, lanjut berikutnya |
| get path lama (>2 menit) | Tunggu sampai progress berhenti; bila macet total, foto layar lalu ulangi klik get path sekali |
| Lupa sudah get path atau belum | Selalu ulangi ritual lengkap dari langkah 3 — file output selalu menyalin hasil get path terakhir |
| `GcodePara.ini` tidak berubah setelah get path | Pastikan klik **get path** (bukan view/file output) sudah dilakukan; copy INI selalu **setelah** get path selesai |

## 5. Selesai sesi

Bila semua kartu beres (atau berhenti di mana pun), tulis
**“sesi selesai”** di chat. Saya bedah semua trio file di `out/`,
kunci paritas engine per fitur, lalu lanjut build BKK LetterLabs Studio.
