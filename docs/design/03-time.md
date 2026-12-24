# 03 — Sistem Waktu & Tick

Tujuan dokumen: menjelaskan bagaimana waktu berjalan dalam simulasi 2000–2500: tick, tier, kecepatan, pacing, determinisme, save/load, dan run headless.

Status: Draft konsep — belum ada kalkulasi. Tick mingguan = **[USULAN]** (diminta pengguna, belum dikunci final); tahun mulai 2000 dan akhir 2500 = **[DISEPAKATI]**; real-time dengan pause = **[DISEPAKATI]**; deterministik + seed + save/load sejak awal = **[USULAN]** sebagai arah teknis (D-14).

Dokumen terkait: [Building blocks](02-building-blocks.md) · [Keputusan](01-decisions.md) · [Ekonomi](05-economy-resources.md) · [Populasi](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset](09-research-tech.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Prototipe](13-prototype-plan.md) · [Roadmap](14-roadmap.md)

---

## 1. Tujuan

Semua sistem butuh satu jam bersama. Waktu menentukan seberapa halus perang dan diplomasi dapat dimainkan, seberapa berat beban komputasi, dan seberapa panjang kampanye terasa. Dokumen ini memutuskan *bentuk* jam itu tanpa menyetel angka.

## 2. Ide utama

- Dunia berjalan dalam **tick diskret**; satu tick = satu minggu dunia. **[USULAN]**
- Tidak semua hal perlu dihitung tiap minggu. Ada **tier tick**: mingguan, bulanan, tahunan. Hal yang berubah cepat (pasukan, pertempuran) di tier cepat; hal lambat (demografi, iklim) di tier lambat. **[USULAN]**
- **Beban tidak tumbuh dengan waktu [DISEPAKATI, D-135]:** riwayat disimpan bertingkat (mingguan untuk masa terbaru, bulanan untuk masa menengah, tahunan untuk masa lama), sehingga memori, save, dan grafik tidak membengkak seiring 500 tahun; simulasi berjalan di thread terpisah dari tampilan, dan negara dapat dihitung paralel karena deterministik.
- Pemain melihat waktu **real-time dengan pause** dan beberapa kecepatan; ada **"lompat sampai kejadian penting"** untuk masa damai. **[DISEPAKATI]** untuk real-time + pause; fitur lompat = **[USULAN]**.
- Seluruh simulasi **deterministik terhadap seed**, sehingga bisa diulang, di-debug, dan dites headless. **[USULAN]** sebagai arah.

## 3. Konsep & elemen

### 3.1 Rentang dan hitungan
- Awal: tahun 2000 (state dunia nyata). Akhir: tahun 2500. **[DISEPAKATI]**
- **Mencapai 2500 [DISEPAKATI, D-105]:** waktu berhenti sejenak dan layar akhir muncul (kronik, skor warisan, posisi dalam peringkat kekuatan). Pemain boleh memilih melanjutkan: kalender, simulasi, dan kronik terus berjalan, tetapi tidak ada riset baru karena pohon teknologi sudah habis (pohon procedural jauh berhingga dan berakhir pada 2500). Tidak ada kemenangan dini; bila negara pemain dianeksasi atau runtuh kapan pun, permainan berakhir (game over, tanpa negara pengganti).
- 500 tahun ≈ 26.000 minggu = 26.000 tick dasar. Sebagai konteks: ini kecil bagi komputer; masalah sebenarnya bukan kinerja kasar tetapi pacing dan biaya tick tiap aktor.
- Kalender dalam game: tanggal nyata (minggu ke-n dalam tahun). Penjadwalan tahunan (rotasi pemimpin, evaluasi agenda) mengacu ke kalender ini.

### 3.2 Tier tick **[USULAN]**
| Tier | Frekuensi | Isi (gagasan) |
|---|---|---|
| **Mingguan** | tiap tick | pergerakan pasukan, pertempuran, pasokan (supply), event yang dipicu angka, aksi diplomasi, proses harian aktor yang sedang dalam krisis |
| **Bulanan** | tiap ±4 tick | ekonomi (produksi, konsumsi), perdagangan, anggaran negara, harga, kepuasan dan Stabilitas, anggaran (tingkat berlaku langsung setelah Terapkan), keputusan strategis rutin aktor |
| **Tahunan** | tiap ±52 tick | demografi (lahir/mati/usia), iklim (CO₂→suhu→muka laut), riset besar & terobosan, rotasi pemimpin acak dan evaluasi agenda (D-69), evaluasi besar (pergeseran Arah Negara, identitas), kronik tahunan |

Catatan:
- Pembagian ini heuristik. Prinsip: *frekuensi sebanding dengan kecepatan perubahan sistem*. Jika di prototipe satu sistem ternyata tidak stabil pada tier-nya, tier dapat dipindah (data, bukan kode).
- Resep (blok 2) tidak "tahu" tier-nya; tiap resep ditandai dengan tier jalannya sebagai data, jadi pindah tier = ubah data.
- Efek tier lambat tetap mempengaruhi tier cepat lewat stok dan modifier (misal panen tahunan mengubah stok pangan yang dipakai resep bulanan).
- Event mingguan dapat memicu perhitungan out-of-cycle pada sistem lambat (misal perang besar memicu penghitungan ulang opini sebelum akhir bulan).

**Pembacaan negara dihitung tiap bulan [DISEPAKATI, D-159]:** stabilitas, kepuasan, output, anggaran/defisit, dan kepercayaan dihitung ulang setiap bulan, tidak hanya di tutup tahun. Yang memang tahunan (tutup buku anggaran, peringkat) tetap tahunan. Grafik HUD dan proyeksi "coba tuas" memakai langkah bulanan; rinciannya di [ui/01-menus](../ui/01-menus.md). Angka penyetelan tidak ditulis di dokumen ini.

### 3.3 Real-time dengan pause
- Waktu dunia maju otomatis sesuai kecepatan yang dipilih; pemain bisa pause kapan saja dan memberi perintah saat pause. **[DISEPAKATI]**
- Beberapa tingkat kecepatan, dari sangat lambat (menikmati perang) hingga sangat cepat (masa damai). Nilai konkret tidak ditentukan di sini.
- **Waktu berjalan terus [DISEPAKATI, D-168]:** tidak ada tombol giliran. Simulasi menghitung beberapa minggu di depan tanggal yang tampil, di utas lain, jadi layar tidak menunggu. Bila hitungan belum siap, tanggal melambat dan animasi tetap jalan.
- Perintah boleh diberikan saat pause maupun saat waktu berjalan, dan berlaku mulai minggu yang sedang tampil **[USULAN, D-168e]**. Minggu yang sudah dihitung di depan dibuang dan dihitung ulang dengan perintah itu.
- Waktu menjeda sendiri saat ada kabar yang menunggu pemain **[USULAN, D-168f]**.
- Simulasi tidak bergantung pada frame rate: kecepatan hanya mengatur *seberapa sering tick dijalankan per detik nyata*; hasil tiap tick identik pada kecepatan apa pun (penting untuk determinisme).

### 3.4 Masalah pacing dan "lompat sampai kejadian penting"
- Kampanye 500 tahun = puluhan jam; itu wajar untuk genre, tetapi masa damai bisa terasa kosong. **[USULAN]**
- Fitur lompat: simulasi berjalan secepat mungkin (kemungkinan bahkan tanpa render) sampai muncul kejadian yang layak mengganggu pemain, lalu otomatis pause.
- Apa itu "penting"? Didefinisikan sebagai *data* (daftar pemicu), bukan kode: contoh — perang dideklarasikan terhadap/oleh pemain atau sekutu, krisis ekonomi atau krisis utang, pemimpin baru dengan agenda baru, kebijakan selesai masa transisi, teknologi selesai, rekomendasi penasihat mendesak, bencana, negara baru lahir. Pemain boleh menyesuaikan sensitivitasnya.
- Pacing tambahan: tujuan per era (lihat [Masa depan procedural](12-procedural-future.md)) agar pemain punya titik berhenti alami.
- Otomasi pemain (anggaran/perdagangan/perang diserahkan ke AI) sangat mengurangi beban perhatian saat lompat — lihat [Aktor & keputusan](11-actors-decisions.md).

### 3.5 Determinisme dan seed
- Satu seed dunia menentukan seluruh keacakan (masa depan procedural, event, rotasi pemimpin). **[USULAN]**
- Satu sumber acak terpusat dengan aliran terpisah per kegunaan (agar menambah fitur tidak mengubah hasil sistem lain secara tak sengaja) **[USULAN]**.
- Urutan pemrosesan aktor dan wilayah harus stabil (tidak bergantung pada urutan struktur data yang tak pasti) agar run sama = hasil sama.
- Input pemain dicatat sebagai log perintah berstempel tick; replay = seed + log perintah. Berguna untuk debugging dan membagikan "alur sejarah".
- Konsekuensi: tidak boleh ada sumber non-deterministik di inti simulasi (waktu sistem, urutan thread tak terkendali).

### 3.6 Save / load
- Save penuh state simulasi sejak awal pengembangan (bukan tambahan belakangan). **[USULAN]** sebagai arah.
- State = semua stok, modifier aktif, hubungan aktor, antrian aksi, posisi pasukan, kondisi generator acak, kalender, kronik.
- Karena konten adalah data, save menyimpan versi data yang dipakai agar save lama tetap bisa dibuka atau jelas saat tidak kompatibel (detail terbuka).
- Save otomatis berkala dan sebelum keputusan besar (perang) **[USULAN]**.

### 3.7 Run headless
- Inti simulasi dapat berjalan tanpa tampilan: 500 tahun penuh dalam satu run, berulang untuk banyak seed. **[USULAN]** (alat utama penyeimbangan).
- Keluaran: statistik per waktu (grafik GDP, populasi, perang, Stabilitas dan keruntuhan negara, CO₂, dll.), kronik, dan log sebab.
- Dipakai untuk: uji stabilitas (dunia tidak meledak/stagnan), kalibrasi 2000→2025 vs data nyata, regresi (perubahan data tidak merusak dunia).
- Lihat [Prototipe](13-prototype-plan.md).

### 3.8 Batasan Android (fase Unity; D-107 DISEPAKATI, rincian D-109 **[USULAN]**)
- Target platform Android saja; prototipe konsol tetap dijalankan di PC (D-94). Bagian ini hanya berlaku untuk fase Unity.
- Prioritas kualitas: target minimum perangkat adalah kelas menengah; HP kelas bawah bukan target dan tidak mendorong kompromi desain (D-110 DISEPAKATI).
- Simulasi berjalan di THREAD TERPISAH agar UI tetap mulus; tetap satu thread simulasi dengan urutan pemrosesan stabil, UI hanya membaca snapshot state, sehingga determinisme (3.5) tidak terganggu.
- Kecepatan waktu dibatasi otomatis saat ponsel panas dan untuk menghemat baterai (batas ditentukan saat uji perangkat; tanpa angka di dokumen desain).
- Riwayat lama (grafik statistik, kronik, log) di-downsample agar memori dan ukuran save tetap kecil; data terbaru tetap rinci.
- Autosave sering dan resume cepat cocok untuk sesi mobile yang singkat dan sering terputus (aplikasi ke latar belakang, panggilan masuk); lihat 3.6.
- Peta tetap tekstur ID provinsi + shader (ramah ponsel, D-56); perhatikan batas ukuran tekstur perangkat. Peta 2.5D (D-125): detail dari data raster yang dishade di shader dan di-stream sebagai piramida tile, mesh LOD, tekstur terkompresi, detail per zoom (D-150; URP + Linear D-149; Play Asset Delivery D-152); props dan bake berat dari Blender dilakukan offline, bukan di ponsel.
- Peta hidup (D-120): sprite kota/hutan/landmark digambar batched/instanced, dengan level detail menurut zoom; animasi bisa dikurangi lewat setelan kualitas grafis di Pengaturan. Hanya membaca snapshot state.
- Siklus siang–malam peta (D-136): murni presentasi, berjalan terpisah dari tick mingguan; tidak memengaruhi simulasi.
## 4. Bagaimana dibangun dari building block

Bagian terpenting: waktu sendiri bukan blok baru; ia adalah *penjadwal* atas blok yang sudah ada.

| Elemen waktu | Blok yang terlibat | Cara kerja |
|---|---|---|
| Tick mingguan/bulanan/tahunan | Blok 2 (resep) | Setiap resep punya atribut "tier" (data); penjadwal menjalankan resep sesuai tier |
| Perubahan lambat (iklim, demografi) | Blok 1 (stok), 4 (modifier) | Stok dunia (CO₂, suhu) diperbarui tahunan; hasilnya menjadi modifier yang dibaca tier cepat |
| Efek tertunda (reformasi 15–20 tahun) | Blok 4 (modifier) | Modifier punya jadwal aktif bertahap; tidak ada "timer khusus" |
| Ekspektasi naik pelan | Blok 3 | Dihitung di tier bulanan/tahunan; efek lambat alami |
| Rotasi pemimpin dan agenda | Blok 4 (modifier), 6 (aktor) | Kalender memicu pergantian pemimpin acak; sifat = modifier kecil; agenda dievaluasi dari stok nyata; bukan skrip pemilu |
| Event | Blok 8 (probabilitas) | Peluang dihitung tiap tick mingguan dari kondisi; template hanya warna |
| Pemikiran aktor | Blok 6 | Aktor besar/krisis berpikir lebih sering; aktor kecil jarang — lihat [Aktor & keputusan](11-actors-decisions.md) |
| Penyebaran (pandemi, teknologi) | Blok 7 | Kecepatan jalar per tick adalah data; tier menentukan seberapa sering propagasi dihitung |
| Acak & seed | Blok 8 | Sumber acak tunggal berseed melayani semua probabilitas |
| "Lompat sampai penting" | Blok 8 + 6 | Pemicu "penting" = kondisi angka pada event/aksi; penjadwal berhenti saat terpenuhi |

Aturan: jika ingin menambah sistem yang butuh jadwal baru, nyatakan sebagai resep/modifier dengan tier tertentu, bukan loop baru.

## 5. Keterhubungan dengan sistem lain
- [Ekonomi](05-economy-resources.md): tier bulanan; harga bereaksi cepat vs produksi lambat.
- [Populasi](06-population-society.md): demografi tahunan; kepuasan bulanan.
- [Politik & hukum](07-politics-law.md): masa transisi kebijakan dalam bulan; rotasi pemimpin dan evaluasi agenda tahunan; Stabilitas bulanan.
- [Perang](08-war.md): tier mingguan; pertempuran berlangsung berminggu-minggu.
- [Riset](09-research-tech.md): akumulasi bulanan, terobosan tahunan.
- [Aktor & keputusan](11-actors-decisions.md): frekuensi berpikir bertingkat.
- [Masa depan procedural](12-procedural-future.md): era, event, kronik tahunan.

## 6. Perubahan jangka panjang 2000→2500
- Kecepatan hidup dunia berubah: era otomasi/AI membuat keputusan aktor lebih cepat; mungkin diperlukan tier tambahan atau frekuensi berpikir yang lebih tinggi untuk aktor AI (terbuka).
- Pada era interplanetari (2300–2500) jarak membuat penundaan komunikasi/transport lebih lama; ini diekspresikan sebagai sisi jaringan dengan latensi (data), bukan sistem waktu baru **[USULAN]**.
- Pacing: era awal padat keputusan; era tengah mungkin lebih banyak lompat; era akhir butuh tujuan baru agar tetap menarik.
- Setelah 2500 (bila pemain memilih lanjut): tidak ada teknologi baru; waktu tetap berjalan dengan tick yang sama (D-105).

## 7. Masuk prototipe?
- **Masuk**: tick (mingguan atau tier sederhana), seed, determinisme, run headless 500 tahun, statistik. Simpan/muat state minimal agar fondasinya benar sejak awal.
- **Ditunda**: "lompat sampai penting" (di prototipe konsol cukup jalan penuh), replay log perintah, kompatibilitas versi save.

## 8. Pertanyaan terbuka
- Apakah mingguan final (diminta pengguna) atau dua tier cukup? Diputuskan setelah prototipe.
- Batas pasti tier mana menjalankan sistem apa (disetel di prototipe).
- Definisi default "kejadian penting" dan seberapa dapat disesuaikan pemain.
- Strategi menjaga determinisme lintas platform dan versi (aritmetika, urutan).
- Format dan kompatibilitas save antar versi data.
- Bagaimana menangani perang berskala besar saat lompat (pemain delegasi ke AI jenderal).
- Perlu tidaknya tier tambahan untuk era AI/ruang angkasa.
