# 05 — Ekonomi & Sumber Daya

Tujuan dokumen: menjelaskan sistem sumber daya, sektor ekonomi, perdagangan, keuangan negara, bank sentral, siklus bisnis, dan pergeseran ekonomi jangka panjang, sebagai kombinasi stok + resep + harga + jaringan, bukan aturan khusus.

Status: Draft konsep — belum ada kalkulasi, tanpa rumus dan tanpa angka yang akan disetel.

Dokumen terkait: [Vision](00-vision.md) · [Keputusan](01-decisions.md) · [Building blocks](02-building-blocks.md) · [Waktu](03-time.md) · [Data dunia 2000](04-world-data-2000.md) · [Populasi & masyarakat](06-population-society.md) · [Politik & hukum](07-politics-law.md) · [Perang](08-war.md) · [Riset & teknologi](09-research-tech.md) · [AI sebagai teknologi](10-ai-technology.md) · [Aktor & keputusan](11-actors-decisions.md) · [Masa depan procedural](12-procedural-future.md) · [Rencana prototipe](13-prototype-plan.md)

---

## 1. Tujuan

- Ekonomi adalah penggerak hampir semua yang lain: perang dipicu kelangkaan, keruntuhan stabilitas dipicu pengangguran dan harga, kebijakan dipicu tekanan ekonomi, teknologi mengubah siapa yang bekerja.
- Ekonomi harus cukup kaya agar krisis, resesi, dan pergeseran struktur muncul sendiri selama 500 tahun, tetapi cukup sederhana agar bisa disimulasikan ~190 negara pada tick mingguan/bulanan.
- Ekonomi harus bisa menjelaskan dirinya: pemain melihat "kenapa harga naik" sebagai rantai sebab, bukan angka yang muncul dari kotak hitam.

## 2. Ide utama

**Ekonomi bukan modul dengan aturan sendiri; ia hanyalah stok yang diubah resep, dihargai pasar, dan dihubungkan jaringan.**
- Stok: uang, utang, bahan baku, pangan, energi, barang, modal pabrik, pekerja, cadangan sumber daya.
- Resep: pertanian, tambang, pembangkit listrik, pabrik, jasa, riset, militer; masing-masing mengubah input menjadi output tiap tick.
- Harga: harga tiap barang muncul dari penawaran vs permintaan (building block 8). Inflasi muncul dari uang beredar vs barang.
- Jaringan: jalur dagang, blok, blokade, sanksi, dan penularan krisis keuangan adalah penyebaran lewat tautan (building block 7).
- GDP **tidak** dimasukkan sebagai angka; GDP adalah **jumlah output sektor**, sekadar laporan. **[USULAN]**

Tingkat abstraksi: **sektor**, bukan per-barang. **[USULAN, belum dikonfirmasi pengguna]** Alasan: 190 negara × ribuan barang × 26.000 tick tidak masuk akal; sektor cukup untuk memunculkan pergeseran struktur (pertanian → industri → jasa → otomatisasi).

## 3. Konsep & elemen

### 3.1 Sumber daya

Kategori **[USULAN]**:
- **Energi fosil:** minyak, gas, batu bara. Menyusut seiring ekstraksi; harga naik saat cadangan mudah habis; akhirnya ditinggalkan (sumber tidak ekonomis).
- **Energi lain:** uranium; potensi tenaga surya, angin, air menurut geografi (ini bukan stok yang habis, melainkan kapasitas per negara yang dibatasi lahan dan teknologi).
- **Mineral industri:** besi, tembaga, bauksit.
- **Mineral strategis:** litium, nikel, tanah jarang; pentingnya naik di era baterai dan elektronik, sehingga rantai pasok dan geopolitik berubah.
- **Pangan:** biji-bijian/beras, ternak, ikan. Terpengaruh iklim dan air.
- **Air tawar:** menjadi sumber konflik saat krisis iklim.
- **Masa depan:** helium-3 dan tambang asteroid (kira-kira 2200+), tersedia lewat teknologi, bukan sejak awal.

Cadangan:
- Setiap negara punya cadangan per sumber daya sebagai stok (D-90) yang berkurang lewat resep ekstraksi. Secara geografis cadangan tersebar di provinsi sebagai pangsa (D-97), sehingga pangsa itu bisa berpindah tangan lewat pendudukan atau perjanjian damai; perhitungan tetap per negara.
- Eksplorasi/teknologi dapat menambah cadangan yang bisa diambil (cadangan "terbukti" bukan kebenaran mutlak).
- Deplesi memunculkan dinamika: harga naik → mendorong riset energi alternatif, impor, atau perebutan wilayah penghasil di negara lain (contoh emergensi di bagian 4).

Harga global:
- Setiap sumber daya punya harga global dari total penawaran dan permintaan dunia (dengan kendala logistik/jaringan).
- Harga adalah sinyal bagi mesin keputusan aktor: mengimpor, mengebor lebih banyak, berinvestasi alternatif, atau berperang.

### 3.2 Sektor ekonomi

Sektor **[USULAN]**: pertanian, pertambangan, energi, manufaktur (ringan, berat, teknologi tinggi), konstruksi, jasa (ritel, keuangan, pariwisata), teknologi/digital, pemerintahan.

Setiap sektor mempunyai:
- Input: pekerja (dengan tingkat keahlian), modal, bahan baku/energi dari sektor lain, kadang sumber daya langsung.
- Output: barang atau jasa yang menjadi input sektor lain atau dikonsumsi kelompok sosial.
- Produktivitas: dipengaruhi teknologi (modifier), pendidikan, infrastruktur, dan kualitas institusi.
- Kapasitas: stok modal yang diinvestasikan atau menyusut.

Ketergantungan antar sektor:
- Energi menopang hampir semua; manufaktur memerlukan energi + mineral + pekerja; jasa digital memerlukan komputasi (data center ← cip + energi).
- Pusat data adalah konsumen listrik besar **[DISEPAKATI, D-74]**: banyak pusat data menaikkan permintaan listrik → harga listrik naik bagi rakyat dan pabrik → kepuasan turun, dan CO₂ naik bila pembangkitnya fosil; pusat data juga butuh air pendingin ([10](10-ai-technology.md)).
- Input hilang → output turun atau harus diimpor (dengan harga lebih tinggi). Tidak ada aturan "jika kekurangan minyak maka resesi"; resesi tampak karena output turun dan harga naik.

GDP sebagai penjumlahan:
- GDP hanyalah penjumlahan output sektor dalam satuan nilai tertentu. Dipakai untuk laporan dan perbandingan, dan sebagai bahan kalibrasi terhadap data nyata ([04](04-world-data-2000.md)).
- Pangsa sektor awal 2000 berasal dari data nyata (World Bank), lalu dibiarkan bergeser sendiri.

**Kualitas produksi sipil [DISEPAKATI, D-118]:** tiap sektor sipil punya beberapa tingkat kualitas (nama kerja massal ... premium), memakai mekanisme generik yang sama dengan D-117: tingkat = varian resep (bahan, waktu, hasil) + paket modifier (keawetan stok hasil, nilai jual/ekspor, syarat pekerja terdidik). Contoh: barang industri massal (murah, banyak, cepat aus, harga ekspor rendah) vs premium (mahal, awet, nilai ekspor tinggi, disukai kelas menengah dan elite, butuh pekerja terdidik); pertanian (hasil maksimum vs ketahanan/mutu); infrastruktur dan perumahan (cepat-murah-berumur pendek vs lambat-mahal-awet); energi (murah-cepat-berpolusi vs efisien-bersih-mahal).
- Pemilih: produsen, otomatis, dari daya beli rumah tangga, harga, dan tenaga kerja terdidik yang tersedia (blok 8). Negara miskin condong massal, negara kaya bergeser ke premium; emergent, tanpa skrip.
- Pemain hanya memengaruhi tidak langsung lewat pendidikan, subsidi, dan pajak, ditambah SATU tuas nasional "Standar mutu nasional" (longgar ↔ ketat): ketat menaikkan lantai kualitas (lebih aman dan awet, reputasi ekspor naik, harga naik sehingga biaya hidup naik); longgar = lebih murah, biaya hidup turun, nilai ekspor turun. Tuas per sektor (opsi B) ditolak: terlalu banyak tombol (D-66).
- Terhubung: biaya hidup dan taraf hidup (D-115), nilai ekspor di perdagangan (3.12), pendidikan menentukan pasokan tenaga terdidik. Militer tetap tuas langsung (D-117, [08](08-war.md)) karena negara pembelinya. Prototipe konsol: tidak wajib; fase lanjut.

### 3.3 Perdagangan, blokade, sanksi

- **Rincian perdagangan sederhana ada di 3.12 [DISEPAKATI, D-78].**
- **Perdagangan berjalan otomatis lewat pasar [DISEPAKATI, D-68]:** ekspor/impor terjadi karena perbedaan harga dan kelangkaan, dihitung di bawah kap (aktor/perusahaan mengevaluasi impor vs produksi sendiri). Pemain hanya menetapkan **tarif, perjanjian dagang, dan sanksi**; ia tidak memesan kargo.
- Jalur dagang adalah tautan jaringan (sea zone, rute darat, pipa, kabel); setiap tautan punya kapasitas dan biaya.
- **Perjanjian dagang, tarif, blok:** modifier pada biaya tautan dan akses; blok adalah kumpulan tautan dengan bobot khusus.
- **Blokade:** ketika perang atau tindakan militer memotong tautan laut, aliran barang turun, sehingga harga naik di pihak yang diblokade dan pihak lain mencari rute baru. Terhubung ke [08](08-war.md).
- **Sanksi:** tindakan politik yang menaikkan biaya atau menutup tautan tertentu terhadap sasaran. Efeknya muncul lewat harga dan kelangkaan, bukan skrip "negara X lemah".

- **Tuas tekanan berbiaya hubungan [DISEPAKATI, D-126]:** sanksi, embargo, larangan ekspor, dan tarif tinggi sah dipakai memanipulasi harga dan menekan negara lain (pemain dan AI), tetapi tiap tindakan menurunkan hubungan bilateral sasaran terhadap pelaku (tautan jaringan, blok 7); hubungan pulih pelan dan perdagangan menaikkannya sedikit. Hubungan buruk menaikkan ongkos dagang antar keduanya; sasaran menilai pembalasan (sanksi atau tarif balik) lewat mesin keputusan biasa tanpa aturan "balas" tulisan tangan; pada tingkat bermusuhan, hubungan buruk + kebutuhan sumber daya menjadi motif perang ([08](08-war.md)). Reputasi di mata negara lain bisa ikut turun bila sering memakai sanksi **[USULAN]**. Kronik mencatat perubahan pita hubungan beserta sebabnya.
- Ketergantungan: negara yang mengimpor pangan/energi dalam jumlah besar rentan terhadap gangguan jalur, dan itu terlihat pada kepuasan kelompok sosialnya.
- Investasi asing: aliran modal antarnegara, tertarik oleh stabilitas dan imbal hasil; lari saat krisis (penularan, lihat 3.6).

### 3.4 Keuangan negara

Pendapatan **[USULAN]**: pajak penghasilan, pajak korporasi, pajak pertambahan nilai/konsumsi, bea masuk, royalti sumber daya, dan penghasilan BUMN/aset negara.

Belanja: kesehatan, pendidikan, militer, infrastruktur, subsidi, pensiun/kesejahteraan, riset, dan bunga utang.

**Anggaran = pilihan tingkat [DISEPAKATI, D-67; bentuk slider DIGANTI oleh D-124]:** pemain memilih tingkat (Sangat rendah ... Sangat tinggi) per kategori belanja; arti numerik tingkat ada di data; perubahan berlaku langsung setelah Terapkan. Tidak ada persetujuan anggaran tahunan dan tidak ada negosiasi parlemen.

Defisit dan utang (tampilan sederhana, hitungan dalam; D-68, D-75):
- Selisih antara pendapatan dan belanja otomatis dibiayai utang (atau berkurangnya cadangan); pemain tidak mengelola obligasi atau pinjaman satu per satu.
- Utang menimbulkan bunga yang menjadi pos belanja berikutnya; spiral utang bisa terjadi tanpa aturan khusus.
- Pemain melihat **satu indikator kepercayaan pemberi pinjaman**; bunga mengikuti otomatis. Rasio utang terhadap output, riwayat inflasi, dan stabilitas menggerakkan kepercayaan: turun → suku bunga yang diminta naik → bunga lebih berat.
- **Krisis utang** muncul ketika kepercayaan runtuh sehingga negara tidak mampu menerbitkan utang baru dengan bunga wajar. HANYA saat itu opsi penghematan, cetak uang, restrukturisasi, dan default muncul sebagai pilihan (3.11).

Defisit dan surplus, lebih rinci **[DISEPAKATI, D-75]**:
- **Surplus** dipakai membayar utang, menambah cadangan, atau mengisi dana kekayaan negara.
- **Defisit untuk investasi** (infrastruktur, pendidikan, riset) bisa membayar dirinya sendiri lewat pertumbuhan di masa depan. **Defisit untuk konsumsi** (misalnya subsidi BBM permanen) hanya menumpuk utang.
- **Defisit stimulus saat resesi** membantu pemulihan; **defisit saat boom** memicu inflasi.
- **Defisit yang muncul tanpa keputusan pemain:** resesi (penerimaan pajak turun, tunjangan pengangguran naik); penuaan (pensiun dan kesehatan naik, pembayar pajak berkurang → defisit struktural); eksportir minyak saat harga minyak jatuh; belanja perang.
- **Penasihat menteri keuangan** memperingatkan arah defisit dan apa penyebabnya (D-46, [11](11-actors-decisions.md)).

Kapasitas negara dan korupsi (dari [07](07-politics-law.md)): tidak semua anggaran sampai ke tujuan; selisihnya "bocor" (pemimpin dengan sifat Korup menambah kebocoran). Pajak yang bisa dipungut juga bergantung kapasitas negara dan Stabilitas (kebocoran pajak naik saat Stabilitas turun).

Tarik-menarik kelompok: tiap pos anggaran adalah kebutuhan kelompok tertentu (pensiun dan kesehatan → Pekerja dan Kelas menengah, pendidikan → Kelas menengah, militer → Militer, subsidi → Pekerja). Tingkat yang diturunkan menurunkan kepuasan kelompok terkait dan, bila kelompok itu berkuasa, Stabilitas.

### 3.5 Bank sentral, uang, inflasi

- Bank sentral bekerja otomatis di bawah kap sebagai aktor dengan alat: suku bunga kebijakan, cadangan. Pemain tidak mengelolanya; **pencetakan uang menjadi opsi pemain hanya saat krisis utang** (D-68).
- Inflasi bukan variabel yang dikarang; ia hasil rasio antara uang yang beredar dan barang yang tersedia. Pencetakan uang (opsi krisis) untuk menutup defisit memperbesar uang tanpa menambah barang → harga naik.
- Suku bunga mempengaruhi biaya pinjaman → investasi, konsumsi, utang negara, dan arus modal.
- Kepercayaan terhadap mata uang adalah stok (hasil riwayat inflasi, utang, stabilitas); runtuhnya kepercayaan dapat memicu pelarian modal.
- Nilai tukar muncul dari penawaran/permintaan mata uang lewat perdagangan dan modal.

### 3.6 Siklus bisnis dan penularan

- Siklus naik-turun muncul dari umpan balik: investasi berlebih → kelebihan kapasitas → penurunan harga → kerugian → pengurangan pekerja → permintaan turun → ... Tidak ada "event resesi" yang dijadwalkan.
- Gelembung: harga aset/sektor naik karena ekspektasi, lalu koreksi tajam. Dimodelkan sebagai stok aset dengan harga yang dipengaruhi ekspektasi.
- **Penularan krisis keuangan** lewat jaringan: negara yang terhubung kuat lewat dagang atau utang menerima tekanan saat mitranya jatuh (mekanisme sebar yang sama dengan pandemi/difusi teknologi).
- Krisis dapat diperkuat atau diredam oleh kebijakan (stimulus, bantuan, penyelamatan bank); itu semua tindakan aktor yang dievaluasi mesin keputusan.

### 3.7 Pengangguran dan ketimpangan

- Pengangguran: selisih antara pekerja yang tersedia dan kebutuhan resep sektor. Bukan variabel yang diatur langsung.
- "Pekerjaan" adalah kebutuhan kelompok sosial; kekurangan lapangan kerja menurunkan kepuasan (lihat [06](06-population-society.md)).
- Ketimpangan: distribusi stok uang/modal antara kelompok sosial. Muncul dari kepemilikan modal, upah, pajak, dan transfer. Ukuran seperti Gini hanya laporan, bukan input.
- Ketimpangan tinggi tidak langsung meruntuhkan negara; ia berdampak lewat kepuasan kelompok dan bobot kekuasaan mereka (Stabilitas).
- **Pendapatan dan konsumsi rumah tangga [DISEPAKATI, D-115]:** pendapatan rumah tangga (upah, transfer, hasil modal, dikurangi pajak) pertama-tama dipakai untuk kebutuhan pokok (pangan, energi; daftar pokok = data) pada harga pasar; porsinya adalah **biaya hidup**. Sisa pendapatan dibelanjakan untuk konsumsi lain, yang menjadi permintaan sektor barang/jasa dan dasar **taraf hidup** ([06](06-population-society.md) 3.3). Harga pangan/energi naik (termasuk lewat dagang, sanksi, embargo) → biaya hidup naik → sisa untuk konsumsi lain turun → permintaan dan taraf hidup turun; biaya hidup tinggi juga menekan kelahiran ([06](06-population-society.md) 3.1). Semua dihitung dari stok dan harga yang ada, bukan aturan tambahan.

### 3.8 Pergeseran jangka panjang 2000→2500

Lihat bagian 6.

### 3.9 Tuas kebijakan ekonomi **[DISEPAKATI, D-60]**

Tuas yang dipegang pemain (semuanya kebijakan = paket modifier, lihat [07](07-politics-law.md) 3.13):
- **Pajak:** tarif pajak penghasilan, pajak korporasi, PPN/konsumsi, dan bea masuk impor (tarif).
- **Upah minimum:** dinaikkan, diturunkan, atau dihapus.
- **Hukum perburuhan:** kemudahan memecat, hak mogok, jam kerja.
- **Gaji ASN dan militer:** satu-satunya upah yang ditetapkan langsung. Memotongnya menghemat anggaran tetapi memarahkan pegawai negeri dan Militer, sehingga Stabilitas dan efisiensi militer turun (kekuasaan Militer, block 5).
- **Kebijakan darurat:** pembekuan upah dan kontrol harga untuk krisis atau ekonomi komando.
- **Upah pasar tidak ditetapkan langsung.** Upah = harga tenaga kerja dari penawaran vs permintaan (block 8). Pemain hanya memengaruhinya tak langsung lewat upah minimum, pajak, pendidikan, imigrasi, otomasi, dan sejenisnya.

Rantai sebab contoh (emergen, bukan aturan; tanpa angka):
- **Pajak naik** → penerimaan negara naik → pendapatan yang bisa dibelanjakan turun → konsumsi turun → kelompok yang paling kena pajak tidak puas; pajak korporasi terlalu tinggi → Elite/bisnis tidak puas, modal lari ke luar negeri.
- **Upah minimum naik** → Pekerja senang → biaya pabrik naik → perekrutan turun → pengangguran bisa naik → inflasi → otomasi/robot makin menarik bagi pemilik pabrik (lihat [10](10-ai-technology.md)).
- **Upah minimum turun** → produksi lebih murah → ekspor lebih kompetitif → investor datang → Pekerja tidak puas → produktivitas turun dan Stabilitas turun.
- Tidak ada opsi yang selalu benar; hasilnya bergantung pada keadaan negara (prinsip tanpa strategi dominan, D-65).
**Trade-off pajak penghasilan vs pajak konsumsi [DISEPAKATI, D-122]** (emergen, tanpa aturan khusus):
- Pajak penghasilan dan korporasi mengurangi tabungan rumah tangga dan perusahaan → modal berkurang → lapangan kerja berkurang. Pemungutannya bergantung pada pangsa ekonomi informal dan kapasitas negara: negara miskin memungutnya buruk (penghindaran), sehingga penerimaan nyata jauh di bawah tarif.
- Pajak penghasilan/korporasi tinggi memarahkan Elite/bisnis dan memicu pelarian modal.
- Pajak konsumsi sulit dihindari dan penerimaannya lebih stabil saat resesi. Ia juga mengenai barang impor: melindungi produsen domestik dan memengaruhi neraca dagang. Sifatnya regresif: menaikkan biaya hidup dan paling memukul warga miskin (D-115).
- Hasil emergen yang diharapkan: negara miskin dengan ekonomi informal besar condong ke pajak konsumsi, negara kaya bisa memakai pajak penghasilan; tidak ada pajak yang selalu menang (D-65). Terhubung ke D-60.
- Pemain boleh mengubah banyak tingkat tuas lalu menekan satu Terapkan; NPC memakai paket kebijakan (D-123, [11](11-actors-decisions.md) 3.7).

### 3.10 Subsidi dan stimulus **[DISEPAKATI, D-62]**

**Subsidi konsumen** (BBM, listrik, pangan): harga murah dan rakyat senang; tetapi anggaran membengkak, konsumsi boros, dan sangat sulit dicabut karena pencabutan bisa menjatuhkan Stabilitas tajam (kelompok yang terbiasa harga murah menilai kenyataan jauh di bawah harapan, lihat harapan di [06](06-population-society.md)).

**Subsidi dan stimulus ekonomi:**
- Subsidi sektor: pertanian, industri, cip, energi terbarukan.
- Belanja stimulus dan proyek infrastruktur.
- Potong pajak.
- Kredit murah / suku bunga rendah (bank sentral, 3.5).
- Penyelamatan (bailout) bank dan perusahaan: mencegah penularan krisis (3.6) tetapi bisa memarahkan rakyat.
- BUMN dan nasionalisasi.

**Cara kerjanya di simulasi [USULAN, D-167]:**
- Subsidi konsumen menurunkan harga yang dibayar warga; selisihnya dibayar anggaran. Kontrol harga menurunkan harga yang sama, tetapi selisihnya ditanggung penjual, jadi laba dan investasi turun dan produksi makin berat.
- Warga terbiasa dengan harga murah pelan-pelan. Saat subsidi dicabut, kebiasaan itu hilang lebih lambat daripada tumbuhnya, sehingga standar hidup terasa lebih rendah untuk sementara.
- Subsidi sektor mengurangi pekerja yang dibutuhkan per barang dan menambah hasil sektor itu, dibayar anggaran. Untuk energi bersih yang turun adalah emisi, sedangkan pembangkit butuh pekerja lebih banyak.
- Dorongan stimulus dibagi oleh kelesuan ekonomi (pengangguran di atas kebiasaan dan output di bawah tren). Bagian yang bertemu kelesuan menambah produksi, sisanya menaikkan harga.
- Kredit murah menambah modal, menggerus tabungan warga, dan lama-lama menurunkan efisiensi pabrik.
- Kepemilikan negara menyetor laba ke anggaran dan membuat kerja lebih aman, tetapi efisiensi turun, investasi swasta turun, dan kebocoran naik.
- Semua efek dihitung dari tingkat awal negara itu di tahun 2000, bukan dari nol.

Rantai contoh: stimulus saat resesi → ekonomi pulih, pengangguran turun → tetapi utang naik → bila berlebihan, kelak inflasi atau krisis utang (3.11). Semua tetap aksi aktor yang dievaluasi mesin keputusan; tidak ada event "stimulus".

### 3.11 Mekanik utang **[DISEPAKATI, D-63, direvisi D-68]**

Merinci "defisit dan utang" di 3.4.

- **Tampilan pemain:** satu indikator "kepercayaan pemberi pinjaman"; bunga mengikuti otomatis. Tidak ada manajemen obligasi atau pinjaman satu per satu.
- **Di bawah kap:** sumber pinjaman (obligasi domestik: rakyat, bank dalam negeri; asing: negara lain, investor asing) dihitung otomatis. Pinjaman antarnegara atau dari lembaga pemberi pinjaman internasional **fiktif**, sering bersyarat (misalnya "potong subsidi", yang menabrak 3.10), tetap muncul sebagai **tawaran diplomatik**.
- **Kepercayaan pemberi pinjaman** bergantung pada rasio utang, riwayat inflasi, dan stabilitas. Utang makin besar → kepercayaan turun → bunga yang diminta naik → bunga makin berat → **spiral utang**.
- **Opsi hanya saat krisis utang**, masing-masing punya korban:
  - Penghematan: Stabilitas turun, ekonomi melambat.
  - Cetak uang: inflasi, tabungan rusak.
  - Restrukturisasi: negosiasi, reputasi turun.
  - Default: tidak bisa meminjam bertahun-tahun, modal lari.
- **Krisis yang dibiarkan bisa meruntuhkan negara [DISEPAKATI, D-166]:** janji belanja yang tidak terbayar menumpuk menjadi tunggakan, tentara kabur, dan negara akhirnya bisa pecah; rantainya di [12](12-procedural-future.md) 3.4. **[USULAN]** Selama daerah bergolak, pilihan di atas bisa diambil tiap bulan dan harganya tidak melebihi modal politik yang tersisa, jadi selalu ada jalan keluar.
- **Utang sebagai senjata diplomasi:** negara pemberi pinjaman bisa menekan negara berutang secara politik (syarat, dukungan di forum internasional, akses pangkalan); lihat [07](07-politics-law.md) 3.15 dan [11](11-actors-decisions.md).
- **Penyebaran krisis:** krisis utang menular lewat jaringan utang/dagang (3.6).


### 3.12 Perdagangan sederhana **[DISEPAKATI, D-78]**

Konsisten dengan D-68 (perdagangan otomatis) dan D-66 (tuas sedikit, simulasi dalam).

**Kategori.** Barang dikelompokkan hanya dalam beberapa kategori besar: pangan, energi, mineral, barang industri, cip/teknologi, senjata.

**Mekanik per kategori.**
- Produksi melebihi kebutuhan → surplus diekspor otomatis → uang masuk.
- Produksi kurang dari kebutuhan → kekurangan diimpor otomatis → uang keluar.
- Satu harga dunia per kategori, dari penawaran dan permintaan global.
- Negara asal impor dipilih OTOMATIS **[DISEPAKATI, D-79]**: sistem memilih pemasok di antara mitra yang berhubungan baik, berperjanjian dagang, dan berharga terendah; pemain tidak pernah memilih negara satu per satu. Sanksi dan blokade memutus rute.

**Dampak pada negara.**
- **Uang:** surplus dagang menguatkan ekonomi; defisit mengirim uang keluar dan bisa menambah utang.
- **Ketergantungan impor:** rentan embargo dan lonjakan harga, terutama pangan, energi, dan cip.
- **Ketergantungan ekspor:** negara satu komoditas (mis. minyak) terpukul saat harganya jatuh.
- **Pekerjaan:** sektor ekspor membuka lapangan kerja; impor murah memukul industri dalam negeri (Pekerja tidak puas) tetapi membuat barang lebih murah (Kelas menengah puas).
- **Hubungan:** mitra dagang besar makin dekat; perang dengan mitra dagang mahal karena dagangnya hilang, sehingga damai lewat dagang muncul sendiri.

**Tuas pemain.** Tarif (rendah / sedang / tinggi), perjanjian dagang, sanksi/embargo, dan LARANGAN EKSPOR (mis. larang ekspor cip agar saingan tak bisa membangun AI). Semua tuas tekanan ini berbiaya hubungan (D-126, 3.3).

**Tampilan.** Satu panel ringkas: ekspor dan impor utama, mitra terbesar, peringatan ketergantungan (mis. "70% energi diimpor dari Negara X"; teks UI contoh).

**Rantai contoh.** Bergantung impor cip dari X → hubungan memburuk → X melarang ekspor cip → program AI dan produksi tank modern macet → bangun fab sendiri (mahal, lambat) atau cari pemasok lain (lebih mahal).

Dibangun dari block yang sama: stok (kategori), resep (produksi/pemakaian), jaringan (rute), harga (satu harga dunia), modifier (tarif, sanksi). Tidak ada sistem baru.

### 3.13 Cadangan nasional **[DISEPAKATI, D-80]**

Konsisten dengan D-66 dan D-78: satu lapisan stok di atas kategori dagang, satu tuas untuk pemain.

**Kategori.** Setiap kategori dagang punya cadangan nasional: pangan, energi, mineral, barang industri, cip, senjata & amunisi.

**Tuas pemain.** Target cadangan per kategori: rendah / sedang / tinggi. Surplus produksi mengisi cadangan lebih dulu, sisanya baru diekspor. Panel menampilkan "cukup untuk X bulan" (teks UI contoh) per kategori.

**Biaya (agar tidak semua orang menimbun maksimum).**
- Uang: barang tertimbun tidak terjual sehingga pendapatan ekspor hilang.
- Upkeep: gudang, tangki bahan bakar, arsenal.
- Pembusukan: pangan perlahan rusak.
- Keusangan: senjata dan cip lama kehilangan nilai saat generasi baru muncul (selaras D-74).

**Rantai embargo/krisis.** Impor terputus → cadangan terpakai otomatis → rakyat aman untuk sementara → cadangan menipis → penjatahan → kepuasan dan Stabilitas turun → cadangan habis → kelaparan atau pemadaman → korban jiwa, emigrasi, produksi runtuh. Cadangan membeli WAKTU untuk mencari pemasok lain, bernegosiasi, atau membalas.

**Trade-off (D-65).** Cadangan besar: tahan embargo dan perang panjang, tetapi mahal, modal tertahan, dan bisa usang. Cadangan tipis: ekonomi efisien dan lincah, tetapi krisis pada embargo pertama. Tidak ada pilihan yang selalu benar; yang cocok bergantung ketergantungan impor, tetangga, dan keadaan dunia (event global, D-77).

Dibangun dari block yang sama: stok (cadangan per kategori), resep (pembusukan, upkeep), modifier (target, keusangan), kebutuhan (pangan/energi tak terpenuhi menurunkan kepuasan). Tidak ada sistem baru. Stok militer (peralatan, amunisi, bahan bakar) dibahas di [08](08-war.md) 3.19; kategori "senjata & amunisi" di sini adalah sisi dagang dan cadangannya.

### 3.14 Blok ekonomi, kartel, dan lembaga pemberi pinjaman **[DISEPAKATI, D-84]**

Organisasi internasional berjenis ekonomi (rincian di [11](11-actors-decisions.md) 3.12) bekerja sebagai modifier pada tautan dagang dan harga:
- **Blok/uni ekonomi:** dagang bebas → pasar bersama → mata uang bersama; anggota mendapat bonus dagang tetapi membayar biaya kedaulatan (mis. pasar bersama melarang tarif tinggi).
- **Kartel sumber daya:** produsen yang bersatu mengendalikan harga dunia kategori mereka (energi, mineral); kartel goyah bila anggota berkhianat atau pembeli beralih.
- **Lembaga pemberi pinjaman (fiktif):** pinjaman bersyarat sebagai tawaran diplomatik (D-63); syarat berupa modifier kebijakan.

### 3.15 Rekonstruksi dan pemulihan **[DISEPAKATI, D-137]**

- Kerusakan dari perang, nuklir, dan bencana adalah stok per provinsi (bangunan/perumahan, infrastruktur, kapasitas produksi, lahan, radiasi; lihat [08](08-war.md) 3.8 dan [12](12-procedural-future.md) 3.15).
- Perbaikan adalah RESEP biasa: bahan bangunan + pekerja konstruksi + uang → mengurangi stok kerusakan. Laju muncul dari ekonomi: negara kaya pulih cepat, miskin lambat; sanksi/blokade yang memutus impor bahan memperlambat pemulihan.
- Permintaan rekonstruksi mendorong ekonomi (sektor konstruksi, bahan, tenaga kerja) dan dapat dibiayai utang (3.11), ganti rugi perang, atau bantuan asing.
- Istilah: "reparasi" = ganti rugi perang yang dibayar pihak kalah ([08](08-war.md) 3.9); "rekonstruksi/pemulihan" = perbaikan kerusakan. Keduanya berbeda.
- Pemain hanya memilih lewat pop-up kejadian (bangun cepat berutang / bertahap / minta bantuan asing); tanpa tuas permanen (D-66).

### 3.16 Dolar nyata dan produktivitas **[DISEPAKATI, D-161; rincian USULAN]**

- **Dolar hanya cara membaca.** Simulasi tetap menghitung dalam satuan internal. Nilai uang ditampilkan dalam dolar AS harga tahun 2000, dengan faktor tiap negara yang berasal dari PDB aslinya dan ikut provinsi yang dimiliki.
- **Produktivitas** adalah tingkat per provinsi. Pertumbuhannya datang dari kemajuan negara terdepan, jarak ke negara terdepan, tren awal yang memudar, dan kebijakan (pendidikan, infrastruktur, modal, stabilitas, kebersihan pemerintah, dagang, riset). Perang dan krisis utang menahannya.
- **Permintaan menggerakkan produksi.** Belanja negara membeli barang, dan produksi pangan, energi, serta mineral menyesuaikan diri dengan stok dan pesanan.
- **Dagang dua arah.** Negara saling menukar barang menurut ukuran, jarak, dan keterbukaan, di samping impor karena kekurangan (3.3, 3.12). Sanksi, blokade, larangan, dan tarif memotongnya.
- **Utang dan cadangan** tetap dalam dolar saat produktivitas naik, jadi pertumbuhan meringankan utang lama.
- **Melunasi utang [USULAN, D-173]:** pemerintah menilai turunnya utang sebagai hal baik, jadi negara yang pertumbuhannya melambat berhemat sebelum masuk krisis. Pemimpin yang hemat lebih kuat melakukannya, pemimpin populis lebih lemah.

## 4. Bagaimana dibangun dari building block

| Konsep ekonomi | Building block | Bagaimana |
|---|---|---|
| Cadangan minyak/mineral, lahan, air | 1 Stok | Stok milik negara yang berkurang lewat ekstraksi (D-90) |
| Uang, utang, cadangan devisa, modal pabrik | 1 Stok | Stok per aktor/kelompok; utang adalah stok negatif atau stok terpisah |
| Pertanian, tambang, pembangkit, pabrik, jasa | 2 Resep | Input (pekerja, modal, energi, bahan) → output tiap tick |
| Ekstraksi sumber daya | 2 Resep | Mengurangi stok cadangan, menambah stok barang, mengeluarkan produk samping (CO₂) |
| Produktivitas sektor | 4 Modifier | Teknologi, pendidikan, infrastruktur, hukum, iklim memodifikasi resep |
| Harga barang, upah, bunga, nilai tukar | 8 Harga | Penawaran vs permintaan; inflasi muncul dari uang vs barang |
| Pengangguran dan harga sebagai kebutuhan | 3 Kebutuhan | Pekerjaan dan daya beli adalah kebutuhan kelompok; kepuasan = kenyataan vs harapan |
| Jalur dagang, blok, blokade, sanksi | 7 Jaringan | Tautan dengan kapasitas dan biaya; blokade memotong tautan; sanksi memodifikasi tautan |
| Penularan krisis keuangan | 7 Jaringan | Penyebaran stres lewat tautan dagang/utang |
| Tarif, pajak, subsidi, upah minimum, hukum perburuhan | 4 Modifier | Paket modifier hukum pada resep, harga, dan kebutuhan (3.9, 3.10) |
| Gaji ASN/militer, stimulus, bailout, BUMN | 6 Aktor + 1 Stok | Aksi aktor yang memakai stok anggaran; efek pada kebutuhan kelompok, Stabilitas, dan efisiensi militer |
| Kepercayaan pemberi pinjaman, spiral utang, default (opsi krisis) | 1 Stok + 7 Jaringan + 8 Harga | Utang sebagai stok (obligasi dan pinjaman dihitung otomatis); kepercayaan sebagai stok; bunga dari harga kepercayaan; penularan lewat tautan utang (3.11) |
| Keputusan impor/produksi/perang/riset | 6 Aktor | Satu mesin keputusan membandingkan opsi menurut efek pada kebutuhan pendukung berbobot kekuasaan |
| Krisis utang, resesi, gelembung | 8 Probabilitas + 1 Stok | Dipicu angka (rasio utang, kepercayaan, kapasitas berlebih), bukan skrip |
| Bank sentral | 6 Aktor | Aktor otomatis dengan tindakan bunga/cetak uang (cetak uang ke pemain hanya saat krisis utang), tujuan: kebutuhan pendukungnya |
| Tingkat anggaran dan tarik-menarik kelompok | 5 Kekuasaan + 4 Modifier | Tingkat berlaku langsung; kelompok berkuasa yang dirugikan menurunkan Stabilitas |
| Perdagangan otomatis; tarif, perjanjian, sanksi | 7 Jaringan + 4 Modifier | Pasar menjalankan arus; pemain hanya mengubah modifier tautan |
| Pemilihan pemasok otomatis | 7 Jaringan + 8 Harga | Rute dan mitra dipilih dari atribut tautan (hubungan, perjanjian) dan harga terendah; tanpa keputusan pemain (D-79) |
| Cadangan nasional per kategori | 1 Stok + 2 Resep + 4 Modifier | Stok cadangan; pembusukan dan upkeep sebagai resep; target dan keusangan sebagai modifier; habis → kebutuhan tak terpenuhi (D-80) |
| Blok ekonomi, kartel, pinjaman | 7 Jaringan + 4 Modifier + 6 Aktor | Organisasi sebagai aktor/tautan yang mengubah biaya tautan, harga, dan opsi kebijakan (D-84) |

Contoh rantai emergen (tanpa aturan khusus):
- Negara A kekurangan minyak: stok energi turun → output sektor turun → harga naik → kepuasan turun. Mesin keputusan membandingkan impor (mahal), riset energi (lambat), merebut wilayah B (berisiko). Jika merebut wilayah skor terbaik, perang muncul. ([08](08-war.md))
- Konflik di wilayah penghasil minyak → tautan dagang terganggu → harga minyak naik → inflasi → Pekerja tidak puas dan Stabilitas turun → penerimaan pajak merosot dan defisit melebar → agenda pemimpin tertunda dan anggaran militer terpaksa dipangkas → tetangga melihat peluang.
- Teknologi AI mengurangi kebutuhan pekerja di resep → pengangguran → "pekerjaan" tak terpenuhi → kepuasan Pekerja dan Stabilitas turun → pemerintah NPC atau penasihat pemain menilai UBI terbaik → mengadopsinya memakan modal politik dan membuat Elite/bisnis marah lewat pajak ([07](07-politics-law.md), [10](10-ai-technology.md)).
- Pembangkit listrik membakar batu bara → CO₂ naik → suhu → panen turun di lintang tertentu → harga pangan naik → Stabilitas turun, emigrasi, dan pengungsi.

Intinya: tidak ada bagian ekonomi yang membutuhkan tipe data baru; semuanya stok, resep, harga, tautan, dan modifier.

## 5. Keterhubungan dengan sistem lain

- [08 Perang](08-war.md) 3.19: stok militer (peralatan, amunisi, bahan bakar) dan pasokan sekutu. [11 Aktor](11-actors-decisions.md) 3.12: organisasi internasional (blok, kartel, pemberi pinjaman). [06 Populasi](06-population-society.md): penjatahan dan kelaparan menggerus kepuasan.
- [12 Masa depan procedural](12-procedural-future.md) 3.15: event global (pandemi memutus dagang, gagal panen global menguntungkan eksportir pangan, guncangan harga minyak, kelangkaan cip). [09](09-research-tech.md) 3.11: varian teknologi membuat barang industri dan senjata tiap negara berbeda.
- [04 Data dunia](04-world-data-2000.md): stok awal, pangsa sektor, cadangan, harga awal.
- [06 Populasi & masyarakat](06-population-society.md): pekerja datang dari demografi; kepuasan kelompok bergantung pada harga, pekerjaan, pelayanan.
- [07 Politik & hukum](07-politics-law.md): hukum ekonomi (pajak, upah minimum, perdagangan) adalah modifier; kapasitas negara menentukan kebocoran; Stabilitas dan agenda pemimpin merespons kondisi ekonomi.
- [08 Perang](08-war.md): perang menghancurkan stok dan memotong jalur dagang; ekonomi perang menyedot pabrik; blokade dan sanksi.
- [09 Riset](09-research-tech.md): teknologi meningkatkan produktivitas dan membuka resep baru; riset adalah resep yang memakai uang, peneliti, komputasi.
- [10 AI](10-ai-technology.md): otomatisasi mengubah kebutuhan pekerja dan pangsa sektor; pusat data bergantung energi dan cip.
- [11 Aktor](11-actors-decisions.md): mesin keputusan yang sama untuk negara, bank sentral, perusahaan.
- [12 Masa depan procedural](12-procedural-future.md): iklim, kolaps, krisis, sumber daya baru.
- [03 Waktu](03-time.md): ekonomi, perdagangan, anggaran, dan Stabilitas bergerak bulanan; demografi dan iklim tahunan. **[USULAN]**

## 6. Perubahan jangka panjang 2000→2500

Hal-hal berikut diharapkan **muncul**, bukan dijadwalkan:
- **Pergeseran sektor:** pertanian → industri → jasa → otomatisasi/AI. Tenaga kerja pindah mengikuti gaji dan lapangan; pada era otomasi penuh pangsa pekerja manusia menurun.
- **Transisi energi:** fosil → terbarukan → fusi; didorong deplesi, harga, kebijakan iklim, dan riset.
- **Penuaan dan penurunan populasi:** beban pensiun naik, tenaga kerja turun, produktivitas dan imigrasi menjadi tuas.
- **Krisis iklim:** zona pertanian bergeser, pesisir tenggelam (provinsi pesisir kehilangan lahan/output/penduduk, D-100), air langka, migrasi massal; sumber perselisihan baru.
- **Pergeseran kekuatan:** negara naik-turun mengikuti modal, teknologi, demografi, dan stabilitas; tidak ada pemenang abadi (anti-snowball, [12](12-procedural-future.md)).
- **Era akhir:** pascakelangkaan atau krisis sumber daya, tergantung simulasi; koloni luar angkasa dan sumber daya baru mulai 2200-an.
- **Perubahan lembaga ekonomi:** mata uang digital, tata kelola berbasis AI, pajak robot, UBI, jika kondisinya mendorong.

## 7. Masuk prototipe?

Masuk prototipe (versi paling kecil):
- Beberapa stok: uang, utang, pangan, energi, barang, pekerja, modal, cadangan satu sumber daya.
- Beberapa resep: pertanian, pembangkit energi, pabrik, ekstraksi, upkeep militer.
- Harga sederhana dari penawaran vs permintaan, inflasi dari uang vs barang.
- Keuangan negara sangat kasar: pendapatan pajak, belanja, defisit, utang, bunga.
- Satu jalur dagang sederhana antarnegara.

Menunggu:
- Banyak sektor terperinci, bank sentral lengkap, nilai tukar, gelembung, penularan keuangan, perdagangan multi-barang, sumber daya masa depan.
- Pertimbangan: bukti emergen pertama harus muncul (resesi, krisis utang, kelangkaan) dengan sedikit elemen.

## 8. Pertanyaan terbuka

1. Sektor-level (bukan per-barang): setuju? (menunggu pengguna)
2. Berapa sektor yang cukup untuk tahap awal; apakah teknologi digital dipisah dari jasa sejak awal?
3. Apakah modal dibedakan per jenis (pabrik, infrastruktur, modal manusia) atau satu stok?
4. Apakah perusahaan swasta adalah aktor sendiri atau agregat per sektor per negara? (berhubungan dengan [11](11-actors-decisions.md))
5. Bagaimana memperlakukan ekonomi informal dan ekonomi gelap?
6. Bagaimana mata uang dimodelkan: satu mata uang per negara, atau ada mata uang bersama/cadangan global?
7. Detail pasar keuangan: pemain hanya melihat satu indikator kepercayaan (D-68); yang masih terbuka: apakah pasar saham menjadi stok sendiri di bawah kap atau cukup indikator kepercayaan?
8. Seberapa jauh deplesi dan ladang baru dimodelkan geologis (probabilitas penemuan) dan seberapa realistis?
9. Cara mencegah ekonomi "meledak" atau "stagnan" (lihat risiko di [02](02-building-blocks.md)); alat ukur: uji headless 500 tahun.
10. Seberapa kasar cadangan dimodelkan di prototipe (satu stok per kategori sudah cukup?) dan bagaimana satuan "bulan" dihitung untuk kategori yang konsumsinya naik-turun (mis. amunisi di masa perang).
