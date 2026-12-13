# 04 — Data Dunia Awal Tahun 2000

Tujuan dokumen: menjelaskan keadaan nyata dunia tahun 2000 yang menjadi titik awal simulasi, dari mana datanya diambil, dan bagaimana data itu dipetakan ke building block.

Status: Draft konsep — belum ada kalkulasi, belum ada angka final. Dokumen ini sengaja TIDAK menulis statistik spesifik; ia mendeskripsikan apa yang harus dikumpulkan.

Dokumen terkait: [Vision](00-vision.md) · [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Ekonomi & sumber daya](05-economy-resources.md) · [Populasi & masyarakat](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Rencana prototipe](13-prototype-plan.md) · [Glosarium](glossary.md)

---

## 1. Tujuan

- Game dimulai dari dunia nyata tahun 2000: negara nyata, perbatasan nyata, ekonomi, penduduk, aliansi, dan sumber daya sebagaimana adanya saat itu. **[DISEPAKATI]**
- Setelah hari pertama, dunia menyimpang dari sejarah nyata (masa depan procedural, lihat [12](12-procedural-future.md)). Jadi data tahun 2000 adalah satu-satunya bagian "nyata" dari game; mutu data ini menentukan apakah simulasi terasa masuk akal sejak awal.
- Data ini juga menjadi bahan kalibrasi: simulasi tanpa pemain dijalankan dari 2000 ke 2025 lalu dibandingkan dengan data nyata. Jika hasil simulasi menyimpang jauh, ada yang salah di building block atau di data.

## 2. Ide utama

**Data dunia awal adalah isi (content), bukan kode.** Semua yang dikumpulkan di sini hanyalah nilai awal untuk stok, daftar resep yang tersedia, definisi kelompok sosial, tautan jaringan, dan bobot kekuasaan. Tidak ada aturan khusus "Amerika Serikat selalu kuat". Amerika kuat karena stok industri, teknologi, dan militernya besar pada tahun 2000; Somalia rapuh karena kapasitas negaranya kecil dan kelompok-kelompoknya terpecah.

Prinsipnya:
- Satu skema data yang sama untuk semua negara (190-an entitas). Perbedaan hanya pada nilai.
- Data mentah dikumpulkan dari sumber terbuka, dinormalisasi, lalu dikonversi ke stok dan parameter building block lewat satu langkah "impor" yang bisa diulang (supaya revisi data tidak memaksa menulis ulang apa pun).
- Bagian yang tidak ada datanya diisi estimasi yang ditandai jelas sebagai estimasi, bukan seolah-olah fakta.

## 3. Konsep & elemen

### 3.1 Sumber peta

- Garis batas negara diambil dari **Natural Earth admin-0 (negara) dan admin-1 (provinsi, D-101)** (domain publik, boleh dipakai komersial tanpa atribusi wajib; atribusi tetap sopan). **[USULAN, kuat]**
- Natural Earth menggambarkan batas dunia saat ini (versi terbaru), bukan batas tahun 2000. Maka perlu langkah koreksi manual.
- Geografi fisik (medan, pantai, laut) diambil dari data elevasi dan batimetri (DEM) berlisensi domain publik/terbuka (kandidat dan lisensi dicatat saat dipilih, seperti 3.8) agar peta 2.5D mengikuti bumi nyata (D-125). Resolusi dan sumber persis ditentukan saat Fase 3 **[USULAN]**.
- Peta diolah offline menjadi tekstur ID negara (detail ada di [14-roadmap](14-roadmap.md)). Simulasi tidak bergantung pada format gambar; ia hanya butuh daftar negara, tetangga (adjacency), dan atribut tiap negara.

### 3.2 Koreksi perbatasan untuk tahun 2000

Perbatasan masa kini berbeda dengan 2000. Daftar yang harus diperiksa satu per satu (contoh, bukan daftar lengkap):
- Serbia dan Montenegro masih satu negara (Republik Federal Yugoslavia), jadi dua entitas masa kini digabung.
- Kosovo belum merdeka; ia bagian dari Serbia di bawah administrasi internasional.
- Sudan belum terpecah; Sudan Selatan belum ada.
- Timor Leste berada di bawah administrasi transisi PBB, belum negara berdaulat penuh.
- Perlu juga diperiksa: wilayah yang statusnya berubah atau disengketakan sejak 2000 (misalnya perubahan wilayah di Eropa Timur dan Kaukasus, status wilayah sengketa), nama negara yang berubah, dan wilayah dependen/koloni yang statusnya berubah.
- Prinsip: yang dipakai adalah kontrol de facto dan status resmi pada awal tahun 2000, dengan wilayah sengketa ditandai sebagai sengketa (ini bahan casus belli, lihat [08](08-war.md)).
- Pekerjaan koreksi ini dikerjakan satu kali sebagai dataset sendiri ("patch 2000") di atas peta Natural Earth, terpisah dari data mentahnya, agar bisa diaudit dan diperbaiki.

### 3.3 Tingkat detail peta **[DISEPAKATI, D-96; menggantikan D-89]**

- Entitas politik dasar tetap negara (~190 pada data nyata, 3 fiktif (D-112) di prototipe), tetapi setiap negara dibagi menjadi **provinsi**; minimal, pendudukan dilacak per provinsi **[DISEPAKATI, D-96]**.
- Provinsi adalah lapisan wilayah TIPIS, bukan lapisan simulasi: ekonomi, populasi, kelompok sosial, dan Stabilitas tetap per negara; provinsi hanya menyatakan sebaran geografisnya (3.5) **[DISEPAKATI, D-97]**. Provinsi tidak pernah dikelola satu per satu (tanpa bangunan, kebijakan, atau pajak per provinsi); pemain berurusan dengan provinsi hanya saat perang dan damai **[DISEPAKATI, D-104]**.
- Pendudukan, separatisme, dan penyerahan wilayah memindahkan provinsi bernama **[DISEPAKATI, D-100]**.
- **Granularitas menengah [DISEPAKATI, D-104]:** data admin-1 diambil, unit kecil DIGABUNG; jumlah provinsi per negara sebanding dengan luas dan populasi, dengan batas bawah dan batas atas per negara (ditetapkan kemudian, tanpa angka di dokumen). Terlalu sedikit membuat perang kasar; terlalu banyak membuat perang lambat, AI berat, dan mikromanajemen. Batas admin-1 masa kini dikoreksi ke tahun 2000 lewat "patch 2000" (3.1).

### 3.4 Data per negara yang harus dikumpulkan

Kategori (apa yang dikumpulkan, bukan nilainya):

**Demografi**
- Populasi total dan struktur umur (anak, usia kerja, lansia).
- Tingkat kelahiran dan kematian, harapan hidup, tingkat urbanisasi.
- Tingkat pendidikan (melek huruf, tahun sekolah, akses pendidikan tinggi).
- Komposisi etnis, bahasa, dan agama per negara pada 2000 (sebaran dan tingkat keberagaman/keterbelahan); dipakai sebagai modifier (D-86), bukan kelompok sosial.
- Diaspora dan arus migrasi utama.

**Ekonomi**
- GDP dan GDP per kapita (sebagai pembanding kalibrasi, bukan sebagai stok yang dipaksakan; GDP di game muncul dari jumlah output sektor).
- Pangsa sektor (pertanian, pertambangan, energi, manufaktur, konstruksi, jasa, dsb.).
- Tenaga kerja per sektor, tingkat pengangguran, ketimpangan (Gini atau sejenis).
- Perdagangan: ekspor dan impor utama, mitra utama, ketergantungan komoditas.
- Investasi asing, cadangan devisa, nilai tukar dan rezim moneter.
- Inflasi, suku bunga kebijakan, kondisi bank sentral.

**Keuangan negara**
- Pendapatan menurut jenis (pajak penghasilan, korporasi, pertambahan nilai, bea, royalti, BUMN).
- Belanja menurut pos (kesehatan, pendidikan, militer, infrastruktur, subsidi, pensiun, bunga utang).
- Defisit/surplus, utang publik dan komposisinya (dalam negeri / luar negeri, jangka pendek / panjang), siapa kreditur.

**Sumber daya dan geografi**
- Cadangan dan produksi: minyak, gas, batu bara, uranium, mineral industri (besi, tembaga, bauksit), mineral strategis (nikel, litium, tanah jarang), lahan pertanian, perikanan, hutan, air tawar.
- Potensi energi terbarukan menurut geografi (matahari, angin, air).
- Garis lintang/iklim, garis pantai, pelabuhan, akses laut, pegunungan, gurun (untuk medan dan pertanian).
- Kerentanan iklim awal (rawan kekeringan, banjir, kenaikan laut).

**Infrastruktur**
- Jalan, rel, pelabuhan, jaringan listrik, air bersih, internet/telekomunikasi tahun 2000 (masih rendah di banyak negara, dan itu penting).

**Politik**
- Posisi awal pada spektrum Arah Negara (Demokratis ↔ Otoriter), stabilitas, kapasitas negara, tingkat korupsi.
- Kekuatan awal empat kelompok sosial (Pekerja, Kelas menengah, Elite/bisnis, Militer); partai tidak dimodelkan, bukan nama partai nyata (lihat 3.6).
- Hubungan sipil-militer, gerakan separatis dan konflik internal yang sedang berjalan.

**Militer**
- Jumlah pasukan aktif dan cadangan, anggaran, kualitas peralatan (generasi), pasukan matra (darat/udara/laut).
- Status nuklir dan senjata pemusnah massal.
- Pangkalan asing, pakta pertahanan.

**Teknologi**
- Tingkat teknologi awal per cabang (energi, komputasi, bioteknologi, industri, pertanian, militer, ruang angkasa), lihat [09](09-research-tech.md). AS, Jepang, dan Eropa di depan; sebagian besar dunia tertinggal.
- Kapasitas riset: peneliti, universitas, anggaran riset.

**Hubungan dan keanggotaan**
- Lihat 3.7.

### 3.5 Data wilayah: negara dan provinsi **[DISEPAKATI, D-96, D-97, D-104]**

Atribut agregat per negara (simulasi tetap di sini):
- Populasi dan struktur umur kasar; komposisi etnis/agama/bahasa sebagai modifier (D-86).
- Sumber daya (cadangan, lahan, air), pelabuhan, infrastruktur; output sektor.
- Tetangga negara, iklim/lintang.

Atribut per provinsi **[DISEPAKATI, D-97]** (hanya sebaran total negara, bukan simulasi sendiri):
- Pangsa populasi negara; pangsa sumber daya/cadangan (D-90); medan; pesisir atau bukan; komposisi etnis/agama (D-86).
- Ketetanggaan dengan provinsi lain, juga lintas perbatasan (dasar front perang, D-98).
- Pemilik (kepemilikan) dan penduduk/pengendali (kontrol) — kontrol berbeda dari kepemilikan, penting saat perang **[D-96, D-99]**.
- Beberapa "wilayah khusus" (mis. wilayah sengketa, enklave) ditandai sebagai provinsi khusus.

### 3.6 Pemimpin: usulan fiktif

- **[USULAN, belum dikonfirmasi pengguna]** Negara nyata, tetapi pemimpin dan tokoh dibuat fiktif dan dihasilkan secara procedural sejak awal.
- Alasan:
  - Dalam game, pemain boleh memulai perang atau menjatuhkan rezim lawan. Menaruh tokoh nyata yang masih hidup dalam skenario itu berisiko secara hukum (pencemaran nama, hak publisitas) dan etika.
  - Konsisten dengan prinsip "dunia menyimpang dari hari pertama": tokoh nyata akan terasa salah begitu sejarah menyimpang.
  - Pemimpin fiktif bisa dihasilkan dengan sifat (trait) yang konsisten dengan kondisi negaranya, sejalan dengan generator tokoh di masa depan ([12](12-procedural-future.md)).
- Yang tetap nyata: nama negara, budaya, bahasa, dan struktur kelembagaan sebagai data awal Arah Negara.
- Konsekuensi: tidak ada partai di sisi pemain; pemimpin berotasi dengan sifat dan agenda (lihat [07](07-politics-law.md) 3.2), bukan nama tokoh atau partai nyata. Hindari juga menyebut organisasi teror/kelompok bersenjata nyata sebagai tokoh bermain; gunakan arketipe.
- Pertanyaan terbuka: seberapa jauh tokoh sejarah (masa lalu, bukan 2000) boleh muncul dalam teks flavour.

### 3.7 Keanggotaan dan hubungan tahun 2000

Data jaringan (building block 7):
- Keanggotaan organisasi: PBB termasuk anggota tetap Dewan Keamanan dan hak veto, NATO, Uni Eropa (keanggotaan dan masa-transisi tahun 2000), ASEAN, OPEC, organisasi perdagangan, blok regional lain.
- Aliansi militer dan perjanjian keamanan, pangkalan asing.
- Organisasi internasional awal 2000 (badan global, aliansi, blok ekonomi, kartel, lembaga keuangan, badan kerja sama) adalah data keanggotaan awal yang kemudian bergerak procedural: anggota bertambah/berkurang, organisasi pecah atau bubar, organisasi baru lahir (D-84; [11](11-actors-decisions.md) 3.12). Nama pada 2000 memakai nama ASLI (PBB, NATO, Uni Eropa, ASEAN, OPEC, dst.; D-88); organisasi yang terbentuk kemudian memakai nama generik/procedural; lembaga pemberi pinjaman tetap fiktif (D-63) sebagai pengecualian.
- Hubungan bilateral: sekutu, rival, musuh, sejarah sengketa.
- Konflik yang sedang berjalan pada awal 2000 (perang saudara, sengketa perbatasan, pendudukan) dan misi PBB aktif.
- Sanksi yang sedang berlaku, rezim non-proliferasi, perjanjian perdagangan.
- Ketergantungan: siapa pemasok energi/pangan siapa; utang antarnegara.

Setiap hubungan dimodelkan sebagai tautan dengan atribut (kepercayaan, ketergantungan, perjanjian), bukan teks.

**Hubungan awal dari data [DISEPAKATI, D-158].** Hubungan bilateral awal tahun 2000 diisi dari data, bukan ditulis tangan: dasarnya kesamaan suara Sidang Umum PBB, ditambah aliansi dan keanggotaan organisasi, dikurangi daftar pendek permusuhan terkenal; hasilnya tampil di mode peta Hubungan. Dataset yang lisensinya melarang penggunaan komersial tidak dipakai. Rincian sumber dan alasannya ada di D-158.

### 3.8 Sumber data dan peringatan lisensi

- Kandidat sumber: World Bank (indikator ekonomi, demografi, sektor), PBB (proyeksi dan data populasi), badan statistik energi dan pangan internasional, data militer terbuka, indeks demokrasi/tata kelola yang terbuka, dan Natural Earth untuk peta.
- **World Bank** memakai CC BY 4.0: boleh dipakai komersial **dengan atribusi wajib**; atribusi harus ditampilkan di game (layar kredit/dokumentasi).
- **Periksa lisensi setiap dataset.** Sebagian dataset akademik atau indeks swasta melarang penggunaan komersial atau redistribusi. Bila lisensinya tidak jelas, jangan dipakai; cari alternatif atau estimasi sendiri.
- Simpan catatan provenance untuk setiap kolom data: dari mana, tahun berapa, lisensi apa, perlu atribusi atau tidak. **[USULAN]** satu berkas daftar sumber terpisah yang diperbarui bersama data.
- Data tahun 2000 sering tidak lengkap atau tidak konsisten antar-sumber; aturan: pilih satu sumber utama per kolom, catat jika diestimasi, dan jangan menyembunyikan ketidakpastian.
- Statistik spesifik sengaja tidak ditulis di dokumen ini; dikumpulkan dan diverifikasi dari sumber saat fase data.

### 3.9 Ide kalibrasi: 2000→2025

- Jalankan simulasi tanpa pemain (semua negara dikendalikan AI) dari 2000 sampai 2025, lalu bandingkan arah dan besaran umum dengan data nyata 2025: populasi, struktur umur, pertumbuhan ekonomi, pergeseran sektor, harga energi, urbanisasi, emisi.
- Tujuan bukan meniru sejarah persis (dunia memang harus menyimpang), melainkan memastikan simulasi tidak liar: tidak runtuh atau meledak dalam dua dekade tanpa sebab.
- Hasil kalibrasi dipakai untuk menyetel parameter building block (di fase setelah prototipe; lihat [13](13-prototype-plan.md)).
- Risiko: overfitting ke sejarah. Jaga dengan membandingkan statistik agregat, bukan peristiwa tunggal.

## 4. Bagaimana dibangun dari building block

Bagian terpenting. Tidak ada tipe data khusus "data dunia"; semuanya dipetakan ke 8 building block ([02](02-building-blocks.md)).

| Data tahun 2000 | Menjadi apa | Building block |
|---|---|---|
| Populasi dan struktur umur kasar; etnis/agama sebagai atribut komposisi negara | Stok populasi agregat per negara (atribut komposisi per negara sebagai modifier, D-86) | 1 Stok |
| Uang, utang, cadangan devisa | Stok uang dan utang (per negara, per kelompok, per perusahaan) | 1 |
| Cadangan minyak, mineral, lahan, air | Stok cadangan per negara (menyusut lewat resep ekstraksi, D-90) | 1 |
| Kapasitas pabrik, infrastruktur, pasukan, senjata | Stok modal fisik dan militer | 1 |
| CO₂ atmosfer, suhu awal | Stok global | 1 |
| Pangsa sektor dan tenaga kerja | Resep sektor aktif + stok pekerja yang dialokasikan | 2 Resep |
| Teknologi awal per cabang | Paket modifier aktif + resep yang terbuka | 2, 4 |
| Struktur pendidikan dan kualitas universitas | Modifier produktivitas dan laju riset | 4 |
| Posisi pada spektrum Demokratis ↔ Otoriter | Titik awal Arah Negara yang menentukan bobot kekuasaan | 5 Kekuasaan |
| Ukuran dan kondisi empat kelompok (Pekerja, Kelas menengah, Elite/bisnis, Militer) | Definisi kelompok sosial dan bobot kebutuhannya | 3 Kebutuhan |
| Kekayaan, organisasi, senjata kelompok | Komponen bobot kekuasaan tiap kelompok | 5 |
| Kepuasan awal (harapan vs kenyataan) | Nilai awal harapan dan kepuasan per kelompok | 3 |
| Hukum yang berlaku 2000 (pajak, hak, wajib militer, dsb.) | Paket modifier hukum yang sudah aktif | 4 |
| Negara, perusahaan, aktor non-negara | Aktor dengan mesin keputusan yang sama | 6 Aktor |
| Pemimpin fiktif | Sifat (modifier kecil) dan agenda; berotasi otomatis | 4, 6 |
| Tetangga, jalur dagang, aliansi, keanggotaan blok | Tautan jaringan antarnegara | 7 Jaringan |
| Pangkalan, jalur logistik, kabel, jalur migrasi | Tautan jaringan bertipe | 7 |
| Harga awal komoditas dan nilai tukar | Harga awal per barang di pasar global | 8 Harga |
| Probabilitas awal konflik/krisis/keruntuhan | Tidak ditulis; muncul dari kondisi (Stabilitas, kekuasaan, senjata) | 8 Probabilitas |

Poin penting:
- **Bobot kekuasaan** awal tiap kelompok dihitung dari data (jumlah, kekayaan, organisasi, senjata), bukan ditulis tangan sebagai "kelompok A kuat".
- **Arah Negara** hanya memilih bobot mana yang menentukan Stabilitas dan modal politik (Pekerja/Kelas menengah vs Elite/Militer). Negara lebih demokratis dan lebih otoriter memakai mesin sama.
- **Hukum 2000** diberlakukan sebagai modifier yang sudah aktif, sehingga kepuasan awal sudah mencerminkan hukum itu.
- **Konflik sedang berjalan** bukan skrip; ia ditulis sebagai keadaan awal (pasukan dan wilayah dikuasai pihak tertentu, tautan permusuhan) lalu dijalankan oleh mesin yang sama.
- **GDP** bukan input; ia dihitung dari output sektor. Data GDP nyata dipakai untuk memeriksa dan mengkalibrasi stok sektor awal.

## 5. Keterhubungan dengan sistem lain

- [05 Ekonomi](05-economy-resources.md): stok sektor, harga awal, cadangan, keuangan negara berasal dari dataset ini.
- [06 Populasi](06-population-society.md): struktur umur, etnis, agama, kelompok sosial awal.
- [07 Politik & hukum](07-politics-law.md): posisi awal Arah Negara, kebijakan awal, kapasitas negara, korupsi.
- [08 Perang](08-war.md): pasukan, nuklir, sengketa perbatasan, konflik yang sedang berjalan.
- [09 Riset](09-research-tech.md): tingkat teknologi awal dan kapasitas riset.
- [11 Aktor](11-actors-decisions.md): pemimpin fiktif dan aktor awal.
- [12 Masa depan procedural](12-procedural-future.md): tempat dunia mulai menyimpang; seed menentukan.
- [13 Prototipe](13-prototype-plan.md): prototipe memakai negara fiktif, data nyata menunggu.

## 6. Perubahan jangka panjang 2000→2500

- Data 2000 hanya berlaku pada tick pertama; sesudah itu simulasi memegang kendali. Tidak ada lagi "data resmi" setelahnya, kecuali jika kelak ada mode tantangan dengan titik awal lain (misalnya tahun 2025) dari dataset serupa. **[USULAN, belum dibahas]**
- Peta politik berubah: negara baru lahir dari separatisme, ada penggabungan, kolaps, dan serikat lintas-negara. Karena itu entitas negara harus bisa lahir, pecah, dan bergabung sebagai data (lihat 3.3, D-100).
- Keanggotaan dan hubungan berubah mengikuti kondisi, tidak statis.
- Hubungan antara data nyata dan hasil simulasi makin longgar; wajar dan diinginkan.

## 7. Masuk prototipe?

- **Tidak.** Prototipe konsol C# memakai tiga negara fiktif dengan beberapa stok, resep, dan kebutuhan ([13](13-prototype-plan.md)). Data nyata, peta, dan Unity baru dikerjakan setelah fondasi emergen terbukti. **[DISEPAKATI]**
- Yang boleh disiapkan lebih awal: skema data (bentuk tabel impor) dan daftar sumber/lisensi, supaya ketika dataset dikumpulkan tidak perlu mendesain ulang.
- Setelah prototipe: mulai dari subset kecil negara nyata, lalu dilebarkan; validasi kalibrasi 2000→2025 menjadi syarat sebelum konten dunia penuh dibangun.

## 8. Pertanyaan terbuka

1. Setuju pemimpin fiktif? Bagaimana dengan tokoh sejarah di teks flavour?
2. Bagaimana menangani wilayah yang statusnya ambigu pada 2000 (sengketa, protektorat, wilayah dependen)? Entitas sendiri atau bagian negara induk?
3. Sumber data mana yang lisensinya jelas boleh komersial? Perlu audit lisensi sebelum fase data.
4. Bagaimana menyusun data negara yang tidak tersedia (estimasi turunan)? Seberapa besar ketidakpastian yang bisa diterima?
5. Apakah akan ada skenario awal lain selain 2000 di masa depan?
6. Seberapa dalam data teknologi awal per negara? (Satu tingkat per cabang, atau per sub-teknologi?)
7. Perlu aturan khusus untuk entitas non-negara (misalnya organisasi internasional, kelompok bersenjata) sejak 2000?
8. Etnis/agama per negara dipakai sebagai modifier (D-86); seberapa halus datanya?
