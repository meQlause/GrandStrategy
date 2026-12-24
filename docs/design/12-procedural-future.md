# 12 — Masa Depan Procedural

Tujuan dokumen: menjelaskan bagaimana dunia menyimpang dari sejarah nyata sejak hari pertama dan menghasilkan masa depan yang berbeda di tiap playthrough (berseed), serta mekanisme agar 500 tahun tetap menarik.

Status: Draft konsep — belum ada kalkulasi. Prinsip "procedural untuk masa depan, bukan peta" = **[DISEPAKATI]**. Empat era, tujuan per era, dan sebagian besar detail = **[USULAN]**.

Dokumen terkait: [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Dunia 2000](04-world-data-2000.md) · [Ekonomi](05-economy-resources.md) · [Populasi](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset](09-research-tech.md) · [AI](10-ai-technology.md) · [Aktor & keputusan](11-actors-decisions.md) · [Prototipe](13-prototype-plan.md)

---

## 1. Tujuan

Dunia nyata dipakai sebagai titik awal (2000), tetapi game 500 tahun tidak boleh mengulang sejarah. Masa depan harus berbeda tiap seed dan tetap *masuk akal* karena lahir dari angka yang berjalan, bukan acak murni. Dokumen ini mengumpulkan semua unsur "masa depan" dan menunjukkan blok mana yang menghasilkannya.

## 2. Ide utama

- Penyimpangan dari sejarah nyata dimulai sejak minggu pertama: tidak ada skrip "2001 terjadi X". Perbedaan kecil (sumber acak berseed) diperbesar oleh sistem. **[DISEPAKATI]**
- Prinsip: **acak hanya sebagai sumber variasi awal; akibat ditentukan perhitungan** (blok 8 + lainnya). Event dipicu angka; template narasi hanya memberi warna.
- Konten masa depan (pemimpin, nama negara baru, teknologi) dibangkitkan dari data + generator, lalu dijalankan memakai blok yang sama dengan konten nyata.
- Agar menarik selama 500 tahun: perubahan *aturan main* per era, tujuan per era, mekanisme anti-snowball, dan kronik otomatis.

## 3. Konsep & elemen

Untuk tiap elemen: apa itu, bagaimana muncul, blok penghasil.

### 3.1 Pemimpin procedural: rotasi, sifat, agenda **[DISEPAKATI, D-69]**
- Pemimpin dibangkitkan secara procedural (nama fiksi) dan berotasi otomatis tiap beberapa tahun secara acak; tidak ada pemilu, kampanye, atau partai. Pemimpin awal 2000 fiktif adalah **[USULAN]** (D-18, belum dikonfirmasi pengguna).
- Tiap pemimpin membawa satu atau dua sifat (modifier kecil) dan satu agenda jangka menengah; tercapai → bonus. Perubahannya terasa tetapi tidak mengubah arah bangsa. NPC memakai aturan yang sama.
- Agenda pemimpin menjadi ritme permainan menggantikan siklus pemilu.
- Blok: 4 (sifat sebagai modifier), 6 (aktor), 1 (progres agenda sebagai stok), 8 (acak rotasi, variasi sifat).

### 3.2 Event dipicu angka + template naratif
- Event negara: krisis finansial atau krisis utang, pandemi, bencana alam, terobosan teknologi, tawaran diplomatik, dan (sangat langka) separatisme atau perang saudara. Event tampil sebagai **pop-up dengan dua atau tiga pilihan** dan menjadi sumber utama cerita **[DISEPAKATI, D-73]**. Krisis yang sedang berjalan juga terlihat di peta sebagai adegan yang besarnya mengikuti parahnya (D-169).
- Pemicu = kondisi angka (utang tinggi + suku bunga naik → peluang krisis; Stabilitas sangat rendah lama + identitas regional kuat → peluang separatisme). Akibat = paket modifier/perubahan stok.
- Sejumlah kecil **template narasi** memberi teks dan nuansa; template bukan penentu kejadian. **[DISEPAKATI]** (dari prinsip blok 8).
- Event yang menimpa banyak negara sekaligus dibahas di 3.15.
- Blok: 8 (probabilitas), 4 (modifier akibat), 1 (stok), 7 (penjalaran pandemi/penularan).

### 3.2a Format event dan katalog **[DISEPAKATI, D-138, D-139]**

Katalog ratusan event dibagi dua jenis, keduanya data (bukan kode) dan keduanya dipicu kondisi angka, bukan tanggal atau skrip sejarah.

- **Event tetap:** template tulisan tangan dengan pemicu kondisi; boleh terinspirasi kejadian nyata tanpa menamai insiden nyata.
- **Event procedural (keluarga event):** satu keluarga membangkitkan banyak event konkret; nama, aktor, tempat, besaran, dan varian pilihan diisi dari state + seed.
- **Cakupan:** provinsi (lokal), negara, regional (sekelompok negara bertetangga/terhubung), global (3.15, D-77).
- **Bukan event (D-139):** ajakan ikut perang, tawaran/permintaan aliansi, permintaan bantuan, tawaran damai, ajakan sanksi bersama, dan tawaran pakta dagang dari AI adalah aksi kandidat mesin keputusan yang dipilih dari bobot ([docs/11](11-actors-decisions.md) 3.3), tampil sebagai kartu usulan diplomatik, dan tidak punya paket efek event.

**Skema event (dalam kata, angka di `data/*/*.json`):**
- `id`; `jenis` (tetap / procedural); `keluarga`; `cakupan` (provinsi / negara / regional / global).
- `pemicu`: kondisi pada stok, kebutuhan, hubungan, teknologi, atau era.
- `syarat era/teknologi`: kapan event boleh muncul sama sekali.
- `bobot peluang`: data; naik/turun mengikuti kondisi pemicu (blok 8).
- `pilihan` (2–3): `nama`; `efek` = daftar modifier (sasaran, arah, durasi kelas) dan/atau perubahan stok; `biaya`; `syarat`; opsional event lanjutan.
- `rantai lanjutan`: event yang bisa menyusul setelah pilihan tertentu atau bila tak ditangani.
- `penyebaran` (regional/global): jaringan penjalaran (perdagangan, tetangga, jalur laut, sebaran penyakit; blok 7).
- `ilustrasi`: motif SVG beranimasi ringan untuk pop-up, dibangkitkan dari data dengan gaya UI Baja & perunggu (D-160).
- `animasi peta terkait`: bila relevan (D-120, D-130); peta hanya membaca stok.
- `teks template kronik`: kalimat entri kronik (3.13).

**Kelas durasi efek:** singkat, sedang, panjang, permanen, dan memudar bertahap (efek mengecil sampai hilang). Panjang tiap kelas hanya di data. Efek berdurasi adalah modifier berkedaluwarsa (blok 4) yang di-cache (D-135).

**Pembangkitan event procedural:** keluarga punya slot templat (aktor, tempat, komoditas/sektor, besaran, varian pilihan) yang diisi dari state saat pemicu terpenuhi, dengan seed deterministik; seed + state sama menghasilkan event yang sama.

**Penanganan oleh NPC:** aktor non-pemain memilih pilihan lewat mesin keputusan yang sama (pilihan = kandidat aksi, ditimbang kebutuhan dan kepribadian); pemain memilih lewat pop-up (D-73).

**Pendingin dan anti-spam (D-135):** tiap keluarga/event punya masa pendingin dan batas bersamaan per cakupan; bobot menurun bila event sejenis baru terjadi; event yang sudah aktif tidak dibangkitkan ulang; beban event tidak tumbuh dengan waktu (riwayat event lama diringkas ke kronik, event berdurasi habis dilepas).

**Indeks katalog:**
- [12a — Perang & diplomasi](../catalog/12a-katalog-event-perang-diplomasi.md)
- [12b — Ekonomi & teknologi](../catalog/12b-katalog-event-ekonomi-teknologi.md)
- [12c — Alam & kesehatan](../catalog/12c-katalog-event-alam-kesehatan.md)
- [12d — Sosial, politik & masa depan](../catalog/12d-katalog-event-sosial-politik-masadepan.md)

### 3.3 Negara baru: separatisme, nama & bendera
- Kondisi (tingkat ekstrem Stabilitas, sangat langka; D-70; etnis/agama hanya modifier, D-86): kelompok etnis/regional dengan identitas kuat, Stabilitas sangat rendah dalam waktu lama, punya kekuasaan (jumlah, organisasi, senjata) dan rezim lemah → peluang separatisme naik; bisa melalui negosiasi atau perang.
- Negara baru mendapat **nama dan bendera procedural** dari generator berbasis budaya/bahasa/wilayah asal (kombinasi unsur budaya dan simbol dari data). **[USULAN]**
- Aktor baru mewarisi provinsi tertentu (beserta populasi, sumber daya, dan kelompok di dalamnya) dari negara induk (D-100); posisi awal Arah Negara ditentukan saat lahir.
- Blok: 3 (identitas, otonomi), 5 (kekuasaan), 6 (aktor baru), 7 (budaya & identitas jalar), 8 (peluang).

### 3.4 Keruntuhan, penggabungan, dan persatuan
- **Keruntuhan**: negara terlalu melar, utang, perang, pemberontakan → Stabilitas runtuh lama pada tingkat ekstrem → pecah atau runtuh. Tidak ada skrip "keruntuhan"; ia adalah hasil Stabilitas (blok 5) dan satu-satunya rem anti-snowball dari dalam (D-70).
- **Runtuh karena bangkrut [DISEPAKATI, D-166]**: utang yang dibiarkan → tentara tidak terbayar → beberapa provinsi memisahkan diri bersamaan → perang dalam negeri → kalah di provinsi terakhir berarti runtuh. **[USULAN]** Lima tahap berperingatan: gaji menunggak, daerah bergolak, di ambang pecah, perang dalam negeri, runtuh. Negara satu provinsi berperang di ibu kotanya sendiri.
- **Penggabungan/persatuan** (seperti serikat regional, atau lebih jauh): aktor-aktor menilai aksi "gabung" memperbaiki kebutuhan pendukung (keamanan, perdagangan, skala riset) lebih daripada biaya kehilangan kedaulatan. Bentuk persatuan = bobot kekuasaan kolektif baru; federasi global di era akhir adalah kelanjutan.
- Blok: 5, 6, 7 (jaringan aliansi/perdagangan sebagai dasar), 3.
- Bila yang runtuh atau dianeksasi adalah negara pemain: GAME OVER, tanpa berpindah ke negara pengganti/suksesor **[DISEPAKATI, D-105]** (lihat 3.18). Peringatan dini separatisme/runtuh tampil di UI sebagai daftar provinsi berisiko dan mode peta (D-106); tidak ada mekanik baru.

### 3.5 Iklim: suhu, muka laut, pergeseran pertanian
- Rantai: pembangkit → CO₂ global → suhu → modifier panen menurut lintang; es mencair → muka laut → provinsi pesisir kehilangan lahan, output, dan penduduk (modifier/hilangnya stok; D-100); zona pertanian bergeser (utara lebih subur, tropis gersang).
- Konsekuensi: harga pangan, migrasi, konflik air/lahan, dan tekanan politik. Salah satu penggerak jangka panjang terbaik karena bergerak lambat namun pasti.
- Teknologi mitigasi: penangkapan karbon, geoengineering (berisiko; dapat berbalik).
- Efek lain: perang nuklir → musim dingin nuklir masuk ke sistem iklim yang sama.
- Titik kritis iklim (lapisan es runtuh, muka laut naik mendadak) dibahas sebagai event global di 3.15.
- Blok: 1 (stok CO₂/suhu), 2 (resep emisi/serapan), 4 (modifier panen/pesisir), 7 (migrasi), 8 (peluang bencana), 3.
- Tier: tahunan (lihat [Waktu](03-time.md)).

### 3.6 Demografi
- Penuaan, penurunan kelahiran, migrasi massal (iklim/perang/ekonomi), populasi menurun di banyak negara.
- Memicu: beban pensiun, kekurangan pekerja (atau surplus pekerja akibat otomasi), ketegangan antar kelompok, perubahan kekuasaan kelompok (jumlah).
- Blok: 1 (stok penduduk per usia), 2 (resep kelahiran/kematian/urbanisasi), 3, 5 (jumlah → kekuasaan), 7 (migrasi).
- Detail di [Populasi](06-population-society.md).

### 3.7 Penipisan sumber daya & persaingan baru
- Cadangan fosil menipis → harga naik → transisi energi, atau perebutan. Penemuan/eksplorasi dapat menambah cadangan; sumber baru (helium-3, tambang asteroid) membuka rivalitas baru.
- Air tawar menjadi sumber konflik di krisis iklim; mineral strategis (litium, tanah jarang) penting di era baterai/elektronik/AI.
- Blok: 1 (cadangan), 2 (ekstraksi, pemakaian), 8 (harga), 6 (aksi respons), 7 (rute dagang).

### 3.8 Variasi teknologi masa depan
- 2000–2100: pohon teknologi realistis tetap. 2100–2500: urutan dan ketersediaan teknologi diacak oleh seed; terobosan acak, jalan buntu, teknologi yang hanya ada di sebagian dunia. **[USULAN]**
- Pohon procedural jauh ke depan BERHINGGA dan berakhir pada 2500: tidak ada riset baru setelah 2500. **[DISEPAKATI, D-105]**
- Teknologi berisiko (geoengineering, biotek, insiden AI) dapat berbalik.
- Teknologi baru otomatis membuat opsi hukum baru (misal kloning).
- Blok: 4 (teknologi = paket modifier), 2 (resep baru), 6 (aktor memilih riset), 7 (difusi), 8 (terobosan acak). Lihat [Riset](09-research-tech.md) dan [AI](10-ai-technology.md).

### 3.9 Budaya & identitas yang berubah
- Budaya/bahasa bergeser lewat kontak, migrasi, dan media; identitas regional baru dapat terbentuk; identitas lama memudar.
- Pengaruh: kebutuhan "identitas" kelompok, separatisme, persatuan, polarisasi.
- Blok: 7 (penyebaran budaya), 3 (kebutuhan identitas), 1 (stok identitas/bahasa per wilayah), 8.

### 3.10 Koloni antariksa (akhir game, 2200+)
- Bulan, Mars, orbit sebagai entitas/negara koloni baru dengan resep dan kebutuhan khas (oksigen, energi, transport). Mereka bisa menuntut otonomi/kemerdekaan, memiliki ekonomi dan perang sendiri. Koloni punya provinsinya sendiri (provinsi baru dari entitas koloni, D-100). Di UI seksi Koloni Antariksa baru muncul setelah teknologinya terbuka dan hanya menampilkan status (D-106).
- Jarak = sisi jaringan dengan latensi/biaya tinggi.
- Blok: 1, 2 (resep kehidupan/energi), 7 (jaringan antar-planet), 5 (kekuasaan koloni vs induk), 6.

### 3.11 Empat era **[USULAN]**
| Era | Tema | Perubahan aturan main (diekspresikan sebagai data) |
|---|---|---|
| **2000–2050 Globalisasi** | integrasi ekonomi, internet, kebangkitan blok baru | perdagangan terbuka, jaringan padat, AI tingkat awal |
| **2050–2150 Krisis iklim & energi** | iklim, transisi energi, perang sumber daya (air), otomasi | modifier iklim menguat, drone/otonom meluas, tekanan migrasi |
| **2150–2300 Pasca-nasional** | persatuan/pecah negara, AI tinggi, pergeseran Arah Negara | bobot kekuasaan baru (komputasi, data), entitas supranasional, robotika penuh |
| **2300–2500 Interplanetari** | koloni, sumber daya antariksa, jarak sebagai hambatan | koloni antariksa, perang orbital, helium-3, asteroid |

Era bukan sakelar kode. Era = **kumpulan modifier global dan data konten yang menjadi tersedia** (teknologi, hukum, sumber daya) yang aktif saat kondisi dunia (bukan sekadar tahun) terpenuhi; batas tahun nominal dapat bergeser per seed. Tahun sebagai pembatas hanya perkiraan; era "pasca-nasional" bisa tidak pernah terjadi di dunia tertentu.

### 3.12 Anti-snowball
Agar tidak ada negara yang menang selamanya (terutama dengan AI yang mempercepat riset):
- **Overextension**: wilayah luas → biaya kontrol, Stabilitas turun, logistik rawan.
- **Tingkat ekstrem Stabilitas** pada kekuatan besar: separatisme, perang saudara, atau negara runtuh dari dalam (sangat langka tetapi nyata; D-70).
- **Rotasi pemimpin**: pemimpin procedural dengan sifat berbeda dan agenda yang bisa gagal (tanpa pergantian rezim).
- **Perang saudara**: Militer terpecah (hanya tingkat ekstrem).
- **Difusi teknologi**: teknologi memiliki pelanggan/pesaing; yang tertinggal menyusul lebih murah.
- **Batas fisik AI**: chip dan energi membatasi percepatan riset.
- **Reaksi dunia**: koalisi, sanksi, perimbangan kekuatan (balancing terhadap adidaya, 3.16) muncul dari mesin keputusan aktor lain.
- Semua mekanisme ini adalah **konsekuensi blok yang sudah ada**, bukan "aturan penghukum pemenang" tersendiri. Bila di prototipe snowball tetap terjadi, tambahkan data/blok generik, bukan skrip. **[USULAN]**

### 3.13 Kronik otomatis (buku sejarah)
- Sistem mencatat kejadian penting sebagai entri bertanggal: "2087: Serikat Pasifik terbentuk…".
- **Kronik tidak membengkak [DISEPAKATI, D-135]:** entri lama diringkas menjadi bab per dekade; entri rinci hanya dipertahankan untuk masa terbaru.
- Sumber entri: event berpemicu angka, pergantian pemimpin dan agenda yang tercapai/gagal, lahir/runtuhnya negara, perang & perjanjian, terobosan teknologi, bencana, kebijakan penting. Teks dari template + fakta (aktor, tempat, sebab utama).
- Fungsi: warna naratif tanpa skrip, bukti emergent, alat debugging, dan daya tarik utama (pemain suka membaca sejarah alternatif sendiri).
- Kronik mencatat era dominasi ("Era adidaya Negara X, 2000–2060") dan pembentukan/pembubaran organisasi (3.16, 3.17).
- Kronik juga menjadi dasar "skor warisan" (3.14). Setiap entri menyimpan rujukan jejak sebab (lihat [Aktor & keputusan](11-actors-decisions.md) bagian penjelasan).
- Blok: 8 (template + pemicu), 6 (aktor yang terlibat), semua blok sebagai sumber fakta. Tier tahunan untuk ringkasan, mingguan untuk entri langsung.

### 3.14 Tujuan per era
- Karena sedikit pemain memainkan 500 tahun penuh, tiap era menawarkan tujuan/skenario sendiri (misal bertahan dari krisis iklim; pimpin transisi energi; jaga Stabilitas dan Arah Negara di era AI; mulai koloni).
- Tujuan = kondisi angka (data), dinilai di akhir era; memberi titik berhenti alami. **[USULAN]**
- **Ritme 500 tahun [DISEPAKATI, D-73]:** agenda pemimpin (jangka menengah), tujuan per era (jangka panjang), dan kronik otomatis sebagai **"skor warisan"** (ringkasan sejarah dan pencapaian bangsa) memberi rasa kemajuan tanpa siklus pemilu.


### 3.15 Event global **[DISEPAKATI, D-77]**

Kejadian yang menimpa banyak negara sekaligus, tetapi dampaknya berbeda per negara.

**Dua sumber.**
1. **Sebagian besar EMERGENT:** muncul saat angka dunia melewati ambang (CO₂ global, jaringan aliansi yang terkunci, utang dunia yang menumpuk, dsb.). Tidak ada jadwal; sejalan dengan prinsip event dipicu angka (3.2).
2. **Segelintir bencana alam acak** yang tak bisa dicegah (supervolcano, badai matahari, asteroid): satu-satunya yang murni acak, berbasis data, dan sangat langka.

**Kategori dan contoh.**
- **Penyakit:** pandemi procedural dengan daya tular dan keparahan berbeda; resistansi antibiotik; pandemi buatan. Menyebar lewat jaringan dagang dan perjalanan.
- **Perang:** perang dunia lewat rantai aliansi; perang nuklir → musim dingin nuklir; perlombaan senjata.
- **Lingkungan:** titik kritis iklim (runtuhnya lapisan es, kenaikan muka laut mendadak); kekeringan besar; gagal panen global; runtuhnya laut dan perikanan.
- **Alam (acak, sangat langka):** supervolcano → musim dingin vulkanik; badai matahari; asteroid.
- **Ekonomi:** krisis finansial global; guncangan harga minyak; kelangkaan cip.
- **Teknologi:** insiden AI; virus siber global; terobosan besar (mis. fusi ditemukan → minyak mendadak tak berharga).
- **Sosial:** gelombang migrasi massal; gelombang ideologi yang menyebar antarnegara.

**Dampak per negara** bergantung keterpaparan, kerentanan, dan kapasitas respons (kualitatif, tanpa rumus):
- Pandemi: hub dagang terinfeksi lebih dulu; negara dengan layanan kesehatan gratis dan rumah sakit kuat pulih lebih cepat.
- Kenaikan muka laut: negara pesisir dan pulau paling parah; dataran tinggi nyaris tak terkena.
- Badai matahari: negara yang PALING bergantung pada AI/elektronik paling lumpuh. Teknologi tinggi tidak selalu aman (semangat D-65).
- Gagal panen global: importir pangan kelaparan, eksportir pangan untung.

**Kerusakan dan pemulihan [DISEPAKATI, D-137].** Bencana (gempa, tsunami, letusan, banjir, badai, dan sejenisnya) menciptakan STOK KERUSAKAN pada provinsi terkena, bukan sekadar pengurang sesaat: bangunan/perumahan, infrastruktur, kapasitas produksi, lahan (abu, garam tsunami, hangus). Alur awal → puncak → pemulihan di bawah kini dimodelkan: pemulihan = resep rekonstruksi (bahan + pekerja + uang, [05](05-economy-resources.md) 3.15) ditambah pemulihan alami (abu vulkanik merusak panen lalu menyuburkan tanah bertahun-tahun kemudian; hutan hangus tumbuh kembali). Negara lain dapat mengirim bantuan lewat mesin keputusan, tanpa kewajiban. Pemain mendapat pop-up tiga pilihan (bangun cepat berutang / bertahap / minta bantuan asing), selanjutnya otomatis; tanpa tuas permanen (D-66).

**Alur.** Awal → puncak → pemulihan, berlangsung bulan sampai tahun. Pemain mendapat pop-up dengan 2–3 pilihan (D-73). Contoh pandemi: lockdown (ekonomi terpukul, korban sedikit) / tutup perbatasan (dagang terputus) / biarkan menyebar (ekonomi jalan, korban banyak).

**Kerja sama global.** Negara bisa menyatukan upaya (riset vaksin bersama, perjanjian iklim). Dinamika penumpang gratis: yang tak berkontribusi tetap menikmati hasil, sehingga timbul ketegangan diplomatik. Kerja sama biasanya berjalan lewat organisasi internasional jenis badan kerja sama kesehatan/iklim ([11](11-actors-decisions.md) 3.12, D-84); anggota yang membayar dan yang menumpang terlihat dari kontribusi. Cadangan nasional ([05](05-economy-resources.md) 3.13, D-80) menentukan seberapa lama suatu negara bertahan saat event global memutus pasokan.

**Rantai contoh.** CO₂ global tinggi → titik kritis lapisan es → muka laut naik → kota pesisir tenggelam → gelombang pengungsi → tetangga menutup perbatasan → hubungan memburuk → rebutan lahan subur → perang.

**Blok.** 1 (stok dunia: CO₂, utang), 4 (modifier akibat, per negara), 5 (kapasitas respons), 6 (pilihan pemain dan respons NPC), 7 (penyebaran pandemi, ideologi, pengungsi), 8 (ambang dan peluang bencana acak). Tidak ada sistem baru; event global adalah event 3.2 dengan cakupan dunia.

### 3.16 Peringkat kekuatan dan pergantian adidaya **[DISEPAKATI, D-85]**

**Peringkat.** Tiap negara punya peringkat kekuatan nasional yang disusun secara kualitatif (tanpa rumus) dari: ekonomi, militer, teknologi, pengaruh diplomatik/soft power, stabilitas, dan populasi. Pemain melihat peringkat per kategori dan keseluruhan, serta grafik sejarah 500 tahun: "siapa adidaya per dekade".

**Tingkat status.** Adidaya, Kekuatan Besar, Kekuatan Regional, Negara Kecil.

**Efek status.**
- Adidaya punya pengaruh lebih di organisasi internasional ([11](11-actors-decisions.md) 3.12) dan menarik sekutu.
- Tetapi memicu **balancing** (pihak lain beraliansi melawannya) dan **overstretch**: biaya komitmen global (pangkalan, jaminan pertahanan, bantuan) menggerus anggaran dan Stabilitas.

**Pergantian adidaya EMERGENT, tidak diskrip.** Pendorongnya adalah akibat block yang sudah ada:
- overextension dan stabilitas (anti-snowball, 3.12; D-70);
- demografi (penuaan, 3.6);
- difusi teknologi (pengikut meneliti lebih murah sehingga mengejar);
- deplesi sumber daya (3.7) dan iklim (3.5);
- event global (3.15, D-77);
- kekuatan baru yang naik.

**Ketegangan penantang vs mapan.** Saat selisih menyempit, mesin keputusan menilai ancaman ([11](11-actors-decisions.md) 3.12) sehingga hubungan memburuk dan balancing menguat; perang besar tidak dijadwalkan, hanya menjadi lebih mungkin.

**Kronik dan warisan.** Kronik mencatat era dominasi ("Era adidaya Negara X, 2000–2060"); tahun yang dihabiskan di puncak masuk skor warisan (3.14, D-73).

Dibangun dari block yang sama: stok (ekonomi, militer, teknologi, populasi sebagai masukan), kekuasaan/kebutuhan (stabilitas), jaringan (pengaruh), aktor (balancing, persepsi ancaman). Peringkat hanya laporan hasil hitungan, bukan penggerak; tidak ada aturan "adidaya harus jatuh".

### 3.17 Organisasi internasional: pembentukan dan pembubaran **[DISEPAKATI, D-84]**

- Organisasi lahir dari kepentingan bersama yang dinilai mesin keputusan: pakta air saat krisis air, blok dagang di era globalisasi, aliansi saat ancaman bersama, badan kesehatan setelah pandemi (3.15). Pemain juga bisa mendirikannya dengan negara undangan.
- Organisasi meluas saat calon anggota menilai manfaat melebihi biaya kedaulatan; pecah saat kepentingan anggota menyimpang (kartel dikhianati, blok terbelah krisis utang); bubar saat tujuannya hilang atau anggotanya terlalu sedikit; blok ekonomi dapat melangkah sampai persatuan politik penuh (3.4).
- Pengaruh dalam organisasi mengikuti ekonomi, kontribusi, dan kekuatan anggota (3.16). Keanggotaan adalah tautan dengan atribut ([04](04-world-data-2000.md) 3.7 untuk data awal).
- Nama organisasi yang lahir kemudian dibuat generik/procedural (D-88); organisasi nyata awal 2000 memakai nama aslinya, kecuali lembaga pemberi pinjaman yang tetap fiktif.
- Semua dicatat kronik (3.13). Tidak ada sistem baru: aktor + jaringan + modifier.

### 3.18 Akhir permainan **[DISEPAKATI, D-105]**
- **Mencapai 2500:** layar akhir menampilkan kronik, skor warisan, dan posisi pemain dalam peringkat kekuatan (3.16). Pemain boleh melanjutkan; dunia terus berjalan tetapi tidak ada riset baru (pohon berhingga, 3.8).
- **Game over:** negara pemain dianeksasi atau runtuh (3.4) mengakhiri permainan; layar game over menampilkan kronik dan skor warisan sampai saat itu. Tidak ada perpindahan ke negara pengganti.
- **Tanpa kemenangan dini:** tidak ada kondisi "satukan dunia" atau menang lain; persatuan dunia (3.4) tetap hanya konsekuensi emergent. Satu-satunya penilaian adalah skor warisan dan kronik (3.13, 3.14).
- Skor warisan tanpa rumus di dokumen ini; dibahas setelah prototipe.

### 3.19 Landmark procedural dan pilihan 1 dari 3 **[DISEPAKATI, D-131]**

- Landmark/megaproyek masa depan (bendungan raksasa, elevator antariksa, pusat data raksasa, dan sejenisnya) dibangkitkan dari kit bagian: alas/plinth, badan, mahkota, ornamen, proporsi. Masukan: budaya/gaya negara, tingkat teknologi, dan seed (deterministik, jadi save/load dan replay konsisten). Konten kit adalah data, bukan kode (menambah bagian = menambah data).
- Saat landmark/megaproyek selesai, pemain memilih 1 dari 3 rancangan hasil bangkitan dengan satu ketukan (pola sama dengan arah rancangan riset, D-76; selaras D-66). AI memilih lewat mesin keputusan biasa. Penempatan UI "pilih 1 dari 3" **[USULAN]**: pilihan kejadian, bukan kontrol permanen baru.
- Muncul di peta hanya bila megaproyek benar-benar selesai (D-130); bisa rusak/runtuh karena perang atau bencana dan masuk kronik (D-120). Landmark nyata 2000 tetap model stilisasi buatan tangan.
- Blok: 2 (megaproyek = resep/proyek), 4 (teknologi), 6 (aktor memilih), 8 (seed). Lihat [ui/01-menus](../ui/01-menus.md) 10.2.3.

## 4. Bagaimana dibangun dari building block

Ringkasan pemetaan semua unsur (bagian terpenting dokumen ini):

| Unsur masa depan | 1 Stok | 2 Resep | 3 Kebutuhan | 4 Modifier | 5 Kekuasaan | 6 Aktor | 7 Jaringan | 8 Harga/Prob. |
|---|---|---|---|---|---|---|---|---|
| Rotasi pemimpin, sifat, agenda | progres agenda | – | kepuasan | sifat | – | pemimpin | – | acak rotasi |
| Event (termasuk global, 3.15) | dampak stok | akibat | pemicu | akibat | pemicu | respons | penularan | pemicu utama |
| Negara baru | pangsa wilayah, stok | – | identitas | – | pecah | negara baru | budaya | peluang |
| Keruntuhan/persatuan | – | – | keamanan, identitas | – | utama | utama | aliansi | – |
| Iklim | CO₂, suhu, laut | emisi, serapan | pangan, keamanan | panen, pesisir | – | kebijakan | migrasi | bencana |
| Demografi | penduduk per usia | lahir/mati | utama | – | jumlah | – | migrasi | – |
| Penipisan sumber daya | cadangan | ekstraksi | energi | – | – | respons | rute dagang | harga |
| Teknologi masa depan | pengetahuan | resep baru | – | utama | – | riset | difusi | terobosan |
| Budaya & identitas | – | – | identitas | – | – | – | utama | – |
| Koloni antariksa | koloni | hidup | – | – | otonomi | koloni | latensi | – |
| Era | – | – | – | utama | – | – | – | pemicu |
| Anti-snowball | – | – | – | – | utama | respons | difusi | – |
| Peringkat kekuatan dan adidaya (3.16) | masukan ekonomi, militer, populasi | – | stabilitas | status memodifikasi pengaruh | pengaruh dalam organisasi | balancing, persepsi ancaman | aliansi | – |
| Organisasi internasional (3.17) | dana kontribusi | – | kepentingan bersama | bonus dagang, biaya kedaulatan | bobot anggota | organisasi | keanggotaan | – |
| Kronik | – | – | – | – | – | – | – | template |

Aturan: bila ingin menambah unsur masa depan baru, tentukan dulu sel mana dalam tabel ini yang terlibat; jika tidak ada sel yang terlibat berarti unsur itu bukan komposisi blok dan perlu dirancang ulang.

Aset peta per event (D-155): event, terutama yang terlihat dari udara (perang, bencana alam, wabah, krisis energi, insiden masa depan), membawa pemetaan ke efek peta sementara beranimasi di data (JSON). Efek muncul dari kondisi angka yang memicu event dan hilang bersama kondisinya; event baru berarti data pemetaan baru. Hanya presentasi, tanpa mekanik baru (D-155).

## 5. Keterhubungan dengan sistem lain
- Event global (3.15) menyentuh [Ekonomi](05-economy-resources.md) (dagang, harga), [Populasi](06-population-society.md) (pandemi, migrasi), [Perang](08-war.md) (rantai aliansi, nuklir), [AI](10-ai-technology.md) (insiden, badai matahari), [Aktor](11-actors-decisions.md) (pilihan pemain dan respons NPC).
- Peringkat kekuatan (3.16) memakai data [Ekonomi](05-economy-resources.md), [Perang](08-war.md), [Riset](09-research-tech.md), [Populasi](06-population-society.md); organisasi (3.17) dan cadangan nasional ([Ekonomi](05-economy-resources.md) 3.13) membentuk cara dunia menghadapi event global.
- [Dunia 2000](04-world-data-2000.md): kondisi awal yang menyimpang.
- [Ekonomi](05-economy-resources.md), [Populasi](06-population-society.md), [Politik & hukum](07-politics-law.md): sumber kondisi pemicu event.
- [Perang](08-war.md): perang saudara, koloni, nuklir → iklim.
- [Riset](09-research-tech.md) dan [AI](10-ai-technology.md): variasi teknologi, risiko, anti-snowball.
- [Aktor & keputusan](11-actors-decisions.md): pemimpin (sifat, agenda)/negara baru; penjelasan sebab.
- [Waktu](03-time.md): tier, seed, kronik.

## 6. Perubahan jangka panjang 2000→2500
Dokumen ini *adalah* perubahan jangka panjang. Ringkas alur umum (bukan prediksi pasti, tergantung seed): globalisasi → tekanan iklim/energi/otomasi → pergeseran identitas dan bentuk negara → ekspansi ke antariksa. Setiap dunia dapat melenceng (misal tanpa krisis iklim berat, atau dengan perang besar lebih awal).

## 7. Masuk prototipe?
- **Masuk**: event berpemicu angka dengan beberapa template, rotasi pemimpin dengan sifat dan agenda sederhana, satu rantai iklim kecil (CO₂→suhu→panen), demografi minimal, kronik teks sederhana, seed.
- **Ditunda**: separatisme dan negara baru (sesuai 13), nama & bendera procedural, persatuan lanjut, variasi teknologi 2100–2500, koloni antariksa, era dan tujuan per era, budaya & identitas penuh, anti-snowball tuning, pemimpin procedural lengkap.

## 8. Pertanyaan terbuka
- Pemimpin procedural dari awal (pengguna belum menjawab).
- Bagaimana grafik sejarah peringkat dan tingkat status ditampilkan tanpa membuat pemain terpaku pada satu angka?
- Risiko AI: realistis saja atau sci-fi di akhir game (belum diputuskan).
- Seberapa banyak template event naratif dan siapa yang menulisnya; bahasa kronik (bagaimana mempertahankan Bahasa Indonesia/varian lain).
- Apakah era diaktifkan oleh tahun atau kondisi dunia (diusulkan kondisi).
- Cara generator nama/bendera memastikan tidak menyerupai bendera nyata dan tetap netral.
- Seberapa banyak perubahan peta yang dapat dirender (perbatasan dinamis) — provinsi ada (D-96), jadi perbatasan dinamis = perubahan kepemilikan provinsi dan daftar negara.
- Bagaimana tujuan per era dinilai dan diberi penghargaan.
- Apakah snowball benar-benar tercegah oleh blok yang ada — dibuktikan di prototipe.
