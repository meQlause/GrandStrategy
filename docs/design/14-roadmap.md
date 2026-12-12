# 14 — Roadmap

Tujuan: urutan tahapan pengerjaan dari desain sampai game utuh, dengan kriteria keluar tiap fase.
Status: Draft konsep — belum ada kalkulasi; urutan fase besar **[USULAN]** kecuali prototipe-sebelum-Unity yang **[DISEPAKATI]**
Terkait: [Prototipe](13-prototype-plan.md) · [Keputusan](01-decisions.md) · [Visi](00-vision.md) · [Data dunia 2000](04-world-data-2000.md)

Tidak ada estimasi waktu atau angka di sini. Fase hanya maju setelah kriteria keluar terpenuhi dan pengguna setuju.

## Fase 0 — Dokumentasi (sekarang)

- **Tujuan**: semua ide utama tercatat sehingga agen mana pun bisa melanjutkan tanpa percakapan asli.
- **Keluaran**: README, AGENTS, CLAUDE, dokumen 00–14, glossary.
- **Kriteria keluar**: pengguna sudah membaca dan menyetujui arah; pertanyaan terbuka yang menghalangi prototipe (daftar awal stok/resep) terjawab atau punya asumsi kerja jelas. Standar koding sudah didefinisikan (D-93) dan ruang lingkup prototipe kecil disetujui (D-94).

## Fase 1 — Prototipe konsol (SEDANG BERJALAN sejak 2026-12-06, D-111)

- **Tujuan**: membuktikan emergent dari 8 building block ([13](13-prototype-plan.md)).
- **Keluaran**: program C# headless kecil, TIGA negara fiktif (D-112; provinsi abstrak kecil tanpa geometri, D-103), log, CSV/grafik 500 tahun termasuk peringkat kekuatan, teks kronik sederhana, jejak sebab. Dibangun sebagai 7 vertical slice ditambah irisan 5b (laut, udara, rudal, nuklir; D-35, D-132, D-133) yang antre ([13](13-prototype-plan.md) bagian 10). Setelah simulasi menunjukkan emergence, dilanjutkan uji visual di Unity/Android dengan aset placeholder (HUD SVG, wilayah contoh peta 2.5D Blender; di bawah).
- **Kriteria keluar**: kriteria sukses di dokumen prototipe tercapai (resesi, runtuhnya stabilitas, perang, perubahan kebijakan muncul tanpa skrip; dunia tidak meledak atau membeku; sebab bisa ditelusuri). Jika gagal, revisi fondasi dan ulangi fase ini.
- **Catatan skala [DISEPAKATI, D-135; urutan = USULAN]**: setelah irisan 5 dan penggabungan modul riset, irisan S (skala) menerapkan prinsip beban-tidak-tumbuh-dengan-waktu dan uji beban banyak negara fiktif sebelum irisan 5b ([13](13-prototype-plan.md)).

### Uji visual (setelah prototipe konsol menunjukkan emergence) [DISEPAKATI, D-111, D-116, D-125]

- Unity/Android menampilkan simulasi tiga negara yang sama; hanya untuk pengujian.
- Aset placeholder HUD (simbol unit, ikon UI) dibuat sebagai SVG 2D (D-116, tetap berlaku untuk HUD). Skrip di `GrandStrategy/tools/svg`; impor SVG ke Unity lewat paket Vector Graphics atau rasterisasi saat build (diputuskan nanti).
- Peta bukan SVG lagi (D-125 menggantikan bagian peta D-116): uji visual boleh memakai satu wilayah contoh 2.5D dari Blender (skrip di `GrandStrategy/tools/blender`), atau placeholder sederhana; id provinsi tetap dipakai untuk deteksi sentuhan lewat tekstur ID. Bukan seni final; spesifikasi dan arah seni Alien Last Stand tidak dipakai.
- Gaya era UI dan peta hidup (D-119, D-120) TIDAK dibangun penuh di uji visual; placeholder sederhana cukup. Peta dunia 2.5D penuh (D-125) dikerjakan di Fase 3 dan dipoles di Fase 7; seni final di Fase 3/7: HUD berkarakter Atlas & Kronik, peta berkualitas grand strategy modern, dua wajah menurut zoom (D-154). Pendekatan peta HD hibrid (D-149 sampai D-153): URP + Linear, data raster + shader + piramida tile, laut hidup, props 3D ter-instance, color grading dan tingkat kualitas Android. Peta satu arah visual sepanjang 500 tahun: medan 3D realistis yang sedikit dilukis di zoom dekat-menengah, ikhtisar atlas hijau di zoom jauh (D-154, melengkapi D-128/D-129); hanya HUD yang berevolusi per era (D-128).

### Irisan aset peta per teknologi dan event [DISEPAKATI, D-155]

Urutan kerja aset peta (hanya presentasi; tiap irisan = data pemetaan JSON + aset Blender di laptop render + animasi shader/GPU instancing di Android):

1. Jaringan: jalan/tol, rel, pelabuhan, bandara dengan kendaraan bergerak.
2. Energi dan industri.
3. Pedesaan (pertanian, air/lingkungan).
4. Efek event sementara (perang, alam, kesehatan/sosial, ekonomi/teknologi, masa depan).
5. Militer (pangkalan, unit sesuai era, pertahanan, kawanan drone).
6. Versi era masa depan (megaproyek, antariksa, arkologi, kota apung).

Pemetaan teknologi/event ke aset ditambahkan sebagai data bersama katalog teknologi; data prototipe saat ini baru punya 8 cabang riset.

## Fase 2 — Kalibrasi dengan data 2000 (subset)

- **Tujuan**: memeriksa apakah mesin yang sama menghasilkan perilaku masuk akal ketika diberi data dunia nyata.
- **Keluaran**: dataset subset negara nyata tahun 2000 (dengan lisensi dan atribusi tercatat), simulasi tanpa pemain 2000→2025, perbandingan dengan data nyata.
- **Kriteria keluar**: tren besar (pertumbuhan, demografi, harga energi, stabilitas) searah dengan kenyataan secara kualitatif; penyimpangan dipahami dan dikoreksi lewat data/modifier, bukan aturan khusus; keputusan tentang pemimpin fiktif sudah dijawab (tingkat detail peta: negara dengan provinsi, D-96; granularitas menengah, D-104).

## Fase 3 — Peta Unity tahun 2000

- **Tujuan**: dunia 2000 tampil dan bisa dibaca di Unity yang dibangun untuk ANDROID (D-107), dengan inti simulasi tetap terpisah.
- **Keluaran**: proyek Unity, peta negara dan provinsi (Natural Earth admin-0 dan admin-1, D-101, dikonversi offline menjadi tekstur ID negara dan ID provinsi, diwarnai shader), peta dunia 2.5D geografi nyata dari Blender dengan medan dari data elevasi (DEM) dan kamera miring menurut zoom (D-125, disesuaikan D-150: data raster geografi nyata dishade prosedural dan di-stream sebagai piramida tile, mesh LOD, URP + Linear D-149; Play Asset Delivery D-152; urutan irisan peta D-153), koreksi batas ke tahun 2000, fondasi peta hidup (sprite kota/hutan/landmark batched, level detail menurut zoom, siklus siang-malam; D-120) dan gaya UI era awal (atlas cetak; D-119) dan gaya peta atlas kertas tetap (D-128), navigasi dasar, pemilihan negara, tampilan data dasar.
- **Kriteria keluar**: seluruh negara muncul dengan batas 2000 yang benar; inti simulasi berjalan dari Unity tanpa berubah dan tetap bisa jalan headless; UI hanya membaca state; build Android berjalan di perangkat nyata dengan navigasi sentuh peta (geser, cubit, ketuk) dan batas ukuran tekstur diperhatikan; pengujian perangkat menargetkan perangkat kelas menengah (D-110), yang juga menjadi spesifikasi minimum.

## Fase 4 — Sistem inti

- **Tujuan**: sistem yang membuat game bisa dimainkan: waktu dengan pause, ekonomi, masyarakat, politik/hukum, aktor NPC, tampilan penelusuran sebab.
- **Keluaran**: pemain bisa memimpin satu negara, membuat kebijakan, melihat reaksi dunia, dengan tooltip "mengapa".
- **Kriteria keluar**: satu kampanye pendek bisa dimainkan dari awal sampai beberapa dekade tanpa macet; pemain bisa menjelaskan sebab-akibat kejadian berdasarkan UI; save/load bekerja.

## Fase 5 — Sistem mendalam

- **Tujuan**: perang menengah, riset dan tech tree, AI sebagai teknologi, diplomasi dan espionase (setelah dibahas).
- **Keluaran**: perang dengan logistik dan tangga nuklir, tech tree 2000–2100 tetap, dampak AI, penasihat dan otomatisasi.
- **Kriteria keluar**: perang dan teknologi memunculkan rantai sebab-akibat dengan sistem lain (misalnya blokade memengaruhi ekonomi, otomasi memengaruhi kepuasan); tidak ada negara yang kabur tak terkejar akibat AI.

## Fase 6 — Masa depan procedural dan kronik

- **Tujuan**: tahun 2100–2500 tetap segar: tech procedural, event, negara baru, iklim, era, kronik, anti-snowball.
- **Keluaran**: generator masa depan berbasis seed, kronik otomatis, tujuan per era, koloni opsional.
- **Kriteria keluar**: beberapa seed menghasilkan sejarah yang jelas berbeda tetapi sama-sama masuk akal; pemain menyatakan abad-abad akhir tetap menarik; kronik layak dibaca.

## Fase 7 — UI, polish, audio

- **Tujuan**: kenyamanan, keterbacaan, dan suasana.
- **Keluaran**: UI penuh touch-first (kartu/daftar gulir, tooltip tekan-lama, HUD esensial + laci "Lainnya"), gaya UI per era (atlas, digital, hologram; palet/tekstur/font/bingkai ditukar menurut tingkat teknologi simulasi, D-119), peta 2.5D dipoles (satu arah visual tetap dengan dua wajah menurut zoom, isi peta berubah mengikuti simulasi; D-125, D-128, D-154) dan peta hidup penuh (kota, hutan, musim, landmark nyata dan procedural, asap/api front, D-120), sentuhan jiwa (penasihat berkepribadian, halaman kronik sinematik, warna negara konsisten, musik ambient per era, bunyi segel; detail audio USULAN, D-121), uji perangkat Android (panas, baterai, memori, ukuran save), penyeimbangan akhir lewat tes headless 500 tahun, audio dan art, judul.
- **Kriteria keluar**: pemain baru bisa memahami game tanpa pendamping; kampanye penuh bisa diselesaikan secara stabil; keputusan tentang judul, audio, dan art sudah ada; peta hidup berjalan mulus di perangkat kelas menengah dan kualitas grafis rendah mengurangi animasi.

## Catatan lintas fase

- Setiap fase boleh kembali ke fase sebelumnya bila fondasi terbukti keliru.
- Setiap keputusan baru dicatat di [01-decisions](01-decisions.md).
- Standar koding sudah didefinisikan ([CODING_STANDARDS](../../CODING_STANDARDS.md), D-93); koding diizinkan sejak 2026-12-06 (D-111).
- Tes headless 500 tahun adalah alat regresi di semua fase setelah fase 1.
- Platform: Android saja (D-107). Prototipe konsol (fase 1-2) tetap berjalan di PC; fase Unity (3 dan seterusnya) menargetkan Android dan perlu pengujian perangkat nyata sejak fase 3; batasan teknis di [03-time](03-time.md) 3.8 (D-109 USULAN).
