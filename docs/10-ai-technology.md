# 10 — AI sebagai Teknologi di Dunia Game

Tujuan dokumen: mendefinisikan kecerdasan buatan sebagai teknologi di dalam dunia game (bukan fitur AI pemain/NPC), dampaknya pada ekonomi, politik, perang, dan risikonya, seluruhnya di atas building block.

Status: Draft konsep — belum ada kalkulasi. Seluruh tingkat AI adalah ASUMSI DESAIN, bukan prediksi dunia nyata.

Dokumen terkait: [Visi](00-vision.md) · [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Waktu & tick](03-time.md) · [Data dunia 2000](04-world-data-2000.md) · [Ekonomi & sumber daya](05-economy-resources.md) · [Populasi & masyarakat](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset & tech](09-research-tech.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Rencana prototipe](13-prototype-plan.md) · [Glosarium](glossary.md)

---

## 1. Tujuan

- AI adalah pendorong perubahan terbesar yang dibayangkan di abad ini; permainan 2000–2500 harus punya jawaban atas "apa yang terjadi bila pekerjaan, perang, dan riset berubah drastis".
- Menjadi **uji terbaik prinsip emergent**: contoh UBI di brief harus muncul sendiri (AI → resep butuh sedikit pekerja → kebutuhan "pekerjaan" tak terpenuhi → kepuasan Pekerja dan Stabilitas turun → aktor pemerintah/penasihat menilai UBI terbaik → memakan modal politik dan membuat Elite/bisnis marah lewat pajak).
- Menunjukkan bahwa AI bukan jalan pintas menang: ada syarat (chip, energi, data, talenta), biaya, dan risiko.
- Menghindari **penyalahgunaan balance**: mencegah satu negara melarikan diri karena AI mempercepat riset tanpa pengimbang.
- Menjadi dasar fitur penasihat pemain yang makin pintar seiring tech AI dalam game ([11](11-actors-decisions.md)).

## 2. Ide utama

AI adalah **cabang teknologi** (lihat [09](09-research-tech.md)) dengan lima tingkat. Setiap tingkat adalah paket data: modifier pada resep (produktivitas, kebutuhan tenaga kerja), resep baru (pusat data, pabrik robot, drone otonom), dan opsi kebijakan baru (pajak robot, larangan AI militer, hak AI). Kekuatan AI sebuah negara adalah **hasil dari stok**: chip × energi × data × talenta **[DISEPAKATI, D-42]**. AI adalah satu cabang riset dengan lima level ini; ia mempercepat riset cabang lain tetapi dibatasi oleh stok tersebut (talenta = peneliti, D-133). Katalog teknologi cabang ini ada di [09a](09a-katalog-teknologi.md). Dampak sosial/politiknya tidak ditulis tangan; mereka **muncul** dari perubahan resep dan kebutuhan.

> Catatan penting: tingkat, urutan, dan label di bawah adalah **asumsi desain** untuk keperluan game. Dokumen ini tidak memprediksi bahwa dunia nyata akan mengikuti jalur ini. Waktu kemunculan tiap tingkat **procedural** (tergantung investasi dunia dan seed), mungkin tidak pernah tercapai di beberapa seed.

## 3. Konsep & elemen

### 3.1 Lima tingkat AI **[DISEPAKATI, D-41]**

| Tingkat | Nama | Ciri utama |
|---|---|---|
| 1 | AI sempit | Analitik, prediksi, rekomendasi; produktivitas kecil di banyak sektor |
| 2 | AI generatif/asisten | Otomatisasi pekerjaan kerah putih mulai; deepfake dan manipulasi informasi |
| 3 | Agen otonom & robotika | Otomatisasi industri dan logistik besar; pengangguran massal berpotensi muncul |
| 4 | AGI | Lompatan riset; tata kelola berbasis AI; kekuasaan terkonsentrasi bagi pemilik |
| 5 | Superintelijen (opsional) | Risiko tinggi; mengubah aturan permainan; dapat dinyalakan/dimatikan di pengaturan |

- Tingkat 5 adalah **opsional** dan terkait pertanyaan realistis vs fiksi ilmiah (3.8).
- Tingkat tidak mulai dari 0 pada 2000: sesuai keadaan nyata 2000, sebagian negara sudah punya tingkat 1 awal (analitik/mesin pencari) dan sisanya belum.
- Kemunculan tiap tingkat: ditentukan oleh akumulasi pengetahuan AI dunia + ketersediaan chip/energi; negara pelopor punya keunggulan sementara, difusi menyebarkannya.
- Hanya sebagian negara yang mencapai tingkat tinggi; sisanya menjadi pengguna/importir atau tertinggal.

### 3.2 Syarat: chip, energi, data, talenta **[DISEPAKATI, D-42]**

Kekuatan AI suatu negara/korporasi sebanding dengan kombinasi:
- **Chip**: butuh industri semikonduktor dan mineral strategis (tanah jarang, litium, silikon). Kapasitas fabrikasi terkonsentrasi di sedikit negara → titik rawan.
- **Energi**: pusat data besar membutuhkan listrik besar; energi menjadi pembatas nyata (bersaing dengan kebutuhan rumah tangga dan industri).
- **Data**: tergantung populasi digital, jaringan internet, aturan privasi (kebijakan), dan keterbukaan; negara otoriter mengumpulkan lebih banyak data tetapi mungkin kehilangan inovasi.
- **Talenta**: peneliti dan insinyur, terkait pendidikan, kebebasan, brain drain (Stabilitas rendah mempercepatnya).
- Kelemahan satu faktor membatasi hasil: tanpa chip tidak ada skala; tanpa energi pusat data berhenti; tanpa talenta kemajuan lambat. Ini menjadi **pengimbang alami** terhadap pemimpin yang kabur.

### 3.2a Kontrol pemain: program AI **[DISEPAKATI, D-68]**

- Pemain mendanai satu **"program AI"** dan membangun kapasitas (pusat data, energi). Hanya itu tuasnya.
- Rantai tambang → fab → pusat data berjalan di latar belakang (resep dan jaringan pasokan); pemain tidak memesan chip atau mengatur fab satu per satu. Tooltip menelusuri hambatan ("kapasitas tertahan: pasokan chip" / "energi").

### 3.2b Detail rantai AI **[DISEPAKATI, D-74]**

- **Air pendingin:** pusat data butuh air pendingin; masalah bagi negara kering, makin buruk saat krisis iklim.
- **Cip cepat usang:** generasi baru membuat cip lama tidak efisien → penggantian terus-menerus (biaya berulang, bukan sekali beli).
- **Menyewa komputasi:** menyewa dari pusat data negara lain cepat, tetapi membuat ketergantungan; bisa diputus saat konflik.
- **Mengimpor cip:** lebih murah daripada fab sendiri, tetapi bisa diembargo.
- **Keunggulan energi:** negara dengan energi murah dan melimpah (hidro, nuklir, surya gurun, kelak fusi) punya keunggulan AI; rantai Energi → AI → Ekonomi dan Militer membuat transisi energi menjadi strategis.
- **Dampak ke rakyat dan iklim:** banyak pusat data menaikkan permintaan listrik → harga listrik naik bagi rakyat dan pabrik → kepuasan turun (Stabilitas), dan CO₂ naik bila pembangkitnya fosil.
- Semua efek ini muncul dari stok, resep, harga (block 8), dan modifier; tidak ada aturan khusus.

### 3.2c Varian AI dan larangan ekspor cip **[DISEPAKATI, D-76, D-78]**

- AI adalah template teknologi; tiap negara menghasilkan varian sendiri sesuai kondisinya, dipilih pemain satu klik dari 2–3 arah: hemat energi, sangat kuat, atau berorientasi militer. Negara berenergi murah condong ke yang kuat; negara berenergi terbatas ke yang hemat. Lihat [09](09-research-tech.md) 3.11.
- Cip/teknologi adalah satu kategori dagang ([05](05-economy-resources.md) 3.12). Pemain bisa melarang ekspor cip agar saingan tak mampu membangun AI; sebaliknya negara yang bergantung impor cip rentan: pemasok melarang ekspor → program AI dan produksi tank modern macet → bangun fab sendiri (mahal, lambat) atau cari pemasok lain (lebih mahal).

### 3.3 Geopolitik rantai pasok chip

- Produsen chip terpusat = ketergantungan global; negara konsumen rentan.
- **Alat politik**: pembatasan ekspor chip dan alat produksinya, embargo, subsidi industri semikonduktor, nasionalisasi, sabotase/siber/spionase terhadap fab.
- **Ketegangan di sekitar negara produsen**: nilai strategis tinggi → insentif invasi/blokade/perlindungan; sekutu menimbang risiko vs ekonomi. Semua ini muncul dari mesin keputusan aktor yang melihat stok chip sebagai kelangkaan.
- **Dampak balik**: embargo mendorong negara target berinvestasi swasembada (riset, spionase) → fragmentasi rantai pasok → biaya naik → inflasi teknologi.
- **Mineral strategis**: rare earth, litium, gallium dsb. menjadi sumber pengaruh bagi negara penghasil; embargo mineral membalas embargo chip.
- Penghubung ke [05](05-economy-resources.md) (sumber daya) dan [08](08-war.md) (perang/blokade).

### 3.4 Dampak per bidang

| Bidang | Dampak positif | Dampak negatif / risiko | Cara muncul (building block) |
|---|---|---|---|
| Ekonomi | Produktivitas naik, sektor baru | Pengangguran, ketimpangan melebar, konsentrasi modal | Resep butuh sedikit pekerja; kebutuhan "pekerjaan" turun; modal terkonsentrasi → kekuasaan elit |
| Pemerintahan | Birokrasi efisien, korupsi turun, kapasitas negara naik | Keputusan opak, ketergantungan, "tata kelola AI" menggeser Arah Negara ke otoriter | Modifier kapasitas negara; bobot kekuasaan bergeser |
| Pengawasan | Stabilitas naik, separatisme sulit | Kebebasan turun, Kelas menengah marah, tirani | Modifier pada Stabilitas dan kebocoran pajak; kebutuhan "kebebasan" turun, Arah Negara bergeser ke otoriter |
| Riset | Percepatan penemuan | Pemimpin bisa kabur terlalu jauh | Resep riset lebih produktif; dibatasi chip, energi, difusi (3.7) |
| Kesehatan | Diagnosa, obat baru, usia hidup naik | Ketimpangan akses, isu etis | Modifier kesehatan; kebutuhan tertentu terpenuhi; opsi hukum baru |
| Media | Personalisasi, produktivitas konten | Deepfake, propaganda, manipulasi opini | Modifier pada kepuasan dan kekuasaan kelompok; probabilitas skandal |
| Siber | Pertahanan otomatis | Serangan siber otomatis, lumpuhnya infrastruktur | Resep serangan/pertahanan; stok infrastruktur bisa terdampak |
| Masyarakat | Waktu luang, layanan lebih murah | Kebutuhan nilai/identitas sebagian kelompok terganggu; hak AI sebagai opsi kebijakan | Efek pada kebutuhan kelompok menggeser Stabilitas |

### 3.5 Respons kebijakan yang seharusnya muncul sendiri

Tidak ada skrip "jika AI maka UBI". Respons muncul dari mesin keputusan aktor pemerintah (NPC) dan dari penilaian penasihat pemain:

- **Pajak robot**: menilai bahwa pajak pada otomasi mengembalikan pendapatan bagi Pekerja; Elite/bisnis menolak karena dampak ke laba — hasil tergantung kekuasaan relatif (bobot Arah Negara).
- **UBI (pendapatan dasar)**: ketika kebutuhan pekerjaan/pendapatan Pekerja tak terpenuhi dan Stabilitas turun, aksi dengan manfaat terbaik bagi mereka mungkin UBI; mengadopsinya memakan modal politik dan membuat Elite/bisnis marah lewat pajak.
- **Pelatihan ulang (retraining)** dan pendidikan: aksi dengan hasil tertunda (efek 15–20 tahun) → hasilnya sering dinikmati pemimpin berikutnya sehingga pemimpin dengan horison pendek cenderung menghindarinya.
- **Larangan/regulasi AI**: kelompok yang kehilangan pekerjaan/nilai menekan Stabilitas; negara lain tidak melarang sehingga mendapat keunggulan → dilema.
- **Jam kerja lebih pendek, jaminan pekerjaan negara, nasionalisasi AI, redistribusi kepemilikan**: opsi kebijakan lain dalam data.
- Hasil berbeda tiap seed: ada dunia yang jatuh ke ketimpangan ekstrem, ada yang jaring pengaman stabil.
- Semua opsi di atas adalah **data opsi kebijakan** ([07](07-politics-law.md)), bukan skrip.

### 3.6 AI untuk perang

Kapabilitas dan konsekuensi (rinci di [08](08-war.md)):

| Kapabilitas | Efek | Konsekuensi |
|---|---|---|
| Drone & kawanan otonom | Kuat, murah, sedikit korban sendiri | Dukungan publik jatuh lebih lambat → ambang perang turun |
| Komando AI | Keputusan lebih cepat, bonus tempur | Perlombaan kecepatan; manusia "dalam loop" makin sedikit |
| Intelijen AI | Fog of war berkurang | Kejutan strategis sulit; pihak yang tertinggal rentan |
| Penargetan AI | Presisi lebih tinggi | Korban sipil bisa turun (presisi) atau naik (skala lebih besar, kesalahan sistematis) — hasil tergantung kualitas dan hukum |
| Siber AI | Lumpuhkan listrik/komunikasi | Serangan tanpa deklarasi; ambang eskalasi kabur |
| Pertahanan udara AI | Intersepsi rudal/drone | Perlombaan serang vs pertahanan |

Konsekuensi sistemik:
- **Perang lebih mudah dimulai**: korban sendiri sedikit → kepuasan publik tak turun → biaya politik rendah.
- **Insiden eskalasi**: sistem otonom salah menembak atau salah baca sinyal → memicu perang yang tidak diinginkan; probabilitas dari tingkat otonomi, tekanan waktu, kualitas pengawasan.
- **Perlombaan senjata AI**: tak ada negara mau tertinggal; dilema keamanan.
- **Perjanjian pelarangan senjata otonom**: muncul sebagai opsi hukum internasional; bergantung pada keseimbangan kekuasaan; negara yang melanggar dapat dikenakan sanksi, tetapi verifikasi sulit.
- Efek balik: kehilangan manusia di medan perang → militer manusia (kelompok kekuasaan) melemah; di sisi lain pemilik sistem AI menguat.
- **Efek politik tentara robot [DISEPAKATI, D-65]:** tentara menjadi robot → bobot kekuasaan kelompok Militer menyusut dan rem represi hilang: negara bisa menjaga Stabilitas dengan paksa tanpa persetujuan Militer. Pengendali sistem robot memegang kekuasaan besar: pemerintah bisa menindas tanpa takut prajurit menolak menembak. Secara historis prajurit yang menolak sering menjadi rem terakhir; dengan robot rem itu hilang, sehingga Arah Negara bergeser ke otoriter.
- **Tanpa strategi dominan:** tentara sukarela + senjata otonom kuat bagi negara kaya berteknologi tinggi pada era lanjut, tetapi punya penangkal (embargo cip, siber, atrisi lawan wajib militer massal, okupasi butuh manusia, larangan internasional). Contoh lengkap di [08](08-war.md) 3.17.

### 3.7 Risiko pemimpin kabur dan pengimbangnya

Masalah desain terbesar: AI mempercepat riset → pemimpin makin cepat → 300 tahun terakhir membosankan.

Pengimbang yang tersedia (semuanya dari building block, bukan "rubber band" yang ditempel):

- **Batas chip, energi, dan data**: pertumbuhan AI memakan sumber daya yang makin mahal; sumber daya terbatas.
- **Difusi**: teknologi menyebar lewat perdagangan, spionase, migrasi; tertinggal murah untuk mengejar.
- **Diminishing returns** pada pengetahuan frontier (konseptual; angka nanti).
- **Reaksi politik internal**: pengangguran massal → Stabilitas turun (produktivitas, kebocoran pajak, brain drain); pemimpin AI paling rentan terhadap tingkat ekstrem Stabilitas jika tak merespons.
- **Reaksi eksternal**: negara lain membentuk koalisi, sanksi, embargo chip balik, sabotase siber.
- **Overextension**: negara besar terlalu bergantung pada satu rantai pasok.
- **Risiko AI sendiri** (3.8) yang menimpa pemimpin lebih dahulu.
- **Hukum**: pembatasan/perjanjian internasional.
- **Kejenuhan permintaan**: produktivitas tidak otomatis jadi kepuasan bila ketimpangan.
- Verifikasi lewat tes headless: seed dengan pemimpin kabur harus tetap menghasilkan dunia dinamis; jika tidak, penyetelan pengimbang disesuaikan (menunggu prototipe).

### 3.8 Peristiwa risiko AI (opsional) dan pertanyaan terbuka realistis vs fiksi ilmiah

Opsi yang dapat diaktifkan di pengaturan:
- **Krisis pasar karena AI trading**: kontagion keuangan lewat jaringan.
- **Keputusan aneh AI pemerintah**: AI tata kelola membuat kebijakan di luar niat; muncul dari perbedaan antara tujuan yang ditetapkan dan kebutuhan nyata rakyat.
- **Insiden AI tak terkendali (era akhir)**: krisis global; dapat berupa kegagalan infrastruktur, manipulasi besar-besaran, atau skenario fiksi ilmiah.
- Semua dipicu probabilitas dari kondisi (tingkat AI, pengawasan regulasi, tekanan kompetisi), bukan skrip.

**Pertanyaan terbuka (belum diputuskan pengguna)**: apakah hanya risiko realistis, atau fiksi ilmiah (superintelijen yang mengubah aturan) diperbolehkan di akhir? **[USULAN]**: tombol pengaturan tiga posisi: mati / realistis / fiksi ilmiah.

### 3.9 Ide penasihat

- Penasihat pemain (menteri/kabinet) menyarankan aksi. **Semakin tinggi tech AI di dalam game milik negara pemain, semakin pintar nasihatnya**: tahun 2000 sering salah/tidak lengkap; abad ke-22 hampir sempurna **[USULAN]**.
- Kualitas nasihat adalah modifier pada kualitas prediksi efek aksi (akurasi estimasi) — bukan sistem terpisah.
- Dampak desain: pemain yang tertinggal AI mendapat nasihat lebih buruk (menambah tekanan), sementara pemain di dunia AI tinggi dapat mendelegasikan lebih banyak.
- Risiko: nasihat "terlalu sempurna" membuat permainan otomatis; perlu pilihan (nilai/preferensi) tetap ada di tangan pemain.
- Detail lengkap di [11-actors-decisions.md](11-actors-decisions.md).

## 4. Bagaimana dibangun dari building block

| Building block | Peran AI |
|---|---|
| 1. **Stok** | Chip, daya komputasi, data, talenta AI, pusat data (kapasitas), robot/drone (aset), tingkat AI (status per negara), kapasitas energi |
| 2. **Resep** | Pusat data (chip + energi → komputasi); riset AI (uang + peneliti + komputasi → pengetahuan); pabrik chip; produksi barang dengan lebih sedikit pekerja (resep dimodifikasi tech); drone/kawanan; serangan/pertahanan siber |
| 3. **Kebutuhan → kepuasan** | Kebutuhan "pekerjaan" kelompok pekerja/kelas menengah turun saat otomasi; kebutuhan "kebebasan" turun dengan pengawasan; kebutuhan kesehatan naik dengan AI medis; harga listrik naik karena pusat data menekan kepuasan |
| 4. **Modifier** | Setiap tingkat AI = paket modifier (produktivitas, kapasitas negara, pengawasan, fog of war, kualitas nasihat). Kebijakan AI (regulasi/larangan) = modifier yang menonaktifkan/menggeser resep |
| 5. **Kekuasaan** | Kepemilikan AI dan chip menjadi sumber kekuasaan (elit/korporasi); pengawasan menggeser Arah Negara; Militer manusia melemah relatif; Pekerja yang menganggur menekan Stabilitas |
| 6. **Aktor & keputusan** | Pemerintah NPC/penasihat memilih pajak robot, UBI, larangan, perlombaan sebagai kandidat aksi; negara memutuskan embargo chip/invasi; penasihat AI sebagai aktor penasihat; korporasi AI sebagai aktor |
| 7. **Jaringan & penyebaran** | Difusi tech AI, rantai pasok chip, kontagion keuangan AI-trading, penyebaran misinformasi/deepfake, serangan siber menjalar, embargo dan pemutusan sewa komputasi = pemutusan sisi |
| 8. **Harga & probabilitas** | Harga chip, listrik, tenaga kerja (upah turun/naik), probabilitas insiden eskalasi, krisis pasar, insiden AI tak terkendali dari kondisi |

### Contoh emergensi

- **UBI**: AI tingkat 3 → resep butuh sedikit pekerja → kebutuhan pekerjaan tak terpenuhi → kepuasan Pekerja dan Stabilitas turun → aktor pemerintah/penasihat menilai UBI terbaik → mengadopsinya memakan modal politik, anggaran naik, dan Elite/bisnis marah lewat pajak → pajak robot dipertimbangkan sebagai kompromi → hasil tergantung kekuatan relatif.
- **Energi → AI → Ekonomi**: banyak pusat data → permintaan listrik naik → harga listrik naik → kepuasan Pekerja turun dan CO₂ naik (bila fosil) → transisi energi menjadi keputusan strategis.
- **Geopolitik chip**: negara A bergantung pada chip dari negara B → pasokan terancam → mesin keputusan A menimbang: impor lebih mahal / investasi swasembada / menekan B / merebut → bila skor terbaik, konflik di sekitar B → harga chip naik di seluruh dunia → industri global melambat.
- **Insiden eskalasi**: sistem pertahanan otonom salah deteksi → serangan balasan → hubungan memburuk → mobilisasi → perang tak diinginkan → perjanjian senjata otonom diusulkan setelahnya.

## 5. Keterhubungan dengan sistem lain

- [12 Masa depan procedural](12-procedural-future.md) 3.15: event global teknologi (insiden AI, virus siber global, terobosan besar) dan badai matahari yang paling melumpuhkan negara paling bergantung pada AI/elektronik.
- [05 Ekonomi](05-economy-resources.md): sektor, produktivitas, energi, pengangguran, ketimpangan, mineral strategis, chip.
- [06 Populasi](06-population-society.md): pekerjaan, kepuasan, Stabilitas, pendidikan/talenta, usia hidup.
- [07 Politik & hukum](07-politics-law.md): opsi kebijakan AI, pajak robot, UBI, larangan, perjanjian internasional, pengawasan.
- [08 Perang](08-war.md): kapabilitas AI militer, insiden eskalasi, perlombaan senjata, siber.
- [09 Riset & tech](09-research-tech.md): AI sebagai cabang tech; percepatan riset dan pengimbangnya.
- [11 Aktor & keputusan](11-actors-decisions.md): penasihat, otomatisasi untuk pemain, AI sebagai aktor.
- [12 Masa depan procedural](12-procedural-future.md): waktu tingkat AI procedural, peristiwa risiko, era.
- [03 Waktu](03-time.md): riset besar tahunan, insiden mingguan.

## 6. Perubahan jangka panjang 2000→2500

- 2000–2050: AI tingkat 1–2; otomasi kerah putih; deepfake; perlombaan chip; kebijakan awal.
- 2050–2150: tingkat 3 (waktu procedural): otomasi industri & logistik, ketimpangan, UBI/pajak robot, drone otonom dominan, perjanjian senjata otonom.
- 2150–2300: tingkat 4 (jika tercapai): tata kelola AI, riset melompat, pasca-nasional; konsentrasi kekuasaan vs desentralisasi.
- 2300–2500: tingkat 5 opsional, kolonisasi dibantu AI; atau masyarakat pasca-kelangkaan yang stabil / krisis AI tergantung seed.
- Dunia tanpa tingkat tinggi (karena krisis, perang, kekurangan energi) tetap valid dan menarik.
- Jadwal tingkat AI **procedural**: ditentukan investasi dunia dan seed, bukan tanggal tetap.

## 7. Masuk prototipe?

**Masuk (minimal)**:
- Satu teknologi "otomasi" fiktif yang mengubah resep butuh lebih sedikit pekerja → menguji alur UBI/pajak robot.
- Satu stok "chip" dan satu resep pusat data sederhana untuk uji pembatas.
- Opsi kebijakan "pajak otomasi" dan "tunjangan dasar" sebagai data.

**Menunggu**:
- Lima tingkat lengkap, geopolitik chip penuh, AI militer, penasihat pintar, peristiwa risiko, treaty senjata otonom, tingkat 5.

## 8. Pertanyaan terbuka

1. Realistis saja vs fiksi ilmiah akhir? (belum diputuskan pengguna)
2. Apakah tingkat AI global atau per negara (nilai terpisah)? **[USULAN]**: per negara dengan difusi.
3. Seberapa cepat diminishing returns agar pemimpin tidak kabur tanpa membuat AI tak berguna?
4. Apakah "hak AI / warga robot" dimasukkan sebagai opsi hukum? (disebut di brief sebagai hukum masa depan)
5. Bagaimana penasihat "lebih pintar" diwujudkan teknis tanpa membuat game main sendiri?
6. Perlukah aktor korporasi AI terpisah yang bisa menjadi kekuatan politik?
7. Bagaimana data awal 2000 untuk kapasitas semikonduktor dan talenta, dan lisensinya?
8. Seberapa besar insiden eskalasi dibolehkan sebelum terasa "tidak adil" bagi pemain?
