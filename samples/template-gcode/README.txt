KITAKITAFIX  /  BEDAH + PARAMETER ZCCAD  /  24-11-2026

Mulai dari 02_PANDUAN/Bedah_Kitakitafix_ZCCAD.pdf. Halaman 3 adalah isian menu. Halaman 4 adalah langkah ekspor dan checkpoint.

01_PRESET/KITAKITAFIX_RE.ini : load pada salinan proyek. Pilih DXF dua baris Kita Kita secara terpisah. Tidak memuat logo/Advertising. Preset tidak mengubah G-code unggahan. Tidak ada G-code mesin baru di ZIP.
00_PREVIEW/01 : preview keseluruhan. Warna mengidentifikasi fitur, bukan warna spool.
00_PREVIEW/02 : tampak atas, peta bed, seam dan urutan 10 dinding per lapis. Titik purge simbolis.
00_PREVIEW/03 : kedua ring a di lapis pertama. Garis merah = ukuran celah; bukan jalur ekstrusi.
00_PREVIEW/04 : penampang nominal dan posisi lapis. Akrilik 2 mm ilustrasi pasang; tidak dicetak.
00_PREVIEW/05 : potongan 3D huruf a untuk melihat pangkon atas/bawah; dinding disayat hanya pada gambar.
03_DATA/51_layers.csv : 51 Z deposisi dengan jumlah loop per fitur; nomor baris adalah 1-based, rentang ekstrusi XY termasuk Around untuk lapis pertama.
03_DATA/seam_wall.csv : titik XY awal dinding dan arah, posisi tetap di semua lapis.
03_DATA/audit.json : batas, metadata, sidik jari, metode estimasi, sifat pengujian. CSV/JSON dan INI memakai titik desimal.

STATUS: REKONSTRUKSI UNTUK UJI, belum round-trip ZCCAD atau uji fisik. Bed dan bead nominal. Puncak sumber Z15,30; tinggi UI awal 15,00 dan Pos 2,00/12,50 perlu dikonfirmasi lewat ekspor. Cek pangkon ada hanya di Z2,40 dan 12,90 masing-masing 30 loop, lalu puncak 51 lapis. Cek gerakan T0/T1 saat startup serta adhesi dua ring sebelum produksi.

Sumber: Kitakitafix.gcode  SHA-256: ed44c134bd73c2adc64187a493a5bafe687719db5f1cda1c230397db4beb91dd
