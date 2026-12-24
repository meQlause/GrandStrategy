# Waktu realtime dengan kecepatan yang bisa diatur

Rancangan dan bukti, 24 Desember 2026. Diukur terhadap `main` di `ef76f573`. Rancangan ini sudah disetujui dan kodenya sudah jadi. **Yang benar-benar dibangun ada di bagian 0.** Bagian 1 sampai 11 adalah rancangan awalnya.

## 0. Yang dibangun, dan bedanya dari rancangan

Rincian kodenya ada di `docs/handoff/24-waktu-realtime.md` di repo.

- **Dua salinan tiap langkah, bukan satu.** Beberapa panel mengisi singgahan di dalam dunia saat membaca, jadi layar dan penghitung tidak boleh memakai dunia yang sama. Sekali salin sekitar 9 milidetik di .NET.
- **Perintah selalu berlaku langsung**, juga tepat sebelum tahun baru. Aturan menahan perintah di bagian 2.4 tidak dipakai. Akibatnya tanggal bisa melambat beberapa detik saat ganti tahun dihitung ulang, dan layarnya tetap jalan.
- **`SlotTable`** ditambahkan karena salinan `Dictionary` yang pernah dihapus isinya berubah urutan, dan itu menggeser angka terakhir hasil penjumlahan.
- **Panel** digambar ulang paling sering sekali per detik, dan peta tiap 3 detik. Keduanya bisa disetel di `ui_clock.json`.

## 1. Jawaban singkat

Bisa. Tombol +1 minggu, +1 bulan, dan +1 tahun diganti tombol jeda dan pilihan kecepatan. Tanggal berjalan terus, peta dan animasi tidak menunggu hitungan, dan semua mekanisme tetap ada karena aturan simulasinya tidak disentuh.

Nama algoritmanya: **dunia tampil, dunia berikut, dan perintis**. Isinya tiga gagasan:

1. Yang ada di layar selalu satu dunia utuh yang sedang diam. Panel boleh dibuka dan perintah boleh diberikan kapan saja.
2. Minggu berikutnya dihitung di salinan dunia itu, di utas lain. Begitu jamnya sampai, layar pindah ke salinan yang sudah jadi.
3. Ganti tahun, yang paling berat, dihitung lebih awal oleh satu salinan khusus, jadi sudah selesai saat tanggalnya tiba.

"Tanpa tradeoff" terbukti untuk **mekanisme dan hasil simulasi**: identik sampai bit terakhir. Untuk **mesin** tetap ada harganya: memori, baterai, dan batas kecepatan. Besarnya ada di bagian 5.

![Alur](alur.svg)

## 2. Cara kerjanya

### 2.1 Tiga pekerja

| Pekerja | Utas | Tugas |
|---|---|---|
| Layar | utas utama Unity | Menggambar, memajukan tanggal, membaca dan memberi perintah ke **dunia tampil** |
| Pengikut | utas 2 | Menyalin dunia terakhir, menghitung langkah berikutnya, menaruhnya di antrean. Paling banyak dua langkah di depan |
| Perintis | utas 3 | Menyalin dunia, berlari sampai lewat ganti tahun, menyimpan hasilnya untuk pengikut |

Ramalan kebijakan negara tetap memakai banyak inti seperti sekarang, dibatasi jumlah inti dikurangi satu supaya layar selalu kebagian.

### 2.2 Jam

Setiap bingkai, utas utama hanya melakukan ini:

```text
laju    = kecepatan pilihan pemain
bila langkah berikut atau ganti tahun belum siap:
    laju = min(laju, minggu yang tersisa / perkiraan waktu sampai siap)
jam    += waktu bingkai x laju
bila jam melewati langkah berikut dan langkah itu sudah siap:
    dunia tampil = langkah itu          (hanya menukar satu acuan)
    kirim kabar minggu lewat ke panel, suara, dan animasi perang
```

Tidak ada baris yang menunggu. Kalau HP tidak sanggup, yang melambat adalah laju tanggal, dan pelan-pelan, bukan bingkai layar.

Satu langkah berisi satu minggu sampai kecepatan 4 minggu per detik. Di atas itu satu langkah berisi beberapa minggu, supaya salinan baru paling banyak 4 per detik. Semua minggu tetap dihitung satu per satu, tidak ada yang dilompati.

### 2.3 Ganti tahun

Ganti tahun memakan 1,3 sampai 4 detik di pengukuran ini, jadi tidak bisa dihitung mendadak. Perintis mulai saat:

```text
waktu sampai tahun baru  <  1,5 x (biaya ganti tahun + minggu yang tersisa x biaya minggu + biaya salin) + 0,5 detik
```

Biaya ganti tahun memakai yang terberat dari empat tahun terakhir, karena tahun ringan dan berat berselang-seling. Bila kecepatannya tinggi, perintis langsung menyambung ke tahun berikutnya.

Hasilnya sama dengan menghitung berurutan, karena simulasinya deterministik: dunia yang sama, dimajukan minggu yang sama, selalu berakhir di keadaan yang sama.

### 2.4 Perintah pemain

```text
perintah masuk:
    jalankan di dunia tampil                 (hasil diterima atau ditolak langsung terlihat)
    buang semua langkah yang dihitung tanpa perintah itu
    pengikut dan perintis mulai lagi dari dunia tampil
```

Jadi perintah berlaku di minggu yang sedang dilihat pemain, sama seperti sekarang.

Ada satu pengecualian. Bila perintah datang tepat sebelum tahun baru dan mengulang ganti tahun akan membuat tanggal berhenti, perintah itu ditahan dan berlaku di minggu pertama tahun baru. Selama ditahan panel memberi tanda "berlaku minggu depan". Saat permainan dijeda, pengecualian ini tidak pernah dipakai.

### 2.5 Jeda, kecepatan, dan kejadian

- **Kecepatan:** usulanku jeda, 1, 2, 4, 8 minggu per detik, dan "secepatnya". Satu tahun berarti 52, 26, 13, dan 6,5 detik. Angkanya disimpan di JSON.
- **Jeda:** berhenti di minggu yang tampil. Pekerja mengisi antrean pendeknya lalu tidur.
- **Kejadian yang minta pilihan:** waktu dijeda otomatis. Ini wajib, bukan hiasan. Pilihan pemain hangus sesudah 12 minggu (`EventDesk.HoldWeeks`), dan pada 8 minggu per detik itu hanya 1,5 detik. Langkah dipotong tepat di minggu kejadian muncul. Tawaran damai, tawaran pakta, dan perang yang menyentuh pemain ikut menjeda; daftarnya data dan bisa dimatikan pemain.
- **Akhir permainan:** tahun 2500 dan negara pemain hilang menjeda waktu lalu membuka layar yang sudah ada.

### 2.6 Peta, tanggal, dan perang

- Peta, kamera, laut, dan awan tidak pernah membaca simulasi yang sedang dihitung, jadi tidak ikut berhenti.
- Setiap langkah membawa keadaan perang tiap minggunya. Karena langkah berikut sudah siap sebelum dibutuhkan, garis depan bergerak dari keadaan minggu ini ke minggu depan mengikuti jam. Tidak ada lagi putar ulang sesudah menunggu.
- Jeda dramatis pada kejadian perang pemain tetap ada: lajunya diturunkan sebentar.

### 2.7 Panel

- Panel membaca dunia tampil langsung. Kode pembacanya hampir tidak berubah.
- Panel yang terbuka disegarkan paling banyak 2 sampai 4 kali per detik, satu panel per bingkai, dan tidak saat jari sedang menekan. Tanggal dan angka di bilah atas ikut tiap langkah.
- Tabel tuas yang meramal satu tahun untuk tiap pilihan dipindah ke utas lain, lalu selnya terisi begitu jadi.

## 3. Kenapa yang ini

| Pilihan | Kelebihan | Kenapa tidak dipilih |
|---|---|---|
| Pencet tombol otomatis berulang di atas kode sekarang | Paling cepat dibuat | Panel terkunci selama hitungan. Terukur: terkunci terus, sekali kunci sampai 2,55 detik |
| Satu dunia di utas lain, panel membaca di sela minggu | Memori paling hemat | Panel dan perintah tetap menunggu 2 sampai 3 detik tiap ganti tahun |
| Potret khusus untuk layar, bukan dunia utuh | Potretnya kecil | Sekitar 100 titik baca di panel harus ditulis ulang, dan ramalan tuas serta perintah tetap butuh dunia utuh |
| Antrean panjang berisi dunia jadi | Paling sederhana | Sudah kucoba: 16 salinan, memori 366 MB, jeda pembersihan memori sampai 70 ms |
| Memecah ganti tahun ke beberapa minggu | Beban rata | Mengubah hasil simulasi, jadi melanggar syaratmu |
| **Dunia tampil, dunia berikut, perintis** | Panel tidak pernah terkunci, hasil identik, 4 sampai 5 dunia saja | Butuh cara menyalin dunia yang lengkap, dan itu pekerjaan utamanya |

## 4. Bukti

Mesin ukur: 4 inti cloud. "Mono" berarti runtime Mono 6.8 dengan pembersih memori Boehm, yang paling mirip Unity versi PC. Data `world2000` 192 negara, seed 1, Indonesia, kecuali disebut lain. Layarnya tiruan: putaran 60 kali per detik yang membaca panel 4 kali per detik. Unity sendiri tidak ada di sini.

### 4.1 Hasil simulasi sama persis

Sidik jari dihitung dari seluruh isi dunia: semua stok, uang, hubungan, perang, antrean kebijakan, dan pembangkit acak, ditambah semua grafik dan riwayat.

| Uji | Hasil |
|---|---|
| Seed 1, tahun 2000 sampai 2500, 26.000 minggu. `main` apa adanya, dibanding versi rancangan yang **pindah ke salinan dunia baru tiap 4 minggu**, 6.500 kali | 50 dari 50 titik identik, satu per dekade |
| Seed 2 (Amerika Serikat) dan seed 3 (tanpa pemain), 60 tahun, cara yang sama | 12 dari 12 identik |
| Jam realtime dengan 263 percobaan perintah acak (60 diterima), kecepatan 1 sampai 16 berganti acak, dan jeda acak. 5 seed, 3 negara. Catatan perintahnya lalu diputar ulang minggu demi minggu di dunia baru | 5 dari 5 identik |
| Tiap baris di tabel 4.2 versi rancangan, di Mono, diputar ulang dengan cara yang sama | 7 dari 7 identik |
| Salinan dijalankan 110 minggu lebih dulu, lalu aslinya diperiksa | Aslinya tidak berubah, dan sesudah menyusul hasilnya sama |

Perintah acaknya meliputi tuas kebijakan, fokus provinsi, pilihan kejadian, otomatisasi diplomasi, menyatakan perang, dan langkah perang.

Artinya: permainan realtime selalu sama dengan permainan giliran yang perintahnya diberikan di minggu yang sama. Tidak ada mekanisme yang hilang atau dibulatkan. Yang belum diuji di sini: tes NUnit proyek, linter, dan perbandingan antara ARM dan PC.

### 4.2 Layar dan tanggal

Mono dan Boehm, mulai tahun 2002, 40 sampai 60 detik per baris, 3 inti untuk ramalan. "Sekarang" adalah `main` yang menghitung minggu berturut-turut di utas lain.

| Kecepatan dipilih | Tercapai | Bingkai p99 | Bingkai terlama | Bingkai di atas 33 ms | Henti tanggal terlama | Panel terkunci |
|---|---|---|---|---|---|---|
| Sekarang, +1 tahun | 15,6 mg/dtk | 27 ms | 32 ms | tidak dihitung | tidak berlaku | terus, sampai 2,55 detik sekali kunci |
| 1 | 0,98 | 18 ms | 34 ms | 2 dari 3492 | 0,11 detik | tidak pernah |
| 4 | 3,98 | 36 ms | 51 ms | 30 dari 2551 | 0,14 detik | tidak pernah |
| 8 | 7,84 | 42 ms | 50 ms | 58 dari 2507 | 0,33 detik | tidak pernah |
| 12 | 11,67 | 42 ms | 51 ms | 70 dari 2192 | 0,24 detik | tidak pernah |
| 16 | 15,37 | 42 ms | 50 ms | 74 dari 2183 | 0,18 detik | tidak pernah |
| 4, perintah acak tiap 3 detik | 3,64 | 35 ms | 47 ms | 31 dari 2556 | 0,92 detik | tidak pernah |
| 8, perintah acak tiap 3 detik | 7,07 | 39 ms | 47 ms | 51 dari 2211 | 1,68 detik | tidak pernah |

Yang perlu dibaca dari tabel ini:

- **Semua bingkai yang lambat, kecuali satu, bertepatan dengan pembersihan memori**, bukan dengan hitungan simulasi. Kerja utas utama untuk jam ini p99-nya di bawah 3 ms.
- **16 minggu per detik adalah batas mesin cloud ini.** Laju di bawah pilihan selama 15% waktu.
- Henti tanggal 0,92 dan 1,68 detik terjadi sekali, saat perintah datang sekitar 4 detik sebelum tahun baru yang berat. Hanya tanggal yang berhenti. Bingkai layar tetap jalan.
- Dari perintah sampai minggu berikutnya tampil dengan akibatnya: nilai tengahnya 0,25 detik pada 4 minggu per detik. Perintah yang ditahan melewati tahun baru menunggu paling lama 2,5 detik.
- Bingkai terlama versi rancangan (50 ms) lebih buruk dari versi sekarang (32 ms), karena ada 4 sampai 5 dunia di memori. Ini tradeoff nyata, dan yang paling perlu diuji di Unity.

### 4.3 Beban sampai 2500

Dua versi dijalankan bersamaan dari 2000 sampai 2500, seed 1, .NET 8. Karena berbagi mesin, angkanya sedikit lebih lambat daripada bila sendirian. Yang penting arahnya.

| Rentang | Satu tahun, `main` | Satu tahun, rancangan | Minggu biasa | Ganti tahun, rata-rata dan terlama |
|---|---|---|---|---|
| 2000 sampai 2049 | 2,40 detik | 2,50 detik | 12 ms | 1,2 dan 2,6 detik |
| 2200 sampai 2249 | 2,73 detik | 3,06 detik | 15 ms | 1,2 dan 2,1 detik |
| 2350 sampai 2399 | 3,81 detik | 4,04 detik | 18 ms | 2,0 dan 4,1 detik |
| 2450 sampai 2499 | 3,47 detik | 3,22 detik | 15 ms | 1,7 dan 3,2 detik |

- **Beban per tahun naik sampai sekitar 1,6 kali** di abad ke-24, lalu turun sedikit. Jadi kecepatan tertinggi di akhir permainan kira-kira 10 minggu per detik di cloud. Itu hitungan dari tabel ini, bukan hasil uji layar.
- **Memori hidup di tahun 2500: 489 MB sekarang, 185 MB dengan rancangan.** Grafik dan riwayat sekarang menyimpan satu objek per titik dan tidak pernah dipangkas, hampir 10 juta objek di 2500.
- Biaya menyalin dunia naik dari 26 ms ke 53 ms.

### 4.4 Yang lain

- **Tabel semua tuas:** 512 pilihan, 7,6 ms per pilihan, 4,0 detik untuk semuanya di Mono, dan sekarang itu di utas utama. Dipindah ke utas lain sambil utas utama terus membaca dunia yang sama, angkanya identik dan dunianya tidak berubah.
- **Menyisakan satu inti untuk layar:** 3 inti memakan 5,31 detik per tahun, 4 inti 5,60 detik, dan 2 inti 6,23 detik (Mono, tiga tahun pertama). Jadi menyisakan satu inti tidak merugikan.
- **Percobaan yang gagal lebih dulu:** antrean panjang berisi 16 dunia, jeda pembersihan memorinya sampai 70 ms. Itu sebabnya perintis dibuat.

## 5. Tradeoff yang tersisa

| Yang dibayar | Besarnya | Yang bisa dilakukan |
|---|---|---|
| Memori | 4 sampai 5 dunia, sekitar 13 MB baru per salinan. Total terukur 160 sampai 250 MB, dibanding sekitar 100 MB sekarang pada tahun 2000-an | Riwayat yang dipadatkan menghemat 270 MB di tahun 2500, jadi di akhir permainan totalnya lebih kecil dari sekarang |
| Jeda pembersihan memori | 35 sampai 50 ms di Mono, pada 1 sampai 3,4% bingkai | Mode bertahap Unity sudah aktif. Menyalin ke dunia bekas alih alih membuat baru akan membuang sebagian besar sampahnya |
| Hitungan tambahan | Satu salinan per langkah (20 sampai 40 ms di utas lain), dan minggu menjelang tahun baru dihitung dua kali | Terasa di baterai, tidak di layar |
| Batas kecepatan | 16 minggu per detik di cloud. HP belum diketahui | Kecepatan yang tidak sanggup dikejar disembunyikan |
| Perintah sesaat sebelum tahun baru | Tanggal melambat atau berhenti sampai 1,7 detik, atau perintah berlaku di minggu pertama tahun baru | Dijeda dulu, pengecualian ini hilang |
| Kerja kode | Sekitar 100 kelas isi dunia perlu cara salin lengkap | Diuji otomatis: salinan harus punya sidik jari yang sama dan tidak boleh menyentuh aslinya |

## 6. Optimasi yang hasilnya tetap identik

| Optimasi | Terukur | Status |
|---|---|---|
| Grafik dan riwayat disimpan sebagai deret angka, bukan objek | Di 2500: 489 menjadi 185 MB (.NET). Satu pembersihan memori 55 menjadi 14 ms (Mono, riwayat diisi sampai 2498) | Ada di tambalan, identik |
| Buku hubungan memakai data yang sama sampai benar-benar berubah | Bersama yang di atas, isi yang disalin turun dari 141 ribu menjadi 41 ribu objek | Ada di tambalan, identik |
| Ramalan memakai inti dikurangi satu | Tidak lebih lambat | Ada di tambalan, identik |
| Menyalin ke dunia bekas, bukan membuat baru | Belum diukur. Sampah 13 MB per salinan seharusnya hilang | Untuk langkah 3 |
| Kunci teks diganti nomor di jalur panas | Belum diukur. Di profil, hitungan kunci teks ada di urutan teratas | Hanya bila HP belum cukup |

## 7. Yang hanya bisa dibuktikan di Unity dan HP

| Uji | Cara | Lulus bila |
|---|---|---|
| Bingkai layar | Profiler, 3 menit di tiap kecepatan, melewati 3 tahun baru, peta digeser terus | 99% bingkai di bawah 33 ms di HP, tidak ada yang di atas 100 ms |
| Pembersihan memori | Profiler, penanda `GC.Collect` dan `GC.Alloc`. `gcIncremental` sudah aktif di proyek | Tidak ada satu jeda di atas 10 ms |
| Penyegaran panel | Buka Ekonomi, Militer, dan Semua tuas pada 8 minggu per detik | Biaya utas utama di bawah 8 ms per bingkai |
| Kecepatan tertinggi | HP kelas menengah, tahun 2003 lalu simpanan tahun 2400 | Catat laju nyata; kecepatan di atasnya disembunyikan |
| Salin dunia di IL2CPP | Stopwatch di sekitar `Fork`, 200 kali | Di bawah 60 ms |
| Memori | Memory Profiler di 2001 dan di 2500 | Tidak melewati anggaran HP 6 GB |
| Panas dan baterai | 30 menit pada 4 minggu per detik | Suhu stabil, laju tidak turun |
| Hasil sama | Rekam perintah di HP, putar ulang di PC, bandingkan sidik jari | Identik. IL2CPP di ARM bisa membulatkan berbeda dari PC, dan itu belum diuji |

## 8. Keputusan yang akan berganti

| Keputusan | Perubahan |
|---|---|
| D-147 giliran +1 minggu, +1 bulan, +1 tahun | Diganti. Waktu berjalan sendiri dengan jeda dan pilihan kecepatan |
| D-01 realtime dengan jeda | Berlaku lagi sepenuhnya |
| D-162 bagian (c), putar ulang minggu yang lewat | Diganti gerak langsung mengikuti jam |
| D-109 (a) dan (b), D-135 utas terpisah | Terpenuhi. Pembatas kecepatan saat panas memakai laju yang sama |
| D-148 peta selalu siang | Alasannya dulu giliran, tetapi gayanya tetap kupertahankan kecuali kamu mau siang dan malam lagi |
| D-13, D-14, D-105, D-159 | Tidak berubah |

## 9. File yang berubah, berurutan

Urutannya sengaja membuat tiap langkah bisa diuji sendiri dan `main` tetap jalan di antaranya.

1. **Riwayat padat.** `src/Core`: `PairedSeries`, `SeriesBlock`, `TieredColumns`, `SampleRow` (baru), `RelationTally`, `RelationBook`. `src/Sim`: `ChartBook`, `HistoryBook`. Sudah ada di tambalan purwarupa.
2. **Pembatalan dan batas inti.** `ModelSet`, `ActorStep`, `Simulation`, `CountryForecaster`. Sudah ada di tambalan.
3. **Salin dunia.** `Simulation.Fork()` dan salinan lengkap tiap kelas isi dunia. Daftar kelasnya ada di `kelas-isi-dunia.txt`; sebagian sudah punya `Clone` atau `Fork` untuk ramalan. Purwarupa memakai penyalin otomatis yang tidak bisa jalan di IL2CPP, jadi versi tangan ini pekerjaan terbesarnya.
4. **Simpan dan muat.** `SaveService`, `PlayerDesk`: dua perbaikan di bagian 10.
5. **Jam.** Folder baru `src/Sim/Clock`: antrean langkah, pengikut, perintis, dan pengatur laju. Murni C#, jadi bisa dites tanpa Unity.
6. **Sesi.** `unity/.../Sim/GameSession.cs`: `Sim` menunjuk dunia tampil, `IsBusy` hilang, perintah lewat satu pintu.
7. **Layar.** `HudBottomBar` dan `HudController.Turns` (jeda dan kecepatan), `HudRaycaster` dan `WindowStack` (kunci dilepas), `HudController.Refresh` (penyegaran bergiliran), `LeverEffects` (utas lain), `SoundWatcher`.
8. **Perang.** `WarReplay`, `WarStage`, `war_stage.json`: mengikuti jam, bukan memutar ulang.
9. **Dokumen.** `01-decisions.md`, `03-time.md`, `ui/01-menus.md`, `ui/02-tombol.md`, handoff baru.

Risiko yang sudah kelihatan:

- **Field baru lupa disalin.** Penangkalnya tes yang menelusuri semua field lewat refleksi dan gagal bila ada isi yang dipakai bersama tanpa izin.
- **Kode yang memegang acuan `Sim` lama.** `WarReplay` dan `LeverEffects` membandingkan objek `Sim` untuk tahu permainan diganti. Dengan dunia yang bertukar tiap langkah, itu harus memakai nomor kampanye.
- **Pembacaan yang diam-diam mengubah isi.** Panel yang kupakai di uji terbukti tidak mengubah apa pun. Panel lain ikut dites saat penerapan.
- **Task provinsi yang sedang dirancang terpisah.** Bila peta membaca pembangunan provinsi, ia harus membaca dunia tampil lewat kabar minggu lewat, bukan menyimpan acuan `Sim`.

## 10. Masalah lama yang ketemu saat mengukur

Ini sudah ada di `main` sekarang, bukan akibat rancangan ini. Dua yang pertama kubuktikan dengan menjalankan `main` apa adanya.

1. **Perintah pemain hilang bila menyimpan lagi sesudah memuat.** Simpanan pertama berisi 8 perintah, simpanan kedua sesudah dimuat berisi 0. Saat dimuat berikutnya, dunia dan negara pemain sudah berbeda. Sebabnya `PlayerCommandReplay` menjalankan perintah tanpa mencatatnya lagi.
2. **Muat cepat di tengah permainan memberi dunia yang salah.** `QuickLoad` memakai `ContentSet` yang sama, dan objek negaranya sudah berubah oleh permainan yang sedang berjalan.
3. **Memuat simpanan menghitung ulang semua minggu sejak 2000.** Untuk simpanan tahun 2400 itu berarti 400 tahun hitungan di utas utama. Dengan cara salin dunia yang lengkap, simpanan bisa berisi keadaan langsung. Itu pekerjaan terpisah.

## 11. Berkas

- `alur.svg`: diagram di atas.
- `purwarupa/`: jam percobaan, penyalin dunia, sidik jari, dan layar tiruan yang dipakai mengukur. Ini purwarupa lama, bukan kode yang dipakai permainan. Berkas C# diberi akhiran `.txt` supaya tidak ikut diperiksa.
- `kelas-isi-dunia.txt`: kelas yang perlu cara salin di `ef76f573`.
