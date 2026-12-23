# Grand Strategy 2000–2500 (judul kerja, belum ada judul resmi)

Tujuan: satu file yang cukup dibaca dari atas ke bawah untuk memahami SELURUH desain proyek ini. Dokumen lain di `docs/` hanya dibutuhkan untuk detail.
Status: Desain + pengembangan dimulai (2026-12-06, D-111): Fase 1 prototipe konsol sedang berjalan; dokumen desain tetap tanpa rumus atau angka penyetelan (angka ada di data/*/*.json).
Terkait: [AGENTS.md](AGENTS.md) · [Keputusan](docs/design/01-decisions.md) · [Building blocks](docs/design/02-building-blocks.md) · [Roadmap](docs/design/14-roadmap.md)

Penanda status dipakai persis seperti di [01-decisions](docs/design/01-decisions.md): **[DISEPAKATI]** = sudah diputuskan pengguna, tidak boleh diubah tanpa pengguna; **[USULAN]** = draf yang belum dikonfirmasi, boleh dipakai sebagai asumsi kerja; **[DIGANTI]** = keputusan lama yang sudah digantikan (baris dipertahankan untuk sejarah di log keputusan).

## Daftar isi

1. Apa game ini
2. Status dan keputusan utama
3. Prinsip emergent dan 8 building block
4. Waktu
5. Data dunia tahun 2000
6. Ekonomi dan sumber daya
7. Populasi dan masyarakat
8. Politik dan hukum
9. Perang
10. Riset dan teknologi
11. AI sebagai teknologi
12. Aktor dan mesin keputusan
13. Masa depan procedural dan era
14. Rencana prototipe
15. Menu dan UI
16. Roadmap
17. Pertanyaan terbuka
18. Peta dokumen

---

## 1. Apa game ini

Game grand strategy geopolitik, real-time dengan pause. Pemain memimpin satu negara, mulai dari keadaan dunia nyata tahun 2000 (negara, perbatasan, populasi, ekonomi, aliansi sebagaimana adanya) dan bermain sampai tahun 2500. Sejak hari pertama dunia menyimpang dari sejarah asli: masa depan dibangkitkan secara procedural dari seed, sehingga abad ke-21 sampai ke-26 berbeda tiap kali main.

Platform: Android saja (peta 2.5D baked + LOD, D-125), dirancang touch-first sejak awal (landscape, bilah tombol di bawah, tekan-lama untuk tooltip) **[DISEPAKATI, D-107]**; prototipe simulasi tetap program konsol yang dijalankan di PC (D-94).

Inti desainnya adalah simulasi yang emergent. Kami sengaja tidak menulis banyak aturan buatan tangan ("kalau AI maju, pekerja marah"). Sebagai gantinya ada satu set kecil building block fondasi beserta perhitungan generik. Perang, krisis, keruntuhan negara, bahkan kebijakan seperti UBI diharapkan MUNCUL dari perhitungan itu. Konten (teknologi, hukum, sumber daya, resep) adalah data, bukan kode.

Fantasi pemain:
- Menjadi bangsa itu sendiri (bukan seorang presiden) dan membentuk nasibnya selama lima abad lewat beberapa tuas besar.
- Dunia bergerak tanpa menunggu pemain: negara lain punya kepentingan, kelompok sosial punya kebutuhan, pemimpin datang dan pergi dengan agendanya sendiri.
- Keputusan punya konsekuensi jauh: kebijakan hari ini terasa 20 tahun lagi, emisi hari ini mengubah pertanian satu abad kemudian.
- Bisa bertanya "mengapa ini terjadi?" dan mendapat rantai sebab-akibat nyata.
- Di akhir ada sejarah alternatif (kronik) milik pemain sendiri. Peringkat kekuatan menunjukkan siapa adidaya per dekade dan era dominasi masuk kronik serta skor warisan (D-85).

Momen yang dituju: "ah, jadi karena itu!" — konflik di satu kawasan, harga minyak naik, inflasi, Pekerja kecewa dan Stabilitas turun, produktivitas dan pajak merosot, agenda pemimpin tertunda dan anggaran militer terpaksa dipangkas, tetangga melihat peluang.

### Pilar desain

1. **Dunia hidup yang emergent.** **[DISEPAKATI]** Sedikit building block + perhitungan generik; fenomena besar muncul dari situ.
2. **Dunia nyata 2000, masa depan unik tiap main.** **[DISEPAKATI]** Procedural dipakai untuk masa depan, bukan untuk peta.
3. **500 tahun tetap menarik.** **[DISEPAKATI sebagai tujuan]** Era mengubah aturan main, negara besar bisa runtuh dari dalam (anti-snowball), ada sumber ketegangan baru (iklim, teknologi, demografi), dan ada tujuan per era.
4. **Sebab-akibat yang bisa dipahami pemain.** **[USULAN]** Tooltip menelusuri penyebab; UI adalah bagian inti, bukan tempelan.
5. **Data lebih dari kode.** **[DISEPAKATI]** Menambah teknologi tahun 2300 = menambah data.
6. **Dibuktikan kecil dulu.** **[DISEPAKATI]** Fondasi diuji di prototipe konsol sebelum peta dan Unity.
7. **Deterministik dan bisa diuji.** **[USULAN]** Seed sama = dunia sama; simulasi 500 tahun bisa dijalankan headless sebagai alat penyeimbang utama.
8. **Tanpa strategi dominan.** **[DISEPAKATI, D-65]** Setiap pilihan punya penangkal; bila satu kombinasi selalu menang, semua pemain dan AI menyatu ke sana dan desain gagal. Prototipe menguji: bila setelah 500 tahun semua negara AI berakhir di strategi yang sama, penyeimbangan diperbaiki.
9. **Simulasi dalam, kontrol sederhana.** **[DISEPAKATI, D-66]** Kalkulasi (kepuasan kelompok, kekuasaan, harga, utang) tetap dalam di bawah kap; pemain memegang sedikit tuas besar dan melihat hasilnya, dengan tooltip "mengapa". Pemain adalah bangsa, bukan presiden: tidak ada parlemen, pemilu, partai, atau protes untuk dikelola.

### Yang BUKAN game ini

- Bukan game perang taktis: abstraksi perang menengah, bukan divisi dan garis depan per kilometer. **[USULAN]**
- Bukan rekreasi game yang sudah ada: inspirasi genre boleh, menyalin sistem/nama/struktur dilarang. **[DISEPAKATI]**
- Bukan simulasi sejarah yang setia: hanya titik awal 2000 yang nyata. **[DISEPAKATI]**
- Bukan kumpulan event berskrip; event dipicu angka, skrip hanya template rasa cerita.
- Bukan prediksi masa depan: level AI, waktu teknologi, dan skenario iklim adalah tebakan desain.
- Bukan multiplayer (asumsi single-player, belum dibahas). **[USULAN]**
- Tidak berhubungan dengan `D:\game\AlienLastStand` (game lain milik pengguna yang sama).

### Pengalaman yang dituju

- Beberapa jam bermain sudah memberi alur cerita menarik; kampanye penuh puluhan jam itu wajar, maka ada lompat waktu dan tujuan per era. **[USULAN]**
- Dunia tidak meledak dan tidak membeku: ada pasang-surut, resesi, perang, reformasi, tetapi tidak ada satu pemenang abadi.
- Rasa mengelola, bukan mengontrol: pemain bisa menyerahkan anggaran, perdagangan, atau perang ke otomatisasi; penasihat memberi saran dan makin pintar seiring teknologi AI negara pemain. **[USULAN]**
- Rasa visual: atlas dan kronik yang hidup; UI ala game strategi PC berbahan baja dan perunggu (D-160) dan peta hidup mengikuti simulasi (D-120, D-121); peta berkualitas grand strategy modern dengan dua wajah menurut zoom (medan 3D realistis yang sedikit dilukis di zoom dekat, ikhtisar atlas hijau di zoom jauh; D-154, melengkapi D-128/D-129), isinya mengikuti state simulasi, bukan kalender (D-130). **[DISEPAKATI]**
### Risiko utama visi dan mitigasinya

| Risiko | Mitigasi |
|---|---|
| Emergent sulit diseimbangkan, dunia meledak atau macet | Prototipe, tes headless 500 tahun, grafik statistik |
| Hasil tidak realistis | Kalibrasi sim 2000→2025 vs data nyata |
| Pemain bingung "kenapa ini terjadi" | Tooltip penelusuran sebab |
| Performa dengan ~190 negara | Aktor kecil berpikir lebih jarang; sedikit kandidat aksi per tick |
| Kurang warna naratif | Sedikit template event berpemicu angka, kronik otomatis |
| Satu negara kabur terlalu jauh (terutama lewat AI) | Batas difusi, chip, energi, keruntuhan internal |
| Strategi dominan (semua menyatu ke satu kombinasi) | Tiap pilihan wajib punya penangkal; uji headless 500 tahun memeriksa konvergensi strategi AI (D-65) |

Detail: [00-vision](docs/design/00-vision.md)

---

## 2. Status dan keputusan utama

Platform target: ANDROID SAJA, UI touch-first sejak awal **[DISEPAKATI, D-107]**. PENGEMBANGAN DIMULAI (D-111): Fase 1, prototipe konsol C# murni headless dengan TIGA negara fiktif (D-112), sedang berjalan; standar koding di [CODING_STANDARDS.md](CODING_STANDARDS.md) (D-93) berlaku dan angka penyetelan hidup di data/*/*.json, bukan di dokumen desain. Setelah simulasi menunjukkan emergence: uji visual di Unity/Android dengan aset placeholder SVG 2D (peta 3 negara, simbol unit, ikon UI; skrip di tools/svg; D-116). Urutan bangun prototipe dan daftar konten minimal (USULAN, D-114) ada di [13](docs/design/13-prototype-plan.md). Peta = negara dengan provinsi (D-96; pendudukan per provinsi) dan prototipe kecil disetujui (D-94).

### Sudah [DISEPAKATI] (jangan diubah tanpa pengguna)

| ID | Keputusan |
|---|---|
| D-01 | Genre grand strategy geopolitik, real-time dengan pause; pemain memimpin satu negara |
| D-02 | Mulai dari keadaan dunia nyata tahun 2000 |
| D-03 | Permainan berjalan sampai tahun 2500 (layar akhir, boleh lanjut tanpa riset baru: D-105) |
| D-04 | Procedural untuk MASA DEPAN, bukan peta; dunia menyimpang sejak hari pertama; tiap main berbeda (seeded) |
| D-05 | Prinsip inti: simulasi emergent; sedikit building block + kalkulasi generik; konten = data |
| D-06 | 8 building block sebagai fondasi (disepakati sebagai ARAH; detail tiap block bisa berubah di prototipe) |
| D-07 | Buktikan emergent dulu secara kecil: konsol C# murni, tiga negara fiktif (D-112), 500 tahun headless |
| D-08 | Setelah prototipe terbukti: data 2000 nyata, peta, lalu Unity |
| D-09 | Engine setelah prototipe: Unity |
| D-10 | Simulasi terpisah dari presentasi: inti C# murni yang bisa jalan headless |
| D-24 | Kebutuhan → kepuasan = realita vs ekspektasi; ekspektasi naik pelan bersama kondisi |
| D-31 | Suka/benci hukum tidak ditulis tangan; dihitung dari efek hukum pada kebutuhan tiap kelompok |
| D-32 | Abstraksi perang menengah: pasukan/korps = stok (D-81) yang ditugaskan ke front antarnegara yang berperang (satu front per pasangan negara bertetangga + teater laut/udara), pertempuran mingguan per front, suplai lewat rute antarnegara; front = himpunan provinsi perbatasan (D-98), otomatis (D-104) (2026-12-06) |
| D-34 | Pertempuran = resep yang menghancurkan stok kedua pihak; keputusan perang dari mesin keputusan aktor; dukungan perang = kepuasan |
| D-35 | Tangga eskalasi nuklir (penangkalan dari perkiraan aktor, second strike, fallout, musim dingin nuklir global), pendudukan kontrol ≠ kepemilikan, jenis damai, perang proksi/saudara (2026-12-07) |
| D-38 | Teknologi = paket modifier + membuka resep baru + membuat opsi hukum baru |
| D-41 | AI sebagai teknologi dengan lima level (sempit, generatif, agen otonom/robotik, AGI, superintelijen opsional); satu cabang riset; waktu procedural |
| D-42 | Kekuatan AI = chip × energi × data × talenta; AI mempercepat riset lain tetapi dibatasi keempat stok itu |
| D-43 | Respons kebijakan terhadap AI (pajak robot, UBI, pelatihan ulang, larangan) harus MUNCUL, tidak ditulis |
| D-45 | Satu mesin keputusan untuk semua aktor |
| D-54 | Harga dari penawaran vs permintaan; probabilitas event dari kondisi; sedikit template naratif untuk rasa |
| D-58 | Dokumen berbahasa Indonesia; tidak berhubungan dengan AlienLastStand; tidak meniru game yang ada; tidak ada judul resmi |
| D-60 | Tuas kebijakan ekonomi: pajak, upah minimum, hukum perburuhan; upah pasar tidak ditetapkan langsung; gaji ASN/militer ditetapkan langsung; pembekuan upah/kontrol harga (keputusan pengguna 2026-12-06) |
| D-61 | Model layanan sosial: kesehatan, pendidikan, pensiun, kesejahteraan/UBI (2026-12-06) |
| D-62 | Subsidi konsumen (BBM, listrik, pangan) dan subsidi/stimulus ekonomi, bailout, BUMN (2026-12-06) |
| D-63 | Mekanik utang: satu indikator kepercayaan pemberi pinjaman (obligasi dihitung otomatis), pinjaman bersyarat dari lembaga internasional fiktif sebagai tawaran diplomatik, spiral utang, opsi krisis hanya saat krisis utang, utang sebagai senjata diplomasi (2026-12-06; direvisi D-68) |
| D-64 | Rekrutmen dan produksi militer: hukum rekrutmen, peralatan sebagai stok, produksi = resep, jalur peningkatan (2026-12-06; D-32 kini DISEPAKATI) |
| D-65 | Prinsip tanpa strategi dominan; wajib diuji di prototipe; contoh tentara sukarela + senjata otonom (2026-12-06) |
| D-66 | Prinsip "Simulasi dalam, kontrol sederhana": kalkulasi dalam di bawah kap, pemain memegang sedikit tuas besar dengan tooltip "mengapa" (2026-12-06) |
| D-67 | Kebijakan tanpa parlemen/voting/koalisi/veto/pengadilan/referendum: pilih kebijakan → bayar modal politik → berlaku setelah masa transisi; anggaran = tuas per kategori yang berlaku langsung (bentuk slider DIGANTI oleh D-124, tingkat diskret) (2026-12-06) |
| D-68 | Defisit otomatis jadi utang; opsi cetak uang/default/restrukturisasi/penghematan hanya saat krisis utang; utang = satu indikator kepercayaan pemberi pinjaman; perdagangan otomatis (pemain: tarif, perjanjian, sanksi); AI/cip = program AI; produksi militer = prioritas (2026-12-06; merevisi tampilan D-63) |
| D-69 | Tanpa pemilu/protes/partai; pemain = bangsa; pemimpin berotasi otomatis dengan satu atau dua sifat dan satu agenda jangka menengah; agenda menggantikan siklus pemilu sebagai ritme (2026-12-06) |
| D-70 | Stabilitas menggantikan protes: modifier bertingkat, tingkat ekstrem (separatisme/perang saudara/negara runtuh) sangat langka dan dipertahankan sebagai rem anti-snowball; NPC memakai aturan sama (2026-12-06) |
| D-71 | Kelompok sosial empat: Pekerja, Kelas menengah, Elite/bisnis, Militer (2026-12-06) |
| D-72 | Arah Negara: spektrum Demokratis ↔ Otoriter yang bergeser pelan, menentukan bobot kekuasaan, biaya/kecepatan kebijakan, modifier (2026-12-06) |
| D-73 | Penyederhanaan: diplomasi satu skor + beberapa aksi, espionase operasi siap pakai, populasi agregat per negara, event pop-up 2–3 pilihan, ritme agenda/era/skor warisan, otomatisasi akhir permainan (2026-12-06) |
| D-74 | Detail AI/cip: air pendingin, cip cepat usang, sewa komputasi, impor vs fab sendiri, keunggulan energi murah, listrik pusat data (2026-12-06) |
| D-75 | Detail defisit: surplus/defisit investasi vs konsumsi, stimulus vs boom, defisit tak sengaja (resesi, penuaan, minyak, perang), penasihat keuangan, tanpa persetujuan parlemen (2026-12-06) |
| D-76 | Varian riset: teknologi = template; hasil dibentuk kondisi, tradisi, dan kuirk acak negara; pemain memilih 1 dari 2–3 arah rancangan (2026-12-06) |
| D-77 | Event global: dampak berbeda per negara; sebagian besar emergent dari ambang angka dunia, segelintir bencana alam acak; awal-puncak-pemulihan, pop-up pilihan, kerja sama global (2026-12-06) |
| D-78 | Perdagangan sederhana: enam kategori barang, ekspor/impor otomatis, satu harga dunia per kategori; tuas tarif, perjanjian, sanksi, larangan ekspor; panel ringkas (2026-12-06) |
| D-79 | Pemasok otomatis: negara asal impor dipilih sistem di antara mitra berhubungan baik, berperjanjian dagang, dan berharga terendah; pemain tidak memilih negara satu per satu (2026-12-06) |
| D-80 | Cadangan nasional per kategori dagang; target rendah/sedang/tinggi, surplus mengisi cadangan dulu, panel "cukup untuk X bulan"; biaya uang, upkeep, pembusukan, keusangan; rantai embargo → cadangan → penjatahan → kelaparan; trade-off ketahanan vs efisiensi (2026-12-06) |
| D-81 | Stok militer: peralatan, amunisi, bahan bakar; dikuras perang tiap minggu, diisi pabrik; bahan bakar habis = tidak bisa bergerak; perang panjang dimenangkan industri; sekutu kirim pasokan; blokade melumpuhkan pengimpor (2026-12-06) |
| D-84 | Organisasi internasional dinamis dan procedural: badan global, aliansi militer, blok/uni ekonomi, kartel, lembaga keuangan, badan kerja sama event global; tuas gabung/keluar, usul resolusi/sanksi, sumbang dana, dirikan; efek modifier (2026-12-06) |
| D-85 | Peringkat kekuatan kualitatif (ekonomi, militer, teknologi, pengaruh, stabilitas, populasi), empat tingkat status (Adidaya, Kekuatan Besar, Kekuatan Regional, Negara Kecil), pergantian adidaya emergent, era dominasi di kronik dan skor warisan (2026-12-06) |
| D-86 | Etnis dan agama = MODIFIER dengan peran lebih besar (bukan kelompok sosial, tanpa event/mekanik sendiri): Stabilitas, hubungan antarnegara, afinitas diaspora, integrasi migran, reaksi kebijakan/teknologi, separatisme, perang; komposisi bergeser pelan (menggantikan D-83) (2026-12-06) |
| D-87 | Amunisi habis = unit tidak bisa bertempur sama sekali; diisi ulang lewat impor atau produksi secepat kapasitas mengizinkan; bahan bakar habis tetap tidak bisa bergerak (menggantikan D-82) (2026-12-06) |
| D-88 | Nama organisasi: awal 2000 memakai nama ASLI (PBB, NATO, Uni Eropa, ASEAN, OPEC); organisasi yang terbentuk kemudian bernama generik/procedural; lembaga pemberi pinjaman tetap fiktif (2026-12-06) |
| D-90 | Sumber daya per negara (menggantikan D-21): cadangan = stok negara yang menipis lewat ekstraksi; tersebar di provinsi sebagai pangsa (D-97) (2026-12-06) |
| D-93 | Standar koding didefinisikan (sama dengan standar Alien; [CODING_STANDARDS.md](CODING_STANDARDS.md)); alat = rencana; syarat "tanpa kode sampai pengguna meminta" terpenuhi lewat D-111 (2026-12-06) |
| D-94 | Prototipe KECIL disetujui: 8 block minimal, tiga negara fiktif (D-112), beberapa kategori dagang otomatis, 4 kelompok → Stabilitas, rotasi pemimpin, beberapa tuas, utang = satu indikator, perang sederhana di front, 1–2 event global, peringkat kekuatan sebagai metrik keluaran; ditunda: varian riset, organisasi internasional, espionase, rantai AI, etnis/agama, data 2000, peta, Unity, UI. Daftar rinci bisa disesuaikan pengguna (2026-12-06) |
| D-95 | Struktur menu UI: 5 layar (Negara, Ekonomi, Militer, Riset, Dunia; Intelijen di Dunia), 20 tab, satu tombol Terapkan per layar dengan pratinjau total biaya modal politik (2026-12-06, pengguna: "oke") |
| D-96 | Provinsi ADA, minimal: tiap negara dibagi menjadi provinsi; pendudukan dilacak per provinsi (menggantikan D-89) (2026-12-06) |
| D-97 | Provinsi = lapisan wilayah tipis (pangsa populasi/sumber daya, medan, pesisir, etnis/agama, ketetanggaan); simulasi tetap per negara (2026-12-06) |
| D-98 | Perang di tingkat provinsi: front = himpunan provinsi perbatasan, garis front maju merebut provinsi; pengepungan tingkat provinsi (2026-12-06) |
| D-99 | Efek pendudukan: biaya, perlawanan, hasil; kontrol ≠ kepemilikan (2026-12-06) |
| D-100 | Wilayah per provinsi: syarat damai, separatisme, muka laut, koloni (2026-12-06) |
| D-101 | Data peta provinsi: Natural Earth admin-1 (2026-12-06) |
| D-102 | UI provinsi: hanya untuk dilihat, dibatasi D-104 (2026-12-06) |
| D-103 | Prototipe: provinsi abstrak kecil dengan ketetanggaan (2026-12-06) |
| D-104 | Provinsi tanpa mikromanajemen; granularitas menengah (unit kecil digabung); perang otomatis dengan prioritas front; pendudukan otomatis (kebijakan per provinsi direvisi D-145); damai dengan tombol bawaan "Minta provinsi yang diduduki" (2026-12-06; direvisi D-145) |
| D-105 | Akhir permainan: layar akhir di 2500 (kronik, skor warisan, posisi peringkat), boleh lanjut tetapi pohon teknologi habis (tanpa riset baru); negara pemain dianeksasi/runtuh = game over tanpa negara pengganti; tanpa kemenangan dini, hanya skor warisan dan kronik (2026-12-06) |
| D-106 | Fitur UI tambahan (hanya UI, tanpa mekanik baru): peringatan separatisme + mode peta, perang proksi, seksi koloni antariksa, layar akhir/game over; mode peta, statistik dan grafik, perbandingan negara, log kejadian, ensiklopedia, tutorial, autosave + beberapa slot, pengaturan notifikasi/jeda otomatis, cari negara (pintasan keyboard DIGANTI oleh D-107); kesulitan tetap terbuka; total kontrol 190, tetap 190 setelah D-107 (2026-12-06) |
| D-107 | PLATFORM = ANDROID SAJA, UI touch-first sejak awal; pintasan keyboard dihapus (diganti tombol cepat dan gestur); prototipe tetap konsol di PC (D-94), hanya fase Unity menargetkan Android (2026-12-06) |
| D-110 | PRIORITAS KUALITAS; target minimum perangkat Android kelas menengah; HP kelas bawah bukan target (2026-12-06) |
| D-111 | PENGEMBANGAN DIMULAI: koding diizinkan, standar D-93 berlaku, angka penyetelan di data/*/*.json; prototipe konsol dulu, lalu uji visual Unity/Android (2026-12-06) |
| D-112 | TIGA negara untuk iterasi pertama prototipe (menggantikan 5–10 di D-07/D-94); berbasis data; USULAN: saling berbatasan, profil kaya sumber daya / padat penduduk / berteknologi tinggi (2026-12-06) |
| D-113 | DIGANTI D-116: Blender untuk aset placeholder (2026-12-06) |
| D-114 | USULAN: konten minimal prototipe 3 negara (nama saja) dan urutan bangun 7 vertical slice, lihat [13](docs/design/13-prototype-plan.md) bagian 10 (2026-12-06) |
| D-115 | Transisi demografi, biaya hidup (porsi pendapatan untuk kebutuhan pokok), dan kebutuhan taraf hidup; rantai harga pangan/energi → biaya hidup → kelahiran dan taraf hidup → kepuasan (2026-12-06) |
| D-116 | Aset placeholder uji visual simbol unit dan ikon UI (HUD) = SVG 2D; bagian peta DIGANTI oleh D-125; skrip di tools/svg; bukan seni final (2026-12-06) |
| D-117 | Kualitas produksi militer: tuas per kategori (Massal / Standar / Unggul), murah-cepat-lemah vs mahal-lambat-kuat; di atas varian riset D-76; terkait hukum rekrutmen; ganti tingkat butuh transisi (2026-12-06) |
| D-118 | Kualitas produksi sipil otomatis oleh pasar (bukan tuas per sektor; opsi B ditolak, D-66); tuas tidak langsung lewat pendidikan/subsidi/pajak + satu tuas "Standar mutu nasional"; mekanisme sama dengan D-117 (2026-12-06) |
| D-160 | Gaya UI = Baja & perunggu: antarmuka ala game strategi PC, jendela bertumpuk di atas peta, 18 tab, dua alat bantu (Semua tuas, Bandingkan), satu gaya sepanjang permainan; menggantikan D-119 (2026-12-23) |
| D-120 | Peta hidup beranimasi digerakkan state simulasi: kota, hutan, landmark (nyata 2000, procedural kemudian, bisa rusak), siang-malam, musim, asap/api front; performa Android lewat batching/LOD dan setelan kualitas grafis (2026-12-06) |
| D-121 | Sentuhan jiwa: penasihat berkepribadian sesuai pemimpin, halaman kronik sinematik untuk momen besar, warna negara konsisten, musik ambient per era dan bunyi segel pada Terapkan (detail audio USULAN) (2026-12-06) |
| D-122 | Trade-off pajak penghasilan vs konsumsi, emergen: penghasilan/korporasi menekan tabungan, modal, lapangan kerja dan sulit dipungut di ekonomi informal; konsumsi sulit dihindari, stabil saat resesi, kena impor, tetapi regresif (2026-12-06) |
| D-123 | Mesin keputusan menilai paket kebijakan: langkah berpasangan pendapatan+belanja searah dan langkah kedua bertahap; pemain bebas mengubah banyak tingkat tuas, satu Terapkan (2026-12-06) |
| D-124 | TANPA SLIDER: semua tuas angka pemain = pilihan tingkat diskret (bawaan lima: Sangat rendah ... Sangat tinggi; boleh tiga); arti numerik tingkat di data; UI tombol tingkat tersegmentasi + pratinjau efek/biaya, satu Terapkan; AI memakai tingkat yang sama (2026-12-06) |
| D-125 | PETA 2.5D geografi bumi nyata dari Blender (kamera miring menurut zoom, medan dari data elevasi/DEM, render berat di mesin terpisah); SVG hanya HUD/ikon/simbol unit; gaya relief atlas kini DISEPAKATI sebagai atlas kertas (D-128); bagian digaya ulang per era DIGANTI D-128; baked + LOD untuk Android (2026-12-06) |
| D-126 | Sanksi, embargo, larangan ekspor, tarif tinggi SAH untuk memanipulasi harga/menekan negara lain, tetapi selalu menurunkan hubungan bilateral sasaran (pulih pelan, dagang menaikkan sedikit); hubungan buruk menaikkan ongkos dagang, memicu pembalasan lewat mesin keputusan biasa, dan pada tingkat bermusuhan + kebutuhan sumber daya menjadi motif perang merebut sumber daya; reputasi turun bila sering memakai sanksi [USULAN]; kronik mencatat pita hubungan dan sebabnya (2026-12-06) |
| D-127 | Migrasi antarnegara: emigran pindah ke negara tujuan (dorong: miskin/tidak stabil/minim kerja; tarik: taraf hidup, stabilitas, pekerjaan, jarak, hubungan) tanpa gelombang berskrip; penerima dapat tenaga kerja dan tekanan sosial bila arus besar, asal kehilangan pekerja dan terdidik (brain drain); makin multietnis (D-86); tuas Kebijakan imigrasi tiga tingkat Tertutup/Selektif/Terbuka, dipakai AI juga; pengungsi memakai mekanisme sama [DISEPAKATI, pengguna 2026-12-06] (2026-12-06) |
| D-128 | Peta = satu gaya tetap atlas kertas sepanjang 500 tahun (tidak digaya ulang per era); yang berubah isi peta mengikuti state simulasi: kota menjalar/menyatu jadi megapolitan, arsitektur bangunan mengikuti teknologi negara, hutan menyusut/tumbuh, infrastruktur muncul, kerusakan perang lalu pembangunan ulang; gaya HUD/UI kini D-160; menggantikan bagian gaya ulang per era di D-119, D-120, D-125 [DISEPAKATI, pengguna 2026-12-06] (2026-12-06) |
| D-129 | Palet peta = Atlas Hijau (sage/zamrud, hutan hijau tua, laut teal, tinta hijau tua, sorotan krem); menggantikan hanya warna krem/sepia D-128 (2026-12-06) |
| D-130 | Isi peta mengikuti state simulasi, bukan kalender: elemen muncul hanya bila teknologi diriset dan infrastruktur terbangun (tanpa riset rel, tak ada rel meski 2500); per negara (2026-12-06) |
| D-131 | Landmark procedural dari kit bagian (budaya, teknologi, seed); saat selesai pemain pilih 1 dari 3 rancangan (pola D-76), AI via mesin keputusan; landmark nyata 2000 tetap buatan tangan; penempatan UI USULAN (2026-12-06) |
| D-132 | Senjata nuklir diriset bertingkat: makin tinggi riset makin canggih pada tiga sumbu (daya, kecepatan, jangkauan); varian menentukan penekanan; berlaku untuk SEMUA objek riset sebagai atribut data per tingkat (2026-12-07) |
| D-133 | SDM pembatas utama riset: laju dibatasi stok peneliti dari penduduk terdidik; naikkan lewat pendidikan atau dana riset besar (gaji, brain gain), tetapi uang tanpa SDM berhasil makin menurun (2026-12-07) |
| D-134 | Pohon riset besar dan kaya: 18 cabang (termasuk Transportasi, Telekomunikasi, Konstruksi & kota, Nuklir & strategis, Sosial & pendidikan) dengan sekitar 20 teknologi per cabang (sekitar 350–400 teknologi tetap 2000–2100) lalu keluarga procedural 2100–2500; tiap teknologi punya tingkat, tiga sumbu, 2–3 arah varian dengan trade-off; katalog di docs/09a dan 09b (2026-12-07) |
| D-135 | Beban tidak tumbuh dengan waktu (wajib semua irisan): riwayat bertingkat, teknologi usang dilebur, modifier di-cache, negara kecil/jauh lebih kasar, hanya pasangan aktif dihitung penuh, jatah berpikir AI + keputusan digilir, LOD peta; simulasi di thread terpisah, negara paralel (2026-12-07) |
| D-136 | Siklus siang–malam otomatis pada peta (siang, senja, malam, fajar; hanya presentasi, tanpa tombol tema); malam gaya atlas hijau gelap dengan lampu kota yang mengikuti state (listrik, pemadaman, serangan pembangkit, kota hancur); HUD tidak ikut (2026-12-07) |
| D-137 | Kerusakan dan pemulihan dimodelkan di simulasi (perang, nuklir, bencana): kerusakan = stok per provinsi (bangunan, infrastruktur, kapasitas produksi, lahan, radiasi); perbaikan = resep (bahan + pekerja + uang); pemulihan alami; bantuan asing lewat mesin keputusan; ganti rugi perang dibedakan dari rekonstruksi; pemain memilih lewat pop-up event tiga pilihan (cepat berutang / bertahap / minta bantuan asing), tanpa tuas permanen; peta hanya membaca stok (2026-12-07) |
| D-138 | Katalog event besar (ratusan): event tetap (template tulisan tangan, pemicu kondisi angka) + event procedural (keluarga dibangkitkan seed); cakupan provinsi/negara/regional/global; 2–3 pilihan penanganan dengan modifier berdurasi (singkat/sedang/panjang/permanen/memudar) dan rantai; NPC memilih lewat mesin keputusan; ilustrasi SVG beranimasi per event + animasi peta bila relevan; angka hanya di data (2026-12-07) |
| D-139 | Permintaan dan tawaran diplomatik AI (ajak perang, aliansi, minta bantuan, damai, sanksi bersama, pakta dagang) BUKAN event: dipilih mesin keputusan dari bobot (kebutuhan, hubungan, ancaman, keuntungan), tampil sebagai kartu usulan diplomatik terima/tolak, akibat lewat model hubungan dan perang (2026-12-07) |
| D-143 | Birokrasi / aparatur pemerintahan (tuas 5 tingkat bertransisi): mempekerjakan tenaga kerja + anggaran rutin untuk menambah laju/kapasitas modal politik dan efisiensi pajak; dibatasi maintenance progresif makin mahal, hasil makin menurun, dan crowding out SDM dari industri/riset (2026-12-07) |
| D-144 | Penalti aneksasi (anti-snowball emergent): tiap provinsi yang dianeksasi menurunkan reputasi dan hubungan dengan negara lain, menekan Stabilitas & biaya integrasi sementara, serta mewariskan tekanan separatisme awal (D-142); terbaca oleh forecast AI (2026-12-07) |
| D-145 | Kebijakan integrasi/pendudukan per provinsi aneksasi/diduduki (Otonomi/Lunak, Standar, Garnisun Keras) berbiaya modal politik (terhubung ke Birokrasi D-143); bawaan Standar tanpa wajib dikelola; merevisi bagian d dari D-104 (2026-12-08) |
| D-146 | Profil penduduk per provinsi (6 indikator tipis 1×/tahun tanpa sub-simulasi pasar, hormati D-135): `edukasi`, `pendapatan`, `kesehatan`, `urbanisasi`, `usia_muda` (masing-masing 5 tingkat) + `integrasi` (3 tahap: Terasing / Masa Integrasi / Wilayah Inti) + 1 Kelas Provinsi (4 tingkat: Tertinggal / Berkembang / Maju / Megapolitan); memengaruhi ekonomi, rekrutmen `massal`/`unggul`, peneliti, demografi, separatisme & penyatuan permanen wilayah aneksasi (2026-12-08) |

### Sudah [DIGANTI] (kept for history; lihat 01-decisions)

D-25 (sembilan kelompok → D-71), D-26 (tangga eskalasi → D-70), D-27 (jenis pemerintahan, pemilu/kudeta/revolusi → D-70 dan D-72), D-28 (proses hukum per pemerintahan → D-67), D-82 (amunisi habis bertahan lemah → D-87), D-83 (etnis/agama hanya atribut separatisme → D-86), D-21 (sumber daya per provinsi → D-90), D-89 (peta negara saja → D-96), D-91 (wilayah tanpa provinsi, pangsa abstrak → D-100), D-92 (pengepungan tingkat front → D-98), D-119 (UI kertas atlas yang berevolusi per era → D-160).

### Usulan utama yang masih [USULAN]

- Waktu: tick mingguan (D-11), lompat sampai kejadian penting (D-12), tick bertingkat mingguan/bulanan/tahunan (D-13), deterministik + seed + save/load penuh sejak awal (D-14).
- Data 2000: batas peta dari Natural Earth admin-0 (negara) dan admin-1 (provinsi, D-101; unit kecil digabung, D-104) dengan koreksi manual ke batas 2000 (D-15), data per negara (D-16), sumber World Bank/UN dengan atribusi dan cek lisensi (D-17), pemimpin fiktif (D-18), kalibrasi 2000→2025 (D-19).
- Ekonomi: tingkat sektor, bukan per barang (D-20); perdagangan/blokade/sanksi (D-22); keuangan negara dan bank sentral (D-23).
- Politik: modal politik (D-29), teknologi otomatis menciptakan opsi hukum (D-30).
- Perang: logistik sebagai inti (D-33), tangga nuklir/pendudukan/jenis damai/proksi (D-35), kontrol manual dan otomatis (D-36), perang per era (D-37).
- Riset/AI: pohon realistis 2000–2100 lalu procedural (D-39), difusi dan brain drain (D-40), lima level AI **[DISEPAKATI, D-41]**, kekuatan AI = chip × energi × data × talenta **[DISEPAKATI, D-42]**, penyeimbang agar satu negara tidak kabur (D-44), penasihat dan otomatisasi (D-46), performa mesin keputusan (D-47).
- Masa depan: event procedural dan negara baru (D-48), iklim (D-49), empat era (D-50), anti-snowball (D-51), kronik dan tujuan per era (D-52), koloni antariksa (D-53).
- Provinsi (di luar "pendudukan per provinsi", D-96): lapisan wilayah tipis dengan atribut terbatas, simulasi tetap per negara (D-97); perang di tingkat provinsi, front = himpunan provinsi perbatasan, pengepungan tingkat provinsi (D-98); efek pendudukan (D-99); syarat damai, separatisme, iklim, dan koloni per provinsi (D-100); data Natural Earth admin-1 (D-101); UI provinsi hanya untuk dilihat (D-102); provinsi abstrak di prototipe (D-103); semuanya DISEPAKATI 2026-12-06. Provinsi tanpa mikromanajemen, granularitas menengah, perang dan pendudukan otomatis, damai dengan tombol bawaan (D-104).
- Platform dan sentuh: aturan UI sentuh landscape, bilah bawah, tekan-lama, cubit/geser, kartu gulir, HUD esensial + laci "Lainnya" (D-108); batasan teknis Android: thread simulasi terpisah, kecepatan dibatasi saat panas, downsample riwayat, autosave sering, tekstur ID + shader (D-109). Pilihan Android dan touch-first sendiri DISEPAKATI (D-107).
- Teknis: data-driven (D-55), peta shapefile negara → tekstur ID negara (D-56), tes headless dan tooltip sebab (D-57), single-player (D-59).

Pertanyaan yang belum dijawab pengguna ada di bagian 17.

Detail: [01-decisions](docs/design/01-decisions.md)

---

## 3. Prinsip emergent dan 8 building block

Ini jantung proyek; semua bagian lain hanya komposisi dari sini.

### 3.1 Prinsip emergent

- **Tidak**: menulis aturan khusus seperti "jika AI maju maka buruh marah", "jika harga minyak naik maka perang", "jika Pekerja kuat maka UBI".
- **Ya**: mendefinisikan benda (stok), cara benda berubah (resep), apa yang diinginkan kelompok (kebutuhan), paket perubahan (modifier), siapa yang menentukan (kekuasaan dan aktor), bagaimana sesuatu menjalar (jaringan), dan bagaimana harga/kejadian muncul dari angka (harga dan probabilitas). Reaksi, koalisi, perang, dan kebijakan adalah akibat dari angka yang berjalan.
- **Konten = data, mesin = generik.** Mesin hanya tahu cara menyimpan stok, menjalankan resep, menghitung kepuasan, menerapkan modifier, membandingkan kekuasaan, memilih aksi, menyebarkan lewat jaringan, menghitung harga/probabilitas. Daftar stok, resep, kebutuhan, modifier, aksi adalah data. **[DISEPAKATI]**
- **Tes bau:** kalau sebuah fitur hanya bisa ditambahkan dengan kode khusus untuk fitur itu, ia melanggar prinsip dan harus dirancang ulang sebagai komposisi block. Pertanyaan wajib sebelum menambah aturan: "Bisa tidak ini muncul sendiri dari block yang ada?" Kalau terpaksa menambah aturan khusus, catat alasannya di log keputusan sebagai USULAN.
- **Mengapa cocok untuk 500 tahun:** replayability (perhitungan sama, lintasan beda tiap seed), skala konten (beberapa ratus teknologi/hukum cukup sebagai data), dan kejutan yang bisa dijelaskan (tiap kejadian punya rantai sebab).

### 3.2 Delapan building block

Arah 8 blok **[DISEPAKATI]** (D-06); daftar contoh isi per blok **[USULAN]**.

**Blok 1 — Stok (stock).** Semua yang bisa dihitung disimpan sebagai satu jenis data: angka milik sebuah pemilik (negara, kelompok, perusahaan, dunia). Penduduk, pangan, minyak, uang, utang, modal, senjata, pengetahuan, CO₂ — tidak ada tipe khusus "uang" vs "pasukan". Stok tidak punya perilaku sendiri; hanya resep, modifier, dan aktor yang mengubahnya. Stok punya pemilik dan lokasi, sehingga bisa dipindah (dagang, logistik) atau dihancurkan (pertempuran). Yang habis (cadangan) dan yang tidak dibedakan oleh data, bukan kode.

**Blok 2 — Proses/resep (recipe).** Aturan "input → output per tick": mengonsumsi stok, menghasilkan stok lain, di bawah pengaruh modifier. Bertani, memproduksi, listrik, riset, upkeep pasukan, bahkan bertempur adalah resep (pertempuran = kekuatan A vs B menghancurkan stok kedua pihak, bukan modul tersendiri). Resep tidak memutuskan apakah ia dijalankan secara strategis (itu aktor) dan tidak membaca "kejadian"; hanya stok dan modifier. Resep yang kekurangan input berjalan parsial atau berhenti — sumber kelangkaan dan banyak krisis.

**Blok 3 — Kebutuhan → kepuasan.** Tiap kelompok penduduk punya daftar kebutuhan berbobot (pangan, energi, barang, pekerjaan, keamanan, kebebasan, identitas). Kepuasan = seberapa terpenuhi kebutuhan dibanding ekspektasi. Ekspektasi naik pelan mengikuti kondisi, jadi tidak ada kepuasan 100% permanen selama 500 tahun dan negara kaya pun tetap punya tekanan politik. Semua kelompok memakai mekanisme sama; hanya bobot kebutuhan yang beda. Tidak ada tabel "kelompok X suka hukum Y" dan tidak ada angka kebahagiaan yang diubah langsung oleh event; kepuasan selalu turunan kondisi nyata.

**Blok 4 — Modifier.** Paket perubahan yang menempel pada resep, kebutuhan, atau parameter lain. Hukum, teknologi, medan, iklim, dan event semuanya hanyalah modifier: tarif, subsidi, medan gunung, drone, suhu yang memengaruhi panen, darurat militer. Modifier tidak menyimpan "siapa yang suka"; untung/rugi dihitung dengan mensimulasikan efeknya pada kebutuhan tiap kelompok. Modifier tidak punya logika kondisional kustom; ia punya cakupan, besaran, dan masa berlaku (permanen, sementara, tertunda). Efek tertunda (reformasi pendidikan terasa 15–20 tahun kemudian) cukup diekspresikan sebagai modifier yang aktif bertahap.

**Blok 5 — Kekuasaan (power).** Tiap kelompok punya kekuasaan dari jumlah, kekayaan, organisasi, dan senjata. Bobot kekuasaan tiap kelompok berasal dari **Arah Negara**, satu spektrum Demokratis ↔ Otoriter yang bergeser pelan (lebih demokratis: Pekerja dan Kelas menengah berbobot; lebih otoriter: Elite/bisnis dan Militer). **Stabilitas** = kepuasan tiap kelompok ditimbang kekuasaannya; konsekuensinya modifier bertingkat, dan tingkat ekstrem (separatisme, perang saudara, negara runtuh) sangat langka. Tidak ada saklar "ini demokrasi, jalankan modul pemilu", tidak ada skrip kudeta atau tangga protes, tidak ada kelompok yang kebal. Kontrol atas chip/komputasi bisa jadi sumber kekuasaan baru tanpa kode baru.

**Blok 6 — Aktor dan keputusan.** Negara, perusahaan, faksi kelompok, dan aktor non-negara adalah aktor dengan satu mesin keputusan: pilih aksi dengan perkiraan efek terbaik pada kebutuhan para pendukungnya (ditimbang kekuasaan mereka), dikurangi biaya dan risiko. AI negara NPC dan pemain (keputusannya dari input) memakai kerangka sama. Tidak ada "AI perang" terpisah dari "AI ekonomi"; perbedaan karakter datang dari data (bobot, siapa pendukungnya, sifat pemimpin).

**Blok 7 — Jaringan dan penyebaran.** Wilayah dan negara adalah graf (tetangga, rute dagang, aliansi, jalur pasokan) dengan satu mekanisme penyebaran untuk semuanya: pandemi, budaya dan bahasa, difusi teknologi, ideologi, penularan finansial, pasokan militer (pengepungan = pemutusan simpul), pengungsi. Tidak ada sistem terpisah "epidemi", "diplomasi budaya", "logistik".

**Blok 8 — Harga dan probabilitas.** (a) Harga semua barang — termasuk upah dan senjata — lahir dari penawaran vs permintaan; inflasi muncul dari uang vs barang. (b) Peluang kejadian dihitung dari kondisi (peluang separatisme pada tingkat ekstrem dari Stabilitas, kekuasaan, identitas). Event dipicu angka, bukan skrip; template narasi hanya warna cerita. Tidak ada daftar harga tetap, jadwal event, atau event tanpa pemicu terukur.

| Pertanyaan | Blok |
|---|---|
| Apa yang ada dan berapa banyak? | 1 Stok |
| Apa yang berubah tiap tick? | 2 Resep |
| Siapa senang/marah dan seberapa? | 3 Kebutuhan → kepuasan |
| Apa yang mengubah aturan main? | 4 Modifier |
| Siapa yang benar-benar berkuasa? | 5 Kekuasaan |
| Siapa memilih apa dan mengapa? | 6 Aktor dan keputusan |
| Bagaimana ia menyebar? | 7 Jaringan |
| Berapa harganya, seberapa mungkin terjadi? | 8 Harga dan probabilitas |

### 3.3 Satu putaran simulasi

Modifier (hukum, teknologi, iklim, medan) mengubah resep yang berjalan pada stok, menghasilkan stok baru. Stok baru membentuk harga dan probabilitas, serta menentukan apakah kebutuhan terpenuhi → kepuasan kelompok. Kepuasan menggeser kekuasaan kelompok relatif terhadap rezim. Aktor lalu memilih aksi (hukum, perang, kebijakan); aksi menjadi modifier/resep/stok baru, dan putaran kembali ke atas. Jaringan menjalarkan stok, modifier, dan kepuasan antarwilayah di semua tahap. Setiap panah adalah perhitungan generik; tidak ada panah yang ditulis khusus untuk satu skenario.

### 3.4 Rantai emergence (ilustrasi cara berpikir, bukan skrip)

**Perang karena kekurangan minyak.** Cadangan minyak negara A menipis (stok) → resep listrik dan pabrik kekurangan input, output turun → harga minyak naik → kebutuhan energi dan barang tak terpenuhi, kepuasan pekerja dan elite turun → pemerintah A menilai kandidat aksi: impor mahal, riset energi alternatif (lambat), atau merebut wilayah minyak milik B (berisiko) → B dinilai dari keterjangkauan jalur pasokan dan aliansinya, dan kekuatan militer A vs B ditimbang, termasuk apakah militer/elite A mendukung → jika merebut menang skor, perang dimulai; pertempuran menghancurkan stok kedua pihak, korban dan biaya menekan kepuasan, memicu siklus berikutnya. Di kondisi lain (B jauh lebih kuat, riset hampir selesai) aksi lain menang dan tidak ada perang — itulah tanda ia emergent.

**UBI dari otomasi AI.** Teknologi AI tingkat 3 aktif (modifier mengurangi kebutuhan pekerja pada banyak resep) → output naik tetapi lapangan kerja turun → kebutuhan pekerjaan Pekerja tak terpenuhi, kepuasan dan Stabilitas turun → aktor pemerintah (NPC) atau penasihat pemain menilai pesangon, pelatihan ulang, pajak robot, UBI; UBI memberi perbaikan pendapatan terbesar walau mahal → mengadopsinya memakan modal politik dan, setelah masa transisi, UBI menjadi modifier/transfer baru; Elite/bisnis marah lewat pajak sehingga Stabilitas dari sisi mereka turun, dan efek pada anggaran serta inflasi dihitung. Di dunia lain (Arah Negara otoriter, bobot Pekerja rendah) UBI tidak muncul; yang muncul bisa represi dan Stabilitas yang bergantung pada kesetiaan elite dan militer.

**Rantai iklim.** Pembangkit batu bara → energi + CO₂ → stok CO₂ global naik → resep iklim mengubah CO₂ menjadi suhu → modifier panen menurut lintang (tropis turun, lintang tinggi naik) dan muka laut naik memengaruhi pesisir → panen turun, harga pangan naik → kepuasan turun, Stabilitas merosot → migran bergerak lewat jaringan, ketegangan menjalar → negara memilih pajak karbon, rekayasa iklim, tutup perbatasan, atau berebut lahan subur, tergantung pendukung dan kekuasaannya.

**Kejutan minyak → stabilitas dan agenda pemimpin.** Konflik menghancurkan produksi minyak → pasokan global turun, harga naik → biaya semua resep berenergi naik, inflasi → upah riil dan harga pangan memburuk, kepuasan Pekerja turun → Stabilitas turun, produktivitas dan penerimaan pajak merosot → defisit otomatis jadi utang dan kepercayaan pemberi pinjaman turun, agenda pemimpin (misalnya modernisasi militer) tertunda atau gagal → pemerintah NPC memangkas anggaran militer untuk subsidi energi → tetangga melihat kekuatan turun, aksi "tekan/serang" kini bernilai lebih → ketegangan baru, tanpa skrip.

### 3.5 Menambah konten tanpa kode

Yang bertambah hanya baris data; mesin tidak berubah. **[DISEPAKATI]** Format data (JSON/ScriptableObject) ditentukan kemudian.

| Konten baru | Yang ditambahkan sebagai data |
|---|---|
| Teknologi (mis. fusi 2300) | paket modifier + resep baru + prasyarat + opsi hukum yang ikut muncul |
| Hukum (mis. "izinkan kloning") | paket modifier + opsi aksi untuk aktor + syarat prosedur |
| Sumber daya (mis. helium-3) | jenis stok + resep ekstraksi + resep pemakaian + peta cadangan |
| Kelompok sosial baru (mis. pekerja platform/robotik) | bobot kebutuhan + sumber kekuasaan awal |
| Pergeseran Arah Negara (mis. tata kelola AI) | kebijakan/teknologi yang menggeser spektrum + sumber kekuasaan baru |
| Jenis unit militer | stok + resep upkeep + resep tempur dengan atribut baru |
| Event | template narasi + syarat angka pemicu + paket modifier akibat |

Aturan praktis: sebelum menulis kode baru, tanyakan "bisakah ini diekspresikan sebagai stok/resep/kebutuhan/modifier/bobot/aksi/sisi jaringan/kurva harga?" Jika tidak, itu sinyal block perlu diperluas secara generik (dicatat di log keputusan), bukan ditambah kasus khusus.

### 3.6 Risiko fondasi dan penangkalnya

| Risiko | Penangkal |
|---|---|
| Sulit diseimbangkan (meledak atau stagnan) | Run headless 500 tahun, banyak seed, grafik statistik |
| Hasil tidak realistis | Kalibrasi 2000→2025 vs data nyata |
| Pemain bingung "kenapa" | Tooltip penelusuran sebab, kronik otomatis |
| Performa ~190 negara | Sedikit kandidat aksi, aktor kecil berpikir jarang, tier tick |
| Terasa seperti spreadsheet | Sedikit template event berpemicu angka, kronik |
| Snowball | Overextension, tingkat ekstrem Stabilitas, rotasi pemimpin, difusi teknologi, batas chip dan energi |
| Osilasi umpan balik tak terkendali | Peredam (ekspektasi lambat, delay modifier), tes headless, batas kandidat aksi |
| Determinisme rusak | Satu seed, satu sumber acak terpusat |
| Terlalu abstrak | Lapisan presentasi kuat; UI sekitar 70% genre ini |
| Scope creep "tambah skrip sedikit" | Tes bau, review agen berikutnya |

Block tidak berubah selama 500 tahun; yang berubah hanya isi data (stok baru, resep baru, kelompok baru, bobot baru). Prototipe memuat seluruh block dalam bentuk minimal.

Detail: [02-building-blocks](docs/design/02-building-blocks.md) · [glossary](docs/design/glossary.md)

---

## 4. Waktu

- Dunia berjalan dalam tick diskret; satu tick = satu minggu dunia, sekitar 26.000 minggu untuk 2000–2500. **[USULAN]** (diminta pengguna, belum dikunci).
- **Akhir permainan** **[DISEPAKATI, D-105]:** mencapai 2500 menampilkan layar akhir (kronik, skor warisan, posisi peringkat kekuatan); pemain boleh melanjutkan tetapi tanpa riset baru (pohon teknologi berhingga dan habis pada 2500). Negara pemain dianeksasi atau runtuh = game over, tanpa berpindah ke negara pengganti. Tidak ada kemenangan dini (tanpa "satukan dunia"); hanya skor warisan dan kronik. Masalah sebenarnya bukan kinerja kasar, tetapi pacing dan biaya tick tiap aktor.
- **Tier tick** **[USULAN]**: frekuensi sebanding dengan kecepatan perubahan sistem.

| Tier | Isi |
|---|---|
| Mingguan | gerak pasukan, pertempuran, suplai, event berpemicu angka, aksi diplomasi, aktor yang sedang krisis |
| Bulanan | produksi/konsumsi ekonomi, perdagangan, anggaran, harga, kepuasan dan Stabilitas, anggaran per tingkat, keputusan strategis rutin |
| Tahunan | demografi, iklim (CO₂→suhu→muka laut), riset besar dan terobosan, rotasi pemimpin acak dan evaluasi agenda, evaluasi besar, kronik tahunan |

- Resep tidak "tahu" tier-nya; tier adalah atribut data, jadi memindah tier = ubah data. Efek tier lambat memengaruhi tier cepat lewat stok dan modifier. Event mingguan boleh memicu perhitungan out-of-cycle pada sistem lambat.
- **Real-time dengan pause** **[DISEPAKATI]**: waktu maju otomatis pada kecepatan pilihan, pemain bisa pause dan memberi perintah (berlaku dari tick berikutnya). Simulasi tidak bergantung frame rate; hasil tiap tick identik pada kecepatan apa pun.
- **Lompat sampai kejadian penting** **[USULAN]**: simulasi berjalan secepat mungkin lalu otomatis pause saat muncul kejadian layak (perang melibatkan pemain/sekutu, krisis atau krisis utang, pemimpin baru, kebijakan selesai masa transisi, teknologi selesai, saran mendesak, bencana, negara baru). Definisi "penting" adalah data, dan sensitivitasnya bisa disetel pemain. Pacing tambahan: tujuan per era dan otomasi pemain.
- **Determinisme dan seed**: satu seed menentukan seluruh keacakan; satu sumber acak terpusat dengan aliran terpisah per kegunaan **[USULAN]**; urutan pemrosesan harus stabil; input pemain dicatat sebagai log perintah berstempel tick (replay = seed + log). Tidak boleh ada sumber non-deterministik di inti.
- **Save/load** penuh sejak awal pengembangan, mencakup semua stok, modifier aktif, hubungan aktor, antrian aksi, posisi pasukan, kondisi generator acak, kalender, kronik; menyimpan versi data yang dipakai. Save otomatis berkala dan sebelum keputusan besar **[USULAN]**.
- **Batasan Android (fase Unity)** **[D-107 DISEPAKATI; rincian D-109 USULAN]**: simulasi di thread terpisah (satu thread simulasi, UI membaca snapshot; determinisme terjaga); kecepatan dibatasi saat ponsel panas dan untuk hemat baterai; riwayat lama (grafik, kronik) di-downsample agar memori dan save kecil; autosave sering dan resume cepat untuk sesi singkat; peta tetap tekstur ID provinsi + shader dengan memperhatikan batas ukuran tekstur.
- **Run headless**: 500 tahun penuh dalam satu run, berulang untuk banyak seed; keluaran statistik, kronik, log sebab. Dipakai untuk uji stabilitas, kalibrasi, dan regresi.
- Waktu bukan block baru, melainkan penjadwal atas block: efek tertunda = modifier aktif bertahap; ekspektasi naik pelan = block 3 di tier lambat; rotasi pemimpin = kalender memicu pergantian acak dan evaluasi agenda; "lompat sampai penting" = kondisi angka yang menghentikan penjadwal. Sistem yang butuh jadwal baru dinyatakan sebagai resep/modifier bertier, bukan loop baru.
- Jangka panjang: era AI mungkin butuh tier tambahan atau frekuensi berpikir lebih tinggi (terbuka); era antarplanet mengekspresikan jarak sebagai sisi jaringan dengan latensi, bukan sistem waktu baru **[USULAN]**.
- Prototipe: tick (mingguan atau tier sederhana), seed, determinisme, headless 500 tahun, statistik, simpan/muat minimal. Ditunda: kecepatan dan UI pause, lompat waktu, replay, kompatibilitas save.

Detail: [03-time](docs/design/03-time.md)

---

## 5. Data dunia tahun 2000

- Game dimulai dari dunia nyata 2000 (negara, perbatasan, ekonomi, penduduk, aliansi, sumber daya). **[DISEPAKATI]** Setelah hari pertama dunia menyimpang, jadi data 2000 satu-satunya bagian "nyata"; ia juga bahan kalibrasi.
- **Data adalah isi, bukan kode.** Tidak ada aturan "Amerika selalu kuat": ia kuat karena stok industri, teknologi, dan militernya besar pada 2000; Somalia rapuh karena kapasitas negara kecil dan kelompoknya terpecah. Satu skema data untuk semua ~190 entitas; data mentah dinormalisasi lewat satu langkah "impor" yang bisa diulang; bagian tanpa data diisi estimasi yang ditandai jelas.
- **Peta** **[DISEPAKATI, D-96]**: batas dari Natural Earth admin-0 (negara) dan admin-1 (provinsi, D-101; domain publik), diolah offline menjadi tekstur ID negara dan ID provinsi. Natural Earth menggambarkan batas masa kini, jadi perlu "patch 2000" sebagai dataset sendiri yang bisa diaudit. Contoh koreksi: Serbia dan Montenegro satu negara (FR Yugoslavia), Kosovo belum merdeka, Sudan belum pecah, Timor Leste di bawah administrasi transisi PBB; juga periksa wilayah sengketa, nama yang berubah, dan dependensi. Yang dipakai kontrol de facto dan status resmi awal 2000; wilayah sengketa ditandai (bahan casus belli).
- **Tingkat detail peta** **[DISEPAKATI, D-96; menggantikan D-89]:** negara (~190 pada data nyata), tiap negara dibagi menjadi provinsi; minimal, pendudukan dilacak per provinsi. Provinsi = lapisan wilayah tipis (pangsa populasi/sumber daya, medan, pesisir, komposisi etnis/agama, ketetanggaan), BUKAN lapisan simulasi **[DISEPAKATI, D-97]**. Pendudukan, separatisme, damai, iklim, dan koloni memindahkan/memengaruhi provinsi bernama **[DISEPAKATI, D-100]**. **Provinsi tanpa mikromanajemen [DISEPAKATI, D-104]:** tidak ada bangunan, kebijakan, pajak, atau layar manajemen per provinsi; ekonomi, populasi, dan stabilitas tetap per negara, provinsi hanya mencatat letak populasi dan sumber daya; pemain berurusan dengan provinsi hanya saat perang dan damai. **Granularitas menengah [DISEPAKATI, D-104]:** data admin-1 dengan unit kecil digabung; jumlah provinsi per negara sebanding dengan luas dan populasi, dengan batas bawah dan atas per negara (ditetapkan kemudian). Terlalu sedikit membuat perang kasar (negara jatuh dalam dua langkah); terlalu banyak membuat perang lambat, AI berat, dan mikromanajemen.
- **Data per negara** (kategori, bukan nilai): demografi (populasi agregat, struktur umur kasar, etnis/bahasa/agama sebagai komposisi per wilayah (modifier, D-86), migrasi, pendidikan); ekonomi (pangsa sektor, tenaga kerja, perdagangan, inflasi, moneter); keuangan negara (pendapatan, belanja, defisit, utang dan kreditur); sumber daya dan geografi (cadangan, potensi terbarukan, iklim, pelabuhan, kerentanan); infrastruktur; politik (posisi pada spektrum Arah Negara, stabilitas, kapasitas, korupsi, separatis); militer (pasukan, generasi peralatan, nuklir, pangkalan asing); teknologi awal per cabang dan kapasitas riset; keanggotaan dan hubungan (PBB termasuk veto, NATO, UE, ASEAN, OPEC, aliansi, sanksi, ketergantungan) sebagai tautan dengan atribut.
- Atribut agregat per negara (populasi, komposisi etnis/agama, sumber daya, output sektor, tetangga, iklim); per provinsi **[DISEPAKATI, D-97]**: pangsa populasi dan sumber daya, medan, pesisir, komposisi etnis/agama, ketetanggaan, pemilik vs pengendali.
- **Organisasi internasional awal 2000** **[DISEPAKATI, D-84]:** keanggotaan badan global (termasuk anggota tetap Dewan Keamanan dengan veto), aliansi militer, blok ekonomi, kartel (mis. produsen minyak), dan lembaga keuangan fiktif adalah data awal yang kemudian bergerak procedural (anggota berubah, pecah, bubar, organisasi baru). **[DISEPAKATI, D-88]:** pada 2000 organisasi nyata memakai nama ASLI (PBB, NATO, Uni Eropa, ASEAN, OPEC); organisasi yang lahir kemudian bernama generik/procedural; lembaga pemberi pinjaman tetap fiktif (pengecualian).
- **Pemimpin fiktif** **[USULAN, belum dikonfirmasi]**: negara nyata, orang fiktif dan procedural sejak awal. Alasan: pemain bisa memulai perang atau menjatuhkan rezim lawan, menaruh tokoh nyata berisiko hukum dan etika; juga konsisten dengan dunia yang menyimpang sejak hari pertama. Tidak ada partai di sisi pemain; pemimpin berotasi dengan sifat dan agenda; organisasi bersenjata nyata tidak dijadikan tokoh.
- **Lisensi:** World Bank CC BY 4.0 (komersial boleh, atribusi wajib tampil di game); periksa lisensi tiap dataset (sebagian melarang komersial); bila tidak jelas jangan dipakai. Catat provenance tiap kolom (sumber, tahun, lisensi, perlu atribusi) **[USULAN]**. Statistik spesifik tidak ditulis di dokumen desain.
- **Kalibrasi 2000→2025** **[USULAN]**: jalankan tanpa pemain lalu bandingkan statistik agregat (populasi, struktur umur, pertumbuhan, sektor, harga energi, urbanisasi, emisi) dengan data nyata. Tujuannya memastikan sim tidak liar, bukan meniru sejarah; hindari overfitting.
- **Pemetaan ke block:** populasi, uang, cadangan, modal = stok; sektor = resep aktif; teknologi awal = modifier + resep terbuka; posisi Arah Negara = titik awal bobot kekuasaan; empat kelompok sosial = definisi kelompok dan bobot kebutuhan; hukum 2000 = modifier yang sudah aktif; pemimpin = sifat (modifier kecil) dan agenda; aliansi dan perdagangan = tautan jaringan; harga awal = harga pasar global; probabilitas konflik/krisis/keruntuhan tidak ditulis, muncul dari kondisi. GDP bukan input, melainkan hasil output sektor yang dipakai untuk memeriksa kalibrasi. Konflik yang sedang berjalan di 2000 ditulis sebagai keadaan awal (pasukan, wilayah, tautan permusuhan), bukan skrip.
- Prototipe tidak memakai data nyata (negara fiktif). Yang boleh disiapkan awal: skema data dan daftar sumber/lisensi. Setelah prototipe: subset kecil negara nyata, lalu dilebarkan; validasi kalibrasi jadi syarat sebelum konten dunia penuh.

Detail: [04-world-data-2000](docs/design/04-world-data-2000.md)

---

## 6. Ekonomi dan sumber daya

Ekonomi bukan modul dengan aturan sendiri: ia stok yang diubah resep, dihargai pasar, dan dihubungkan jaringan.

- **Tingkat abstraksi: sektor, bukan per barang** **[USULAN, belum dikonfirmasi]**. Alasannya 190 negara × ribuan barang × 26.000 tick tidak masuk akal; sektor cukup untuk memunculkan pergeseran struktur (pertanian → industri → jasa → otomatisasi). Sektor: pertanian, pertambangan, energi, manufaktur, konstruksi, jasa, teknologi/digital, pemerintahan. Tiap sektor punya input (pekerja berkeahlian, modal, bahan/energi), output, produktivitas (modifier: teknologi, pendidikan, infrastruktur, institusi), dan kapasitas (stok modal).
- **GDP bukan input**, melainkan jumlah output sektor; hanya laporan dan bahan kalibrasi. **[USULAN]**
- **Sumber daya** **[USULAN]**: energi fosil (menyusut, harga naik, akhirnya ditinggalkan), uranium dan kapasitas surya/angin/air (dibatasi lahan dan teknologi, bukan stok yang habis), mineral industri (besi, tembaga, bauksit), mineral strategis (litium, nikel, tanah jarang; naik penting di era baterai dan elektronik), pangan, air tawar (sumber konflik saat krisis iklim), serta helium-3 dan tambang asteroid (sekitar 2200+, lewat teknologi). Cadangan adalah stok per negara (D-90) yang berkurang lewat resep ekstraksi; eksplorasi/teknologi dapat menambah cadangan yang bisa diambil. Harga global dari total penawaran-permintaan dunia, dan menjadi sinyal bagi aktor: impor, mengebor lebih banyak, alternatif, atau perang.
- **Perdagangan** **[USULAN; kontrol pemain D-68]**: ekspor/impor muncul dari beda harga dan kelangkaan dan berjalan otomatis lewat pasar; pemain hanya menetapkan tarif, perjanjian dagang, dan sanksi. Jalur dagang adalah tautan jaringan (sea zone, darat, pipa, kabel) dengan kapasitas dan biaya. Perjanjian, tarif, blok = modifier pada biaya tautan. **Blokade** memotong tautan laut: harga naik di pihak yang diblokade. **Sanksi** menaikkan biaya atau menutup tautan; efeknya lewat harga dan kelangkaan. Negara pengimpor pangan/energi besar rentan gangguan jalur. Investasi asing lari saat krisis.
- **Perdagangan sederhana** **[DISEPAKATI, D-78]:** barang hanya dalam enam kategori besar (pangan, energi, mineral, barang industri, cip/teknologi, senjata). Per kategori: produksi melebihi kebutuhan → surplus diekspor otomatis (uang masuk); kurang → diimpor otomatis (uang keluar); satu harga dunia per kategori dari penawaran-permintaan global; mitra dipilih yang berhubungan baik atau berperjanjian dagang, sanksi dan blokade memutus rute. Dampak: uang (surplus menguatkan ekonomi, defisit mengirim uang keluar dan bisa menambah utang), ketergantungan impor (rentan embargo dan lonjakan harga pangan/energi/cip), ketergantungan ekspor (negara satu komoditas, mis. minyak, terpukul saat harga jatuh), pekerjaan (sektor ekspor membuka kerja; impor murah memukul industri dalam negeri sehingga Pekerja tidak puas, tetapi barang lebih murah sehingga Kelas menengah puas), hubungan (mitra besar makin dekat; perang dengan mitra dagang mahal sehingga damai lewat dagang muncul sendiri). Tuas pemain: tarif (rendah/sedang/tinggi), perjanjian dagang, sanksi/embargo, larangan ekspor (mis. larang ekspor cip agar saingan tak bisa membangun AI). Panel ringkas: ekspor/impor utama, mitra terbesar, peringatan ketergantungan (mis. "70% energi diimpor dari Negara X"). Rantai contoh: bergantung impor cip dari X → hubungan memburuk → X melarang ekspor cip → program AI dan produksi tank modern macet → bangun fab sendiri (mahal, lambat) atau cari pemasok lain (lebih mahal). Sanksi, embargo, larangan ekspor, dan tarif tinggi sah untuk menekan harga/negara lain tetapi selalu menurunkan hubungan bilateral sasaran, memicu pembalasan lewat mesin keputusan biasa; reputasi turun bila sering dipakai **[USULAN]** **[DISEPAKATI, D-126]**.
- **Pemasok otomatis** **[DISEPAKATI, D-79]:** negara asal impor dipilih otomatis oleh sistem di antara mitra yang berhubungan baik, berperjanjian dagang, dan berharga terendah; pemain tidak pernah memilih negara satu per satu.
- **Kualitas produksi sipil** **[DISEPAKATI, D-118]:** tingkat kualitas (massal ↔ premium) = varian resep + paket modifier, dipilih OTOMATIS oleh produsen dari daya beli, harga, dan tenaga kerja terdidik; negara miskin condong massal, negara kaya premium. Pemain hanya memengaruhi tidak langsung (pendidikan, subsidi, pajak) plus satu tuas "Standar mutu nasional" (longgar ↔ ketat); menambah biaya hidup bila ketat, menurunkan nilai ekspor bila longgar.
- **Cadangan nasional** **[DISEPAKATI, D-80]:** tiap kategori dagang (pangan, energi, mineral, barang industri, cip, senjata & amunisi) punya cadangan. Tuas: target cadangan rendah / sedang / tinggi; surplus produksi mengisi cadangan dulu, sisanya diekspor; panel menampilkan "cukup untuk X bulan" (teks UI). Biaya agar tidak semua menimbun maksimum: uang (barang tertimbun tak terjual, pendapatan ekspor hilang), upkeep (gudang, tangki bahan bakar, arsenal), pembusukan (pangan), keusangan (senjata dan cip lama kehilangan nilai saat generasi baru muncul). Rantai embargo: impor terputus → cadangan terpakai otomatis → rakyat aman sementara → cadangan menipis → penjatahan → kepuasan dan Stabilitas turun → cadangan habis → kelaparan/pemadaman → korban jiwa, emigrasi, produksi runtuh. Cadangan membeli WAKTU untuk mencari pemasok, bernegosiasi, atau membalas. Trade-off (D-65): cadangan besar = tahan embargo dan perang panjang tetapi mahal, modal tertahan, bisa usang; tipis = efisien dan lincah tetapi krisis di embargo pertama.
- **Blok ekonomi, kartel, pemberi pinjaman** **[DISEPAKATI, D-84]:** blok/uni ekonomi (dagang bebas → pasar bersama → mata uang bersama) memberi bonus dagang dengan biaya kedaulatan; kartel sumber daya mengendalikan harga; lembaga pemberi pinjaman fiktif menawarkan pinjaman bersyarat. Rincian di bagian 12.
- **Keuangan negara** **[USULAN; D-67, D-68, D-75]**: pendapatan (pajak penghasilan, korporasi, konsumsi, bea, royalti, BUMN), belanja (kesehatan, pendidikan, militer, infrastruktur, subsidi, pensiun, riset, bunga utang). **Anggaran = pilihan tingkat** per kategori belanja (D-124) yang berlaku langsung, tanpa persetujuan anggaran tahunan. Defisit otomatis dibiayai utang; pemain melihat satu indikator kepercayaan pemberi pinjaman dan bunga mengikuti otomatis (tanpa mengelola obligasi atau pinjaman satu per satu); bunga jadi belanja berikutnya (spiral utang tanpa aturan khusus). **Krisis utang** muncul bila kepercayaan runtuh; HANYA saat itu opsi penghematan, cetak uang, default, restrukturisasi muncul, masing-masing mengubah kebutuhan kelompok. **Surplus** → bayar utang/cadangan/dana kekayaan negara. **Defisit investasi** (infrastruktur, pendidikan, riset) bisa membayar dirinya lewat pertumbuhan; **defisit konsumsi** (subsidi BBM permanen) hanya menumpuk utang; stimulus saat resesi membantu, defisit saat boom memicu inflasi. Defisit yang muncul tanpa keputusan pemain: resesi (pajak turun, tunjangan naik), penuaan (pensiun dan kesehatan naik, pembayar pajak turun → defisit struktural), eksportir minyak saat harga jatuh, belanja perang. Penasihat menteri keuangan memperingatkan. Kapasitas negara, korupsi (pemimpin Korup menambah kebocoran), dan Stabilitas menentukan seberapa banyak anggaran dan pajak benar-benar sampai. Tiap pos anggaran = kebutuhan kelompok tertentu (pensiun/kesehatan → Pekerja dan Kelas menengah, pendidikan → Kelas menengah, militer → Militer, subsidi → Pekerja); tingkat yang dipangkas menurunkan kepuasan kelompok terkait.
- **Tuas kebijakan ekonomi** **[DISEPAKATI, D-60]:** pemain mengatur tarif pajak (penghasilan, korporasi, PPN/konsumsi, bea masuk), upah minimum (naik, turun, hapus), dan hukum perburuhan (kemudahan memecat, hak mogok, jam kerja). Upah pasar TIDAK ditetapkan langsung: ia harga tenaga kerja dari penawaran vs permintaan (block 8), dipengaruhi tak langsung (upah minimum, pajak, pendidikan, imigrasi). Yang ditetapkan langsung hanya gaji ASN dan militer; memotongnya menghemat anggaran tetapi memarahkan keduanya dan menurunkan Stabilitas dan efisiensi militer. Kebijakan darurat: pembekuan upah / kontrol harga. Rantai contoh: pajak naik → penerimaan naik, daya beli dan konsumsi turun, kelompok paling kena pajak tidak puas, pajak korporasi terlalu tinggi → Elite/bisnis tidak puas, modal lari; upah minimum naik → Pekerja senang, biaya pabrik naik, perekrutan turun, pengangguran bisa naik, inflasi, otomasi/robot makin menarik; upah minimum turun → produksi murah, ekspor kompetitif, investor datang, tetapi Pekerja tidak puas → produktivitas dan Stabilitas turun. Tidak ada opsi yang selalu benar. Trade-off pajak (D-122): pajak penghasilan menekan tabungan/modal/kerja dan sulit dipungut di ekonomi informal; pajak konsumsi sulit dihindari, stabil saat resesi, kena impor, tetapi regresif. Negara miskin condong ke konsumsi, negara kaya ke penghasilan **[DISEPAKATI, D-122]**.
- **Subsidi dan stimulus** **[DISEPAKATI, D-62]:** subsidi konsumen (BBM, listrik, pangan) membuat harga murah dan rakyat senang, tetapi anggaran membengkak, konsumsi boros, dan sangat sulit dicabut (pencabutan bisa menjatuhkan Stabilitas tajam). Subsidi dan stimulus ekonomi: subsidi sektor (pertanian, industri, cip, energi terbarukan), stimulus/proyek infrastruktur, potong pajak, kredit murah/suku bunga rendah, bailout bank/perusahaan (mencegah penularan tetapi bisa memarahkan rakyat), BUMN/nasionalisasi. Stimulus saat resesi memulihkan ekonomi dan menurunkan pengangguran, tetapi utang naik; berlebihan → kelak inflasi atau krisis utang.
- **Mekanik utang** **[DISEPAKATI, D-63, direvisi D-68]:** tampilan pemain = satu indikator "kepercayaan pemberi pinjaman"; di bawah kap obligasi domestik/asing dihitung otomatis, dan pinjaman dari negara lain atau lembaga pemberi pinjaman internasional FIKTIF, sering bersyarat (mis. "potong subsidi"), muncul sebagai tawaran diplomatik. Kepercayaan bergantung pada rasio utang, riwayat inflasi, stabilitas; utang besar → kepercayaan turun → bunga naik → pinjam lagi untuk bayar bunga → spiral utang. Opsi HANYA saat krisis utang: penghematan (Stabilitas turun, ekonomi melambat), cetak uang (inflasi, tabungan rusak), restrukturisasi (negosiasi, reputasi turun), default (tak bisa meminjam bertahun-tahun, modal lari). Utang adalah senjata diplomasi (negara pemberi menekan negara berutang) dan krisis menular lewat jaringan.
- **Bank sentral** bekerja otomatis sebagai aktor (suku bunga, cadangan); cetak uang menjadi opsi pemain hanya saat krisis utang. Inflasi adalah hasil uang vs barang; mencetak uang menutup defisit menaikkan harga. Kepercayaan mata uang adalah stok; runtuhnya memicu pelarian modal. Nilai tukar dari penawaran/permintaan mata uang.
- **Siklus bisnis dan penularan**: naik-turun dari umpan balik (investasi berlebih → kelebihan kapasitas → harga turun → rugi → PHK → permintaan turun), tanpa event resesi terjadwal. Gelembung = stok aset yang harganya dipengaruhi ekspektasi. Krisis keuangan menular lewat jaringan dagang/utang (mekanisme sama dengan pandemi dan difusi teknologi). Stimulus dan penyelamatan bank adalah aksi aktor.
- **Pengangguran** = selisih pekerja tersedia dan kebutuhan resep; "pekerjaan" adalah kebutuhan kelompok. **Ketimpangan** = distribusi stok antarkelompok (Gini hanya laporan); ia berdampak lewat kepuasan dan bobot kekuasaan, bukan langsung meruntuhkan negara.
- **Jangka panjang (muncul, tidak dijadwalkan):** pergeseran sektor menuju otomatisasi, transisi energi fosil → terbarukan → fusi, penuaan dan penyusutan populasi, krisis iklim dan migrasi massal, naik-turunnya negara, era akhir pascakelangkaan atau krisis sumber daya, dan lembaga ekonomi baru (mata uang digital, tata kelola AI, pajak robot, UBI).
- **Prototipe:** stok uang, utang, pangan, energi, barang, pekerja, modal, satu cadangan; resep pertanian, pembangkit, pabrik, ekstraksi, upkeep militer; harga sederhana, inflasi dari uang vs barang; keuangan negara kasar; satu jalur dagang. Menunggu: banyak sektor rinci, bank sentral lengkap, nilai tukar, gelembung, penularan, multi-barang.

Obligasi negara sudah diputuskan (D-63); yang masih terbuka hanya apakah pasar saham/harga obligasi jadi stok sendiri.

Detail: [05-economy-resources](docs/design/05-economy-resources.md)

---

## 7. Populasi dan masyarakat

Sistem ini adalah jembatan antara ekonomi/kebijakan/perang (yang mengubah kondisi) dan politik (yang bereaksi): kondisi menjadi kepuasan, kepuasan menjadi Stabilitas, Stabilitas menjadi modifier pada seluruh negara. Penduduk tidak boleh selalu puas dan tidak boleh selalu marah. Tampilan sederhana, hitungan dalam (D-66).

- **Demografi** **[DISEPAKATI, D-73]** (per negara, beberapa angka agregat, tick tahunan): struktur umur kasar (anak, usia kerja, lansia, cukup untuk penuaan dan pensiun); kelahiran (kekayaan, kesehatan, pendidikan perempuan, urbanisasi, kebijakan keluarga); kematian (kesehatan, pangan, perang, bencana, pandemi); urbanisasi; migrasi internasional dan pengungsi (jaringan; emigrasi dan brain drain adalah konsekuensi Stabilitas rendah); pendidikan (efek lambat, dekade); etnis/bahasa/agama sebagai atribut wilayah (basis identitas dan separatisme tingkat ekstrem); penuaan (beban pensiun dan kesehatan naik, tenaga kerja turun, pembayar pajak berkurang → defisit struktural). Penyusutan populasi diharapkan muncul.
- **Transisi demografi, biaya hidup, taraf hidup** **[DISEPAKATI, D-115]:** kelahiran turun seiring pendidikan dan kemakmuran naik (negara kaya mendatar atau menyusut, negara miskin bisa tumbuh); kematian menanggapi kekurangan pangan dan belanja kesehatan. Biaya hidup = porsi pendapatan rumah tangga untuk kebutuhan pokok (pangan, energi; daftar pokok = data); kelahiran = dasar x efek biaya hidup x efek pendidikan/kemakmuran; sisa pendapatan setelah kebutuhan pokok menentukan konsumsi lain. Kepuasan juga berasal dari taraf hidup (konsumsi per kapita dibanding harapan yang bergeser, tanpa batas subsisten), sedangkan pangan/energi tetap lantai yang sangat menyakitkan bila kurang; bobotnya beda per kelompok (data). Rantai: harga pangan/energi naik → biaya hidup naik → kelahiran dan taraf hidup turun → kepuasan turun. Negara sangat miskin tetap bisa beranak banyak karena pendidikan rendah menjaga fertilitas tinggi. Terinspirasi genre, tetapi sistem dan nama milik sendiri.
- **Kelompok sosial** — empat **[DISEPAKATI, D-71]** (menggantikan sembilan, D-25):

| Kelompok | Peduli pada | Bila puas | Bila tidak puas |
|---|---|---|---|
| Pekerja | pekerjaan, upah, harga barang pokok, kesejahteraan | produktivitas, tenaga kerja, penerimaan wajib militer | produktivitas turun, emigrasi |
| Kelas menengah | pajak, pendidikan, kesehatan, kebebasan | riset/inovasi, kepatuhan pajak, kewirausahaan | brain drain, kebocoran pajak |
| Elite/bisnis | pajak korporasi, regulasi, stabilitas, properti | investasi, modal, investasi asing | pelarian modal, investasi turun |
| Militer | anggaran militer, gaji, gengsi, perang yang masuk akal | moral tempur, efisiensi militer | moral dan efisiensi turun; pada tingkat ekstrem bisa memihak satu faksi dalam perang saudara |

  Daftar ini data, bukan kode: bisa ditambah di era masa depan (mis. pekerja platform/robotik). Tiap kelompok punya bobot kebutuhan, jumlah, kekayaan, organisasi, dan senjata. Bobot kekuasaan kelompok dalam Stabilitas berasal dari Arah Negara (bagian 8).
- **Kebutuhan dan kepuasan:** pangan, energi, barang, pekerjaan, keamanan, kebebasan, identitas (nanti mungkin kesehatan, pendidikan, lingkungan, status). Kepuasan = pemenuhan relatif terhadap harapan. Harapan bergerak lambat mengikuti kondisi nyata, kondisi tetangga/dunia (media), dan generasi. Akibatnya krisis setelah masa makmur lebih berbahaya, dan penurunan tiba-tiba terasa lebih besar dari penurunan absolut ("harapan yang terus meningkat"). **[DISEPAKATI sebagai arah, D-24]**
- **Stabilitas** **[DISEPAKATI, D-70]** (menggantikan tangga eskalasi D-26): satu indikator dari kepuasan tiap kelompok ditimbang kekuasaannya. Konsekuensi berupa modifier bertingkat, bukan event: produktivitas turun → kebocoran pajak → riset melambat → brain drain dan emigrasi → rekrutmen sulit → (SANGAT LANGKA, ekstrem) separatisme regional / perang saudara / negara runtuh. Tingkat ekstrem dipertahankan sebagai rem anti-snowball. Tidak ada protes/mogok/kerusuhan, tidak ada kudeta atau revolusi yang menukar sistem pemerintahan. Represi menjaga Stabilitas jangka pendek tetapi menggeser Arah Negara ke otoriter dan menumpuk harapan tertahan. Negara NPC memakai aturan yang sama.
- **Kejahatan:** dari kemiskinan, pengangguran, ketimpangan, negara lemah, dan peluang pasar gelap; negara menanggapi (polisi, kebijakan, pendidikan) dengan trade-off keamanan vs kebebasan; kejahatan terorganisasi bisa jadi aktor sendiri.
- **Ketimpangan:** dihitung, bukan dikendalikan; memengaruhi kepuasan relatif dan bobot kekuasaan (kekayaan membeli kekuasaan); ketimpangan antarwilayah menekan separatisme dan migrasi.
- **Media dan informasi:** penyebar opini dan harapan lewat jaringan; kebebasan pers adalah kebijakan (modifier) yang menggeser Arah Negara pelan-pelan; era internet mempercepat polarisasi dan naiknya harapan, era deepfake/AI memungkinkan manipulasi. Media bukan aktor; ia modifier pada kecepatan dan arah penyebaran sikap.
- **Nasionalisme dan identitas:** kebutuhan sekaligus alat mobilisasi; ancaman luar menaikkan kohesi sementara, kekalahan membangkitkan revansisme, ketimpangan etnis memicu separatisme (tingkat ekstrem, salah satu efek modifier etnis/agama, D-86); memengaruhi dukungan perang.
- **Etnis dan agama** **[DISEPAKATI, D-86]:** perannya lebih besar daripada sekadar separatisme, tetapi hanya sebagai MODIFIER: bukan kelompok sosial (tetap empat) dan tanpa event atau mekanik sendiri. Contoh efek: wilayah beragam/terbelah lebih peka saat kepuasan turun (Stabilitas); kesamaan agama/etnis menaikkan afinitas antarnegara dan perbedaan menambah gesekan; afinitas dagang/diplomatik dengan diaspora; pendatang berbudaya berbeda berintegrasi lebih lambat; kebijakan/teknologi seperti kloning atau rekayasa genetika menekan Stabilitas lebih besar pada penduduk sangat religius (kontroversi etika, bagian 10); separatisme tetap berlaku sebagai salah satu efek; perang (casus belli melindungi minoritas sekerabat, perlawanan pendudukan lebih kuat bila etnis/agama berbeda). Komposisi bergeser pelan selama 500 tahun. Penjatahan dan kelaparan saat cadangan nasional menipis menurunkan kepuasan dan Stabilitas (D-80).
- **Kesehatan dan pandemi:** pandemi menjalar lewat jaringan, dimulai procedural dari probabilitas kondisi (kepadatan, kontak hewan-manusia, bioteknologi berisiko); tindakan negara (karantina, vaksin, anggaran) adalah keputusan aktor.
- **Infrastruktur:** stok modal yang memengaruhi produktivitas, logistik militer, akses layanan; bisa menjadi target perang; investasinya berefek tertunda sehingga sering dinikmati pemimpin berikutnya.
- **Migrasi antarnegara** **[DISEPAKATI, D-127]:** emigran pindah ke negara tujuan (dorong: miskin/tidak stabil/minim kerja; tarik: taraf hidup, stabilitas, pekerjaan, jarak, hubungan bilateral), muncul dari block tanpa gelombang berskrip; penerima mendapat tenaga kerja dan tekanan sosial bila arus besar, asal kehilangan pekerja dan terdidik (brain drain); penerima makin multietnis (D-86). Tuas Kebijakan imigrasi (Tertutup / Selektif / Terbuka, D-124), dipakai AI juga; arus besar tercatat di kronik. Pengungsi memakai mekanisme sama **[DISEPAKATI, pengguna 2026-12-06]**.
- **Jangka panjang:** penuaan dan penyusutan, urbanisasi raksasa, migrasi iklim massal, bobot kelompok bergeser dan kelompok baru sebagai data, kebutuhan baru (privasi, makna, lingkungan, status digital), identitas regional dan antarplanet baru, masyarakat pasca-kerja.
- **Model layanan sosial** **[DISEPAKATI, D-61]:** kesehatan (gratis universal dibiayai negara / asuransi wajib / swasta), pendidikan (gratis sampai universitas / gratis sampai SMA / berbayar), pensiun (negara / tabungan wajib / tidak ada), kesejahteraan (tunjangan pengangguran, transfer tunai, UBI di era otomasi). Rantai contoh kesehatan gratis: Pekerja miskin dan lansia terlayani → harapan hidup naik → tenaga kerja lebih sehat; tetapi anggaran besar → pajak atau utang naik → lansia hidup lebih lama, biaya terus tumbuh → bila kapasitas rumah sakit kurang, antrean → kepuasan turun lagi.
- **Prototipe:** struktur umur kasar (2–3 kelompok umur), empat kelompok sosial, kebutuhan dasar (pangan, pekerjaan, keamanan, kebebasan), harapan naik, Stabilitas dengan modifier bertingkat minimal, migrasi sederhana. Menunggu: tingkat ekstrem Stabilitas, data etnis/agama rinci, kejahatan, media, pandemi.

Detail: [06-population-society](docs/design/06-population-society.md)

---

## 8. Politik dan hukum

Politik adalah tempat kondisi ekonomi dan sosial berubah menjadi keputusan. **Pemain adalah bangsa, bukan presiden** **[DISEPAKATI, D-69]**: tidak ada parlemen, pemilu, partai, atau kampanye untuk dimainkan. Sebagian besar permainan adalah memilih kebijakan, membayar modal politik, menjaga Stabilitas, dan mengejar agenda pemimpin yang sedang menjabat. Variasi negara (lebih demokratis, lebih otoriter, bentuk masa depan) muncul dari satu spektrum, tanpa aturan terpisah per bentuk.

Empat gagasan penopang:
1. **Arah Negara = spektrum, bukan tipe** **[DISEPAKATI, D-72]** (menggantikan D-27): satu spektrum Demokratis ↔ Otoriter yang bergeser PELAN lewat kebijakan (kekuasaan darurat, pengawasan, kebebasan pers) dan event.
2. **Stabilitas menggantikan pemilu, kudeta, dan protes** **[DISEPAKATI, D-70]**: satu indikator; konsekuensi modifier bertingkat; tingkat ekstrem sangat langka.
3. **Pemimpin berotasi otomatis dengan sifat dan agenda** **[DISEPAKATI, D-69]**.
4. **Suka/benci kebijakan tidak ditulis tangan.** Kebijakan = paket modifier; efeknya pada kebutuhan tiap kelompok dihitung, reaksi mengikuti. **[DISEPAKATI, D-31]**

Elemen:
- **Arah Negara dan bobot kekuasaan:** lebih demokratis → Pekerja dan Kelas menengah lebih berbobot, modal politik dari kepuasan luas, kebijakan lebih lambat tetapi stabilitas tahan lama, riset/inovasi naik, dagang dan hubungan lebih baik dengan sesama demokrasi, dukungan perang lebih sensitif korban; lebih otoriter → Elite/bisnis dan Militer lebih berbobot, kebijakan cepat dan murah tetapi Stabilitas bergantung pada kesetiaan elite dan militer, mobilisasi dan wajib militer lebih mudah, pengawasan lebih efektif, risiko korupsi dan brain drain lebih tinggi, sanksi dan gesekan dari demokrasi. Sifat pemimpin berinteraksi (Reformis menggeser lebih cepat). Bentuk masa depan **[USULAN]** (tata kelola AI, federasi) hadir sebagai sumber kekuasaan baru.
- **Rotasi pemimpin, sifat, agenda** **[DISEPAKATI, D-69]:** pemimpin berganti otomatis tiap beberapa tahun (acak), tanpa pemilu atau kampanye; tiap pemimpin membawa satu atau dua sifat sebagai modifier kecil (Ekonom: pertumbuhan sedikit naik; Hawkish: militer lebih murah, diplomasi lebih sulit; Reformis: kebijakan lebih cepat berlaku; Korup: kebocoran anggaran) yang terasa tetapi tidak mengubah arah bangsa; dan satu agenda jangka menengah (industrialisasi, swasembada pangan, modernisasi militer), tercapai → bonus. Agenda menggantikan siklus pemilu sebagai ritme permainan. NPC memakai aturan yang sama.
- **Stabilitas dan tingkat ekstrem:** lihat bagian 7. Tidak ada kudeta atau revolusi yang menukar sistem pemerintahan; perang saudara hanya pada tingkat ekstrem.
- **Kapasitas negara dan korupsi:** kapasitas = seberapa efektif kebijakan terlaksana (pajak, penegakan, layanan), stok yang dibangun dan tergerus; korupsi = bagian anggaran yang bocor ke pihak tertentu. Dua negara dengan kebijakan sama bisa hasil beda. Teknologi bisa menurunkan korupsi atau malah memusatkan kekuasaan.
- **Kategori kebijakan** **[USULAN]** (hanya pengelompokan UI/data; mekanisme seragam = paket modifier + biaya modal politik + masa transisi): ekonomi, sosial, imigrasi, kebebasan, keamanan, lingkungan, peradilan, teknologi, dan masa depan (hak AI, kewarganegaraan robot, hukum luar angkasa).
- **Proses kebijakan** **[DISEPAKATI, D-67]** (menggantikan D-28): pemain memilih kebijakan → membayar modal politik → berlaku setelah masa transisi. Bila kelompok berkuasa menentangnya, Stabilitas turun (dihitung otomatis). TIDAK ada debat parlemen, voting, koalisi, veto, tinjauan pengadilan, atau referendum konstitusi. Anggaran: tingkat per kategori belanja (D-124) yang berlaku langsung.
- **Modal politik** **[USULAN]:** "mata uang" mengadopsi kebijakan; didapat dari kepuasan luas, hasil baik, agenda tercapai; dihabiskan saat mengadopsi kebijakan yang ditentang kelompok berkuasa atau memanggil darurat. Bukan angka magis, melainkan ringkasan dukungan dan toleransi kelompok pendukung. Pada Arah Negara otoriter lebih banyak bersumber dari kesetiaan elite/militer.
- **Efek tertunda:** reformasi 15–20 tahun sering dinikmati pemimpin berikutnya (muncul dari mesin keputusan dan rotasi, bukan aturan); tooltip harus menjelaskan agar pemain tidak bingung.
- **Lobi dan penolakan:** Elite/bisnis dan kelompok terorganisasi memengaruhi biaya kebijakan lewat kekayaan; kelompok yang dirugikan menurunkan Stabilitas sebanding kekuasaannya; keduanya otomatis, tanpa skrip "serikat selalu menolak".
- **Kekuasaan darurat dan pergeseran Arah Negara:** darurat (perang, pandemi, krisis, terorisme) membuka kebijakan darurat; bila tidak dicabut, Arah Negara bergeser pelan ke otoriter. Penghambat (pers bebas, peradilan independen, Militer netral) adalah bobot yang bisa dilemahkan. Konsekuensi (reputasi, sanksi, brain drain) muncul dari sistem.
- **Hukum internasional:** perjanjian (iklim, non-proliferasi, hak asasi, perdagangan, senjata otonom, ruang angkasa) = paket modifier bagi anggota; pelanggaran → reputasi turun → sanksi, koalisi antarnegara, atau perang; PBB dengan veto Dewan Keamanan adalah struktur di jaringan dengan bobot khusus.
- **Opsi kebijakan dari teknologi:** teknologi baru otomatis membuka opsi kebijakan (Larang/Atur/Izinkan) dari template berdasarkan jenis modifier; kelompok yang nilainya terganggu menekan Stabilitas bukan karena ditulis, tetapi karena modifier teknologi itu mengganggu kebutuhan nilai/identitas mereka. **[USULAN, D-30]**
- **Jangka panjang:** Arah Negara bergeser (demokrasi tumbuh atau terkikis, otoriter digital, tata kelola AI, federasi); negara bergabung dan pecah (tingkat ekstrem); kebijakan baru; perjanjian bertambah atau runtuh; anti-snowball lewat tingkat ekstrem Stabilitas dan overextension.
- **Tuas ekonomi dan layanan sosial sebagai kebijakan** **[DISEPAKATI, D-60, D-61]:** pajak, upah minimum, hukum perburuhan, gaji ASN/militer, pembekuan upah/kontrol harga serta model kesehatan, pendidikan, pensiun, kesejahteraan/UBI adalah paket modifier dengan mekanisme kebijakan yang sama; suka/benci tetap dihitung dari efek pada kebutuhan. Memotong gaji ASN/militer menurunkan Stabilitas dan efisiensi militer.
- **Utang sebagai alat diplomasi** **[DISEPAKATI, D-63]:** pemberi pinjaman (negara atau lembaga internasional fiktif) bisa menekan negara berutang lewat syarat pinjaman yang datang sebagai tawaran diplomatik; terima/tolak adalah keputusan aktor; krisis utang menular lewat jaringan.
- **Prototipe:** kekuasaan empat kelompok dengan bobot dari Arah Negara, Stabilitas dengan modifier bertingkat minimal, beberapa kebijakan sebagai modifier (pajak, subsidi, UBI), satu jalur kebijakan (modal politik + masa transisi), rotasi pemimpin dengan sifat dan agenda sederhana. Menunggu: tingkat ekstrem rinci, lobi, darurat, hukum internasional, kebijakan procedural dari teknologi.

Detail: [07-politics-law](docs/design/07-politics-law.md)

---

## 9. Perang

Perang adalah konversi stok menjadi kehancuran stok lawan, diputuskan aktor yang menghitung manfaat vs biaya, ditopang jaringan suplai, dibatasi dukungan rakyat. Ia harus muncul dari kondisi dunia (kelangkaan, ketakutan, peluang, ideologi), terhubung ke semua sistem, tetap grand strategy, dan memakai mesin yang sama (tidak ada minigame dengan aturan sendiri). Pertempuran = resep penghancur stok, keputusan perang dari mesin aktor, dukungan perang = kepuasan **[DISEPAKATI, D-34]**.

Rantai besar: kelangkaan/ancaman/peluang → aktor menilai "perang" sebagai aksi terbaik → casus belli dan reaksi dunia → mobilisasi → pertempuran mingguan → suplai menentukan siapa bertahan → korban dan biaya menggerus dukungan → Stabilitas turun dan agenda pemimpin terdesak sehingga mesin keputusan bisa menilai damai terbaik → perdamaian sesuai kekuatan tawar → dampak jangka panjang (okupasi, pemberontakan lokal di wilayah pendudukan, sanksi, perubahan peta).

- **Abstraksi menengah** **[DISEPAKATI, D-32]:** pasukan/korps adalah stok (D-81) yang ditugaskan ke FRONT antara negara yang berperang (satu front per pasangan negara bertetangga, plus teater laut/udara), tidak digerakkan antarprovinsi (front = himpunan provinsi perbatasan; garis front maju dengan merebut provinsi bertetangga, D-98, otomatis; pemain hanya menetapkan prioritas tiap front serang/bertahan, D-104); pertempuran mingguan per front; suplai lewat rute antarnegara (perbatasan darat, laut, sekutu); tujuan. Bukan satu angka (terlalu dangkal), bukan divisi dan garis depan per kilometer (terlalu berat). Pemain memikirkan front, tujuan, logistik, diplomasi, ekonomi perang; unit tidak punya animasi tempur, hasil dibaca dari ringkasan perubahan stok dan peta.
- **Sebelum perang:**
  - Casus belli (sengketa wilayah, lindungi minoritas, balasan teror, ganti rezim, sengketa sumber daya, pelanggaran perjanjian, bela sekutu) adalah modifier pada reaksi dunia dan dukungan rakyat, bukan izin teknis. Perang tanpa alasan boleh, tetapi reputasi turun dan sanksi mungkin muncul. Casus belli bisa "dibuat" dan bisa terbongkar. Daftar adalah data. Hubungan buruk akibat sanksi + kebutuhan sumber daya menjadi motif perang merebut sumber daya **[DISEPAKATI, D-126]**.
  - Reaksi dunia: resolusi PBB, veto, sanksi, pembekuan aset, embargo. Sekutu ikut atau menolak lewat mesin aktor yang sama (bukan kewajiban kontrak otomatis); reaksi menyebar lewat jaringan. Aliansi militer adalah organisasi internasional (D-84): jaminan pertahanan bisa menyeret anggota ke perang, tetap lewat mesin aktor yang sama.
  - Dukungan publik: tiap kelompok menilai perang lewat kebutuhan (keamanan, identitas naik; pekerjaan, harga, korban turun). Demokrasi sensitif karena bobot jumlah; otoritarian sensitif pada elite dan militer.
  - Mobilisasi: tentara profesional → cadangan → wajib militer → ekonomi perang total; butuh berminggu-minggu dan terlihat musuh (sumber spiral eskalasi); mencabut tenaga kerja dari ekonomi sehingga output turun dan harga naik.
- **Pasukan:** infanteri, lapis baja, artileri, udara, laut, rudal, pasukan khusus, siber; kemudian drone, otonom, robotik, senjata energi, orbital. Jenis unit adalah data (atribut + resep upkeep). Atribut (kekuatan, generasi peralatan, pelatihan, moral, suplai, kondisi) semua stok. Komandan procedural dengan sifat (agresif, hati-hati, ahli logistik, populer, ambisius, loyal); komandan populer yang tidak puas menurunkan moral dan efisiensi pasukannya (tingkat ekstrem: memihak satu faksi); nama fiktif **[USULAN]**. Kapasitas industri adalah batas perang panjang; harga senjata ikut pasar; embargo memotong pasokan; pasukan besar di masa damai membebani anggaran.
- **Pertempuran darat mingguan** (kualitatif): kekuatan dasar, generasi teknologi, moral dan pelatihan, suplai, medan dan cuaca, benteng, superioritas udara, komandan, intelijen (fog of war), dukungan penduduk lokal. Kedua pihak kehilangan stok, moral bergeser, pertempuran berminggu-minggu, kota besar = pengepungan panjang dengan korban sipil dan dampak reputasi. Ada sedikit faktor acak (seed) **[USULAN]**, tetapi dominasi struktural menentukan.
- **Medan dan cuaca:** gunung, kota, hutan, sungai, gurun, rawa, es, kelak permukaan Bulan/Mars dan orbit; semuanya modifier. Iklim jangka panjang menggeser medan (laut naik, gurun meluas).
- **Logistik, pengepungan, atrisi:** logistik adalah faktor terpenting; suplai mengalir dari ibu kota/pelabuhan/pabrik lewat jalan, rel, pelabuhan, listrik; bisa dipotong (bom, sabotase, blokade). Pengepungan tingkat provinsi **[DISEPAKATI, D-98]** = provinsi atau bagian front terputus dari rute suplai → suplai habis → moral runtuh, muncul dari jaringan tanpa aturan "terkepung". Atrisi: pasukan terlalu besar pada satu front yang suplainya miskin kehilangan stok karena upkeep tak terpenuhi. Kapasitas jaringan membatasi pasukan.
- **Udara, laut, rudal:** superioritas udara per wilayah memberi bonus tempur dan melindungi suplai; pengeboman menghancurkan stok ekonomi dan menghantam moral sipil; zona laut adalah node dagang; blokade memukul ekonomi; invasi amfibi mahal; kapal induk dan kapal selam; rudal vs pertahanan adalah dinamika data.
- **Tangga nuklir** **[DISEPAKATI, D-35]:** konvensional → ancaman nuklir → taktis → strategis. Penangkalan mengubah hitungan lawan; kemampuan second strike menjaga stabilitas; tiap anak tangga menaikkan biaya reputasi; fallout merusak negara yang terkena dan menjalar lewat jaringan; musim dingin nuklir menambah partikel ke stok atmosfer global → suhu turun → panen turun → kelaparan global, satu mekanisme dengan iklim. Rezim yang terpojok lebih berisiko mengeskalasi (ambang dari bobot kekuasaan, bukan angka tetap). Nuklir (dan semua objek riset) diriset bertingkat pada sumbu seperti daya, kecepatan, jangkauan (D-132), dengan laju dibatasi stok peneliti dari penduduk terdidik; naikkan lewat pendidikan atau dana riset besar, tetapi uang tanpa SDM berhasil makin menurun (D-133).
- **Okupasi dan damai:** kontrol ≠ kepemilikan; okupasi yang menekan memicu insurgensi (aktor non-negara) yang menguras penjajah; okupasi punya biaya dan keuntungan lewat resep. War exhaustion = kebutuhan tak terpenuhi yang menumpuk, bukan angka terpisah. Syarat damai (data): aneksasi, negara boneka, ganti rezim, reparasi, zona demiliterisasi, kemerdekaan wilayah, gencatan senjata, dan konflik beku (garis kontrol tanpa perjanjian final yang bisa meledak lagi). PBB atau sekutu bisa jadi mediator.
- **Front dalam negeri:** korban → dukungan dan kepuasan turun → Stabilitas turun (modifier bertingkat: produktivitas, kebocoran pajak, rekrutmen sulit) → agenda pemimpin terdesak; utang perang, inflasi, sanksi memukul kebutuhan sipil; Arah Negara otoriter bisa menahan lebih lama tetapi tingkat ekstrem Stabilitas tetap mengintai; pemenang pun menanggung utang, veteran, ketidakpuasan.
- **Proksi, saudara, non-negara:** perang proksi = perpindahan stok antaraktor; perang saudara saat kekuasaan pihak tidak puas melampaui rezim dan militer terbelah (dua pemerintah efektif); aktor non-negara (pemberontak, teroris, PMC, milisi, kartel) memakai mesin yang sama dan bisa jadi negara baru.
- **Intelijen dan fog of war:** posisi dan niat musuh adalah informasi dengan ketidakpastian; intelijen mengurangi kabut, kontra-intelijen mempertebalnya; **espionase = beberapa operasi siap pakai (curi teknologi, sabotase, propaganda), tanpa mengelola mata-mata satu per satu (D-73)**; sabotase dan operasi rahasia berisiko terbongkar; intelijen salah memunculkan perang "karena salah hitung"; AI intelijen mengurangi kabut di era lanjut.
- **Siber dan informasi:** melumpuhkan listrik, komunikasi, keuangan, komando tanpa deklarasi perang (ambang eskalasi kabur); propaganda dan deepfake memengaruhi dukungan publik; efeknya modifier sementara, pertahanan = investasi.
- **Perang per era** **[USULAN, D-37]:** 2000–2050 perang modern (kekuatan gabungan, rudal presisi, drone awal, siber awal, proksi, terorisme); 2050–2150 drone/otonom dominan, perang sumber daya dan air, hipersonik; 2150–2300 robotik penuh, senjata energi, tentara manusia kecil, komando AI; 2300–2500 antariksa (orbit, Bulan, Mars, asteroid; koloni baru = entitas/negara koloni baru). Era bergeser menurut seed dan kecepatan teknologi.
- **Kontrol pemain** **[USULAN, D-36]:** manual (gerakkan tiap pasukan) dan otomatis (tetapkan front dan tujuan, jenderal AI menggerakkan unit); keduanya tersedia, bisa pindah kapan saja; jenderal AI yang sama dipakai NPC; opsi "perang cepat" saat perang bukan fokus. Manual/otomatis/keduanya masih terbuka.
- **Rekrutmen, produksi, dan peningkatan** **[DISEPAKATI, D-64; abstraksi menengah D-32 DISEPAKATI]:** hukum rekrutmen: sukarela (lebih sedikit, kualitas lebih tinggi), wajib militer (banyak, kualitas lebih rendah, menurunkan kepuasan Pekerja dan Stabilitas), mobilisasi total saat perang. **Kualitas produksi militer [DISEPAKATI, D-117]:** tuas per kategori peralatan (Massal / Standar / Unggul, nama kerja); massal = murah, cepat, bisa dipakai rekrut biasa tetapi lemah dan cepat aus; unggul = mahal, lambat, butuh prajurit terlatih; di atas varian riset (D-76), terkait hukum rekrutmen, ganti tingkat butuh transisi. Pemain menetapkan **prioritas produksi** (tank, drone, dst.) dan pabrik menyesuaikan di bawah kap (D-68). Prajurit berasal dari usia kerja → pekerja pabrik berkurang → ekonomi bisa turun; pelatihan butuh waktu, rekrut lebih lemah dari veteran; gaji dan upkeep adalah pos anggaran. Peralatan adalah STOK (mis. korps lapis baja memegang stok tank generasi 3), bukan tank individual. Produksi = resep: pabrik senjata (baja + energi + cip + pekerja → tank), unit lapis baja (tank + awak terlatih → kekuatan militer). Peningkatan: riset generasi baru (1 → 2 → 3 → otonom), ganti lini produksi (output turun saat transisi), perluasan kapasitas (modal + waktu), modernisasi peralatan lama (lebih murah, kurang bagus), impor (cepat tetapi bergantung, bisa diembargo), produksi berlisensi, ekspor senjata (uang dan pengaruh). Emergen: perang panjang → pabrik sipil dialihkan → barang konsumsi langka → harga naik → Stabilitas turun; tank modern butuh cip → embargo cip → produksi macet.
- **Stok militer** **[DISEPAKATI, D-81; amunisi habis D-87]:** pasukan butuh tiga stok: peralatan (tank, drone, pesawat; yang hancur tidak terganti bila stok kosong), amunisi (terpakai tiap pertempuran), bahan bakar (terpakai gerak, pesawat, kapal). Perang menguras amunisi dan bahan bakar tiap minggu; pabrik mengisi ulang; bila produksi lebih lambat dari konsumsi, stok habis dan ofensif berhenti. Bahan bakar habis: unit tidak bisa bergerak. Amunisi habis **[DISEPAKATI, D-87]:** unit tidak bisa bertempur sama sekali; amunisi diisi ulang lewat impor atau produksi hanya secepat kapasitas mengizinkan, sehingga laju tempur berkelanjutan dibatasi kapasitas pengisian. Efek emergent: persiapan perang terlihat (penimbunan mendadak amunisi/bahan bakar terdeteksi intelijen sebagai tanda serangan); perang panjang dimenangkan industri, bukan hanya tentara besar (stok awal menentukan ofensif pertama, pabrik menentukan siapa bertahan); sekutu mengirim pasokan tanpa ikut perang; blokade memutus pasokan sehingga negara yang bergantung bahan bakar atau cip impor lumpuh cepat.
- **Tanpa strategi dominan** **[DISEPAKATI, D-65]:** setiap pilihan harus punya penangkal; contoh kerja tentara sukarela + senjata otonom. Kuat bila: era 2050+, negara kaya berteknologi tinggi dengan cip/energi/industri sendiri, perang pendek atau jauh, tenaga kerja tetap di pabrik. Kelemahan yang muncul: mahal; rantai pasok rapuh (embargo cip); rentan siber; butuh energi (pembangkit dibom → mati); kalah jumlah dalam atrisi panjang melawan wajib militer massal berindustri besar; okupasi dan kontra-pemberontakan butuh manusia dan robot menambah kebencian lokal; tidak tersedia 2000–2040; larangan internasional → sanksi. Penangkal: wajib militer massal (atrisi, okupasi), siber + embargo cip; robot sendiri menangkal pasukan massal berteknologi rendah. Efek politik: tentara jadi robot → bobot kekuasaan kelompok Militer menyusut dan rem represi hilang (negara bisa menjaga Stabilitas dengan paksa tanpa persetujuan Militer); pengendali robot sangat berkuasa → Arah Negara bergeser ke otoriter.
- **Jangka panjang:** unit manusia berkurang sehingga biaya korban turun dan ambang perang turun (dunia berisiko); medan bertambah (siber, orbit); tujuan bergeser ke air, lahan subur, mineral strategis, orbit; hukum internasional berevolusi; aktor non-negara bisa sangat berpengaruh; negara besar yang terlalu melar mudah pecah.
- **Prototipe:** pertempuran sebagai satu resep, keputusan perang dari mesin aktor, dukungan perang lewat kepuasan, efek ke ekonomi, damai dasar (status quo atau aneksasi). Menunggu: komandan, medan, udara/laut/rudal, nuklir penuh, okupasi, proksi, siber, intelijen, jenderal AI, era 2050+. Sukses = perang muncul, berakhir, dan berdampak tanpa skrip.

Detail: [08-war](docs/design/08-war.md)

---

## 10. Riset dan teknologi

Tech adalah data. Riset adalah resep (uang + peneliti + komputasi → stok pengetahuan); pengetahuan yang melewati ambang membuka teknologi. Teknologi = paket data berisi (a) modifier pada resep/kebutuhan, (b) resep baru, (c) opsi hukum baru **[DISEPAKATI, D-38]**. Difusinya memakai mekanisme jaringan yang sama dengan penyakit dan ideologi. Hukum bisa melarang pemakaian teknologi yang sudah ditemukan: resep dan modifiernya nonaktif di negara itu. Teknologi juga menentukan apa yang tampak di peta: tanpa riset (mis. kereta api, arsitektur gedung tinggi) tidak ada konten itu di negara tersebut, tahun berapa pun (D-130).

- **Sumber riset:** anggaran riset, jumlah dan kualitas peneliti (pendidikan, universitas, kebebasan akademik), sektor swasta, kapasitas komputasi, bonus AI (dengan pengimbang), kolaborasi internasional, stabilitas dan infrastruktur. Pengetahuan disimpan per negara per cabang.
- **Perbedaan awal 2000** **[USULAN]:** negara maju (AS, Jepang, Eropa Barat) lebih maju di komputasi, biotek, material, militer; berkembang menengah punya sebagian; miskin tertinggal. Bukan nasib tetap: yang tertinggal bisa mengejar, yang maju bisa stagnan atau runtuh.
- **Difusi, spionase, brain drain** **[USULAN, D-40]:** meneliti yang sudah dimiliki orang lain lebih murah. Jalur: perdagangan, aliansi dan perjanjian, lisensi/transfer, investasi asing dan multinasional, mahasiswa/peneliti yang pulang, spionase (berisiko terbongkar), kebocoran. Brain drain: peneliti berpindah dari negara miskin/represif ke kaya/bebas mengikuti kepuasan. Hambatan: embargo, kontrol ekspor, perang dagang, kekayaan intelektual. Pengejar cepat di awal, melambat di frontier.
- **Cabang** **[DISEPAKATI, D-134]:** 18 cabang riset: energi; transportasi; komputasi dan AI; telekomunikasi dan internet; kedokteran; genetika dan biotek; industri dan material; pertanian dan pangan; air dan lingkungan; konstruksi dan kota; militer darat, laut, serta udara dan rudal; nuklir dan strategis; siber dan intelijen; luar angkasa; ekonomi dan tata kelola; sosial dan pendidikan; ditambah rumpun procedural Keluarga eksotis 2300+. Tiap cabang berisi sekitar 20 teknologi dalam beberapa lajur (sekitar 350–400 teknologi tetap 2000–2100). AI adalah satu cabang dengan lima level (D-41) yang mempercepat riset lain tetapi dibatasi chip × energi × data × talenta (D-42, talenta = peneliti, D-133). Setiap teknologi punya tingkat, tiga sumbu atribut, dan 2–3 arah varian dengan trade-off (D-132, D-76). Cabang saling bergantung. Katalog: [09a](docs/catalog/09a-katalog-teknologi.md), [09b](docs/catalog/09b-katalog-teknologi.md).
- **Pohon:** 2000–2100 pohon tetap yang realistis (mudah dipahami dan dikalibrasi); 2100–2500 procedural (urutan dan ketersediaan diacak seed, ada teknologi yang hanya muncul di sebagian dunia, bisa digantikan alternatif). Generator harus menghasilkan data valid (prasyarat tidak sirkular, semua punya efek), diuji headless. Ukuran pohon tetap kira-kira 350–400 teknologi (D-134) ditambah keluarga procedural; tiap node tetap bermakna, bukan sekadar "+x%". **[USULAN, D-39; ukuran DISEPAKATI, D-134]**
- **Terobosan dan jalan buntu:** terobosan = peristiwa berpeluang dari tumpukan pengetahuan, kebebasan akademik, kolaborasi; jalan buntu = jalur menjanjikan tak berujung (di sebagian seed fusi komersial tak pernah jadi). Keduanya menjaga masa depan tak terprediksi dan tercatat di kronik.
- **Teknologi berisiko:** geoengineering (efek samping, pemutusan mendadak = lonjakan suhu), biotek (pandemi buatan, senjata biologis), AI (insiden, konsentrasi kekuasaan), nuklir/fusi (kecelakaan, proliferasi). Risiko = probabilitas dari kondisi (tingkat teknologi, regulasi, pengawasan, tekanan kompetisi); negara yang tertekan mengambil risiko lebih besar.
- **Etika dan hukum:** reaksi kelompok dihitung dari efek teknologi pada kebutuhan mereka, bukan tabel suka/benci. Tech baru membuat opsi hukum baru. Negara yang melarang lebih aman dan stabil tetapi tertinggal; yang mengizinkan untung tetapi menghadapi reaksi. Riset ilegal ("pasar gelap") bisa menimbulkan insiden. Perjanjian bisa melarang teknologi (senjata biologis, AI otonom).
- **Jangka panjang:** 2000–2050 globalisasi teknologi, internet, energi terbarukan awal; 2050–2150 krisis iklim mendorong penyimpanan, fusi, penangkapan karbon, pertanian vertikal; 2150–2300 manufaktur molekuler, augmentasi, birokrasi AI, difusi hampir tak terbendung; 2300–2500 teknologi antariksa dan energi, cabang procedural berbeda per seed. Teknologi bisa punah jika negara runtuh **[USULAN]**.
- **Varian riset** **[DISEPAKATI, D-76]:** teknologi adalah TEMPLATE; hasil akhirnya dibentuk negara yang meneliti: template + kondisi negara (sumber daya, industri, geografi, Arah Negara) + keahlian/tradisi nasional yang menumpuk + faktor acak kecil (seed) = varian unik negara itu. Saat riset selesai pemain memilih SATU dari 2–3 arah rancangan (mis. berat / ringan / cerdas) dengan satu klik; arah yang ditawarkan dan kualitasnya bergantung kondisi negara, lalu ditambah kuirk acak kecil (positif, mis. mesin sangat andal sehingga upkeep murah; negatif, mis. transmisi cacat sehingga sering mogok di medan berat). Contoh "Tank Generasi 3": negara dataran kaya baja → tank berat (baja tebal, lambat, haus baja); negara berpegunungan ekonomi menengah → tank ringan (lincah, murah, baja tipis); pemimpin cip/AI → tank cerdas (sensor dan penargetan unggul, mahal, rentan embargo cip); negara miskin berpenduduk besar → tank massal (sederhana, murah, cepat dibuat). Tidak ada varian yang selalu terbaik (D-65). Tradisi: negara yang puluhan tahun membuat tank berat makin mahir di situ; selama 500 tahun tiap negara membentuk "gaya" sendiri secara emergent. Berlaku untuk semua teknologi: reaktor nuklir (lebih aman / murah / kecil), AI (hemat energi / sangat kuat / militer), pertanian (tahan kekeringan / hasil maksimum), kedokteran (massal murah / canggih mahal). Efek turunan: pasar senjata beragam (membeli dari A beda dengan dari B), spionase mencuri varian negara itu (mungkin sedikit terdegradasi), lisensi menghasilkan varian negara pemilik. Di bawah block: hanya paket modifier + varian resep (input/output berbeda); tidak ada sistem baru.
- **Prototipe:** riset sebagai satu resep, 5–10 teknologi fiktif (modifier + satu resep + satu opsi hukum), difusi sederhana, satu teknologi kontroversial untuk menguji larangan. Menunggu: pohon lengkap, procedural 2100+, brain drain rinci, spionase, risiko tinggi.

Detail: [09-research-tech](docs/design/09-research-tech.md)

---

## 11. AI sebagai teknologi

AI di sini adalah teknologi di dalam dunia game (bukan AI pemain/NPC). Ia cabang teknologi dengan lima tingkat, dan menjadi uji terbaik prinsip emergent (UBI harus muncul sendiri). Semua tingkat, urutan, dan label adalah ASUMSI DESAIN, bukan prediksi dunia nyata; waktu kemunculannya procedural (tergantung investasi dunia dan seed) dan bisa tidak pernah tercapai di beberapa seed.

| Tingkat | Nama | Ciri |
|---|---|---|
| 1 | AI sempit | analitik, prediksi, rekomendasi; produktivitas kecil di banyak sektor |
| 2 | AI generatif/asisten | otomatisasi kerah putih mulai; deepfake dan manipulasi informasi |
| 3 | Agen otonom dan robotika | otomatisasi industri dan logistik besar; pengangguran massal berpotensi muncul |
| 4 | AGI | lompatan riset; tata kelola berbasis AI; kekuasaan terkonsentrasi pada pemilik |
| 5 | Superintelijen (opsional) | risiko tinggi, mengubah aturan main; bisa dinyalakan/dimatikan di pengaturan |

Lima level **[DISEPAKATI, D-41]**. Tingkat 1 awal sudah ada di sebagian negara pada 2000.

- **Kekuatan AI = chip × energi × data × talenta** **[DISEPAKATI, D-42]:** chip butuh semikonduktor dan mineral strategis (terkonsentrasi di sedikit negara, titik rawan); energi (pusat data bersaing dengan rumah tangga dan industri); data (populasi digital, jaringan, aturan privasi; otoriter mengumpulkan lebih banyak tetapi mungkin kurang inovatif); talenta (pendidikan, kebebasan, brain drain). Kelemahan satu faktor membatasi hasil, pengimbang alami terhadap pemimpin yang kabur.
- **Kontrol pemain: program AI** **[DISEPAKATI, D-68]:** pemain mendanai satu "program AI" dan membangun kapasitas; rantai tambang → fab → pusat data berjalan di latar, tooltip menunjuk hambatan.
- **Detail rantai AI** **[DISEPAKATI, D-74]:** pusat data butuh air pendingin (masalah bagi negara kering, makin buruk saat krisis iklim); cip cepat usang (generasi baru membuat cip lama tidak efisien → penggantian terus-menerus); menyewa komputasi dari pusat data negara lain cepat tetapi membuat ketergantungan dan bisa diputus saat konflik; impor cip lebih murah daripada fab sendiri tetapi bisa diembargo; negara dengan energi murah dan melimpah (hidro, nuklir, surya gurun, kelak fusi) unggul di AI; rantai Energi → AI → Ekonomi dan Militer membuat transisi energi strategis; banyak pusat data menaikkan permintaan listrik → harga listrik naik bagi rakyat dan pabrik → kepuasan turun, dan CO₂ naik bila berbahan fosil.
- **Geopolitik chip:** produsen terpusat = ketergantungan global. Alat politik: pembatasan ekspor, embargo, subsidi, nasionalisasi, sabotase/siber/spionase. Negara produsen jadi pusat ketegangan (insentif invasi, blokade, perlindungan). Embargo mendorong swasembada, fragmentasi rantai pasok, inflasi teknologi; embargo mineral membalas embargo chip. Semua dari mesin keputusan aktor yang melihat chip sebagai kelangkaan.
- **Dampak per bidang** (muncul dari block): ekonomi (produktivitas naik; pengangguran, ketimpangan, konsentrasi modal), pemerintahan (birokrasi efisien dan korupsi turun; keputusan opak, Arah Negara bergeser ke otoriter), pengawasan (Stabilitas naik; kebebasan turun), riset (percepatan; pemimpin kabur), kesehatan (usia hidup naik; ketimpangan akses), media (personalisasi; deepfake dan manipulasi opini), siber (pertahanan otomatis; serangan otomatis), masyarakat (waktu luang; kebutuhan nilai sebagian kelompok terganggu, hak AI sebagai opsi kebijakan).
- **Respons kebijakan harus MUNCUL** **[DISEPAKATI, D-43]:** pajak robot (Pekerja setuju, Elite/bisnis menolak), UBI (aksi terbaik bagi Pekerja yang pekerjaannya hilang; mengadopsinya memakan modal politik dan membuat Elite/bisnis marah lewat pajak), pelatihan ulang (hasil tertunda 15–20 tahun, sering dinikmati pemimpin berikutnya sehingga cenderung dihindari), larangan/regulasi (dilema bila negara lain tidak melarang), jam kerja lebih pendek, jaminan kerja negara, nasionalisasi AI, redistribusi kepemilikan. Semua data opsi kebijakan. Hasil berbeda tiap seed: ada dunia jatuh ke ketimpangan ekstrem, ada yang jaring pengamannya stabil.
- **AI untuk perang:** drone dan kawanan (korban sendiri sedikit, dukungan publik jatuh lebih lambat, ambang perang turun), komando AI (perlombaan kecepatan, manusia dalam loop makin sedikit), intelijen AI (fog of war berkurang, kejutan sulit), penargetan AI (presisi vs kesalahan sistematis), siber AI, pertahanan udara AI. Sistemik: perang lebih mudah dimulai; insiden eskalasi (sistem otonom salah baca) dengan probabilitas dari tingkat otonomi, tekanan waktu, kualitas pengawasan; perlombaan senjata AI; perjanjian pelarangan senjata otonom sebagai opsi hukum internasional (verifikasi sulit); militer manusia melemah sementara pemilik sistem AI menguat.
- **Tentara robot dan strategi dominan** **[DISEPAKATI, D-65]:** tentara menjadi robot → bobot kekuasaan kelompok Militer menyusut dan rem represi hilang (negara bisa menjaga Stabilitas dengan paksa tanpa persetujuan Militer), pengendali sistem robot memegang kekuasaan besar → Arah Negara bergeser ke otoriter. Tentara sukarela + senjata otonom punya penangkal (embargo cip, siber, atrisi, okupasi, larangan internasional); detail di bagian 9.
- **Pengimbang agar pemimpin tidak kabur** **[USULAN, D-44; risiko desain terbesar]:** batas chip, energi, data; difusi; diminishing returns pada pengetahuan frontier; reaksi politik internal (pengangguran massal → Stabilitas turun, tingkat ekstrem bagi yang tak merespons); reaksi eksternal (koalisi, sanksi, embargo chip balik, sabotase); overextension pada satu rantai pasok; risiko AI itu sendiri; hukum dan perjanjian; kejenuhan permintaan. Semua dari block, bukan "rubber band" tempelan; diverifikasi dengan tes headless.
- **Peristiwa risiko AI (opsional di pengaturan):** krisis pasar karena AI trading (kontagion lewat jaringan), keputusan aneh AI pemerintah (beda tujuan ditetapkan vs kebutuhan nyata), insiden AI tak terkendali di era akhir (kegagalan infrastruktur, manipulasi, atau fiksi ilmiah). Dipicu probabilitas dari kondisi. **Terbuka:** realistis saja atau boleh fiksi ilmiah? **[USULAN]** tombol tiga posisi: mati / realistis / fiksi ilmiah.
- **Penasihat** **[USULAN, D-46]:** makin tinggi teknologi AI di negara pemain, makin pintar nasihatnya (2000 sering salah/tidak lengkap, abad ke-22 hampir sempurna); diwujudkan sebagai modifier pada akurasi estimasi, bukan sistem terpisah. Risiko: terlalu sempurna membuat game main sendiri, sehingga preferensi tetap di tangan pemain.
- **Jangka panjang:** 2000–2050 tingkat 1–2 (otomasi kerah putih, deepfake, perlombaan chip); 2050–2150 tingkat 3 (otomasi industri, ketimpangan, UBI/pajak robot, drone otonom, perjanjian senjata otonom); 2150–2300 tingkat 4 jika tercapai; 2300–2500 tingkat 5 opsional, atau pasca-kelangkaan, atau krisis AI. Dunia tanpa tingkat tinggi tetap valid.
- **Prototipe:** satu teknologi "otomasi" fiktif yang mengurangi kebutuhan pekerja (uji alur UBI/pajak robot), satu stok chip dan satu resep pusat data, opsi kebijakan "pajak otomasi" dan "tunjangan dasar". Menunggu: lima tingkat, geopolitik chip penuh, AI militer, penasihat pintar, peristiwa risiko, tingkat 5.

Detail: [10-ai-technology](docs/design/10-ai-technology.md)

---

## 12. Aktor dan mesin keputusan

Dunia hidup karena ada pihak yang bertindak. Satu mesin yang sama untuk semua aktor, perbedaan karakter dari data. **[DISEPAKATI, D-45]**

> Aktor memilih aksi dengan perkiraan efek terbaik pada kebutuhan para pendukungnya (ditimbang kekuasaan mereka), dikurangi biaya dan risiko.

- Tidak ada AI perang, AI ekonomi, AI diplomasi terpisah; satu daftar kandidat aksi, satu cara menilai. Perang, aliansi, adopsi kebijakan, penyesuaian pajak dan anggaran, investasi riset adalah jenis aksi di data. Pemain adalah aktor yang aksinya dari input manusia.
- **Jenis aktor:** negara (pendukung = empat kelompok sosial menurut bobot Arah Negara); pemberontak/separatis (hanya tingkat ekstrem Stabilitas, langka); korporasi (pemilik, karyawan, pemegang saham); faksi kelompok (Militer, Elite/bisnis); organisasi internasional/blok; pemain (bangsa, bukan presiden). Aktor lahir dan hilang secara procedural.
- **Informasi:** aktor menilai berdasarkan pandangan, bukan kebenaran penuh; kondisi domestik akurat, pihak lain diperkirakan dan lebih kabur untuk rival. Kualitas pandangan bergantung intelijen dan teknologi; ini memberi ruang kesalahan penilaian yang realistis.
- **Kandidat aksi (data):** jenis dan target, prasyarat (siapa boleh), biaya (uang, modal politik, pasukan, reputasi), efek yang diperkirakan, risiko (gagal, reaksi pihak lain), durasi/penundaan (manfaat terlambat dihargai sesuai horizon aktor). Kandidat berasal dari aksi relevan, bukan seluruh ruang kemungkinan.
- **Cara menimbang (tanpa rumus):** (1) perkirakan perubahan kebutuhan tiap kelompok pendukung; (2) timbang dengan kekuasaan kelompok itu bagi aktor; (3) kurangi biaya dan risiko, termasuk kehilangan dukungan kelompok lain dan reaksi musuh; (4) pilih nilai tertinggi dengan sedikit variasi acak bila skor berdekatan; (5) "tidak melakukan apa-apa" selalu kandidat dan sering menang jika semuanya mahal.
- **Kepribadian dan perbedaan:** siapa pendukungnya (Arah Negara otoriter menimbang Elite/bisnis dan Militer, lebih demokratis menimbang Pekerja dan Kelas menengah); bobot kepribadian (toleransi risiko, kesabaran, reputasi, agresivitas) serta sifat dan agenda yang dibangkitkan procedural untuk pemimpin baru; memori dan hubungan (dendam, kepercayaan, utang budi) sebagai stok; kemampuan. Pergantian pemimpin mengubah bobot, jadi perilaku bergeser tanpa kode baru.
- **Satu mesin banyak urusan:** perang (deklarasi adalah aksi; selama perang aksi berikut dipilih sama), diplomasi (satu skor hubungan per pasangan negara + aliansi, perjanjian dagang, sanksi, ancaman, bantuan; respons = aksi terima/tolak; D-73), adopsi kebijakan (pemerintah NPC atau penasihat menilai; biaya modal politik, berlaku setelah masa transisi, penolakan kelompok berkuasa menurunkan Stabilitas), kebijakan ekonomi, tingkat ekstrem Stabilitas (perbandingan kekuasaan), riset, korporasi.
- **Organisasi internasional** **[DISEPAKATI, D-84]:** jenis: badan global (resolusi, sanksi, penjaga perdamaian, dewan keamanan dengan veto untuk segelintir anggota); aliansi militer (pertahanan bersama, bisa menyeret ke perang); blok/uni ekonomi (dagang bebas → pasar bersama → mata uang bersama → mungkin persatuan politik penuh/merger); kartel sumber daya; lembaga keuangan (pinjaman bersyarat, lembaga fiktif yang ada); badan kerja sama event global (kesehatan, iklim). Dinamis dan procedural: dapat terbentuk, meluas, pecah, bubar selama 500 tahun; blok baru muncul dari kepentingan bersama (mis. pakta air saat krisis air); pengaruh mengikuti ekonomi, kontribusi, dan kekuatan. Tuas pemain: gabung/keluar, usul resolusi atau sanksi (anggota memilih otomatis), sumbang dana, dirikan organisasi baru dengan negara undangan. Efek sebagai modifier: bonus dagang, jaminan pertahanan, biaya kedaulatan (mis. pasar bersama melarang tarif tinggi), respons bersama event global (D-77). Persepsi ancaman: penantang yang menutup jarak dengan adidaya mapan terasa mengancam sehingga hubungan memburuk (D-85).
- **Paket kebijakan** **[DISEPAKATI, D-123]:** selain langkah satu tuas, kandidat berpasangan (tuas pendapatan + belanja searah) dan langkah kedua bertahap di atas langkah tunggal terbaik, karena menilai semua kombinasi terlalu mahal; pemain bebas mengubah banyak tingkat tuas lalu satu Terapkan.
- **Performa** **[USULAN, D-47]:** sedikit kandidat per berpikir (subset relevan dari kebutuhan paling tak terpenuhi dan peluang terbuka); aktor kecil berpikir lebih jarang, negara dalam perang sering; penilaian memakai perkiraan murah orde pertama; hasil di-cache bila kondisi tak berubah; target sekitar 190 negara + ratusan faksi dan korporasi dalam 26.000 tick headless (belum diukur).
- **Jenderal AI** **[USULAN]:** mesin yang sama pada aksi militer (kandidat = gerakan, penugasan, penarikan; nilai = progres, risiko, suplai, medan), dipakai NPC dan opsional pemain; sifat komandan = bobot yang memengaruhi moral dan efisiensi pasukannya; kecerdasannya naik dengan teknologi AI dunia.
- **Penasihat dan otomasi pemain** **[USULAN, D-46]:** kabinet menjalankan mesin yang sama dari sudut domainnya (ekonomi, militer, diplomasi) dan melaporkan kandidat teratas beserta alasannya; saran bisa diterima, ditolak, atau dibiarkan otomatis. Pemain bisa menyerahkan domain (anggaran, perdagangan, perang, riset) ke mesin dengan preferensi yang diatur sendiri, berguna untuk lompat waktu; di akhir permainan seluruh urusan dalam negeri dapat diserahkan ke penasihat AI agar pemain fokus pada grand strategy (D-73). Menteri keuangan memperingatkan arah defisit (D-75). Kecerdasan penasihat naik dengan AI dunia (modifier pada kualitas informasi dan jumlah kandidat); diimbangi kemampuan terbatas dan bias ideologi menteri.
- **Penjelasan (explainability):** setiap aksi menyimpan jejak keputusan (kandidat teratas, kontribusi tiap kelompok, biaya, risiko, faktor penentu), sehingga pemain bisa bertanya "mengapa?" dan melihat rantainya. Disimpan ringkas untuk aksi penting saja (perang, kebijakan, tingkat ekstrem Stabilitas) dan masuk kronik; juga alat debug.
- **Jangka panjang:** aktor baru (negara hasil separatisme, korporasi raksasa, entitas supranasional, koloni antariksa); pendukung dan bobot berubah mengikuti struktur sosial; mesin "ditingkatkan" teknologi (kandidat lebih banyak, pandangan lebih jelas) tetapi tetap mesin yang sama; tata kelola AI = aktor dengan pendukung dan bobot lain (pergeseran Arah Negara), bukan jenis aktor baru.
- **Prototipe:** satu mesin sederhana untuk negara, beberapa jenis aksi (perdagangan, pajak/anggaran, kebijakan, perang), rotasi pemimpin dengan sifat/agenda sederhana, bobot kepribadian minimal, jejak keputusan teks. Ditunda: penasihat dan otomasi, jenderal AI, intelijen, aktor procedural, korporasi, diplomasi kompleks, optimasi 190 negara.

Detail: [11-actors-decisions](docs/design/11-actors-decisions.md)

---

## 13. Masa depan procedural dan era

Dunia nyata hanya titik awal; game 500 tahun tidak boleh mengulang sejarah. Penyimpangan dimulai sejak minggu pertama: tidak ada skrip "2001 terjadi X"; perbedaan kecil dari sumber acak berseed diperbesar oleh sistem. **[DISEPAKATI, D-04]** Prinsip: acak hanya sebagai sumber variasi awal, akibat ditentukan perhitungan. Event dipicu angka; template narasi memberi warna **[DISEPAKATI, dari blok 8]**.

Unsur masa depan (semua komposisi block):
- **Pemimpin procedural: rotasi, sifat, agenda** **[DISEPAKATI, D-69; pemimpin awal 2000 fiktif tetap USULAN, D-18]:** pemimpin dibangkitkan (nama fiksi) dan berotasi otomatis tiap beberapa tahun (acak), tanpa pemilu atau partai; tiap pemimpin punya satu atau dua sifat (modifier kecil) dan satu agenda jangka menengah (tercapai → bonus). NPC memakai aturan yang sama.
- **Event** (krisis finansial/utang, pandemi, bencana, terobosan, tawaran diplomatik; sangat langka separatisme/perang saudara): tampil sebagai **pop-up dengan dua atau tiga pilihan** dan menjadi sumber utama cerita **[DISEPAKATI, D-73]**; pemicu kondisi angka (utang tinggi + kepercayaan turun → peluang krisis; Stabilitas sangat rendah lama + identitas regional kuat → peluang separatisme); akibat paket modifier/perubahan stok; sedikit template narasi untuk teks.
- **Event global** **[DISEPAKATI, D-77]:** kejadian yang menimpa banyak negara sekaligus dengan dampak berbeda per negara. Dua sumber: (1) sebagian besar EMERGENT, muncul saat angka dunia melewati ambang (CO₂ global, jaringan aliansi terkunci, utang dunia menumpuk); (2) segelintir bencana alam acak yang tak bisa dicegah (supervolcano, badai matahari, asteroid), satu-satunya yang murni acak, berbasis data dan sangat langka. Kategori: Penyakit (pandemi procedural dengan daya tular dan keparahan berbeda, resistansi antibiotik, pandemi buatan; menyebar lewat jaringan dagang/perjalanan), Perang (perang dunia lewat rantai aliansi, perang nuklir → musim dingin nuklir, perlombaan senjata), Lingkungan (titik kritis iklim: runtuhnya es, kenaikan muka laut mendadak; kekeringan besar; gagal panen global; runtuhnya laut dan perikanan), Alam (supervolcano → musim dingin vulkanik, badai matahari, asteroid), Ekonomi (krisis finansial global, guncangan harga minyak, kelangkaan cip), Teknologi (insiden AI, virus siber global, terobosan besar mis. fusi ditemukan sehingga minyak mendadak tak berharga), Sosial (gelombang migrasi massal, gelombang ideologi antarnegara). Dampak per negara bergantung keterpaparan, kerentanan, dan kapasitas respons (kualitatif): pandemi menjangkiti hub dagang lebih dulu dan negara dengan layanan kesehatan gratis serta rumah sakit kuat pulih lebih cepat; kenaikan muka laut paling menghantam negara pesisir/pulau, dataran tinggi nyaris aman; badai matahari melumpuhkan negara yang paling bergantung pada AI/elektronik (teknologi tinggi tidak selalu aman, semangat D-65); gagal panen global membuat importir pangan kelaparan dan eksportir untung. Alur: awal → puncak → pemulihan (bulan sampai tahun); pemain mendapat pop-up 2–3 pilihan (pandemi: lockdown, ekonomi terpukul tetapi korban sedikit / tutup perbatasan, dagang terputus / biarkan menyebar, ekonomi jalan tetapi korban banyak). Kerja sama global (riset vaksin bersama, perjanjian iklim) dengan dinamika penumpang gratis: yang tak berkontribusi tetap menikmati hasil sehingga timbul ketegangan diplomatik. Rantai contoh: CO₂ tinggi → titik kritis lapisan es → muka laut naik → kota pesisir tenggelam → gelombang pengungsi → tetangga tutup perbatasan → hubungan memburuk → rebutan lahan subur → perang.
- **Peringkat kekuatan dan pergantian adidaya** **[DISEPAKATI, D-85]:** peringkat nasional kualitatif (tanpa rumus) dari ekonomi, militer, teknologi, pengaruh diplomatik/soft power, stabilitas, populasi; per kategori dan keseluruhan, dengan grafik sejarah 500 tahun ("siapa adidaya per dekade"). Tingkat status: Adidaya, Kekuatan Besar, Kekuatan Regional, Negara Kecil. Adidaya punya pengaruh lebih di organisasi dan menarik sekutu, tetapi memicu balancing (pihak lain beraliansi melawannya) dan overstretch (biaya komitmen global). Pergantian adidaya EMERGENT, tidak diskrip: overextension dan stabilitas (anti-snowball, D-70), demografi (penuaan), difusi teknologi (pengikut meneliti lebih murah), deplesi sumber daya, iklim, event global, kekuatan baru naik. Saat selisih penantang dan mapan menyempit, mesin keputusan menilai ancaman dan hubungan memburuk. Kronik mencatat era dominasi ("Era adidaya Negara X, 2000–2060"); tahun di puncak masuk skor warisan (D-73).
- **Organisasi internasional: pembentukan dan pembubaran** **[DISEPAKATI, D-84]:** lahir dari kepentingan bersama yang dinilai mesin keputusan, meluas saat manfaat melebihi biaya kedaulatan, pecah saat kepentingan anggota menyimpang, bubar saat tujuan hilang; semua tercatat di kronik.
- **Negara baru** **[USULAN]:** kelompok etnis/regional beridentitas kuat dengan Stabilitas sangat rendah dalam waktu lama (tingkat ekstrem, sangat langka), punya kekuasaan, rezim lemah → peluang separatisme naik (negosiasi atau perang). Nama dan bendera procedural dari generator berbasis budaya/bahasa/wilayah asal; aktor baru mewarisi provinsi tertentu beserta populasi, sumber daya, dan kelompok di dalamnya dari negara induk (D-100).
- **Keruntuhan, penggabungan, persatuan:** keruntuhan adalah hasil Stabilitas yang runtuh pada tingkat ekstrem (negara terlalu melar, utang, perang), bukan skrip; penggabungan terjadi saat aktor menilai "gabung" memperbaiki kebutuhan pendukung (keamanan, perdagangan, skala riset) lebih daripada biaya kedaulatan; federasi global di era akhir adalah kelanjutannya.
- **Iklim** **[USULAN, D-49]:** pembangkit → CO₂ global → suhu → modifier panen menurut lintang; es mencair → muka laut → provinsi pesisir kehilangan lahan/output/penduduk (D-100); zona pertanian bergeser (utara lebih subur, tropis gersang). Konsekuensi: harga pangan, migrasi, konflik air/lahan, tekanan politik. Penggerak jangka panjang yang lambat tetapi pasti. Mitigasi: penangkapan karbon, geoengineering (berisiko). Musim dingin nuklir masuk ke sistem iklim yang sama. Tier tahunan.
- **Demografi:** penuaan, penurunan kelahiran, migrasi massal; memicu beban pensiun, kekurangan atau surplus pekerja, ketegangan, perubahan kekuasaan kelompok.
- **Penipisan sumber daya:** fosil menipis → harga naik → transisi atau perebutan; air tawar jadi sumber konflik; mineral strategis penting; helium-3 dan asteroid membuka rivalitas baru.
- **Variasi teknologi:** pohon realistis tetap sampai 2100, procedural 2100–2500 (berhingga; habis pada 2500, tanpa riset baru sesudahnya, D-105), teknologi berisiko bisa berbalik.
- **Akhir permainan** **[DISEPAKATI, D-105]:** layar akhir di 2500 (boleh lanjut), game over bila negara pemain dianeksasi/runtuh, tanpa kemenangan dini; lihat bagian 4 dan [12](docs/design/12-procedural-future.md) 3.18.
- **Budaya dan identitas** bergeser lewat kontak, migrasi, media; identitas regional baru terbentuk, yang lama memudar.
- **Koloni antariksa (2200+, opsional)** **[USULAN, D-53]:** Bulan, Mars, orbit sebagai entitas/negara koloni baru dengan resep dan kebutuhan khas (oksigen, energi, transport); bisa menuntut otonomi dan punya ekonomi dan perang sendiri; jarak = sisi jaringan dengan latensi/biaya tinggi.

**Empat era** **[USULAN, D-50]:**

| Era | Tema | Perubahan aturan (data) |
|---|---|---|
| 2000–2050 Globalisasi | integrasi ekonomi, internet, kebangkitan blok baru | perdagangan terbuka, jaringan padat, AI tingkat awal |
| 2050–2150 Krisis iklim dan energi | iklim, transisi energi, perang air, otomasi | modifier iklim menguat, drone/otonom meluas, tekanan migrasi |
| 2150–2300 Pasca-nasional | persatuan/pecah negara, AI tinggi, pergeseran Arah Negara | bobot kekuasaan baru (komputasi, data), entitas supranasional, robotika penuh |
| 2300–2500 Interplanetari | koloni, sumber daya antariksa, jarak sebagai hambatan | koloni antariksa, perang orbital, helium-3, asteroid |

Era bukan sakelar kode: era adalah kumpulan modifier global dan data konten yang aktif saat kondisi dunia (bukan sekadar tahun) terpenuhi; batas tahun hanya nominal dan bisa bergeser per seed. Era "pasca-nasional" bisa tidak pernah terjadi di dunia tertentu.

**Anti-snowball** **[USULAN, D-51]:** overextension (biaya kontrol, Stabilitas turun, logistik), tingkat ekstrem Stabilitas pada kekuatan besar (separatisme, perang saudara, negara runtuh dari dalam), rotasi pemimpin dengan agenda yang bisa gagal, difusi teknologi (yang tertinggal menyusul lebih murah), batas fisik AI (chip, energi), reaksi dunia (koalisi, sanksi, perimbangan). Semua adalah konsekuensi block yang ada, bukan aturan penghukum pemenang; bila snowball tetap terjadi di prototipe, tambahkan data/block generik, bukan skrip.

**Kronik otomatis (buku sejarah)** **[USULAN, D-52]:** entri bertanggal ("2087: Serikat Pasifik terbentuk…") dari event berpemicu angka, pergantian pemimpin dan agenda yang tercapai/gagal, lahir/runtuhnya negara, perang dan perjanjian, terobosan, bencana, kebijakan penting. Teks dari template + fakta (aktor, tempat, sebab utama), tiap entri merujuk jejak sebab. Fungsinya warna naratif tanpa skrip, bukti emergent, alat debug, dan daya tarik utama.

**Tujuan per era** **[USULAN]:** karena sedikit pemain memainkan 500 tahun penuh, tiap era punya tujuan (bertahan dari krisis iklim, pimpin transisi energi, jaga Stabilitas dan Arah Negara di era AI, mulai koloni), berupa kondisi angka yang dinilai di akhir era; memberi titik berhenti alami. **Ritme 500 tahun** **[DISEPAKATI, D-73]:** agenda pemimpin (jangka menengah), tujuan per era (jangka panjang), dan kronik otomatis sebagai "skor warisan" menggantikan siklus pemilu.

Aturan desain: bila ingin menambah unsur masa depan baru, tentukan sel mana di tabel pemetaan block yang terlibat; kalau tidak ada, unsur itu bukan komposisi block dan perlu dirancang ulang. Alur umum (bukan prediksi pasti): globalisasi → tekanan iklim/energi/otomasi → pergeseran identitas dan bentuk negara → ekspansi ke antariksa; tiap dunia bisa melenceng.

Prototipe: masuk — event berpemicu angka dengan beberapa template, rotasi pemimpin dengan sifat dan agenda sederhana, satu rantai iklim kecil, demografi minimal, kronik teks sederhana, seed. Ditunda: separatisme dan negara baru, nama dan bendera procedural, persatuan lanjut, variasi teknologi 2100–2500, koloni, era dan tujuan per era, budaya penuh, tuning anti-snowball, pemimpin procedural lengkap.

Detail: [12-procedural-future](docs/design/12-procedural-future.md)

---

## 14. Rencana prototipe

Tujuan: membuktikan tesis inti — dengan sedikit block + perhitungan generik + data, fenomena besar (resesi, runtuhnya stabilitas, perang, perubahan kebijakan, pergantian adidaya) muncul tanpa ditulis tangan, dan dunia 500 tahun tidak meledak atau membeku. Jika gagal, desain block direvisi sebelum maju. **[DISEPAKATI sebagai pendekatan]**

**Ruang lingkup: prototipe KECIL [DISEPAKATI, D-94]** ("prototype kecil aja disetujui"). Daftar MASUK/DITUNDA dipilih agen dan masih boleh disesuaikan pengguna.

**Bentuk:**
- Program konsol C# murni, headless, tanpa Unity, grafik, atau peta. **[DISEPAKATI]**
- tiga negara fiktif (D-112) berkarakter berbeda, tanpa peta, masing-masing dengan himpunan kecil provinsi abstrak dan ketetanggaan (tanpa geometri) agar pendudukan dapat diuji (D-103). **[DISEPAKATI]**
- Sedikit stok, resep, kebutuhan, aktor; daftar persisnya belum ditentukan.
- Berjalan 500 tahun sekali jalan, bisa diulang dengan seed berbeda dan dibandingkan. **[USULAN]** untuk detail seed.
- Inti simulasi terpisah dari keluaran agar nanti dipindah ke Unity tanpa ditulis ulang. **[DISEPAKATI]**
- Standar koding ([CODING_STANDARDS.md](CODING_STANDARDS.md), D-93) berlaku; koding dimulai 2026-12-06 (D-111).

**Yang masuk (bentuk minimal):** 8 building block; stok kecil (populasi, pangan, energi, mineral, uang/utang, kapasitas produksi, stok militer, pengetahuan, CO₂); resep (pertanian, manufaktur, energi, ekstraksi, riset sederhana, upkeep militer, pertempuran); beberapa kategori dagang dengan perdagangan otomatis dan cadangan sederhana; empat kelompok sosial → Stabilitas, Arah Negara sebagai bobot kekuasaan; rotasi pemimpin dengan sifat (murah); beberapa tuas kebijakan (pajak, tingkat anggaran, satu-dua kebijakan sosial); utang lewat satu indikator kepercayaan pemberi pinjaman; perang sederhana di front dengan stok amunisi/bahan bakar; satu-dua event global (mis. pandemi, krisis keuangan); satu mesin keputusan NPC; harga dari penawaran-permintaan; tick bertingkat sederhana, deterministik, berseed; iklim minimal CO₂ → suhu → panen; peringkat kekuatan sebagai METRIK KELUARAN (melihat adidaya berganti).

**Yang ditunda:** varian riset, organisasi internasional, espionase, rantai teknologi AI, modifier etnis/agama; data dunia nyata 2000; peta dan geometri provinsi, Unity, rendering, UI; pemain manusia, penasihat, otomasi, diplomasi mendalam; banyak teknologi dan pohon procedural penuh; event kaya, negara baru dari separatisme, kronik panjang; audio, art, judul. Save/load boleh sederhana tetapi struktur state harus memungkinkannya. **[USULAN]**

**Keluaran:** (1) log kejadian bermakna per tahun dengan penyebab utama; (2) CSV/grafik seri waktu 500 tahun (populasi, output, harga, inflasi, utang, kepuasan, stabilitas, kekuatan militer, CO₂, suhu, peringkat kekuatan); (3) teks kronik sederhana (termasuk pergantian adidaya); (4) jejak sebab untuk kejadian besar (menguji kelayakan tooltip "mengapa"); (5) ringkasan antar-seed.

**Kriteria sukses (kualitatif):** resesi dan siklus bisnis tanpa skrip; runtuhnya Stabilitas (dan tingkat ekstrem yang sangat langka) dari dinamika kekuasaan, tanpa pemilu atau revolusi; perang dari keputusan aktor; perubahan kebijakan dari mesin keputusan; dunia tidak meledak dan tidak membeku; tidak ada pemenang abadi (adidaya berganti di peringkat); tidak ada strategi dominan (bila semua negara AI berakhir di strategi sama setelah 500 tahun, penyeimbangan diperbaiki, D-65); hasil bervariasi antar seed dengan pola kualitatif serupa; setiap kejadian besar bisa ditelusuri; menambah konten cukup lewat data; seed sama = hasil sama.

**Tanda gagal:** output meledak atau runtuh serentak di semua seed; satu negara selalu menang atau tak ada yang berubah berabad-abad; semua negara AI konvergen ke strategi yang sama (strategi dominan); kepuasan permanen tinggi atau rendah (ekspektasi tak bekerja); kejadian besar hanya terjadi lewat aturan khusus; kejadian tak bisa dijelaskan; perlu banyak pengecualian tulisan tangan; performa mustahil bahkan untuk tiga negara; hasil tidak deterministik.

**Alur kerja:** (standar koding sudah ada; tunggu permintaan koding dari pengguna dan tentukan runtime) → tentukan daftar awal stok, resep, kebutuhan (kecil dulu) → bangun inti block satu per satu → tambah aktor, kekuasaan, perdagangan, perang di front → tambah iklim, event global, peringkat → jalankan banyak seed, bandingkan, catat temuan di log keputusan → putuskan bersama pengguna: lanjut ke kalibrasi atau revisi fondasi.

**Arah arsitektur yang disepakati:** simulasi terpisah dari presentasi (UI/rendering hanya membaca state); deterministik dengan seed dan save/load penuh sejak awal (status USULAN di log, D-14); data-driven (JSON/ScriptableObject nanti, D-55 USULAN), konten tidak di-hardcode.

Detail: [13-prototype-plan](docs/design/13-prototype-plan.md)

---

## 15. Menu dan UI (D-95 DISEPAKATI; butir individual USULAN)

UI untuk fase Unity di ANDROID, touch-first sejak awal (D-107 DISEPAKATI); prototipe konsol tanpa UI (D-94). Tuas diturunkan dari keputusan yang ada. Struktur DISEPAKATI pengguna 2026-12-06 ("oke"): bilah utama 5 tombol, Intelijen di dalam Dunia, satu tombol Terapkan per layar dengan pratinjau total biaya modal politik. Butir individual yang bertanda USULAN tetap USULAN. UI provinsi (D-102) DISEPAKATI tetapi hanya untuk dilihat: tidak ada kontrol manajemen per provinsi (D-104); Militer > Front & Perang punya Prioritas front (serang/bertahan) dan satu Kebijakan pendudukan (lunak/keras), tab Damai punya tombol bawaan "Minta provinsi yang diduduki" dengan pencentangan provinsi opsional. Total kontrol 192 (dulu 154 sebelum D-106; tetap 190 setelah D-107: pintasan keyboard dihapus −1, tombol "Lainnya" +1; +1 Kualitas produksi, D-117; +1 Standar mutu nasional, D-118).

```
Menu Utama: Game Baru · Muat · Pengaturan (Permainan, Tampilan & Audio) · Bantuan · Keluar
Dalam permainan: HUD esensial (tanggal, pause/kecepatan, lompat, indikator kunci, notifikasi, [Lainnya]) · laci "Lainnya" (Penasihat, Statistik, Log, Cari negara, pemimpin, Menu Jeda)
 Bilah utama BAWAH (5): 1 Negara  2 Ekonomi  3 Militer  4 Riset  5 Dunia
 Laci Lainnya > Penasihat & Otomasi (panel; bukan tombol bilah utama)
Pop-up: event 2-3 pilihan, krisis utang, riset selesai, event global
Layar akhir: akhir 2500 (boleh lanjut) · game over (negara pemain dianeksasi/runtuh)
```

- Negara (5 tab): Ikhtisar kartu semua bidang; Kelompok & Stabilitas; Kesejahteraan & Kerja (layanan sosial, upah minimum/hukum buruh, kebijakan imigrasi tiga tingkat D-127); Kebijakan & Teknologi; Arah Negara & Pemimpin (dulu Ikhtisar + Masyarakat + Pemerintahan).
- Ekonomi (4 tab): Anggaran & Pajak; Subsidi & Stimulus; Utang & Cadangan (utang hanya indikator); Dagang (tarif, perjanjian, sanksi, larangan ekspor, panel ketergantungan) (dulu Ekonomi + Perdagangan).
- Militer (4 tab): rekrutmen, prioritas produksi dan stok, front dan perang, damai (tidak berubah).
- Riset (2 tab): Riset (anggaran, fokus, pilihan arah rancangan) dan Program AI (pendanaan, kapasitas) (dulu Riset + Program AI).
- Dunia (5 tab): Diplomasi (skor hubungan, aksi); Organisasi Internasional; Intelijen (operasi siap pakai); Event & Iklim; Peringkat & Kronik (dulu Diplomasi + Intelijen + Dunia).
- Penasihat & Otomasi: panel dari tombol di HUD; tiap layar domain tetap punya satu toggle "Serahkan ke penasihat".
- Total: 5 layar, 20 tab, satu "Terapkan" per layar (dulu 12 menu, 26 tab).

**Aturan sentuh** (Android + touch-first **[DISEPAKATI, D-107]**; rincian **[USULAN, D-108]**): landscape; 5 tombol utama di bilah bawah, panel layar penuh atau setengah layar; tekan-lama = tooltip "kenapa" (tak ada hover); target sentuh besar; peta digeser satu jari, zoom dua jari; tabel padat jadi kartu/daftar gulir; TANPA pintasan keyboard (D-107; diganti tombol cepat dan gestur; tab Pengaturan > Kontrol dihapus, Pengaturan kini 2 tab); HUD ponsel hanya menampilkan yang esensial, sisanya di laci "Lainnya".

**Fitur UI tambahan [DISEPAKATI ADA, D-106; penempatan USULAN]:** hanya UI/kenyamanan, tanpa mekanik simulasi baru; bilah utama tetap 5 tombol.
- Mengekspos mekanik yang sudah ada: peringatan separatisme/perang saudara/keruntuhan (daftar provinsi berisiko di Negara > Kelompok & Stabilitas + mode peta); perang proksi (Dunia > Diplomasi dan kartu negara); seksi Koloni Antariksa (Negara > Ikhtisar, hanya setelah teknologi terbuka); layar akhir 2500 dan layar game over (D-105).
- Fitur genre standar: mode peta (politik, hubungan, ekonomi, stabilitas, front perang, iklim, etnis/agama, pendudukan, risiko separatisme); panel statistik dan grafik; perbandingan negara berdampingan; log kejadian; ensiklopedia/glosarium dan tutorial (sederhana dulu); autosave dan beberapa slot save; pengaturan notifikasi dan jeda otomatis; pencarian negara (pintasan keyboard dihapus, D-107).
- Tingkat kesulitan tetap pertanyaan terbuka (bagian 17).

**Arah seni [DISEPAKATI, D-160, D-120, D-121]:** UI ala game strategi PC, jendela bertumpuk berbahan baja dan perunggu, satu gaya sepanjang permainan (D-160, menggantikan UI per era D-119); peta hidup (kota tumbuh dan menyala, hutan bergoyang dan bermusim, landmark nyata lalu procedural yang bisa rusak, siang-malam, asap/api front) dengan batching/LOD untuk Android; peta = geografi bumi nyata 2.5D dari Blender, SVG hanya HUD, satu arah visual tetap sepanjang 500 tahun, dua wajah menurut zoom: medan 3D realistis yang sedikit dilukis di zoom dekat dan atlas hijau (D-129) di zoom jauh (D-154) dengan isi (kota menjalar, arsitektur, hutan, infrastruktur, kerusakan perang) mengikuti state simulasi, bukan kalender (D-125, D-128, D-130); landmark masa depan procedural, pemain pilih 1 dari 3 saat selesai (D-131); penasihat berkepribadian, halaman kronik sinematik, warna negara konsisten, musik ambient per era (detail audio USULAN). Tanpa kontrol baru. Rinci: [ui/01-menus](docs/ui/01-menus.md) bagian 10.

Detail: [ui/01-menus](docs/ui/01-menus.md) · tombol dan kontrol: [ui/02-tombol](docs/ui/02-tombol.md) · gaya dan panduan pengerjaan: [ui/03-gaya-ui](docs/ui/03-gaya-ui.md)

---

## 16. Roadmap

Tanpa estimasi waktu atau angka. Fase hanya maju setelah kriteria keluar terpenuhi dan pengguna setuju. Urutan fase besar **[USULAN]** kecuali prototipe-sebelum-Unity yang **[DISEPAKATI]**.

| Fase | Isi | Kriteria keluar |
|---|---|---|
| 0 — Dokumentasi (sekarang) | README, AGENTS, CLAUDE, dokumen 00–14, glossary | Pengguna membaca dan menyetujui arah; pertanyaan penghalang prototipe (daftar awal stok/resep) terjawab atau punya asumsi kerja jelas; standar koding sudah ada (D-93) |
| 1 — Prototipe konsol (kecil, D-94) | Program C# headless kecil, tiga negara fiktif (D-112) (provinsi abstrak kecil, D-103), log, CSV/grafik termasuk peringkat kekuatan, kronik sederhana, jejak sebab; SEDANG BERJALAN sejak 2026-12-06 (D-111); lalu uji visual Unity/Android (HUD SVG D-116, wilayah contoh peta 2.5D Blender D-125) | Kriteria sukses prototipe tercapai; jika gagal, revisi fondasi dan ulangi |
| 2 — Kalibrasi data 2000 (subset) | Subset negara nyata (lisensi dan atribusi tercatat), sim tanpa pemain 2000→2025, perbandingan data nyata | Tren besar searah kenyataan secara kualitatif; penyimpangan dikoreksi lewat data/modifier, bukan aturan khusus; keputusan pemimpin fiktif sudah dijawab (detail peta: negara dengan provinsi, D-96; granularitas menengah D-104) |
| 3 — Peta Unity 2000 | Proyek Unity untuk ANDROID (D-107), peta negara dan provinsi (Natural Earth admin-0/admin-1 → tekstur ID negara dan provinsi → shader), peta dunia 2.5D geografi nyata dari Blender dengan medan DEM (D-125), batas 2000, navigasi, pilih negara, data dasar | Semua negara dengan batas 2000 benar; inti sim jalan dari Unity tanpa berubah dan tetap bisa headless; UI hanya membaca state; build Android jalan di perangkat nyata, navigasi sentuh peta |
| 4 — Sistem inti | Waktu dengan pause, ekonomi, masyarakat, politik/hukum, aktor NPC, tampilan penelusuran sebab | Kampanye pendek dimainkan beberapa dekade tanpa macet; pemain bisa menjelaskan sebab-akibat lewat UI; save/load bekerja |
| 5 — Sistem mendalam | Perang menengah dengan logistik dan nuklir, riset dan tech tree 2000–2100, dampak AI, diplomasi dan espionase (setelah dibahas), penasihat dan otomasi | Perang dan teknologi memunculkan rantai sebab-akibat dengan sistem lain; tidak ada negara kabur akibat AI |
| 6 — Masa depan procedural dan kronik | Generator masa depan berseed, kronik otomatis, tujuan per era, koloni opsional | Beberapa seed menghasilkan sejarah jelas berbeda tetapi masuk akal; abad akhir tetap menarik; kronik layak dibaca |
| 7 — UI, polish, audio | UI penuh touch-first (kartu gulir, tooltip tekan-lama, laci Lainnya), uji perangkat Android (panas, baterai, memori), penyeimbangan akhir headless, audio dan art (termasuk poles peta 2.5D, D-125), judul | Pemain baru paham tanpa pendamping; kampanye penuh stabil; keputusan judul, audio, art sudah ada |

Lintas fase: setiap fase boleh kembali ke fase sebelumnya bila fondasi keliru; setiap keputusan baru dicatat di log keputusan; standar koding sudah didefinisikan (D-93) dan koding dimulai 2026-12-06 (D-111); tes headless 500 tahun menjadi alat regresi di semua fase setelah fase 1.

Detail: [14-roadmap](docs/design/14-roadmap.md)

---

## 17. Pertanyaan terbuka

Gabungan dari log keputusan dan tiap dokumen, tanpa duplikat. Jawaban pengguna harus dicatat di [01-decisions](docs/design/01-decisions.md).

**A. Sudah ditanyakan ke pengguna, belum dijawab (menghalangi banyak hal)**

1. (Terjawab 2026-12-06, D-104 DISEPAKATI: granularitas provinsi menengah, unit admin-1 kecil digabung; batas bawah/atas per negara ditetapkan kemudian.)
2. Pemimpin fiktif: setuju? Bagaimana dengan tokoh sejarah (bukan 2000) di teks flavour?
3. Kontrol unit perang manual, otomatis, atau keduanya? (abstraksi menengah sudah D-32)
4. Ekonomi sektor-level (bukan per barang): setuju?
5. Risiko AI: realistis saja atau boleh fiksi ilmiah di akhir game; dijadikan toggle (mati/realistis/fiksi ilmiah)?

**B. Belum pernah dibahas**

6. Kedalaman AI negara NPC: perencanaan satu langkah vs multi-langkah, memori jangka panjang, kemampuan berbohong/menipu, tampilan "kepribadian", cara mencegah NPC terlalu rasional.
7. UI/UX (sekitar 70% genre ini; tooltip harus menelusuri sebab) dan bentuk antarmuka penjelasan keputusan. Struktur menu dan fitur UI tambahan sudah DISEPAKATI (D-95, D-106; kondisi akhir permainan: D-105, terjawab 2026-12-06). Yang MASIH TERBUKA: **tingkat kesulitan** (ditambahkan atau tidak; usulan: kesulitan datang dari pilihan negara awal), isi tutorial/ensiklopedia, jenis kejadian untuk jeda otomatis, dan aksesibilitas.
8. Audio dan art; judul game.
9. Multiplayer (asumsi single-player).
10. Detail runtime prototipe: versi .NET, struktur solusi, format data (JSON dsb.), alat plotting, skema validasi data.
11. Metode penyeimbangan (headless + statistik sudah arah; detailnya belum), termasuk cara mengukur "meledak" dan "membeku" tanpa angka dini, dan agar perang tidak terlalu sering atau jarang.
12. Daftar pasti stok, resep, dan kebutuhan untuk prototipe; apakah perlu "pemain tiruan".

**C. Waktu dan kampanye**

13. Apakah mingguan final atau dua tier cukup? Batas pasti tier mana menjalankan sistem apa; bagaimana tick bertingkat tetap deterministik; perlu tier tambahan untuk era AI/antariksa?
14. Berapa lama kampanye ideal dan seberapa agresif lompat waktu; definisi default "kejadian penting" dan seberapa dapat disesuaikan; penanganan perang besar saat lompat.
15. Determinisme lintas platform dan versi; format dan kompatibilitas save antarversi data.
16. Apakah era diaktifkan oleh tahun atau kondisi dunia (diusulkan kondisi); bagaimana tujuan per era dinilai dan diberi penghargaan.

**D. Data dunia dan peta**

17. Wilayah berstatus ambigu pada 2000 (sengketa, protektorat, dependensi): entitas sendiri atau bagian negara induk? Perlu aturan khusus entitas non-negara sejak 2000?
18. Sumber data mana yang lisensinya jelas boleh komersial (audit sebelum fase data); cara menyusun dan seberapa besar ketidakpastian yang bisa diterima untuk data negara yang tidak tersedia; kedalaman data teknologi awal per negara.
19. Apakah ada skenario awal lain selain 2000 di masa depan?
20. Seberapa banyak perubahan peta yang dapat dirender (perbatasan dinamis).

**E. Ekonomi**

21. Berapa sektor cukup dan apakah teknologi digital dipisah dari jasa; modal dibedakan per jenis atau satu stok; perusahaan swasta aktor sendiri atau agregat per sektor per wilayah.
22. Ekonomi informal/gelap; mata uang (satu per negara vs bersama/cadangan global); pasar saham sebagai stok sendiri di bawah kap atau cukup indikator kepercayaan (tampilan utang sudah diputuskan sebagai satu indikator, D-68); seberapa geologis deplesi dan ladang baru.

**F. Masyarakat dan politik**

23. Daftar kebutuhan final; harapan terhadap sejarah sendiri, tetangga, atau keduanya; Stabilitas per wilayah atau per negara; pandemi alami vs buatan; ukuran subkelompok umur; menghindari stigma kelompok nyata di UI dan teks flavour.
24. Cara menghitung dan menampilkan modal politik agar tidak jadi angka magis dan bagaimana ia bekerja pada Arah Negara otoriter; lama masa transisi kebijakan; apakah hukum internasional aktor/struktur sendiri atau hanya modifier; desain templat opsi kebijakan dari teknologi; daftar sifat dan jenis agenda pemimpin; kecepatan pergeseran Arah Negara dan cara menampilkannya; menghindari rasa tidak adil saat "mengapa kebijakan saya gagal".
25. Perlu tidaknya mekanisme eksplisit "kapasitas negara/korupsi" sebagai stok + modifier **[USULAN]**.

**G. Perang**

26. Berapa jenis unit cukup; seberapa besar acak dalam hasil tempur; seberapa terlihat mobilisasi dan intelijen bagi pihak lain; peran PBB/Dewan Keamanan di era pasca-nasional; koloni = entitas negara dengan aturan suplai sama?; cara menampilkan "mengapa" perang tanpa membanjiri UI.

**H. Riset dan AI**

27. Ukuran final pohon (150–250) dan kedalaman variasi procedural; seberapa besar bagian dunia boleh tidak pernah menemukan suatu teknologi; satu teknologi satu paket atau bertingkat; teknologi bisa hilang saat negara runtuh; kalibrasi tingkat teknologi 2000→2025; etika/kontroversi dari data statis atau sepenuhnya dari efek kebutuhan; sumber dan lisensi data riset serta semikonduktor 2000.
28. Level AI global atau per negara (usulan per negara dengan difusi); seberapa cepat diminishing returns; apakah "hak AI / warga robot" jadi opsi kebijakan; cara penasihat pintar tanpa membuat game main sendiri; perlukah aktor korporasi AI terpisah; seberapa besar insiden eskalasi dibolehkan sebelum terasa tidak adil.

**I. Aktor dan mesin keputusan**

29. Cara memperkirakan efek aksi dengan murah tanpa menduplikasi simulasi; berapa kandidat aksi per aktor dan cara memilih subset; mekanisme variasi acak yang tetap deterministik; seberapa banyak otomasi boleh diserahkan pemain tanpa menurunkan keterlibatan.

**J. Masa depan procedural**

30. Seberapa banyak template event naratif dan siapa yang menulisnya; bahasa kronik; generator nama/bendera agar tidak menyerupai bendera nyata dan tetap netral; apakah snowball benar-benar tercegah oleh block yang ada (dibuktikan di prototipe).

**K. Block fondasi**

31. Cara menyatakan "kurva respons" generik (efek bertahap, jenuh) tanpa angka di dokumen desain; seberapa jauh block 8 menyediakan template event naratif.

**L. Platform**

32. Terjawab: D-110 (kelas menengah). Spesifikasi minimum perangkat Android yang didukung (versi Android terendah, RAM, kelas GPU/chip); menentukan batas kecepatan, downsample riwayat, dan ukuran tekstur (muncul dari D-107). Platform itu sendiri sudah dijawab: Android saja (D-107, terjawab 2026-12-06).

---

## 18. Peta dokumen

Untuk agen AI: baca [AGENTS.md](AGENTS.md) lebih dulu. Intinya — jangan mulai bekerja sebelum membaca README, [00-vision](docs/design/00-vision.md), [01-decisions](docs/design/01-decisions.md), dan [02-building-blocks](docs/design/02-building-blocks.md); jangan mengubah **[DISEPAKATI]**; jangan menaikkan **[USULAN]** menjadi **[DISEPAKATI]** tanpa pernyataan eksplisit pengguna; jangan menulis angka/rumus penyetelan, aturan "jika X maka Y" untuk perilaku yang seharusnya emergent, atau judul game; jangan menyalin dari game lain; jangan menulis kode sampai pengguna secara eksplisit memintanya (standar koding sudah ada di [CODING_STANDARDS.md](CODING_STANDARDS.md)); perbarui log keputusan dan dokumen terdampak setiap kali pengguna memutuskan sesuatu.

| Dokumen | Isi singkat |
|---|---|
| [AGENTS.md](AGENTS.md) | Aturan kerja agen AI: urutan baca, prinsip inti, perlakuan keputusan |
| [00-vision](docs/design/00-vision.md) | Visi, fantasi pemain, pilar, setting, scope, yang BUKAN game ini |
| [01-decisions](docs/design/01-decisions.md) | Log keputusan (DISEPAKATI/USULAN) dan pertanyaan terbuka |
| [02-building-blocks](docs/design/02-building-blocks.md) | 8 building block, inti emergent |
| [03-time](docs/design/03-time.md) | Waktu, tick bertingkat, determinisme, save/load |
| [04-world-data-2000](docs/design/04-world-data-2000.md) | Data dunia 2000, sumber, lisensi, koreksi perbatasan |
| [05-economy-resources](docs/design/05-economy-resources.md) | Sumber daya, sektor, perdagangan, keuangan negara |
| [06-population-society](docs/design/06-population-society.md) | Demografi, kelompok sosial, kebutuhan, kepuasan |
| [07-politics-law](docs/design/07-politics-law.md) | Kekuasaan, Arah Negara, Stabilitas, rotasi pemimpin, kebijakan |
| [08-war](docs/design/08-war.md) | Logistik, pertempuran, nuklir, pendudukan, damai |
| [09-research-tech](docs/design/09-research-tech.md) | Riset dan tech tree |
| [09a-katalog-teknologi](docs/catalog/09a-katalog-teknologi.md) | Katalog teknologi per cabang (cabang 1–9) dan keluarga procedural (D-134) |
| [09b-katalog-teknologi](docs/catalog/09b-katalog-teknologi.md) | Katalog teknologi (cabang 10–18) dan keluarga procedural, termasuk rumpun eksotis 2300+ (D-134) |
| [10-ai-technology](docs/design/10-ai-technology.md) | AI sebagai teknologi dalam dunia game |
| [11-actors-decisions](docs/design/11-actors-decisions.md) | Aktor dan mesin keputusan |
| [12-procedural-future](docs/design/12-procedural-future.md) | Event, negara baru, iklim, era, kronik |
| [13-prototype-plan](docs/design/13-prototype-plan.md) | Prototipe skala kecil |
| [14-roadmap](docs/design/14-roadmap.md) | Fase 0 sampai 7 |
| [ui/01-menus](docs/ui/01-menus.md) | Menu dan submenu UI: apa yang dilihat dan diatur pemain (D-95 DISEPAKATI) |
| [ui/02-tombol](docs/ui/02-tombol.md) | Inventaris tombol, pilihan tingkat, pilihan, dan toggle per menu, HUD, peta, pop-up (D-95 DISEPAKATI; butir individual USULAN) |
| [ui/03-gaya-ui](docs/ui/03-gaya-ui.md) | Gaya UI Baja & perunggu: warna, huruf, gambar, jendela, isi 18 tab, dan pembagian kerja (D-160 DISEPAKATI) |
| [glossary](docs/design/glossary.md) | Istilah penting Indonesia/Inggris |

Struktur folder: `README.md` (file ini), `AGENTS.md`, `CLAUDE.md` (hanya mengimpor AGENTS.md), dan `docs/`. `CODING_STANDARDS.md` (standar koding, D-93). Belum ada folder kode; ia dibuat setelah pengguna meminta mulai koding.
