# 09a — Katalog Teknologi

Tujuan dokumen: katalog teknologi, bagian pertama (indeks dan cabang 1–9): daftar konkret teknologi pohon tetap 2000–2100 per cabang riset, ditambah keluarga (template) procedural 2100–2500, sebagai bahan data konten (bukan kode). Cabang 10–18 dan rumpun eksotis ada di [09b](09b-katalog-teknologi.md).
Status: Draft konsep. Pohon besar dan kaya **[DISEPAKATI, D-134]**; isi tiap baris (nama, era kasar, prasyarat, arah varian) adalah USULAN kerja yang boleh disesuaikan; lima level AI **[DISEPAKATI, D-41, D-42]**; tanpa angka penyetelan (biaya, ambang, persentase hidup di `data/*.json`, D-111).
Terkait: [09b Katalog (cabang 10–18)](09b-katalog-teknologi.md) · [Riset & tech](09-research-tech.md) · [Teknologi AI](10-ai-technology.md) · [Perang](08-war.md) · [Masa depan procedural](12-procedural-future.md) · [Keputusan](01-decisions.md) · [Glosarium](glossary.md) · [README](../README.md)

---

## 1. Cara membaca katalog

- **Cabang riset** = satu rumpun teknologi dengan stok pengetahuan sendiri (09 bagian 3.4). Ada 18 cabang untuk pohon tetap 2000–2100 (sekitar 20 teknologi per cabang, tersebar dalam beberapa lajur), ditambah rumpun "Keluarga eksotis 2300+" yang hanya hidup di era procedural. Katalog dibagi dua file: 09a memuat cabang 1–9, [09b](09b-katalog-teknologi.md) memuat cabang 10–18 dan rumpun eksotis. Tiap file memuat keluarga procedural cabangnya.
- **Era kasar** = perkiraan kapan teknologi lazim tersedia di dunia nyata atau di dunia yang berjalan wajar. Hanya petunjuk kalibrasi: ketersediaan sebenarnya bergantung pengetahuan, peneliti (D-133), dan prasyarat. Beberapa teknologi "2000-an" sudah dimiliki sebagian negara pada awal permainan (09 bagian 3.2).
- **Prasyarat** memakai nama teknologi. Tanda **‡** = prasyarat LINTAS cabang (cabang asal dalam kurung). Prasyarat nonteknologi (akses chip, energi, mineral strategis) ditulis di kolom efek.
- **3 sumbu atribut** (D-132 digeneralisasi): tiap teknologi punya tingkat riset; makin tinggi tingkat, makin tinggi atribut pada tiga sumbu ini. Hanya data paket modifier.
- **Arah varian** (D-76): saat riset selesai pemain memilih satu arah (2–3). Setiap arah ditulis `Nama (untung; rugi)`. Arah yang ditawarkan bergantung kondisi negara; tidak ada arah yang selalu terbaik (D-65).
- **Membuka / efek** = resep, bangunan/konten peta (D-130), opsi hukum (D-38), atau modifier utama. Opsi hukum baru muncul otomatis (Larang / Atur / Izinkan, 09 bagian 3.8) dan tidak dicatat satu per satu kecuali menonjol.
- **Pengaman AI (D-41, D-42):** cabang Komputasi & AI memakai lima level D-41 (sempit, generatif, agen otonom/robotik, AGI, superintelijen opsional). AI mempercepat riset cabang lain tetapi dibatasi chip × energi × data × talenta (talenta = peneliti, D-133).
- Semua isi di sini adalah data; menambah/mengubah baris tidak menyentuh kode (AGENTS.md).

## 2. Daftar cabang

**09a:** Energi · Transportasi · Komputasi & AI · Telekomunikasi & internet · Kedokteran · Genetika & biotek · Industri & material · Pertanian & pangan · Air & lingkungan.

**[09b](09b-katalog-teknologi.md):** Konstruksi & kota · Militer darat · Militer laut · Militer udara & rudal · Nuklir & strategis · Siber & intelijen · Luar angkasa · Ekonomi & tata kelola · Sosial & pendidikan · (procedural) Keluarga eksotis 2300+.

## 3. Pohon tetap 2000–2100 (cabang 1–9)

Urutan baris dalam satu tabel: kelompok lajur, lalu kira-kira menurut era; prasyarat menentukan urutan sebenarnya. Lajur tiap cabang dijelaskan di pengantar cabang.

### 3.1 Energi

Penggerak industri, AI (pusat data), dan transisi iklim. Hulu rantai Energi → AI → Ekonomi dan Militer (10 bagian 3.2b). Membuka pembangkit yang tampak di peta bila terbangun (D-130).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Pembangkit gas siklus gabungan | 2000-an | – | efisiensi · fleksibilitas beban · emisi | Beban dasar (murah per unit; ikut harga gas) / Puncak lincah (cepat naik-turun; boros bahan bakar) | pembangkit gas; pelengkap angin/surya |
| Pembangkit fisi generasi III | 2000-an | – | keluaran · keselamatan · efisiensi bahan bakar | Besar (keluaran tinggi; kapasitas bangun lama) / Pasif aman (aman; mahal per unit) | reaktor nuklir sipil; opsi hukum nuklir; risiko kecelakaan dan proliferasi |
| Tenaga angin skala jaringan | 2000-an | – | keluaran · keandalan · biaya pasang | Darat (murah; berisik, butuh lahan) / Lepas pantai (angin stabil; mahal, rawan badai) | ladang angin; modifier energi terbarukan |
| Surya fotovoltaik massal | 2000-an | ‡Manufaktur semikonduktor (Industri) | efisiensi sel · ketahanan · biaya pasang | Atap tersebar (tahan sasaran; hasil kecil) / Ladang gurun (hasil besar; butuh transmisi) | panel surya; listrik murah siang hari |
| Transmisi HVDC antarwilayah | 2000-an | – | kapasitas · rugi saluran · jarak | Koridor darat (murah; mudah disabotase) / Kabel laut (aman dari sabotase darat; mahal, rawan jangkar kapal) | jaringan listrik lintas provinsi/negara; dagang listrik; peta: menara dan kabel |
| Baterai litium skala jaringan | 2010-an | Surya fotovoltaik massal, ‡Kimia dan material maju (Industri) | kapasitas · umur siklus · keamanan | Padat energi (ringkas; mahal, bergantung litium) / Tahan lama (umur panjang; berat) | penyimpanan jangka pendek; litium jadi mineral strategis |
| Jaringan pintar | 2010-an | Transmisi HVDC antarwilayah, ‡Jaringan Internet of Things (Telekomunikasi) | keandalan · efisiensi · ketahanan siber | Terpusat (efisien; satu titik gagal) / Mikrojaringan (tahan badai; efisiensi lebih rendah) | beban dan harga listrik dinamis; rentan serangan siber |
| Panas bumi lanjut | 2010-an | – | keluaran · stabilitas · kedalaman | Sistem konvensional (murah; terbatas lokasi) / Sumur dalam (di mana saja; risiko gempa pemicu) | pembangkit panas bumi; beban dasar tanpa karbon |
| Reaktor modular kecil | 2030-an | Pembangkit fisi generasi III, ‡Manufaktur aditif logam (Industri) | keluaran · keselamatan · kemudahan pasang | Pabrikan massal (murah, cepat; bergantung rantai pasok) / Terpencil (melayani wilayah kecil; keluaran kecil) | reaktor kecil untuk wilayah terpencil dan pusat data |
| Hidrogen hijau | 2030-an | Surya fotovoltaik massal, Tenaga angin skala jaringan | efisiensi elektrolisis · penyimpanan · biaya transport | Elektrolisis dekat sumber (murah energi; sulit diangkut) / Amonia (mudah diangkut; kehilangan energi) | pabrik hidrogen; bahan bakar industri berat dan pelayaran |
| Penyimpanan jangka panjang | 2040-an | Baterai litium skala jaringan, Hidrogen hijau | kapasitas · durasi · efisiensi putaran | Aliran redoks (aman, awet; besar) / Gravitasi/udara (tanpa litium; butuh geografi) / Hidrogen gua (murah; boros energi) | memantapkan jaringan surya/angin; lepas dari fosil |
| Fisi generasi IV dan daur ulang bahan bakar | 2050-an | Reaktor modular kecil | keluaran · limbah berkurang · keselamatan | Pembiak cepat (limbah kecil; risiko proliferasi plutonium) / Garam cair (aman; material korosif sulit) | bahan bakar nuklir hampir berkelanjutan; limbah jangka panjang turun |
| Fusi eksperimental | 2050-an | ‡Magnet superkonduktor (Industri), ‡Superkomputer eksaskala (Komputasi), Fisi generasi IV | keluaran bersih · durasi plasma · ukuran | Tokamak (paling matang; besar, mahal) / Kurungan inersia (denyut cepat; efisiensi rendah) / Perangkat kompak (kecil; rapuh) | proyek riset bersama internasional; belum menghasilkan listrik andal; bisa jalan buntu (09 bagian 3.6) |
| Fusi komersial | 2070-an | Fusi eksperimental | keluaran · keandalan · biaya bahan | Pusat besar (energi melimpah; modal sangat besar) / Modular (cepat diganda; keluaran kecil) | pembangkit fusi; minyak bisa mendadak tak berharga (12 bagian 3.15); keunggulan AI |
| Surya orbital | 2090-an | Fusi komersial atau Surya fotovoltaik massal, ‡Stasiun orbital besar (Luar angkasa), ‡Transmisi daya nirkabel (Telekomunikasi) | keluaran · efisiensi tautan · ketahanan | Gelombang mikro (jangkauan besar; ancaman sebagai senjata) / Laser (sempit, efisien; terganggu cuaca) | listrik tanpa siang-malam; megaproyek landmark; opsi hukum militer luar angkasa |
| Pembangkit batubara efisiensi tinggi | 2000-an | – | efisiensi · emisi · fleksibilitas | Superkritis (efisien; tetap karbon tinggi) / Campur biomassa (emisi turun; butuh pasokan biomassa) | pembangkit batubara; beban dasar murah bagi negara bertambang; opsi hukum penghentian batubara |
| Tenaga air kecil dan pompa-simpan | 2000-an | – | kapasitas · fleksibilitas · dampak sungai | Aliran sungai (murah; musiman) / Pompa-simpan (baterai raksasa; butuh topografi dan air) | PLTA kecil; penyimpanan skala besar paling awal |
| Biomassa dan biogas | 2000-an | – | keluaran · keberlanjutan · bersaing dengan pangan | Limbah (murah; pasokan terbatas) / Tanaman energi (banyak; berebut lahan pangan) | pembangkit biomassa; bahan bakar nabati |
| Panas industri dan pompa panas | 2030-an | Biomassa dan biogas atau Hidrogen hijau | efisiensi · suhu capai · biaya | Pompa panas (hemat; suhu rendah) / Boiler listrik-hidrogen (suhu tinggi; boros energi) | pemanasan industri dan kota tanpa fosil |
| Pengelolaan beban kendaraan ke jaringan | 2030-an | Jaringan pintar, ‡Kendaraan hibrida dan listrik (Transportasi) | fleksibilitas · umur baterai · privasi | Satu arah (aman bagi baterai; manfaat kecil) / Dua arah (menopang jaringan; baterai cepat aus) | kendaraan sebagai penyimpan; menopang puncak listrik |
| Surya tandem dan perovskit | 2040-an | Surya fotovoltaik massal, ‡Kimia dan material maju (Industri) | efisiensi · umur · bahan | Tandem silikon (efisien dan awet; mahal) / Lapisan tipis fleksibel (murah, ringan; umur pendek) | panel lebih kuat; kaca dan atap bangunan jadi pembangkit |
| Angin lepas pantai terapung | 2040-an | Tenaga angin skala jaringan, ‡Material komposit (Industri) | keluaran · kedalaman · biaya | Tambat (stabil; batas kedalaman) / Hanyut terkendali (laut dalam; rawan badai) | ladang angin di laut dalam; sengketa zona ekonomi |

### 3.2 Transportasi

Menggerakkan orang dan barang. Menentukan dagang (aliran jaringan, block 7), urbanisasi, dan logistik perang. Membuka infrastruktur yang tampak di peta bila terbangun: rel, bandara, pelabuhan (D-130).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Kereta api listrik | 2000-an | – | kapasitas · kecepatan · efisiensi energi | Barang (murah per ton; lambat) / Penumpang komuter (padat; mahal infrastruktur) | rel dan stasiun di peta; angkutan massal; syarat logistik darat |
| Kereta cepat | 2000-an | Kereta api listrik | kecepatan · jangkauan jaringan · kenyamanan | Koridor utama (kecepatan tinggi; sedikit simpul) / Jaringan luas (menjangkau banyak kota; lebih lambat) | koridor kereta cepat; pengurang penerbangan jarak sedang |
| Kendaraan hibrida dan listrik | 2010-an | ‡Baterai litium skala jaringan (Energi) | jangkauan · kecepatan isi · harga | Massal murah (terjangkau; jarak pendek) / Jarak jauh (jangkauan; mahal, berat baterai) | permintaan minyak menurun; stasiun isi; litium dan kobalt strategis |
| Kendaraan otonom | 2030-an | Kendaraan hibrida dan listrik, ‡AI generatif (Komputasi) | keselamatan · cakupan medan · biaya sensor | Kota terpetakan (aman; gagal di luar peta) / Segala medan (fleksibel; kurang andal) | supir berkurang; kebutuhan "pekerjaan" bergeser; angkutan umum otonom |
| Logistik konvoi dan truk otonom | 2040-an | Kendaraan otonom | muatan · efisiensi bahan bakar · keandalan | Konvoi rapat (hemat; satu titik gagal) / Truk tunggal (fleksibel; lebih mahal) | biaya angkut turun; pekerja sopir tertekan |
| Kapal kontainer raksasa | 2000-an | – | muatan · kecepatan · kedalaman butuh | Ultra besar (murah per kontainer; hanya pelabuhan dalam) / Menengah (merapat banyak pelabuhan; kurang efisien) | pelabuhan dalam di peta; dagang lintas laut; titik sempit (selat) jadi rawan |
| Pelabuhan otomatis | 2020-an | Kapal kontainer raksasa, ‡Otomatisasi industri (Industri) | throughput · ketahanan · biaya | Sepenuhnya otomatis (cepat; rentan siber) / Semi-otomatis (tahan gangguan; lebih lambat) | pelabuhan megaterminal; dock worker menyusut |
| Pesawat jet lorong lebar efisien | 2000-an | – | jangkauan · muatan · efisiensi bahan bakar | Jarak jauh (jangkauan; mahal) / Kapasitas tinggi (murah per kursi; butuh bandara besar) | bandara besar; pariwisata dan dagang cepat; vektor penyakit |
| Pesawat listrik dan hidrogen regional | 2040-an | Pesawat jet lorong lebar efisien, ‡Hidrogen hijau (Energi) | jangkauan · emisi · kebisingan | Listrik baterai (senyap; jangkauan pendek) / Hidrogen (jangkauan lebih jauh; tangki besar, infrastruktur) | penerbangan rendah emisi; opsi hukum emisi penerbangan |
| Taksi udara perkotaan (eVTOL) | 2040-an | Kendaraan otonom, Pesawat listrik dan hidrogen regional | keselamatan · kebisingan · kapasitas | Mewah (cepat; elitis) / Massal (kapasitas; padat lalu lintas udara) | koridor udara kota; kemacetan jalan turun di kota kaya |
| Pesawat supersonik sipil | 2040-an | Pesawat jet lorong lebar efisien, ‡Material komposit (Industri) | kecepatan · kebisingan sonik · efisiensi | Rute laut (tanpa dentuman di darat; rute terbatas) / Rendah dentuman (boleh di darat; kurang kencang) | penerbangan lintas benua lebih cepat; konsumsi bahan bakar tinggi |
| Kapal bahan bakar bersih | 2040-an | Kapal kontainer raksasa, ‡Hidrogen hijau (Energi) | emisi · jangkauan · biaya | Amonia/metanol (cepat diadopsi; beracun, kapasitas) / Nuklir sipil (jangkauan tak terbatas; hukum dan keamanan) | pelayaran rendah karbon; opsi hukum emisi maritim |
| Kereta maglev | 2060-an | Kereta cepat, ‡Magnet superkonduktor (Industri) | kecepatan · kebisingan · biaya jalur | Jalur penuh (sangat cepat; infrastruktur mahal) / Sambungan jaringan lama (murah; kecepatan lebih rendah) | koridor maglev; kota-kota dekat |
| Pesawat hipersonik sipil | 2070-an | Pesawat supersonik sipil, ‡Mesin scramjet (Militer udara) | kecepatan · biaya per kursi · keselamatan | Sub-orbital (hampir ke mana saja cepat; mahal, sempit) / Atmosfer (rute biasa; lebih lambat) | perjalanan antarbenua dalam jam; teknologi ganda (militer) |
| Tabung hampa (vactrain) | 2090-an | Kereta maglev, ‡Material komposit (Industri) | kecepatan · kemuluan terowongan · keselamatan | Antarkota (padat; terowongan mahal) / Antarbenua (menyambung benua; proyek raksasa dan rentan) | koridor sangat cepat; megaproyek landmark |
| Jaringan jalan raya dan tol | 2000-an | – | kapasitas · kecepatan bangun · dampak lahan | Tol berbayar (dana mandiri; ongkos tinggi) / Jalan publik (merata; padat dan macet) | jalan di peta; logistik darat; ketergantungan kendaraan |
| Bus raya cepat dan angkutan umum | 2000-an | – | kapasitas · biaya · jangkauan | Jalur khusus (murah, cepat bangun; kapasitas sedang) / Trem (nyaman; jalur tetap) | angkutan kota murah; menekan macet |
| Terusan dan jalur air dalam | 2000-an | – | kedalaman · kapasitas · dampak | Terusan baru (memotong jalur; mahal dan sengketa) / Pendalaman alur (murah; terbatas) | rute dagang baru; titik rawan geopolitik |
| Bandara hub dan manajemen lalu lintas udara | 2000-an | – | throughput · keselamatan · biaya | Hub tunggal (efisien; satu titik gagal) / Jaringan bandara (tahan gangguan; boros) | bandara besar di peta; jaringan penerbangan |
| Kereta barang berat dan terminal peti kemas | 2010-an | Kereta api listrik, Kapal kontainer raksasa | muatan · kecepatan · biaya | Koridor panjang (murah per ton; kaku) / Terminal darat (fleksibel; transfer lambat) | dagang darat murah; jalur sutra baru |
| Bus dan truk listrik | 2030-an | Kendaraan hibrida dan listrik | jangkauan · muatan · isi ulang | Kota (hening; jarak pendek) / Antarkota (jangkauan; baterai berat) | armada tanpa knalpot; kebutuhan jaringan isi |
| Mobilitas sebagai layanan | 2020-an | ‡Jaringan 4G dan telepon pintar (Telekomunikasi) | cakupan · biaya · pekerja platform | Platform swasta (cepat; pekerja rentan) / Dikelola kota (terpadu; lambat) | kepemilikan kendaraan turun; pekerjaan supir bergeser |
| Gudang otomatis dan pengiriman drone | 2030-an | ‡Otomatisasi industri (Industri), Kendaraan otonom | kecepatan · jangkauan · keselamatan | Pusat besar (murah; jauh dari rumah) / Mikro-gudang kota (cepat; mahal) | logistik jarak akhir otomatis; ruang udara kota diatur |

### 3.3 Komputasi & AI

Cabang pusat bagi cabang lain: komputasi adalah satu input resep riset (09 bagian 3.1) dan AI memakai level D-41. Syarat daya: chip × energi × data × talenta (D-42).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Pusat data hiperskala | 2000-an | – | kapasitas · efisiensi energi · pendinginan | Berpendingin udara (murah; boros listrik) / Pendinginan cair/laut (hemat energi; butuh air atau lokasi) | pusat data (resep chip + energi → komputasi); air pendingin dan beban listrik (10 bagian 3.2b) |
| Cloud computing | 2000-an | Pusat data hiperskala | skala · privasi · keandalan | Publik (murah; ketergantungan penyedia) / Berdaulat (privasi nasional; mahal) | menyewa komputasi (D-74); opsi hukum lokalisasi data |
| Prosesor multi-inti dan akselerator grafis | 2000-an | ‡Manufaktur semikonduktor (Industri) | kinerja · efisiensi · kemampuan produksi | Serbaguna (fleksibel; kurang efisien) / Khusus (sangat efisien; sempit) | komputasi riset lebih murah |
| Pembelajaran mesin dan data besar (AI sempit, level 1) | 2000-an | Cloud computing | akurasi · kebutuhan data · kemampuan jelaskan | Prediktif (akurat; opak) / Terjelaskan (dipercaya penasihat; kurang akurat) | analitik dan rekomendasi; penasihat sedikit lebih baik (10 bagian 3.9) |
| Litografi canggih dan chip mutakhir | 2010-an | Prosesor multi-inti dan akselerator grafis | kepadatan · hasil produksi · biaya | Terdepan (kinerja puncak; satu-dua pabrik di dunia) / Dewasa (murah, stabil; tertinggal satu generasi) | pabrik chip; titik rawan geopolitik (10 bagian 3.3); embargo chip |
| Superkomputer eksaskala | 2020-an | Litografi canggih dan chip mutakhir | kecepatan · energi · keandalan | Simulasi ilmiah (memajukan riset; tidak untuk komersial) / Komersial AI (melatih model; haus energi) | komputasi riset berskala besar; simulasi fusi dan iklim |
| AI generatif dan asisten (level 2) | 2020-an | Pembelajaran mesin dan data besar, Superkomputer eksaskala | kemampuan · efisiensi · keamanan | Hemat energi (murah; kurang kuat) / Sangat kuat (kemampuan tinggi; haus energi dan chip) / Berorientasi militer (siap tempur; sulit dikendalikan) | otomatisasi kerah putih; deepfake; produktivitas riset sedikit naik |
| Akselerator AI hemat energi | 2030-an | AI generatif dan asisten, Litografi canggih dan chip mutakhir | efisiensi energi · kinerja · kemudahan produksi | Neuromorfik (sangat hemat; sulit diprogram) / Fotonik (cepat; rapuh dan mahal) | pusat data lebih ringan listrik; pengimbang batas energi |
| Agen otonom dan robotika cerdas (level 3) | 2040-an | AI generatif dan asisten, ‡Otomatisasi industri (Industri) | otonomi · keandalan · kemampuan beradaptasi | Spesialis (andal; sempit) / Umum (luwes; tak terduga) | otomasi industri dan logistik; pengangguran massal berpotensi (10 bagian 3.5); robot sebagai resep |
| Komputasi kuantum awal | 2050-an | Superkomputer eksaskala, ‡Magnet superkonduktor (Industri) | jumlah qubit efektif · koreksi galat · suhu operasi | Superkonduktor (cepat berkembang; pendingin ekstrem) / Ion/foton (stabil; skala sulit) | memecah enkripsi lama; simulasi molekul; ancaman keamanan |
| AGI (level 4) | 2070-an | Agen otonom dan robotika cerdas, Akselerator AI hemat energi | kemampuan umum · keselarasan · efisiensi | Terkendali (aman; lebih lambat) / Terbuka (cepat dan kuat; risiko insiden) | lompatan riset; birokrasi AI; konsentrasi kekuasaan bagi pemilik (10 bagian 3.1) |
| Komputasi kuantum terukur | 2080-an | Komputasi kuantum awal | skala · galat · ketersediaan | Pusat nasional (aman; akses terbatas) / Layanan awan (luas; tergantung penyedia) | riset material dan obat sangat cepat; kriptografi lama runtuh |
| Superintelijen (level 5, opsional) | 2090-an, bisa tak tercapai | AGI, Komputasi kuantum terukur | kemampuan · keselarasan · jangkauan pengaruh | Penasihat terikat (berguna; terbatas) / Otonom penuh (mengubah aturan main; risiko tak terkendali) | dapat dimatikan di pengaturan (10 bagian 3.8); insiden AI tak terkendali |
| Sistem operasi dan perangkat lunak terbuka | 2000-an | – | keterbukaan · keamanan · dukungan | Terbuka (menyebar murah; dukungan tak merata) / Tertutup komersial (andal; ketergantungan penyedia) | basis perangkat lunak; modifier inovasi dan kedaulatan digital |
| Basis data dan analitik skala besar | 2000-an | – | kapasitas · kecepatan · privasi | Terpusat (analitik kuat; target) / Terfederasi (privat; kurang terpadu) | pengelolaan data nasional; bahan baku AI |
| Visi komputer dan pengenalan pola | 2010-an | Pembelajaran mesin dan data besar | akurasi · kecepatan · bias | Presisi (andal; butuh data banyak) / Ringan (jalan di perangkat; kurang akurat) | pengawasan, inspeksi, kendaraan otonom |
| Pemrosesan bahasa dan penerjemah mesin | 2010-an | Pembelajaran mesin dan data besar | akurasi · cakupan bahasa · privasi | Banyak bahasa (luas; dangkal) / Domain khusus (tepat; sempit) | layanan lintas bahasa; dasar AI generatif |
| Komputasi tepi dan sistem terdistribusi | 2030-an | Cloud computing, ‡Jaringan 5G (Telekomunikasi) | latensi · ketahanan · efisiensi | Tepi lokal (cepat; sulit dikelola) / Awan pusat (efisien; latensi dan titik gagal) | respons waktu nyata; ketahanan terhadap pemutusan |
| Kembaran digital dan simulasi industri | 2030-an | Superkomputer eksaskala, ‡Jaringan Internet of Things (Telekomunikasi) | fidelitas · biaya · jangkauan | Pabrik (efisien; sempit) / Kota dan negara (luas; data berat) | uji desain murah; pengelolaan infrastruktur |
| Rekayasa perangkat lunak berbantu AI | 2030-an | AI generatif dan asisten | produktivitas · kualitas · keamanan | Pendamping (aman; manfaat sedang) / Otomatis (cepat; kerentanan baru) | produktivitas riset komputasi naik; pekerja IT tertekan |
| Penyimpanan data masif dan arsip | 2020-an | Pusat data hiperskala | kapasitas · umur · energi | Padat (murah; lambat) / Cepat (lincah; boros) | arsip nasional; data pelatihan AI |

### 3.4 Telekomunikasi & internet

Jaringan informasi: dasar data AI, spionase, dan penyebaran ideologi. Memengaruhi penyebaran (block 7) lewat jaringan yang sama untuk teknologi dan budaya.

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Telepon seluler 2G/3G | 2000-an | – | cakupan · kapasitas · biaya | Cakupan luas (menjangkau desa; lambat) / Kota padat (cepat; sepi di luar) | menara di peta; pendapatan data; layanan pembayaran seluler |
| Internet pita lebar dan serat optik | 2000-an | – | kecepatan · cakupan · ketahanan | Serat ke rumah (cepat; mahal pasang) / Nirkabel tetap (murah; kurang stabil) | internet rumah; data untuk AI; penyebaran informasi |
| Jaringan 4G dan telepon pintar | 2010-an | Telepon seluler 2G/3G, Internet pita lebar dan serat optik | kecepatan · biaya perangkat · cakupan | Perangkat murah (menjangkau luas; fitur terbatas) / Perangkat premium (ekosistem kaya; elitis) | ekonomi aplikasi; digitalisasi layanan pemerintah |
| Platform sosial dan media daring | 2010-an | Jaringan 4G dan telepon pintar | jangkauan · moderasi · keterlibatan | Terbuka (inovasi, bebas; hoaks) / Dikurasi (aman; sensor dan kehilangan kepercayaan) | pengaruh opini publik; propaganda dan kampanye; kebutuhan "kebebasan" terdampak |
| Jaringan Internet of Things | 2010-an | Jaringan 4G dan telepon pintar | jumlah perangkat · daya tahan · keamanan | Sensor murah (luas; rentan peretasan) / Industri andal (aman; mahal) | sensor untuk jaringan pintar, kota pintar, pertanian presisi |
| Jaringan 5G | 2020-an | Jaringan 4G dan telepon pintar, Jaringan Internet of Things | kecepatan · latensi · cakupan | Pita rendah (luas; kecepatan sedang) / Gelombang milimeter (sangat cepat; padat sel) | otomasi pabrik; kendaraan terhubung; jaringan jadi perebutan geopolitik |
| Konstelasi satelit orbit rendah | 2020-an | ‡Roket guna ulang (Luar angkasa), Jaringan 5G | cakupan · latensi · ketahanan | Sipil (akses menjangkau semua; ketergantungan penyedia) / Militer (tahan sensor; sasaran) | internet dari angkasa; tahan pemutusan darat; senjata anti-satelit jadi ancaman |
| Transmisi daya nirkabel | 2040-an | Jaringan 5G, ‡Magnet superkonduktor (Industri) | jarak · efisiensi · keamanan | Jarak dekat (aman; sempit) / Jarak jauh (menjangkau; bahaya radiasi) | pengisian tanpa kabel; pendahulu surya orbital |
| Jaringan 6G dan mesh cerdas | 2040-an | Jaringan 5G, ‡AI generatif dan asisten (Komputasi) | kecepatan · adaptasi · ketahanan | Terpusat operator (andal; titik gagal) / Mesh terdesentralisasi (tahan sensor; kurang terkelola) | jaringan hampir tak mati; pengawasan bisa ditekan atau diperkuat |
| Jaringan kuantum dan enkripsi kuantum | 2060-an | Jaringan 6G dan mesh cerdas, ‡Komputasi kuantum awal (Komputasi) | jarak · laju kunci · biaya | Fiber (aman; jarak terbatas) / Satelit (menjangkau luas; rentan cuaca) | komunikasi hampir tak bisa disadap; pertahanan siber |
| Realitas campuran dan telepresensi | 2050-an | Jaringan 6G dan mesh cerdas | imersi · akses · kenyamanan | Konsumen (murah; dangkal) / Profesional (presisi kerja jarak jauh; mahal) | kerja jarak jauh; wisata; pengganti perjalanan bisnis |
| Internet antarplanet (jaringan tahan jeda) | 2090-an | Konstelasi satelit orbit rendah, ‡Pangkalan Bulan (Luar angkasa) | cakupan · latensi efektif · kapasitas | Relay besar (kapasitas; mahal) / Satelit kecil banyak (murah; kapasitas rendah) | koloni terhubung; syarat negara koloni |
| Siaran televisi dan radio digital | 2000-an | – | cakupan · kualitas · biaya | Terestrial (menjangkau semua; spektrum terbatas) / Satelit (luas; ketergantungan) | media massa; propaganda dan hiburan |
| Kabel laut antarbenua | 2000-an | – | kapasitas · ketahanan · biaya | Rute banyak (tahan putus; mahal) / Rute langsung (cepat; rawan sabotase) | tulang punggung internet; sasaran sabotase |
| Wi-Fi dan akses publik | 2000-an | – | cakupan · biaya · keamanan | Gratis (luas; mudah disusupi) / Berlangganan (aman; tidak merata) | akses di kota; pengguna baru |
| Navigasi satelit sipil dan peta digital | 2000-an | ‡Satelit komunikasi dan navigasi (Luar angkasa) | ketelitian · cakupan · ketergantungan | Global (seragam; tergantung negara pemilik) / Regional sendiri (mandiri; mahal) | logistik dan pertanian presisi; navigasi militer |
| Video streaming dan konten daring | 2010-an | Internet pita lebar dan serat optik | kualitas · biaya · moderasi | Berlangganan (stabil; eksklusif) / Iklan (luas; manipulasi) | industri hiburan; pengaruh budaya |
| Penyaringan dan pengawasan jaringan nasional | 2010-an | Internet pita lebar dan serat optik | kontrol · kebebasan · ketahanan | Tegas (kontrol; inovasi turun dan reaksi) / Selektif (seimbang; celah) | opsi hukum sensor; kebutuhan kebebasan Kelas menengah |
| Jaringan darurat dan penyintas bencana | 2020-an | Jaringan 4G dan telepon pintar | ketahanan · cakupan · kecepatan sebar | Menara portabel (cepat; kecil) / Satelit (luas; mahal) | komunikasi tetap hidup saat bencana |
| Spektrum dinamis berbagi | 2030-an | Jaringan 5G | efisiensi spektrum · interferensi · tata kelola | Lelang (modal; dikuasai besar) / Berbagi terbuka (inovasi; kacau) | kapasitas jaringan naik tanpa pita baru |

### 3.5 Kedokteran

Memperbaiki usia hidup dan produktivitas (kebutuhan kesehatan, 06). Varian: massal murah vs canggih mahal (D-76). Banyak teknologi punya efek sosial dan hukum (etika, 09 bagian 3.8).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Layanan primer dan vaksinasi massal | 2000-an | – | cakupan · biaya · kecepatan respons | Klinik desa (menjangkau luas; layanan dasar) / Rumah sakit rujukan (kualitas; hanya kota) | rumah sakit; angka kematian anak; kekebalan populasi (penyakit menjalar lebih lambat) |
| Pencitraan medis canggih | 2000-an | – | ketelitian · kecepatan · biaya | Penuh (deteksi dini; mahal) / Portabel (luas; kurang tepat) | diagnosis lebih awal; rumah sakit besar |
| Telemedisin | 2010-an | ‡Jaringan 4G dan telepon pintar (Telekomunikasi) | jangkauan · kualitas · privasi | Konsultasi video (luas; dangkal) / Pemantauan jarak jauh (kronis; privasi data) | layanan ke desa; mengurangi beban rumah sakit |
| Bedah robotik | 2010-an | Pencitraan medis canggih, ‡Otomatisasi industri (Industri) | ketelitian · kemampuan · biaya | Ahli terbimbing (presisi; mahal) / Semi-otonom (luas; lebih berisiko) | operasi minim invasif; kapasitas bedah naik |
| Vaksin mRNA dan platform cepat | 2020-an | ‡Genomik (Genetika) | kecepatan pengembangan · stabilitas · jangkauan | Dingin ultra (efektif; rantai dingin sulit) / Stabil suhu (menjangkau luas; kurang kuat) | respons pandemi jauh lebih cepat; vaksin yang bisa dibuat sesuai strain |
| Diagnosa dan penemuan obat berbasis AI | 2030-an | Pencitraan medis canggih, ‡AI generatif dan asisten (Komputasi) | akurasi · kecepatan · jelaskan | Pendamping dokter (aman; bergantung dokter) / Otomatis (luas; salah sistematis) | obat baru lebih cepat; tenaga medis dialihkan |
| Imunoterapi kanker | 2030-an | Vaksin mRNA dan platform cepat, ‡Terapi gen (Genetika) | kemanjuran · biaya · cakupan jenis | Personalisasi (efektif; mahal) / Siap pakai (luas; kurang spesifik) | angka kematian kanker turun; ketimpangan akses |
| Antibiotik generasi baru dan manajemen resistensi | 2030-an | Diagnosa dan penemuan obat berbasis AI | efektivitas · lebar spektrum · ketahanan | Spektrum luas (mudah dipakai; resistensi cepat) / Presisi (awet; butuh diagnosa) | menahan pandemi bakteri; risiko resistensi jika dipakai berlebih |
| Prostetik cerdas dan eksoskeleton | 2040-an | Bedah robotik, ‡Material komposit (Industri) | fungsi · kenyamanan · daya tahan baterai | Pemulihan (menolong disabilitas; mahal) / Penguat (di atas manusia biasa; kontroversi) | pekerja lansia/disabilitas lebih produktif; modifier ke militer |
| Terapi sel punca regeneratif | 2050-an | ‡Terapi gen (Genetika), Imunoterapi kanker | pemulihan · keamanan · biaya | Jaringan (memperbaiki sendi, jantung; terbatas) / Organ utuh (menggantikan; sangat mahal) | transplantasi menurun; usia aktif lebih panjang |
| Organ cetak dan transplantasi | 2060-an | Terapi sel punca regeneratif, ‡Cetak 3D (Industri) | kompleksitas · ketahanan · biaya | Organ sederhana (cepat tersedia; tidak lengkap) / Organ kompleks (jantung, hati; lama) | pasar organ ilegal turun; antre transplantasi berkurang |
| Antarmuka otak-komputer | 2070-an | Prostetik cerdas dan eksoskeleton, ‡AI generatif dan asisten (Komputasi) | bandwidth · invasif · keamanan | Nonbedah (aman; terbatas) / Implan (kuat; risiko peretasan dan identitas) | kontrol prostetik; augmentasi; kontroversi nilai/identitas (09 bagian 3.8) |
| Obat generik dan rantai pasok farmasi | 2000-an | – | biaya · cakupan · mutu | Generik massal (murah; mutu bervariasi) / Paten ketat (inovasi; mahal) | obat terjangkau; ketergantungan impor bahan baku |
| Perawatan darurat dan ambulans | 2000-an | – | kecepatan · cakupan · biaya | Kota (cepat; jauh ke desa) / Jaringan udara (menjangkau; mahal) | korban jiwa menurun; kapasitas bencana |
| Kesehatan ibu dan anak | 2000-an | – | cakupan · biaya · hasil | Klinik dasar (luas; terbatas) / Rumah sakit khusus (hasil; hanya kota) | kematian bayi turun; angka kelahiran dan pertumbuhan penduduk |
| Terapi penyakit kronis | 2010-an | Pencitraan medis canggih | kemanjuran · biaya · kepatuhan | Obat harian (murah; kepatuhan) / Alat implan (efektif; mahal) | jantung, diabetes terkendali; usia sehat naik |
| Kesehatan jiwa dan layanan psikologi | 2010-an | – | cakupan · stigma · biaya | Komunitas (luas; dangkal) / Klinis (dalam; kurang tenaga) | produktivitas dan kepuasan; kebutuhan "kesehatan" |
| Catatan kesehatan elektronik | 2010-an | ‡Cloud computing (Komputasi) | cakupan · privasi · keterpaduan | Nasional terpadu (rapi; privasi) / Terpisah per penyedia (aman; terfragmentasi) | rekam medis; bahan analitik medis |
| Pengendalian vektor dan penyakit tropis | 2010-an | – | cakupan · biaya · resistensi | Lingkungan (awet; lambat) / Kimia/biologis (cepat; resistensi) | malaria, demam berdarah turun; wilayah tropis lebih produktif |
| Perangkat wearable dan pemantauan | 2020-an | ‡Jaringan Internet of Things (Telekomunikasi) | ketelitian · privasi · daya | Konsumen (luas; kurang akurat) / Medis (akurat; sempit) | deteksi dini; data pribadi sebagai aset |

### 3.6 Genetika & biotek

Cabang paling dekat etika dan risiko. Membuka opsi hukum Larang / Atur / Izinkan; komposisi religius menekan Stabilitas lebih besar (D-86).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Genomik dan pengurutan genom | 2000-an | – | kecepatan · biaya · cakupan | Klinis (akurat; mahal) / Populasi (luas; kurang rinci) | basis data genetik; deteksi penyakit warisan; dasar semua biotek |
| Biotek industri dan fermentasi | 2000-an | – | hasil · kemurnian · skala | Enzim (lebih bersih; terbatas produk) / Mikroba tertutup (skala besar; risiko kontaminasi) | obat dan bahan kimia lewat sel; bahan baku bio |
| Pengeditan gen presisi | 2010-an | Genomik dan pengurutan genom | ketepatan · keamanan · cakupan | Basis presisi (aman; lambat) / Gunting luas (cepat; efek luar target) | alat pengeditan; dasar pertanian dan kedokteran |
| Genomik personal | 2020-an | Genomik dan pengurutan genom | kedalaman · privasi · biaya | Layanan publik (luas; privasi negara) / Pasar bebas (inovasi; ketimpangan akses) | kedokteran personal; data genetik jadi aset; opsi hukum privasi genetik |
| Terapi gen | 2020-an | Pengeditan gen presisi | kemanjuran · keamanan · biaya | Satu kali (menyembuhkan; sangat mahal) / Berulang (murah per dosis; seumur hidup) | menyembuhkan penyakit warisan; ketimpangan akses |
| Biologi sintetis | 2030-an | Pengeditan gen presisi, Biotek industri dan fermentasi | kompleksitas · keamanan · kecepatan | Modular standar (aman; terbatas) / Desain bebas (mampu; risiko kebocoran lab) | organisme buatan; bahan hayati; risiko patogen buatan |
| Pabrik sel (biomanufaktur) | 2040-an | Biologi sintetis | hasil · kemurnian · efisiensi energi | Fermentasi besar (murah; butuh pasokan gula) / Pabrik sel kecil (lokal; kecil) | produksi bahan, obat, dan pangan lewat sel; mengurangi pertanian lahan |
| Biosekuriti dan deteksi patogen | 2040-an | Biologi sintetis, ‡Diagnosa dan penemuan obat berbasis AI (Kedokteran) | cakupan · kecepatan · privasi | Pemantauan limbah (luas; terlambat) / Sensor langsung (cepat; invasif) | peringatan dini pandemi; mitigasi senjata biologis |
| Pengeditan germline dan embrio | 2050-an | Terapi gen, Genomik personal | ketelitian · keamanan · keterbukaan | Hanya penyakit (diterima; sempit) / Sifat tambahan (menguat; kontroversi besar) | opsi hukum paling sensitif; reaksi kelompok religius |
| Perpanjangan hidup (senolitik dan peremajaan) | 2060-an | Terapi gen, ‡Terapi sel punca regeneratif (Kedokteran) | tambahan usia · biaya · kesehatan lansia | Pencegahan massal (luas; efek kecil) / Terapi lanjut (usia sangat panjang; hanya kaya) | usia harapan hidup naik; penduduk menua dan ekonomi uzur (06); sistem pensiun berubah |
| Kloning terapeutik | 2060-an | Terapi sel punca regeneratif, Pengeditan gen presisi | kualitas · keamanan · etika | Jaringan (diterima; terbatas) / Organisme utuh (kontroversi; mampu) | organ cocok; opsi hukum kloning |
| Augmentasi manusia | 2080-an | Perpanjangan hidup (senolitik dan peremajaan), ‡Antarmuka otak-komputer (Kedokteran) | kemampuan · keamanan · keterjangkauan | Fisik (kekuatan, ketahanan; kesenjangan) / Kognitif (cerdas; identitas dan keadilan) | prajurit atau pekerja unggulan; masyarakat berlapis |
| Bioinformatika | 2000-an | Genomik dan pengurutan genom | kecepatan · akurasi · keterbukaan | Terbuka (menyebar luas; dibajak) / Berpemilik (ada uang; terkunci) | analisis data genetik; dasar biotek |
| Bank gen dan pelestarian keanekaragaman | 2000-an | – | cakupan · keamanan · biaya | Benih beku (awet; kehilangan sifat liar) / Kebun hidup (lestari; mahal) | cadangan genetik untuk pertanian dan pemulihan ekosistem |
| Produksi protein rekombinan | 2010-an | Biotek industri dan fermentasi | hasil · kemurnian · biaya | Ragi/bakteri (murah; kompleks terbatas) / Sel mamalia (kompleks; mahal) | insulin, vaksin, biosimilar |
| Diagnostik molekuler cepat | 2020-an | Genomik dan pengurutan genom | kecepatan · akurasi · harga | Kit lapangan (cepat; kurang akurat) / Laboratorium (akurat; lambat) | deteksi penyakit cepat; respons pandemi |
| Rekayasa mikrobioma | 2030-an | Biologi sintetis | efek · keamanan · stabilitas | Probiotik (aman; efek kecil) / Komunitas rancangan (kuat; tak terduga) | kesehatan usus dan tanah; modifier produktivitas pangan |
| Bioremediasi | 2030-an | Biologi sintetis | pembersihan · kecepatan · risiko | Mikroba alami (aman; lambat) / Rancangan (cepat; risiko sebar) | membersihkan polusi dan tumpahan |
| Drive gen | 2040-an | Pengeditan gen presisi, Biologi sintetis | efektivitas · kendali · ekologi | Terbatas (aman; lambat) / Menyebar (menghabisi hama; tak terbalikkan) | pemusnahan nyamuk; perjanjian internasional |
| Sel buatan dan genom minimal | 2060-an | Biologi sintetis | kendali · kerumitan · keamanan | Sel tertutup (aman; terbatas) / Sel terbuka (bebas; risiko) | pabrik sel berkembang; pengawasan senjata biologis |

### 3.7 Industri & material

Daya produksi: resep pabrik, mineral strategis, dan jumlah pekerja yang dibutuhkan. Hulu dari komputasi, energi, dan militer.

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Otomatisasi industri dan robot industri | 2000-an | – | produktivitas · fleksibilitas · kebutuhan tenaga kerja | Lini kaku (murah; tak luwes) / Sel fleksibel (luwes; mahal) | pabrik berotomasi; pekerjaan manufaktur turun |
| Manufaktur semikonduktor | 2000-an | – | kepadatan · hasil · keandalan | Wafer besar (murah; butuh skala) / Khusus (kinerja khusus; kecil) | pabrik chip dasar; basis surya dan komputasi |
| Kimia dan material maju | 2010-an | – | kinerja · biaya bahan · daur ulang | Bahan langka (kinerja; rentan pasokan) / Bahan melimpah (murah; kinerja sedang) | baterai, polimer, katalis; tanah jarang dan litium jadi strategis |
| Material komposit dan serat karbon | 2010-an | Kimia dan material maju | kekuatan · berat · biaya | Penerbangan (ringan; mahal) / Industri (murah; berat) | badan pesawat, bilah angin, kendaraan lebih ringan |
| Cetak 3D (aditif) | 2010-an | Otomatisasi industri dan robot industri | kecepatan · kualitas · bahan | Prototipe (cepat; mutu terbatas) / Produksi (mutu; lambat) | suku cadang lokal; mengurangi logistik; sulit dikontrol ekspor |
| Manufaktur aditif logam | 2020-an | Cetak 3D (aditif), Kimia dan material maju | kekuatan · ukuran · biaya | Bagian presisi (rumit; kecil) / Struktur besar (cepat; kurang halus) | reaktor modular, mesin roket; suku cadang militer lapangan |
| Magnet superkonduktor | 2030-an | Kimia dan material maju | medan magnet · suhu kerja · biaya | Suhu rendah (kuat; pendingin mahal) / Suhu lebih tinggi (praktis; lebih lemah) | prasyarat fusi, maglev, komputasi kuantum |
| Penambangan otonom dan dalam | 2030-an | Otomatisasi industri dan robot industri, ‡Agen otonom dan robotika cerdas (Komputasi) | kedalaman · keselamatan · efisiensi | Darat dalam (cadangan baru; lingkungan) / Dasar laut (sumber baru; kerusakan laut dan sengketa) | cadangan baru; mineral strategis; konflik atas dasar laut |
| Daur ulang tertutup dan ekonomi sirkular | 2040-an | Kimia dan material maju | persentase pulih · energi · biaya | Material dasar (luas; mutu turun) / Material tinggi (mutu; mahal) | kurang bergantung impor mineral; mengurangi sampah |
| Nanomaterial | 2050-an | Kimia dan material maju, Magnet superkonduktor | kekuatan · skala produksi · keamanan | Karbon (ringan, kuat; sulit dibuat massal) / Keramik/logam (tahan panas; berat) | perisai, kabel, sensor; risiko kesehatan |
| Pabrik lampu mati (otomatis penuh) | 2060-an | Otomatisasi industri dan robot industri, ‡Agen otonom dan robotika cerdas (Komputasi) | produktivitas · pekerja dibutuhkan · ketahanan | Penuh (hampir tanpa pekerja; rentan serangan siber) / Kolaboratif (tahan; masih butuh manusia) | pengangguran industri; kebutuhan pekerjaan Pekerja turun (10 bagian 4) |
| Material cerdas dan penyembuh sendiri | 2070-an | Nanomaterial | respons · umur · biaya | Struktur (umur panjang; mahal) / Permukaan (murah; terbatas) | infrastruktur lebih awet; pemeliharaan turun |
| Manufaktur molekuler | 2090-an | Nanomaterial, ‡Komputasi kuantum terukur (Komputasi) | presisi · laju · keamanan | Terpusat (aman; lambat) / Terdistribusi (luas; sulit diawasi) | produksi dari bahan dasar atom; kelangkaan material menurun; risiko proliferasi |
| Metalurgi dan baja efisien | 2000-an | – | kekuatan · biaya · energi | Massal (murah; kualitas rata-rata) / Khusus (tinggi; sempit) | tulang punggung industri berat |
| Petrokimia dan pupuk | 2000-an | – | hasil · polusi · bahan | Skala besar (murah; polusi) / Bersih (rendah polusi; mahal) | bahan plastik dan pupuk; bergantung minyak dan gas |
| Logistik industri tepat waktu | 2000-an | – | efisiensi · ketahanan · stok | Ramping (hemat; rentan pasokan) / Berpenyangga (tahan guncangan; boros modal) | rantai pasok efisien; rentan krisis |
| Mikrofabrikasi dan sensor MEMS | 2010-an | Manufaktur semikonduktor | ketelitian · biaya · jumlah | Massal (murah; mutu sedang) / Presisi (mahal; andal) | sensor untuk IoT dan kendaraan |
| Pengolahan tanah jarang dan mineral kritis | 2020-an | Kimia dan material maju | hasil · polusi · kemandirian | Domestik (mandiri; mahal) / Impor olah (murah; rentan embargo) | magnet, baterai, chip; mineral strategis |
| Robot kolaboratif | 2020-an | Otomatisasi industri dan robot industri | keselamatan · biaya · kemampuan | Ringan (aman; sempit) / Kuat (serbaguna; butuh pagar) | UKM bisa berotomasi; pekerja dan robot sebaris |
| Baja hijau dan semen rendah karbon | 2030-an | ‡Hidrogen hijau (Energi), Metalurgi dan baja efisien | emisi · biaya · mutu | Hidrogen (bersih; butuh energi besar) / Tungku listrik (murah; butuh skrap) | industri berat rendah karbon; ketergantungan energi bersih |
| Baterai padat dan generasi berikutnya | 2030-an | Kimia dan material maju | kerapatan · keamanan · biaya | Padat (aman; sulit diproduksi) / Natrium (murah; kurang rapat) | kendaraan dan simpan listrik; mengurangi litium |

### 3.8 Pertanian & pangan

Menentukan daya dukung penduduk dan ketahanan pangan; terkena iklim (12 bagian 3.7). Atribut utama: hasil panen (D-132).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Mekanisasi dan pupuk | 2000-an | – | hasil · biaya · degradasi tanah | Intensif (hasil tinggi; tanah letih) / Rotasi hemat (stabil; hasil lebih rendah) | produktivitas pangan; ketergantungan pupuk dan gas |
| Irigasi tetes dan presisi | 2000-an | – | efisiensi air · hasil · biaya | Rumah tangga (murah; kecil) / Skala besar (hemat air; modal) | tahan kemarau; pertanian di wilayah kering |
| Rantai dingin dan pengawetan | 2000-an | – | umur simpan · cakupan · energi | Sentral (murah; sampai kota) / Desa (menjangkau; kapasitas kecil) | pemborosan pangan turun; dagang pangan segar |
| Tanaman rekayasa genetika | 2000-an | – | hasil · ketahanan hama · penerimaan publik | Hasil (panen tinggi; ketergantungan benih) / Tahan hama (pestisida turun; resistensi) | kontroversi kelompok; larangan di sebagian negara |
| Pertanian presisi | 2010-an | Irigasi tetes dan presisi, ‡Jaringan Internet of Things (Telekomunikasi) | hasil · efisiensi input · modal | Peternakan besar (hemat; mahal) / Petani kecil (terjangkau; hasil sedang) | drone dan sensor; pupuk dan air hemat |
| Akuakultur industri | 2010-an | – | hasil · penyakit · lingkungan | Pesisir (murah; polusi) / Daratan tertutup (bersih; mahal energi) | pasokan protein; tekanan atas stok ikan liar turun |
| Protein nabati alternatif | 2020-an | Tanaman rekayasa genetika | rasa · biaya · skala | Mirip daging (menarik; olahan) / Bahan langsung (murah; kurang laku) | permintaan daging turun; peternak menekan |
| Tanaman tahan iklim | 2030-an | Tanaman rekayasa genetika, ‡Pengeditan gen presisi (Genetika) | tahan kering/garam · hasil · penerimaan | Tahan kekeringan (aman; hasil menengah) / Hasil maksimum (panen tinggi; rentan cuaca ekstrem) | pangan di wilayah iklim buruk; adaptasi iklim |
| Pertanian vertikal | 2030-an | Pertanian presisi, ‡Surya fotovoltaik massal (Energi) | hasil per lahan · energi · jenis tanaman | Sayur (murah; terbatas jenis) / Biji-bijian (strategis; energi besar) | lahan sempit menghidupi kota; bergantung energi murah |
| Daging hasil kultur sel | 2040-an | Protein nabati alternatif, ‡Pabrik sel (Genetika) | rasa · biaya · skala | Industri (murah; satu pabrik besar) / Lokal kecil (dekat pembeli; mahal) | pabrik daging lab; kontroversi budaya |
| Robot panen otonom | 2040-an | Pertanian presisi, ‡Agen otonom dan robotika cerdas (Komputasi) | kecepatan · jenis panen · biaya | Buah-sayur (peka; mahal) / Biji-bijian (murah; sederhana) | tenaga panen musiman menyusut |
| Pangan sintetis dari karbon dan biomassa | 2090-an | Pabrik sel, ‡Penyimpanan jangka panjang (Energi) | energi · kemurnian · skala | Fermentasi gas (ringkas; butuh energi) / Biomassa (murah; kualitas) | lepas dari lahan dan musim; ketahanan pangan saat bencana |
| Peternakan modern dan pakan | 2000-an | – | hasil · kesehatan hewan · emisi | Intensif (murah; penyakit dan emisi) / Padang (lestari; lahan luas) | daging dan susu; emisi metana |
| Pengendalian hama terpadu | 2000-an | – | efektivitas · lingkungan · biaya | Kimia (cepat; resistensi) / Hayati (awet; lambat) | kehilangan panen berkurang |
| Perikanan tangkap dan pemantauan stok | 2000-an | – | tangkapan · keberlanjutan · biaya | Kapal industri (banyak; stok habis) / Kuota ketat (lestari; protes nelayan) | pasokan ikan; sengketa perairan |
| Pengelolaan tanah dan kesuburan | 2010-an | – | kesuburan · hasil · biaya | Tanpa olah (lestari; hasil awal rendah) / Pupuk berat (cepat; tanah letih) | tanah sehat; produktivitas jangka panjang |
| Lumbung nasional dan stok penyangga | 2000-an | – | cadangan · biaya simpan · pemborosan | Besar (aman; boros) / Fleksibel (hemat; rentan krisis) | cadangan pangan nasional (05) |
| Peternakan presisi dan kesehatan hewan | 2020-an | ‡Jaringan Internet of Things (Telekomunikasi) | hasil · penyakit · biaya | Sensor kawanan (deteksi dini; mahal) / Vaksin massal (luas; kekebalan sementara) | wabah ternak dicegah; lonjakan hasil |
| Budidaya rumput laut dan pangan laut | 2030-an | Akuakultur industri | hasil · penyerapan karbon · rasa | Pantai (murah; terbatas) / Lepas pantai (luas; badai) | pangan baru; penyerapan karbon |
| Serangga dan pakan alternatif | 2030-an | Peternakan modern dan pakan | protein · skala · penerimaan | Pakan ternak (murah; diterima) / Pangan manusia (efisien; budaya menolak) | protein murah; mengurangi lahan pakan |

### 3.9 Air & lingkungan

Air, iklim, dan jalan keluar dari krisis. Bersambung ke stok atmosfer global (12 bagian 3.7). Teknologi berisiko ada di sini (09 bagian 3.7).

| Teknologi | Era kasar | Prasyarat | 3 sumbu atribut | Arah varian | Membuka / efek |
|---|---|---|---|---|---|
| Pengolahan air limbah modern | 2000-an | – | cakupan · kebersihan · biaya | Pusat (murah; kota) / Desa (menjangkau; sederhana) | penyakit air turun; air didaur ulang |
| Desalinasi osmosis balik | 2000-an | – | volume · energi · biaya | Besar pesisir (air melimpah; butuh energi) / Kecil modular (cepat dipasang; mahal) | pabrik desalinasi; negara kering di pesisir |
| Pemantauan iklim dan model | 2000-an | – | ketelitian · resolusi · lead time | Global (jangkauan luas; kasar) / Regional (rinci; sempit) | prakiraan bencana; mendukung kebijakan iklim |
| Pengelolaan air cerdas | 2010-an | Pengolahan air limbah modern, ‡Jaringan Internet of Things (Telekomunikasi) | kebocoran turun · keandalan · biaya | Kota (hemat; modal) / DAS (luas; kompleks) | air bersih lebih stabil; pusat data menghemat |
| Daur ulang plastik dan pengelolaan sampah | 2010-an | – | persentase terolah · energi · biaya | Mekanis (murah; mutu turun) / Kimia (mutu tinggi; mahal) | lautan lebih bersih; bahan baku sekunder |
| Penangkapan karbon pembangkit | 2020-an | ‡Pembangkit gas siklus gabungan (Energi) | emisi tertangkap · biaya · penyimpanan | Pasca-pembakaran (bisa dipasang pada pembangkit lama; boros energi) / Pra-pembakaran (efisien; hanya pembangkit baru) | opsi hukum pajak karbon; pembangkit fosil tetap hidup |
| Restorasi ekosistem dan hutan | 2020-an | Pemantauan iklim dan model | luas pulih · serapan karbon · tahan api | Penanaman massal (cepat; keanekaragaman rendah) / Alami (kaya; lambat) | serapan karbon; bisa berbenturan dengan lahan tani |
| Penangkapan udara langsung | 2040-an | Penangkapan karbon pembangkit, ‡Surya fotovoltaik massal (Energi) | laju · energi per ton · penyimpanan | Padat pelarut (ringkas; boros energi) / Penyaring padat (modular; umur pendek) | mengurangi stok karbon global; menanggapi krisis iklim |
| Desalinasi hemat energi | 2040-an | Desalinasi osmosis balik, ‡Nanomaterial (Industri) | energi · volume · umur membran | Membran baru (hemat; rapuh) / Hibrida surya (murah energi; bergantung cuaca) | air melimpah di pantai kering; kota gurun |
| Penyimpanan karbon mineral | 2050-an | Penangkapan udara langsung | kapasitas · keamanan · biaya | Basal (permanen; lokasi terbatas) / Akuifer laut (luas; risiko bocor) | karbon tersimpan permanen; wilayah penyimpanan jadi sumber daya |
| Modifikasi cuaca dan penambahan awan | 2060-an | Pemantauan iklim dan model, ‡Superkomputer eksaskala (Komputasi) | efektivitas · jangkauan · efek samping | Hujan lokal (membantu pertanian; membawa sengketa antartetangga) / Peredam badai (melindungi; efek tak terduga) | senjata cuaca sebagai sengketa; opsi hukum internasional |
| Geoengineering surya | 2070-an | Modifikasi cuaca dan penambahan awan atau Penangkapan udara langsung, ‡Pesawat supersonik sipil (Transportasi) | pendinginan · efek samping · ketergantungan | Aerosol stratosfer (cepat dan murah; ketergantungan dan musim hujan bergeser) / Cermin orbital (terkendali; mahal dan rapuh) | menurunkan suhu; pemutusan mendadak = lonjakan suhu (09 bagian 3.7) |
| Pengelolaan banjir dan peringatan dini | 2000-an | – | cakupan · lead time · biaya | Tanggul sungai (pasti; menggeser banjir) / Peringatan (murah; bergantung respons) | korban banjir berkurang |
| Air minum dan jaringan pipa | 2000-an | – | cakupan · kebocoran · biaya | Perkotaan (efisien; hanya kota) / Komunitas (menjangkau; kualitas beragam) | akses air bersih; penyakit air turun |
| Pengendalian polusi udara industri | 2000-an | – | emisi turun · biaya · produktivitas | Filter (murah; sisa limbah) / Proses bersih (menyeluruh; mahal) | kesehatan paru membaik; biaya industri naik |
| Imbuhan akuifer | 2020-an | Pengelolaan air cerdas | volume · biaya · risiko | Resapan (murah; lokasi sempit) / Injeksi (cepat; mahal) | air tanah pulih; menahan penurunan tanah |
| Daur ulang air langsung | 2030-an | Pengolahan air limbah modern, Desalinasi osmosis balik | volume · kemurnian · penerimaan | Tidak langsung (diterima; kapasitas) / Langsung (hemat; keengganan publik) | kota gurun mandiri air |
| Pemantauan satelit lingkungan waktu nyata | 2020-an | Pemantauan iklim dan model | cakupan · kecepatan · biaya | Resolusi tinggi (rinci; mahal) / Cakupan global (luas; kasar) | deteksi kebakaran dan penebangan liar |
| Perlindungan laut dan terumbu | 2030-an | Pemantauan satelit lingkungan waktu nyata | cakupan · penegakan · biaya | Zona larang (pulih; konflik nelayan) / Pengelolaan bersama (kerja sama; lambat) | stok ikan pulih; sengketa wilayah |
| Bioenergi dengan penangkapan karbon | 2040-an | Biomassa dan biogas, Penangkapan karbon pembangkit | emisi negatif · lahan · biaya | Skala besar (negatif besar; berebut lahan) / Limbah (kecil; aman) | emisi negatif; opsi pasar karbon |



---

## 4. Keluarga procedural 2100–2500 (cabang 1–9)

**Keluarga teknologi** = template yang dipakai generator seed untuk membangkitkan teknologi konkret 2100–2500 (D-39, 09 bagian 3.5, 12 bagian 3.8). Tiap keluarga punya tiga sumbu atribut, arah varian khas (tiap arah punya trade-off, D-65), dan aturan prasyarat umum; generator menempelkan nama dan teks naratif, memilih subset keluarga yang "hidup" di seed itu, dan menjamin data valid (prasyarat tidak sirkular, semua punya efek, diuji headless). Contoh teknologi di kolom keempat adalah ilustrasi: seed lain menghasilkan nama dan kombinasi lain. Prasyarat umum bisa lintas cabang (‡). Pohon berhingga dan habis pada 2500 (D-105). Tanpa angka: biaya, ambang, dan peluang ada di `data/*.json`.

Semua cabang berbagi dua mekanisme procedural (09 bagian 3.6): **terobosan** (peristiwa berpeluang dari tumpukan pengetahuan, kebebasan akademik, kolaborasi; membuka lompatan atau keluarga tambahan) dan **jalan buntu** (jalur tampak menjanjikan tetapi tak berujung; investasi hilang; bisa berlaku global di sebagian seed atau lokal). Keduanya tercatat di kronik.

### 4.1 Energi

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Fusi lanjut | keluaran · kekompakan · keandalan | Raksasa pusat (energi melimpah; modal besar) / Kompak mobile (bisa dipasang di mana saja; rapuh) | Fusi bahan bakar bersih; Reaktor fusi kapal; Fusi mikro; Pembangkit fusi orbital | Fusi komersial; ‡Material cerdas |
| Penyimpanan energi masif | kapasitas · efisiensi · umur | Kimia (padat energi; bahan langka) / Fisik (awet; butuh geografi) / Hibrida (luwes; kompleks) | Baterai zat padat generasi akhir; Penyimpan gravitasi dasar laut; Penyimpan panas batuan; Superkapasitor skala kota | Penyimpanan jangka panjang |
| Energi dari antimateri dan eksotis | keluaran · keamanan · biaya | Pabrik tertutup (aman; mahal) / Langsung (kuat; bahaya) | Penahan antimateri; Pembangkit vakum; Pemanen zero-point (bisa jalan buntu) | Fusi lanjut; ‡Fisika eksotis (Eksotis) |
| Jaringan energi planet | kapasitas · ketahanan · kedaulatan | Superjaringan benua (efisien; rawan satu titik) / Mikrojaringan swa-pulih (tahan; kurang efisien) | Jaringan superkonduktor global; Mikrojaringan swa-pulih; Pasar energi lintas planet | Jaringan pintar; ‡Magnet superkonduktor |
| Surya dan angkasa | keluaran · jarak · ketahanan | Orbit dekat (stabil; sasaran) / Jauh dari matahari (jangkauan; kehilangan daya) | Surya orbital berskala; Cermin penyuluh; Pemanen angin surya; Satelit relay energi | Surya orbital; ‡Pabrik orbital |
| Bahan bakar sintetis dan hidrokarbon bersih | biaya · kerapatan · emisi | Dari udara (netral karbon; mahal) / Dari biomassa (murah; lahan) | Bahan bakar elektro-sintetik; Bahan bakar penerbangan netral; Hidrokarbon dari CO2 laut | Hidrogen hijau; ‡Pabrik sel |
| Pemanenan alam lanjut | keluaran · dampak ekologis · lokasi | Arus laut dan gelombang (konstan; korosi) / Angin ketinggian (kuat; sulit dipasang) | Turbin arus dalam; Layang angin tinggi; Gradien suhu laut; Panas bumi superdalam | Angin lepas pantai terapung; Panas bumi lanjut |
| Fisi generasi akhir | keluaran · limbah · keamanan | Pembakar limbah (bersihkan limbah lama; kompleks) / Mikro padat (aman; keluaran kecil) | Reaktor pembakar limbah; Reaktor termorekayasa; Baterai nuklir; Fisi dalam bumi | Fisi generasi IV dan daur ulang bahan bakar |
| Manajemen energi cerdas | efisiensi · ketahanan · kontrol | Prediktif (efisien; bergantung AI) / Berbasis aturan (aman; kurang optimal) | Penyeimbang beban AI; Pasar listrik otonom; Jaringan swa-pulih | Jaringan pintar; ‡AGI |

Terobosan khas: kompak fusi tiba-tiba matang. Jalan buntu khas: fusi komersial tidak pernah ekonomis di sebagian seed; energi eksotis tak pernah terbukti.

### 4.2 Transportasi

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Transportasi tabung dan hampa | kecepatan · biaya jalur · keselamatan | Antarkota (padat; terowongan mahal) / Antarbenua (menyambung; rapuh) | Jaringan vactrain benua; Terowongan antar pulau; Kapsul hampa kota | Tabung hampa (vactrain) |
| Pesawat lanjut | kecepatan · jangkauan · emisi | Hipersonik (cepat; mahal) / Sub-orbital (hampir ke mana pun; sempit) / Listrik besar (bersih; jangkauan) | Pesawat hipersonik massal; Pesawat sub-orbital; Pesawat tanpa awak berpenumpang; Sayap bahan bakar hidrogen | Pesawat hipersonik sipil |
| Kendaraan otonom lanjut | otonomi · keselamatan · biaya | Armada bersama (efisien; kehilangan kepemilikan) / Pribadi (nyaman; padat) | Armada tanpa awak kota; Kendaraan swarm; Kendaraan segala medan otonom | Kendaraan otonom; ‡Agen otonom dan robotika cerdas |
| Logistik terpadu planet | throughput · ketahanan · biaya | Rantai tunggal (hemat; rentan) / Jaringan banyak (tahan; boros) | Jaringan logistik planet; Gudang kendali AI; Pengiriman jarak akhir drone | Logistik konvoi dan truk otonom |
| Maritim lanjut | kapasitas · kecepatan · emisi | Raksasa (murah per ton; hanya pelabuhan dalam) / Cepat (lebih cepat; boros) | Kapal kontainer otonom; Kapal sayap dasar laut; Kapal layar cerdas; Terminal laut dalam | Kapal bahan bakar bersih; Pelabuhan otomatis |
| Kota mobilitas dan vertikal | kapasitas · energi · keselamatan | Lift vertikal tambat (padat; satu titik gagal) / Koridor udara (leluasa; padat lalu lintas) | Transportasi kota vertikal; Jaringan koridor udara; Kereta dalam gedung | Taksi udara perkotaan (eVTOL); ‡Menara futuristik |
| Antar-ruang transportasi | jangkauan · biaya · keselamatan | Kapal angkasa (fleksibel; mahal) / Elevator antariksa (murah per ton; rapuh) | Elevator antariksa; Transportasi Bulan-Bumi; Pesawat antar orbit | ‡Roket guna ulang; ‡Material cerdas |
| Transportasi eksotis | kecepatan · risiko · biaya | Teleportasi data (aman; terbatas materi) / Lubang cacing buatan (spekulatif; bahaya) | Teleportasi materi kecil; Transpor lubang cacing mikro (bisa jalan buntu) | ‡Fisika eksotis (Eksotis) |

Terobosan khas: elevator antariksa matang. Jalan buntu khas: vactrain antarbenua tak ekonomis; transportasi eksotis hanya prototipe.

### 4.3 Komputasi & AI

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Arsitektur komputasi baru | kinerja · efisiensi energi · ketahanan | Kuantum (masalah khusus; rapuh) / Fotonik (cepat; sempit) / Biologis (hemat; lambat) | Komputer kuantum toleran galat; Prosesor fotonik; Komputer DNA; Sirkuit superkonduktor skala | Komputasi kuantum terukur; Akselerator AI hemat energi |
| Keluarga AGI dan penerus | kemampuan · keselarasan · biaya energi | Terkendali (aman; lambat) / Terbuka (kuat; risiko insiden) / Terdistribusi (tangguh; sulit diatur) | AGI tersebar; AGI tersertifikasi; Kolektif agen; Penasihat kognitif | AGI |
| Antarmuka manusia-mesin lanjut | bandwidth · invasif · keamanan | Nonbedah (aman; terbatas) / Implan (kuat; risiko identitas) | Antarmuka saraf penuh; Pikiran bersama; Memori eksternal; Realitas simulasi | ‡Antarmuka otak-komputer; Realitas campuran dan telepresensi |
| Simulasi dan model dunia | fidelitas · skala · biaya | Realistis (akurat; berat) / Abstrak (cepat; kasar) | Simulasi planet; Sejarah berandai; Simulasi sosial; Model iklim penuh | Superkomputer eksaskala; Kembaran digital |
| Keamanan dan keselarasan AI | verifikasi · biaya · kemampuan | Ketat (aman; membatasi) / Longgar (kuat; berisiko) | Verifikasi formal AI; Pengawas AI; Penjaga nilai | AGI |
| Robotika dan otonomi fisik | otonomi · ketangkasan · ketahanan | Humanoid (serbaguna; mahal) / Spesialis (efisien; sempit) / Swarm (murah; sulit dikendalikan) | Robot humanoid serbaguna; Robot swarm konstruksi; Robot tak tertembak | Agen otonom dan robotika cerdas |
| Komputasi tepi dan ambient | sebaran · privasi · energi | Tersebar (tahan; rumit) / Terpusat (efisien; titik gagal) | Komputasi ambient; Material berpikir; Debu pintar | Komputasi tepi dan sistem terdistribusi; ‡Nanomaterial |
| Data dan pengetahuan | cakupan · privasi · kualitas | Terpusat (analitik kuat; target) / Terfederasi (privat; kurang terpadu) / Sintetis (tanpa privasi; bias model) | Basis pengetahuan planet; Data sintetis; Arsip hidup; Penjaga data | Basis data dan analitik skala besar; ‡Identitas digital nasional |
| Kesadaran dan kecerdasan buatan eksotis | kemampuan · etika · kendali | Instrumen (aman; terbatas) / Subjek (kuat; hak AI) | AI berhak; Pikiran sintetis; Superintelijen terkendali (hanya jika opsi diaktifkan) | Superintelijen (level 5); ‡Kesadaran eksotis |

Terobosan khas: kuantum toleran galat; AGI tersertifikasi. Jalan buntu khas: AGI tak pernah mencapai tingkat umum; kuantum hanya untuk niche.

### 4.4 Telekomunikasi & internet

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Jaringan kuantum global | jarak · laju · ketahanan | Satelit (luas; cuaca) / Fiber (stabil; jarak) | Internet kuantum; Repeater kuantum; Rangkaian tanpa sadap | Jaringan kuantum dan enkripsi kuantum |
| Jaringan antarplanet | latensi · kapasitas · biaya | Relay besar (kapasitas; mahal) / Satelit kecil (murah; lambat) | Backbone Bulan-Mars; Jaringan tahan jeda; Cermin relay surya | Internet antarplanet |
| Komunikasi imersif | imersi · biaya · keamanan | Holografik (alami; padat bandwidth) / Terhubung saraf (langsung; invasif) | Telepresensi holografik; Komunikasi saraf; Ruang virtual publik | Realitas campuran; ‡Antarmuka otak-komputer |
| Jaringan sensor planet | cakupan · ketahanan · privasi | Debu pintar (menyeluruh; tak terlihat) / Tonggak terpusat (jelas; titik gagal) | Jaringan debu pintar; Sensor global; Peringatan bencana planet | Jaringan 6G; ‡Nanomaterial |
| Media dan informasi | jangkauan · kepercayaan · kontrol | Terbuka (inovasi; hoaks) / Terkurasi (aman; sensor) | Lembaga fakta AI; Platform terverifikasi; Ruang publik pribadi | Platform sosial dan media daring |
| Spektrum dan fisika komunikasi | kapasitas · jarak · biaya | Neutrino (menembus bumi; sulit dibuat) / Gelombang gravitasi (spekulatif; belum teruji) | Komunikasi neutrino; Transceiver tembus bumi; Komunikasi gravitasi (bisa jalan buntu) | ‡Fisika eksotis (Eksotis) |
| Identitas dan privasi digital | privasi · kendali · kemudahan | Berdaulat (aman; rumit) / Dikelola platform (mudah; kontrol) | Identitas berdaulat; Dompet privasi; Kunci kuantum personal | Platform sosial; ‡Identitas digital nasional |
| Infrastruktur komunikasi tahan bencana | ketahanan · cakupan · biaya | Mesh (tahan; lambat) / Satelit pelindung (luas; mahal) | Mesh swa-pulih; Satelit darurat; Menara berumur panjang | Jaringan 6G dan mesh cerdas |

Terobosan khas: repeater kuantum praktis. Jalan buntu khas: komunikasi gravitasi tak berhasil.

### 4.5 Kedokteran

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Regenerasi dan organ | pemulihan · keamanan · biaya | Jaringan (terbatas; aman) / Organ utuh (menggantikan; sangat mahal) | Regenerasi anggota tubuh; Organ buatan seumur hidup; Jantung sintetis | Organ cetak dan transplantasi |
| Penyakit menular lanjut | cakupan · kecepatan · resistensi | Vaksin universal (luas; efek terbatas) / Terapi khusus (tepat; lambat) | Vaksin universal; Antivirus spektrum luas; Antibiotik cerdas; Sistem imun buatan | Vaksin mRNA; Biosekuriti |
| Penyakit saraf dan jiwa | kemanjuran · keamanan · etika | Obat (luas; efek samping) / Stimulasi (tepat; invasif) | Terapi neurodegeneratif; Penyembuh trauma; Penyeimbang mood | Antarmuka otak-komputer |
| Kedokteran presisi dan personal | ketepatan · privasi · biaya | Genomik (tepat; privasi) / Berbasis perilaku (luas; kasar) | Terapi gen personal; Obat cetak personal; Pemantauan tubuh 24/7 | Genomik personal; Wearable |
| Prostetik dan augmentasi | fungsi · biaya · identitas | Pemulihan (diterima; terbatas) / Peningkatan (kuat; kontroversi) | Anggota tubuh bionik; Organ penguat; Mata sintetis | Prostetik cerdas; Augmentasi manusia |
| Penuaan dan kesehatan lansia | usia sehat · biaya · akses | Massal (luas; kecil efeknya) / Terapi lanjut (usia panjang; hanya kaya) | Terapi penuaan lanjut; Penyembuh sendi; Peremajaan menyeluruh | Perpanjangan hidup |
| Pembedahan dan layanan otonom | ketelitian · ketersediaan · biaya | Robot bedah (presisi; mahal) / Rumah sakit otomatis (luas; salah sistematis) | Bedah otomatis; Ruang operasi AI; Mikrobedah nano | Bedah robotik; ‡Agen otonom |
| Kedokteran antariksa dan eksotis | adaptasi · keamanan · biaya | Adaptasi gravitasi (menyesuaikan; kompleks) / Radiasi (bertahan; berat) | Kedokteran Mars; Hibernasi; Penyesuaian tubuh | Pelindung radiasi dan kesehatan antariksa |

Terobosan khas: sistem imun buatan; regenerasi anggota tubuh. Jalan buntu khas: perpanjangan hidup mentok di batas biologis.

### 4.6 Genetika & biotek

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Rekayasa genom lanjut | ketepatan · cakupan · keamanan | Satu gen (aman; sempit) / Genom penuh (kuat; risiko) | Penulisan genom penuh; Penyunting multigen; Genom dari nol | Pengeditan gen presisi; Biologi sintetis |
| Manusia hasil rekayasa | kemampuan · keamanan · etika | Pencegahan penyakit (diterima; sempit) / Peningkatan (kuat; kontroversi) | Manusia penyesuaian iklim; Embrio rekayasa; Sifat kognitif | Pengeditan germline; Augmentasi manusia |
| Ekologi hasil rekayasa | ketahanan · risiko · dampak | Spesies baru (kaya; tak terduga) / Perbaikan spesies (aman; lambat) | Ekosistem rancangan; Tumbuhan penyerap karbon; Spesies pulih | Drive gen; Bioremediasi |
| Organisme buatan | kendali · kemampuan · keamanan | Sel tertutup (aman; terbatas) / Sel terbuka (bebas; risiko) | Sel buatan penuh; Organisme pabrik; Bakteri penambang | Sel buatan dan genom minimal |
| Senjata dan pertahanan biologis | efek · sebaran · penangkal | Penahan (aman; mahal) / Pencegahan (luas; privasi) | Perisai hayati; Pemindai patogen; Penetralisir | Biosekuriti dan deteksi patogen |
| Bioteknologi industri baru | hasil · biaya · pasokan | Skala besar (murah; satu titik gagal) / Terdistribusi (tahan; mahal) | Pabrik sel raksasa; Bio-baja; Biomaterial konstruksi | Pabrik sel (biomanufaktur) |
| Pengobatan genetik massal | cakupan · biaya · ketimpangan | Layanan publik (adil; lambat) / Pasar (cepat; timpang) | Terapi gen massal; Vaksin genetik; Kontrol warisan | Terapi gen; Genomik personal |
| Biologi eksotis dan astrobiologi | keunikan · keamanan · risiko | Isolasi (aman; terbatas) / Eksplorasi (kaya; bahaya) | Kehidupan alternatif; Biologi non-karbon; Sampel luar bumi | ‡Pangkalan Mars; Fisika eksotis |

Terobosan khas: genom dari nol. Jalan buntu khas: peningkatan kognitif tidak banyak berhasil.

### 4.7 Industri & material

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Nanomanufaktur | presisi · laju · keamanan | Terpusat (aman; lambat) / Terdistribusi (luas; sulit diawasi) | Perakit molekuler; Pabrik pribadi; Mesin atom | Manufaktur molekuler |
| Material cerdas | respons · umur · biaya | Struktur (awet; mahal) / Permukaan (murah; terbatas) | Material penyembuh; Logam berbentuk memori; Kain adaptif | Material cerdas dan penyembuh sendiri |
| Material eksotis | kekuatan · berat · biaya | Karbon (ringan; langka) / Keramik (tahan panas; berat) | Serat ruang; Superkonduktor suhu kamar; Logam metastabil | Nanomaterial; Magnet superkonduktor |
| Pabrik otonom penuh | otonomi · fleksibilitas · ketahanan | Lini tunggal (efisien; kaku) / Sel fleksibel (luwes; mahal) | Pabrik tanpa pekerja; Pabrik terbang; Perakit mikro | Pabrik lampu mati; ‡AGI |
| Penambangan dan sumber daya lanjut | hasil · lingkungan · jarak | Dalam bumi (dekat; kerusakan) / Luar bumi (kaya; jauh) | Tambang dasar laut; Tambang asteroid; Ekstraksi mineral dari air laut | Penambangan otonom dan dalam; ‡Penambangan asteroid |
| Daur ulang sempurna | pemulihan · energi · mutu | Molekuler (bersih; boros energi) / Mekanis (murah; mutu turun) | Daur ulang atomik; Material tanpa limbah; Pemisah isotop | Daur ulang tertutup dan ekonomi sirkular |
| Mesin dan energi mekanik | efisiensi · berat · umur | Presisi nano (efisien; rapuh) / Kokoh (tahan; berat) | Mesin hampir tanpa gesekan; Aktuator cerdas; Roda gigi molekuler | Nanomaterial |
| Manufaktur luar angkasa | produk · pasokan · biaya | Gravitasi mikro (material khusus; sedikit) / Skala besar (struktur; lambat) | Galangan orbit; Kristal gravitasi nol; Cetak 3D luar angkasa | ‡Pabrik orbital |

Terobosan khas: superkonduktor suhu kamar. Jalan buntu khas: nanomanufaktur terbatas laboratorium.

### 4.8 Pertanian & pangan

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Pangan sintetis | biaya · rasa · skala | Biomassa (murah; kualitas) / Fermentasi presisi (konsisten; energi) | Pangan dari udara; Protein sel; Karbohidrat sintetis | Pangan sintetis dari karbon dan biomassa |
| Pertanian terkendali | hasil · energi · lahan | Vertikal (lahan kecil; boros energi) / Rumah kaca besar (murah; lahan) | Kota pertanian; Pertanian bawah tanah; Pertanian apung | Pertanian vertikal; Arkologi |
| Tanaman rekayasa lanjut | hasil · ketahanan · penerimaan | Tahan ekstrem (aman; hasil rendah) / Hasil tinggi (panen besar; rentan) | Tanaman gurun; Padi air asin; Gandum antikarbon | Tanaman tahan iklim; Rekayasa genom lanjut |
| Pertanian otonom | otonomi · biaya · cakupan | Flotilla (murah; sempit) / Lahan raksasa (efisien; satu titik gagal) | Pertanian tanpa petani; Drone panen; Perawatan tanaman otomatis | Robot panen otonom |
| Peternakan dan sumber hewani alternatif | biaya · rasa · budaya | Kultur sel (hemat; penolakan budaya) / Hewan hasil rekayasa (familiar; etika) | Daging kultur massal; Susu sintetis; Ikan kultur | Daging hasil kultur sel |
| Pangan antariksa | kemandirian · berat · energi | Siklus tertutup (hemat; rapuh) / Impor (mudah; mahal) | Kebun Bulan; Pangan Mars; Daur ulang limbah | ‡Habitat dan daur hidup tertutup |
| Tanah dan ekosistem | kesuburan · keanekaragaman · cepat | Pulih alami (lestari; lambat) / Rekayasa (cepat; risiko) | Tanah buatan; Mikroba tanah rancangan; Restorasi gurun | Restorasi ekosistem dan hutan; Rekayasa mikrobioma |
| Pangan fungsional dan personal | kesehatan · biaya · privasi | Kesehatan publik (luas; paternalistik) / Pasar (beragam; timpang) | Pangan obat; Pangan cetak personal; Diet genomik | Genomik personal; Cetak 3D |

Terobosan khas: pangan dari udara. Jalan buntu khas: kebun orbit tak ekonomis.

### 4.9 Air & lingkungan

| Keluarga | 3 sumbu | Arah varian khas | Contoh teknologi yang dibangkitkan | Prasyarat umum |
|---|---|---|---|---|
| Rekayasa iklim planet | efektivitas · efek samping · ketergantungan | Aerosol (murah; musim hujan bergeser) / Cermin (terkendali; rapuh) / Awan laut (lokal; efek tak terduga) | Cermin orbit penahan surya; Pemutih awan laut; Debu pemantul | Geoengineering surya |
| Penghapusan karbon | volume · energi · penyimpanan | Mineralisasi (permanen; lokasi) / Biologis (alami; lahan) | Penyerap karbon industri; Pabrik batu karbonat; Hutan hasil rekayasa | Penyimpanan karbon mineral; Bioenergi dengan penangkapan karbon |
| Air dan desalinasi lanjut | volume · energi · kemurnian | Membran (hemat; rapuh) / Termal (kuat; boros) | Desalinasi nol energi; Panen kabut; Awan air buatan | Desalinasi hemat energi |
| Pemulihan ekosistem | luas · kecepatan · keanekaragaman | Alami (lestari; lambat) / Rekayasa (cepat; hasil seragam) | Terumbu buatan; Hutan cepat tumbuh; Rawa hasil rekayasa | Restorasi ekosistem dan hutan; ‡Ekologi hasil rekayasa |
| Pengelolaan cuaca dan bencana | efektivitas · jangkauan · efek samping | Peredam (melindungi; efek hilir) / Pengarah (mengatur; sengketa) | Penahan badai; Pengatur hujan; Peredam gempa | Modifikasi cuaca; Pemantauan iklim |
| Pengelolaan limbah dan polusi | pemulihan · biaya · risiko | Penguraian biologis (bersih; lambat) / Pemusnahan (cepat; energi) | Penguraian plastik; Pembersih laut; Netralisir limbah nuklir | Bioremediasi; Daur ulang plastik |
| Ketahanan pesisir dan kota | perlindungan · biaya · ekologi | Tembok (pasti; mahal) / Adaptif (lestari; kurang tahan) | Kota terapung; Tanggul adaptif; Perisai badai | ‡Kota terapung dan pesisir adaptif |
| Atmosfer dan terraforming dasar | efek · lama · risiko | Skala kecil (aman; lambat) / Skala planet (besar; tak terbalikkan) | Penyesuai atmosfer Mars; Pemulih ozon; Penyeimbang atmosfer | Rekayasa iklim planet; ‡Pangkalan Mars |

Terobosan khas: desalinasi nol energi. Jalan buntu khas: rekayasa iklim menimbulkan efek samping yang membatalkannya.
