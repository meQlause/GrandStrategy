# 00 — Visi

Tujuan: menjelaskan mengapa game ini ada, pengalaman apa yang dituju, dan batasannya.
Status: Draft konsep — belum ada kalkulasi
Terkait: [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Procedural future](12-procedural-future.md) · [Roadmap](14-roadmap.md) · [README](../../README.md)

## Visi satu paragraf

Game grand strategy geopolitik tempat pemain memimpin satu negara dari dunia nyata tahun 2000 menuju tahun 2500, di dunia yang hidup dengan sendirinya. Dunia menyimpang dari sejarah asli sejak hari pertama; tiap permainan menghasilkan masa depan berbeda. Yang membuatnya istimewa: bukan skrip event, melainkan simulasi emergent — krisis, perang, keruntuhan negara, dan kebijakan baru muncul dari interaksi sistem sederhana yang bisa dipahami. **[DISEPAKATI]**

## Fantasi pemain

- Saya adalah bangsa itu sendiri, bukan seorang presiden: saya memegang beberapa tuas besar dan membentuk nasibnya selama lima abad.
- Dunia bergerak tanpa menunggu saya: negara lain punya kepentingan, kelompok sosial punya kebutuhan, pemimpin datang dan pergi dengan agendanya sendiri.
- Keputusan saya punya konsekuensi jauh: kebijakan hari ini terasa 20 tahun lagi; emisi hari ini mengubah pertanian satu abad kemudian.
- Saya bisa bertanya "mengapa ini terjadi?" dan mendapat jawaban berupa rantai sebab-akibat nyata.
- Di akhir, saya punya sejarah alternatif yang bisa dibaca: kronik dunia yang hanya terjadi di permainan saya.

## Pilar desain

1. **Dunia hidup yang emergent.** **[DISEPAKATI]** Sedikit building block fondasi + perhitungan generik; fenomena besar muncul dari situ. Konten adalah data. Detail di [02-building-blocks](02-building-blocks.md).
2. **Dunia nyata 2000, masa depan unik tiap main.** **[DISEPAKATI]** Titik awal nyata (negara, perbatasan, populasi, ekonomi, aliansi); procedural generation dipakai untuk masa depan, bukan untuk peta. Dunia berbeda dari sejarah asli sejak hari pertama.
3. **500 tahun tetap menarik.** **[DISEPAKATI sebagai tujuan]** Era-era mengubah aturan main, negara besar bisa runtuh dari dalam (anti-snowball), ada sumber ketegangan baru (iklim, teknologi, demografi), dan tujuan per era agar tidak monoton. Adidaya berganti secara emergent (peringkat kekuatan dan era dominasi di kronik, D-85). Detail di [12-procedural-future](12-procedural-future.md).
4. **Sebab-akibat yang bisa dipahami pemain.** **[USULAN]** Hasil emergent hanya bernilai jika pemain mengerti. Tooltip menelusuri penyebab kalkulasi; UI adalah bagian inti, bukan tempelan.
5. **Data lebih dari kode.** **[DISEPAKATI]** Menambah teknologi tahun 2300 = menambah data. Ini juga yang membuat masa depan procedural layak.
6. **Dibuktikan kecil dulu.** **[DISEPAKATI]** Fondasi emergent diuji di prototipe konsol sebelum peta dan Unity. Lihat [13-prototype-plan](13-prototype-plan.md).
7. **Deterministik dan bisa diuji.** **[USULAN]** Seed yang sama menghasilkan dunia yang sama; simulasi 500 tahun bisa dijalankan headless sebagai alat penyeimbang utama.
8. **Tanpa strategi dominan.** **[DISEPAKATI, D-65]** Setiap pilihan punya penangkal. Jika satu kombinasi selalu menang, semua pemain dan AI akan menuju ke sana dan desain gagal. Prototipe menguji ini: jika setelah 500 tahun semua negara AI berakhir di strategi yang sama, penyeimbangan harus diperbaiki ([13-prototype-plan](13-prototype-plan.md); contoh kerja di [08-war](08-war.md) dan [10-ai-technology](10-ai-technology.md)).

9. **Simulasi dalam, kontrol sederhana.** **[DISEPAKATI, D-66]** Kalkulasi (kepuasan kelompok, kekuasaan, harga, utang) tetap dalam di bawah kap; pemain memegang sedikit tuas besar dan melihat hasilnya, dengan tooltip yang menjelaskan "mengapa". Pemain adalah bangsa, bukan presiden: tidak ada parlemen, pemilu, partai, atau protes untuk dikelola; pemimpin berganti otomatis dengan sifat dan agenda sendiri (D-69).

## Setting dan rentang waktu

- Mulai: tahun 2000, dunia nyata. **[DISEPAKATI]** Detail data di [04-world-data-2000](04-world-data-2000.md).
- Selesai: tahun 2500. **[DISEPAKATI]** Mencapai 2500 menampilkan layar akhir (kronik, skor warisan, posisi dalam peringkat kekuatan); pemain boleh terus bermain setelahnya, tetapi pohon teknologi sudah habis (tidak ada riset baru). **[DISEPAKATI, D-105]**
- Kalah: bila negara pemain dianeksasi atau runtuh, permainan berakhir (game over); tidak ada perpindahan ke negara pengganti. **[DISEPAKATI, D-105]**
- Tidak ada kemenangan dini (tidak ada "satukan dunia" atau kondisi menang lain); hasil permainan hanya dinilai lewat skor warisan dan kronik. **[DISEPAKATI, D-105]**
- Genre: grand strategy geopolitik, real-time dengan pause. Pemain memimpin satu negara. **[DISEPAKATI]**
- Platform: ANDROID SAJA, UI touch-first sejak awal (landscape, bilah bawah, tekan-lama untuk tooltip). **[DISEPAKATI, D-107]** Prototipe konsol tetap dijalankan di PC untuk membuktikan simulasi (D-94); rincian sentuh D-108 dan batasan teknis D-109 **[USULAN]**.
- Era sebagai kerangka pacing: globalisasi → krisis iklim & energi → pasca-nasional → antarplanet (2000–2050, 2050–2150, 2150–2300, 2300–2500). **[USULAN]** Masing-masing mengubah aturan main.
- Negara nyata, tokoh fiktif. **[USULAN]** (lihat [01-decisions](01-decisions.md)).

## Scope

Termasuk (arah): ekonomi dan sumber daya, demografi dan masyarakat, politik dan hukum, perang (abstraksi menengah), riset dan teknologi termasuk AI sebagai teknologi dalam dunia, aktor NPC dengan satu mesin keputusan, masa depan procedural (event, negara baru, iklim, kronik), UI berat-tabel dengan penelusuran sebab.

Platform (D-107): hanya Android; PC/iOS di luar scope.

Belum dibahas / di luar scope sementara: multiplayer (asumsi single-player), audio/art, judul game. Diplomasi dan espionase sengaja sederhana (D-73). Lihat daftar di [01-decisions](01-decisions.md).

Scope dijaga dengan prinsip: tidak ada sistem yang boleh ditambahkan jika tidak bisa dipetakan ke building block. Lihat bagian "Bagaimana dibangun dari building block" di tiap dokumen sistem.

## Pengalaman yang dituju

- Bermain beberapa jam saja sudah memberi alur cerita menarik; kampanye penuh sangat panjang (puluhan jam) dan itu wajar untuk genre ini. Karena itu ada fitur lompat waktu saat damai dan tujuan per era. **[USULAN]**
- Momen "ah, jadi karena itu!" ketika melihat rantai penyebab: konflik di satu kawasan → harga minyak naik → inflasi → Pekerja kecewa dan Stabilitas turun → produktivitas dan penerimaan pajak merosot → agenda pemimpin tertunda dan anggaran militer terpaksa dipangkas → tetangga melihat peluang.
- Dunia yang tidak meledak dan tidak membeku: ada pasang-surut, resesi, perang, reformasi, tetapi tidak satu pemenang abadi.
- Ritme dan warisan: agenda pemimpin, tujuan per era, dan peringkat kekuatan nasional (siapa adidaya per dekade; "Era adidaya Negara X, 2000–2060" di kronik) memberi rasa kemajuan dan sejarah; tahun di puncak masuk skor warisan (D-73, D-85). **[DISEPAKATI, D-85]**
- Rasa mengelola, bukan mengontrol: pemain bisa menyerahkan anggaran, perdagangan, atau perang ke otomatisasi (di akhir permainan seluruh urusan dalam negeri bisa diserahkan ke penasihat AI), dan penasihat memberi saran. Penasihat makin pintar seiring teknologi AI negara pemain. **[USULAN]**
- Rasa visual: atlas dan kronik yang hidup. UI berevolusi per era teknologi (dari atlas cetak ke kaca digital ke hologram) dan peta hidup menampilkan kota, hutan, dan landmark yang berubah mengikuti simulasi (D-119 sampai D-121); kualitas peta setara grand strategy modern: medan 3D realistis yang sedikit dilukis di zoom dekat, ikhtisar atlas hijau di zoom jauh, satu arah sepanjang 500 tahun (D-154, melengkapi D-128/D-129). **[DISEPAKATI]**
## Yang BUKAN game ini

- Bukan game perang taktis. Perang penting tetapi abstraksinya menengah, bukan simulasi divisi dan garis depan per kilometer. **[USULAN]** (abstraksi menengah belum dikonfirmasi)
- Bukan rekreasi game yang sudah ada. Inspirasi genre boleh; menyalin sistem, nama, atau struktur dilarang. **[DISEPAKATI]**
- Bukan simulasi sejarah yang setia. Hanya titik awal tahun 2000 yang nyata; setelah hari pertama dunia menyimpang. **[DISEPAKATI]**
- Bukan kumpulan event berskrip. Event dipicu angka; skrip hanya sebagai template rasa cerita.
- Bukan prediksi masa depan. Level AI, waktu teknologi, dan skenario iklim adalah tebakan desain, bukan klaim ilmiah.
- Bukan game multiplayer (asumsi, belum dibahas).
- Bukan lanjutan atau bagian dari AlienLastStand; proyek terpisah.

## Risiko utama visi

- Desain emergent sulit diseimbangkan: dunia bisa meledak atau macet. Mitigasi: prototipe, tes headless 500 tahun, grafik statistik.
- Hasil tidak realistis. Mitigasi: kalibrasi dengan simulasi 2000→2025 dibandingkan data nyata.
- Pemain bingung "kenapa ini terjadi". Mitigasi: tooltip penelusuran sebab.
- Performa dengan ~190 negara. Mitigasi: aktor kecil berpikir lebih jarang; evaluasi sedikit kandidat aksi per tick.
- Keterbatasan ponsel Android (panas, baterai, memori, layar kecil untuk UI padat). Mitigasi (D-109, D-108 USULAN): simulasi di thread terpisah, kecepatan dibatasi saat panas, riwayat lama di-downsample, HUD esensial + laci "Lainnya", uji di perangkat nyata.
- Kurang warna naratif. Mitigasi: sedikit template event yang dipicu angka, kronik otomatis.
- Satu negara kabur terlalu jauh (terutama lewat AI). Mitigasi: batas difusi, chip, energi, serta keruntuhan internal.
- Strategi dominan: satu kombinasi pilihan selalu menang sehingga semua pemain dan AI menyatu ke sana. Mitigasi: setiap pilihan wajib punya penangkal; uji headless 500 tahun memeriksa apakah semua negara AI berakhir di strategi yang sama (D-65).
