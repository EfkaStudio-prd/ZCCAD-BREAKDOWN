# 15 — Rencana BKK LetterLabs Studio (stack + data yang dibutuhkan)

Tanggal: 2026-12-09. Status: **rencana untuk review — belum build**.
Nama produk: **BKK LETTERLABS STUDIO** — web app lokal all-in-one:
sign letter generator (dialek LitCAD/ZCCAD penuh) + slicer file 3D
untuk mesin Iguana 800 (Marlin, foto display terkonfirmasi:
nozzle 220/220, extruder-2 0/0, bed 0/0, fan 255).
Tujuan utama: **bebas dongle/flashdisk lisensi ZCCAD**, UI simple
dan easy to use seperti OrcaSlicer/PrusaSlicer + slider ala
enseigne3d, G-code tetap dialek ZCCAD persis.

Acuan riset pemilik (7 Des 2026): Deep Research SignFlex3D
(Paket 1: enseigne3d MIT), `generators_opensource.md`,
`generators_commercial.md`, gaya huruf LetraMaker/Aksorn3D,
alur Orca (plate, prepare, preview) dan FormLetter solifuse.

## 1. Keputusan arsitektur inti

**Jangan fork Prusa/Orca. Jangan patch binary ZCCAD.**
Bangun aplikasi kecil di atas dua mesin yang sudah ada:

```
┌─────────────────────────────────────────────────────────────┐
│ BKK LetterLabs Studio (web app lokal, TypeScript)           │
│  UI ala Orca (plate + panel) + slider ala enseigne3d        │
│  Preview 2D/3D + assembly slider + chat AI (perintah)       │
├──────────────────────┬──────────────────────────────────────┤
│ ① Dialek LitCAD      │ ② Slicer 3D eksternal                 │
│    clean-room engine │    OrcaSlicer CLI (di belakang layar) │
│    teks/DXF/SVG →    │    STL/STEP/3MF → G-code              │
│    G-code ZCCAD      │    profil Iguana (docs/12)            │
│    + INI dua arah    │    tanpa fork, tanpa build C++        │
└──────────────────────┴──────────────────────────────────────┘
        │  server lokal kecil (Node) melayani keduanya:
        │  static app + bridge INI + runner Orca CLI + proxy AI opsional
```

Alasan menolak fork slicer C++ (usulan awal di Untitled-1.pdf):
build Prusa/Orca butuh toolchain MSVC + dependensi berhari-hari,
lisensi AGPL untuk fork yang dimodifikasi, dan memelihara fork =
hutang permanen. ZIGNLAB bisa karena produknya printer. Kita
mendapat 90% nilai yang sama lewat CLI resminya
(`--slice=1 --load-settings`, sudah terbukti di docs/12) dengan
biaya nol build. Core engine ZCCAD **tidak disalin dari binary** —
diimplementasikan ulang (clean-room) dari perilaku teramati +
decompile untuk dokumentasi (docs/01–11), lalu dikunci oleh
golden-file tests. Yang disinkronkan dari ZCCAD hanya **dialek
outputnya**: header/footer, rumus E, urutan fitur, nama kunci INI.

## 2. Stack yang direkomendasikan

| Lapis | Pilihan | Alasan / catatan |
|---|---|---|
| Shell app | **Vite + TypeScript + React** (UI), server lokal Node kecil (`bkk-server`) | Panel ala Orca (tab Prepare/Preview, plate, mode simple/expert) dan chat butuh state UI yang rapi; server lokal sekaligus jadi bridge INI + runner Orca + proxy AI. Evolusi langsung dari `litcad-studio/` yang sekarang (vanilla JS) — core-nya dipindah ke paket TS dulu, UI menyusul. |
| Core dialek | **Paket TS murni** (`@bkk/core`): geometri 2D, toolpath builder, emitter G-code + INI | Sudah berjalan sebagai `js/geometry.js` + `js/gcode.js` (63 test lulus, paritas T.gcode −1,3%). Dipakai browser (worker) **dan** Node (test/CLI batch). Satu sumber kebenaran untuk slider, chat, dan INI sync. |
| Geometri 2D | **ClipperLib 6.4 sekarang** (Boost-1.0, sudah tervendoring & teruji), evaluasi **Clipper2 port TS/WASM** di spike Fase 1 | Offset/union/difference untuk dinding, lips, preside. Jangan kunci sebelum spike bandingkan. |
| Solid part (opsional Fase 4) | **manifold-3d** (Apache-2.0) di Web Worker | Pola enseigne3d: part per huruf (box/lid seperti zip template), exploded/assembly preview, volume → estimasi berat/biaya, split bed >800 mm dengan sambungan. Dialek G-code tidak butuh kernel solid. |
| Font/teks | **opentype.js** (MIT) + font OFL bawaan + import TTF user | Sudah dipakai; glyph → kontur via Clipper nesting. |
| Import | Parser DXF sendiri (teruji: LINE/POLYLINE/bulge/ARC/CIRCLE/ELLIPSE/SPLINE de Boor/INSERT, $INSUNITS) + parser SVG path sendiri; raster→vektor menyusul bila perlu (imagetracerjs, Unlicense) | DXF LitCAD asli perilakunya dipetakan eksperimen E11 (§4). |
| Preview | **Three.js** (r128 sekarang → upgrade ke r16x + addons resmi saat migrasi Vite) | Z-up scene seperti sekarang + view buttons (3D/2D/atas/depan/belakang/section) ala SignFlex3D dan assembly slider ala LetraMaker. |
| Slicer 3D | **OrcaSlicer CLI eksternal** (exe terinstall user) via bkk-server; PrusaSlicer CLI sebagai fallback | Profil Iguana dari docs/12. STEP preview: server mengonversi STEP→STL cache memakai Orca, atau slicer-only job. |
| Chat AI | **(a)** parser perintah deterministik Bahasa Indonesia (offline, default) **(b)** LLM opsional via API key user sendiri lewat proxy server lokal | Aksi chat = panggilan ke store parameter yang sama dengan slider (divalidasi schema+range). Contoh: “buatkan letter sign dari DXF ini, tinggi wall 15 mm, style neon” → import + set preset 15 + style neon + laporan siap-cetak. |
| Export | G-code dialek LitCAD; INI dua arah (bridge, docs/13 §7); Face SVG/DXF (kerf + fit gap ala 3D MakerBench); STL/3MF per part (Fase 4, fflate untuk ZIP) | Output bengkel lengkap seperti paket template yang sudah ada. |
| Packaging | Folder app + server lokal; double-click `.bat`; Tauri (opsional, Fase 5) | Offline penuh, tanpa akun; font OFL tertanam. |

Lisensi: hanya MIT/Apache-2.0/Boost/BSD yang di-link. AGPL/GPL
(Genstrio, Chili3D, CADAM, OpenSCAD-WASM) = referensi baca saja,
tidak masuk bundle. Ini keputusan sadar sejak awal supaya app
aman dipakai internal maupun dibuka ke publik nanti.

## 3. Layout UI target (gabungan referensi)

Seperti OrcaSlicer (yang pemilik sudah kenal dari cetak dinosaurus):
header (proyek, printer Iguana 800, plate), panel kiri bertab
**Sign** (sumber teks/DXF/SVG + slider style ala enseigne3d yang
sederhana) / **3D Print** (file STL/STEP/3MF + profil Orca),
viewport tengah dengan tombol view + **assembly slider**
(memisah muka/dinding/alas seperti LetraMaker), panel kanan
ringkasan (dimensi, lapis, filamen, waktu, LED/power ala
3D MakerBench), bawah: chat AI + status siap-cetak.
Mode simple (default) menyembunyikan parameter expert —
tujuan pemilik: *simple dan easy to use*, itu saja.

## 4. Data ZCCAD: yang sudah dimiliki vs yang masih dibutuhkan

Sudah dimiliki di repo ini (tidak perlu diminta ulang): decompile
423 file + indeks method/INI (230 kunci, semua situs read/write),
rumus E kubik + konstanta, header/footer semua sampel, pasangan
teruji 15 mm (`fix`/`listsamping`) dan 25 mm (`FRAME INFINITY`/
`T.gcode`), `ParaData.dat` terdecode + `Serial.ini`, audit
lapis/seam per lapis, profil Orca terkalibrasi (flow 0.948073),
index 27 zip template, foto display mesin.

Kebutuhan tersisa adalah **golden captures** — sesi dongle
sekali jalan mengerjakan daftar eksperimen berikut. Setiap
eksperimen = tiga file: DXF input + `GcodePara.ini` hasil
(ZCCAD menulisnya saat get path) + G-code output. Ini yang
mematangkan paritas fitur yang sekarang masih aproksimasi
(docs/11, docs/13 §5):

| ID | Eksperimen (di mesin berdongle) | Mengunci apa |
|---|---|---|
| E1 | `dbWidthSide`=2 (oblique) + `dbHeightTop`=3, dan varian `dbHeightLow` | Rumus taper/bevel persis + kapan top/bottom cap muncul |
| E2 | SurroundSide flat ON | Geometri hem datar (pass tambahan di tepi) |
| E3 | SurroundSide sharp ON | Hem tajam (V-slot?) |
| E4 | PanelFill fill ON (+warna) | Pola isi panel di dalam huruf |
| E5 | BottomFill dengan objek *floor* terpilih (tombol floor di UI asli) | Kenapa grid absen di pasangan teruji; pola grid asli |
| E6 | Reverse print (`bPrintDir`=True) | Arah pass & start point |
| E7 | Color zones: 3 zona (tinggi + glueNo beda) | Urutan purge/multi-tool T0/T1/T2 + heater |
| E8 | 3 huruf DXF terpisah posisi acak + Print Order diubah |_start point/seam tiap kontur, urutan cetak, tata letak & margin (`Serial.ini`) |
| E9 | ConnectWord ON | Geometri jembatan antar huruf |
| E10 | `iSideLineSel`=1, 2, 3 + satu file `special_shape/*.dxf` | Mode garis khusus yang belum terpetakan |
| E11 | DXF probe: ARC penuh, SPLINE, INSERT/block, TEXT, LWPOLYLINE bulge | Cakupan import asli (samakan parser kita) |
| E12 | Ekstrem: layerH 0.2/0.5, bead 0.8/2.0, passes 5, suhu 200 | Tetap rumus E kubik? batas aman slider |
| E13 | Glue compensate near/far ≠ 0 pada kurva panjang | Modulasi flow per jarak (atau tidak berpengaruh) |
| M1 | Dump `M503` dari Marlin (Pronterface/Octoprint) | Steps/mm, max feed/accel/jerk → samakan header M201/M203/M204/M205 |
| M2 | Ukur diameter filamen aktual (jangka sorong, 5 sampel) + foto mapping T0/T1/T2 | Koreksi `dbStuffWidth` dari 1.75 nominal |

## 5. Roadmap bertahap (dengan kriteria selesai)

| Fase | Isi | Kriteria keluar | Perkiraan |
|---|---|---|---|
| 0 | Golden corpus: jalankan E1–E13 + M1/M2 dalam satu sesi dongle; simpan ke `samples/golden/` | Semua trio file ada & terindeks | 0,5–1 hari waktu mesin (pemilik) |
| 1 | Port core ke TS (`@bkk/core`), Clipper2 spike, harness diff golden | Header persis, E/mm persis, XY/lapis ±1%, filamen ±2% untuk semua golden; preside/bevel sesuai E1/E8 | 3–5 hari |
| 2 | Studio UI baru (layout §3, assembly slider, view buttons, estimasi LED/biaya, chat aturan v1) | Alur penuh teks/DXF→style→preview→G-code tanpa mouse ke ZCCAD; Chat: “DXF ini wall 15 neon” berhasil | 5–8 hari |
| 3 | Hybrid 3D: bkk-server + runner Orca CLI (slice STL/STEP/3MF, antrean job, preview hasil) | File STEP contoh pemilik ter-slice dari UI; G-code Orca terunduh | 3–4 hari |
| 4 | Part manufacturing: manifold-3d worker, STL/3MF per huruf (box+lid), split bed >800 + sambungan, ZIP ala template pack | Satu kata panjang terpotong per bed dengan sambungan, part tertutup manifold-valid | 4–6 hari |
| 5 | Packaging: bundle offline + `.bat`, dokumentasi ID, mode simple/expert final | Folder hasil-zip jalan di PC bersih tanpa install | 2–3 hari |

MVP yang bisa dipakai harian = Fase 1+2+3 dasar ≈ 2 minggu kerja
paruh-waktu. Fase 4 menyamai paket template LetraMaker yang
sekarang ada di zip pemilik.

## 6. Risiko & mitigasi

- **Preside/bevel belum persis** → E1/E8 menutup; sebelum itu
  deviasi terdokumentasi (docs/13 §5), bukan blocker.
- **Waktu dongle terbatas** → Fase 0 dikerjakan sebagai satu
  checklist sesi; sisanya bisa menyusul per fitur.
- **Clipper2 TS port** belum terkunci upstream → spike dengan
  kriteria keluar jelas (hasil offset identik pada korpus huruf
  O/A/S + counter kecil); fallback tetap ClipperLib.
- **STEP preview mahal** → jalur Orca-convert dulu; kernel OCCT
  WASM hanya bila Fase 4 membutuhkannya (di belakang facade).
- **Kompleksitas UI** → mode simple default ala Orca; parameter
  expert bertab, bukan dibuang.

## 7. Keputusan dari pemilik (2026-12-09) + kit sesi dongle

1. **Cakupan**: internal bengkel **dan** dijual (developer:
   pemilik + Muse). → Stack permisif MIT/Apache/Boost saja
   tetap berlaku (tidak ada komponen AGPL/GPL di bundle),
   sesuai §2 apa adanya.
2. **Dongle SuperDog sudah tercolok** dan LitCAD bisa dibuka
   kapan saja — sesi Fase 0 bisa dimulai segera. Kit-nya sudah
   disiapkan: `samples/golden-capture/probes/*.dxf` (10 file uji
   digenerate `tools/make_golden_probes.py`) +
   `samples/golden-capture/00_CHECKLIST.md` (klik-per-klik
   E1–E13 + M1/M2, protokol trio file DXF+INI+G-code).
   Catatan kontrol: lingkungan kerja Muse tidak punya
   computer-use untuk mengendalikan PC/IDA pemilik dari jauh;
   sesi dijalankan pemilik mengikuti checklist, hasil dianalisis
   per eksperimen di sesi chat yang sama. IDA Free tidak
   dibutuhkan: kode managed sudah terdecompile penuh (docs/01),
   sisa native hanyalah loader Virbox yang tidak disentuh.
3. **Chat AI**: parser aturan offline dulu (Fase 2), LLM
   opsional menyusul bila pemilik menyiapkan API key.

## 8. Hasil sesi Fase 0 (parsial, 2026-12-09 — otomasi UI)

Sesi dijalankan lewat PowerShell UI Automation dari shell Muse
(scripts di `litcad-studio/bridge/automation/`): screenshot,
klik kontrol berdasar nama+rect UIA, ketik via clipboard.
Temuan alur wajib yang sebelumnya tidak diketahui:

- **Import ≠ siap hitung.** Page vectors hanya dibangun dari
  bentuk yang **terseleksi** saat get path (presenter `_1717`:
  gate `selections.Count > 0`). Tanpa seleksi, kalkulasi kosong
  (header+footer 468 byte) untuk DXF apa pun — termasuk CHEST
  yang sama. Ritual terkunci: Import → **drag-select semua
  bentuk** → (atur nilai) → get path.
- `temp.gcode` ditulis ke `Environment.CurrentDirectory` proses;
  launch dari folder S528 agar selalu di sana
  (`killstart.ps1` sudah memakai `-WorkingDirectory` S528).
- Dialog **file output** asli: field file name + tombol save-as +
  OK? (menyalin temp ke path tujuan dan menutup). Kotak abu di
  panel utama bukan field tujuan.
- **E1 bevel (CHEST, oblique=2)**: kontur melebar keluar
  +2,0 mm/sisi di dasar, menyusut linear ke kontur asli di puncak
  (lebar bawah +4,00 mm, atas +0,16 mm pada Z15.3).
  **Panel height=3**: taper selesai di `H−panelH`; di atasnya
  tegak persis kontur asli. Rumus terkunci di
  `GC.slopeOffset` (dengan `bottomH`=dbHeightLow untuk band
  lurus di dasar, analog).
- **E2 surround flat** (height1=0.9): +2 loop per lapis pada
  4 lapis bawah (Z0.3–1.2).
- **E3 surround sharp** (height=3): +1 loop mulai Z0.9,
  menurun mengikuti taper sampai ~Z3.6.
- Trio file tersimpan: `samples/golden-capture/out/E0_*`,
  `E1a_*`, `E1b_*`, `E2_*`, `E3_*` (+INI pasangannya).
- Catatan probe: SPLINE buatan ezdxf dengan knots tidak konsisten
  membuat presenter LitCAD menggambar garis diagonal raksasa +
  exception "Index was out of range" (Continue aman, tanpa
  kerusakan permanen). Probe berikutnya memakai CHEST (format
  Corel SPLINE+HATCH terbukti) atau spline valid dari struktur
  CHEST; LWPOLYLINE/POLYLINE belum terbukti bisa dihitung
  (belum terisolasi dari seleksi — uji ulang dengan seleksi).

### Lanjutan sesi (E8–E13, masih 2026-12-09)

- **Delete kanvas tidak bisa diandalkan** (tombol Delete tidak
  menghapus bentuk terpilih di sesi ini) — strategi per eksperimen:
  **restart aplikasi** (`launch.ps1`, cwd folder S528) untuk kanvas
  bersih. Parameter bertahan antar-restart lewat `GcodePara.ini`.
- **E8 multi & print order** (`multi_spline.dxf`): default
  urutan layer-1 = belah-ketupat → T → rect (urutan shapes
  terbalik dari file). Mode **Print Order** (toolbar) menomori
  bentuk 0/1/2 sesuai urutan klik per bentuk; setelah mode
  dimatikan + seleksi ulang, urutan cetak mengikuti nomor itu
  (rect → T → belah-ketupat pada E8b). Trio: `E8a_multi_default`,
  `E8b_multi_order`.
- **E9 connect letter**: tab Connect Letter punya checkbox
  **effective**, type (lingkaran terpilih / segitiga / lingkaran
  kosong / belah-ketupat), width 10, height 10, bottom width 5,
  support offset 2.5, sort row 0 (INI `[connectWord] bUsed`).
  Pada probe dua kotak gap 12 mm (`connect_spline`) **dan** gap
  8 mm (`connect8_spline`), effective ON vs OFF menghasilkan
  geometri ekstrusi **identik** (raster 0,5 mm sama persis,
  total E sama), hanya segmentasi path menjadi jauh lebih rapat
  (G1 ±2,18×) dan titik awal tiap lapis berpindah ke bentuk
  kedua. Tidak ada pilar penghubung yang tercetak pada default
  ini — semantik connect selain itu belum terisolasi.
  Trio: `E9a_connect_off`/`E9_connect`, `E9c_connect8_off/on`.
- **E10 letter type** (`t_letter_spline`): dropdown hanya tiga
  opsi — **line** (`iSideLineSel=0`), **incline** (=1),
  **curve** (=2). Memilih **incline** mengisi otomatis
  oblique width 5, panel height 2, bottom height 10 (thumbnail
  profil miring); memilih **line** me-reset ketiganya ke 0;
  **curve** tidak mengisi apa pun (field tetap). E10_line
  (7.780 m) dan E10_incline (8.010 m) berhasil; **curve dengan
  oblique5/panel2/bottom10 membuat kalkulasi tidak selesai**
  (>10 menit, temp.gcode 0 byte, retry get path juga mati;
  dialog "calculate route is not finished." muncul bila
  file output diklik saat kalkulasi berjalan) — bukti INI di
  `E10_curve_attempt.ini` (`iSideLineSel=2`).
- **E12 ekstrem** (`rect_spline`): `E12a_layer02` (layer 0.2),
  `E12b_bead08` (wall 0.8 + line count 2 + line offset 0.7),
  `E12c_layer05` (layer 0.5) — ketiganya valid.
- **E13 glue compensation**: field-nya ada di panel
  **mechanical parameter** dalam dialog file output (tombol
  cyan “mathine parameter”): `E# near shortage`, `E# far
  shortage`, `E# boundary` untuk E1/E2/E3 (default 0.1/0.1/30).
  Tombol **save/read parameter** membuka dialog file `.ini`
  parameter (judul Tionghoa), terpisah dari `GcodePara.ini` —
  tetapi edit field bersifat live: pada get path berikutnya
  INI `[gluePara]` tertulis `dbCompensateNear[i]`,
  `dbCompensateFar[i]`, `dbCompensateDis[i]`.
  Semantik (decompile `OutKF.cs:2802,3052,3190,3415` + diff
  golden E13a/E13b): di awal tiap loop diekstrusi, E maju
  sebesar `Near[tool] + Far[tool] × floor(jarakTravelKeStart /
  Dis[tool])` — pada rect tunggal jarak antar-start ≈ 0
  sehingga delta bersih = ΔNear (+0.2/loop saat 0.1→0.3),
  XY dan panjang ekstrusi tidak berubah.
  Trio: `E13a_base`, `E13_gluecomp`.

### Implementasi engine lanjutan (sesi berikutnya)

- **Wiring selesai di `litcad-studio/js/gcode.js`**: surround
  flat/sharp, grid fill (crosshatch `dbDistance2`, gate
  `z <= dbHeight`), floor hatch miring bergantian per lapis
  (spacing `bottDistance` default 10 dari Serial.ini
  `TCBJDisDB`, sudut `bottAngle` 45°), color zones di
  `emitGcode` (ritual switch persis golden E7; zona pertama
  tidak di-switch — quirk T2 awal dipertahankan; reverse
  membalik array zona seperti `sortPrint3D`), glue-comp di
  awal tiap loop non-preside (prime pertama = site1 sesudah
  preside). Panel fill sengaja tanpa geometri (golden E4a
  memang no-op tanpa alur panel-selection).
- **Parity INI**: `sectionsFromParams` ditulis ulang persis
  template golden `E13a_base.ini` — tes membuktikan semua
  section/key/urutan/nilai identik (kecuali `strCurFilePath`).
  `paramsFromINI` kini membaca surround, bott/grid, panel,
  connect, glue-comp arrays, color zones, `iSideLineSel`.
- **Tes: 81/81 hijau** (surround gates, wiring buildLoops,
  switch zona T1→T2, 58 lompatan glue-comp pada rect,
  parity INI vs golden).
- **Validasi vs golden**: E13 di rect asli — engine 57
  lompatan prime vs golden 58 (golden mem-prime satu loop
  preventCurl pre-side meski `bCurlUsedOut=False`; engine
  mengikat loop curl ke `curl.on`). E2/E3 di CHEST:
  tambahan relatif surround cocok (flat ≈ 2× perimeter
  wall per lapis), tetapi panjang absolut kontur engine
  +46% dari golden — keterbatasan lama parser DXF kita
  pada CHEST (5 SPLINE + 5 HATCH dirantai jadi satu ring;
  presenter LitCAD memisahkan kontur bersarang). Perbaikan
  nesting DXF = pekerjaan terpisah.
- **E10 curve terpecahkan penyebabnya**: mode curve
  (`iSideLineSel=2`, `getSpecialShape` di OutKF.cs) memuat file
  profil **`special_shape\<sCurFileName>`** dari folder aplikasi
  — nama mengikuti nama file DXF terakhir di presenter
  (di sesi ini `CHEST.dxf` yang basi). Tanpa file itu muncul
  dialog “…\special_shape\<nama> is not exist.” dan kalkulasi
  berhenti (temp.gcode 0 byte) — itulah “hang” curve sebelumnya,
  bukan bug hitung. Folder `special_shape/` berisi 15 profil
  preset `异形边1..15.dxf` (SPLINE 32 titik kontrol) + JPG
  pratinjau. Semantik: profil di-resample per lapis
  (`get_data_bezier_line`: sumbu-Y profil diskalakan ke
  `dbHeightShell`, X profil = offset sisi per lapis;
  `updateCoor` mengambilnya untuk `iSideLineSel==2`, grup
  terbalik `[2]` untuk reverse). Golden curve penuh belum
  tertangkap (seleksi hilang → body kosong 583 byte pada satu
  percobaan; percobaan lain kalah rebutan fokus jendela saat
  PC dipakai aktif). Cara manual: salin satu preset profil ke
  `special_shape\<nama DXF hurufmu>.dxf` lalu get path — salinan
  preset-1 ada di `probes/curve_profile_preset1.dxf`, bukti INI
  `out/E10_curve_attempt2.ini`. Engine BKK nanti perlu input
  profil curve setara (fitur fase UI); untuk sekarang
  `slopeOffset` menangani reverse-mirror dari `updateCoor`
  (top/low ditukar) — dites.
- **E10 curve tertangkap** (setelah profil preset-1 disalin ke
  `special_shape\CHEST.dxf`): `E10_curve.gcode/.ini`. Offset
  per lapis = 3 gundukan segitiga (puncak 1,091 @Z3.6,
  1,104 @Z6.6, 1,016 @Z9.3) persis dari stasiun profil.
  Engine kini mengimplementasikan resampling yang sama
  (`curveOffsets`: dedupe `deleteSamePoint`, hitung duplikat
  asli, segmen per sambungan, alokasi sampel per ΔY,
  Bernstein per segmen, grup normal `[3]`/reverse `[2]`) —
  cocok golden ≤0,001 mm pada semua lapis terukur (tes).
  Parser DXF kini juga mengekspor titik kontrol SPLINE mentah
  (`splines[].ctrl`) untuk input profil. Folder
  `special_shape\` aplikasi dikembalikan bersih sesudahnya.
- **E11 probe entitas**: kelima probe gagal di kanvas
  presenter (kanvas kosong semua, termasuk sesudah Page
  Center): `arc_c` (ARC+LINE), `spline_s` (ezdxf SPLINE),
  `bulge_probe` (LWPOLYLINE), `circle_probe` (CIRCLE),
  `insert_probe` (INSERT), `text_probe` (TEXT+LWPOLYLINE).
  Screenshot bukti: `out/E11_*.png`. Kesimpulan konsisten
  dengan temuan lama: import kanvas presenter hanya menerima
  kontur tertutup gaya Corel (SPLINE+HATCH); jalur
  `GetVectorDXF` OutKF adalah jalur terpisah (dipakai profil
  curve). Engine BKK kita tetap menerima semua entitas itu
  lewat parser sendiri — divergensi disengaja, dicatat.
- **M1 parsial** (`out/M1_machine_screens.txt`): transkripsi 10
  layar MKS TFT Iguana 3D 21 dari Taesin. Konfirmasi kunci:
  firmware **Marlin @ baud 250000** (kartesian, bukan delta),
  **2 nozzle** maks 270 °C, **heatbed tidak aktif** (150 °C
  hanya batas config), pause X/Y −1 & Z +5 relatif, modul
  **PWC auto-shutdown** sesudah cetak (tanpa UPS), error range
  Z 0,2. Halaman produk taesin.id: tabel spek berupa gambar
  (tidak terbaca teks); deskripsi menguatkan konteks
  one-stop workshop (filamen opaque/non-opaque, platform glue,
  UV curing). Profil Orca kita sudah konsisten (800×800 dari
  Serial.ini, bed M140 S0, 220 °C, fan 255, nozzle 1,2).
  **Belum**: dump M503 asli (steps/feedrate/accel), foto ulang
  layar Buttons config (buram) + nilai Classic mode, dan M2
  (5 angka caliper filamen).
- **Resolusi M1/M2 (keputusan pemilik, 2026-12-09)**: dinyatakan
  selesai lewat parameter G-code — asal dialek output sama
  dengan bawaan vendor, G-code berjalan dan mencetak; M503/
  caliper bukan syarat. Bedah file tes pertama vendor
  (TES IM, 5, arr, dst. — JSON + preview + PDF di
  `samples/golden-capture/bedah-20261106/`) menguatkan
  konsistensi: E/mm 0,1343 normal, pangkon +0,6/1,2/1,8 mm,
  zona warna T2→T1→T2 dengan ritual 85+5. Dua temuan bedah
  dicatat untuk BKK: (1) file “E rusak” (E/mm 1,3e-7) karena
  salah isi diameter filamen 175 / lebar jalur 0,012 di
  ZCCAD — formula engine kita mereproduksi perilaku yang
  sama bila user salah isi; (2) cetak multi-objek
  satu-per-satu di LitCAD **tanpa G92 E0 antar-objek**
  membuat prime “E8” berubah jadi tarik-balik raksasa
  168–697 mm — bug yang **tidak** kita tiru (engine kita
  lapis-per-lapis dengan E absolut kontinu).
- **`geos_c.dll`** (dari teknisi, untuk preview 3D): itu
  library GEOS yang dibutuhkan build lama **3D Preview
  Software** (repackaged Cura 4.10, lihat docs/03). Tanpa
  berkas itu preview vendor tidak terbuka — bukan masalah
  lisensi/dongle. BKK menggantinya dengan preview Three.js
  web sendiri, jadi DLL ini tidak dibutuhkan dan tidak
  disalin ke repo (biner pihak ketiga).
