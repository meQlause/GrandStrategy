# 06 — Populasi & Masyarakat

Tujuan dokumen: menjelaskan demografi agregat, empat kelompok sosial, kebutuhan dan kepuasan, Stabilitas dan konsekuensinya, serta unsur sosial (kejahatan, ketimpangan, media, nasionalisme, kesehatan, infrastruktur).

Status: Draft konsep — belum ada kalkulasi, tanpa angka yang akan disetel.

Dokumen terkait: [Vision](00-vision.md) · [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Data dunia 2000](04-world-data-2000.md) · [Ekonomi & sumber daya](05-economy-resources.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset & teknologi](09-research-tech.md) · [AI sebagai teknologi](10-ai-technology.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Rencana prototipe](13-prototype-plan.md)

---

## 1. Tujuan

- Penduduk adalah sumber tenaga kerja, pasukan, pajak, dan sekaligus sumber tekanan politik. Tanpa penduduk yang hidup, bereaksi, dan berubah, perang, kebijakan, dan keruntuhan negara tidak punya alasan.
- Sistem ini adalah jembatan antara ekonomi/kebijakan/perang (yang mengubah kondisi) dan politik (yang bereaksi terhadap kondisi). Perubahan kondisi menjadi kepuasan; kepuasan menjadi Stabilitas; Stabilitas menjadi modifier pada seluruh negara. Pemain tidak mengelola protes atau pemilu: ia melihat angka Stabilitas dan tooltip "mengapa" (D-66).
- Harus tahan 500 tahun: penduduk tidak boleh selalu puas, dan tidak boleh selalu marah. Sederhana di tampilan, dalam di perhitungan.

## 2. Ide utama

**Penduduk dibagi menjadi empat kelompok yang hanya berbeda pada bobot kebutuhan.** **[DISEPAKATI, D-71]** Satu mesin untuk semua kelompok. Setiap kelompok punya jumlah, kekayaan, organisasi, dan senjata (kekuasaan), serta bobot atas kebutuhan: pangan, energi, barang, pekerjaan, keamanan, kebebasan, identitas, dst.

Kepuasan = seberapa terpenuhi kebutuhan dibandingkan **harapan**. Harapan perlahan naik mengikuti kondisi nyata, sehingga setelah kondisi membaik, ukuran "cukup" ikut naik. Ini mencegah kepuasan 100% permanen selama 500 tahun dan menjelaskan "harapan yang terus meningkat". **[DISEPAKATI sebagai arah]**

Kepuasan tiap kelompok, ditimbang kekuasaannya, menjadi satu indikator **Stabilitas** yang memengaruhi negara lewat modifier bertingkat (3.4). Tidak ada aturan "kelompok X marah karena Y"; ketidakpuasan muncul dari selisih kebutuhan terhadap kenyataan.

## 3. Konsep & elemen

### 3.1 Demografi **[DISEPAKATI, D-73]**

Per negara, dengan beberapa angka agregat (bukan per kelompok umur per wilayah):
- **Struktur umur kasar:** anak-anak, usia kerja, lansia, cukup untuk menghitung penuaan dan pensiun. Penduduk berpindah antar-kelompok seiring waktu (tick tahunan, lihat [03](03-time.md)).
- **Kelahiran:** dipengaruhi kekayaan, kesehatan, pendidikan (terutama perempuan), urbanisasi, kebijakan keluarga, ekspektasi masa depan.
- **Kematian:** dipengaruhi kesehatan, pangan, perang, bencana, pandemi.
- **Urbanisasi:** agregat per negara; memengaruhi fertilitas dan kebutuhan.
- **Migrasi:**
  - Internasional **[DISEPAKATI, D-127]:** emigran tidak lenyap, mereka pindah ke negara lain. Dorong: miskin, tidak stabil, minim pekerjaan (kebutuhan Pekerja tak terpenuhi, Stabilitas rendah, 3.4). Tarik: taraf hidup, stabilitas, pekerjaan, jarak, dan hubungan bilateral yang lebih baik (blok 7, D-126). Muncul dari block yang ada (kebutuhan, jaringan, harga/upah), tanpa gelombang berskrip.
  - Dampak: negara penerima mendapat tenaga kerja (penawaran tenaga kerja, tekanan upah/pekerjaan) dan, bila arus besar relatif terhadap populasi, sebagian Pekerja tidak puas lewat kebutuhan; negara asal kehilangan pekerja dan orang terdidik (brain drain, D-40). Jangka panjang negara penerima makin multietnis (komposisi etnis sebagai modifier; pendatang berbudaya berbeda berintegrasi lebih lambat, D-86). Negara kaya berfertilitas rendah dapat menutup penuaan lewat imigrasi dengan biaya sosial; tidak ada strategi dominan (D-65).
  - Tuas pemain: **Kebijakan imigrasi** per negara, tiga tingkat Tertutup / Selektif / Terbuka (pola D-124; Selektif mengutamakan migran terdidik); AI memakainya lewat mesin keputusan biasa. Arus besar masuk kronik beserta sebabnya.
  - Pengungsi: dipicu perang, kelaparan, bencana, atau iklim; mengalir lewat tetangga memakai mekanisme migrasi yang sama **[DISEPAKATI, pengguna 2026-12-06]**; menimbulkan beban di negara penerima.
- **Pendidikan:** meningkatkan produktivitas dan kemampuan riset; efek lambat (dekade). Tuas anggaran pendidikan → stok terdidik → stok peneliti, yang menjadi pembatas utama laju riset **[DISEPAKATI, D-133]** ([09](09-research-tech.md) 3.1).
- **Penuaan:** proporsi lansia naik → beban pensiun dan kesehatan naik, tenaga kerja turun, pembayar pajak berkurang (defisit struktural, lihat [05](05-economy-resources.md)). Dampaknya pada kebijakan dan anggaran emergen.
- Etnis, bahasa, agama diperlakukan sebagai atribut komposisi wilayah/negara yang bekerja sebagai MODIFIER (D-86; Stabilitas, hubungan antarnegara, integrasi migrasi, reaksi kebijakan, separatisme, perang; lihat 3.4), bukan kelompok sosial tersendiri.
- Fertilitas rendah jangka panjang dan penyusutan populasi diharapkan muncul pada banyak negara (lihat bagian 6).
- **Transisi demografi [DISEPAKATI, D-115]:** kelahiran = dasar x efek biaya hidup x efek pendidikan/kemakmuran. Pendidikan dan kemakmuran naik → kelahiran turun, sehingga negara kaya mendatar atau menyusut dan negara miskin bisa tumbuh. Tekanan biaya hidup tinggi juga menekan kelahiran, tetapi negara sangat miskin tetap bisa beranak banyak karena pendidikan rendah menjaga fertilitas tinggi walau ada tekanan biaya. Kematian menanggapi kekurangan pangan dan belanja kesehatan. Semuanya modifier pada stok penduduk, bukan aturan khusus.
- **Umur, kematian, dan rumah kosong [USULAN, D-173]:** jumlah kematian dihitung dari susunan umur, sehingga negara yang menua menyusut lebih cepat dan lansia tidak menumpuk tanpa batas. Usia kerja terbagi dua, muda dan menjelang pensiun, jadi negara muda baru menua setelah generasinya sampai di sana. Saat penduduk menyusut, rumah, sekolah, dan lahan yang ditinggalkan membuat punya anak lebih mudah; saat pendatang mengisinya, dorongan itu hilang. Akibatnya penduduk negara kaya turun lalu mendatar, bukan menuju nol.
- **Biaya hidup [DISEPAKATI, D-115]:** metrik generik per negara = porsi pendapatan rumah tangga yang habis untuk kebutuhan pokok (pangan, energi; kebutuhan mana yang tergolong pokok adalah data). Dihitung dari harga dan pendapatan ([05](05-economy-resources.md) 3.7), bukan diatur langsung. Terinspirasi genre, tetapi sistem dan nama milik sendiri.
- **Profil penduduk per provinsi [DISEPAKATI, D-146]:** lapisan tipis enam indikator tahunan per provinsi tanpa sub-simulasi pasar (menghormati D-97 dan D-135): `edukasi`, `pendapatan`, `kesehatan`, `urbanisasi`, `usia_muda` (masing-masing lima tingkat diskret di tampilan), serta `integrasi` (tiga tahap: Terasing / Masa Integrasi / Wilayah Inti) dan satu label ringkas **Kelas Provinsi** (empat tingkat: Tertinggal / Berkembang / Maju / Megapolitan). Kelas yang tampil di layar dan peta dihitung dari pendapatan dolar (D-165). Enam indikator ini mengalir sebagai modifier ke pertumbuhan ekonomi, jumlah peneliti (D-133), kolam rekrutmen & kecocokan doktrin `massal` vs `unggul` (D-117), demografi/migrasi internal (D-142), serta penyatuan permanen provinsi aneksasi lewat kebijakan integrasi per provinsi (D-145). Semua ambang dan kurva hidup di `data/*/*.json` (D-111).

### 3.2 Kelompok sosial **[DISEPAKATI, D-71]**

Empat kelompok (menggantikan sembilan di D-25; pertanyaan 9 vs 4–5 terjawab):

| Kelompok | Peduli pada | Bila puas | Bila tidak puas |
|---|---|---|---|
| Pekerja | pekerjaan, upah, harga barang pokok, kesejahteraan | produktivitas, tenaga kerja, penerimaan wajib militer | produktivitas turun, emigrasi |
| Kelas menengah | pajak, pendidikan, kesehatan, kebebasan | riset/inovasi, kepatuhan pajak, kewirausahaan | brain drain, kebocoran pajak |
| Elite/bisnis | pajak korporasi, regulasi, stabilitas, properti | investasi, modal, investasi asing | pelarian modal, investasi turun |
| Militer | anggaran militer, gaji, gengsi, perang yang masuk akal | moral tempur, efisiensi militer | moral dan efisiensi turun; pada tingkat ekstrem bisa memihak satu faksi dalam perang saudara |

Hal penting:
- Daftar ini adalah **data**, bukan kode; kelompok baru bisa ditambah di era masa depan (mis. pekerja platform/robotik).
- Tiap kelompok memiliki bobot kebutuhan, jumlah, kekayaan, organisasi, dan senjata (komponen kekuasaan, building block 5).
- **Bobot kekuasaan** tiap kelompok dalam Stabilitas berasal dari **Arah Negara** ([07](07-politics-law.md) 3.1): lebih demokratis → Pekerja dan Kelas menengah lebih berbobot; lebih otoriter → Elite/bisnis dan Militer.
- Kelompok adalah pembagian agregat, bukan penduduk terpisah per wilayah.

### 3.3 Kebutuhan, kepuasan, harapan

Jenis kebutuhan **[USULAN]**: pangan, energi, barang/konsumsi, pekerjaan, keamanan, kebebasan, identitas; tambahan nanti: kesehatan, pendidikan, lingkungan, status.
- Kebutuhan terpenuhi dari stok dan layanan yang diterima kelompok (pangan dari pasar, pekerjaan dari resep sektor, keamanan dari kapasitas negara dan konflik, kebebasan dari hukum, identitas dari kebijakan/budaya).
- **Kepuasan** = tingkat pemenuhan relatif terhadap **harapan**.
- **Harapan** bergerak lambat mengikuti kondisi nyata, kondisi tetangga/dunia (informasi media), dan generasi (generasi baru tumbuh dengan standar yang berbeda).
- Efek: kondisi membaik lalu stabil → harapan menyusul → kepuasan kembali turun; kondisi memburuk tiba-tiba → kepuasan turun tajam lebih dari penurunan absolut. Itu sebabnya krisis setelah masa makmur sering lebih berbahaya.
- Kepuasan dapat dibaca per kelompok dan per negara, dan dibandingkan dengan kekuasaan kelompok itu.
- **Taraf hidup [DISEPAKATI, D-115]:** kepuasan juga berasal dari konsumsi per kapita dibanding harapan kelompok yang bergeser pelan, TIDAK dibatasi di tingkat subsisten. Kebutuhan subsisten (pangan, energi) tetap lantai yang sangat menyakitkan bila kurang. Tiap kelompok menimbang taraf hidup vs subsisten berbeda (bobot = data).
- **Rantai emergen:** harga pangan/energi naik (kelak lewat dagang/embargo) → biaya hidup naik → kelahiran turun dan sisa pendapatan untuk konsumsi lain turun → taraf hidup turun → kepuasan turun → Stabilitas (3.4).

### 3.4 Stabilitas dan konsekuensinya **[DISEPAKATI, D-70]**

Satu indikator **Stabilitas**: kepuasan tiap kelompok ditimbang kekuasaan kelompok itu (bobot dari Arah Negara). Stabilitas adalah laporan hasil hitungan, bukan tombol. Konsekuensinya berupa **modifier bertingkat**, bukan event dan bukan tangga protes:

1. Produktivitas turun.
2. Kebocoran pajak naik (kepatuhan turun).
3. Riset melambat.
4. Brain drain dan emigrasi.
5. Rekrutmen militer sulit.
6. **Tingkat ekstrem, SANGAT LANGKA:** separatisme regional, perang saudara, atau runtuhnya negara. Tingkat ini dipertahankan sebagai rem anti-snowball (negara besar bisa pecah dari dalam, [12](12-procedural-future.md)); pemicunya angka (Stabilitas sangat rendah lama, wilayah beridentitas kuat, rezim lemah, atau negara bangkrut yang tidak lagi membayar tentaranya; D-166), bukan skrip.

Prinsip:
- Tidak ada protes, mogok, atau kerusuhan sebagai kejadian; tidak ada kudeta atau revolusi yang menukar sistem pemerintahan.
- Tooltip Stabilitas menunjukkan kelompok mana yang menariknya turun dan mengapa (kebutuhan yang tak terpenuhi), serta modifier tingkat mana yang aktif.
- Pemulihan: kebijakan yang memperbaiki kebutuhan, atau represi; represi menjaga Stabilitas jangka pendek tetapi menggeser Arah Negara ke otoriter dan menggerus kebebasan (biaya jangka panjang: brain drain, harapan tertahan).
- Separatisme muncul ketika kelompok etnis/regional terkonsentrasi di suatu wilayah (provinsi tertentu membentuk negara baru; D-100) dan Stabilitas serta otonomi/identitas sangat buruk.
- **Etnis dan agama [DISEPAKATI, D-86]:** perannya lebih besar daripada sekadar separatisme, tetapi HANYA sebagai MODIFIER. Bukan kelompok sosial (tetap empat, D-71), bukan kebutuhan tersendiri, dan tidak membuat event atau mekanik sendiri. Komposisi etnis/agama per wilayah dan negara adalah atribut yang menempel pada perhitungan yang sudah ada. Contoh efek (kualitatif): (1) Stabilitas: wilayah beragam atau terbelah lebih peka saat kepuasan turun; (2) hubungan antarnegara: kesamaan agama/etnis menaikkan afinitas, perbedaan menambah gesekan ([11](11-actors-decisions.md)); (3) afinitas dagang dan diplomatik dengan diaspora; (4) integrasi migrasi: pendatang berbudaya berbeda berintegrasi lebih lambat; (5) reaksi terhadap kebijakan dan teknologi: mis. kebijakan kloning atau rekayasa genetika menekan Stabilitas lebih besar pada penduduk yang sangat religius ([09](09-research-tech.md) 3.8); (6) separatisme tetap berlaku, kini hanya satu dari beberapa efek; (7) perang: casus belli melindungi minoritas sekerabat dan perlawanan pendudukan lebih kuat bila etnis/agama berbeda ([08](08-war.md)). Komposisi bergeser pelan selama 500 tahun lewat migrasi dan pergeseran budaya.
- **Penjatahan dan kelaparan [D-80]:** saat cadangan nasional ([05](05-economy-resources.md) 3.13) menipis, penjatahan menurunkan kepuasan dan Stabilitas; saat habis, kelaparan/pemadaman menimbulkan korban jiwa, emigrasi, dan produksi runtuh.
- Negara NPC memakai aturan yang persis sama (D-70).

### 3.5 Kejahatan

- Kejahatan muncul dari kombinasi kemiskinan, pengangguran, ketimpangan, lemahnya negara, dan peluang (perdagangan gelap, pasar ilegal).
- Negara menanggapi lewat polisi, hukum, pendidikan, atau pelonggaran regulasi; setiap pilihan mengubah kebutuhan kelompok (keamanan vs kebebasan).
- Kejahatan terorganisasi dapat menjadi aktor sendiri (menguasai wilayah, menyuap, memengaruhi korupsi; terhubung ke [07](07-politics-law.md) dan [11](11-actors-decisions.md)).

### 3.6 Ketimpangan

- Ketimpangan adalah distribusi stok antara kelompok (dihitung, bukan variabel kendali); mempengaruhi kepuasan relatif, bobot kekuasaan (kekayaan membeli kekuasaan), dan stabilitas.
- Ketimpangan antar-wilayah menekan separatisme dan migrasi internal.
- Ketimpangan lintas-generasi (kepemilikan, pendidikan) menghasilkan kelas yang mapan.
- Lihat juga [05](05-economy-resources.md).

### 3.7 Media dan informasi

- Media adalah penyebar opini dan harapan lewat jaringan (building block 7): kondisi tetangga atau dunia memengaruhi harapan; propaganda mengubah persepsi kondisi.
- Kebebasan pers adalah hukum (modifier); penindasan media menurunkan kebutuhan kebebasan tetapi dapat menutupi ketidakpuasan sementara.
- Era internet/sosial → penyebaran cepat, polarisasi, harapan naik lebih cepat; era deepfake/AI → manipulasi opini ([10](10-ai-technology.md)).
- Media bukan aktor yang menulis cerita sendiri; ia adalah modifier pada kecepatan dan arah penyebaran sikap.

### 3.8 Nasionalisme dan identitas

- Identitas (etnis, agama, bahasa, bangsa) adalah kebutuhan sekaligus alat mobilisasi.
- Ancaman eksternal menaikkan kohesi (efek "bendera") sementara; kekalahan atau penghinaan membangkitkan revansisme; ketimpangan etnis memicu separatisme.
- Nasionalisme memengaruhi dukungan perang dan toleransi terhadap kerugian ([08](08-war.md)).
- Identitas bergeser seiring waktu: bahasa, budaya, dan identitas regional baru dapat lahir ([12](12-procedural-future.md)).

### 3.9 Kesehatan dan pandemi

- Kesehatan: kapasitas sistem kesehatan (stok layanan/infrastruktur), gizi, air bersih, harapan hidup. Mempengaruhi kematian, produktivitas, dan kepuasan.
- Pandemi: penyebaran lewat jaringan (perjalanan, perdagangan, kepadatan kota); dimulai secara procedural dari probabilitas kondisi (kepadatan, kontak hewan-manusia, bioteknologi berisiko), bukan dari skrip. Dampak: kematian, ekonomi, mobilitas, politik (karantina, hukum darurat).
- Tindakan negara (karantina, vaksin, anggaran kesehatan) adalah keputusan aktor dengan efek pada kebutuhan.
- Kerusakan bangunan/perumahan menurunkan kapasitas hunian dan memenuhi kebutuhan perumahan lebih buruk, sehingga mendorong migrasi dan pengungsi dalam dan antarnegara (D-127); RADIASI membuat provinsi sulit dihuni dan menambah penyakit (D-137). Sumber kerusakan: [08](08-war.md) 3.8, [12](12-procedural-future.md) 3.15; pemulihan: [05](05-economy-resources.md) 3.15.
- Teknologi (vaksin, rekayasa gen, perpanjangan hidup) mengubah profil kematian dan penuaan ([09](09-research-tech.md)).

### 3.10 Infrastruktur dalam peran sosial

- Jalan, rel, pelabuhan, jaringan listrik, air, internet: stok modal yang memengaruhi produktivitas sektor, logistik militer, akses layanan, dan harapan.
- Infrastruktur buruk menurunkan pemenuhan kebutuhan (air, listrik, informasi) secara langsung dan ekonomi tidak langsung.
- Infrastruktur kritis dapat menjadi target perang atau sabotase.
- Pembangunan infrastruktur adalah investasi dengan efek tertunda; hasilnya sering dinikmati pemimpin berikutnya (lihat agenda pemimpin di [07](07-politics-law.md)).

### 3.11 Model layanan sosial **[DISEPAKATI, D-61]**

Pilihan yang dipegang pemain (hukum = paket modifier; rincian sisi hukum di [07](07-politics-law.md) 3.14):
- **Kesehatan:** gratis universal (dibiayai negara) / asuransi wajib / swasta.
- **Pendidikan:** gratis sampai universitas / gratis sampai SMA / berbayar.
- **Pensiun:** negara / tabungan wajib / tidak ada.
- **Kesejahteraan:** tunjangan pengangguran, transfer tunai, UBI (era otomasi).

Rantai contoh, kesehatan gratis (emergen): Pekerja miskin dan lansia terlayani → harapan hidup naik → tenaga kerja lebih sehat; tetapi anggaran sangat besar → pajak naik atau utang naik → lansia hidup lebih lama sehingga biaya terus tumbuh → bila kapasitas rumah sakit kurang, muncul antrean → kepuasan turun lagi. Kapasitas layanan adalah stok (3.9); pilihan model hanya mengubah siapa yang menanggung biaya dan siapa yang terlayani.

## 4. Bagaimana dibangun dari building block

| Elemen sosial | Building block | Bagaimana |
|---|---|---|
| Populasi per negara (struktur umur kasar) dan empat kelompok sosial | 1 Stok | Stok agregat; transisi umur, kelahiran, kematian, migrasi = resep tahunan |
| Kelahiran dan kematian | 2 Resep + 8 Probabilitas | Resep demografi dipengaruhi modifier (kesehatan, kekayaan, pendidikan); kejadian acak lewat probabilitas dari kondisi |
| Pendidikan, urbanisasi | 2 Resep + 4 Modifier | Resep pendidikan (uang + guru → stok pendidikan); modifier produktivitas dan fertilitas |
| Kebutuhan, kepuasan, harapan | 3 Kebutuhan | Bobot per kelompok; harapan naik pelan terhadap kondisi |
| Hukum, teknologi, iklim yang mengubah hidup | 4 Modifier | Modifier pada kebutuhan dan resep; reaksi kelompok mengikuti efek, bukan tulisan tangan |
| Kekuatan kelompok | 5 Kekuasaan | Jumlah, kekayaan, organisasi, senjata |
| Stabilitas dan tingkat ekstrem | 5 Kekuasaan + 4 Modifier + 8 Probabilitas | Kepuasan × kekuasaan kelompok → Stabilitas; modifier bertingkat; peluang tingkat ekstrem dari angka |
| Pemberontak (tingkat ekstrem), kejahatan terorganisasi | 6 Aktor | Aktor dengan mesin keputusan yang sama |
| Migrasi, pengungsi, difusi budaya/bahasa/ide, pandemi, media | 7 Jaringan | Penyebaran lewat tautan wilayah/negara; kecepatan dan arah dipengaruhi modifier |
| Harga pokok, upah | 8 Harga | Daya beli menentukan pemenuhan kebutuhan |
| Infrastruktur | 1 Stok + 4 Modifier | Stok modal yang memodifikasi produktivitas dan logistik |
| Model layanan sosial (kesehatan, pendidikan, pensiun, kesejahteraan) | 4 Modifier + 1 Stok | Hukum menentukan pembiayaan dan akses; kapasitas layanan (rumah sakit, sekolah) adalah stok; antrean muncul bila kapasitas kurang |

Contoh rantai emergen:
- AI mengurangi kebutuhan pekerja → pekerjaan tidak terpenuhi → kepuasan Pekerja turun relatif terhadap harapan → Stabilitas turun → pemerintah (NPC atau penasihat pemain) menilai UBI sebagai kebijakan dengan efek terbaik pada kebutuhan Pekerja → UBI memakan modal politik dan membuat Elite/bisnis marah lewat pajak.
- Panas ekstrem → panen turun → harga pangan naik → Pekerja tidak puas → emigrasi dan pengungsi antarnegara → beban dan ketegangan identitas di negara tujuan → Stabilitas negara tujuan turun.
- Pandemi → kematian dan karantina → output turun, utang naik → Pekerja dan Kelas menengah tidak puas bila anggaran kesehatan kurang (Stabilitas turun) → kebijakan baru.

## 5. Keterhubungan dengan sistem lain

- [12 Masa depan procedural](12-procedural-future.md) 3.15: event global (pandemi, gelombang migrasi, gelombang ideologi) memukul penduduk dan kelompok secara berbeda per negara; layanan kesehatan yang kuat mempercepat pemulihan.
- [04 Data dunia](04-world-data-2000.md): struktur umur, etnis, agama, kelompok awal.
- [05 Ekonomi](05-economy-resources.md): pekerja, upah, harga, pengangguran, ketimpangan, beban pensiun.
- [07 Politik & hukum](07-politics-law.md): kepuasan menjadi Stabilitas dan modal politik; kebijakan mengubah kebutuhan.
- [08 Perang](08-war.md): wajib militer, korban, dukungan publik, pengungsi, kejahatan perang.
- [09 Riset](09-research-tech.md): pendidikan menghasilkan peneliti; teknologi mengubah kesehatan, produktivitas, hidup.
- [10 AI](10-ai-technology.md): otomasi, pengawasan, media, gerakan pro/anti-AI.
- [11 Aktor](11-actors-decisions.md): pemerintah dan faksi kelompok sebagai aktor.
- [12 Masa depan procedural](12-procedural-future.md): pandemi, iklim, identitas baru, negara baru.
- [03 Waktu](03-time.md): demografi tahunan; kepuasan dan Stabilitas bulanan. **[USULAN]**

## 6. Perubahan jangka panjang 2000→2500

Diharapkan muncul, tidak dijadwalkan:
- Penuaan dan penyusutan populasi di banyak negara; negara dengan populasi muda tumbuh lalu menua.
- Urbanisasi lanjut; kota raksasa; kemungkinan balik desa/ruang virtual.
- Migrasi iklim massal, pengungsi, ketegangan identitas.
- Bobot kelompok bergeser (Pekerja industri menyusut; kelompok terkait otomasi dan AI mungkin muncul sebagai data baru).
- Perubahan harapan: standar hidup tinggi menjadi normal; kebutuhan baru muncul (privasi, makna, lingkungan, status digital).
- Identitas regional dan bahasa baru; negara baru dari separatisme (tingkat ekstrem, langka); mungkin identitas antarplanet pada era akhir.
- Perubahan hubungan kerja (otomasi penuh); UBI atau bentuk baru kesejahteraan; masyarakat pasca-kerja.
- Pandemi, rekayasa genetika, perpanjangan hidup → mengubah demografi secara tak terduga.

## 7. Masuk prototipe?

Masuk prototipe:
- Populasi dengan struktur umur kasar (2–3 kelompok umur), kelahiran/kematian dasar.
- Empat kelompok sosial (data), kebutuhan dasar (pangan, pekerjaan, keamanan, kebebasan), kepuasan dengan harapan yang naik.
- Stabilitas dan modifier bertingkat minimal (produktivitas, kebocoran pajak), untuk menguji mekanisme kekuasaan.
- Migrasi antar-negara sederhana (D-127): dorong/tarik dari kebutuhan dan taraf hidup, tuas Kebijakan imigrasi tiga tingkat.

Menunggu:
- Tingkat ekstrem Stabilitas (separatisme/perang saudara), data etnis/agama rinci (modifier, D-86), urbanisasi, kejahatan, media, pandemi, pendidikan lengkap, infrastruktur beragam.

## 8. Pertanyaan terbuka

1. Daftar kebutuhan final: berapa dan apa saja (termasuk kesehatan, pendidikan, lingkungan, status)?
2. Bagaimana harapan dihitung: terhadap sejarah sendiri, terhadap tetangga, atau keduanya?
3. Stabilitas dihitung per negara (D-97); bagaimana provinsi separatis ditentukan dari komposisi etnis/agama provinsi (D-86, D-100)? Jumlah provinsi: menengah, unit kecil digabung (D-104)
4. Bagaimana pandemi buatan (bioteknologi) dan pandemi alami dibedakan dalam data?
5. Ukuran ideal struktur umur kasar untuk 500 tahun (cukup 3 kelompok atau perlu lebih)?
6. Bagaimana menghindari tampilan yang menstigma kelompok nyata (agama, etnis) dalam UI dan teks flavour?
