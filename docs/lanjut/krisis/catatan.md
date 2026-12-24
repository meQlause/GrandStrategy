# Krisis merata sampai 2500: catatan lanjutan

Status: BELUM selesai. Kode di cabang ini setengah jadi dan data krisis belum diatur ulang. Folder `docs/lanjut/krisis/` dibuang sebelum masuk `main`.

## Tujuan

Krisis tetap terjadi sampai 2500 karena keadaan tiap negara, dengan masa tenang dan masa buruk yang berbeda antarnegara, bukan karena jadwal. Tidak ada mekanik baru dan tidak ada yang dikurangi.

## Terukur di `main` fde9a05

Tiga dunia (benih 1, 2, 3), 192 negara, tanpa pemain. Berhenti di 2215, 2198, dan 2208, belum sampai 2500. Rinciannya di `hitungan-main-fde9a05.csv`, yang memuat tahun yang utuh saja. "Krisis" di sini semua 19 kejadian di `events.json`, termasuk `terobosan_riset`.

| Masa (benih 1) | Kejadian per tahun |
|---|---|
| 2000 | 857 |
| 2001, 2002 | 146, 77 |
| 2003 sampai 2019 | 10 sampai 27 |
| 2020 | 224 |
| 2040, 2060, 2081, 2101, 2122 | 477, 279, 361, 255, 267 |
| Tahun sepi di antara gelombang | sering di bawah 25 |

Jadi krisis bukan hilang setelah 2009. Krisis sepi sampai 2019, lalu datang bergelombang tiap 10 atau 20 tahun hampir di semua negara sekaligus. Tiap negara mendapat hampir sama banyak: 0,3 sampai 0,5 kejadian per tahun setelah 2025. Gelombangnya melebar pelan, tetapi masih ada pada 2204.

## Penyebab yang terbukti

1. **Buku keuangan tahun pertama kosong.** `FinanceModel.Read` memberi laporan tahun lalu, dan pada 2000 isinya nol. `StockLevel.Share` membaca output nol sebagai cadangan habis, jadi hampir semua negara dianggap kekurangan pangan, energi, amunisi, dan kapasitas kesehatan. Negara yang baru lahir juga membaca buku kosong (dari kode, belum diukur).
2. **Jeda 520 sampai 2080 minggu (10 sampai 40 tahun).** Setelah ledakan di 2000 semua negara masuk masa jeda bersamaan, lalu keluar bersamaan. Itu asal tahun sepi dan gelombangnya.
3. **Syarat yang selalu dipenuhi hampir semua negara:** `hubungan_terburuk` di bawah 0,1 (nilai tengahnya sekitar -0,19), `suhu_global` di atas 1,2, dan `muka_laut` di atas 0,12. Kejadiannya lalu hanya ditentukan jeda.
4. **Syarat yang hampir tidak pernah dipenuhi:** `stabilitas` di bawah 0,3 (nilai tengah 0,52 sampai 0,78), `kepuasan_terendah` di bawah 0,25 (nilai tengah 0,49 sampai 0,58), `inflasi` di atas 0,08 (hampir nol). Protes, mogok, dan lonjakan inflasi praktis tidak pernah muncul.

## Dugaan, belum diuji

- Cadangan dibagi output uang, bukan kebutuhan. Bila harga atau output bergeser, ambangnya ikut bergeser. Kapasitas kesehatan sepuluh persen terbawah turun dari 0,29 (2025) ke 0,21 (2200).
- Perbaikan umur penduduk dan utang di cabang `lanjut/ekonomi` akan menggeser angka utang, kesehatan, dan pangan. Atur ambang di atasnya, bukan di atas `main` saja.

## Yang sudah ditulis di kode

- `EventCondition` menerima batas terparah (`worst`, opsional di `when`). `Severity` naik dari 0 di ambang ke 1 di `worst`. Tanpa `worst` nilainya 1, sama seperti sebelumnya.
- `EventTrigger.Chance` = bobot dikali keparahan semua syarat, dipakai `EventEngine.CanSpawn`. Ini sesuai 12-procedural-future 3.2a: bobot naik turun mengikuti kondisi.
- `StockLevel.Share` memberi 1 bila output belum ada, jadi buku kosong tidak lagi dibaca sebagai kekurangan.
- Bacaan baru `tekanan_panas` per negara dari penurunan panen menurut lintang (`ClimateImpact.HeatStress`). Belum didaftarkan di `metrics` dan belum dipakai data.

`events.json` BELUM diubah, jadi belum ada syarat yang memakai `worst`. Dengan kode ini saja, benih 1 memberi 181, 279, 103, dan 37 kejadian di 2000 sampai 2003: ledakannya hanya bergeser ke 2001. Data tetap harus diatur ulang.

## Rancangan data (USULAN, belum dicoba)

- Jeda pendek (kira-kira 2 sampai 6 tahun) dan bobot mingguan kecil, supaya tunggunya acak dan tidak serempak.
- `worst` di semua syarat yang berangsur: utang, cadangan, hubungan, stabilitas, kepuasan, muka laut, pangsa pesisir, otomasi.
- Gelombang panas memakai `tekanan_panas`, bukan `suhu_global`.
- Ambang protes, mogok, dan inflasi digeser ke nilai yang memang dicapai negara yang sedang buruk.
- Laju sasaran: rata-rata satu krisis per 3 sampai 5 tahun untuk satu negara, lebih jarang bila tenang, paling banyak satu atau dua per tahun bila buruk. Alasannya: permainan realtime berhenti di tiap krisis negara pemain.
- Berkas yang sama persis ada di `data/proto3`, `data/world2000`, dan `data/world2000_subset`. `proto3` sumbernya, dan konverter menyalinnya.

## Pemeriksaan

Sudah: kode terbangun tanpa analyzer, dan jalan 4 tahun di 192 negara. Belum: tes proyek, tes baru, linter, CSharpier, Unity, ponsel, simpan dan muat, kecepatan, perbandingan output, utang, stabilitas, keruntuhan, dan perang.

## Alat

`alat/` perlu .NET SDK 8. Jalankan dari luar repo supaya `global.json` tidak menolak versinya. Hasil masuk ke `~/work`.

1. `mkdir -p ~/work/lab ~/work/runs`, lalu salin isi `alat/` ke `~/work/lab`.
2. `bash ~/work/lab/sync.sh <repo> uji`, lalu `bash ~/work/lab/build.sh uji`.
3. `bash ~/work/lab/run.sh uji ~/work/src/uji/data/world2000 uji 500 1 2 3`. Kira-kira 2 sampai 3 detik per tahun per dunia bila tiga dunia berjalan bersamaan di 4 inti.
4. `python3 ~/work/lab/an.py 2000,2001,2003,2025,2050,2100 uji_1` menghitung kejadian per tahun, `med.py uji_1 25` nilai bacaan sepanjang waktu, `met.py uji_1 2025,2100` sebarannya antarnegara.
