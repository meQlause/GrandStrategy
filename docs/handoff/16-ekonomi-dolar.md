# Ekonomi dolar: isi cabang dan sisa pekerjaan

Tujuan: menyelesaikan pemasangan dolar nyata dan ekonomi baru (D-161).
Status 24 Des 2026: simulasi, data, dan konverter sudah digabung dengan `main` 171c0d2 di cabang `ekonomi-dolar`, dibangun tanpa galat, dan diuji lewat konsol (bagian 8). **Belum dijalankan:** tes proyek, linter, Unity.

## 1. Sisa pekerjaan

1. Jalankan build, semua tes, dan `tools/lint/lint.ps1`, lalu perbaiki yang gagal. Analyzer proyek belum pernah melihat kode ini.
2. Tambah tes di bagian 9.
3. `tools/sync/sync_sim_dlls.ps1`. `dollars.json` dan `growth.json` ikut otomatis.
4. Kerjakan tampilan dolar di Unity (bagian 6 dan 7).
5. Commit lokal, tunjukkan gambarnya ke Ardial, baru push ke `main` setelah Ardial setuju.

Yang disesuaikan saat digabung dengan UI:

- `Simulation.Dollars` ada di `SimulationReads.cs`. `Explain` lewat `HudDesk`, jadi topik `output` dan `defisit` keluar dalam dolar.
- `ChartSample.Flows` merekam output, pendapatan, belanja, defisit, ekspor, impor, belanja per bidang, dan neraca barang **sudah dalam dolar**, dengan faktor tahun itu. Harga barang tetap angka lama.
- Tuas `pajak_korporasi` dari Bagian 3 dulu hanya ada di `data/world2000/actors.json`. Sekarang juga ada di `economy_tuning.json`, supaya tidak hilang saat konverter dijalankan.
- Mengubah angka: sunting `tools/world2000/*_tuning.json`, lalu `python tools/world2000/convert_world2000.py` dari akar repo. Hasilnya sudah dicek sama dengan data di cabang ini.

## 2. Apa yang berubah dan kenapa

| Masalah lama | Sekarang |
|---|---|
| Kapasitas awal Tiongkok dan India di atas AS | Kapasitas dari penduduk usia kerja, lalu nilai dolarnya dari PDB asli. AS nomor satu di tahun 2000. |
| Tidak ada produktivitas, output dunia nyaris datar | Tiap provinsi punya tingkat produktivitas yang tumbuh tiap tahun (bagian 3) |
| Energi Tiongkok habis di 2002 | Produksi pangan, energi, dan mineral mengikuti stok dan pesanan |
| Dagang di bawah 1% output | Dagang dua arah dengan sampai 12 mitra menurut ukuran dan jarak. 24 negara pengekspor bahan bakar menjual energi. Bea masuk jadi pendapatan negara. Sanksi, larangan, blokade, dan tarif menguranginya. |
| Defisit tahun pertama 8 sampai 9% output dunia | Sekitar 2,6%. Belanja negara sekarang membeli barang, jadi ikut menggerakkan permintaan. |
| Utang tidak mengikuti pertumbuhan | Utang dan cadangan tetap dalam dolar |
| Skor ekonomi memakai satuan game | Memakai dolar |
| Biaya rawat alat militer menghabiskan dana negara saat perang panjang | Biaya rawat jadi seperempat. Tenaga kerja militer didahulukan dari pabrik biasa. |
| AI menggandakan output pada 2003 sampai 2010 | Ambang riset digeser: 60, 1.400, 5.500 |

Semua lewat data. Tanpa berkas dan bagian JSON baru, perilakunya sama persis dengan sebelumnya, jadi `proto3` tidak berubah.

## 3. Pertumbuhan

```
laju per tahun = 1,4% (negara terdepan)
               + 0,6% × ln(pendapatan terdepan ÷ pendapatan sendiri)
               + momentum (tren asli 1995 sampai 2005, memudar dalam sekitar 30 tahun)
               + kebijakan (selisih dari kebiasaan awal negara itu)
               − 2% saat perang, − 1% saat krisis utang
dibatasi −6% sampai +10%
```

Kebijakan dihitung dari pendidikan, infrastruktur, modal, stabilitas, kebersihan pemerintah, dagang, dan riset. Pemain bisa melihatnya di Kenapa dengan topik baru `pertumbuhan`. Jumlah penyusunnya sama dengan angkanya. Tambahkan pintu masuknya di UI, paling pas di layar Ekonomi.

Uji Indonesia 15 tahun di peta 16 negara: anggaran pro pertumbuhan sampai 4,9% per tahun dan PDB 2015 $322 miliar, dimainkan AI 4,1% dan $279 miliar, diabaikan 3,1% dan $272 miliar.

**Tempat menyetel:** `tools/world2000/growth_tuning.json` dan `economy_tuning.json`. Ubah di sana lalu jalankan konverter, jangan sunting `data/world2000` langsung.

## 4. Mana yang uang, mana yang bukan

**Uang, tampil dalam dolar:**

| Nilai | Letak | Jenis |
|---|---|---|
| Output, pendapatan, belanja per bidang, bunga, birokrasi, beban penuaan, defisit, tunggakan, utang yang dihapus | `FinanceReading` | aliran per tahun |
| Utang, utang bersih, dana negara | `FinanceReading` | posisi |
| Kas (`uang`) dan tabungan | stok `uang`, `tabungan` | posisi |
| Impor, ekspor, neraca, bea masuk | `TradeReading`, `StockView` (sudah berupa nilai, bukan jumlah barang) | aliran per tahun |
| Bantuan 80, dukungan perang 30 | `war.json` `aid.money`, `proxy.money` | sekali bayar |
| Curi teknologi 30, sabotase 40, propaganda 20 | `diplomacy.json` `moneyCost` | sekali bayar |
| Pilihan event (−120 sampai +30) | `events.json`, `stock.uang` | sekali bayar |
| Integrasi wilayah 40 per provinsi per tahun, kebijakan keras 36 | `war.json`, `province-focus.json` | per tahun |
| Penyusun angka di Kenapa untuk topik `output` dan `defisit` | `CauseReport` | aliran per tahun |

`uang` bukan kas pemerintah. Isinya dana usaha dan tabungan yang beredar, dan dari situ impor, riset, bantuan, serta operasi intelijen dibayar. Kas pemerintah yang sebenarnya adalah `Fund` dan `Reserve`. Beri nama "Dana tersedia", bukan "Kas negara".

**Bukan uang, jangan diberi tanda dolar:** modal politik, modal (kapasitas usaha), stok barang, pasukan dan alat, reputasi, kesehatan, pendidikan, infrastruktur, suku bunga, kepercayaan, rasio utang/output, iuran organisasi (persen output), tingkat tuas anggaran (persen output).

**Harga barang dunia:** tampilkan sebagai indeks, tahun 2000 = 100 (`harga / harga dasar × 100`). Satuan barangnya tidak punya padanan nyata seperti barel atau ton.

## 5. Aturan konversi

```
dolar = satuan × faktor negara ÷ deflator negara
```

- **Dolar tetap tahun 2000.** Faktor dihitung dari PDB asli dan produktivitas provinsi yang dimiliki, jadi ikut naik saat negara makin produktif dan ikut benar saat wilayah berpindah. Semua 192 negara tepat di PDB asli saat permainan dibuka.
- Pakai `Simulation.Dollars`: `Now(id, nilai)` untuk stok, biaya, dan data bulanan. `Year(snapshot, nilai)` untuk data tahunan. `Yearly(id)` untuk output setahun, juga sebelum tutup buku pertama.
- Transaksi antarnegara memakai faktor pembayar, supaya satu kejadian punya satu angka.
- Persentase diambil dari simulasi, jangan dihitung ulang dari angka dolar.
- Riwayat untuk grafik direkam dalam dolar saat tahun itu ditutup, jangan dikonversi belakangan.
- HUD `output` dan `anggaran`, serta Kenapa `output` dan `defisit`, keluar dari simulasi sudah dalam dolar.
- Korea Utara dan Vatikan tidak punya PDB Bank Dunia, jadi angkanya perkiraan. Taiwan dari IMF.

Contoh Januari 2000 (seed 1):

| Negara | Output | Biaya 30 satuan | Bantuan 80 satuan |
|---|---|---|---|
| AS | $10,2 triliun | $3,26 miliar | $8,69 miliar |
| Jepang | $5,04 triliun | $3,5 miliar | $9,33 miliar |
| Tiongkok | $1,22 triliun | $97,9 juta | $261 juta |
| India | $468 miliar | $51 juta | $136 juta |
| Indonesia | $165 miliar | $73,8 juta | $197 juta |
| Malaysia | $93,8 miliar | $403 juta | $1,07 miliar |
| Singapura | $96,1 miliar | $1,94 miliar | $5,19 miliar |

## 6. Format angka

| Tempat | Bentuk | Contoh |
|---|---|---|
| Bilah atas, tabel rapat, grafik | singkat: `rb`, `jt`, `M`, `T` | `$165 M`, `$10,3 T`, `−$6,65 M` |
| Jendela, Kenapa, event, biaya, berita | lengkap: `ribu`, `juta`, `miliar`, `triliun` | `$165 miliar`, `$450 juta` |
| Perubahan | tanda di depan | `+$3,1 M`, `−$450 jt` |

- Tiga angka penting: 100 ke atas tanpa desimal, 10 sampai 99 satu desimal, di bawah 10 dua desimal. Koma untuk desimal, titik untuk ribuan (`id-ID`). Pembulatan ke 1.000 naik satuan (`$999,7 jt` jadi `$1 M`).
- Minus memakai `−` (U+2212) dan ditaruh sebelum `$`. Nol ditulis `$0`.
- Satu keterangan saja di layar Ekonomi dan di keterangan tekan-lama: "Dolar AS harga tahun 2000". Tidak perlu diulang di tiap angka.
- Nilai per tahun ditulis "/tahun" bila bisa tertukar dengan posisi, misalnya defisit di sebelah utang.
- Akhiran diambil dari `ui_hud.json`. Tambahkan `dollarSuffixes` (singkat, sama dengan `compactSuffixes`) dan `dollarNames` (`["", " ribu", " juta", " miliar", " triliun"]`).

## 7. Unity

| Berkas (`unity/Assets/Scripts/UI/`) | Yang diubah |
|---|---|
| `Resources/UI/ui_hud.json` | `format` untuk `output` dan `anggaran` jadi `dollar`; label "Anggaran" jadi "Saldo anggaran"; tambah kedua daftar akhiran |
| `Hud/HudNumbers.cs` | Kasus `dollar` di `Value` dan `Delta`, memanggil `DollarFormat`. Kalau `Dollars.IsActive` salah, pakai `Compact`. |
| `Hud/HudIndicatorChip.cs`, `Hud/KenapaWindow.cs` | Ikut lewat format indikator. Cek lebar teks `−$10,9 M`. |
| `Charts/ChartFormat.cs` | Tambah `ChartUnit.Dollar` di `Value`, `Signed`, dan `Magnitude` |
| `Charts/EconomyCharts.cs` | Satuan jadi `Dollar`. **Angka dari `FinanceNow` masih satuan lama: kalikan dengan `Dollars.Now(id, 1.0)`**, karena seri grafiknya sudah dolar. |
| `Charts/NationTable.cs`, `NationCells.cs`, `CompareWindow.cs`, `WorldCharts.cs`, `ChartData.cs`, `Levers/CountryWindow.cs`, `Hud/KenapaContent.cs` | Kolom dan batang output, pendapatan, belanja, ekspor, impor memakai `ChartUnit.Dollar`. Urutan negara ikut dolar tanpa diubah. |
| Grafik harga di `Charts/EconomyCharts.cs` | Indeks, tahun 2000 = 100 |
| `Overlays/StatsSheet.cs` | Output dan Utang lewat `Dollars.Year(snapshot, nilai)` |
| `MapModeColors.cs` | Mode Ekonomi: `Dollars.Year` per orang. Penduduk = stok `pekerja` × 30.000. Urutan warna akan berubah, dan itu benar. |
| `Levers/` | Biaya memakai uang ditulis `Biaya $73,8 juta` (30 satuan, Indonesia, Januari 2000) dari `Dollars.Now(pemain, biaya)`: operasi intelijen, bantuan, dukungan perang, pilihan krisis, integrasi. Modal politik tetap MP. |
| Layar Ekonomi | Baris pertumbuhan dari `Dollars.Growth(id).Rate`, dan pintu masuk ke Kenapa `pertumbuhan` |

Cek di bangunan nyata: awal permainan, setelah satu tahun, ponsel dan PC, negara kecil (Tuvalu), dan proto3.

## 8. Hasil uji

Dijalankan di salinan dengan .NET 8.0.134, tanpa analyzer dan NUnit. Peta 192 negara: seed 1, 2, 3 selama 50 tahun. Peta 16 negara: seed 1, 2, 3 selama 30 tahun.

| Hal | Sebelum | Sesudah (3 seed) | Aslinya |
|---|---|---|---|
| Output dunia 2025, dolar tahun 2000 | naik 20% dari 2000 | $69,0 sampai $69,7 triliun | sekitar $69 triliun |
| Output dunia 2050 | hampir datar | $130 sampai $143 triliun | |
| AS 2025 | | $21,7 sampai $22,5 triliun | sekitar $17 triliun |
| Tiongkok 2025 | $1,7 sampai $1,8 triliun | $4,6 sampai $6,4 triliun | sekitar $11 triliun |
| Indonesia 2025 | $215 sampai $331 miliar | $414 sampai $426 miliar | sekitar $815 miliar |
| Dagang per output dunia | di bawah 1% | 15 sampai 18% | |
| Ekspor AS / Indonesia, tahun pertama | hampir nol | 9 sampai 11% / 23 sampai 24% | 10,7% / 41% |
| Krisis utang, 2010 / 2025 | 170 / 153 negara | 11 sampai 13 / 29 sampai 33 | |
| Negara yang masih hidup 2050 | 138 sampai 140 | 146 sampai 149 | |
| Peringkat 2001, 2010, 2025, 2050 | Tiongkok nomor 1 | AS, Tiongkok, India | |

Pertumbuhan per orang 2001 sampai 2025, simulasi dan aslinya, % per tahun: Indonesia 3,4 sampai 3,5 dan 3,7. Vietnam 5,3 sampai 5,7 dan 5,2. Tiongkok 5,1 sampai 6,4 dan 7,5. India 3,0 sampai 4,3 dan 5,0. Jepang 1,1 sampai 1,5 dan 0,8. AS 2,5 sampai 2,8 dan 1,3. Korea Selatan 1,1 sampai 3,6 dan 3,0. Rusia 5,3 sampai 5,4 dan 3,0. Nigeria 4,9 sampai 5,2 dan 2,1.

Lainnya:

- `proto3` seed 5 selama 25 tahun: `yearly.csv` dan `kronik.txt` sama persis dengan sebelum perubahan. Diulang setelah digabung dengan UI: 15 tahun, juga sama.
- Seed yang sama dijalankan dua kali: hasilnya sama persis.
- Minggu pertama: 192 negara tepat di PDB asli.
- Setelah digabung dengan UI: seed 1 dan 2 di peta 192 negara (sampai sekitar 2042) sama persis dengan hasil di tabel.
- Hubungan awal setelah 3 tahun masih memenuhi batas di `StartRelationDriftTests`.

**Batas yang diketahui:**

- Simpanan lama memutar ulang perintah, jadi berakhir di dunia yang berbeda. Beri tahu pemain atau naikkan versi simpanan.
- Lebih lambat per minggu, sekitar 17% di pengukuran tenang. Ukur di ponsel dengan `tools/bench`.
- Penduduk dunia di simulasi tumbuh sekitar 6% sampai 2025, aslinya sekitar 32%. Ini sebab utama total Indonesia masih di bawah aslinya. Belum disentuh.
- Dagang dua arah menukar nilai yang sama besar, jadi surplus besar seperti Tiongkok belum muncul dari sana.
- Di peta 16 negara, negara yang kehilangan semua provinsi aslinya dalam perang tetap jatuh. Itu akibat perang, bukan ekonomi.

## 9. Tes yang perlu ditambah

1. `DollarFormat`: 165,02e9 → `$165 M`; 10,251e12 → `$10,3 T`; −6,24e9 → `−$6,24 M`; 999,7e6 → `$1 M`; 0 → `$0`; delta 3,1e9 → `+$3,1 M`.
2. `DollarLoader` dan `GrowthLoader`: berkas tidak ada → tidak aktif; negara hilang atau nilai nol → `InvalidDataException`.
3. `DollarDesk`: setelah satu minggu, semua negara tepat di `dollars.json`; aneksasi memberi rata-rata tertimbang; utang dalam dolar tidak berubah saat produktivitas naik.
4. `GrowthStep`: jumlah penyusun `pertumbuhan` sama dengan lajunya; batas bawah dan atas dipatuhi; perang menurunkan laju.
5. `SupplyResponse`: stok berlebih menurunkan produksi, stok kurang menaikkan, bulan pertama tidak bereaksi.
6. `ExchangeMarket`: ekspor dunia sama dengan impor dunia; sanksi, larangan, dan blokade memutus dagang; volume nol tidak menghasilkan NaN.
7. `OrderBook`: belanja barang pemerintah masuk ke pesanan bulan itu.
8. Determinisme, `proto3` tidak berubah, dan simpan lalu muat memberi `Dollars.Now` yang sama.

## Sumber

- Bank Dunia NY.GDP.MKTP.CD tahun 2000: `sources/world2000/raw/worldbank/` di repo
- PDB dunia: https://fred.stlouisfed.org/data/NYGDPMKTPCDWLD.txt
- PDB Indonesia: https://fred.stlouisfed.org/data/MKTGDPIDA646NWDB
- PDB Tiongkok: https://fred.stlouisfed.org/data/MKTGDPCNA646NWDB
- Deflator PDB AS: https://fred.stlouisfed.org/data/GDPDEF
- PDB Taiwan (IMF): https://pps-net.org/gdp/taiwanprovinceofchina

## 10. Status pemasangan (2026-12-24)

- Tampilan dolar di Unity selesai: bilah atas, layar Ekonomi, Kenapa (output, saldo, pertumbuhan), grafik, Bandingkan, Statistik, warna peta per kapita, serta biaya uang pada operasi intel, bantuan perang, dan integrasi.
- Sebelum tahun pertama ditutup, laju pertumbuhan tidak ditampilkan karena belum dihitung.
- Harga dunia ditampilkan sebagai indeks 2000 = 100 dan baru muncul setelah ada lebih dari satu catatan.
- Output di bilah atas adalah laju saat ini, sedangkan Statistik dan grafik memakai tahun yang sudah ditutup. Keduanya bisa berbeda beberapa persen.
- Analyzer dijalankan dengan SDK 10 dan `AnalysisLevel=8.0` karena SDK 8.0.427 di `global.json` tidak terpasang.
