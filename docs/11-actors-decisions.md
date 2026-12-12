# 11 — Aktor & Mesin Keputusan

Tujuan dokumen: menjelaskan siapa saja yang "berkehendak" di dunia game dan satu mesin keputusan yang dipakai semuanya (negara NPC, perusahaan, aktor non-negara, pemain, jenderal AI, penasihat).

Status: Draft konsep — belum ada kalkulasi. Prinsip satu mesin keputusan = **[DISEPAKATI]** (blok 6). Kedalaman AI NPC = **terbuka**. Detail lain = **[USULAN]** kecuali ditandai.

Dokumen terkait: [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Ekonomi](05-economy-resources.md) · [Populasi](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset](09-research-tech.md) · [AI sebagai teknologi](10-ai-technology.md) · [Masa depan procedural](12-procedural-future.md) · [Prototipe](13-prototype-plan.md)

---

## 1. Tujuan

Dunia hidup karena ada pihak yang bertindak: negara menyerang atau berdagang, pemerintah menimbang kebijakan, wilayah memisahkan diri pada tingkat ekstrem, perusahaan berinvestasi. Jika tiap jenis aktor punya "AI"-nya sendiri, kode meledak dan perilaku tak konsisten. Tujuannya satu mesin yang sama untuk semua, dengan perbedaan karakter berasal dari data. **[DISEPAKATI]**

## 2. Ide utama

> Aktor memilih aksi dengan perkiraan efek terbaik pada kebutuhan para pendukungnya (ditimbang kekuasaan mereka), dikurangi biaya dan risiko. **[DISEPAKATI]**

- Tidak ada AI perang, AI ekonomi, AI diplomasi yang terpisah. Satu daftar kandidat aksi, satu cara menilai.
- Perang, aliansi, adopsi kebijakan, penyesuaian pajak dan anggaran, investasi riset adalah *jenis aksi* di data.
- Pemain adalah aktor yang aksinya diputuskan manusia, bukan mesin; selebihnya sama (aksi yang tersedia, biaya, akibat).

## 3. Konsep & elemen

### 3.1 Jenis aktor
| Aktor | Siapa pendukungnya | Aksi khas |
|---|---|---|
| **Negara (pemerintah)** | empat kelompok sosial, berbobot menurut Arah Negara | anggaran (tingkat), kebijakan, perdagangan (tarif, perjanjian, sanksi), diplomasi, perang, riset |
| **Pemberontak / separatis (tingkat ekstrem, langka)** | wilayah/kelompok dengan Stabilitas sangat rendah | perlawanan bersenjata, separatisme, perang saudara |
| **Perusahaan / korporasi** | pemilik, karyawan, pemegang saham | investasi, relokasi, lobi, pengembangan teknologi |
| **Faksi kelompok (Militer, Elite/bisnis)** | diri sendiri + basis | dukung/tarik kesetiaan; pada tingkat ekstrem memihak satu pihak dalam perang saudara |
| **Organisasi internasional / blok** | negara anggota (bobot menurut ekonomi, kontribusi, kekuatan) | resolusi, sanksi, perjanjian, pertahanan bersama; lihat 3.12 |
| **Pemain** | bangsa (bukan presiden) | semua aksi negara lewat tuas besar (kebijakan, tingkat anggaran, tarif/sanksi, prioritas produksi, program AI) |

Aktor dapat lahir dan hilang secara procedural (negara baru dari tingkat ekstrem, korporasi, entitas supranasional) — lihat [Masa depan procedural](12-procedural-future.md).

### 3.2 Apa yang diketahui aktor (informasi)
- Aktor menilai berdasarkan *pandangan* dunia, bukan kebenaran penuh: kondisi domestiknya akurat; kondisi pihak lain diperkirakan, lebih kabur untuk rival (fog of war ekonomi/militer).
- Kualitas pandangan bergantung pada intelijen dan teknologi (AI intelijen mengurangi kabut) — lihat [AI](10-ai-technology.md).
- Aktor mengetahui tren dekat (stok, harga, kepuasan pendukung), bukan seluruh model dunia. Ini memberi ruang bagi kesalahan penilaian yang realistis dan menarik.

### 3.3 Bentuk kandidat aksi
Setiap aksi adalah data:
- **Jenis & target**: menaikkan pajak X, adopsi kebijakan Y, deklarasi perang pada Z, kirim bantuan, riset cabang W.
- **Prasyarat**: siapa yang boleh (menurut Arah Negara), sumber daya minimum.
- **Biaya**: stok yang dikeluarkan (uang, modal politik, pasukan, reputasi).
- **Efek yang diperkirakan**: paket modifier/perubahan stok yang akan terjadi, yang bisa dievaluasi pada kebutuhan tiap kelompok pendukung.
- **Risiko**: peluang gagal, reaksi pihak lain, efek samping pada kelompok lain.
- **Durasi/penundaan**: manfaat yang terlambat (reformasi pendidikan) dihargai sesuai horizon aktor.

Kandidat tidak dihasilkan dari seluruh ruang kemungkinan, tetapi dari daftar aksi yang *relevan* (lihat 3.7).

- **Usulan diplomatik AI [DISEPAKATI, D-139]:** ajakan ikut perang, tawaran/permintaan aliansi, permintaan bantuan (senjata, pangkalan, pangan, dana), tawaran damai, ajakan sanksi bersama, dan tawaran pakta dagang adalah kandidat aksi biasa yang dinilai dengan bobot (kebutuhan, hubungan, ancaman, keuntungan terramal), termasuk yang ditujukan kepada pemain; bukan event. Bagi pemain tampil sebagai kartu usulan terima/tolak; akibatnya mengalir lewat model hubungan dan perang.

### 3.4 Cara menimbang
Gagasan umum (tanpa rumus):
1. Untuk tiap kandidat, perkirakan bagaimana kebutuhan tiap kelompok pendukung berubah (memakai blok 3 + 4 dengan simulasi singkat/perkiraan).
2. Timbang perubahan itu dengan **kekuasaan** kelompok bagi aktor tersebut (blok 5): kelompok yang menentukan nasib aktor lebih berbobot.
3. Kurangi biaya dan risiko (termasuk risiko kehilangan dukungan kelompok lain, reaksi musuh).
4. Pilih aksi dengan nilai tertinggi (dengan sedikit variasi acak bila skor berdekatan, agar tidak monoton).
5. Aksi "tidak melakukan apa-apa" selalu menjadi kandidat; sering menang jika semuanya mahal.

Contoh: negara kekurangan minyak membandingkan impor mahal, riset energi lambat, dan merebut wilayah penghasil minyak milik negara lain — tiap pilihan punya efek, biaya, risiko; yang terbaik dipilih. Jika merebut wilayah terbaik → perang. Detail jejak ada di [Building blocks](02-building-blocks.md).

### 3.5 Kepribadian dan perbedaan antar aktor
Perbedaan perilaku tidak dari kode, tetapi dari data:
- **Siapa pendukungnya** (dan bobot kekuasaan mereka) → prioritas berbeda. Arah Negara otoriter menimbang Elite/bisnis dan Militer; lebih demokratis menimbang Pekerja dan Kelas menengah.
- **Bobot kepribadian** pada aspek penilaian: toleransi risiko, kesabaran (horizon waktu), kepedulian pada reputasi, agresivitas, kecenderungan ideologis. Pemimpin punya sifat (modifier kecil) dan agenda berbeda; dibangkitkan secara procedural saat pemimpin baru muncul (lihat 3.11).
- **Memori & hubungan**: dendam, kepercayaan, utang budi sebagai stok hubungan yang mempengaruhi nilai aksi terhadap target tertentu.

  - **Hubungan sebagai suku skor [DISEPAKATI, D-126]:** skor hubungan bilateral masuk penilaian aksi terhadap target itu (sanksi/tarif balik, dagang, aliansi, perang); sanksi dan sejenisnya menurunkannya sehingga sasaran menilai pembalasan atau, bila bermusuhan dan butuh sumber daya, perang merebut sumber daya, semua lewat mesin yang sama tanpa aturan "balas" tulisan tangan.
- **Kemampuan**: sumber daya dan informasi yang dimiliki membatasi kandidat realistis.
- Pergantian pemimpin mengubah bobot sehingga perilaku negara bergeser tanpa kode baru, tetapi tidak mengubah arah bangsa.

### 3.6 Satu mesin, banyak urusan
| Urusan | Bagaimana mesin yang sama dipakai |
|---|---|
| **Perang** | "deklarasi perang" adalah aksi; dinilai terhadap alternatif; selama perang aksi berikut (serang/bertahan/damai) dipilih sama |
| **Diplomasi** | satu skor hubungan per pasangan negara + beberapa aksi (aliansi, perjanjian dagang, sanksi, ancaman, bantuan) [D-73] dengan efek pada kebutuhan dan hubungan; respons pihak lain = penilaian aksi "terima/tolak"; pinjaman bersyarat dan tekanan utang antarnegara (D-63, lihat [05](05-economy-resources.md) 3.11, [07](07-politics-law.md) 3.15) |
| **Adopsi kebijakan** | pemerintah NPC (atau penasihat pemain) menilai tiap kebijakan berdasar efek pada pendukung (lihat [Politik & hukum](07-politics-law.md)); biayanya modal politik, berlaku setelah masa transisi, dan penolakan kelompok berkuasa menurunkan Stabilitas |
| **Kebijakan ekonomi** | pemerintah memilih pajak, tingkat anggaran, subsidi; bank sentral bekerja otomatis |
| **Tingkat ekstrem Stabilitas** | wilayah/faksi menilai "bertahan/memisahkan diri/angkat senjata" hanya bila Stabilitas sangat rendah lama; hasil ditentukan perbandingan kekuasaan |
| **Riset** | pilih cabang yang paling memperbaiki kebutuhan pendukung/keamanan |
| **Korporasi** | memilih investasi/relokasi demi pemilik & karyawan |

### 3.7 Performa
- Jangan evaluasi semua aksi tiap tick. **Sedikit kandidat per berpikir**: ambil subset relevan berdasarkan kebutuhan paling tidak terpenuhi dan peluang terbuka.
- **Jatah berpikir AI [DISEPAKATI, D-135]:** jatah berpikir tetap per giliran: kandidat disaring dulu, hanya beberapa terbaik diramal penuh; keputusan negara digilir (tidak semua negara berpikir di minggu yang sama); negara kecil/jauh diramal lebih pendek/sederhana (batas jumlah negara aktif = opsi terbuka **[USULAN]**); hanya pasangan negara aktif (tetangga, mitra dagang utama, sekutu, musuh, yang sedang perang) dihitung penuh. Konsekuensi: AI kadang melewatkan langkah langka yang cerdas.
- **Aktor kecil berpikir lebih jarang** (frekuensi menurut ukuran, kerumitan situasi, dan krisis): negara kecil tenang jarang; negara dalam perang sering.
- Penilaian memakai perkiraan murah (efek orde pertama), bukan simulasi penuh.
- **Paket kebijakan [DISEPAKATI, D-123]:** selain langkah satu tuas, pembangkit kandidat membuat langkah berpasangan secara generik (satu tuas pendapatan + satu tuas belanja searah: pajak naik + belanja naik, pajak turun + belanja turun) dan satu langkah kedua bertahap di atas langkah tunggal terbaik. Alasan: kombinasi yang baik hanya bila bersama tak terlihat oleh langkah tunggal, sedangkan mengevaluasi semua kombinasi terlalu mahal (tiap kandidat = satu forecast). Tetap satu mesin (D-45), hanya kandidatnya lebih kaya. Pemain tak dibatasi: banyak tingkat tuas, satu Terapkan; mesin memakai tingkat yang sama (naik/turun satu tingkat, D-124).
- Hasil penilaian dapat di-cache antar tick bila kondisi tidak berubah signifikan.
- Hubungan dengan [Waktu](03-time.md): aktor memiliki jadwal berpikir sesuai tier.
- Target: sekitar 190 negara + ratusan faksi dan korporasi dapat berjalan dalam 26.000 tick headless dengan wajar. **[USULAN]** (belum diukur).

### 3.8 Jenderal AI (perang otomatis)
- Dalam perang, pemain bisa memerintah manual atau otomatis: menetapkan front dan objektif, lalu "jenderal AI" menggerakkan unit. Jenderal AI yang sama melayani negara NPC. **[USULAN]** (kontrol manual/otomatis/keduanya belum dikonfirmasi pengguna; lihat [Perang](08-war.md)).
- Jenderal AI adalah aplikasi mesin keputusan pada aksi militer: kandidat = gerakan unit, penugasan, penarikan; nilai = progres menuju objektif, risiko kehilangan pasukan, kondisi pasokan, medan; ditimbang oleh prioritas aktor yang memerintahnya.
- Komandan yang dibangkitkan punya sifat (agresif, hati-hati, ambisius); sifat ini = bobot yang memengaruhi moral dan efisiensi pasukannya; pada tingkat ekstrem Stabilitas mereka dapat memihak satu faksi (blok 5).
- Tingkat kecerdasannya naik dengan teknologi AI dunia — lihat [AI](10-ai-technology.md).

### 3.9 Penasihat pemain & otomasi
- Kabinet/menteri memberi saran: "defisit melebar karena penuaan, sarankan naikkan pajak atau turunkan tingkat belanja" (menteri keuangan memperingatkan, D-75). Tiap penasihat menjalankan mesin yang sama dari sudut pandang domainnya (ekonomi, militer, diplomasi) dan melaporkan kandidat teratas dengan alasannya. **[USULAN]**
- Saran dapat diterima, ditolak, atau dibiarkan otomatis.
- **Otomasi**: pemain bisa menyerahkan domain (anggaran, perdagangan, perang, riset) ke mesin; **di akhir permainan seluruh urusan dalam negeri dapat diserahkan ke penasihat AI** agar pemain fokus pada grand strategy (D-73); mesin bertindak untuk kepentingan pendukung pemain, dengan preferensi yang diatur pemain. Berguna untuk "lompat sampai penting" ([Waktu](03-time.md)).
- **Penasihat makin cerdas dengan teknologi AI dunia** (ide): tahun 2000 sering salah/tidak lengkap (pandangan kabur, kandidat sedikit), tahun 2200 hampir sempurna. Diterapkan dengan modifier pada kualitas informasi dan jumlah kandidat yang dievaluasi, bukan logika terpisah. **[USULAN]**
- Risiko desain: penasihat terlalu pintar membuat pemain pasif; kecerdasan diimbangi oleh kemampuan terbatas, bias ideologi menteri, dan pemain tetap pengambil keputusan.

### 3.10 Penjelasan (explainability)
- Setiap aksi aktor menyimpan *jejak keputusan*: kandidat teratas, nilai kontribusi tiap kelompok pendukung, biaya, risiko, dan faktor penentu.
- Pemain dapat bertanya "mengapa aktor ini melakukan itu?" dan melihat rantai: "kekurangan minyak → kepuasan pekerja turun → perang paling tinggi skornya karena…".
- Jejak ringkas disimpan untuk aksi penting saja (perang, kebijakan, tingkat ekstrem Stabilitas) agar hemat memori; masuk kronik. **[USULAN]**
- Ini juga alat debug: agen/developer dapat memahami mengapa dunia berperilaku demikian.

### 3.11 Pemimpin: rotasi, sifat, agenda **[DISEPAKATI, D-69, D-70]**
- Pemimpin negara (pemain maupun NPC) berotasi otomatis tiap beberapa tahun secara acak; tidak ada pemilu, kampanye, atau partai. Pemain adalah bangsa, bukan presiden.
- Tiap pemimpin membawa satu atau dua **sifat** sebagai modifier kecil pada bobot aktor dan resep (contoh: Ekonom, Hawkish, Reformis, Korup). Perubahannya terasa tetapi tidak mengubah arah bangsa.
- Tiap pemimpin membawa satu **agenda** jangka menengah (contoh: industrialisasi, swasembada pangan, modernisasi militer); bila tercapai, bonus. Mesin keputusan NPC memberi bobot tambahan pada aksi yang memajukan agendanya.
- NPC memakai aturan yang persis sama dengan pemain: rotasi pemimpin dengan sifat dan agenda, Stabilitas, dan tingkat ekstrem. Tidak ada pemilu atau revolusi bagi NPC.

### 3.12 Organisasi internasional **[DISEPAKATI, D-84]**

Bagian diplomasi (D-73: skor hubungan + beberapa aksi) diperluas dengan organisasi, tetap sederhana bagi pemain (D-66).

**Jenis.**
- **Badan global:** resolusi, sanksi, penjaga perdamaian, dewan keamanan dengan hak veto untuk segelintir anggota.
- **Aliansi militer:** pertahanan bersama; bisa menyeret anggota ke perang ([08](08-war.md) 3.2).
- **Blok/uni ekonomi:** dagang bebas → pasar bersama → mata uang bersama → mungkin persatuan politik penuh atau merger ([05](05-economy-resources.md) 3.14).
- **Kartel sumber daya:** produsen mengendalikan harga.
- **Lembaga keuangan:** pinjaman bersyarat (lembaga fiktif yang sudah ada, D-63; tetap fiktif sebagai pengecualian D-88).
- **Badan kerja sama event global:** kesehatan, iklim ([12](12-procedural-future.md) 3.15).

**Penamaan [DISEPAKATI, D-88].** Pada awal 2000 organisasi nyata memakai nama aslinya (PBB, NATO, Uni Eropa, ASEAN, OPEC, dst.); organisasi yang terbentuk kemudian memakai nama generik/procedural. Lembaga pemberi pinjaman internasional tetap fiktif.

**Dinamis dan procedural.** Organisasi dapat terbentuk, meluas, pecah, dan bubar selama 500 tahun; keanggotaan berubah; blok baru muncul dari kepentingan bersama (mis. pakta air saat krisis air). Afinitas hubungan antarnegara dipengaruhi kesamaan atau perbedaan agama/etnis sebagai modifier (D-86). Pengaruh di dalam organisasi mengikuti ekonomi, kontribusi, dan kekuatan anggota (peringkat, [12](12-procedural-future.md) 3.16). Pembentukan dan pembubaran: [12](12-procedural-future.md) 3.17.

**Tuas pemain (sederhana).** Gabung / keluar; usul resolusi atau sanksi (anggota memilih otomatis lewat mesin keputusan yang sama); sumbang dana; dirikan organisasi baru dengan negara undangan.

**Efek sebagai modifier.** Bonus dagang; jaminan pertahanan; biaya kedaulatan (sebagian kebijakan dibatasi, mis. pasar bersama melarang tarif tinggi); respons bersama event global (kerja sama dan penumpang gratis, D-77).

**Persepsi ancaman [D-85].** Mesin keputusan aktor menilai ancaman dari selisih kekuatan: penantang yang menutup jarak dengan adidaya mapan terasa mengancam sehingga hubungan memburuk dan mendorong balancing ([12](12-procedural-future.md) 3.16).

## 4. Bagaimana dibangun dari building block

| Elemen | Blok | Cara |
|---|---|---|
| Aktor punya sumber daya | 1 Stok | uang, pasukan, modal politik, reputasi, hubungan |
| Aksi = perubahan dunia | 2 Resep, 4 Modifier | aksi menerapkan resep atau paket modifier (pajak = modifier; pembangunan = resep) |
| Tujuan aktor | 3 Kebutuhan | tujuan = kebutuhan pendukung; tidak ada "tujuan" terpisah |
| Siapa pendukung dan seberapa berbobot | 5 Kekuasaan | bobot kelompok bagi aktor = kekuasaan mereka |
| Memilih aksi | 6 Aktor & keputusan | mesin utama dokumen ini |
| Informasi & pengaruh | 7 Jaringan | pandangan aktor dibatasi jaringan intelijen/media; diplomasi lewat sisi hubungan |
| Risiko & variasi | 8 Probabilitas | peluang gagal, variasi acak pada skor berdekatan, harga aksi |
| Organisasi internasional | 6 Aktor + 7 Jaringan + 4 Modifier + 5 Kekuasaan | Organisasi = aktor dengan anggota sebagai pendukung berbobot kontribusi; keanggotaan = tautan; efek = modifier (D-84) |
| Persepsi ancaman terhadap penantang adidaya | 6 Aktor + 3 Kebutuhan | Selisih kekuatan yang menyempit menurunkan rasa aman, sehingga hubungan memburuk (D-85) |

Aturan: tidak ada aksi yang efeknya ditulis sebagai kode khusus; efek harus berupa resep/modifier/stok.

## 5. Keterhubungan dengan sistem lain
- [12 Masa depan procedural](12-procedural-future.md) 3.15: event global memberi pemain pop-up 2–3 pilihan dan NPC memilih respons lewat mesin keputusan yang sama; kerja sama global dan penumpang gratis memengaruhi hubungan. [05](05-economy-resources.md) 3.12: dagang otomatis, tuas tarif/sanksi/larangan ekspor juga dipakai NPC.
- [12 Masa depan procedural](12-procedural-future.md) 3.16-3.17: peringkat kekuatan (persepsi ancaman) serta pembentukan dan pembubaran organisasi. [05](05-economy-resources.md) 3.14, [08](08-war.md) 3.2, [04](04-world-data-2000.md) 3.7: blok ekonomi, aliansi, keanggotaan 2000.
- [Perang](08-war.md): jenderal AI, keputusan perang/damai.
- [Politik & hukum](07-politics-law.md): adopsi kebijakan, modal politik, rotasi pemimpin; penolakan kelompok berkuasa lewat blok kekuasaan.
- [Ekonomi](05-economy-resources.md): kebijakan fiskal/moneter, korporasi.
- [Riset](09-research-tech.md): pilihan riset.
- [AI](10-ai-technology.md): kecerdasan penasihat/jenderal, AI governance, otomasi.
- [Masa depan procedural](12-procedural-future.md): kelahiran aktor baru, pemimpin procedural (sifat dan agenda).
- [Waktu](03-time.md): frekuensi berpikir.

## 6. Perubahan jangka panjang 2000→2500
- Aktor baru muncul (negara hasil separatisme, korporasi raksasa, entitas supranasional, koloni antariksa).
- Pendukung dan bobot berubah mengikuti struktur sosial (kelompok baru sebagai data karena otomasi).
- Mesin keputusan mungkin "ditingkatkan" oleh teknologi: kandidat lebih banyak, pandangan lebih jelas — tetapi tetap mesin yang sama.
- Bentuk lanjutan: tata kelola AI = aktor yang pendukung dan bobotnya didefinisikan lain (pergeseran Arah Negara), bukan jenis aktor baru.

## 7. Masuk prototipe?
- **Masuk**: satu mesin keputusan sederhana untuk negara, beberapa jenis aksi (perdagangan, pajak/anggaran, kebijakan, perang), rotasi pemimpin dengan sifat/agenda sederhana, bobot kepribadian minimal, jejak keputusan teks.
- **Ditunda**: penasihat dan otomasi pemain, jenderal AI penuh, intelijen/kabut, kelahiran aktor procedural, korporasi, diplomasi kompleks, optimasi performa skala 190 negara.

## 8. Pertanyaan terbuka
- **Kedalaman AI negara NPC (TERBUKA, belum dibahas pengguna)**: seberapa jauh perencanaan (satu langkah vs rencana multi-langkah), apakah ada memori jangka panjang, apakah NPC bisa berbohong/menipu, bagaimana "kepribadian" ditampilkan.
- Cara memperkirakan efek aksi dengan murah tanpa menduplikasi simulasi penuh.
- Seberapa banyak kandidat aksi per aktor, dan bagaimana subset dipilih.
- Mekanisme variasi acak agar AI tidak terlalu dapat diprediksi namun tetap deterministik.
- Kontrol perang: manual / otomatis / keduanya (pertanyaan terbuka ke pengguna).
- Seberapa banyak otomasi yang boleh diserahkan pemain (bisa menurunkan keterlibatan).
- Bagaimana mencegah NPC bertindak "terlalu rasional" sehingga dunia monoton, dan bagaimana menambah ketidaktepatan realistis.
- Bentuk antarmuka penjelasan keputusan.
- Seberapa banyak organisasi dimodelkan sebagai aktor penuh vs sekadar modifier pada tautan di prototipe.
