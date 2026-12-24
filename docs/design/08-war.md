# 08 — Perang

Tujuan dokumen: mendefinisikan bagaimana perang bekerja sebagai sistem grand strategy (bukan tactical shooter) yang sepenuhnya dibangun dari 8 building block, dari 2000 sampai 2500.

Status: Draft konsep — belum ada kalkulasi

Dokumen terkait: [Visi](00-vision.md) · [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Waktu & tick](03-time.md) · [Data dunia 2000](04-world-data-2000.md) · [Ekonomi & sumber daya](05-economy-resources.md) · [Populasi & masyarakat](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Riset & tech](09-research-tech.md) · [Teknologi AI](10-ai-technology.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Rencana prototipe](13-prototype-plan.md) · [Glosarium](glossary.md)

---

## 1. Tujuan

- Perang adalah salah satu penyebab dan akibat terbesar dalam sejarah; game geopolitik 2000–2500 tanpa perang yang masuk akal akan terasa mati.
- Perang harus **muncul dari kondisi dunia** (kelangkaan, ketakutan, peluang, ideologi), bukan dari skrip "tahun X perang Y".
- Perang harus **terhubung ke semua sistem lain**: ekonomi (stok hancur, blokade), masyarakat (dukungan, korban, pengungsi), politik (Stabilitas, agenda pemimpin, moral Militer), iklim (perang nuklir), riset (tech militer), AI (senjata otonom).
- Perang harus tetap **bisa dimainkan selama 500 tahun** bersama sistem lain: tingkat detailnya dijaga di level grand strategy.
- Perang tidak boleh jadi minigame terpisah dengan aturan sendiri; ia harus memakai mesin yang sama dengan sistem lain agar tidak menambah beban kode dan balancing.

## 2. Ide utama

Perang = **konversi stok menjadi kehancuran stok lawan**, diputuskan oleh **aktor** yang menghitung manfaat vs biaya, ditopang **jaringan suplai**, dan dibatasi **dukungan rakyat** (kebutuhan → kepuasan).

Satu rantai besar:

kelangkaan / ancaman / peluang → mesin keputusan aktor menilai "perang" sebagai aksi terbaik → casus belli & reaksi dunia → mobilisasi (resep mengubah uang+barang+penduduk jadi kekuatan militer) → pertempuran mingguan (resep tempur menghancurkan stok kedua pihak) → suplai (jaringan) menentukan siapa bertahan → korban & biaya menggerus dukungan (kepuasan) → Stabilitas turun, agenda pemimpin tertekan, dan pemimpin berikutnya bisa mengakhiri perang → perdamaian dengan syarat sesuai kekuatan tawar → dampak jangka panjang (okupasi, pemberontakan lokal di wilayah pendudukan, sanksi, perubahan peta).

## 3. Konsep & elemen

### 3.1 Tiga tingkat abstraksi

| Tingkat | Isi | Penilaian |
|---|---|---|
| Abstrak | Satu angka kekuatan militer per negara, perang = bandingkan angka | Terlalu dangkal; tidak ada logistik, medan, blokade, front |
| **Menengah** | Korps/pasukan sebagai stok yang ditugaskan ke front antarnegara, pertempuran mingguan per front, suplai lewat rute antarnegara, tujuan | Sesuai dengan beban 500 tahun + semua sistem lain |
| Detail | Template divisi, garis front per kilometer, banyak jenis unit | Terlalu berat dan memecah fokus dari geopolitik |

- **[DISEPAKATI, D-32]** Tingkat menengah dipilih: pasukan bukan unit yang bergerak antarprovinsi, melainkan stok (D-81) yang ditugaskan ke **front**. Satu front per pasangan negara bertetangga yang berperang, ditambah teater laut dan udara. Karena provinsi ada (D-96), front = himpunan provinsi perbatasan antara kedua negara; bila satu pihak menang di front, garis front maju dengan merebut provinsi yang bertetangga **[DISEPAKATI, D-98]**.
- **Perang otomatis di tingkat provinsi [DISEPAKATI, D-104]:** pasukan di sebuah front menyebar sendiri ke provinsi perbatasan front itu; pemain hanya menetapkan **prioritas tiap front (serang / bertahan)**. Front maju dan merebut provinsi sendiri, tanpa klik provinsi dan tanpa gerak pasukan satu per satu. Hasilnya perang punya alur yang terlihat (front bergeser, kota direbut, wilayah berpindah tangan) dengan sedikit kerja bagi pemain.
- **Jumlah provinsi: granularitas menengah [DISEPAKATI, D-104]:** unit admin-1 kecil digabung; jumlah provinsi per negara sebanding dengan luas dan populasi, dengan batas bawah dan batas atas per negara (ditetapkan kemudian). Terlalu sedikit membuat perang kasar (negara jatuh dalam dua langkah); terlalu banyak membuat perang lambat, AI berat, dan memaksa mikromanajemen.
- Prinsip: pemain memikirkan *front, tujuan, logistik, diplomasi, dan ekonomi perang*, bukan tembak-menembak. Hasil pertempuran dibaca dari ringkasan perubahan stok dan keadaan front. Peta memutar ulang keadaan itu sebagai garis depan, panah, dan pertempuran (D-162); animasinya tidak memengaruhi hasil.

### 3.2 Sebelum perang

**Casus belli (alasan perang)**
- Jenis awal: sengketa wilayah, melindungi minoritas di negara lain, terorisme/serangan balasan, perubahan rezim, sengketa sumber daya (minyak, air), pelanggaran perjanjian, pertahanan sekutu.
- Casus belli adalah **modifier** pada reaksi dunia dan dukungan rakyat, bukan izin teknis. Perang tanpa alasan tetap boleh dimulai, tetapi reputasi turun dan sanksi mungkin muncul.
- Casus belli bisa "dibuat" (provokasi, intelijen, informasi palsu) dan bisa terbongkar → konsekuensi reputasi.
- Etnis/agama (D-86) hanya modifier di sini: melindungi minoritas sekerabat menjadi casus belli yang lebih kuat; perlawanan terhadap pendudukan lebih kuat bila etnis/agama penduduk berbeda dari penduduk.
- Daftar casus belli bersifat data; tech/hukum baru (misal hukum luar angkasa, hukum air) menambah jenis baru tanpa kode baru.
- **Motif perebutan sumber daya [DISEPAKATI, D-126]:** sanksi, embargo, larangan ekspor, atau tarif tinggi menurunkan hubungan bilateral sasaran; pada tingkat bermusuhan, hubungan buruk + kebutuhan sumber daya (kekurangan stok, ketergantungan impor) membuat mesin keputusan menilai serangan untuk merebut sumber daya atau provinsi kaya sumber daya sebagai aksi baik. Tanpa aturan khusus: hanya suku hubungan dan kebutuhan pada penilaian aksi perang; manipulasi harga punya penangkal berupa pembalasan dan perang (D-65).

**Reaksi dunia**
- Resolusi PBB, hak veto anggota tetap Dewan Keamanan, sanksi, pembekuan aset, embargo senjata/energi.
- Sekutu bergabung atau menolak: keputusan mereka lahir dari mesin aktor yang sama (apakah ikut perang menguntungkan pendukung mereka?), bukan kewajiban otomatis dari kontrak.
- Negara netral menimbang dagang vs reputasi; blok bisa terbelah.
- Reaksi menyebar lewat jaringan (aliansi, perdagangan, ideologi) — building block 7.
- Aliansi militer (pertahanan bersama) adalah organisasi internasional ([11](11-actors-decisions.md) 3.12, D-84): jaminan pertahanan bisa menyeret anggota ke perang, tetap lewat mesin aktor yang sama; keluar dari aliansi berbiaya reputasi.

**Dukungan publik**
- Setiap kelompok sosial menilai perang lewat kebutuhan mereka: keamanan, identitas (naik bila ada ancaman/penghinaan), tetapi pekerjaan, harga, dan korban anak muda (turun).
- Arah Negara lebih demokratis: dukungan perang lebih sensitif terhadap korban karena Pekerja dan Kelas menengah berbobot besar dalam Stabilitas; lebih otoriter: mobilisasi dan wajib militer lebih mudah, sensitif pada Elite/bisnis dan Militer. Ini hasil bobot kekuasaan (D-72), bukan aturan khusus.
- Propaganda & informasi (lihat 3.14) bisa menggeser persepsi, tapi realitas (korban, harga) tetap menggerus.

**Mobilisasi**
- Tingkat: tentara profesional → cadangan → wajib militer → ekonomi perang total.
- Butuh waktu berminggu-minggu (resep mengubah penduduk+uang+barang jadi kekuatan), dan **terlihat oleh musuh** (intelijen, citra satelit) sehingga bisa memicu mobilisasi balasan atau diplomasi — sumber spiral eskalasi yang emergen.
- Mobilisasi mencabut tenaga kerja dari sektor ekonomi → output turun → harga naik → kepuasan sipil turun. Biaya ini tidak ditulis tangan; muncul dari resep.
- Hukum terkait (wajib militer, darurat) membuka/menutup pilihan ([07 Politik & hukum](07-politics-law.md)).

### 3.3 Pasukan, atribut, komandan, produksi

**Jenis kekuatan**
- Infanteri, lapis baja, artileri, angkatan udara, angkatan laut, rudal, pasukan khusus, unit siber.
- Kemudian: drone, unit otonom, robotik penuh, senjata energi, senjata orbital, unit ruang angkasa (lihat 3.16).
- Jenis unit adalah **data** (kumpulan atribut + resep upkeep), bukan kelas kode.

**Atribut unit** (konseptual, tanpa angka):
- Kekuatan (jumlah/mass), generasi peralatan (tech), pelatihan/pengalaman, moral, suplai, kondisi (kelelahan).
- Semua atribut adalah stok yang bisa naik/turun lewat resep.

**Komandan**
- Dihasilkan procedural dengan sifat (agresif, hati-hati, ahli logistik, populer, ambisius politik, loyal/tidak).
- Komandan berpengaruh pada hasil tempur dan efisiensi suplai; komandan populer yang tidak puas menurunkan moral dan efisiensi pasukannya, dan pada tingkat ekstrem Stabilitas dapat membawa pasukannya memihak satu faksi dalam perang saudara (building block 5, kelompok Militer).
- **[USULAN]** Nama komandan fiktif, konsisten dengan usulan pemimpin fiktif di [04 Data dunia 2000](04-world-data-2000.md).

**Produksi & upkeep**
- Industri menghasilkan senjata (resep: energi + mineral + pekerja → peralatan). Kapasitas industri adalah batas nyata perang panjang.
- Impor/ekspor senjata lewat perdagangan; harga senjata ikut pasar (building block 8); embargo memotong pasokan.
- Upkeep: pasukan terus mengonsumsi uang, barang, pangan, bahan bakar. Pasukan besar di masa damai = beban anggaran → kompromi dengan kebutuhan sipil.

### 3.4 Pertempuran darat mingguan (kualitatif, tanpa rumus)

Pertempuran dihitung per tick mingguan ([03 Waktu](03-time.md)) per front (pasangan negara yang berperang atau teater laut/udara), bukan per pasukan di provinsi; provinsi menentukan ke mana garis front bergeser, dijalankan otomatis **[DISEPAKATI, D-98, D-104]**. Faktor yang memengaruhi kekuatan efektif, disebut secara kualitatif:

- **Kekuatan dasar** pasukan yang hadir.
- **Teknologi/generasi peralatan** relatif terhadap lawan.
- **Moral dan pelatihan**.
- **Suplai**: pasukan tanpa amunisi/bahan bakar/pangan melemah cepat.
- **Medan & cuaca** (3.5).
- **Benteng/pertahanan** yang dibangun (dan infrastruktur seperti jalan).
- **Superioritas udara** di front/teater itu.
- **Komandan**.
- **Intelijen**: pihak yang tahu posisi musuh punya keunggulan; yang buta tertembus (fog of war).
- **Dukungan penduduk lokal** (di wilayah sendiri vs diduduki).

Hasil per minggu:
- Kedua pihak kehilangan stok (korban, peralatan, amunisi) — ini inti "tempur = resep yang menghancurkan stok".
- Moral bergeser; pihak yang moralnya runtuh mundur atau menyerah.
- Pertempuran bisa berlangsung berminggu-minggu; tidak ada hasil instan.
- Kota besar = pengepungan panjang, korban sipil tinggi, dampak reputasi dan dukungan publik.
- **[USULAN]** Ada sedikit faktor acak (seed) agar hasil tak sepenuhnya terprediksi, tetapi dominasi struktural (suplai, jumlah, tech) menentukan secara umum.

### 3.5 Medan & cuaca

- Tipe medan: gunung, kota, hutan, sungai, gurun, rawa, es/kutub, dan di era jauh: permukaan Bulan/Mars, orbit.
- Medan dinyatakan per provinsi (atribut provinsi, D-97) dan dibaca per front **[DISEPAKATI, D-97]**.
- Medan adalah **modifier** pada resep tempur dan pada kecepatan gerak/suplai.
- Musim & cuaca (lumpur, salju, badai pasir, monsun) adalah modifier musiman; iklim jangka panjang mengubah medan (permukaan laut naik menenggelamkan pesisir, gurun meluas) → medan front ikut bergeser ([12 Masa depan procedural](12-procedural-future.md)).

### 3.6 Logistik, pengepungan, atrisi

- **Logistik adalah faktor terpenting** **[USULAN]**: suplai mengalir dari ibu kota/pelabuhan/pabrik lewat rute suplai antarnegara (perbatasan darat, laut, sekutu) dan infrastruktur negara (jalan, rel, pelabuhan, jaringan listrik) ke front.
- Jalur suplai bisa dipotong: pengeboman infrastruktur, sabotase, blokade, kemajuan lawan.
- **Pengepungan tingkat provinsi** **[DISEPAKATI, D-98; menggantikan D-92]**: provinsi atau bagian front yang terputus dari rute suplainya (mis. provinsi di sekitarnya dikuasai, pelabuhan diblokade lawan) → stok suplai habis → moral runtuh → menyerah atau mundur. Muncul dari jaringan rute suplai, tanpa aturan "terkepung".
- **Atrisi**: terlalu banyak pasukan pada satu front yang suplai dan infrastruktur negaranya miskin → kehilangan stok karena upkeep tak terpenuhi, bukan karena musuh.
- Kapasitas jaringan terbatas: pasukan lebih besar tidak otomatis lebih kuat; keterbatasan jalan dan pelabuhan jadi pembatas alami.

### 3.7 Udara, laut, rudal

**Udara**
- Superioritas udara per front/teater (bukan per pesawat): memberi bonus tempur darat, melindungi suplai, memungkinkan pengeboman.
- Pengeboman target industri/infrastruktur/energi: menghancurkan stok ekonomi lawan dan jalur suplai; juga menghantam moral sipil dan menimbulkan korban sipil → dampak reputasi.
- Pertahanan udara melawan pesawat dan rudal.

**Laut**
- Zona laut (sea zones) sebagai node di jaringan perdagangan.
- Blokade memotong perdagangan → langsung memukul ekonomi (harga, kelangkaan, kebutuhan sipil).
- Invasi amfibi: mahal dan berisiko, butuh superioritas laut + udara.
- Kapal induk memproyeksikan kekuatan; kapal selam mengancam jalur laut & menjadi penangkal nuklir.

**Rudal**
- Rudal konvensional dan balistik/hipersonik menyerang target jauh; ditangkal pertahanan udara/rudal.
- Perlombaan rudal vs pertahanan adalah dinamika data (recipe & modifier), bukan skrip.
- Rudal diriset bertingkat (D-132): tingkat riset lebih tinggi menaikkan daya, kecepatan, dan jangkauan sebagai atribut data; arah varian (D-76) menentukan penekanannya.

**Drone [USULAN, D-172]:** drone adalah stok seperti rudal, baru bisa dibuat setelah negara menguasai drone pengintai. Tiap minggu di garis depan sebagian stok terbang. Yang lolos melukai pasukan, menghancurkan peralatan, dan merusak provinsi. Yang tertahan hilang percuma. Penahannya ada tiga: pasukan yang padat, pertahanan udara yang ikut terkuras, dan teknologi pengacau sinyal. Jadi drone murah melawan pasukan sedikit tanpa pertahanan udara, dan boros melawan yang siap. Tidak ada aturan "abad berapa drone menang": hasilnya mengikuti stok dan teknologi kedua pihak.

### 3.8 Tangga eskalasi nuklir dan kaitannya dengan iklim **[DISEPAKATI, D-35]**

Tangga: konvensional → ancaman nuklir → nuklir taktis → nuklir strategis.

- **Nuklir diriset bertingkat [DISEPAKATI, D-132]**: hulu ledak dan sarana peluncur adalah teknologi bertingkat; makin tinggi tingkat riset makin canggih pada tiga sumbu: daya (daya ledak), kecepatan (waktu tempuh; makin cepat makin sulit dicegat), dan jangkauan. Arah varian (D-76) menentukan sumbu yang ditonjolkan. Ini hanya data/modifier; laju risetnya dibatasi stok peneliti (D-133, [09](09-research-tech.md) 3.1). Pemain hanya menyetel anggaran dan memilih arah varian (D-66).
- **Penangkalan**: muncul dari perkiraan aktor, tanpa aturan tangan: menyerang negara bernuklir bernilai buruk karena pembalasan diperkirakan (biaya serangan jadi sangat besar).
- **Serangan balasan (second strike)**: kapabilitas bertahan (kapal selam, silo) menjaga penangkalan; teknologi yang mengancam second strike (misal deteksi kapal selam, pertahanan rudal) mengguncang stabilitas.
- **Setiap anak tangga** meningkatkan biaya reputasi dan risiko respon dunia; ancaman nuklir bisa memicu aliansi/sanksi ekstrem.
- **Fallout** merusak negara yang terkena (stok penduduk, pangan, lahan; sebagai kerusakan pada provinsi yang terkena dan pangsa negara, D-100) dan menyebar lewat jaringan (angin/air).
- **Kerusakan perang dan nuklir adalah STOK per provinsi [DISEPAKATI, D-137]**: pertempuran, pengeboman, serangan rudal, dan ledakan nuklir menambah stok kerusakan (bangunan/perumahan, infrastruktur, kapasitas produksi, lahan, radiasi) pada provinsi yang terkena. Perbaikan = resep ekonomi ([05](05-economy-resources.md) 3.15); radiasi meluruh pelan; pengungsi dan penyakit mengalir lewat [06](06-population-society.md). Saat kerusakan besar, pemain mendapat pop-up tiga pilihan (bangun cepat berutang / bertahap / minta bantuan asing), lalu pemulihan berjalan otomatis; tanpa tuas permanen (D-66).
- **Musim dingin nuklir**: ledakan massal menambah partikel/penurunan sinar matahari ke stok atmosfer global → suhu turun → modifier pada panen → kelaparan global → migrasi dan Stabilitas turun. Satu mekanisme sama dengan sistem iklim di [12](12-procedural-future.md).
- Proliferasi: tech & perjanjian non-proliferasi ada di hukum internasional; pelanggaran memicu sanksi.
- **[DISEPAKATI, D-35]** Semua negara punya "ambang" kesediaan eskalasi yang muncul dari bobot kekuasaan rezim dan kondisi nyata, bukan angka tetap; rezim yang terpojok (akan jatuh) lebih berisiko mengeskalasi.

### 3.9 Okupasi dan syarat damai (termasuk konflik beku) **[DISEPAKATI, D-35]**

**Okupasi**
- **Kontrol ≠ kepemilikan**: menguasai sebagian wilayah negara lawan secara militer belum membuatnya wilayah sah. Pendudukan dilacak per provinsi **[DISEPAKATI, D-96]**: pemilik (kepemilikan) dan pengendali (kontrol) tiap provinsi dicatat terpisah.
- Penduduk lokal punya kebutuhan sendiri (identitas, keamanan); okupasi yang menekan memicu **insurgensi/gerilya** (tindakan aktor non-negara), yang menguras stok penjajah.
- Okupasi memiliki biaya (garnisun, administrasi) dan bisa menguntungkan (pihak penduduk menguasai sebagian keluaran/sumber daya provinsi selama diduduki) — dihitung lewat resep, bukan hardcode. Perlawanan lebih kuat bila etnis/agama berbeda (D-86); provinsi yang diduduki dihitung dalam skor perang **[DISEPAKATI, D-99]**.
- **Pendudukan & integrasi per provinsi berbiaya modal politik [DISEPAKATI, D-104 & D-145]:** biaya, perlawanan, dan hasil dihitung otomatis per provinsi dengan bawaan Standar (tanpa wajib dikelola); pemain maupun AI boleh menyetel **kebijakan integrasi/pendudukan** (Otonomi/Lunak, Standar, Garnisun Keras) per provinsi aneksasi/diduduki dengan membayar **modal politik** (terhubung ke kapasitas Birokrasi D-143). Lunak mempercepat peluruhan separatisme dengan hasil ekonomi lebih kecil; Keras menyedot pasukan, kas, dan reputasi lebih besar untuk meredam separatisme dan menahan pemisahan paksa (efeknya muncul dari kebutuhan penduduk lokal dan building block, bukan aturan khusus).

**Skor perang dan kelelahan perang**
- Gabungan wilayah dikuasai, kekuatan musuh yang dihancurkan, tekanan ekonomi, dan kelelahan (korban, utang, ketidakpuasan) memutuskan siapa yang bisa memaksa syarat.
- **War exhaustion** = kepuasan rakyat dan elit terhadap perang yang menurun; ia bukan angka terpisah melainkan akumulasi kebutuhan yang tidak terpenuhi.

**Syarat damai** (daftar opsi data):
- Aneksasi wilayah (memindahkan provinsi bernama, bersama pangsa penduduk/sumber dayanya) **[DISEPAKATI, D-100]**. Bawaan: tombol satu klik "Minta provinsi yang diduduki" mengisi syarat ini; mencentang provinsi tertentu di peta bersifat opsional **[DISEPAKATI, D-104]**. **Penalti aneksasi [DISEPAKATI, D-144]:** setiap provinsi yang dianeksasi (baik lewat damai maupun penaklukan total) secara proporsional menurunkan stok reputasi dan hubungan bilateral dengan negara-negara lain (memicu balancing/sanksi lewat mesin keputusan biasa, D-85, D-126), menekan Stabilitas dan biaya integrasi/garnisun sementara, serta mewariskan tekanan separatisme awal pada provinsi baru (D-142); konsekuensi ini terbaca oleh forecast AI sehingga tidak ada aneksasi gratis.
- **Negara komputer jarang mencaplok [DISEPAKATI, D-163]:** setelah menang total, negara komputer menduduki sementara lalu mundur, dan negara yang kalah tetap ada. Pencaplokan butuh sebab: kemenangan total berulang atas lawan yang sama, atau perang saudara. Pemain tetap bebas mencaplok.
- **Pendudukan setelah kalah total [DISEPAKATI, D-164]:** negara yang kalah diduduki sementara, menyetor sebagian pendapatan, tidak bisa menyerang, lalu merdeka lagi. Penduduk membayar garnisun, dan perlawanan bisa mengakhirinya lebih cepat.
- Negara boneka.
- Perubahan rezim.
- Reparasi (ganti rugi perang): pihak kalah membayar pemenang; dapat membiayai pembangunan ulang. Berbeda dari pemulihan/rekonstruksi, yaitu perbaikan kerusakan lewat resep di ekonomi **[DISEPAKATI, D-137]**.
- Zona demiliterisasi.
- Kemerdekaan provinsi tertentu (negara baru dibentuk dari provinsi bernama) **[DISEPAKATI, D-100]**.
- Gencatan senjata.
- **Konflik beku (frozen conflict)**: garis kontrol bertahan tanpa perjanjian final; wilayah sengketa tetap tegang; bisa meledak ulang ketika kondisi berubah. Muncul bila tak ada pihak yang mampu memaksa, tetapi keduanya terlalu lelah untuk lanjut.
- Aktor lain (PBB, sekutu) dapat menjadi mediator atau penjamin.

### 3.10 Front dalam negeri (home front)

- Korban menurunkan dukungan dan kepuasan → Stabilitas turun → modifier bertingkat (produktivitas, kebocoran pajak, rekrutmen sulit); pemimpin berotasi dan agendanya terdesak; pada Arah Negara otoriter, Stabilitas bergantung pada kesetiaan Elite/bisnis dan Militer.
- Utang perang, inflasi, sanksi memukul kebutuhan sipil.
- Ekonomi perang: industri sipil dialihkan, rasioning; kebutuhan sipil turun, kepuasan turun; bisa tertahan lebih lama pada Arah Negara otoriter yang menekan ketidakpuasan (tapi tingkat ekstrem Stabilitas tetap mengintai).
- Pengungsi dan pengungsi internal membebani negara tetangga dan negara penerima.
- Pemenang pun menanggung beban: utang, veteran, ketidakpuasan pascaperang.

### 3.11 Perang proksi, perang saudara, aktor non-negara **[DISEPAKATI, D-35]**

**Perang proksi**: negara mengirim senjata, uang, relawan, penasihat ke pihak lain. Biaya lebih kecil, risiko eskalasi rendah, tapi memicu reaksi dan bisa lepas kendali. Hanya perpindahan stok antar aktor. Di UI muncul sebagai aksi "Perang proksi" (pilih satu pihak penerima dan jenis dukungan: senjata, pasokan, sukarelawan; tanpa ikut perang) di Dunia > Diplomasi dan kartu negara; hanya mengekspos mekanik ini, bukan mekanik baru (D-106, selaras pasokan sekutu D-81).

**Perang saudara**: militer terbelah berdasarkan loyalitas komandan dan kelompok sosial; terjadi hanya pada tingkat ekstrem Stabilitas (sangat langka; D-70), ketika Stabilitas runtuh lama dan Militer tidak tunggal; kelompok Militer yang tidak puas memihak satu faksi. Menghasilkan dua pemerintah efektif; pihak asing dapat memihak.

**Perang dalam negeri karena bangkrut [DISEPAKATI, D-166]**: beberapa provinsi memisahkan diri bersamaan dan masing-masing membuka front sendiri melawan pemerintah. **[USULAN]** Tentara terbagi ke semua front, semangat dan jumlahnya turun selama gaji menunggak, dan sebagian menyeberang ke pemberontak. Damai dengan satu pemberontak tidak menutup front yang lain.

**Aktor non-negara**: pemberontak, kelompok teroris, PMC/tentara bayaran, milisi, kartel. Mereka adalah aktor dengan mesin keputusan yang sama, bobot pendukung berbeda, dan sumber daya kecil. Mereka bisa menguasai provinsi (D-100), memeras, bernegosiasi, atau menjadi negara baru ([12](12-procedural-future.md)).

### 3.12 Intelijen dan fog of war

- Pemain/AI tidak melihat semua: posisi, ukuran, dan niat musuh adalah **informasi dengan ketidakpastian**.
- Intelijen (satelit, sadap, pemantauan siber) mengurangi kabut; kontra-intelijen mempertebalnya.
- **Espionase [DISEPAKATI, D-73]:** beberapa operasi siap pakai (curi teknologi, sabotase, propaganda); pemain tidak mengelola mata-mata satu per satu.
- Sabotase, pembunuhan terarah, dan operasi rahasia adalah aksi yang tersedia bagi aktor — dengan risiko terbongkar (insiden diplomatik).
- Intelijen yang salah menghasilkan keputusan salah (salah menilai ancaman) — sumber perang emergen "karena salah hitung".
- AI intelijen mengurangi kabut perang secara signifikan di era lanjut ([10 Teknologi AI](10-ai-technology.md)).
- Lihat juga pembahasan intelijen & spionase untuk tech di [09](09-research-tech.md).

### 3.13 Perang siber dan informasi

- **Siber**: melumpuhkan jaringan listrik, komunikasi, keuangan, dan sistem komando lawan; serangan bisa dilakukan tanpa deklarasi perang sehingga ambang eskalasi kabur.
- **Informasi/propaganda**: memengaruhi dukungan publik lawan, memicu perpecahan, memanipulasi opini; deepfake pada era AI.
- Efek siber/informasi adalah modifier sementara pada resep (energi turun, komunikasi turun, moral turun) dan pada kebutuhan/kepuasan kelompok.
- Pertahanan siber = investasi (resep + tech), bukan rumus.

### 3.14 Perang menurut era sampai 2500 [USULAN]

| Era | Ciri perang |
|---|---|
| 2000–2050 | Perang modern: kekuatan gabungan, rudal presisi, drone mulai muncul, perang siber awal, terorisme & perang proksi |
| 2050–2150 | Drone dan unit otonom dominan; perang siber besar; perang sumber daya dan air akibat tekanan iklim; senjata hipersonik |
| 2150–2300 | Robotika penuh; senjata energi; tentara manusia makin kecil; wajah perang dikendalikan sistem AI; perjanjian/pembatasan baru |
| 2300–2500 | Ruang angkasa sebagai medan: orbit, Bulan, Mars; tambang asteroid jadi sengketa; koloni baru = entitas/negara koloni baru |

- Era dapat bergeser seturut seed dan kecepatan tech ([12](12-procedural-future.md)).
- Setiap era menambah data (jenis unit, medan, casus belli, hukum) bukan kode.

### 3.15 Kontrol pemain: manual vs otomatis

- **Manual**: pemain menugaskan tiap korps ke front, memilih sasaran, memutuskan kapan menyerang. Di dalam sebuah front penyebaran ke provinsi tetap otomatis; provinsi tidak diklik (D-104).
- **Otomatis**: pemain menetapkan **front dan tujuan** (misal "tekan front melawan negara X, bertahan di front Y") dan jenderal AI menugaskan unit.
- **Keduanya tersedia; pemain bisa pindah kapan saja** **[USULAN]**.
- **Jenderal AI bersama**: modul yang sama dipakai oleh negara NPC; satu logika tempur untuk semua. Pemain yang ingin menyerahkan perang ke AI memakai modul yang sama (mirip tugas penasihat; lihat [11](11-actors-decisions.md)).
- Pengeluaran perhatian pemain dikurangi dengan peringatan ("front barat kehabisan suplai") dan kemampuan pause.
- Kualitas jenderal AI untuk pemain bisa terkait komandan dan tech AI yang dimiliki negara ([10](10-ai-technology.md)).
- **[USULAN]** Ada pilihan "perang cepat" di mana pertempuran diringkas saat perang tak sedang menjadi fokus.

### 3.16 Rekrutmen, produksi, dan peningkatan peralatan **[DISEPAKATI, D-64]**

Catatan: tingkat abstraksi menengah (3.1, D-32) sudah [DISEPAKATI]; bagian ini berlaku pada tingkat itu.

**Rekrutmen**
- Hukum rekrutmen: sukarela (lebih sedikit, kualitas lebih tinggi); wajib militer (banyak, kualitas lebih rendah, menurunkan kepuasan Pekerja dan Stabilitas); mobilisasi total saat perang.
- Prajurit berasal dari penduduk usia kerja → pekerja pabrik berkurang → ekonomi bisa turun.
- Pelatihan butuh waktu; rekrut lebih lemah dari veteran.
- Gaji dan upkeep adalah pos anggaran.
- **Produksi sebagai prioritas [DISEPAKATI, D-68]:** pemain tidak mengelola pabrik satu per satu; ia menetapkan **prioritas produksi** (tank, drone, dst.) dan pabrik menyesuaikan lewat resep di bawah kap. Pilihan hukum rekrutmen di atas tetap menjadi keputusan pemain.

**Peralatan = stok.** Pada tingkat menengah peralatan bukan unit individual: korps lapis baja memegang stok tank generasi 3, dan stok itu yang berkurang oleh pertempuran dan bertambah oleh produksi.

**Produksi = resep**
- Pabrik senjata: baja + energi + cip + pekerja → tank.
- Unit lapis baja: tank + awak terlatih → kekuatan militer.

**Peningkatan dan sumber peralatan**
- Riset generasi baru (generasi 1 → 2 → 3 → tank otonom di era berikutnya).
- Ganti lini produksi (output turun selama transisi).
- Perluasan kapasitas pabrik (butuh modal dan waktu).
- Modernisasi peralatan lama (lebih murah dari baru, tidak sebagus baru).
- Impor (cepat tetapi bergantung dan bisa diembargo).
- Produksi berlisensi atas rancangan negara lain.
- Ekspor senjata (uang dan pengaruh politik).

**Kualitas produksi militer [DISEPAKATI, D-117]:** per kategori peralatan pemain memilih satu tingkat (nama kerja: Massal / Standar / Unggul; prototipe cukup 2 tingkat **[USULAN]**). Satu pilihan per kategori, tanpa mikromanajemen unit (D-66).
- **Massal:** bahan murah, produksi cepat, syarat pelatihan rendah sehingga wajib militer dan cadangan langsung bisa memakainya, jadi banyak pasukan terbentuk cepat. Harganya: kekuatan per unit lebih lemah, lebih cepat aus/hilang (upkeep dan kerugian lebih besar), dan kalah di adu kualitas.
- **Unggul:** mahal, lambat, butuh prajurit terlatih/profesional, kuat per unit.
- **Di bawah kap:** tingkat = varian resep (bahan, waktu, hasil) + paket modifier (kekuatan tempur, keausan) + syarat pelatihan yang mengaitkan peralatan dengan kolam tenaga dari hukum rekrutmen (sukarela, wajib militer, mobilisasi). Peralatan Unggul tanpa prajurit terlatih menganggur; hukum rekrutmen dan tingkat saling membatasi.
- **Di atas varian riset (D-76):** varian hasil riset (berat, ringan, cerdas, massal) menetapkan rancangan; tingkat kualitas menetapkan cara membuatnya. Keduanya berlapis.
- **Penduduk dan ekonomi:** penduduk besar + Massal = kekuatan atrisi; mobilisasi menarik tenaga kerja dari ekonomi (pekerja pabrik berkurang).
- **Transisi:** mengganti tingkat butuh alih lini produksi (output turun sementara), tidak instan.

**Rantai emergen:**
- Perang panjang → pabrik sipil dialihkan ke senjata → barang konsumsi langka → harga naik → Stabilitas turun.
- Tank modern butuh cip → embargo cip → produksi macet.

### 3.17 Tanpa strategi dominan: contoh tentara sukarela + senjata otonom **[DISEPAKATI, D-65]**

Prinsip: setiap pilihan harus punya penangkal. Bila satu kombinasi selalu menang, semua pemain dan AI menuju ke sana dan desain gagal. Prototipe wajib memeriksanya ([13](13-prototype-plan.md)). Contoh kerja berikut menunjukkan penangkal itu muncul dari block, bukan ditempel.

**Kombinasi:** tentara sukarela + senjata otonom.

**Kuat bila:**
- Era 2050 ke atas.
- Negara kaya berteknologi tinggi yang punya cip, energi, dan industri sendiri.
- Perang pendek atau jauh (korban sendiri sedikit, dukungan publik bertahan).
- Tenaga kerja tetap di pabrik.

**Kelemahan yang muncul:**
- Mahal.
- Rantai pasok rapuh: embargo cip → robot tidak bisa diganti.
- Rentan serangan siber.
- Butuh energi: pembangkit dibom → mati.
- Dalam perang atrisi panjang, musuh dengan wajib militer massal dan industri besar bisa menang lewat jumlah.
- Okupasi dan kontra-pemberontakan butuh manusia; robot menambah kebencian lokal.
- Tidak tersedia 2000–2040.
- Larangan internasional → sanksi bila dilanggar.

**Penangkal:**
- Wajib militer massal melawan robot lewat atrisi dan okupasi.
- Siber + embargo cip melawan robot.
- Robot melawan pasukan massal berteknologi rendah.
- Kualitas produksi (D-117): peralatan Massal + wajib militer menang atrisi panjang bagi negara berpenduduk besar dan berindustri besar; peralatan Unggul + pasukan profesional menang perang pendek bagi negara kaya kecil. Massal terbebani keausan, kerugian, dan tenaga kerja pabrik yang tersedot; Unggul terbebani biaya, waktu, dan kolam prajurit terlatih yang tipis.

Efek politik (juga di [10](10-ai-technology.md) 3.6): tentara menjadi robot → bobot kekuasaan kelompok Militer menyusut dan rem represi hilang: negara bisa menjaga Stabilitas dengan paksa tanpa persetujuan Militer. Siapa mengendalikan sistem robot memegang kekuasaan besar: pemerintah bisa menindas rakyat tanpa takut prajurit menolak menembak; Arah Negara bergeser ke otoriter.


### 3.18 Varian senjata dan pasar senjata **[DISEPAKATI, D-76]**

- Peralatan militer berasal dari teknologi yang berupa TEMPLATE; tiap negara menghasilkan varian sendiri (kondisi, tradisi, kuirk acak) dan pemain memilih satu dari 2–3 arah rancangan saat riset selesai. Rincian di [09](09-research-tech.md) 3.11.
- Contoh tank: berat (lapis baja tebal, lambat, haus baja), ringan (lincah, murah, lapis tipis), cerdas (sensor unggul, mahal, rentan embargo cip), massal (sederhana, murah, cepat dibuat). Tak ada yang selalu terbaik (D-65): cocok-tidaknya bergantung medan, musuh, dan ekonomi.
- Pasar senjata beragam: membeli dari A berbeda dengan membeli dari B; kategori senjata di perdagangan ([05](05-economy-resources.md) 3.12) membawa varian penjualnya. Spionase mencuri varian itu (mungkin terdegradasi); lisensi memproduksi varian negara lain.
- Kuirk (mis. mesin andal, transmisi cacat) bekerja sebagai modifier kecil pada resep tempur dan upkeep, sehingga dua negara dengan "tank yang sama" tetap berbeda di lapangan.

### 3.19 Stok militer **[DISEPAKATI, D-81; amunisi habis D-87]**

Konsisten dengan D-64 (peralatan = stok), D-66 (pemain menetapkan prioritas, bukan mengelola satuan), dan tingkat abstraksi menengah (D-32, DISEPAKATI).

**Tiga stok.**
- **Peralatan** (tank, drone, pesawat): yang hancur tidak terganti bila stok kosong.
- **Amunisi:** terpakai tiap pertempuran.
- **Bahan bakar:** terpakai oleh gerak, pesawat, dan kapal.

**Kuras mingguan.** Perang menguras amunisi dan bahan bakar tiap minggu; pabrik mengisi ulang lewat resep (prioritas produksi, D-68). Bila produksi lebih lambat dari konsumsi, stok habis dan ofensif berhenti.

**Saat stok habis.**
- Bahan bakar habis: unit tidak bisa bergerak. **[DISEPAKATI, D-81]**
- Amunisi habis: **[DISEPAKATI, D-87]** unit TIDAK bisa bertempur sama sekali (tidak ada bertahan lemah). Amunisi bisa diisi ulang lewat impor atau produksi dalam negeri, tetapi hanya secepat kapasitas mengizinkan (kapasitas pabrik, ketersediaan impor, jalur pasokan). Laju tempur berkelanjutan dibatasi kapasitas pengisian; stok kosong = tempur berhenti sampai pasokan datang. (Menggantikan D-82.)

**Efek emergent.**
- **Persiapan perang terlihat:** penimbunan mendadak amunisi dan bahan bakar bisa terdeteksi intelijen (3.12) sebagai tanda serangan, sehingga lawan memobilisasi atau bernegosiasi (spiral eskalasi).
- **Perang panjang dimenangkan industri,** bukan hanya tentara besar: stok awal menentukan ofensif pertama, pabrik menentukan siapa yang bertahan.
- **Sekutu mengirim pasokan** (senjata, amunisi, bahan bakar) tanpa ikut perang; ini serupa bantuan perang proksi (3.11) dan terkait aliansi/organisasi ([11](11-actors-decisions.md) 3.12).
- **Blokade memutus pasokan:** negara yang bergantung bahan bakar atau cip impor lumpuh cepat; cadangan nasional senjata & amunisi ([05](05-economy-resources.md) 3.13) membeli waktu.

Dibangun dari block yang sama: stok (tiga stok), resep (konsumsi tempur, produksi), jaringan (rute pasokan, blokade), modifier (varian dan keusangan). Tidak ada sistem baru.

## 4. Bagaimana dibangun dari building block

Bagian terpenting: **tidak ada sistem perang terpisah**. Semua yang ada di atas adalah pemakaian 8 building block ([02](02-building-blocks.md)).

| Building block | Peran dalam perang |
|---|---|
| 1. **Stok** | Pasukan = stok (jumlah, peralatan, amunisi, bahan bakar, moral, suplai); stok militer nasional (3.19). Korban = penduduk berkurang. Bahan bakar, senjata, reparasi, utang perang, CO₂/partikel nuklir = stok. Wilayah yang dikuasai = provinsi yang diduduki (D-96, D-99) |
| 2. **Resep** | **Pertempuran adalah resep**: kekuatan A vs kekuatan B → mengurangi stok keduanya (korban, peralatan, amunisi) sesuai modifier. Upkeep pasukan = resep (uang+barang+pangan → kekuatan militer). Produksi senjata = resep. Mobilisasi = resep (penduduk+uang → pasukan). Pengeboman = resep yang menghancurkan stok infrastruktur lawan |
| 3. **Kebutuhan → kepuasan** | **Dukungan perang adalah kepuasan**: kelompok menilai perang lewat keamanan, identitas, pekerjaan, harga, korban. War exhaustion = kebutuhan tak terpenuhi menumpuk. Penduduk lokal diduduki punya kebutuhan identitas/keamanan |
| 4. **Modifier** | Varian senjata dan kuirk (3.18), medan, cuaca, benteng, superioritas udara, tech militer, hukum (wajib militer, darurat), casus belli, sanksi, moral — semuanya paket modifier pada resep tempur & upkeep. Tech era baru = modifier + resep baru |
| 5. **Kekuasaan** | Militer sebagai kelompok berkekuatan senjata; moral dan efisiensi mengikuti kepuasan Militer; perang saudara hanya pada tingkat ekstrem Stabilitas saat Militer terbelah; perang yang kalah menurunkan Stabilitas. Arah Negara menentukan seberapa dukungan publik membatasi perang |
| 6. **Aktor & keputusan** | **Keputusan memulai/mengakhiri perang adalah keputusan aktor biasa**: bandingkan aksi (impor mahal, riset energi, diplomasi, merebut wilayah, serangan siber) dengan bobot kekuasaan pendukung minus biaya dan risiko. NPC, aktor non-negara (pemberontak, PMC), dan pemain memakai engine yang sama. Jenderal AI adalah aktor/penasihat untuk menjalankan keputusan operasional |
| 7. **Jaringan & penyebaran** | **Suplai = aliran di jaringan** (ibu kota/pelabuhan → rute suplai antarnegara → front). Reaksi dunia, aliansi, sanksi, ideologi, pengungsi, fallout, malware siber menyebar lewat jaringan. Zona laut = node perdagangan yang bisa diblokade |
| 8. **Harga & probabilitas** | Harga senjata, bahan bakar, pangan naik saat perang; inflasi perang. Probabilitas insiden (salah hitung, eskalasi, pemberontakan lokal di wilayah pendudukan, hasil acak tempur) dari kondisi, bukan skrip |

### Contoh emergensi

1. **Negara A kekurangan minyak** → mesin keputusan membandingkan impor (mahal), riset energi (lambat), merebut sebagian wilayah penghasil minyak negara B (berisiko) → jika merebut skor terbaik → mobilisasi → perang. Tidak ada kode "kalau minyak habis, perang".
2. **Perang berlarut** → korban → kepuasan Pekerja turun, harga naik → Stabilitas turun dan produktivitas merosot → agenda pemimpin terdesak; mesin keputusan (NPC atau penasihat) menilai gencatan senjata kini terbaik bagi pendukungnya.
3. **Blokade laut** → impor energi terputus → harga naik → industri melambat → kepuasan sipil turun → tekanan untuk damai atau serangan balasan terhadap blokade.
4. **Serangan siber** pada jaringan listrik → output energi turun → pabrik senjata melambat → kekuatan militer menurun → keunggulan bergeser tanpa satu peluru pun.
5. **Ancaman nuklir** → aktor lawan menilai biaya serangan melonjak → de-eskalasi, atau jika rezim terpojok → eskalasi; dampak jangka panjang masuk ke stok iklim.
6. **Perang panjang** → pabrik sipil dialihkan ke senjata → barang konsumsi langka → harga naik → Stabilitas turun (3.16).
7. **Embargo cip** → pabrik tank berhenti → stok peralatan tidak terganti → keunggulan bergeser; penangkal strategi otonom (3.17).
8. **Penimbunan amunisi dan bahan bakar mendadak** → intelijen lawan mendeteksi → mobilisasi balasan atau negosiasi; perang berlarut menguras stok awal, lalu pabrik yang menentukan (3.19).
9. **Blokade bahan bakar** → negara pengimpor bahan bakar tidak bisa menggerakkan unit → ofensif berhenti tanpa satu pertempuran pun; sekutu mengirim bahan bakar lewat jalur lain tanpa ikut perang.

## 5. Keterhubungan dengan sistem lain

- [05 Ekonomi](05-economy-resources.md) 3.12: perdagangan senjata sebagai kategori, larangan ekspor, embargo; perang dengan mitra dagang mahal. [12](12-procedural-future.md) 3.15: event global (perang dunia lewat rantai aliansi, perlombaan senjata, musim dingin nuklir).
- [05 Ekonomi](05-economy-resources.md) 3.13: cadangan nasional senjata & amunisi dan energi. [11 Aktor](11-actors-decisions.md) 3.12: aliansi dan organisasi internasional.
- [05 Ekonomi](05-economy-resources.md): stok hancur, blokade, sanksi, ekonomi perang, utang perang, harga senjata/energi.
- [06 Populasi](06-population-society.md): korban, pengungsi, wajib militer, dukungan, identitas.
- [07 Politik & hukum](07-politics-law.md): casus belli, hukum darurat/wajib militer, hukum internasional, perjanjian senjata, pergeseran Arah Negara setelah perang.
- [09 Riset & tech](09-research-tech.md): cabang tech militer, tech yang dilarang secara hukum, spionase tech.
- [10 Teknologi AI](10-ai-technology.md): senjata otonom, komando AI, intelijen AI, insiden eskalasi.
- [11 Aktor & keputusan](11-actors-decisions.md): mesin keputusan perang, penasihat militer, jenderal AI.
- [12 Masa depan procedural](12-procedural-future.md): iklim & nuklir, negara baru dari perang saudara, perang era luar angkasa, kronik.
- [03 Waktu](03-time.md): pertempuran mingguan, ekonomi bulanan, dampak demografi tahunan.

## 6. Perubahan jangka panjang 2000→2500

- Unit manusia berkurang, otonom bertambah; biaya korban manusia turun → ambang memulai perang turun → dunia berisiko (lihat [10](10-ai-technology.md)).
- Jenis medan bertambah: siber, orbit, permukaan benda langit.
- Tujuan perang bergeser: wilayah & minyak → air, lahan subur, mineral strategis, orbit, rute antarplanet.
- Hukum internasional berevolusi: perjanjian senjata baru, larangan senjata otonom, hukum luar angkasa.
- Aktor non-negara bisa menjadi sangat berpengaruh (korporasi, PMC, kelompok AI) di era pasca-nasional.
- Efek nuklir/iklim bersifat kumulatif ke seluruh dunia.
- Anti-snowball: negara besar yang terlalu meluas mudah pecah (overextension, pemberontakan) sehingga tidak ada pemenang abadi.

## 7. Masuk prototipe?

Prototipe ([13](13-prototype-plan.md)) adalah simulasi C# konsol, tiga negara fiktif.

**Masuk (bentuk minimal)**:
- Pertempuran sebagai satu resep sederhana yang menghancurkan stok kedua pihak.
- Keputusan perang dari mesin aktor (apakah merebut wilayah mengalahkan impor/riset).
- Perang sederhana di front antara negara bertetangga (himpunan provinsi abstrak, D-103), dengan stok amunisi/bahan bakar dan rute suplai minimal (D-94).
- Dukungan perang lewat kebutuhan → kepuasan; efek perang pada ekonomi.
- Perdamaian dasar: status quo atau pemindahan provinsi.

**Menunggu**:
- Komandan, medan, cuaca terinci, udara/laut/rudal, tangga nuklir penuh, okupasi/insurgensi, proksi, siber, intelijen, jenderal AI pengendali manual/otomatis, era 2050+.

Indikator sukses prototipe: perang muncul, berakhir, dan memberi dampak ekonomi/politik tanpa ditulis skrip.

## 8. Pertanyaan terbuka

1. Kontrol unit: manual, otomatis, atau keduanya? (usulan: keduanya)
2. Berapa banyak jenis unit yang cukup agar menarik tapi tidak berat?
3. Seberapa besar acak dalam hasil tempur?
4. Bagaimana mengunci agar perang tidak terlalu sering atau terlalu jarang muncul (balancing lewat tes headless 500 tahun)?
5. Seberapa terlihat mobilisasi/intelijen bagi pihak lain (batasan fog of war)?
6. Peran PBB dan Dewan Keamanan di era pasca-nasional: apakah berubah?
7. Cara menampilkan "mengapa ini terjadi" pada perang (tooltip penyebab) tanpa membanjiri UI.
8. Penanganan perang di era luar angkasa: apakah koloni = entitas negara dengan aturan suplai yang sama?
9. Seberapa cepat garis front maju per tick (jumlah provinsi sudah diputuskan menengah, D-104; batas bawah/atas per negara ditetapkan kemudian)?
