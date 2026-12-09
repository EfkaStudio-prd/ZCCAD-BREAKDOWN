# orca-profiles/

Profile OrcaSlicer (stock 2.5.0-dev, tanpa fork) yang menerjemahkan
setting LitCAD/ZCCAD **teruji** (`samples/template-gcode/`) supaya file
3D (STL/3MF/STEP) bisa di-slice untuk mesin Iguana 800 dengan perilaku
yang sama seperti G-code LitCAD. Detail lengkap + bukti verifikasi:
[`../docs/12-orca-litcad-profiles.md`](../docs/12-orca-litcad-profiles.md).

**Status: sudah terinstall** di
`C:\Users\Pongo\AppData\Roaming\OrcaSlicer\user\default\`.
Restart OrcaSlicer agar preset baru terbaca. File di folder ini adalah
salinan persis yang terinstall (plus `original/` = backup sebelum diganti).

## Isi

| File | Fungsi |
|---|---|
| `machine/Iguana 800 - 1.2 Nozzle.json` | Bed 800×800×65, nozzle 1.2×3. Start/end G-code: **220 °C**, retract/prime 85 mm @F1200/F1500 (persis header/footer LitCAD teruji). |
| `filament/Iguana PLA @Iguana.json` | **220/220 °C**, flow ratio **0.948073** (E/mm = 0,134286 persis LitCAD), batas volumetrik 20 mm³/s, tanpa retract antar-loop, density 1.24. |
| `process/0.30mm Channel Letter @Iguana.json` | **25 mm / 3 dinding**, layer 0,3, line 1,2, tanpa top/bottom/infill, skirt 2@15 mm (≈ preside), brim luar 3 mm (≈ preventCurl), travel 300 mm/s. Default print profile mesin. |
| `process/0.30mm Channel Letter 15mm 1-Wall @Iguana.json` | **15 mm / 1 dinding** (dari `fix.ini`/`listsamping.ini` teruji), travel 200 mm/s. Selain itu sama dengan profil 25 mm. |
| `original/*.json` | Backup profile sebelum diubah (machine 230 °C, filament 230 °C, channel letter lama). `0.40mm General 3D @Iguana.json` sengaja **tidak diubah**. |

## Cara pakai

1. Restart OrcaSlicer.
2. Pilih printer **Iguana 800 - 1.2 Nozzle**, filament **Iguana PLA
   @Iguana** (penting — Generic PLA flow/cap-nya salah untuk mesin ini),
   process **0.30mm Channel Letter…** sesuai tinggi huruf:
   25 mm → `@Iguana` (3 dinding), 15 mm → `15mm 1-Wall`.
3. Import file 3D huruf (STL/3MF/STEP) → Slice. Hasilnya shell huruf
   terbuka seperti LitCAD: tanpa tutup atas, tanpa alas, tanpa infill —
   muka akrilik dipasang terpisah.
4. Sisakan jarak ≥20 mm dari tepi bed (frame skirt 15 mm + brim),
   atau kecilkan `skirt_distance` di Process settings.
5. Untuk benda solid umum: **0.40mm General 3D @Iguana** + filament
   Iguana PLA (bukan Generic PLA — cap volumetriknya 2 mm³/s membuat
   cetakan merangkak ~6 mm/s).

## Deviasi yang disengaja (terukur, lihat docs/12)

- Dinding 25 mm: Orca 3×1,2 = **3,6 mm** vs LitCAD 3 pass @0,9 = **3,0 mm**
  (+0,6 mm, lebih kuat; jumlah filament per lapis sama). Mau nominal
  3,0 mm? Set `inner_wall_line_width = 0.9`.
- Tinggi akhir −0,3 mm (Orca membulatkan layer ke bawah; LitCAD ke atas).
  Tambah 0,3 mm pada tinggi model bila harus persis sama.
- Pangkon/footstep (`footStep`) **tidak ada padanannya di Orca** — modelkan
  ledge-nya ke dalam STL pada Z yang tercantum di docs/12, atau terima
  shell polos.
- Skirt tercetak F3000 (LitCAD preside F1260) — frame buangan, tak pengaruh.

## Verifikasi

Headless CLI slice (T prism 25 mm & box 15 mm) vs G-code LitCAD teruji:
E/mm 0,134286 identik, feed F3000/F1260/F18000 identik, 220 °C,
tanpa retract antar-loop. Script: `tools/verify_orca_gcode.py`.
