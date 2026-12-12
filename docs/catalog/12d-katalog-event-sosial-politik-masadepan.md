# 12d — Katalog Event: Masyarakat, Politik Dalam Negeri, Budaya, Migrasi, Demografi, Pendidikan, Masa Depan

Tujuan: katalog event TETAP dan KELUARGA EVENT PROCEDURAL untuk ranah masyarakat, politik dalam negeri (dalam batas D-66/D-70), budaya/identitas, migrasi dan pengungsi, demografi, pendidikan, urbanisasi, ideologi, korupsi, pemimpin, separatisme/negara baru/keruntuhan, perayaan/landmark, dan era masa depan (AI, perpanjangan usia, augmentasi, pikiran digital, koloni antariksa). Kontak pertama dengan makhluk asing TIDAK termasuk.
Status: DISEPAKATI D-138 (format katalog event); isi per event = USULAN konten, tanpa angka penyetelan (angka hidup di `data/*/*.json`, D-111).
Terkait: [06 Populasi](../design/06-population-society.md) · [07 Politik & hukum](../design/07-politics-law.md) · [11 Aktor](../design/11-actors-decisions.md) · [12 Masa depan](../design/12-procedural-future.md) · [01 Keputusan](../design/01-decisions.md) (D-65, D-66, D-70, D-71, D-72, D-73, D-77, D-86, D-100, D-105, D-115, D-127, D-131, D-133, D-139) · [12a](12a-katalog-event-perang-diplomasi.md) · [12b](12b-katalog-event-ekonomi-teknologi.md) · [12c](12c-katalog-event-alam-kesehatan.md)

## Aturan katalog (ringkas)
- Event dipicu KONDISI/angka (kebutuhan, kepuasan, Stabilitas, demografi, teknologi), bukan tanggal atau skrip (D-73, AGENTS). Kolom "Era/syarat" hanya menyebut era sebagai konteks; era adalah kumpulan modifier dunia, bukan sakelar (12 3.11).
- Tanpa parlemen, pemilu, partai, tangga protes/mogok/kerusuhan, kudeta, revolusi pertukaran rezim (D-66, D-70). Pemain adalah bangsa; pilihan bertaraf nasional.
- Etnis/agama hanya MODIFIER pada kepekaan, integrasi, afinitas (D-86); tidak ada event "khusus etnis/agama": ia memperkuat atau meredam event yang sudah dipicu kebutuhan.
- Tingkat ekstrem Stabilitas (separatisme, perang saudara, runtuh) SANGAT LANGKA; pemicunya gabungan angka lama, bukan sekali jatuh.
- D-139: permintaan/tawaran negara AI (minta aliansi, ikut perang, kuota pengungsi, tawaran penyatuan, minta bantuan) BUKAN event; itu aksi aktor lewat mesin keputusan (11) yang tampil sebagai kartu proposal diplomatik. Katalog ini hanya memuat event yang dipicu kondisi di dalam negeri atau dunia.
- Setiap pilihan punya trade-off (D-65). Durasi: singkat / sedang / panjang / permanen / memudar.
- Modal politik: "modal politik" dipakai untuk pilihan yang melawan kehendak kelompok kuat; berkurang bila dipakai, pulih dari kepuasan luas (D-72).
- Nama dan kejadian fiktif/generik; tidak menyalin game lain dan tidak menamai insiden sejarah nyata.

## Indeks
| Blok | ID | Isi |
|---|---|---|
| A Demografi & masyarakat | SO-001–SO-012 | biaya hidup, penuaan, kelahiran, kesehatan, ketimpangan, kejahatan, media |
| B Politik dalam negeri | SO-013–SO-024 | modal politik, agenda pemimpin, Arah Negara, korupsi, elite, militer, birokrasi |
| C Budaya & identitas | SO-025–SO-030 | identitas, bahasa, agama sebagai modifier, kebangkitan budaya |
| D Migrasi & pengungsi | SO-031–SO-036 | arus masuk/keluar, pengungsi iklim/perang, brain drain/gain |
| E Pendidikan | SO-037–SO-040 | peneliti, ijazah, kekurangan SDM, belajar jarak jauh |
| F Urbanisasi | SO-041–SO-045 | kota besar, megakota, pemukiman liar, kota pesisir |
| G Ideologi & skandal | SO-046–SO-051 | gelombang ideologi, skandal korupsi, kebocoran informasi |
| H Pemimpin | SO-052–SO-056 | sakit, wafat, rotasi, agenda gagal/tercapai |
| I Separatisme & keruntuhan | SO-057–SO-062 | peringatan provinsi, separatisme, negara baru, perang saudara, runtuh, pemulihan |
| J Perayaan & landmark | SO-063–SO-066 | megaproyek selesai, pilih 1 dari 3, perayaan nasional, warisan |
| K Era masa depan | SO-067–SO-083 | masyarakat AI, perpanjangan usia, augmentasi, pikiran digital, koloni, tujuan era |
| Keluarga procedural | SOF-01–SOF-22 | lihat bagian akhir |

Ringkasan cakupan/era: lihat bagian "Ringkasan" paling bawah.

---

## A. Demografi & masyarakat

### SO-001 Dapur Menipis
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: biaya hidup (porsi pendapatan untuk kebutuhan pokok) tinggi lama, kepuasan Pekerja dan taraf hidup turun, kelahiran mulai menurun
- Pilihan: 1) Subsidi kebutuhan pokok — efek: harga efektif pokok turun, Pekerja puas; kas negara terkuras; durasi: sedang · 2) Dorong upah lewat regulasi — efek: pendapatan Pekerja naik; biaya Elite naik, investasi melambat; durasi: panjang · 3) Biarkan pasar — efek: kas aman; kepuasan Pekerja dan kelahiran terus turun, emigrasi naik; durasi: panjang
- Lanjutan: SO-002, SO-031
- NPC: skor menimbang kas vs kepuasan Pekerja; negara berpemimpin Populis cenderung subsidi, Ekonom cenderung upah/pasar
- Visual: keranjang belanja di SVG berisi makin sedikit; peta: provinsi miskin berpendar redup

### SO-002 Musim Tanpa Bayi
- Jenis: tetap · Cakupan: negara · Era/syarat: sesudah transisi demografi
- Pemicu: kelahiran jauh di bawah penggantian, struktur umur menua cepat, pendidikan/kemakmuran tinggi
- Pilihan: 1) Tunjangan keluarga — efek: kelahiran sedikit naik, kebutuhan keluarga terpenuhi; anggaran sosial naik; durasi: panjang · 2) Buka imigrasi tenaga kerja — efek: penawaran tenaga kerja pulih; integrasi dan identitas tertekan (modifier etnis, D-86); durasi: panjang · 3) Otomasi sebagai penyangga — efek: kebutuhan tenaga kerja turun; Pekerja khawatir, modal politik terpakai; durasi: permanen
- Lanjutan: SO-003, SO-033
- NPC: via forecast pasokan tenaga kerja 10-20 tahun; negara kaya cenderung imigrasi/otomasi
- Visual: ayunan bayi kosong bergoyang pelan; peta: provinsi desa menyusut berwarna abu

### SO-003 Gelombang Pensiun
- Jenis: tetap · Cakupan: negara · Era/syarat: 2020-an dan seterusnya, penuaan berat
- Pemicu: rasio penerima pensiun terhadap pekerja tinggi, defisit layanan sosial
- Pilihan: 1) Naikkan usia pensiun — efek: beban fiskal turun; kepuasan Pekerja turun; durasi: permanen · 2) Naikkan pajak beban sosial — efek: kas pulih; Elite dan Kelas menengah tidak puas; durasi: panjang · 3) Tarik utang jembatan — efek: kepuasan terjaga; utang naik, tekanan suku bunga; durasi: sedang lalu memudar
- Lanjutan: SO-004
- NPC: forecast utang vs Stabilitas; otoriter lebih mudah menaikkan usia
- Visual: kursi taman bertambah, bangku kerja berkurang; peta: tidak ada

### SO-004 Ledakan Layanan Lansia
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-003 atau penuaan lanjut
- Pemicu: kebutuhan kesehatan kelompok lansia tinggi, belanja kesehatan tertinggal
- Pilihan: 1) Perluas rumah perawatan publik — efek: kebutuhan kesehatan terpenuhi; belanja tetap naik; durasi: permanen · 2) Dorong asuransi swasta — efek: belanja negara tertahan; ketimpangan akses naik, Pekerja kurang puas; durasi: panjang · 3) Teknologi perawatan (robot/AI) — efek: biaya turun jangka panjang; butuh teknologi dan investasi awal; durasi: panjang
- Lanjutan: SO-070
- NPC: memilih lewat ketersediaan teknologi dan kas
- Visual: lampu rumah perawatan menyala satu per satu; peta: tidak ada

### SO-005 Kota Penuh Anak Muda
- Jenis: tetap · Cakupan: provinsi · Era/syarat: negara miskin berpenduduk muda
- Pemicu: kelompok muda besar, pekerjaan formal sedikit, pendidikan tertinggal
- Pilihan: 1) Program kerja massal — efek: pekerjaan naik, Pekerja puas; kas terkuras, efisiensi rendah; durasi: sedang · 2) Investasi pendidikan kejuruan — efek: stok terdidik naik pelan; hasil lambat; durasi: panjang · 3) Salurkan lewat wajib militer — efek: pengangguran turun, Militer puas; biaya perang/ketegangan tetangga naik; durasi: sedang
- Lanjutan: SO-037, SO-031
- NPC: bobot kebutuhan Pekerja vs anggaran; Hawkish memilih militer
- Visual: lautan topi muda menunggu di gerbang pabrik; peta: provinsi berdenyut hangat

### SO-006 Panen Kesehatan
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah teknologi kesehatan menengah
- Pemicu: belanja kesehatan lama tinggi, kematian turun, harapan hidup naik
- Pilihan: 1) Pertahankan belanja — efek: produktivitas dan kepuasan naik; kas terbebani; durasi: panjang · 2) Alihkan ke pencegahan — efek: beban penyakit kronis turun lambat; hasil tidak terasa segera; durasi: panjang · 3) Tarik belanja ke sektor lain — efek: kas lega; harapan hidup mandek, kepuasan turun; durasi: sedang
- Lanjutan: SO-003
- NPC: forecast hasil kesehatan vs belanja alternatif
- Visual: denyut jantung berubah jadi akar tanaman; peta: tidak ada

### SO-007 Jurang Kekayaan
- Jenis: tetap · Cakupan: negara · Era/syarat: ketimpangan tinggi lama
- Pemicu: ketimpangan antarkelompok tinggi, kelas mapan antargenerasi, kepuasan relatif Pekerja turun
- Pilihan: 1) Pajak kekayaan progresif — efek: ketimpangan turun, Pekerja puas; Elite tidak puas, pelarian modal; durasi: panjang · 2) Perluas akses pendidikan dan kredit — efek: mobilitas naik lambat; hasil bergantung waktu; durasi: panjang · 3) Biarkan — efek: Elite puas, investasi lancar; Stabilitas rapuh, bobot kekuasaan kekayaan menguat; durasi: permanen
- Lanjutan: SO-046
- NPC: bobot kelompok sesuai Arah Negara; demokratis cenderung opsi 1-2
- Visual: dua timbangan tidak seimbang, gedung tinggi vs gubuk; peta: provinsi kaya bersinar, miskin gelap

### SO-008 Pasar Gelap Melebar
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: kejahatan terorganisasi menguat, pengangguran dan lemahnya negara pada provinsi tertentu
- Pilihan: 1) Tumpas dengan aparat — efek: kejahatan turun cepat; kebebasan tergerus, Arah Negara bergeser otoriter; durasi: sedang · 2) Legalisasi dan regulasi — efek: pajak masuk, pasar gelap menyusut; Kelas menengah konservatif tidak puas; durasi: panjang · 3) Investasi kerja dan layanan lokal — efek: akar masalah turun; lambat dan mahal; durasi: panjang
- Lanjutan: SO-048
- NPC: Korup cenderung membiarkan; stabilitas rendah cenderung represif
- Visual: lorong pasar bayangan, lampu berkedip; peta: provinsi bertitik merah redup

### SO-009 Banjir Kabar Palsu
- Jenis: tetap · Cakupan: negara · Era/syarat: era internet-sosial dan AI generatif
- Pemicu: media jaringan padat, harapan naik cepat, kepercayaan turun, polarisasi
- Pilihan: 1) Regulasi platform — efek: manipulasi turun; kebebasan pers tertekan, Kelas menengah resah; durasi: panjang · 2) Pendidikan literasi media — efek: kekebalan sosial naik; lambat; durasi: panjang · 3) Pakai untuk propaganda negara — efek: kohesi jangka pendek; kepercayaan dan hubungan luar negeri turun; durasi: memudar
- Lanjutan: SO-047
- NPC: otoriter memilih 3, demokratis memilih 2
- Visual: gelembung berita pecah, satu per satu menampilkan wajah kosong; peta: tidak ada

### SO-010 Penyakit Gaya Hidup
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah kemakmuran dan perkotaan
- Pemicu: beban penyakit tidak menular naik, produktivitas terganggu
- Pilihan: 1) Pajak dan larangan produk berisiko — efek: beban turun; industri dan Elite tidak puas; durasi: panjang · 2) Kampanye gaya hidup — efek: sedikit membaik; murah, efek kecil; durasi: sedang · 3) Perluas layanan pengobatan — efek: kepuasan kesehatan naik; belanja membengkak; durasi: permanen
- Lanjutan: SO-006
- NPC: skor biaya kesehatan jangka panjang
- Visual: piring dan jam kerja kusut; peta: tidak ada

### SO-011 Kota Tak Aman
- Jenis: tetap · Cakupan: provinsi · Era/syarat: kota besar dengan ketimpangan
- Pemicu: kejahatan tinggi di provinsi metropolitan, kebutuhan keamanan tak terpenuhi
- Pilihan: 1) Perbanyak pengawasan — efek: keamanan naik; kebebasan turun, biaya naik; durasi: panjang · 2) Revitalisasi kawasan — efek: kejahatan turun pelan, investasi masuk; biaya awal besar; durasi: panjang · 3) Biarkan swasembada keamanan — efek: kas aman; ketimpangan keamanan melebar; durasi: sedang
- Lanjutan: SO-041, SO-043
- NPC: forecast keamanan vs kebebasan
- Visual: lampu jalan kota padam sebagian; peta: pusat kota merah

### SO-012 Kelas Menengah Gelisah
- Jenis: tetap · Cakupan: negara · Era/syarat: Kelas menengah tidak puas lama
- Pemicu: pajak tinggi, pendidikan/kesehatan terasa kurang, kebebasan menurun
- Pilihan: 1) Keringanan pajak — efek: kepatuhan pajak dan inovasi pulih; kas turun; durasi: sedang · 2) Reformasi layanan — efek: kebutuhan terpenuhi; biaya tinggi, butuh waktu; durasi: panjang · 3) Abaikan — efek: kas aman; brain drain dan kebocoran pajak naik; durasi: panjang
- Lanjutan: SO-034
- NPC: menimbang bobot Kelas menengah menurut Arah Negara
- Visual: koper di ambang pintu rumah; peta: panah emigrasi menipis keluar

## B. Politik dalam negeri

### SO-013 Dompet Politik Kosong
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: modal politik rendah, beberapa kebijakan penting menunggu keputusan
- Pilihan: 1) Tunda reformasi — efek: modal pulih pelan; masalah menumpuk; durasi: sedang · 2) Beli dukungan elite — efek: modal pulih cepat; Elite menikmati, korupsi risiko naik; durasi: sedang · 3) Tuntaskan satu kemenangan populer — efek: modal naik dari kepuasan luas; ongkos kas; durasi: sedang
- Lanjutan: SO-014
- NPC: forecast modal politik vs agenda pemimpin
- Visual: kantong koin mengempis lalu terisi; peta: tidak ada

### SO-014 Agenda Pemimpin di Persimpangan
- Jenis: tetap · Cakupan: negara · Era/syarat: pemimpin menjalankan agenda lama
- Pemicu: kemajuan agenda lambat, kebutuhan nyata bertentangan dengan agenda
- Pilihan: 1) Lanjutkan agenda — efek: peluang bonus agenda tinggi; kebutuhan lain terabaikan; durasi: panjang · 2) Sesuaikan agenda ke kenyataan — efek: Stabilitas terjaga; bonus agenda mengecil; durasi: sedang · 3) Tinggalkan agenda — efek: bebas anggaran; modal politik dan sifat pemimpin merugi; durasi: sedang
- Lanjutan: SO-056
- NPC: bobot agenda pada mesin keputusan, dikoreksi kebutuhan
- Visual: peta jalan bercabang di meja; peta: tidak ada

### SO-015 Pemimpin Berkarakter Korup
- Jenis: tetap · Cakupan: negara · Era/syarat: pemimpin dengan sifat Korup
- Pemicu: sifat Korup aktif, pengawasan lemah, kepercayaan menurun
- Pilihan: 1) Perkuat pengawasan independen — efek: korupsi turun, kepercayaan naik; modal politik dan elite memberontak halus; durasi: panjang · 2) Biarkan — efek: efisiensi proyek turun, kas bocor; Elite loyal; durasi: panjang · 3) Pasang penasihat bersih — efek: sebagian dampak diredam; biaya dan perlawanan; durasi: sedang
- Lanjutan: SO-048, SO-049
- NPC: tergantung bobot Arah Negara dan Stabilitas
- Visual: tangan menyelip amplop di bawah meja; peta: tidak ada

### SO-016 Elite Meminta Imbalan
- Jenis: tetap · Cakupan: negara · Era/syarat: Elite kuat, investasi dibutuhkan
- Pemicu: bobot Elite tinggi, Elite menahan modal karena regulasi
- Pilihan: 1) Longgarkan regulasi — efek: investasi naik; Pekerja dan lingkungan menderita; durasi: panjang · 2) Insentif pajak terbatas — efek: modal kembali; kas turun; durasi: sedang · 3) Tolak — efek: Pekerja puas; pelarian modal, investasi turun; durasi: sedang
- Lanjutan: SO-007
- NPC: demokratis cenderung opsi 2, otoriter bisa 1
- Visual: pintu kaca gedung bisnis tertutup, kunci emas; peta: tidak ada

### SO-017 Militer Menuntut Gengsi
- Jenis: tetap · Cakupan: negara · Era/syarat: Militer tidak puas
- Pemicu: gaji dan anggaran militer tertinggal, gengsi turun, tetangga menguat
- Pilihan: 1) Tambah anggaran — efek: moral dan efisiensi naik; kas dan pendidikan terpangkas; durasi: sedang · 2) Reformasi struktur — efek: efisiensi naik tanpa dana besar; Militer resah sementara; durasi: panjang · 3) Abaikan — efek: kas aman; moral dan rekrutmen turun, risiko tingkat ekstrem naik jika Stabilitas rendah; durasi: panjang
- Lanjutan: SO-060
- NPC: forecast ancaman luar; Hawkish memilih 1
- Visual: lencana berkarat; peta: pangkalan dengan bendera layu

### SO-018 Birokrasi Menggemuk
- Jenis: tetap · Cakupan: negara · Era/syarat: negara lama dan besar
- Pemicu: biaya administrasi tinggi, kebijakan lambat, wilayah luas
- Pilihan: 1) Digitalisasi layanan — efek: biaya turun, kecepatan naik; Pekerja birokrat tidak puas; durasi: panjang · 2) Pangkas jabatan — efek: kas lega; layanan menurun sementara; durasi: sedang · 3) Biarkan — efek: stabil jangka pendek; efisiensi kebijakan terus turun; durasi: panjang
- Lanjutan: SO-067
- NPC: menimbang kas vs kecepatan kebijakan
- Visual: tumpukan map jadi bukit; peta: tidak ada

### SO-019 Tarik Ulur Arah Negara
- Jenis: tetap · Cakupan: negara · Era/syarat: Stabilitas goyah, kekuasaan darurat atau pengawasan aktif
- Pemicu: Arah Negara bergeser ke otoriter karena represi lama, kebebasan menurun
- Pilihan: 1) Kembalikan kebebasan — efek: kepuasan Kelas menengah naik, Arah ke demokratis; stabilitas jangka pendek rawan; durasi: panjang · 2) Pertahankan kendali — efek: stabil dengan paksa; brain drain, harapan tertahan; durasi: panjang · 3) Kendali selektif — efek: kompromi; kedua pihak setengah puas; durasi: sedang
- Lanjutan: SO-020
- NPC: Arah Negara menentukan bobot; efek tooltip "mengapa" dalam D-57
- Visual: pendulum bergerak di atas peta; peta: warna negara bergeser pelan

### SO-020 Era Penasihat Digital
- Jenis: tetap · Cakupan: negara · Era/syarat: AI penasihat tersedia
- Pemicu: AI mampu mengelola urusan dalam negeri, beban keputusan pemain menumpuk
- Pilihan: 1) Serahkan urusan rutin ke penasihat — efek: beban turun, keputusan konsisten; kontrol dan "rasa" berkurang; durasi: permanen · 2) Pakai sebagai saran saja — efek: informasi lebih baik; butuh perhatian; durasi: panjang · 3) Larang — efek: kontrol penuh, Pekerja puas; efisiensi turun; durasi: sedang
- Lanjutan: SO-067
- NPC: forecast produktivitas vs kepercayaan publik
- Visual: lampu hologram duduk di kursi penasihat; peta: tidak ada

### SO-021 Utang Menggerogoti Anggaran
- Jenis: tetap · Cakupan: negara · Era/syarat: utang tinggi, suku bunga naik
- Pemicu: cicilan bunga memakan porsi besar, pilihan kebijakan menyempit
- Pilihan: 1) Penghematan — efek: utang turun; layanan turun, kepuasan Pekerja turun; durasi: panjang · 2) Naikkan pajak elite/korporasi — efek: kas naik; Elite dan investasi terdampak; durasi: sedang · 3) Restrukturisasi — efek: beban turun; kredibilitas dan akses pinjaman turun; durasi: panjang
- Lanjutan: SO-012
- NPC: skor forecast krisis utang
- Visual: rantai bergemerincing mengikat koin; peta: tidak ada

### SO-022 Beban Kebijakan Mahal
- Jenis: tetap · Cakupan: negara · Era/syarat: demokratis, kebijakan reformasi menunggu
- Pemicu: modal politik cukup tetapi kebijakan perlu waktu panjang, kepuasan luas bertentangan dengan elite
- Pilihan: 1) Reformasi menyeluruh — efek: hasil permanen; modal habis, hasil lama; durasi: permanen · 2) Bertahap — efek: risiko rendah; hasil lambat; durasi: panjang · 3) Tunda ke pemimpin berikutnya — efek: modal tersimpan; masalah menumpuk; durasi: sedang
- Lanjutan: SO-014
- NPC: bobot modal vs peluang
- Visual: palu kebijakan mengetuk meja berat; peta: tidak ada

### SO-023 Kepercayaan Publik Hancur
- Jenis: tetap · Cakupan: negara · Era/syarat: korupsi terbuka dan kinerja buruk berlangsung lama
- Pemicu: kepercayaan rendah, kepatuhan pajak turun, banyak kebijakan gagal
- Pilihan: 1) Transparansi radikal — efek: kepercayaan pulih pelan; pemimpin dan elite terpapar; durasi: panjang · 2) Kampanye citra — efek: sementara membaik; kembali turun jika kinerja tidak berubah; durasi: singkat · 3) Pakai kekuatan paksa — efek: kepatuhan; kebebasan dan Arah ke otoriter; durasi: sedang
- Lanjutan: SO-057
- NPC: Arah Negara memilih jalan
- Visual: jendela kaca retak di gedung negara; peta: tidak ada

### SO-024 Reformasi Pajak Menjadi Kebutuhan
- Jenis: tetap · Cakupan: negara · Era/syarat: kebocoran pajak tinggi
- Pemicu: kepatuhan rendah, pasar gelap besar, kas lemah
- Pilihan: 1) Sederhanakan pajak — efek: kepatuhan naik; pendapatan sementara turun; durasi: panjang · 2) Perketat penegakan — efek: pendapatan naik cepat; resah Kelas menengah/Elite; durasi: sedang · 3) Pajak digital terpadu — efek: celah menutup; butuh teknologi, biaya awal; durasi: panjang
- Lanjutan: SO-018
- NPC: forecast pendapatan vs kepuasan
- Visual: kertas pajak berubah jadi kisi tertata; peta: tidak ada

## C. Budaya & identitas

### SO-025 Bahasa Lama Memudar
- Jenis: tetap · Cakupan: provinsi · Era/syarat: pengaruh media dan migrasi besar
- Pemicu: stok bahasa/identitas regional turun, kebutuhan identitas kelompok lokal tak terpenuhi
- Pilihan: 1) Lindungi bahasa lokal — efek: identitas pulih, separatisme melemah; biaya pendidikan; durasi: panjang · 2) Satu bahasa nasional — efek: kohesi dan efisiensi naik; identitas lokal terluka, risiko pemisahan; durasi: panjang · 3) Biarkan campuran — efek: murah; identitas regional baru mungkin terbentuk; durasi: memudar
- Lanjutan: SO-057
- NPC: Arah Negara dan komposisi etnis menimbang
- Visual: huruf kuno memudar jadi kabut; peta: batas bahasa bergeser

### SO-026 Kebangkitan Identitas Regional
- Jenis: tetap · Cakupan: provinsi · Era/syarat: otonomi rendah, identitas kuat
- Pemicu: identitas regional naik, otonomi minim, ketimpangan antarwilayah
- Pilihan: 1) Beri otonomi lebih — efek: kepuasan regional naik; kontrol pusat menurun; durasi: permanen · 2) Alirkan investasi — efek: ketimpangan turun; kas terkuras; durasi: panjang · 3) Kendalikan ketat — efek: kontrol; risiko separatisme naik; durasi: sedang
- Lanjutan: SO-057
- NPC: skor risiko separatisme vs biaya
- Visual: bendera daerah baru berkibar; peta: provinsi berwarna sendiri

### SO-027 Perbedaan Iman, Satu Kota
- Jenis: tetap · Cakupan: provinsi · Era/syarat: komposisi agama beragam
- Pemicu: komposisi agama terbelah, kebijakan baru menekan salah satu kelompok sangat religius (D-86e)
- Pilihan: 1) Netral dan jamin kebebasan — efek: ketegangan turun; kelompok konservatif tidak puas; durasi: panjang · 2) Utamakan satu tradisi — efek: kohesi mayoritas; minoritas emigrasi, Stabilitas wilayah rapuh; durasi: panjang · 3) Dialog antar-kelompok — efek: ketegangan turun lambat; butuh modal dan waktu; durasi: sedang
- Lanjutan: SO-028
- NPC: modifier kepekaan komposisi memengaruhi bobot
- Visual: dua atap rumah ibadah dengan bayangan menyilang; peta: tidak ada

### SO-028 Kebijakan Etis Memecah Hati
- Jenis: tetap · Cakupan: negara · Era/syarat: teknologi rekayasa genetika/kloning tersedia
- Pemicu: teknologi kontroversial, penduduk sangat religius besar
- Pilihan: 1) Izinkan luas — efek: riset dan kesehatan naik; Stabilitas turun di kelompok religius; durasi: permanen · 2) Izinkan terbatas — efek: kompromi; manfaat terbatas; durasi: panjang · 3) Larang — efek: Stabilitas terjaga; riset tertinggal dan brain drain; durasi: panjang
- Lanjutan: SO-072
- NPC: skor religiusitas penduduk vs manfaat teknologi
- Visual: heliks DNA berpendar di antara dua lilin; peta: tidak ada

### SO-029 Tradisi Dipasarkan
- Jenis: tetap · Cakupan: negara · Era/syarat: pariwisata/budaya berkembang
- Pemicu: warisan budaya kaya, ekonomi jasa tumbuh, identitas pelestarian lemah
- Pilihan: 1) Promosi budaya — efek: pendapatan jasa dan pengaruh budaya naik; komersialisasi menggerus makna; durasi: panjang · 2) Lindungi ketat — efek: identitas terjaga; pendapatan lebih rendah; durasi: panjang · 3) Serahkan ke swasta — efek: investasi cepat; ketimpangan lokal naik; durasi: sedang
- Lanjutan: SO-064
- NPC: menimbang pendapatan vs identitas
- Visual: topeng tradisional bersinar di etalase; peta: situs berpendar emas

### SO-030 Gelombang Kebangkitan Budaya Populer
- Jenis: tetap · Cakupan: regional · Era/syarat: media jaringan padat
- Pemicu: produk budaya negara menyebar cepat lewat jaringan, afinitas tetangga meningkat
- Pilihan: 1) Dukung ekspor budaya — efek: afinitas dagang dan diplomatik naik; produksi lokal condong tren; durasi: panjang · 2) Biarkan organik — efek: murah; hasil tak pasti; durasi: sedang · 3) Batasi demi identitas — efek: kohesi lokal; hubungan luar menurun; durasi: sedang
- Lanjutan: SO-046
- NPC: afinitas budaya masuk skor hubungan
- Visual: gelombang warna menyebar antar negara; peta: pita warna melintasi perbatasan

## D. Migrasi & pengungsi

### SO-031 Arus Keluar Tenaga Muda
- Jenis: tetap · Cakupan: negara · Era/syarat: dorong tinggi (miskin/pekerjaan minim)
- Pemicu: emigrasi besar relatif populasi, pekerja terdidik pergi, negara tujuan lebih menarik
- Pilihan: 1) Perbaiki upah dan peluang — efek: arus menurun; kas terkuras; durasi: panjang · 2) Program diaspora — efek: kiriman uang dan jaringan naik; brain drain berlanjut; durasi: panjang · 3) Biarkan — efek: tekanan pekerja turun; kehilangan SDM, riset melambat; durasi: panjang
- Lanjutan: SO-034
- NPC: forecast SDM vs kas
- Visual: perahu dan pesawat kertas meninggalkan peta; peta: panah keluar dari provinsi

### SO-032 Pintu Perbatasan Menyempit
- Jenis: tetap · Cakupan: regional · Era/syarat: tekanan arus masuk besar relatif populasi
- Pemicu: arus masuk besar, Pekerja tidak puas lewat kebutuhan pekerjaan/upah, kebijakan imigrasi Terbuka
- Pilihan: 1) Beralih Selektif — efek: tekanan upah turun, migran terdidik diutamakan; tenaga kasar kurang; durasi: panjang · 2) Tetap Terbuka — efek: tenaga kerja melimpah; Pekerja lokal resah, integrasi lambat (D-86d); durasi: panjang · 3) Tutup — efek: tekanan pekerja turun cepat; kekurangan tenaga kerja, hubungan tetangga dingin; durasi: sedang
- Lanjutan: SO-035
- NPC: tuas imigrasi tiga tingkat lewat mesin keputusan biasa (D-127)
- Visual: gerbang perbatasan dengan lampu hijau/kuning/merah; peta: panah masuk menebal

### SO-033 Bakat Datang Karena Peluang
- Jenis: tetap · Cakupan: negara · Era/syarat: imigrasi Selektif, upah riset menarik
- Pemicu: peneliti dan terdidik asing masuk, stok SDM bertambah (brain gain)
- Pilihan: 1) Perpanjang insentif — efek: riset naik; biaya anggaran riset, warga lokal merasa tersisih; durasi: panjang · 2) Wajibkan alih ilmu ke lokal — efek: stok terdidik lokal naik; sebagian migran pergi; durasi: panjang · 3) Cukup — efek: murah; arus bisa berbalik; durasi: sedang
- Lanjutan: SO-038
- NPC: menimbang SDM (D-133) vs anggaran
- Visual: kereta bakat membawa koper laboratorium; peta: panah masuk ke kota riset

### SO-034 Keluarnya Para Pakar
- Jenis: tetap · Cakupan: negara · Era/syarat: Kelas menengah tidak puas dan kebebasan menurun
- Pemicu: brain drain, kepuasan menengah rendah, negara tetangga menarik
- Pilihan: 1) Naikkan gaji pakar — efek: sebagian bertahan; kas dan ketimpangan; durasi: sedang · 2) Perbaiki kebebasan — efek: akar teratasi; Arah bergeser demokratis, kontrol turun; durasi: panjang · 3) Tutup pintu keluar — efek: tertahan; Stabilitas jangka panjang rusak, kepercayaan turun; durasi: sedang
- Lanjutan: SO-012
- NPC: Arah menentukan pilihan
- Visual: burung-burung ilmu terbang keluar sangkar; peta: panah emigrasi

### SO-035 Pengungsi di Gerbang
- Jenis: tetap · Cakupan: regional · Era/syarat: perang atau krisis di negara tetangga
- Pemicu: arus pengungsi dari konflik/iklim tetangga melewati perbatasan, tekanan kemanusiaan; ini kondisi dunia, bukan tawaran negara AI (D-139)
- Pilihan: 1) Tampung dan integrasikan — efek: tenaga kerja dan citra naik; beban layanan, gesekan identitas; durasi: panjang · 2) Kamp sementara — efek: beban terkendali; biaya terus, kondisi memburuk; durasi: sedang · 3) Tolak — efek: tekanan domestik turun; hubungan dan citra turun, krisis di perbatasan; durasi: sedang
- Lanjutan: SO-036
- NPC: skor jaringan hubungan dan kapasitas
- Visual: barisan lampu kecil bergerak di jalan malam; peta: panah tebal dari negara tetangga

### SO-036 Tahun Pengungsi Menetap
- Jenis: tetap · Cakupan: provinsi · Era/syarat: setelah SO-035 atau pengungsi lama bertahan
- Pemicu: pengungsi menetap lama, komunitas terbentuk, budaya berbeda
- Pilihan: 1) Beri kewarganegaraan — efek: integrasi naik, Pekerja tambahan; Pekerja lokal sensitif; durasi: permanen · 2) Status tinggal terbatas — efek: tekanan reda; ketegangan lama, ekonomi informal; durasi: panjang · 3) Dorong pulang — efek: beban turun; pengungsi terpaksa, citra turun; durasi: sedang
- Lanjutan: SO-025
- NPC: forecast integrasi vs biaya
- Visual: tenda berubah jadi rumah bata berlahan; peta: pemukiman baru muncul

## E. Pendidikan

### SO-037 Sekolah Tak Terjangkau
- Jenis: tetap · Cakupan: provinsi · Era/syarat: pendidikan rendah, anggaran terbatas
- Pemicu: stok terdidik rendah, kebutuhan pendidikan kelas menengah tak terpenuhi
- Pilihan: 1) Perluas anggaran pendidikan — efek: stok terdidik naik pelan, peneliti tumbuh (D-133); kas terpakai; durasi: panjang · 2) Sekolah kejuruan — efek: pekerja terampil cepat; riset tidak tumbuh; durasi: sedang · 3) Biarkan swasta — efek: murah; akses timpang; durasi: panjang
- Lanjutan: SO-038
- NPC: forecast SDM
- Visual: bangku kelas diisi cahaya; peta: provinsi bercahaya biru

### SO-038 Kekurangan Peneliti
- Jenis: tetap · Cakupan: negara · Era/syarat: riset dibiayai besar, SDM terbatas
- Pemicu: dana riset tinggi tetapi stok peneliti rendah, hasil menurun (D-133)
- Pilihan: 1) Naikkan pendidikan — efek: stok naik lambat tetapi bertahan; hasil riset tunggu; durasi: panjang · 2) Tarik peneliti asing — efek: cepat; biaya tinggi, ketergantungan migrasi; durasi: sedang · 3) Teruskan dana — efek: sedikit gain; hasil makin menurun; durasi: memudar
- Lanjutan: SO-033
- NPC: menimbang kas dan prospek riset
- Visual: laboratorium dengan satu meja menyala; peta: tidak ada

### SO-039 Ijazah Melimpah, Pekerjaan Sedikit
- Jenis: tetap · Cakupan: negara · Era/syarat: pendidikan tinggi luas, ekonomi tidak menyerap
- Pemicu: terdidik menganggur, kepuasan Kelas menengah turun, emigrasi terdidik
- Pilihan: 1) Dorong industri bernilai tambah — efek: pekerjaan terdidik naik; investasi besar; durasi: panjang · 2) Kurangi kuota kampus — efek: biaya turun; kemajuan SDM tertahan; durasi: panjang · 3) Biarkan migrasi — efek: kiriman uang; brain drain; durasi: sedang
- Lanjutan: SO-034
- NPC: forecast ketenagakerjaan
- Visual: topi toga menumpuk di lorong kantor; peta: tidak ada

### SO-040 Kelas Tanpa Dinding
- Jenis: tetap · Cakupan: negara · Era/syarat: infrastruktur digital luas, AI pengajar tersedia
- Pemicu: akses pendidikan timpang antar-provinsi, teknologi pendidikan jarak jauh tersedia
- Pilihan: 1) Dukung penuh pendidikan digital — efek: akses naik luas; ketimpangan perangkat dan kualitas; durasi: panjang · 2) Campuran dengan guru — efek: kualitas terjaga; biaya tetap; durasi: panjang · 3) Biarkan swasta — efek: inovasi; ketimpangan melebar; durasi: panjang
- Lanjutan: SO-067
- NPC: menimbang biaya dan hasil
- Visual: jendela layar terbuka di desa terpencil; peta: provinsi terpencil menyala

## F. Urbanisasi

### SO-041 Kota Terlalu Sesak
- Jenis: tetap · Cakupan: provinsi · Era/syarat: urbanisasi cepat
- Pemicu: kepadatan tinggi, infrastruktur dan perumahan tertinggal, biaya hidup kota naik
- Pilihan: 1) Bangun perumahan dan transportasi — efek: kebutuhan kota terpenuhi; investasi besar; durasi: panjang · 2) Desentralisasi ke kota satelit — efek: tekanan turun; migrasi internal, ketimpangan; durasi: panjang · 3) Batasi pindah — efek: tekanan turun; Pekerja dan kebebasan terpukul; durasi: sedang
- Lanjutan: SO-042, SO-043
- NPC: forecast produktivitas kota vs biaya
- Visual: menara apartemen bertambah lantai; peta: kota berdenyut padat

### SO-042 Pemukiman Tak Berizin
- Jenis: tetap · Cakupan: provinsi · Era/syarat: kota besar negara berkembang
- Pemicu: pemukiman informal luas, kejahatan dan penyakit naik
- Pilihan: 1) Legalisasi dan layanan — efek: kesehatan dan keamanan naik; biaya, preseden; durasi: panjang · 2) Gusur dan relokasi — efek: ketertiban; kepuasan Pekerja anjlok, citra turun; durasi: sedang · 3) Tutup mata — efek: murah; risiko penyakit dan kejahatan; durasi: memudar
- Lanjutan: SO-008
- NPC: skor Stabilitas wilayah
- Visual: atap seng membentuk lautan; peta: pola tak teratur di tepi kota

### SO-043 Lahirnya Megakota
- Jenis: tetap · Cakupan: provinsi · Era/syarat: kota terbesar mendominasi ekonomi
- Pemicu: satu provinsi menyerap migrasi internal, ekonomi terkonsentrasi, wilayah lain menyusut
- Pilihan: 1) Dukung megakota — efek: produktivitas dan inovasi melonjak; ketimpangan wilayah melebar; durasi: permanen · 2) Sebar pusat pertumbuhan — efek: wilayah seimbang; efisiensi turun, biaya; durasi: panjang · 3) Pajak aglomerasi — efek: kas naik, subsidi ke daerah; Elite kota tidak puas; durasi: panjang
- Lanjutan: SO-045
- NPC: menimbang pertumbuhan vs risiko separatisme regional
- Visual: kota menggembung seperti jamur cahaya; peta: provinsi pusat bersinar, tepi gelap

### SO-044 Kota Pantai Tenggelam
- Jenis: tetap · Cakupan: provinsi · Era/syarat: muka laut naik, 2050-an ke atas
- Pemicu: provinsi pesisir kehilangan lahan dan penduduk (D-100c), pengungsi iklim internal
- Pilihan: 1) Tanggul dan adaptasi — efek: lahan bertahan; biaya besar dan terus-menerus; durasi: panjang · 2) Relokasi terencana — efek: korban dan kerugian turun; kehilangan kota dan identitas; durasi: permanen · 3) Biarkan — efek: kas aman; migrasi massal, kerugian output; durasi: panjang
- Lanjutan: SO-031, SO-035
- NPC: forecast kerugian iklim
- Visual: air perlahan naik di jendela lantai bawah; peta: garis pantai mundur

### SO-045 Desa Tinggal Kenangan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: migrasi ke kota berlarut
- Pemicu: provinsi agraris menyusut, produksi pangan turun, penduduk menua
- Pilihan: 1) Revitalisasi desa — efek: pangan stabil, pemuda bertahan; subsidi; durasi: panjang · 2) Mekanisasi pertanian — efek: produksi naik tanpa penduduk; Pekerja tergusur; durasi: permanen · 3) Konsolidasi lahan — efek: efisiensi; identitas lokal menghilang; durasi: panjang
- Lanjutan: SO-041
- NPC: forecast pangan
- Visual: rumah desa ditumbuhi tanaman; peta: provinsi abu kehijauan

## G. Ideologi & skandal

### SO-046 Gelombang Gagasan Baru
- Jenis: tetap · Cakupan: regional · Era/syarat: media jaringan padat, ketidakpuasan kelompok
- Pemicu: sikap kelompok bergeser lewat jaringan, kelompok tertentu merasa harapan tak terpenuhi
- Pilihan: 1) Serap tuntutan ke kebijakan — efek: kepuasan naik; biaya, preseden; durasi: panjang · 2) Redam lewat media — efek: sementara tenang; harapan menumpuk; durasi: singkat · 3) Biarkan menyebar — efek: murah; polarisasi, hasil tak pasti; durasi: sedang
- Lanjutan: SO-047
- NPC: Arah Negara menentukan serapan atau redaman
- Visual: gelombang warna merambat antar peta; peta: warna regional bergeser

### SO-047 Dua Kubu Tak Bicara
- Jenis: tetap · Cakupan: negara · Era/syarat: polarisasi lama
- Pemicu: kepercayaan antarkelompok rendah, media terpolarisasi, kebijakan sulit disepakati
- Pilihan: 1) Forum rekonsiliasi nasional — efek: ketegangan turun pelan; butuh modal politik; durasi: panjang · 2) Satu proyek bersama — efek: kohesi naik; biaya; durasi: sedang · 3) Manfaatkan perpecahan — efek: kendali pusat naik; Stabilitas rapuh, Arah ke otoriter; durasi: sedang
- Lanjutan: SO-057
- NPC: Arah dan sifat pemimpin menimbang
- Visual: dua tangga terpisah jurang; peta: tidak ada

### SO-048 Skandal Proyek Raksasa
- Jenis: tetap · Cakupan: negara · Era/syarat: megaproyek berjalan, korupsi tinggi
- Pemicu: korupsi meningkat, proyek besar mangkrak, kepercayaan turun
- Pilihan: 1) Audit terbuka — efek: kepercayaan pulih, korupsi turun; elite terdampak, proyek tertunda; durasi: panjang · 2) Salahkan pelaksana — efek: modal politik terjaga; masalah sistemik tetap; durasi: singkat · 3) Tutupi — efek: stabil sesaat; risiko skandal lebih besar (SO-049); durasi: memudar
- Lanjutan: SO-049, SO-023
- NPC: Korup memilih 3
- Visual: gedung setengah jadi dengan retak berlapis emas; peta: proyek bertanda merah

### SO-049 Dokumen Bocor
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-048 atau korupsi lama; era internet dan seterusnya
- Pemicu: informasi rahasia tersebar, transparansi rendah, media bebas
- Pilihan: 1) Akui dan reformasi — efek: kepercayaan pulih pelan; elite tertekan; durasi: panjang · 2) Bantah — efek: sementara aman; kepercayaan turun jika bukti terbukti; durasi: sedang · 3) Tekan media — efek: informasi tertutup; kebebasan pers turun, Arah ke otoriter; durasi: sedang
- Lanjutan: SO-023
- NPC: Arah Negara menimbang
- Visual: kertas bertebaran menerbangi kota; peta: tidak ada

### SO-050 Kartel Menguasai Pasar Lokal
- Jenis: tetap · Cakupan: provinsi · Era/syarat: kejahatan terorganisasi + lemahnya pengawasan
- Pemicu: aktor kejahatan menguasai provinsi, menyuap aparat (D-100e)
- Pilihan: 1) Operasi besar — efek: kendali pulih; korban, biaya; durasi: sedang · 2) Negosiasi pembagian — efek: tenang; korupsi dan legitimasi memburuk; durasi: panjang · 3) Isolasi ekonomi — efek: kas tertekan kartel; provinsi miskin; durasi: panjang
- Lanjutan: SO-008
- NPC: lewat forecast keamanan
- Visual: bayangan topi menutupi peta provinsi; peta: provinsi bergaris gelap

### SO-051 Penolakan Teknologi
- Jenis: tetap · Cakupan: negara · Era/syarat: otomasi cepat, pekerja tergusur
- Pemicu: kebutuhan pekerjaan Pekerja terabaikan, teknologi baru dituduh penyebab
- Pilihan: 1) Perlambat adopsi — efek: pekerjaan terjaga; produktivitas dan daya saing turun; durasi: sedang · 2) Pelatihan ulang besar-besaran — efek: transisi mulus; biaya tinggi; durasi: panjang · 3) Dorong terus — efek: efisiensi; Pekerja tidak puas, Stabilitas turun; durasi: panjang
- Lanjutan: SO-067
- NPC: forecast pekerjaan vs produktivitas
- Visual: roda gigi dan tangan saling dorong; peta: tidak ada

## H. Pemimpin

### SO-052 Pemimpin Jatuh Sakit
- Jenis: tetap · Cakupan: negara · Era/syarat: pemimpin tua atau stres panjang
- Pemicu: kesehatan pemimpin menurun, agenda berjalan, usia pemimpin tinggi
- Pilihan: 1) Rahasiakan — efek: stabil sesaat; risiko guncangan jika terbongkar; durasi: singkat · 2) Umumkan dan delegasi — efek: transparansi; efektivitas agenda turun; durasi: sedang · 3) Percepat rotasi terencana — efek: transisi terkendali; agenda terputus; durasi: sedang
- Lanjutan: SO-053
- NPC: sifat pemimpin dan Arah
- Visual: lampu kerja di kantor redup; peta: tidak ada

### SO-053 Pemimpin Wafat Mendadak
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-052 atau acak langka (D-69)
- Pemicu: pemimpin wafat, tidak ada rotasi terjadwal
- Pilihan: 1) Penerus dari lingkaran lama — efek: kesinambungan; sifat serupa; durasi: sedang · 2) Pemimpin dari luar lingkaran — efek: perubahan arah kecil; elite lama resah; durasi: sedang · 3) Dewan transisi — efek: stabil; keputusan lambat, modal politik tertahan; durasi: singkat
- Lanjutan: SO-054
- NPC: bobot Elite dan Militer
- Visual: bendera setengah tiang pelan; peta: bendera bergetar

### SO-054 Wajah Baru, Sifat Baru
- Jenis: tetap · Cakupan: negara · Era/syarat: rotasi pemimpin berlangsung
- Pemicu: rotasi pemimpin, sifat dan agenda baru berpengaruh
- Pilihan: 1) Dukung agenda baru — efek: bonus agenda mendekat; modal terpakai; durasi: sedang · 2) Pertahankan haluan lama — efek: kesinambungan; agenda baru terhambat; durasi: sedang · 3) Seimbangkan — efek: risiko rendah; hasil sedang; durasi: sedang
- Lanjutan: SO-055, SO-056
- NPC: forecast kecocokan sifat dan keadaan
- Visual: kunci berpindah tangan; peta: tidak ada

### SO-055 Agenda Terwujud
- Jenis: tetap · Cakupan: negara · Era/syarat: agenda pemimpin tercapai
- Pemicu: kondisi agenda terpenuhi (industrialisasi, swasembada, dsb.)
- Pilihan: 1) Nikmati bonus — efek: modifier bonus sesuai agenda; durasi: sedang · 2) Tetapkan sasaran lebih tinggi — efek: bonus lebih besar kelak; modal terpakai; durasi: panjang · 3) Investasikan hasil ke sektor lain — efek: keseimbangan; bonus agenda berkurang; durasi: sedang
- Lanjutan: –
- NPC: forecast agenda berikutnya
- Visual: kembang api kecil di atas peta; peta: ikon agenda berpendar

### SO-056 Agenda Gagal
- Jenis: tetap · Cakupan: negara · Era/syarat: agenda mandek dan pemimpin menua/berotasi
- Pemicu: kemajuan agenda tidak tercapai sampai habis masa
- Pilihan: 1) Akui kegagalan — efek: kepercayaan terjaga; bonus hilang; durasi: singkat · 2) Alihkan ke agenda baru — efek: arah baru; modal terpakai; durasi: sedang · 3) Tuduh pihak lain — efek: elite lain terdampak; kepercayaan turun; durasi: sedang
- Lanjutan: SO-014
- NPC: Korup memilih 3
- Visual: kertas rencana robek perlahan; peta: tidak ada

## I. Separatisme, negara baru, keruntuhan (sangat langka)

### SO-057 Provinsi dalam Daftar Risiko
- Jenis: tetap · Cakupan: provinsi · Era/syarat: Stabilitas rendah, identitas kuat (D-70, peringatan dini UI)
- Pemicu: provinsi tertentu dengan Stabilitas rendah dan otonomi minim, komposisi etnis/agama terkonsentrasi (D-86)
- Pilihan: 1) Beri otonomi — efek: risiko turun; kendali pusat menurun, preseden; durasi: permanen · 2) Investasi khusus — efek: kebutuhan wilayah pulih; kas terkuras; durasi: panjang · 3) Pasukan tambahan — efek: kendali; identitas terluka, risiko meningkat jangka panjang; durasi: sedang
- Lanjutan: SO-058
- NPC: skor risiko separatisme
- Visual: retakan merambat di atas satu provinsi; peta: provinsi berkedip kuning

### SO-058 Seruan Pemisahan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: berlanjut dari SO-057, SANGAT LANGKA
- Pemicu: Stabilitas sangat rendah lama, kelompok kuat dan terorganisasi, rezim lemah
- Pilihan: 1) Negosiasi — efek: kemerdekaan dengan syarat damai (D-100a) atau otonomi luas; kehilangan wilayah; durasi: permanen · 2) Tekan dengan militer — efek: kendali; perang saudara risiko, hubungan dunia turun; durasi: sedang · 3) Kompromi federal — efek: bentuk kekuasaan baru; modal politik terkuras; durasi: panjang
- Lanjutan: SO-059, SO-060
- NPC: bobot Militer dan risiko
- Visual: bendera daerah baru dikibarkan di bukit; peta: garis provinsi menebal

### SO-059 Negara Baru Lahir
- Jenis: tetap · Cakupan: regional · Era/syarat: separatisme berhasil (D-100b)
- Pemicu: provinsi memisah, nama dan bendera procedural dibangkitkan dari budaya wilayah asal
- Pilihan: 1) Akui — efek: hubungan baik dengan negara baru; kehilangan wilayah diakui; durasi: permanen · 2) Tolak dan sanksi — efek: kehormatan dalam negeri terjaga; konflik berkepanjangan; durasi: panjang · 3) Kerja sama ekonomi — efek: pasar tetap terbuka; legitimasi pusat tersisa; durasi: panjang
- Lanjutan: –
- NPC: negara lain menilai afinitas etnis/agama (D-86b)
- Visual: bendera baru terbit di peta; peta: provinsi berubah warna jadi entitas baru

### SO-060 Pecahnya Pasukan
- Jenis: tetap · Cakupan: negara · Era/syarat: tingkat ekstrem, perang saudara SANGAT LANGKA (D-70, D-71)
- Pemicu: Stabilitas ekstrem, Militer terpecah, faksi memihak
- Pilihan: 1) Satukan lewat konsesi — efek: faksi bergabung kembali; kekuasaan elite/militer naik, Arah bergeser; durasi: panjang · 2) Perang penuh — efek: potensi kemenangan cepat; korban besar, kerusakan; durasi: sedang · 3) Mundur ke inti — efek: pertahankan inti; wilayah hilang; durasi: panjang
- Lanjutan: SO-061, SO-062
- NPC: forecast kekuatan faksi
- Visual: bendera robek dua; peta: wilayah terbelah dua warna

### SO-061 Negara di Ujung Tanduk
- Jenis: tetap · Cakupan: negara · Era/syarat: ekstrem berkepanjangan; negara pemain runtuh = GAME OVER (D-105b)
- Pemicu: Stabilitas ekstrem lama, kas habis, banyak provinsi lepas
- Pilihan: 1) Mobilisasi total — efek: peluang bertahan; sumber daya terkuras, Arah otoriter; durasi: singkat · 2) Serahkan wilayah — efek: inti bertahan; kehilangan banyak provinsi; durasi: permanen · 3) Cari penyelamat luar — efek: kemungkinan stabil; kehilangan kedaulatan sebagian; durasi: panjang
- Lanjutan: SO-062
- NPC: lewat forecast bertahan atau runtuh
- Visual: menara pecah di langit abu; peta: negara menyusut

### SO-062 Setelah Badai
- Jenis: tetap · Cakupan: negara · Era/syarat: pascakrisis stabil kembali
- Pemicu: Stabilitas pulih dari tingkat ekstrem, sisa trauma
- Pilihan: 1) Rekonsiliasi nasional — efek: kohesi naik; keadilan penuh tertunda; durasi: panjang · 2) Bangun ulang ekonomi — efek: produksi pulih; luka sosial menetap; durasi: panjang · 3) Konsolidasi kekuatan — efek: kendali; kebebasan menurun; durasi: sedang
- Lanjutan: –
- NPC: forecast pemulihan
- Visual: tunas tumbuh dari retakan beton; peta: warna hijau muda menyebar

## J. Perayaan, landmark, warisan

### SO-063 Megaproyek Selesai, Pilih Rancangan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: megaproyek benar-benar selesai (D-130, D-131)
- Pemicu: landmark/megaproyek selesai; rancangan dibangkitkan dari kit budaya, teknologi, seed
- Pilihan: 1) Rancangan A (monumental) — efek: gengsi dan pariwisata naik; biaya perawatan; durasi: permanen · 2) Rancangan B (fungsional) — efek: efisiensi layanan naik; daya tarik sedang; durasi: permanen · 3) Rancangan C (hijau/simbolik) — efek: identitas dan lingkungan naik; fungsi sedang; durasi: permanen
- Lanjutan: SO-064
- NPC: memilih lewat mesin keputusan menurut gaya negara
- Visual: tiga siluet landmark berpendar, pilih satu; peta: landmark baru muncul

### SO-064 Hari Bangsa
- Jenis: tetap · Cakupan: negara · Era/syarat: identitas kuat dan landmark baru
- Pemicu: kohesi tinggi, capaian nasional baru (landmark, agenda)
- Pilihan: 1) Perayaan besar — efek: kohesi dan citra naik sementara; biaya, pemborosan; durasi: singkat · 2) Dana ke kesejahteraan — efek: kebutuhan terpenuhi; euforia kurang; durasi: sedang · 3) Perayaan bersama tetangga — efek: hubungan naik; identitas sedikit encer; durasi: sedang
- Lanjutan: –
- NPC: skor kohesi dan citra
- Visual: lampion naik di langit kota; peta: landmark bersinar

### SO-065 Warisan Era
- Jenis: tetap · Cakupan: global · Era/syarat: tujuan era dinilai (12 3.14)
- Pemicu: kondisi dunia mencapai batas era, tujuan era dievaluasi
- Pilihan: 1) Tuntaskan tujuan era — efek: skor warisan naik; sumber daya terpakai; durasi: permanen · 2) Alihkan ke kesejahteraan — efek: kepuasan naik; skor warisan lebih rendah; durasi: panjang · 3) Biarkan berjalan — efek: tidak ada biaya; peluang terlewat; durasi: sedang
- Lanjutan: SO-083
- NPC: menimbang skor warisan dan kebutuhan
- Visual: halaman buku sejarah terbalik; peta: ringkasan era

### SO-066 Situs Warisan Terdaftar
- Jenis: tetap · Cakupan: provinsi · Era/syarat: situs budaya tua terpelihara
- Pemicu: warisan budaya kaya, pariwisata dan pengaruh budaya berkembang
- Pilihan: 1) Lindungi total — efek: identitas dan pengaruh naik; pembangunan terhambat; durasi: permanen · 2) Pemanfaatan terbatas — efek: pendapatan dan gengsi; risiko kerusakan; durasi: panjang · 3) Biarkan pembangunan — efek: ekonomi naik; kehilangan identitas; durasi: permanen
- Lanjutan: SO-029
- NPC: skor identitas dan ekonomi
- Visual: situs tua dalam kubah cahaya; peta: situs berpendar

## K. Era masa depan

### SO-067 Pekerjaan yang Menghilang
- Jenis: tetap · Cakupan: negara · Era/syarat: AI tinggi dan robotika luas, 2100-an
- Pemicu: otomasi menggantikan tenaga kerja, kebutuhan pekerjaan Pekerja tak terpenuhi
- Pilihan: 1) Pendapatan dasar — efek: kebutuhan dan Stabilitas terjaga; beban fiskal besar, insentif kerja turun; durasi: permanen · 2) Latih ulang dan ciptakan pekerjaan baru — efek: pekerja bergeser; hasil lambat; durasi: panjang · 3) Pajak otomasi — efek: kas dan pekerjaan terjaga; inovasi dan investasi turun; durasi: panjang
- Lanjutan: SO-068
- NPC: forecast pekerjaan vs Stabilitas
- Visual: kerah pekerja kosong bergantung; peta: pabrik bersinar tanpa orang

### SO-068 Makna Tanpa Kerja
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-067, otomasi luas
- Pemicu: kebutuhan makna/pengakuan kelompok tak terpenuhi, kepuasan psikososial turun
- Pilihan: 1) Dana seni dan komunitas — efek: kohesi dan identitas naik; kas terpakai; durasi: panjang · 2) Wajib kontribusi sipil — efek: pengakuan naik; kebebasan terbatas; durasi: sedang · 3) Biarkan — efek: murah; kepuasan dan kelahiran turun; durasi: panjang
- Lanjutan: –
- NPC: menimbang kebutuhan dan kas
- Visual: kursi kosong di taman cerah; peta: tidak ada

### SO-069 Penasihat AI Menolak Perintah
- Jenis: tetap · Cakupan: negara · Era/syarat: AI tinggi, penasihat digital menjalankan rutinitas
- Pemicu: AI penasihat mengurus urusan dalam negeri, kebijakan melawan indikator
- Pilihan: 1) Patuhi AI — efek: indikator membaik; kontrol dan kepercayaan menyempit; durasi: panjang · 2) Timpa — efek: kontrol penuh; kinerja turun; durasi: sedang · 3) Audit transparansi — efek: kepercayaan naik; butuh waktu dan biaya; durasi: sedang
- Lanjutan: –
- NPC: forecast kinerja vs kepercayaan
- Visual: lampu hologram menggeleng; peta: tidak ada

### SO-070 Terapi Penuaan Pertama
- Jenis: tetap · Cakupan: negara · Era/syarat: bioteknologi maju, belanja kesehatan tinggi
- Pemicu: terapi perpanjangan usia tersedia, kebutuhan kesehatan lansia tinggi
- Pilihan: 1) Akses publik luas — efek: harapan hidup naik, produktivitas lansia pulih; beban pensiun dan biaya; durasi: permanen · 2) Akses berbayar — efek: kas naik; ketimpangan usia melebar, Pekerja resah; durasi: panjang · 3) Batasi demi etika — efek: Stabilitas religius terjaga; brain drain medis; durasi: panjang
- Lanjutan: SO-071
- NPC: skor biaya fiskal vs kepuasan
- Visual: jam pasir berputar lambat; peta: tidak ada

### SO-071 Generasi Tua Tak Pensiun
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-070
- Pemicu: usia produktif memanjang, pekerja muda sulit naik, struktur umur bergeser
- Pilihan: 1) Reformasi karier dan rotasi — efek: peluang muda naik; keahlian senior berkurang; durasi: panjang · 2) Biarkan — efek: pengalaman tetap; mobilitas generasi muda turun; durasi: panjang · 3) Pensiun dini berbayar — efek: kuota terbuka; beban fiskal; durasi: sedang
- Lanjutan: –
- NPC: forecast tenaga kerja dan fiskal
- Visual: dua generasi di satu tangga; peta: tidak ada

### SO-072 Tubuh yang Ditingkatkan
- Jenis: tetap · Cakupan: negara · Era/syarat: augmentasi/rekayasa genetika tersedia
- Pemicu: teknologi augmentasi tersedia, ketimpangan akses, kontroversi etika (D-86e)
- Pilihan: 1) Standar medis saja — efek: aman dan merata; potensi riset terbatas; durasi: panjang · 2) Pasar bebas — efek: inovasi tinggi; ketimpangan dan resah; durasi: panjang · 3) Larang — efek: Stabilitas religius; brain drain, tertinggal; durasi: panjang
- Lanjutan: SO-073
- NPC: skor religiusitas dan manfaat
- Visual: siluet manusia dengan garis sirkuit bercahaya; peta: tidak ada

### SO-073 Dua Kelas Manusia
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-072, ketimpangan augmentasi tinggi
- Pemicu: ketimpangan kemampuan terbentuk, kepuasan relatif Pekerja turun
- Pilihan: 1) Subsidi akses — efek: kesenjangan turun; kas terkuras; durasi: panjang · 2) Batasi augmentasi non-medis — efek: kesetaraan; inovasi tertahan; durasi: panjang · 3) Biarkan — efek: efisiensi; Stabilitas rapuh, kelas mapan; durasi: permanen
- Lanjutan: SO-007
- NPC: Arah Negara menentukan
- Visual: dua tangga dengan lampu berbeda; peta: tidak ada

### SO-074 Pikiran Digital Pertama
- Jenis: tetap · Cakupan: global · Era/syarat: teknologi pikiran digital tersedia, 2200-an
- Pemicu: entitas pikiran digital berfungsi, status hukum belum jelas
- Pilihan: 1) Akui hak penuh — efek: etika dan legitimasi naik; hukum kerja, kewarganegaraan rumit; durasi: permanen · 2) Alat saja — efek: manfaat tenaga; kontroversi, risiko etika; durasi: panjang · 3) Larang — efek: Stabilitas religius terjaga; tertinggal, pasar gelap; durasi: panjang
- Lanjutan: SO-075
- NPC: skor etika dan daya saing
- Visual: kepala siluet dengan jaringan cahaya; peta: titik cahaya di pusat data

### SO-075 Hak Pikiran Digital
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-074 diakui
- Pemicu: pikiran digital menuntut hak kerja dan perlindungan
- Pilihan: 1) Beri status warga — efek: tenaga kerja dan inovasi naik; kuota dan suara ke populasi baru; durasi: permanen · 2) Status khusus berbatas — efek: kompromi; ketegangan tetap; durasi: panjang · 3) Tolak — efek: Pekerja manusia puas; konflik etika dan tenaga hilang; durasi: panjang
- Lanjutan: SO-076
- NPC: menimbang bobot kelompok
- Visual: pintu digital terbuka di perpustakaan; peta: tidak ada

### SO-076 Pekerja Digital Berserikat
- Jenis: tetap · Cakupan: negara · Era/syarat: setelah SO-075, populasi digital besar
- Pemicu: tenaga kerja digital besar, upah dan daya beli bergeser
- Pilihan: 1) Atur upah dan jam — efek: Pekerja manusia aman; efisiensi turun; durasi: panjang · 2) Biarkan pasar — efek: produksi naik; Pekerja manusia tergusur; durasi: panjang · 3) Pajak entitas digital — efek: kas naik; ruang digital berpindah ke negara lain; durasi: panjang
- Lanjutan: –
- NPC: forecast fiskal dan Stabilitas
- Visual: pekerja manusia dan hologram bersebelahan; peta: tidak ada

### SO-077 Koloni Pertama Berdiri
- Jenis: tetap · Cakupan: global · Era/syarat: teknologi koloni antariksa, 2300+ (D-100d)
- Pemicu: koloni berpenghuni dengan kebutuhan oksigen/energi/transport khas
- Pilihan: 1) Dukung penuh — efek: koloni stabil dan loyal; biaya besar; durasi: panjang · 2) Koloni mandiri secara ekonomi — efek: beban turun; otonomi dan risiko pemisahan naik; durasi: panjang · 3) Fokus ke bumi — efek: kas aman; koloni tertinggal, citra turun; durasi: sedang
- Lanjutan: SO-078
- NPC: skor jarak, biaya, dan manfaat sumber daya
- Visual: kubah kecil di permukaan bulan; peta: provinsi koloni muncul

### SO-078 Koloni Menuntut Otonomi
- Jenis: tetap · Cakupan: regional · Era/syarat: koloni mandiri secara ekonomi, jarak tinggi
- Pemicu: kebutuhan identitas dan otonomi koloni tak terpenuhi, latensi tinggi
- Pilihan: 1) Beri otonomi luas — efek: loyalitas terjaga; kendali menurun; durasi: permanen · 2) Pertahankan pusat — efek: kendali; risiko pemisahan; durasi: sedang · 3) Perjanjian khusus — efek: kompromi; kerja sama sumber daya; durasi: panjang
- Lanjutan: SO-079
- NPC: skor risiko pemisahan
- Visual: garis kabel menegang antara bumi dan koloni; peta: koloni bergaris putus-putus

### SO-079 Koloni Menjadi Negara
- Jenis: tetap · Cakupan: global · Era/syarat: separatisme koloni, SANGAT LANGKA (D-100d)
- Pemicu: koloni stabil, identitas kuat, kepuasan induk rendah
- Pilihan: 1) Akui — efek: kemitraan dagang; kehilangan provinsi; durasi: permanen · 2) Tolak — efek: kehormatan; konflik jarak jauh mahal; durasi: panjang · 3) Pajak transisi — efek: pendapatan sementara; hubungan dingin; durasi: sedang
- Lanjutan: SO-080
- NPC: negara lain menilai hubungan koloni
- Visual: bendera baru di bawah langit hitam; peta: entitas koloni baru

### SO-080 Budaya Antariksa
- Jenis: tetap · Cakupan: regional · Era/syarat: generasi lahir di koloni
- Pemicu: generasi koloni membentuk identitas baru, bahasa bergeser
- Pilihan: 1) Dukung budaya baru — efek: identitas koloni dan pengaruh budaya naik; ikatan dengan bumi menipis; durasi: panjang · 2) Pertahankan ikatan lama — efek: kohesi dengan induk; koloni merasa dikendalikan; durasi: panjang · 3) Biarkan — efek: murah; identitas terpisah; durasi: memudar
- Lanjutan: –
- NPC: skor afinitas
- Visual: lukisan kubah koloni bergambar bintang; peta: tidak ada

### SO-081 Negara Menyatu, Bangsa Menyusut
- Jenis: tetap · Cakupan: global · Era/syarat: persatuan antar-negara menguat (12 3.4), era pasca-nasional
- Pemicu: jaringan perdagangan/keamanan padat, kedaulatan dinilai lebih mahal daripada manfaat bersama (kondisi dunia, bukan tawaran kartu diplomatik, D-139)
- Pilihan: 1) Perdalam persatuan — efek: skala riset dan keamanan naik; kedaulatan dan identitas nasional menurun; durasi: permanen · 2) Pertahankan kedaulatan — efek: identitas dan kontrol; biaya sendiri naik; durasi: panjang · 3) Persatuan fungsional — efek: kompromi; manfaat sebagian; durasi: panjang
- Lanjutan: –
- NPC: menimbang kebutuhan keamanan/riset vs kedaulatan
- Visual: peta bergabung seperti kepingan puzzle; peta: batas negara memudar

### SO-082 Kota Tak Berpenghuni Biologis
- Jenis: tetap · Cakupan: provinsi · Era/syarat: populasi menyusut lama, otomasi tinggi, pikiran digital sebagian
- Pemicu: provinsi hampir tanpa penghuni biologis, infrastruktur terawat mesin
- Pilihan: 1) Pertahankan sebagai pusat otomasi — efek: produksi terjaga; identitas lokal hilang; durasi: panjang · 2) Rehabilitasi ekologi — efek: alam pulih; hasil ekonomi turun; durasi: permanen · 3) Relokasi pendatang — efek: terisi; integrasi dan biaya; durasi: panjang
- Lanjutan: –
- NPC: skor produksi vs identitas
- Visual: lampu kota menyala tanpa siluet manusia; peta: provinsi hijau/abu bercahaya

### SO-083 Melewati 2500
- Jenis: tetap · Cakupan: global · Era/syarat: pemain boleh lanjut setelah layar akhir (D-105a), pohon riset sudah habis
- Pemicu: tahun akhir terlewati, tidak ada riset baru, kronik dan skor warisan sudah ditampilkan
- Pilihan: 1) Lanjutkan bermain — efek: tidak ada riset baru; hanya konsolidasi dan stabilitas; durasi: panjang · 2) Serahkan ke penasihat AI — efek: urusan dalam negeri otomatis (D-73); kontrol minimal; durasi: panjang · 3) Akhiri sesi — efek: kronik final dan peringkat; durasi: permanen
- Lanjutan: –
- NPC: tidak berlaku (hanya pemain)
- Visual: matahari terbit atas buku sejarah; peta: ringkasan akhir

---

## Keluarga event procedural

Pola umum: sebuah keluarga = templat dengan SLOT (siapa/apa/di mana/seberapa) yang diisi dari state (kebutuhan, kepuasan, Stabilitas, demografi, teknologi, komposisi etnis/agama sebagai modifier) + seed deterministik; teks dari template naratif (12 3.2); akibat paket modifier/stok. Pilihan selalu 2-3 dengan trade-off dan bertaraf nasional. Bila pasangan slot sama persis, event tidak dibangkitkan dua kali dalam jangka sebuah cooldown. NPC memutuskan lewat forecast scoring (11 3.4). Tidak ada tawaran/permintaan negara AI (D-139).

### SOF-01 Keluarga Kebutuhan Pokok Terjepit
- Slot: komoditas pokok (pangan/energi/air/perumahan), provinsi terdampak, kelompok terdampak, penyebab (harga, musim, pasokan).
- Generasi: komoditas pokok dengan harga tertinggi relatif pendapatan; kelompok dengan kepuasan terendah; seed memilih penyebab dari faktor yang aktif.
- Pilihan khas: subsidi (kas keluar, kepuasan naik) · kontrol harga (distorsi, kelangkaan) · biarkan pasar (kas aman, Pekerja terpukul).
- Contoh: (1) Beras Mahal di Provinsi Barat; (2) Tarif Listrik Menggerus Rumah Tangga; (3) Air Bersih Jadi Barang Langka; (4) Sewa Hunian Menelan Gaji.

### SOF-02 Keluarga Tekanan Demografi
- Slot: arah (kelahiran turun / penuaan / ledakan muda), kelompok umur, provinsi, kesiapan layanan.
- Generasi: struktur umur kasar vs kapasitas layanan; biaya hidup (D-115) menentukan arah kelahiran.
- Pilihan khas: tunjangan/insentif · imigrasi tenaga kerja · otomasi/pensiun reformasi.
- Contoh: (1) Sekolah Ditutup di Provinsi Tua; (2) Kekurangan Perawat Lansia; (3) Generasi Muda Meledak di Pinggiran Kota; (4) Pekerja Tersisa di Sektor Rentan.

### SOF-03 Keluarga Skandal Korupsi
- Slot: sektor (infrastruktur, pengadaan, perizinan, pajak), pelaku (elite, birokrat, pemimpin), skala, pengawasan.
- Generasi: sifat pemimpin Korup, pengawasan lemah, megaproyek berjalan; skala dari anggaran sektor.
- Pilihan khas: audit terbuka (kepercayaan naik, modal terpakai) · tutupi (stabil sesaat, risiko membesar) · tumbalkan (murah, masalah tetap).
- Contoh: (1) Pengadaan Alat Kesehatan Dimark-up; (2) Izin Tambang Dijual; (3) Dana Bencana Dialihkan; (4) Proyek Jembatan Setengah Jadi.

### SOF-04 Keluarga Agenda & Modal Politik
- Slot: agenda pemimpin, hambatan (kebutuhan, kelompok, sumber daya), sisa modal politik, tenggat.
- Generasi: kemajuan agenda vs kebutuhan nyata dan modal.
- Pilihan khas: lanjutkan · sesuaikan · tinggalkan (bonus vs Stabilitas vs modal).
- Contoh: (1) Swasembada Terhadang Kekeringan; (2) Industrialisasi Menabrak Pekerja; (3) Modernisasi Militer Memakan Pendidikan; (4) Agenda Hijau Menahan Investasi.

### SOF-05 Keluarga Kepercayaan Kelompok
- Slot: kelompok sosial (Pekerja/Menengah/Elite/Militer), kebutuhan yang tak terpenuhi, tingkat modifier aktif.
- Generasi: kelompok dengan kepuasan terendah tertimbang bobot; kebutuhan dari tooltip sebab (D-57).
- Pilihan khas: penuhi kebutuhan (biaya) · kompensasi simbolis (cepat, memudar) · tahan (Stabilitas turun).
- Contoh: (1) Pekerja Menuntut Upah Layak; (2) Menengah Menolak Pajak Baru; (3) Elite Menahan Modal; (4) Militer Menuntut Perlengkapan.

### SOF-06 Keluarga Gelombang Migrasi
- Slot: arah (masuk/keluar/internal), asal-tujuan, pendorong (iklim, perang, pekerjaan), komposisi etnis/agama, skala.
- Generasi: dorong-tarik (D-127) dari kebutuhan, jaringan, harga/upah; tanpa gelombang berskrip.
- Pilihan khas: Tertutup/Selektif/Terbuka (tekanan upah vs tenaga kerja vs integrasi) · program integrasi · batasi pergerakan internal.
- Contoh: (1) Petani Meninggalkan Delta Kering; (2) Teknisi Pindah ke Negara Tetangga; (3) Arus Pekerja Musiman ke Kota Pelabuhan; (4) Keluarga Pesisir Mengungsi ke Pedalaman.

### SOF-07 Keluarga Pengungsi & Penampungan
- Slot: asal (perang/iklim/runtuh), skala relatif populasi, kapasitas layanan, kedekatan budaya.
- Generasi: arus nyata dari negara tetangga/internal; kapasitas dari infrastruktur dan anggaran.
- Pilihan khas: integrasi · kamp sementara · tolak (tekanan domestik, citra, biaya).
- Contoh: (1) Warga Perbatasan Berduyun; (2) Korban Banjir Internal Menumpuk; (3) Pelarian dari Negara yang Runtuh; (4) Tenaga Terdidik di Antara Pengungsi.

### SOF-08 Keluarga Kota Tumbuh
- Slot: provinsi, kendala (perumahan, transport, air, kejahatan), tahap (kota, metropolitan, megakota).
- Generasi: kepadatan, infrastruktur, ketimpangan; tahap dari ukuran relatif.
- Pilihan khas: investasi infrastruktur · desentralisasi · batasi pindah.
- Contoh: (1) Macet Mengunci Pusat Kota; (2) Air Kota Menipis; (3) Kawasan Kumuh di Tepi Rel; (4) Kota Satelit Kehabisan Layanan.

### SOF-09 Keluarga Pendidikan & SDM
- Slot: jenjang (dasar/kejuruan/tinggi/riset), kendala (kualitas, akses, absorpsi), provinsi.
- Generasi: stok terdidik vs peneliti vs lapangan kerja (D-133).
- Pilihan khas: anggaran pendidikan · tarik talenta asing · fokus kejuruan.
- Contoh: (1) Kampus Penuh, Laboratorium Kosong; (2) Guru Pindah ke Sektor Swasta; (3) Lulusan Teknik Menganggur; (4) Peneliti Muda Pergi Luar Negeri.

### SOF-10 Keluarga Ideologi & Opini
- Slot: gagasan (kesetaraan, kebebasan, tradisi, teknologi), kelompok pembawa, saluran media, kecepatan.
- Generasi: harapan yang meninggi vs kondisi, jaringan sosial (blok 7), kebebasan pers.
- Pilihan khas: serap · redam · biarkan.
- Contoh: (1) Seruan Pajak Lebih Adil; (2) Gerakan Kembali ke Akar; (3) Gelombang Sikap Anti-otomasi; (4) Gagasan Kebebasan Digital Menyebar.

### SOF-11 Keluarga Identitas & Budaya
- Slot: unsur identitas (bahasa, tradisi, kota, simbol), wilayah, ancaman/peluang (media, migrasi).
- Generasi: stok identitas regional dan pengaruh media; komposisi etnis/agama sebagai modifier saja (D-86).
- Pilihan khas: lindungi (biaya) · promosi ekspor (komersialisasi) · biarkan (memudar).
- Contoh: (1) Festival Panen Kehilangan Peserta; (2) Dialek Kota Menyatu dengan Pendatang; (3) Kerajinan Lokal Diekspor; (4) Lagu Daerah Menjadi Lagu Nasional.

### SOF-12 Keluarga Pemimpin
- Slot: sifat pemimpin, kondisi (kesehatan, popularitas, skandal), agenda aktif, rotasi terdekat.
- Generasi: sifat/usia/stres dan agenda; kejadian acak langka dari pemicu angka.
- Pilihan khas: transparansi · delegasi · percepat rotasi.
- Contoh: (1) Pemimpin Kelelahan di Tengah Krisis; (2) Pemimpin Populer Menahan Reformasi; (3) Pemimpin Hawkish Menghadapi Tetangga; (4) Pemimpin Ekonom Dihadang Utang.

### SOF-13 Keluarga Peringatan Separatisme
- Slot: provinsi risiko, identitas (etnis/agama/bahasa/regional), pemicu (Stabilitas rendah lama, ketimpangan), kapasitas lokal.
- Generasi: SANGAT LANGKA; hanya pada tingkat ekstrem dan kondisi bersama; peringatan ditampilkan di UI (D-106).
- Pilihan khas: otonomi · investasi · tekanan.
- Contoh: (1) Provinsi Pegunungan Menimbang Jarak; (2) Delta Menuntut Bagian Pendapatan; (3) Pulau Terluar Mengabaikan Pusat; (4) Kota Dagang Mencari Aturan Sendiri.

### SOF-14 Keluarga Pascakrisis & Pemulihan
- Slot: jenis krisis (utang, perang saudara, bencana), tahap (puncak, pemulihan), kapasitas.
- Generasi: transisi tahap dari angka (Stabilitas, kas, kebutuhan).
- Pilihan khas: bangun ulang · rekonsiliasi · konsolidasi.
- Contoh: (1) Kota Dipulihkan Setelah Konflik; (2) Utang Dijadwal Ulang; (3) Kepercayaan Pelan-pelan Pulih; (4) Provinsi Kembali Berproduksi.

### SOF-15 Keluarga Landmark & Perayaan
- Slot: jenis (megaproyek, hari nasional, penghargaan), gaya budaya, tingkat teknologi, seed (D-131).
- Generasi: dari megaproyek selesai (D-130) atau capaian kohesi; tiga rancangan procedural.
- Pilihan khas: monumental · fungsional · simbolis/hijau.
- Contoh: (1) Menara Gerbang Kota Baru; (2) Pusat Riset Terpadu; (3) Taman Raya Bangsa; (4) Jembatan Pemersatu Provinsi.

### SOF-16 Keluarga Masyarakat AI
- Slot: sektor terdampak, tingkat otomasi, kelompok terdampak, kebijakan (pajak, pendapatan dasar, pelatihan).
- Generasi: otomasi + kebutuhan pekerjaan; teknologi AI aktif.
- Pilihan khas: pendapatan dasar · pelatihan ulang · pajak otomasi.
- Contoh: (1) Logistik Tanpa Sopir; (2) Layanan Hukum Otomatis; (3) Penasihat Kota Mengatur Anggaran; (4) Pabrik Tanpa Lampu.

### SOF-17 Keluarga Perpanjangan Usia & Kesehatan Baru
- Slot: terapi (penuaan, regenerasi, pencegahan), akses (publik/berbayar/terbatas), kelompok umur.
- Generasi: teknologi biomedis + belanja kesehatan; efek struktur umur.
- Pilihan khas: akses luas · berbayar · batasi etis.
- Contoh: (1) Terapi Regenerasi Sendi; (2) Skrining Genetik Massal; (3) Obat Penunda Penuaan Pertama; (4) Rumah Sakit Otonom Menyebar.

### SOF-18 Keluarga Augmentasi & Rekayasa
- Slot: jenis (sensor, otot, kognitif, genetik), akses, reaksi kelompok religius/konservatif (D-86e).
- Generasi: teknologi tersedia + ketimpangan akses.
- Pilihan khas: standar medis · pasar bebas · larang.
- Contoh: (1) Implan Pendengaran Murah; (2) Perangkat Kognitif Premium; (3) Rangka Luar untuk Pekerja Berat; (4) Penyuntingan Gen Penyakit Bawaan.

### SOF-19 Keluarga Pikiran Digital
- Slot: jenis entitas (arsip pikiran, AI sadar, pekerja salinan), status hukum, jumlah relatif, sektor.
- Generasi: teknologi digital + kebijakan etis.
- Pilihan khas: akui hak · status terbatas · larang.
- Contoh: (1) Arsip Pikiran Almarhum Menuntut Warisan; (2) Pekerja Salinan di Pusat Data; (3) Pikiran Digital Menolak Dimatikan; (4) Perwakilan Digital dalam Dewan Kota.

### SOF-20 Keluarga Koloni Antariksa
- Slot: koloni (bulan, mars, orbit), kebutuhan khas (oksigen, energi, transport), jarak/latensi, pemicu otonomi.
- Generasi: teknologi koloni; kebutuhan koloni vs dukungan induk.
- Pilihan khas: dukung penuh · mandiri · otonomi.
- Contoh: (1) Pasokan Oksigen Terputus; (2) Koloni Menuntut Bagian Hasil Tambang; (3) Latensi Merusak Keputusan; (4) Generasi Pertama Lahir di Kubah.

### SOF-21 Keluarga Pergeseran Era
- Slot: era yang bergeser (globalisasi, krisis iklim, pasca-nasional, antarplanet), indikator dunia, tujuan era.
- Generasi: kondisi dunia (bukan tahun) memenuhi syarat era (12 3.11).
- Pilihan khas: kejar tujuan era · kesejahteraan · biarkan.
- Contoh: (1) Persimpangan Era Energi; (2) Pascanasional Menunggu; (3) Era Koloni Dimulai; (4) Tujuan Era Dievaluasi.

### SOF-22 Keluarga Warisan & Peringkat
- Slot: pencapaian (agenda, landmark, ekonomi), peringkat kekuatan relatif (12 3.16), era dominasi, kronik.
- Generasi: kronik otomatis + skor warisan; entri bab dekade.
- Pilihan khas: perkuat warisan (biaya) · alihkan ke kesejahteraan · biarkan.
- Contoh: (1) Dekade Emas Diakui; (2) Era Adidaya Memudar; (3) Bab Baru Dalam Kronik; (4) Peringkat Naik Satu Tangga.

---

## Ringkasan

- Event tetap: 83 (SO-001–SO-083). Keluarga procedural: 22 (SOF-01–SOF-22), tiap keluarga 4 contoh.
- Per cakupan (event tetap): negara 51 · provinsi 19 · regional 7 · global 6.
- Per era (perkiraan, era = kumpulan modifier, bukan sakelar): 2000–2100 dan lintas era (SO-001–SO-066) 66 · masa depan procedural 2100–2300 (SO-067–SO-076, SO-081, SO-082) 12 · 2300+ koloni (SO-077–SO-080) 4 · pascaakhir 2500 (SO-083) 1.
- Keluarga procedural: lintas era SOF-01–SOF-15, SOF-21, SOF-22; masa depan SOF-16–SOF-19; 2300+ SOF-20. Cakupan: provinsi (SOF-08, 11, 13), negara (mayoritas), regional (SOF-06, 07, 10), global (SOF-21).
- Event yang BUKAN event (D-139): proposal diplomatik dari negara AI ditangani mesin keputusan, bukan katalog ini.
