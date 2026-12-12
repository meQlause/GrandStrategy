# 13 — Rencana prototipe

Tujuan: mendefinisikan bukti skala KECIL bahwa perilaku emergent benar-benar muncul dari 8 building block, sebelum investasi besar (data nyata, peta, Unity).
Status: Fase 1 SEDANG BERJALAN (D-111, koding dimulai 2026-12-06); prototipe kecil disetujui (D-94); iterasi pertama tiga negara (D-112); angka penyetelan di data/*/*.json, bukan di dokumen ini
Terkait: [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Aktor](11-actors-decisions.md) · [Roadmap](14-roadmap.md) · [Keputusan](01-decisions.md) · [CODING_STANDARDS](../../CODING_STANDARDS.md)

## 1. Tujuan

Membuktikan **tesis inti** proyek: dengan sedikit building block + perhitungan generik + data, fenomena besar (resesi, runtuhnya stabilitas, perang, perubahan kebijakan, pergantian adidaya) muncul tanpa ditulis tangan, dan dunia 500 tahun tidak meledak atau membeku. **[DISEPAKATI]** sebagai pendekatan; jika prototipe gagal, desain building block direvisi sebelum maju.

Prototipe juga menjadi:
- Alat belajar tentang keseimbangan (masalah terbesar desain emergent).
- Sumber bentuk data yang akan dipakai sistem sesungguhnya.
- Bukti bahwa sebab-akibat bisa ditelusuri (syarat tooltip UI nanti).

## 2. Bentuk dan ruang lingkup **[DISEPAKATI, D-94]**

Pengguna menyetujui prototipe KECIL ("prototype kecil aja disetujui"). Daftar MASUK/DITUNDA di bawah dipilih agen sesuai keputusan D-60..D-93 dan masih boleh disesuaikan pengguna.

- Program konsol C# murni, headless, tanpa Unity, tanpa grafik, tanpa peta. **[DISEPAKATI]**
- TIGA negara fiktif untuk iterasi pertama **[DISEPAKATI, D-112]** (menggantikan 5–10 di D-94), berbasis data sehingga menambah negara = menambah JSON; **[USULAN]** ketiganya saling berbatasan dengan profil kaya sumber daya, padat penduduk, dan berteknologi tinggi; tanpa peta. Tiap negara fiktif memiliki himpunan kecil provinsi abstrak dengan ketetanggaan (tanpa geometri) agar pendudukan dapat diuji **[DISEPAKATI, D-103]**; provinsi ada pada desain (D-96).
- Sedikit stok, resep, kebutuhan, dan aktor; daftar persisnya belum ditentukan (pertanyaan terbuka).
- Berjalan 500 tahun simulasi sekali jalan, bisa diulang dengan seed berbeda dan hasil dibandingkan. **[USULAN]** untuk detail seed.
- Inti simulasi terpisah dari keluaran, sehingga nanti dipindah ke Unity tanpa ditulis ulang. **[DISEPAKATI]**
- Koding DIIZINKAN sejak 2026-12-06 (D-111); standar di [CODING_STANDARDS](../../CODING_STANDARDS.md) (D-93) berlaku. Versi .NET dan struktur solusi ditentukan agen koding dan dicatat di sini.

## 3. Yang MASUK prototipe (bentuk minimal)

| Block / sistem | Bentuk di prototipe |
|---|---|
| Stok | Sekumpulan kecil stok: populasi, pangan, energi, mineral, uang/utang, kapasitas produksi, stok militer (peralatan, amunisi, bahan bakar), pengetahuan, CO₂ global |
| Proses/resep | Pertanian, manufaktur, pembangkit energi, ekstraksi, riset sederhana, upkeep militer, pertempuran |
| Perdagangan | Beberapa kategori dagang (pangan, energi, mineral, barang industri, senjata & amunisi; cip bila murah) dengan perdagangan otomatis (D-78/D-79) dan cadangan nasional sederhana (D-80) |
| Kebutuhan → kepuasan | Empat kelompok sosial (D-71) dengan bobot kebutuhan berbeda; ekspektasi naik pelan |
| Kekuasaan | Kekuasaan per kelompok; Arah Negara sebagai penentu bobot kekuasaan (D-72); Stabilitas dengan modifier bertingkat (D-70) |
| Aktor & keputusan | Satu mesin keputusan untuk negara NPC; rotasi pemimpin dengan sifat (murah, D-69) |
| Tuas kebijakan | Beberapa saja: tarif pajak, tingkat anggaran, satu-dua kebijakan sosial (D-60/D-61/D-67) |
| Utang | Satu indikator "kepercayaan pemberi pinjaman" (D-68) |
| Perang | Perang sederhana di FRONT antarnegara bertetangga: stok pasukan ditugaskan ke front, pertempuran mingguan, stok amunisi/bahan bakar (D-32, D-81, D-87), rute suplai minimal |
| Event global | Satu atau dua (mis. pandemi, krisis keuangan; D-77) |
| Modifier | Beberapa hukum dan satu-dua teknologi sebagai paket modifier |
| Jaringan | Tetangga dan rute dagang/suplai antarnegara; satu mekanisme penyebaran |
| Harga & probabilitas | Harga dari penawaran-permintaan; probabilitas event dari kondisi |
| Waktu | Tick bertingkat sederhana, deterministik, berbasis seed |
| Iklim minimal | Satu rantai CO₂ → suhu → efek panen |
| Peringkat kekuatan | Sebagai METRIK KELUARAN (bukan fitur pemain): peringkat dihitung dari keadaan dunia agar terlihat adidaya berganti dari waktu ke waktu (D-85) |

## 4. Yang DITUNDA (sengaja tidak masuk)

- Kualitas produksi sipil otomatis oleh pasar dan tuas Standar mutu nasional (D-118), varian riset (D-76), organisasi internasional (D-84), espionase, rantai teknologi AI.
- Modifier etnis/agama (D-86).
- Data dunia nyata 2000 (fase kalibrasi), peta dan geometri provinsi (provinsi abstrak tetap masuk, D-103), Unity, UI, rendering.
- Pemain manusia (semua negara dijalankan mesin); penasihat dan otomatisasi pemain; diplomasi mendalam.
- Teknologi banyak (hanya sedikit untuk menguji mekanisme), tech tree procedural penuh.
- Event procedural kaya, negara baru dari separatisme (provinsi pemisah ditentukan nanti, D-100), kronik berbahasa panjang (kronik hanya teks sederhana).
- Audio, art, judul.
- Save/load penuh boleh sederhana, tetapi struktur state harus memungkinkannya nanti. **[USULAN]**

## 5. Keluaran yang diharapkan

1. **Log**: catatan kejadian bermakna per tahun (resesi, runtuhnya stabilitas, pergantian pemimpin, perang, kebijakan baru, event global) beserta penyebab utamanya.
2. **CSV/grafik** seri waktu selama 500 tahun per negara dan global: populasi, PDB/output, harga utama, inflasi, utang, kepuasan per kelompok, stabilitas, kekuatan militer, CO₂ dan suhu, peringkat kekuatan. Dilihat di alat luar (spreadsheet atau skrip plot).
3. **Teks kronik** sederhana: urutan kejadian besar dalam kalimat, termasuk pergantian adidaya.
4. **Jejak sebab**: untuk kejadian besar, daftar faktor penyebab teratas. Ini menguji kelayakan tooltip "mengapa".
5. **Ringkasan antar-seed**: perbandingan beberapa seed untuk melihat apakah hasil bervariasi tetapi tidak liar.

## 6. Kriteria sukses (kualitatif)

- Resesi dan siklus bisnis muncul tanpa skrip resesi.
- Stabilitas yang runtuh muncul dari dinamika kekuasaan, tanpa pemilu atau revolusi.
- Perang muncul dari keputusan aktor (misalnya kekurangan sumber daya membuat merebut lebih menarik daripada impor).
- Perubahan kebijakan muncul dari mesin keputusan, bukan ditulis.
- Dunia tidak meledak dan tidak membeku.
- Tidak ada negara yang menang abadi; peringkat kekuatan menunjukkan adidaya berganti.
- Tidak ada strategi dominan: pada run 500 tahun, negara-negara AI tidak semuanya berakhir di strategi yang sama. **[DISEPAKATI, D-65]**
- Hasil berbeda wajar antar seed, tetapi pola kualitatif serupa.
- Setiap kejadian besar bisa ditelusuri ke rantai penyebab yang masuk akal bagi manusia.
- Menambah konten (satu teknologi atau satu hukum baru) cukup lewat data, tanpa mengubah kode inti.
- Simulasi deterministik: seed sama, hasil sama.

## 7. Tanda gagal

- Output meledak atau runtuh bersamaan di semua seed.
- Satu negara selalu menang, atau tidak ada yang berubah selama berabad-abad.
- Semua negara AI berakhir di strategi yang sama: ada strategi dominan dan penyeimbangan harus diperbaiki. **[DISEPAKATI, D-65]**
- Kepuasan permanen tinggi atau permanen rendah (ekspektasi tidak bekerja).
- Kejadian besar hanya terjadi bila dipicu aturan khusus; artinya block belum cukup.
- Kejadian tidak bisa dijelaskan (penyebab tak dapat ditelusuri).
- Perlu banyak pengecualian tulisan tangan agar hasil "masuk akal".
- Performa mustahil walau hanya tiga negara.
- Hasil tidak deterministik.

## 8. Alur kerja

1. (Sudah) Standar koding didefinisikan dan koding dimulai (D-111); tentukan runtime dan pasang alat.
2. Tentukan daftar awal stok, resep, kebutuhan (data), kecil dulu.
3. Bangun inti block satu per satu, jalankan dunia kecil, lihat keluaran.
4. Tambah aktor, kekuasaan, perdagangan, perang di front; periksa pola.
5. Tambah iklim, event global, dan peringkat; periksa jangka panjang.
6. Jalankan banyak seed, bandingkan, catat temuan di dokumen ini dan di [01-decisions](01-decisions.md).
7. Putuskan bersama pengguna: lanjut ke kalibrasi (fase 2) atau revisi fondasi.

## 9. Pertanyaan terbuka

- Daftar pasti stok, resep, kebutuhan, dan kelompok sosial untuk prototipe; daftar MASUK/DITUNDA di atas masih boleh disesuaikan pengguna.
- Versi .NET, struktur solusi, format data (JSON dsb.), alat plotting.
- Apakah tick mingguan dipakai sejak prototipe atau tick lebih kasar dulu lalu diperhalus.
- Bagaimana mengukur "meledak" dan "membeku" secara objektif tanpa menetapkan angka terlalu dini.
- Bagaimana format jejak sebab agar kelak bisa dipakai UI.
- Apakah prototipe perlu satu "pemain tiruan" untuk menguji aktor berbasis input.
- Granularitas provinsi: diputuskan menengah dengan unit kecil digabung (D-104); prototipe cukup beberapa provinsi abstrak per negara, tanpa manajemen provinsi; perang otomatis per front dan perjanjian damai cukup status quo atau pindah provinsi bernama (D-100, D-104).

## 10. Konten prototipe 3 negara [USULAN]

Daftar MINIMAL, nama saja tanpa angka (angka di `data/*/*.json`). **[USULAN]** menunggu konfirmasi pengguna (D-114); boleh dipakai sebagai asumsi kerja.

**Tiga negara** (D-112), saling berbatasan, masing-masing dengan beberapa provinsi abstrak (D-103):
- Negara kaya sumber daya: mineral dan energi melimpah, industri dan teknologi lemah.
- Negara padat penduduk: tenaga kerja dan pangan besar, modal dan teknologi terbatas.
- Negara berteknologi tinggi: industri dan modal kuat, sumber daya alam sedikit.

**Stok**: pangan, energi, mineral, barang industri, uang, utang, pekerja, modal, amunisi, BBM, peralatan militer.

**Resep**: pertanian, tambang, pembangkit, pabrik, pabrik senjata, upkeep pasukan, pertempuran.

**Kebutuhan empat kelompok** (D-71): pangan, energi, barang, pekerjaan, keamanan, kebebasan; bobot berbeda per kelompok.

**Aksi aktor**: pajak, tingkat anggaran, satu-dua kebijakan sosial, tarif/embargo, nyatakan perang/damai, target cadangan.

**Event global**: pandemi, krisis finansial (satu atau dua).

**Keluaran**: CSV per tahun, kronik teks, peringkat kekuatan.

### Urutan bangun (vertical slice)

1. Core: stok, resep, modifier, acak berbasis seed, tick bertingkat, 3 negara, CSV headless 500 tahun.
2. Masyarakat, Stabilitas, Arah Negara.
3. Aktor, pemimpin, tuas.
4. Perdagangan dan cadangan.
5. Perang di front dengan amunisi dan BBM; kualitas produksi militer 2 tingkat (massal/unggul) sebagai tuas per kategori (D-117) **[USULAN]**.
5b. **[DISEPAKATI, D-35, D-132, D-133; antre setelah irisan 5]** Perang laut, udara, rudal, dan nuklir: zona laut + blokade + invasi amfibi; superioritas udara + pengeboman; rudal; nuklir bertingkat dengan tangga eskalasi + penangkalan (muncul dari perkiraan aktor); fallout dan musim dingin nuklir sebagai stok global. **[USULAN]** Prototipe belum punya sistem riset, jadi 5b butuh stok riset minimal untuk teknologi militer yang lajunya dibatasi stok peneliti (D-133), dengan tingkat riset menaikkan daya/kecepatan/jangkauan sebagai data (D-132); sistem riset penuh tetap di fase berikutnya. **[USULAN]** Stok kerusakan + resep rekonstruksi untuk perang dan nuklir (D-137) diimplementasikan bersama irisan 5b; pilihan pop-up (bangun cepat / bertahap / minta bantuan asing) direpresentasikan di prototipe konsol sebagai keputusan aktor karena belum ada UI.
5c. **[DISEPAKATI, D-141; antre SETELAH bagian perang/kerusakan irisan 5b]** Fokus provinsi (7 jenis: pangan, energi/tambang, industri, dagang/pelabuhan, pertahanan, riset/pendidikan, pariwisata/budaya): paket data per provinsi yang menggeser bauran produksi, menentukan kerentanan kerusakan (D-137), dan kebutuhan lokal; produksi dan pemasukan menjadi agregat kontribusi per provinsi; provinsi fokus energi menjadi nadi bahan bakar (perang-bbm); fokus awal emergent, pemain boleh menimpa dengan satu ketukan (pengecualian disengaja atas D-66); plus lima mekanik per provinsi **[DISEPAKATI, D-142]**: ketimpangan → separatisme, migrasi internal & pengungsi, rekrutmen & garnisun, peneliti kampus, pariwisata & soft power (agregasi: produksi→pemasukan, peneliti→stok riset, populasi layak→pool rekrutmen, kepuasan lokal→rata-rata + sebaran ketimpangan, pariwisata→pendapatan+reputasi, pelabuhan→volume dagang). **Status 2026-12-07: SELESAI di salinan 5c (lihat HANDOFF); bentuk negara baru dari provinsi (D-100) ditunda, hanya tekanan dan kronik yang masuk.**
S. **[DISEPAKATI hanya bahwa prinsip D-135 diimplementasikan; label irisan dan urutan = USULAN]** Irisan S (skala), antre SETELAH irisan 5 dan SESUDAH modul riset digabung, SEBELUM irisan 5b: menerapkan prinsip 1-6 D-135 di prototipe konsol (riwayat bertingkat, teknologi usang dilebur, modifier di-cache, negara kecil/jauh lebih kasar, pasangan aktif, jatah berpikir AI + keputusan digilir) plus uji beban dengan banyak negara fiktif (dibangkitkan) yang mengukur waktu per minggu simulasi. Urutan: irisan 5 → gabung modul riset → irisan S → irisan 5b.
6. Satu event global. **[USULAN]** Untuk bencana, stok kerusakan + resep rekonstruksi (D-137) diimplementasikan di irisan 6; pilihan pop-up direpresentasikan sebagai keputusan aktor di konsol.
   **[USULAN, selaras D-138]** Irisan 6 juga mengimplementasikan mesin event (skema, pemicu angka, pilihan berdurasi, rantai, pendingin) dengan SUBSET KECIL katalog ([12a–12d](12-procedural-future.md) 3.2a); katalog penuh (ratusan event) menyusul setelah mesinnya terbukti. Usulan diplomatik AI (D-139) lewat mesin keputusan, bukan mesin event.
7. Keluaran peringkat kekuatan.

Tiap irisan selesai hanya bila: lint hijau, nol peringatan, tes lulus, dan beberapa seed dijalankan 500 tahun dengan keluarannya diperiksa.

**[DISEPAKATI, D-140]** Ambang waktu benchmark irisan 5 adalah maksimal 35 detik per simulasi 500 tahun dalam build Release. Jalankan seed secara serial dan periksa kronik untuk memastikan ada sampel dengan front aktif.
