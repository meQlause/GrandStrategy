# 02 — Building Block Fondasi (Inti Emergent)

Tujuan dokumen: menjelaskan prinsip emergent dan 8 building block yang menjadi satu-satunya fondasi seluruh simulasi. Semua sistem lain (ekonomi, perang, politik, riset, iklim, AI) adalah *komposisi* dari 8 blok ini.

Status: Draft konsep — belum ada kalkulasi. Arah 8 blok = **[DISEPAKATI]**; daftar contoh isi per blok = **[USULAN]**.

Dokumen terkait: [Visi](00-vision.md) · [Keputusan](01-decisions.md) · [Waktu](03-time.md) · [Ekonomi](05-economy-resources.md) · [Populasi](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset](09-research-tech.md) · [AI](10-ai-technology.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Prototipe](13-prototype-plan.md) · [Glosarium](glossary.md)

Catatan format: dokumen ini fondasi itu sendiri, jadi template 8 bagian dipakai secara adaptif (lihat daftar isi di bawah).

## Daftar isi
1. Tujuan
2. Prinsip emergent (ide utama)
3. Delapan building block, satu per satu
4. Bagaimana blok-blok saling berinteraksi (satu tick utuh)
5. Jejak emergence langkah demi langkah (4 contoh)
6. Cara menambah konten baru tanpa kode
7. Risiko yang diketahui dan penangkalnya
8. Keterhubungan, perubahan jangka panjang, masuk prototipe, pertanyaan terbuka

---

## 1. Tujuan

Game ini mensimulasikan dunia selama 500 tahun (2000–2500). Dalam rentang itu akan ada teknologi yang belum ditemukan, hukum yang belum terpikirkan, negara yang belum ada, dan krisis yang belum pernah terjadi. Menulis aturan tangan untuk setiap kemungkinan itu mustahil dan akan rapuh.

Karena itu fondasinya dibuat sangat kecil: **8 jenis building block + perhitungan generik**. Semua yang menarik (perang, resesi, keruntuhan negara, UBI, krisis iklim) harus *muncul* dari interaksi blok, bukan ditulis sebagai skrip. **[DISEPAKATI]**

## 2. Prinsip emergent (ide utama)

### 2.1 Apa yang kita lakukan dan tidak lakukan
- **Tidak**: menulis aturan khusus seperti "jika AI maju maka buruh marah", "jika harga minyak naik maka perang", "jika Pekerja kuat maka UBI".
- **Ya**: mendefinisikan *benda* (stok), *cara benda berubah* (resep), *apa yang diinginkan kelompok* (kebutuhan), *paket perubahan* (modifier), *siapa yang menentukan* (kekuasaan & aktor), *bagaimana sesuatu menjalar* (jaringan), dan *bagaimana harga/kejadian muncul dari angka* (harga & probabilitas).
- Reaksi, perang, dan kebijakan adalah *akibat* dari angka yang berjalan, bukan sesuatu yang kita deklarasikan.

### 2.2 Konten = data, mesin = generik
- Mesin (kode) hanya tahu cara: menyimpan stok, menjalankan resep, menghitung kepuasan, menerapkan modifier, membandingkan kekuasaan, memilih aksi, menyebarkan lewat jaringan, menghitung harga/probabilitas.
- Konten (data) adalah daftar: stok apa saja, resep apa saja, kebutuhan apa saja, modifier apa saja, aksi apa saja. Menambah teknologi tahun 2300 = menambah baris data. **[DISEPAKATI]**

### 2.3 Simulasi dalam, kontrol sederhana **[DISEPAKATI, D-66]**
- Kalkulasi (kepuasan tiap kelompok, kekuasaan, harga, utang, rantai pasok) tetap dalam di bawah kap; itu yang membuat dunia emergent.
- Pemain **tidak** mengelola detailnya. Ia memegang sedikit tuas besar (kebijakan, tingkat anggaran, tarif dan sanksi, prioritas produksi, program AI) dan melihat hasilnya; tooltip menjelaskan "mengapa" dengan menelusuri rantai sebab.
- Pemain adalah bangsa, bukan presiden: tidak ada parlemen, pemilu, partai, protes, obligasi, atau mata-mata individual untuk dikelola. Abstraksi ini hanya di lapisan kontrol; blok dan perhitungannya tidak berkurang.
- Uji untuk fitur baru: bila fitur menuntut pemain mengelola detail yang bisa dihitung otomatis, jadikan perhitungan di bawah kap dan tampilkan hasilnya saja.

### 2.4 Uji kelulusan prinsip ini
Jika sebuah fitur baru *hanya bisa* ditambahkan dengan menulis kode khusus untuk fitur itu (bukan data), fitur itu melanggar prinsip dan harus dirancang ulang menjadi komposisi blok. Ini adalah "tes bau" yang dipakai setiap agen yang menambah fitur.

### 2.5 Mengapa ini cocok untuk game 500 tahun
- Replayability: dunia berbeda tiap seed karena perhitungan yang sama menghasilkan lintasan berbeda.
- Skala konten: beberapa ratus teknologi/hukum cukup sebagai data; tidak perlu ribuan skrip.
- Kejutan yang bisa dijelaskan: setiap kejadian punya rantai sebab yang bisa ditelusuri (penting untuk tooltip "mengapa ini terjadi?").

---

## 3. Delapan building block

Setiap blok dijelaskan dengan: apa itu, apa yang diwakilinya, contoh di tiap sistem, apa yang *sengaja tidak* dilakukannya.

### Blok 1 — Stok (stock)

**Apa itu.** Semua hal yang bisa dihitung disimpan sebagai satu jenis data yang sama: sebuah angka milik sebuah pemilik (negara, kelompok, perusahaan, atau dunia). **[DISEPAKATI]**

**Mewakili apa.** Penduduk, pangan, minyak, uang, utang, modal/pabrik, senjata, pengetahuan, CO₂ di atmosfer. Tidak ada tipe khusus "uang" vs "pasukan" — keduanya stok.

**Contoh per sistem**
- Ekonomi: cadangan minyak, biji besi, uang kas negara, utang, stok modal sektor manufaktur; cadangan nasional per kategori dagang (pangan, energi, mineral, barang industri, cip, senjata & amunisi; D-80).
- Perang: jumlah unit, peralatan, amunisi, bahan bakar, pasokan (supply) pada sebuah front; stok militer nasional dan kiriman pasokan sekutu (D-81).
- Politik: modal politik (political capital), Stabilitas, dukungan kelompok.
- Riset: pengetahuan per cabang, jumlah peneliti, kapasitas komputasi.
- Iklim: CO₂ global, suhu global, tinggi muka laut.
- AI: chip, kapasitas komputasi, tingkat otomasi.
- Populasi: jumlah penduduk per kelompok usia / kelompok sosial.

**Yang sengaja TIDAK dilakukan.** Stok tidak punya perilaku sendiri. Ia tidak "tahu" cara bertambah atau berkurang; hanya resep, modifier, dan aktor yang mengubahnya. Tidak ada kategori stok yang diperlakukan istimewa oleh mesin.

**Catatan desain.** Stok punya pemilik dan (jika relevan) lokasi, sehingga bisa dipindah (perdagangan, logistik) atau dihancurkan (pertempuran). Stok yang tidak bisa habis dan yang bisa habis (cadangan) dibedakan oleh data, bukan kode.

### Blok 2 — Proses / resep (recipe)

**Apa itu.** Aturan "input → output per tick": mengonsumsi sejumlah stok dan menghasilkan stok lain, di bawah pengaruh modifier. **[DISEPAKATI]**

**Mewakili apa.** Segala aktivitas yang mengubah dunia: bertani, memproduksi, membangkitkan listrik, meneliti, memelihara pasukan, bertempur.

**Contoh per sistem**
- Ekonomi: lahan + pekerja + air → pangan; energi + mineral + pekerja → barang.
- Energi/iklim: batu bara → energi + CO₂.
- Riset: uang + peneliti + komputasi → pengetahuan.
- AI: chip + energi → komputasi (pusat data); komputasi mengurangi kebutuhan pekerja pada resep lain.
- Perang: uang + barang → kekuatan militer (upkeep); kekuatan A vs B → menghancurkan stok kedua pihak (pertempuran adalah resep, bukan modul tersendiri).
- Kualitas: satu sektor punya beberapa varian resep (massal vs premium: bahan, waktu, hasil berbeda) + paket modifier (keawetan, nilai ekspor, syarat pekerja terdidik); produsen memilih bauran dari harga dan daya beli (D-117 militer, D-118 sipil).
- Politik: kapasitas negara + uang → layanan publik (seberapa banyak anggaran benar-benar sampai ke rakyat).

**Yang sengaja TIDAK dilakukan.** Resep tidak memutuskan *apakah* ia dijalankan secara strategis (itu aktor) dan tidak mengandung opini siapa pun. Resep tidak membaca "kejadian" tertentu; ia hanya membaca stok dan modifier.

**Catatan desain.** Resep kekurangan input berjalan parsial atau berhenti (menghasilkan kelangkaan) — itulah sumber banyak krisis. Resep baru dari teknologi = data baru.

### Blok 3 — Kebutuhan → kepuasan (needs → satisfaction)

**Apa itu.** Setiap kelompok penduduk punya daftar kebutuhan berbobot (pangan, energi, barang, pekerjaan, keamanan, kebebasan, identitas). Kepuasan = seberapa terpenuhi kebutuhan dibanding *ekspektasi*. Ekspektasi naik pelan mengikuti kondisi, sehingga tidak ada kepuasan 100% permanen selama 500 tahun. **[DISEPAKATI]**

**Mewakili apa.** Alasan manusia mendukung kebijakan, bekerja giat, bermigrasi, atau pada tingkat ekstrem memisahkan diri. Semua kelompok memakai mekanisme sama; hanya *bobot kebutuhan* yang beda (Pekerja berat di pekerjaan/upah/harga, Kelas menengah di pajak/pendidikan/kebebasan, Elite/bisnis di pajak korporasi/regulasi, Militer di anggaran/gengsi — empat kelompok, daftar ada di [Populasi](06-population-society.md)).

**Contoh per sistem**
- Ekonomi: harga pangan naik → kebutuhan pangan kurang terpenuhi → kepuasan turun.
- Ekonomi (D-115): harga pangan/energi naik → biaya hidup (porsi pendapatan untuk kebutuhan pokok) naik → sisa untuk konsumsi lain dan taraf hidup turun, kelahiran turun → kepuasan turun. Kepuasan juga berasal dari taraf hidup (konsumsi per kapita vs harapan), bukan hanya subsisten.
- Perang: korban jatuh dan wajib militer menekan kebutuhan keamanan/identitas → dukungan perang turun (dukungan perang = kepuasan, bukan angka terpisah).
- Politik: hukum sensor menurunkan kebutuhan kebebasan Kelas menengah.
- Riset/AI: otomasi menurunkan kebutuhan pekerjaan Pekerja.
- Iklim: gagal panen dan banjir menurunkan pangan dan keamanan.

**Yang sengaja TIDAK dilakukan.** Tidak ada tabel "kelompok X suka hukum Y". Tidak ada angka kebahagiaan yang diubah langsung oleh event. Kepuasan selalu turunan dari kondisi nyata (stok, harga, hukum yang sedang berlaku).

**Catatan desain.** Naiknya ekspektasi adalah pengaman jangka panjang: kemakmuran hari ini menjadi baseline besok, sehingga negara kaya pun tetap punya tekanan politik.

### Blok 4 — Modifier

**Apa itu.** Paket perubahan yang menempel pada resep, kebutuhan, atau parameter lain. Hukum, teknologi, medan, iklim, dan event semuanya hanyalah paket modifier. **[DISEPAKATI]**

**Mewakili apa.** Segala hal yang "mengubah aturan main" tanpa menjadi aturan baru: pajak karbon, teknologi panen baru, gurun yang meluas, kutub pandemi, status darurat militer.

**Contoh per sistem**
- Ekonomi: tarif = modifier pada resep perdagangan; subsidi = modifier pada biaya resep.
- Perang: medan gunung = modifier pada kekuatan efektif; teknologi drone = modifier + resep baru.
- Politik: hukum upah minimum = modifier pada resep tenaga kerja dan pada kebutuhan pekerja.
- Riset: teknologi = paket modifier + membuka resep baru + memunculkan opsi hukum baru; varian per negara (tradisi, kuirk) hanya paket modifier + varian resep (D-76).
- Iklim: suhu → modifier pada panen menurut lintang.
- AI: tingkat AI = modifier pada kebutuhan tenaga kerja resep.
- Identitas: komposisi etnis/agama = modifier pada kepekaan Stabilitas, afinitas hubungan antarnegara, laju integrasi migran, dan reaksi terhadap kebijakan/teknologi; bukan kelompok sosial dan tanpa mekanik sendiri (D-86).

**Yang sengaja TIDAK dilakukan.** Modifier tidak menyimpan "siapa yang suka". Siapa untung/rugi *dihitung* dengan mensimulasikan efeknya pada kebutuhan tiap kelompok; reaksi mengikuti. Modifier juga tidak punya logika kondisional kustom; ia punya cakupan, besaran, dan masa berlaku (permanen, sementara, tertunda).

**Catatan desain.** Efek tertunda (reformasi pendidikan baru terasa 15–20 tahun kemudian) cukup diekspresikan sebagai modifier yang bertahap aktif — sumber dilema "kebijakan hari ini, hasil dinikmati pemimpin dan agenda berikutnya".

### Blok 5 — Kekuasaan (power)

**Apa itu.** Setiap kelompok punya kekuasaan yang bersumber dari jumlah, kekayaan, organisasi, dan senjata. Bobot kekuasaan tiap kelompok dalam keputusan dan Stabilitas berasal dari **Arah Negara**, satu spektrum Demokratis ↔ Otoriter yang bergeser pelan (bukan tipe pemerintahan diskret). **[DISEPAKATI, D-72]**

**Mewakili apa.**
- Lebih demokratis: Pekerja dan Kelas menengah berbobot besar dalam Stabilitas dan modal politik.
- Lebih otoriter: Elite/bisnis dan Militer berbobot besar; Stabilitas bergantung pada kesetiaan mereka.
- **Stabilitas** = kepuasan tiap kelompok ditimbang kekuasaannya (satu indikator). Konsekuensinya modifier bertingkat: produktivitas turun → kebocoran pajak → riset melambat → brain drain/emigrasi → rekrutmen sulit → (sangat langka) separatisme, perang saudara, atau negara runtuh. **[DISEPAKATI, D-70]** Tidak ada pemilu, kudeta, atau revolusi yang menukar sistem pemerintahan.

**Contoh per sistem**
- Politik: kebijakan yang ditentang kelompok berkuasa menurunkan Stabilitas secara otomatis.
- Perang: kelompok Militer yang tidak puas menurunkan moral dan efisiensi; pada tingkat ekstrem ia bisa memihak satu faksi dalam perang saudara.
- Ekonomi: korporasi besar dan Elite/bisnis berkuasa lewat kekayaan (pelarian modal bila tidak puas).
- AI: kontrol atas komputasi/chip menjadi sumber kekuasaan baru (tanpa kode baru, hanya sumber dan bobot baru).

**Yang sengaja TIDAK dilakukan.** Tidak ada saklar "ini negara demokrasi, jalankan modul pemilu". Tidak ada skrip kudeta atau tangga protes. Tidak ada kelompok yang kebal.

**Catatan desain.** Arah Negara bergeser bertahap lewat kebijakan (kekuasaan darurat, pengawasan, kebebasan pers) dan event; tidak pernah melompat karena revolusi.

### Blok 6 — Aktor & keputusan (actor & decision)

**Apa itu.** Negara, perusahaan, faksi (kelompok sosial), dan aktor non-negara adalah aktor dengan **satu mesin keputusan**: memilih aksi dengan perkiraan efek terbaik pada kebutuhan para pendukungnya (ditimbang kekuasaan mereka), dikurangi biaya dan risiko. AI negara NPC = aktor; pemain = aktor yang keputusannya datang dari input. **[DISEPAKATI]** Detail: [Aktor & keputusan](11-actors-decisions.md).

**Mewakili apa.** Kehendak. Semua "mengapa X melakukan Y" dijawab oleh mesin yang sama.

**Contoh per sistem**
- Ekonomi: perusahaan berinvestasi; negara NPC menyesuaikan pajak dan anggaran.
- Perang: negara kekurangan minyak membandingkan impor, riset, atau merebut wilayah.
- Politik: pemerintah NPC (atau penasihat pemain) menilai UBI sebagai kebijakan terbaik bagi pendukungnya; pemimpin dengan agenda modernisasi militer menaikkan anggaran militer.
- Riset: negara memilih cabang riset yang paling memperbaiki kebutuhan pendukung.
- AI: perusahaan teknologi mengembangkan AI; negara memilih mengatur atau melarang.

**Yang sengaja TIDAK dilakukan.** Tidak ada "AI perang" terpisah dari "AI ekonomi". Tidak ada pohon keputusan tangan per negara. Perbedaan karakter antar aktor datang dari data (bobot, siapa pendukungnya, sifat pemimpin), bukan dari kode berbeda.

### Blok 7 — Jaringan & penyebaran (network & spread)

**Apa itu.** Wilayah dan negara terhubung sebagai graf (tetangga, rute dagang, aliansi, jalur pasokan). Satu mekanisme penyebaran dipakai untuk semuanya. **[DISEPAKATI]**

**Mewakili apa & contoh**
- Pandemi menjalar lewat jalur perjalanan/perdagangan.
- Budaya & bahasa menyebar lewat kedekatan dan media.
- Difusi teknologi: meneliti yang sudah dimiliki tetangga/mitra lebih murah.
- Ideologi menjalar (gerakan demokrasi, nasionalisme, neo-luddite).
- Penularan finansial lewat jaringan perdagangan dan utang.
- Pasokan militer mengalir lewat jaringan infrastruktur; pengepungan = pemutusan simpul.
- Pengungsi dan migran mengikuti jaringan; migrasi antarnegara (D-127) = aliran penduduk dari negara dorong ke negara tarik menurut kebutuhan, taraf hidup, jarak, dan hubungan bilateral.
- Hubungan bilateral **[DISEPAKATI, D-126]:** nilai pada tautan antar negara; sanksi, embargo, larangan ekspor, dan tarif tinggi menurunkannya, perdagangan menaikkannya sedikit; hubungan buruk menaikkan ongkos tautan dagang dan menjadi masukan penilaian pembalasan atau perang.

**Yang sengaja TIDAK dilakukan.** Tidak ada sistem terpisah "epidemi", "diplomasi budaya", "logistik". Hanya satu graf dan satu aturan jalar dengan parameter berbeda (apa yang dijalarkan, seberapa mudah melewati sisi).

### Blok 8 — Harga & probabilitas (price & probability)

**Apa itu.** (a) Harga semua barang lahir dari penawaran vs permintaan — termasuk upah dan senjata; inflasi muncul dari uang vs barang. (b) Peluang kejadian dihitung dari kondisi: peluang pemberontakan dari ketidakpuasan, kekuasaan, dan senjata. Event dipicu angka, bukan skrip. Beberapa **template narasi** tetap ada untuk warna cerita, tetapi pemicunya angka. **[DISEPAKATI]**

**Contoh per sistem**
- Ekonomi: harga minyak naik saat pasokan global turun → resep yang memakai minyak lebih mahal.
- Perang: harga senjata naik saat banyak perang.
- Politik: peluang separatisme (tingkat ekstrem) naik saat Stabilitas sangat rendah dan wilayah punya identitas kuat.
- Iklim: peluang bencana naik dengan suhu.
- AI: harga chip dan listrik membatasi siapa yang bisa melatih AI besar.

**Yang sengaja TIDAK dilakukan.** Tidak ada daftar harga tetap atau jadwal event. Tidak ada event tanpa pemicu terukur.

---

## 4. Bagaimana blok-blok saling berinteraksi

Satu gambaran putaran simulasi (versi disederhanakan; urutan tier ada di [Waktu](03-time.md)):

```
Modifier (hukum, teknologi, iklim, medan)
        │ mengubah
        ▼
Resep berjalan pada Stok  ──►  Stok baru (pangan, uang, CO₂, pasukan, pengetahuan)
        │                              │
        │                              ▼
        │                      Harga & probabilitas (blok 8)
        │                              │
        ▼                              ▼
Kebutuhan terpenuhi? ──► Kepuasan 4 kelompok (blok 3)
                                       │
                                       ▼
                         Kekuasaan kelompok → Stabilitas (blok 5)
                                       │
                                       ▼
                 Aktor memilih aksi (blok 6): kebijakan, perang
                                       │
                                       ▼
                    Aksi = modifier/resep/stok baru → kembali ke atas
Jaringan (blok 7) menjalarkan stok, modifier, dan kepuasan antar wilayah di semua tahap.
```

Prinsip kunci: **setiap panah adalah perhitungan generik**; tidak ada panah yang ditulis khusus untuk satu skenario.

### Tabel ringkas: blok mana menjawab pertanyaan apa
| Pertanyaan | Blok utama |
|---|---|
| Apa yang ada dan berapa banyak? | 1 Stok |
| Apa yang berubah tiap tick? | 2 Resep |
| Siapa senang/marah dan seberapa? | 3 Kebutuhan→kepuasan |
| Apa yang mengubah aturan main? | 4 Modifier |
| Siapa yang benar-benar berkuasa? | 5 Kekuasaan |
| Siapa memilih apa dan mengapa? | 6 Aktor & keputusan |
| Bagaimana ia menyebar? | 7 Jaringan |
| Berapa harganya, seberapa mungkin terjadi? | 8 Harga & probabilitas |

---

## 5. Jejak emergence langkah demi langkah

Semua contoh di bawah adalah ilustrasi cara berpikir. Tidak ada satu pun yang ditulis sebagai skrip.

### 5.1 Perang karena kekurangan minyak
1. **Stok (1)**: cadangan minyak negara A menipis; konsumsi tetap.
2. **Resep (2)**: resep pembangkit listrik dan pabrik kekurangan input energi → output turun.
3. **Harga (8)**: harga minyak naik karena permintaan melebihi pasokan.
4. **Kebutuhan (3)**: kebutuhan energi dan barang tidak terpenuhi → kepuasan Pekerja dan Elite/bisnis turun.
5. **Aktor (6)**: pemerintah A mengevaluasi kandidat aksi untuk memperbaiki kebutuhan pendukungnya: (a) impor mahal, (b) riset energi alternatif (lambat), (c) merebut wilayah penghasil minyak milik B (berisiko). Tiap kandidat dinilai efek, biaya, risiko.
6. **Jaringan (7)**: front melawan B dinilai dari keterjangkauan rute pasokan dan aliansi B (siapa akan ikut campur).
7. **Kekuasaan (5)**: kekuatan militer A vs B, dan apakah militer/elite A mendukung (mereka juga pendukung yang ditimbang).
8. Jika (c) menang skor → **perang dimulai**. Pertempuran adalah resep yang menghancurkan stok kedua pihak (2); korban dan biaya menekan kepuasan (3), memicu siklus berikutnya.
9. Jika situasi lain (misal B jauh lebih kuat atau (b) dekat selesai) → aksi lain menang dan **tidak ada perang**. Itulah tanda ia emergent: hasilnya bergantung pada kondisi.

### 5.2 UBI dari otomasi AI
1. **Modifier (4)**: teknologi AI tingkat 3 aktif → paket modifier mengurangi kebutuhan pekerja pada banyak resep.
2. **Resep (2) & stok (1)**: output naik, tetapi stok "pekerjaan" (lapangan kerja) turun.
3. **Kebutuhan (3)**: kebutuhan pekerjaan Pekerja tidak terpenuhi → kepuasan Pekerja jatuh → **Stabilitas (5)** turun.
4. **Aktor (6)**: aktor pemerintah (NPC) atau penasihat pemain mengevaluasi aksi: pesangon, pelatihan ulang, pajak robot, UBI. UBI memberi perbaikan kebutuhan pendapatan terbesar bagi Pekerja walau biayanya tinggi → skornya terbaik.
5. **Politik**: mengadopsi UBI memakan modal politik; setelah masa transisi ia berlaku. Elite/bisnis marah lewat pajak yang naik, sehingga Stabilitas dari sisi mereka turun.
6. **Modifier (4) + resep (2)**: UBI menjadi modifier/transfer baru; efeknya pada anggaran, inflasi, dan kepuasan kelompok lain dihitung — bisa memicu reaksi balik (modal Elite lari).
7. Di dunia lain (Pekerja berbobot rendah karena Arah Negara otoriter) UBI tidak muncul; yang muncul bisa represi dan Stabilitas yang bergantung pada kesetiaan elite dan militer.

### 5.3 Rantai iklim
1. **Resep (2)**: pembangkit batu bara → energi + CO₂.
2. **Stok (1)**: CO₂ global naik (stok milik dunia).
3. **Resep/stok**: resep iklim sederhana mengubah CO₂ → suhu global.
4. **Modifier (4)**: suhu → modifier pada panen menurut lintang (tropis turun, lintang tinggi naik); tinggi muka laut → modifier pada negara pesisir (pangsa lahan/penduduk pesisir).
5. **Resep (2)**: panen turun → stok pangan turun.
6. **Harga (8)**: harga pangan naik.
7. **Kebutuhan (3)**: pangan tak terpenuhi → kepuasan turun; Stabilitas merosot.
8. **Jaringan (7)**: migran bergerak lewat jaringan ke wilayah yang lebih baik; ketegangan menjalar.
9. **Aktor (6)**: negara memilih aksi: pajak karbon, rekayasa iklim, tutup perbatasan, atau berebut lahan subur — tergantung pendukung dan kekuasaan masing-masing.

### 5.4 Rantai kejutan minyak → stabilitas dan agenda pemimpin
1. Konflik di Timur Tengah menghancurkan stok produksi minyak (resep pertempuran/blokade) — **(2),(1)**.
2. Pasokan global turun → harga minyak naik **(8)**.
3. Biaya semua resep yang memakai energi naik → harga barang naik → inflasi (uang vs barang) **(2),(8)**.
4. Pekerja: upah riil dan harga pangan memburuk → kepuasan turun **(3)**.
5. **Stabilitas (5)** turun; modifier bertingkat bekerja: produktivitas turun, kebocoran pajak naik, penerimaan negara merosot.
6. Anggaran menyempit: defisit otomatis dibiayai utang, kepercayaan pemberi pinjaman turun; agenda pemimpin saat ini (misalnya modernisasi militer) tertunda atau gagal, sehingga bonusnya hilang **(1),(6)**.
7. Aktor negara (NPC atau penasihat pemain) menilai aksi: memotong anggaran militer untuk subsidi energi **(6)**.
8. Tetangga melihat penurunan kekuatan militer; aktor tetangga menilai aksi "tekan/serang" kini skornya lebih tinggi **(6),(5)** → ketegangan baru. Rantai berlanjut tanpa skrip.

### 5.5 Rantai nuklir → kerusakan → pemulihan **[DISEPAKATI, D-137]**
1. Serangan nuklir (aksi aktor, **(6)**) menambah stok kerusakan dan radiasi pada provinsi sasaran **(1)**.
2. Perumahan hancur dan radiasi → kebutuhan tempat tinggal dan kesehatan tidak terpenuhi → pengungsi mengalir lewat jaringan **(3),(7)**; lahan rusak → panen turun, ekspor pangan ditolak mitra **(2),(8)**.
3. Negara lain menilai aksi kirim bantuan (hubungan membaik, ketergantungan tumbuh) **(6)**.
4. Resep rekonstruksi (bahan + pekerja + uang) mengurangi stok kerusakan; radiasi meluruh pelan **(2),(1)**; laju bergantung kekayaan dan impor bahan, sehingga sanksi memperlambat pemulihan **(4),(8)**. Tanpa skrip.

---

## 6. Cara menambah konten baru tanpa kode

Prinsip: yang bertambah hanyalah *baris data*. Mesin tidak berubah. **[DISEPAKATI]** Format data (JSON/ScriptableObject) ditentukan kemudian.

| Konten baru | Yang ditambahkan sebagai data |
|---|---|
| **Teknologi** baru (mis. fusi tahun 2300) | TEMPLATE; varian per negara (D-76) = paket modifier + varian resep, tanpa sistem baru; paket modifier (efek ke resep/kebutuhan) + resep baru (mis. reaktor fusi: bahan bakar → energi besar) + prasyarat + opsi hukum yang ikut muncul |
| **Hukum** baru (mis. "izinkan kloning") | paket modifier (efek pada resep/kebutuhan) + opsi aksi untuk aktor (usul / tolak / dukung) + syarat prosedur |
| **Sumber daya** baru (mis. helium-3) | jenis stok baru + resep ekstraksi + resep pemakaian + peta cadangan |
| **Kelompok sosial** baru (mis. pekerja platform/robotik, era masa depan) | daftar bobot kebutuhan + sumber kekuasaan awal |
| **Pergeseran Arah Negara** baru (mis. tata kelola AI) | kebijakan/teknologi yang menggeser spektrum dan menambah sumber kekuasaan |
| **Jenis unit militer** baru | stok + resep upkeep + resep tempur dengan atribut baru |
| **Event** baru | template narasi + syarat angka pemicu + paket modifier akibat |
| **Event global** baru (mis. pandemi, titik kritis iklim) | template + ambang angka dunia (atau peluang data untuk bencana alam acak) + paket modifier akibat yang dampaknya berbeda per negara (keterpaparan, kerentanan, kapasitas respons); lihat [12](12-procedural-future.md) 3.15 (D-77) |
| **Kategori dagang** | satu stok kategori + satu harga dunia; ekspor/impor otomatis; tarif/sanksi = modifier pada tautan; lihat [05](05-economy-resources.md) 3.12 (D-78) |

**Aturan praktis untuk agen**: sebelum menulis kode baru, tanyakan "bisakah ini diekspresikan sebagai stok/resep/kebutuhan/modifier/bobot/aksi/sisi jaringan/kurva harga?" Jika ya, tulis data. Jika tidak, itu sinyal blok fondasi perlu *diperluas secara generik* (didokumentasikan di sini dan di [Keputusan](01-decisions.md)), bukan ditambah kasus khusus.

---

## 7. Risiko yang diketahui dan penangkalnya

| Risiko | Gejala | Penangkal |
|---|---|---|
| **Sulit diseimbangkan** | Dunia meledak (hiperinflasi, perang total) atau stagnan (tidak ada yang terjadi) | Run headless 500 tahun berulang, banyak seed, grafik statistik. Lihat [Prototipe](13-prototype-plan.md) |
| **Hasil tidak realistis** | Dunia 2000–2025 menyimpang jauh dari kenyataan | Kalibrasi: simulasikan 2000→2025 tanpa pemain, bandingkan dengan data nyata |
| **Pemain bingung "kenapa ini terjadi?"** | Kejadian terasa acak | Tooltip penelusuran sebab: setiap angka dapat menunjukkan kontributor utamanya; chronicle otomatis. Lihat [Aktor & keputusan](11-actors-decisions.md) (explainability) |
| **Performa mesin keputusan** | ~190 negara tiap tick terlalu berat | Evaluasi sedikit kandidat aksi per tick; aktor kecil berpikir lebih jarang; tier tick. Lihat [Waktu](03-time.md) |
| **Kurang warna naratif** | Dunia terasa seperti spreadsheet | Sejumlah kecil template event dipicu angka; chronicle. Lihat [Masa depan procedural](12-procedural-future.md) |
| **Strategi dominan** | Satu kombinasi pilihan selalu menang, semua pemain dan AI menyatu ke strategi yang sama (D-65) | Tiap pilihan wajib punya penangkal yang muncul dari block (biaya, rantai pasok, kerentanan, perlawanan); uji headless 500 tahun: bila semua negara AI berakhir di strategi sama, penyeimbangan diperbaiki. Lihat [Perang](08-war.md) 3.17 dan [Prototipe](13-prototype-plan.md) |
| **Snowball** | Satu negara menang selamanya (terutama dengan AI) | Mekanisme anti-snowball (overextension, rotasi pemimpin yang lemah, tingkat ekstrem Stabilitas), difusi teknologi, batas chip & energi |
| **Osilasi/loop umpan balik tak terkendali** | Harga atau kepuasan berayun liar | Peredam (ekspektasi lambat, delay modifier), pengujian headless, pembatasan kandidat aksi |
| **Determinisme rusak** | Run yang sama beda hasil | Satu seed, satu sumber acak terpusat; lihat [Waktu](03-time.md) |
| **Terlalu abstrak, kehilangan rasa** | Pemain tidak merasa mengendalikan | Lapisan presentasi (UI, tooltip, chronicle) yang kuat; UI ~70% genre ini |
| **Scope creep ke "tambah skrip sedikit"** | Aturan khusus menumpuk | Tes bau 2.3: fitur wajib ekspresif sebagai data; review oleh agen berikutnya |

---

## 8. Keterhubungan, perubahan jangka panjang, prototipe, pertanyaan terbuka

### 8.1 Keterhubungan dengan sistem lain
Dokumen ini adalah poros. Tiap sistem memetakan dirinya ke blok di bagian "Bagaimana dibangun dari building block" pada dokumennya: [Ekonomi](05-economy-resources.md), [Populasi](06-population-society.md), [Politik & hukum](07-politics-law.md), [Perang](08-war.md), [Riset](09-research-tech.md), [AI](10-ai-technology.md), [Aktor](11-actors-decisions.md), [Masa depan](12-procedural-future.md), [Waktu](03-time.md).

### 8.2 Perubahan jangka panjang 2000→2500
Blok-blok tidak berubah selama 500 tahun; yang berubah hanya *isi data*: stok baru (helium-3, komputasi), resep baru, kelompok baru, bobot kekuasaan baru, modifier baru. Inilah bukti bahwa fondasi tahan lama. **[DISEPAKATI]** sebagai arah.

### 8.3 Masuk prototipe?
Ya, seluruhnya dalam bentuk minimal: konsol C# murni, tiga negara fiktif, beberapa stok/resep/kebutuhan/aktor, jalankan 500 tahun headless. Yang diuji: apakah resesi, keruntuhan negara, perang muncul sendiri. Lihat [Prototipe](13-prototype-plan.md). **[DISEPAKATI]**

### 8.4 Pertanyaan terbuka
- Daftar pasti stok/resep prototipe belum ditentukan.
- Apakah perlu satu mekanisme eksplisit untuk "kapasitas negara/korupsi" sebagai stok atau modifier (diusulkan: stok + modifier) **[USULAN]**.
- Format data (JSON vs ScriptableObject) dan skema validasi data.
- Cara menyatakan "kurva respons" generik (efek bertahap, jenuh) tanpa memasukkan angka di dokumen desain.
- Seberapa jauh blok 8 menyediakan template event naratif, dan siapa yang menulis teksnya.
