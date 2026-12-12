# 12a — Katalog Event Perang, Keamanan, dan Diplomasi

Tujuan: daftar event (pop-up 2–3 pilihan, D-73) untuk perang, keamanan, dan diplomasi: event TETAP (ditulis sebagai data) dan KELUARGA EVENT PROCEDURAL (slot + seed menghasilkan banyak varian). Semua event dipicu kondisi/angka di simulasi, bukan tanggal atau skrip (12 3.2); angka penyetelan hidup di `data/*.json`, bukan di sini.
Status: DISEPAKATI D-138 (katalog; isi tiap event tetap bahan penyetelan lewat prototipe).
Terkait: [08 Perang](08-war.md) · [07 Politik & hukum](07-politics-law.md) · [11 Aktor & keputusan](11-actors-decisions.md) · [12 Procedural](12-procedural-future.md) 3.2, 3.15 · [01 Keputusan](01-decisions.md) D-35, D-65, D-66, D-70, D-73, D-77, D-96..D-104, D-117, D-126, D-127, D-132, D-136, D-137 · katalog saudara 12b/12c/12d

## Cara membaca

- Era: E1 = 2000–2050 (modern, globalisasi), E2 = 2050–2150 (drone/otonom, krisis iklim-energi), E3 = 2150–2300 (robotik, senjata energi, pasca-nasional), E4 = 2300+ (orbital/antariksa). Era = kumpulan data/teknologi yang sudah tersedia (12 3.11), bukan tahun; "E1+" berarti sejak E1 dan seterusnya.
- Cakupan: provinsi (satu atau beberapa provinsi, peta), negara, regional (beberapa negara bertetangga/satu blok), global (D-77: dampak berbeda per negara menurut keterpaparan, kerentanan, kapasitas respons).
- Pilihan = tombol 2–3; tiap pilihan punya lawan (D-65), tanpa "selalu terbaik". Durasi: singkat / sedang / panjang / permanen / memudar. Efek ditulis sebagai arah (naik/turun) pada modifier atau stok; besarnya data.
- "Hubungan" = skor hubungan bilateral (D-126); perubahan hubungan adalah efek relasi, bukan event tersendiri.
- NPC: negara AI memilih lewat mesin keputusan yang sama (11 3.4): skor forecast dari kebutuhan kelompok berbobot, kepribadian, dan sifat pemimpin; tidak ada aturan khusus per event.
- Peta: nama animasi peta mengikuti dasar visual (perang_front, nuklir_serangan, konvoi_blokade, kota_hangus, dll.); konten peta tetap mengikuti state (D-130, D-136, D-137).
- Nama negara/organisasi di contoh bersifat fiktif atau generik. Tidak ada insiden sejarah nyata yang dinamai.

## Bukan event: permintaan & tawaran diplomatik AI

Keputusan AI untuk MEMINTA atau MENAWARKAN sesuatu kepada pemain atau negara lain BUKAN event. Itu AKSI AKTOR yang dipilih mesin keputusan ([11](11-actors-decisions.md) 3.3–3.4) dari bobot/skor forecast: kebutuhan kelompok berbobot, skor hubungan (D-126), ancaman, perkiraan untung-rugi, kepribadian dan agenda pemimpin. Tidak ada daftar pemicu, jadwal, atau skrip per kasus; hanya kandidat aksi yang dinilai tiap putaran keputusan. Bila sasarannya pemain, hasilnya tampil sebagai KARTU PROPOSAL DIPLOMATIK (terima / tolak, dengan tooltip "mengapa" D-57), bukan pop-up event. Konsekuensi menerima/menolak = perubahan hubungan, stok, dan modifier lewat model biasa (termasuk sekutu "tersinggung": itu hanya skor hubungan yang turun, bukan event).

Jenis proposal/aksi (rujukan; semua data, tanpa format pilihan/durasi):
- Perang dan keamanan: ajakan ikut perang, permintaan sekutu bergabung atau menjaga front, permintaan bantuan militer/senjata/amunisi, permintaan pangkalan atau izin lintas, permintaan intelijen bersama, tawaran jaminan pertahanan, tawaran gencatan senjata, tawaran damai (syarat dari kekuatan tawar), tawaran mediasi, tawaran perang proksi bersama.
- Aliansi dan organisasi: tawaran aliansi, ajakan gabung/keluar organisasi, ajakan membentuk organisasi baru, permintaan sumbangan dana organisasi.
- Ekonomi-diplomatik: permintaan sanksi/embargo bersama, tawaran pakta dagang, tawaran pinjaman atau bantuan, permintaan bantuan pangan/energi, tawaran penghapusan sanksi, permintaan menampung pengungsi, tawaran kerja sama riset atau transfer teknologi.
- Penangkalan dan senjata: tawaran perjanjian pembatasan senjata/non-proliferasi, tawaran payung nuklir, permintaan inspeksi, tawaran penjualan senjata.

Kebalikannya: yang masuk katalog ini hanya hal yang TERJADI pada negara/provinsi/dunia dan dipicu kondisi (kecelakaan, krisis, kejutan, skandal, pecah-nya sesuatu). Pilihan pemain di dalamnya boleh memakai aksi diplomatik, tetapi pemicunya bukan keputusan AI.

## Indeks

- Front, pendudukan, insurgensi: PR-001 … PR-009
- Moral, kualitas, amunisi: PR-010 … PR-016
- Suplai dan ekonomi perang: PR-017 … PR-019
- Udara, laut, blokade, konvoi: PR-020 … PR-026
- Rudal dan tangga nuklir: PR-027 … PR-037
- Gencatan senjata dan syarat damai: PR-038 … PR-042
- Kerusakan, rekonstruksi, pengungsi: PR-043 … PR-048
- Aliansi dan pengkhianatan: PR-049 … PR-052
- Sanksi dan pembalasan: PR-053 … PR-055
- Spionase, perbatasan, siber: PR-056 … PR-062
- Perlombaan senjata dan proksi: PR-063 … PR-065
- Perang saudara, teror, non-negara: PR-066 … PR-072
- Penjaga perdamaian dan organisasi: PR-073 … PR-077
- Era lanjut (otonom, robotik, orbital): PR-078 … PR-086
- Keluarga procedural: PRF-01 … PRF-24
- Ringkasan hitungan: akhir berkas

---

# Bagian A — Event tetap

## A1. Front, pendudukan, insurgensi

### PR-001 Front menemui kebuntuan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: front aktif lama, kedua pihak seimbang, pasukan menyebar tipis, medan sulit atau cuaca buruk, korban menumpuk tanpa perubahan garis.
- Pilihan: 1) Serangan besar — efek: moral pasukan dan korban naik tajam, peluang merebut provinsi naik, amunisi/suplai terkuras; durasi: sedang · 2) Perkuat dan bertahan — efek: korban turun, amunisi hemat, momentum hilang, kelelahan perang rakyat naik; durasi: panjang · 3) Buka jalur diplomatik — efek: wacana gencatan naik, Militer tidak puas (kebutuhan keamanan/harga diri), tekanan musuh turun; durasi: singkat.
- Lanjutan: PR-038 (bila gencatan), PR-002, PR-010
- NPC: pemimpin agresif memilih serangan bila cadangan dan amunisi cukup; pemimpin hati-hati/Stabilitas rendah memilih bertahan atau diplomasi.
- Visual: peta parit dan hujan lumpur, garis front tak bergerak dengan kilatan jarang; perang_front tertahan.

### PR-002 Terobosan front mendadak
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: satu pihak unggul tajam di satu sektor (superioritas udara/lapis baja, suplai lebih baik) sementara lawan kekurangan cadangan atau moralnya turun.
- Pilihan: 1) Teruskan menyerbu — efek: provinsi lebih banyak direbut cepat, jalur suplai memanjang, risiko terpotong naik; durasi: sedang · 2) Konsolidasi garis — efek: suplai pulih, momentum turun, lawan sempat menyusun cadangan; durasi: singkat · 3) Kepung kantong musuh — efek: potensi kemenangan besar, butuh pasukan terlatih; bila gagal pasukan sendiri terpecah; durasi: sedang.
- Lanjutan: PR-003, PR-004, PR-017
- NPC: Jenderal AI (11 3.8) condong menyerbu bila komandan agresif dan suplai cukup; ahli logistik memilih konsolidasi.
- Visual: panah tebal menembus garis, kota-kota berganti warna; perang_front maju.

### PR-003 Provinsi diduduki bergolak
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: provinsi dikontrol bukan pemiliknya, kebutuhan identitas/keamanan penduduk lokal tak terpenuhi, kebijakan pendudukan keras, etnis/agama berbeda (D-86).
- Pilihan: 1) Tekan keras — efek: perlawanan turun jangka pendek, dendam dan insurgensi naik jangka panjang, reputasi turun; durasi: panjang · 2) Longgarkan pendudukan — efek: perlawanan turun pelan, hasil/keluaran provinsi turun; durasi: sedang · 3) Tambah garnisun — efek: ketertiban naik, pasukan terikat dan biaya naik, front lain kekurangan; durasi: sedang.
- Lanjutan: PR-007, PRF-18
- NPC: aktor menilai hasil provinsi vs biaya garnisun; rezim otoriter lebih sering menekan keras.
- Visual: kota diduduki, bendera dicoret malam hari, patroli; peta provinsi berkedip merah-abu.

### PR-004 Kota terkepung kelaparan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: provinsi/kantong terputus dari rute suplai (D-98), stok pangan dan amunisi garnisun menipis, penduduk sipil masih di dalam.
- Pilihan: 1) Tembus kepungan — efek: peluang selamat, korban dan amunisi tinggi, pasukan penyerang terkuras; durasi: singkat · 2) Koridor kemanusiaan — efek: korban sipil dan tekanan reputasi turun, musuh dapat jeda, kepungan melonggar; durasi: singkat · 3) Tahan sampai habis — efek: musuh terikat pasukan, garnisun dan penduduk menurun, moral nasional tergantung hasil; durasi: sedang.
- Lanjutan: PR-009, PR-046, PRF-24
- NPC: pengepung memilih kepung total bila mengejar skor perang; bertahan dinilai dari nilai strategis provinsi.
- Visual: kota di tengah lingkaran api unggun musuh, cahaya redup; perang_front kantong.

### PR-005 Kejahatan perang terbongkar
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: pendudukan keras lama, disiplin/moral rendah, kelompok pelaku dalam pasukan, media/intelijen asing aktif.
- Pilihan: 1) Hukum pelaku — efek: reputasi pulih, Militer tidak puas, disiplin naik; durasi: sedang · 2) Bantah dan tutupi — efek: dukungan rakyat tinggi jangka pendek, risiko sanksi dan hubungan turun naik, pembocor muncul; durasi: panjang · 3) Reformasi doktrin — efek: kebijakan pendudukan lunak otomatis, efektivitas tempur turun, perlawanan turun pelan; durasi: panjang.
- Lanjutan: PR-053, PR-003
- NPC: bobot Militer dan Elite dibanding opini dunia; demokrasi lebih sering menghukum.
- Visual: berkas bocor di meja redaksi, foto satelit kampung hangus; kota_hangus kecil.

### PR-006 Konflik beku meledak ulang
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: konflik beku (08 3.9) dengan garis kontrol, provinsi sengketa, dan pihak lain yang kebutuhan/sumber dayanya berubah.
- Pemicu: salah satu pihak kuat kembali atau kekurangan sumber daya, garis kontrol dilanggar, hubungan memburuk.
- Pilihan: 1) Tegakkan garis dengan kekuatan — efek: perang lokal pulih, mobilisasi naik, perdagangan antar pihak turun; durasi: sedang · 2) Redakan lewat mediator — efek: eskalasi turun, status quo menetap, kemarahan Militer naik; durasi: sedang · 3) Biarkan insiden menumpuk — efek: biaya rendah sekarang, risiko perang penuh naik; durasi: panjang.
- Lanjutan: PR-038, PR-059, PRF-02
- NPC: negara yang kini lebih kuat dibanding lawan cenderung mengeskalasi; yang lelah memilih redam.
- Visual: patok perbatasan berasap, pasukan berkumpul; garis kontrol berkedip.

### PR-007 Insurgensi merebut provinsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: provinsi dengan kekuasaan lemah (pendudukan atau negara runtuh lama), aktor non-negara dengan sumber daya dan pendukung lokal, garnisun tipis.
- Pilihan: 1) Operasi pembersihan — efek: provinsi kembali kontrol, korban sipil naik, pengungsi naik; durasi: sedang · 2) Berunding dengan pemberontak — efek: konflik mereda, otoritas melemah, preseden bagi provinsi lain; durasi: panjang · 3) Isolasi dan cekik — efek: aliran suplai mereka turun, ekonomi provinsi lumpuh, penduduk menderita; durasi: panjang.
- Lanjutan: PR-044, PR-046, PR-067
- NPC: dihitung dari nilai sumber daya provinsi dan kebutuhan Militer; negara kaya memilih operasi.
- Visual: bendera tak dikenal di balai kota; provinsi bergaris abu pemberontak.

### PR-008 Pelanggaran zona demiliterisasi
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: ada syarat damai zona demiliterisasi.
- Pemicu: salah satu pihak membangun kembali kekuatan, intelijen mengungkap pos terselubung, hubungan memburuk.
- Pilihan: 1) Protes keras lewat penjamin — efek: tekanan reputasi pada pelanggar, gesekan Militer naik; durasi: sedang · 2) Balas tempatkan pasukan — efek: penangkal naik, perlombaan lokal, risiko insiden naik; durasi: panjang · 3) Abaikan — efek: biaya nol sekarang, kepercayaan pada perjanjian turun, peluang lawan makin lebar; durasi: panjang.
- Lanjutan: PR-006, PR-059, PR-063
- NPC: dinilai dari risiko perang vs biaya mobilisasi.
- Visual: foto satelit menunjukkan bunker baru di pita demiliterisasi.

### PR-009 Garnisun menyerah massal
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: kepungan lama, suplai habis, moral jatuh, penduduk kelaparan.
- Pilihan: 1) Terima penyerahan dengan syarat manusiawi — efek: tawanan terkelola, reputasi naik, provinsi aman; durasi: sedang · 2) Tuntut penyerahan tanpa syarat — efek: propaganda menang, perlawanan lawan mengeras; durasi: sedang · 3) Gunakan tawanan sebagai alat tukar — efek: posisi tawar damai naik, biaya tahan naik, risiko tuduhan pelanggaran; durasi: panjang.
- Lanjutan: PR-038, PR-005
- NPC: pemenang menilai skor perang vs biaya tahan.
- Visual: pasukan berjalan tanpa senjata keluar kota yang pecah.

## A2. Moral, kualitas peralatan, amunisi

### PR-010 Moral pasukan runtuh
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: korban tinggi, suplai buruk, perang panjang tanpa hasil, kebutuhan keluarga prajurit tak terpenuhi (D-65 efek politik).
- Pilihan: 1) Rotasi dan istirahatkan — efek: moral naik pelan, front melemah sementara; durasi: sedang · 2) Naikkan gaji dan perlengkapan — efek: moral naik, anggaran militer dan inflasi naik; durasi: sedang · 3) Disiplin keras — efek: ketertiban naik cepat, Militer tidak puas, risiko pembangkangan tertunda; durasi: singkat.
- Lanjutan: PR-011, PR-012
- NPC: pemimpin populer vs otoriter memilih berbeda; ditimbang dari kebutuhan Militer dan Elite.
- Visual: prajurit duduk menatap hujan, bendera kusut.

### PR-011 Pembangkangan unit
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: moral rendah lama, komandan populer tidak puas, perintah dianggap tidak masuk akal, Militer bobot besar.
- Pilihan: 1) Berunding dengan komandan — efek: unit kembali, wewenang sipil melemah; durasi: sedang · 2) Ganti komandan — efek: ketertiban kembali pelan, loyalitas Militer terguncang; durasi: sedang · 3) Tindak keras — efek: front sementara tenang, dendam Militer naik, risiko faksi dalam Stabilitas ekstrem (D-70); durasi: panjang.
- Lanjutan: PR-066, PR-067
- NPC: dihitung dari bobot Militer dalam kekuasaan; otoriter condong menumpas.
- Visual: unit menurunkan senjata, perwira berdebat di tenda.

### PR-012 Desersi massal rekrut wajib
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: hukum wajib militer aktif.
- Pemicu: korban tinggi, hukum wajib militer ketat, kepuasan Pekerja dan keluarga rendah, jalur keluar (perbatasan, migrasi).
- Pilihan: 1) Perketat penjagaan dan hukuman — efek: desersi turun, kepuasan dan Stabilitas turun, emigrasi paksa naik; durasi: sedang · 2) Longgarkan wajib militer — efek: kepuasan pulih, kolam tenaga menyusut, front kekurangan; durasi: panjang · 3) Beralih ke peralatan Massal untuk rekrut cepat — efek: pasukan cepat terbentuk, kualitas per unit turun (D-117); durasi: sedang.
- Lanjutan: PR-010, PR-048
- NPC: dihitung dari hukum rekrutmen dan bobot Pekerja.
- Visual: stasiun penuh, barisan pergi melawan arus; emigrasi_keluar.

### PR-013 Gelombang kerusakan peralatan Massal
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: kualitas Massal dominan (D-117).
- Pemicu: perang lama, peralatan murah dipakai terus, stok suku cadang tipis, upkeep lebih besar.
- Pilihan: 1) Naik kelas ke Standar — efek: kerugian turun, produksi melambat, butuh pasukan lebih terlatih; durasi: panjang · 2) Teruskan Massal dan perbanyak — efek: massa tinggi, kualitas rendah, ongkos upkeep tinggi, kalah adu kualitas; durasi: sedang · 3) Datangkan impor — efek: kekurangan teratasi, ketergantungan dan harga naik, rentan embargo; durasi: sedang.
- Lanjutan: PR-016, PR-054
- NPC: dihitung dari kolam pelatihan dan uang.
- Visual: kuburan tank karatan di tepi jalan.

### PR-014 Peralatan Unggul tanpa operator
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: kualitas Unggul tersedia.
- Pemicu: banyak peralatan Unggul, kolam prajurit terlatih menyusut akibat korban atau hukum sukarela, rekrutmen sulit.
- Pilihan: 1) Latih ulang kilat — efek: efektivitas pulih pelan, korban pelatihan naik; durasi: sedang · 2) Pakai rekrut wajib di peralatan Standar — efek: massa naik, kualitas turun; durasi: sedang · 3) Simpan di gudang — efek: aus turun, front kehilangan kekuatan nyata; durasi: singkat.
- Lanjutan: PR-010
- NPC: dihitung dari hukum rekrutmen dan beban upkeep.
- Visual: hanggar penuh pesawat, kokpit kosong.

### PR-015 Persediaan amunisi habis
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-87)
- Pemicu: konsumsi amunisi melebihi produksi, pasokan impor terputus, perang panjang.
- Pilihan: 1) Konversi industri sipil — efek: amunisi naik, output sipil dan harga memburuk, kepuasan turun; durasi: sedang · 2) Beli dari pasar senjata — efek: segera tersedia, utang/devisa turun, tunduk embargo; durasi: singkat · 3) Kurangi laju tembakan — efek: stok hemat, momentum hilang di front; durasi: sedang.
- Lanjutan: PR-017, PR-055
- NPC: dihitung dari stok dan utang.
- Visual: peti amunisi kosong terbalik; bar_stok merah.

### PR-016 Peperangan membuat jenis senjata usang
- Jenis: tetap · Cakupan: regional · Era/syarat: E2+
- Pemicu: satu jenis (drone murah, rudal baru) mengubah daya tempur; pihak yang bergantung pada peralatan lama kehilangan unggul.
- Pilihan: 1) Riset tandingan — efek: teknologi lawan padam pelan, anggaran riset naik; durasi: panjang · 2) Tiru dan produksi massal — efek: cepat, kualitas rendah, perlombaan; durasi: sedang · 3) Ubah doktrin — efek: efektivitas jangka panjang naik, transisi merugikan; durasi: sedang.
- Lanjutan: PR-063, PR-078
- NPC: dihitung dari kemampuan riset dan tekanan front.
- Visual: tank tertembus swarm drone kecil.

## A3. Suplai dan ekonomi perang

### PR-017 Jalur suplai terputus
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: jalan/rel/pelabuhan rusak (D-137), front maju terlalu jauh, serangan pada rute.
- Pilihan: 1) Bangun koridor darurat — efek: suplai pulih, bahan dan pekerja terkuras; durasi: sedang · 2) Tarik mundur ke garis pendek — efek: suplai aman, provinsi dilepas; durasi: singkat · 3) Suplai udara — efek: segera, mahal dan terbatas; durasi: singkat.
- Lanjutan: PR-004, PR-010, PR-020
- NPC: Jenderal AI menghitung biaya vs nilai provinsi.
- Visual: rel putus, truk antre; jaringan suplai menyala merah.

### PR-018 Krisis bahan bakar perang
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: konsumsi energi militer tinggi, impor terblokade atau diembargo, cadangan nasional (D-80) rendah.
- Pilihan: 1) Rasioning sipil — efek: bahan bakar militer aman, kepuasan dan produksi turun; durasi: sedang · 2) Rebut sumber (motif sumber daya, D-126) — efek: peluang pasokan, risiko perang meluas; durasi: panjang · 3) Pasar gelap/mitra netral — efek: pasokan segera, harga naik, rentan sanksi sekunder; durasi: sedang.
- Lanjutan: PR-023, PR-054
- NPC: dihitung dari ketergantungan impor dan hubungan dengan eksportir.
- Visual: antrean SPBU kosong, kilang berasap.

### PR-019 Ekonomi perang total menjerat
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: mobilisasi total berkepanjangan.
- Pemicu: industri sipil dialihkan lama, utang perang membengkak, inflasi, kebutuhan sipil tak terpenuhi.
- Pilihan: 1) Pertahankan — efek: output militer tinggi, kepuasan dan produktivitas sipil turun, Stabilitas turun; durasi: panjang · 2) Kembalikan sebagian ke sipil — efek: kepuasan pulih, kekuatan front turun; durasi: sedang · 3) Cetak uang dan pinjam — efek: segera cukup, inflasi dan utang naik, kredibilitas turun; durasi: memudar.
- Lanjutan: PR-010, PR-039
- NPC: dihitung dari Stabilitas dan agenda pemimpin.
- Visual: pabrik sirene siang malam, rak toko kosong.

## A4. Udara, laut, blokade, konvoi

### PR-020 Superioritas udara runtuh
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: kehilangan pesawat tinggi, pertahanan udara lawan efektif, produksi pesawat tertinggal.
- Pilihan: 1) Konsentrasi sisa armada di satu front — efek: unggul lokal, front lain terbuka; durasi: sedang · 2) Alihkan ke pertahanan udara darat — efek: kerugian turun, kemampuan serang hilang; durasi: panjang · 3) Beli/pinjam jet dari pemasok — efek: segera, utang dan ketergantungan naik; durasi: sedang.
- Lanjutan: PR-021, PR-017
- NPC: dihitung dari stok pesawat dan hubungan pemasok.
- Visual: kontrail pecah di langit berawan.

### PR-021 Pengeboman kota sipil
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: superioritas udara/rudal, target industri dekat permukiman, perang panjang tanpa hasil.
- Pilihan: 1) Lanjutkan dengan target industri — efek: produksi lawan turun, korban sipil dan reputasi turun, moral lawan mengeras atau pecah; durasi: sedang · 2) Batasi ke sasaran militer — efek: reputasi aman, efek ekonomi kecil, perang lebih panjang; durasi: panjang · 3) Hentikan pengeboman — efek: reputasi pulih, lawan sempat pulih; durasi: singkat.
- Lanjutan: PR-043, PR-046, PR-053
- NPC: tergantung kepribadian dan opini dunia yang ditimbang.
- Visual: siluet kota malam dengan ledakan; kota_hangus.

### PR-022 Pemadaman kota akibat serangan pembangkit
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (D-136, D-137)
- Pemicu: pembangkit, gardu, atau jaringan listrik provinsi rusak oleh pengeboman, siber, atau sabotase.
- Pilihan: 1) Prioritaskan listrik militer/rumah sakit — efek: fungsi vital terjaga, kepuasan sipil turun; durasi: sedang · 2) Genset darurat dan bahan bakar — efek: pulih cepat, bahan bakar terkuras; durasi: singkat · 3) Bangun jaringan terdesentralisasi — efek: tahan serangan masa depan, mahal dan lambat; durasi: permanen.
- Lanjutan: PR-043, PR-057
- NPC: dihitung dari stok energi dan prioritas Militer.
- Visual: peta malam, lampu kota padam gelombang demi gelombang.

### PR-023 Blokade laut mencekik impor
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: armada unggul memotong simpul laut yang menjadi nadi impor bagi negara kekurangan pangan/energi.
- Pilihan: 1) Pecahkan blokade dengan armada — efek: peluang buka jalur, risiko kerugian kapal tinggi; durasi: singkat · 2) Rute darat dan mitra netral — efek: impor mengalir sebagian, biaya naik, ketergantungan baru; durasi: panjang · 3) Cadangan dan rasioning — efek: bertahan lama, kepuasan sipil turun, ekonomi mengerut; durasi: sedang.
- Lanjutan: PR-024, PR-025, PR-018
- NPC: dihitung dari ketergantungan impor dan armada tersedia.
- Visual: kapal perang menyilang di selat, kapal dagang menunggu; konvoi_blokade.

### PR-024 Konvoi dicegat kapal selam
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: jalur laut penting, kapal selam lawan aktif, pengawalan tipis.
- Pilihan: 1) Perkuat pengawalan — efek: kerugian turun, armada tersebar; durasi: sedang · 2) Rute memutar — efek: aman, pasokan terlambat dan mahal; durasi: sedang · 3) Perburuan kapal selam — efek: ancaman turun, kapal dan sumber riset sonar terkuras; durasi: panjang.
- Lanjutan: PR-023, PR-025
- NPC: dihitung dari stok kapal escort.
- Visual: garis torpedo di bawah permukaan; konvoi_blokade.

### PR-025 Kapal netral tenggelam
- Jenis: tetap · Cakupan: global · Era/syarat: E1+
- Pemicu: blokade ketat, kapal dagang negara netral memasuki zona perang, salah identifikasi.
- Pilihan: 1) Minta maaf dan ganti rugi — efek: hubungan pulih, biaya kas, mengurangi taring blokade; durasi: singkat · 2) Menolak tanggung jawab — efek: blokade tetap ketat, hubungan dan reputasi turun, netral bisa mengerahkan armada; durasi: panjang · 3) Buka zona aman — efek: dagang netral lancar, blokade bocor; durasi: sedang.
- Lanjutan: PR-053, PR-023
- NPC: dihitung dari bobot dagang netral dan skor hubungan.
- Visual: bangkai kapal kargo, bendera netral mengambang.

### PR-026 Pelabuhan diranjau
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ · syarat: provinsi pesisir dengan pelabuhan aktif.
- Pemicu: perang laut, pelabuhan strategis, pasukan khusus atau drone laut aktif.
- Pilihan: 1) Sapu ranjau — efek: pelabuhan pulih pelan, kapal sapu rentan; durasi: sedang · 2) Tutup pelabuhan — efek: aman, dagang dan suplai tersendat; durasi: sedang · 3) Pengawalan ketat — efek: dagang berjalan, risiko kerugian kapal; durasi: sedang.
- Lanjutan: PR-023, PR-044
- NPC: dihitung dari nilai pelabuhan bagi ekonomi.
- Visual: pelabuhan malam dengan bola apung berkedip merah.

## A5. Rudal dan tangga nuklir

### PR-027 Rudal salah sasaran menghantam sipil netral
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: perang rudal intensif di dekat perbatasan negara netral, pertahanan udara jenuh, sistem sasar buruk.
- Pilihan: 1) Mengaku dan ganti rugi — efek: hubungan pulih, reputasi aman, kas turun; durasi: singkat · 2) Salahkan lawan — efek: opini dalam negeri mendukung, kredibilitas dunia turun, hubungan dengan korban turun tajam; durasi: panjang · 3) Hentikan penembakan di zona perbatasan — efek: risiko turun, tekanan militer turun; durasi: sedang.
- Lanjutan: PR-053, PR-059
- NPC: dihitung dari bobot reputasi dan tekanan perang.
- Visual: puing di desa perbatasan, bekas lintasan rudal; nuklir_serangan tidak aktif.

### PR-028 Pertahanan rudal jenuh
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-132)
- Pemicu: banyak rudal murah/cepat menghadapi pertahanan, stok pencegat habis, tingkat riset rudal lawan lebih tinggi.
- Pilihan: 1) Produksi pencegat besar-besaran — efek: pertahanan pulih, anggaran dan bahan tinggi; durasi: sedang · 2) Sebar dan bentengi — efek: kerugian per serangan turun, biaya konstruksi naik; durasi: panjang · 3) Serang peluncur — efek: ancaman turun, risiko eskalasi dan korban sipil; durasi: sedang.
- Lanjutan: PR-029, PR-063
- NPC: dihitung dari anggaran dan agresivitas pemimpin.
- Visual: langit penuh jejak pencegat; nuklir_serangan-skala-kecil.

### PR-029 Alarm palsu serangan nuklir
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ · syarat: negara bersenjata nuklir dengan peringatan dini otomatis.
- Pemicu: sensor/AI peringatan salah baca (cuaca, uji coba, siber), ketegangan tinggi, waktu tempuh rudal pendek (D-132).
- Pilihan: 1) Tunggu konfirmasi manusia — efek: risiko serangan keliru turun, risiko kena serangan nyata naik; durasi: singkat · 2) Siaga penuh — efek: penangkalan dan kesiapan naik, ketegangan regional naik, risiko insiden naik; durasi: singkat · 3) Hubungi saluran darurat lawan — efek: ketegangan turun, perlu hubungan cukup baik; durasi: singkat.
- Lanjutan: PR-032, PR-033, PR-078
- NPC: pemimpin hati-hati dan hubungan baik memilih konfirmasi/saluran; rezim terpojok bisa siaga penuh.
- Visual: layar radar dengan titik-titik merah berubah jadi kawanan burung.

### PR-030 Kehilangan atau kecelakaan hulu ledak
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: arsenal besar, pemeliharaan kurang, Stabilitas rendah di dekat fasilitas.
- Pilihan: 1) Operasi pemulihan diam-diam — efek: ancaman reputasi turun bila berhasil, bocor memicu krisis; durasi: sedang · 2) Umumkan dan minta bantuan internasional — efek: kontaminasi terkendali, reputasi dan kedaulatan turun; durasi: sedang · 3) Evakuasi dan blokir wilayah — efek: korban turun, ekonomi lokal tersendat; durasi: panjang.
- Lanjutan: PR-032, PRF-15
- NPC: dihitung dari transparansi rezim dan hubungan.
- Visual: konvoi militer berhenti di jalan pedesaan, area dipagari.

### PR-031 Uji coba nuklir pertama negara baru
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ · syarat: negara menamatkan riset nuklir (D-132) tanpa kepemilikan sebelumnya.
- Pemicu: negara terancam atau ambisius dengan riset dan bahan cukup, hubungan buruk dengan tetangga bersenjata.
- Pilihan: 1) Uji dan umumkan — efek: penangkalan naik, sanksi dan hubungan turun, tetangga berlomba; durasi: permanen · 2) Tunda dan pertahankan ambiguitas — efek: sanksi dihindari, penangkalan separuh; durasi: sedang · 3) Hentikan program dengan imbalan jaminan — efek: sanksi dicabut, keamanan bergantung mitra, Militer tidak puas; durasi: panjang.
- Lanjutan: PR-063, PRF-14, PRF-15
- NPC: rezim terpojok memilih uji; yang bergantung dagang memilih berhenti.
- Visual: peta global dengan kilatan di wilayah tak berkepentingan; nuklir_serangan jenis uji.

### PR-032 Bahan nuklir hilang atau diselundupkan
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: negara runtuh/Stabilitas ekstrem dengan fasilitas, pasar gelap aktif, aktor non-negara berduit.
- Pilihan: 1) Operasi gabungan pelacak — efek: risiko turun, ketergantungan dan sovereignty berkurang; durasi: sedang · 2) Beli kembali dari penjual — efek: cepat, mendorong pasar gelap; durasi: singkat · 3) Tutup perbatasan dan pelabuhan — efek: peluang jalur putus, dagang turun; durasi: sedang.
- Lanjutan: PR-070, PR-069
- NPC: dihitung dari kemampuan intelijen dan relasi.
- Visual: peti timah di bawah jaring, peta dengan titik hilang.

### PR-033 Krisis penangkalan: second strike terancam
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (D-35)
- Pemicu: teknologi deteksi kapal selam atau pertahanan rudal melompat, satu pihak merasa kapabilitas balasan terancam.
- Pilihan: 1) Perbanyak platform bertahan — efek: penangkalan pulih, perlombaan senjata, anggaran naik; durasi: panjang · 2) Siap serang lebih dulu — efek: ancaman efektif, risiko eskalasi tinggi, hubungan turun; durasi: singkat · 3) Perundingan pembatasan — efek: ketegangan turun, kendala riset, Militer tidak puas; durasi: sedang.
- Lanjutan: PR-034, PR-063
- NPC: ambang eskalasi bergantung bobot rezim dan kondisi.
- Visual: sonar menembus laut gelap dengan siluet kapal selam.

### PR-034 Rezim terpojok mengancam nuklir
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (D-35)
- Pemicu: rezim nyaris jatuh (Stabilitas ekstrem, front runtuh), arsenal nuklir, tujuan dasar terancam.
- Pilihan: 1) Beri jalan keluar — efek: eskalasi turun, rezim bertahan, keadilan perang tertunda; durasi: sedang · 2) Perketat tekanan — efek: peluang runtuh naik, risiko pemakaian nuklir naik; durasi: singkat · 3) Siagakan payung penangkal — efek: kawan terlindungi, perlombaan naik; durasi: sedang.
- Lanjutan: PR-035, PR-033
- NPC: aktor menilai hasil, bukan aturan; rezim terpojok memberi bobot lebih pada eskalasi.
- Visual: pidato di bunker, siluet silo membuka.

### PR-035 Fallout melintasi batas
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (D-35, D-137)
- Pemicu: ledakan nuklir, kecelakaan reaktor, atau penghancuran fasilitas; arah angin/air membawa radiasi.
- Pilihan: 1) Evakuasi dan tutup wilayah — efek: korban turun, pengungsi dan lahan rusak naik; durasi: panjang · 2) Bertahan di tempat dengan perlindungan — efek: ekonomi tetap, risiko penyakit; durasi: sedang · 3) Tolak impor pangan dari wilayah terkena — efek: kesehatan aman, harga naik, hubungan dagang turun; durasi: sedang.
- Lanjutan: PR-036, PR-046
- NPC: dihitung dari stok radiasi per provinsi dan kapasitas kesehatan.
- Visual: awan debu bergeser di peta, ikon radiasi pada provinsi; nuklir_serangan fallout.

### PR-036 Musim dingin nuklir
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (D-35, D-77) · syarat: partikel atmosfer global melewati ambang akibat ledakan massal.
- Pemicu: stok atmosfer global (sama dengan iklim), banyak kota terbakar.
- Pilihan: 1) Utamakan cadangan pangan — efek: kelaparan turun, eksportir untung, ekonomi lain mengerut; durasi: panjang · 2) Tutup perbatasan — efek: stabilitas domestik, migrasi/pengungsi diusir, hubungan runtuh; durasi: sedang · 3) Koordinasi global — efek: distribusi pangan lebih adil, butuh penerima percaya; durasi: panjang.
- Lanjutan: PRF-07, PR-048
- NPC: dihitung dari stok pangan dan hubungan.
- Visual: langit abu, salju di garis lintang rendah; globe memutih.

### PR-037 Fasilitas nuklir diserang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: reaktor sipil atau fasilitas pengayaan di wilayah perang.
- Pilihan: 1) Matikan darurat — efek: kontaminasi turun, listrik turun; durasi: sedang · 2) Pertahankan operasi — efek: listrik tetap, risiko kebocoran naik; durasi: singkat · 3) Evakuasi radius luas — efek: korban turun, pengungsi naik; durasi: panjang.
- Lanjutan: PR-035, PR-022
- NPC: dihitung dari ketergantungan listrik dan nilai penduduk.
- Visual: kubah reaktor dengan asap tipis.

## A6. Gencatan senjata dan syarat damai

### PR-038 Gencatan senjata dilanggar
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: gencatan berlaku, kedua pihak belum menyelesaikan syarat.
- Pemicu: satu pihak memakai jeda untuk mobilisasi, insiden di garis kontrol, kelompok garis keras di kedua sisi.
- Pilihan: 1) Balas terbatas — efek: lawan jera, gencatan rapuh, korban naik; durasi: singkat · 2) Laporkan ke penjamin — efek: tekanan reputasi pelanggar, respons lambat; durasi: sedang · 3) Perpanjang gencatan dengan konsesi — efek: eskalasi turun, posisi tawar damai turun; durasi: sedang.
- Lanjutan: PR-006, PR-039
- NPC: dihitung dari kelelahan perang dan skor wilayah.
- Visual: bendera putih di antara dua garis, tembakan di kejauhan.

### PR-039 Reparasi macet
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: syarat damai berisi reparasi (ganti rugi perang).
- Pemicu: pihak kalah tak sanggup membayar (ekonomi hancur, inflasi), hubungan buruk, penerima butuh dana rekonstruksi (D-137).
- Pilihan: 1) Jadwal ulang dan keringanan — efek: pihak kalah pulih, penerima menunda pembangunan, hubungan membaik; durasi: panjang · 2) Tuntut penuh — efek: dana jalan bila mampu, dendam dan Stabilitas pihak kalah turun; durasi: sedang · 3) Ambil sumber daya/provinsi sebagai ganti — efek: ganti nilai nyata, perlawanan lokal naik, preseden aneksasi; durasi: permanen.
- Lanjutan: PR-040, PR-041
- NPC: dihitung dari kebutuhan rekonstruksi dan agresivitas.
- Visual: peti-peti emas tertahan di dermaga; neraca timpang.

### PR-040 Pihak kalah bangkit (revanchisme)
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: syarat damai keras lama, identitas terluka, ekonomi pulih, pemimpin baru dengan agenda pembalasan.
- Pilihan: 1) Integrasikan ke ekonomi — efek: hubungan membaik pelan, risiko turun, imbalan dagang; durasi: panjang · 2) Tahan dengan jaminan militer — efek: penangkal naik, perlombaan senjata; durasi: sedang · 3) Longgarkan syarat damai — efek: dendam turun, Militer domestik tidak puas; durasi: permanen.
- Lanjutan: PRF-21, PRF-16
- NPC: dihitung dari kekuatan relatif dan agenda pemimpin lawan.
- Visual: parade di kota yang direbut kembali dalam pidato.

### PR-041 Provinsi aneksasi menolak integrasi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+
- Pemicu: provinsi baru berpindah pemilik lewat syarat damai (D-100), komposisi etnis/agama beda (D-86), layanan negara baru terbatas.
- Pilihan: 1) Asimilasi keras — efek: kontrol naik, perlawanan dan emigrasi naik; durasi: panjang · 2) Otonomi luas — efek: perlawanan turun, risiko separatisme di masa depan; durasi: permanen · 3) Investasi besar — efek: loyalitas naik pelan, kas turun; durasi: panjang.
- Lanjutan: PR-003, PR-007
- NPC: dihitung dari nilai sumber daya dan Stabilitas.
- Visual: papan nama dua bahasa dicoret.

### PR-042 Negara boneka goyah
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: negara boneka (08 3.9).
- Pemicu: legitimasi rendah, rakyat marah pada patron, pasukan patron mulai ditarik, ekonomi bergantung.
- Pilihan: 1) Beri otonomi nyata — efek: stabilitas naik, kendali patron turun; durasi: panjang · 2) Tambah pasukan penjaga — efek: kendali tegas, biaya dan dendam naik; durasi: sedang · 3) Lepaskan — efek: biaya turun, pengaruh dan sumber daya hilang, vakum kekuasaan; durasi: permanen.
- Lanjutan: PR-066, PR-067
- NPC: dihitung dari biaya penjagaan vs sumber daya yang dikuasai.
- Visual: patung pemimpin diturunkan; bendera patron ditarik.

## A7. Kerusakan, rekonstruksi, pengungsi

### PR-043 Kota hangus menuntut rekonstruksi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (D-137)
- Pemicu: stok kerusakan perumahan/infrastruktur tinggi di provinsi setelah pertempuran atau pengeboman, perang berhenti atau mereda.
- Pilihan: 1) Prioritas perumahan — efek: pengungsi kembali, bahan bangunan dan pekerja terserap, industri tertunda; durasi: panjang · 2) Prioritas infrastruktur/energi — efek: dagang dan produksi pulih, perumahan lambat; durasi: panjang · 3) Serahkan sebagian pada swasta/asing — efek: lebih cepat, kontrol dan hasil sebagian hilang; durasi: sedang.
- Lanjutan: PR-045, PRF-08
- NPC: dihitung dari kekuatan ekonomi dan bobot kelompok pengungsi.
- Visual: derek di antara reruntuhan, lampu mulai menyala satu per satu; kota_hangus memudar.

### PR-044 Ranjau dan ordnans menghambat pemulihan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (D-137)
- Pemicu: front bergerak lewat lahan pertanian/jalan, ranjau/ordnans tak meledak tersebar, lahan rusak.
- Pilihan: 1) Program pembersihan masif — efek: lahan dan jalan pulih, biaya dan korban pembersih; durasi: panjang · 2) Pagari dan tinggalkan — efek: korban turun, lahan hilang sementara; durasi: permanen · 3) Minta bantuan internasional — efek: biaya turun, hubungan/ketergantungan; durasi: sedang.
- Lanjutan: PR-043
- NPC: dihitung dari nilai lahan.
- Visual: tanda tengkorak di ladang, tim pembersih.

### PR-045 Rekonstruksi dibajak korupsi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ · syarat: bantuan atau reparasi besar masuk.
- Pemicu: dana rekonstruksi besar, institusi lemah, Elite berbobot besar.
- Pilihan: 1) Audit independen — efek: kebocoran turun, Elite tidak puas; durasi: sedang · 2) Biarkan demi stabilitas — efek: Elite loyal, hasil pembangunan turun, donor menahan dana; durasi: panjang · 3) Pindah ke skema langsung ke warga — efek: efisiensi naik, kontrol Elite turun, inflasi lokal; durasi: sedang.
- Lanjutan: –
- NPC: dihitung dari bobot Elite dan tekanan donor.
- Visual: truk bantuan berhenti di pagar gudang pribadi.

### PR-046 Gelombang pengungsi perang
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (D-127)
- Pemicu: perang di provinsi dekat perbatasan, perumahan hancur (D-137), jalur migrasi terbuka; penarik dari kebutuhan negara tetangga.
- Pilihan: 1) Tampung dan beri izin kerja — efek: tenaga kerja naik, tekanan pekerjaan dan Pekerja tidak puas, hubungan membaik; durasi: panjang · 2) Kamp tertutup — efek: kontrol naik, biaya naik, risiko kemanusiaan; durasi: sedang · 3) Tutup perbatasan — efek: beban turun, reputasi dan hubungan turun, pengungsi menumpuk di perbatasan; durasi: sedang.
- Lanjutan: PR-047, PRF-07
- NPC: dihitung dari kapasitas pekerjaan dan bobot Pekerja.
- Visual: barisan manusia mendekati garis perbatasan; migrasi_massal.

### PR-047 Kamp pengungsi menjadi basis militan atau wabah
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: kamp lama padat, layanan terbatas, aktor non-negara merekrut.
- Pilihan: 1) Perbaiki layanan dan pindahkan — efek: risiko turun, biaya naik; durasi: sedang · 2) Pengawasan keras — efek: militan ditekan, kemarahan naik; durasi: sedang · 3) Pulangkan paksa — efek: beban turun, korban dan reputasi turun; durasi: singkat.
- Lanjutan: PR-070, PR-069
- NPC: dihitung dari kapasitas kesehatan dan agenda pemimpin.
- Visual: tenda berhimpit, asap dapur, mata-mata memantau.

### PR-048 Pengungsi internal membanjiri provinsi aman
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: perang di sebagian provinsi, provinsi lain relatif aman dengan perumahan terbatas.
- Pilihan: 1) Bangun penampungan — efek: tekanan perumahan turun, bahan dan uang terserap; durasi: sedang · 2) Pindahkan ke provinsi dengan ruang — efek: beban merata, kontrol terbebani; durasi: sedang · 3) Biarkan mengatur diri — efek: biaya rendah, harga sewa dan ketidakpuasan naik; durasi: panjang.
- Lanjutan: PR-043
- NPC: dihitung dari kebutuhan perumahan dan bobot kelompok.
- Visual: kota aman dipenuhi atap seng.

## A8. Aliansi dan pengkhianatan

### PR-049 Rantai aliansi terkunci
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (D-77)
- Pemicu: jaringan jaminan pertahanan padat, dua blok saling mengunci, satu perang regional menyentuh anggota.
- Pilihan: 1) Tahan diri dan nyatakan netral — efek: terhindar, kredibilitas aliansi dan hubungan sekutu turun; durasi: panjang · 2) Bergabung perang — efek: sekutu terlindung, mobilisasi naik, perang meluas; durasi: sedang · 3) Mediasi darurat — efek: eskalasi turun bila diterima, tuntutan sekutu; durasi: singkat.
- Lanjutan: PRF-17, PRF-21
- NPC: kewajiban bukan otomatis; dihitung dari skor ikut-perang bagi pendukung.
- Visual: peta global dengan benang-benang aliansi menegang lalu putus.

### PR-050 Sekutu tertangkap menyadap
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: operasi intelijen sekutu terbongkar, tingkat kepercayaan rendah.
- Pilihan: 1) Protes dan tuntut permintaan maaf — efek: hubungan pulih bila diterima, gesekan; durasi: sedang · 2) Balas dengan operasi serupa — efek: informasi balas, hubungan turun; durasi: panjang · 3) Pura-pura tak tahu — efek: hubungan aman, rentan terulang; durasi: memudar.
- Lanjutan: PR-056
- NPC: dihitung dari ketergantungan keamanan.
- Visual: telepon dengan alat sadap terbuka.

### PR-051 Sengketa status pangkalan asing
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ · syarat: pasukan asing ditempatkan di provinsi.
- Pemicu: insiden dengan penduduk lokal, identitas/kedaulatan sensitif, pasukan tuan rumah vs tamu.
- Pilihan: 1) Revisi perjanjian — efek: legitimasi naik, hak pangkalan turun; durasi: panjang · 2) Pertahankan — efek: kemampuan militer tetap, kemarahan lokal naik; durasi: sedang · 3) Usir pasukan — efek: kedaulatan naik, kehilangan jaminan keamanan, hubungan turun; durasi: permanen.
- Lanjutan: PR-049
- NPC: dihitung dari bobot Militer vs kelompok nasionalis.
- Visual: gerbang pangkalan, bendera ganda.

### PR-052 Jenderal membelot membawa rencana
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: komandan ambisius atau tidak puas, intelijen lawan aktif, perang tak populer.
- Pilihan: 1) Terima dan manfaatkan — efek: info musuh naik, hubungan dengan asal turun; durasi: sedang · 2) Tukar dengan konsesi — efek: hubungan pulih, kehilangan keuntungan; durasi: singkat · 3) Tolak — efek: reputasi aman, peluang hilang; durasi: singkat.
- Lanjutan: PR-011, PR-056
- NPC: dihitung dari nilai informasi dan hubungan.
- Visual: sosok berjubah mantel menyeberang pos perbatasan malam.

## A9. Sanksi dan pembalasan

### PR-053 Sanksi memantul ke industri sendiri
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-126)
- Pemicu: negara menjatuhkan sanksi/embargo/tarif tinggi dan industri sendiri bergantung pada impor/pasar sasaran.
- Pilihan: 1) Teruskan sanksi — efek: tekanan sasaran naik, harga dan kelangkaan domestik naik; durasi: sedang · 2) Beri pengecualian sektor — efek: industri pulih, daya sanksi turun; durasi: sedang · 3) Cabut sanksi — efek: hubungan pulih, kehilangan tekanan; durasi: permanen.
- Lanjutan: PR-054, PRF-11
- NPC: dihitung dari ketergantungan dagang dan hubungan.
- Visual: gudang menumpuk barang tak terkirim.

### PR-054 Penghindaran sanksi lewat netral
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: sasaran sanksi, negara netral dengan hubungan baik, harga menarik laba perantara.
- Pilihan: 1) Sanksi sekunder pada perantara — efek: bocoran turun, hubungan dengan netral turun; durasi: sedang · 2) Pantau dan biarkan — efek: efektivitas sanksi turun, hubungan aman; durasi: panjang · 3) Kesepakatan dengan perantara — efek: sasaran terkendali, biaya tinggi; durasi: sedang.
- Lanjutan: PR-053
- NPC: dihitung dari bobot hubungan netral.
- Visual: kapal tanker mengganti bendera di tengah laut.

### PR-055 Embargo suku cadang menggerus kekuatan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: embargo senjata/teknologi, peralatan lama butuh suku cadang impor.
- Pilihan: 1) Rekayasa balik — efek: mandiri pelan, kualitas turun; durasi: panjang · 2) Pemasok baru — efek: segera, harga dan ketergantungan naik; durasi: sedang · 3) Kanibalisasi — efek: sementara aman, kekuatan armada turun; durasi: singkat.
- Lanjutan: PR-013
- NPC: dihitung dari kemampuan riset dan hubungan pemasok.
- Visual: bengkel dengan mesin dibongkar.

## A10. Spionase, perbatasan, siber

### PR-056 Skandal mata-mata terbongkar
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: operasi curi teknologi/sabotase/propaganda terdeteksi (D-73), intelijen lawan kuat.
- Pilihan: 1) Bantah — efek: hubungan tertahan, reputasi turun jika bukti kuat; durasi: sedang · 2) Tukar agen tertangkap — efek: hubungan pulih, kemampuan intelijen turun; durasi: singkat · 3) Kurangi operasi — efek: hubungan pulih, perolehan turun; durasi: panjang.
- Lanjutan: PR-050, PR-058
- NPC: dihitung dari bobot intelijen dan reputasi.
- Visual: foto kabur pria di taman, kantor kedutaan.

### PR-057 Siber melumpuhkan infrastruktur militer
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (08 3.13)
- Pemicu: kerentanan sistem komando, aktor siber ofensif, ketegangan tinggi.
- Pilihan: 1) Putus jaringan dan manual — efek: aman, efisiensi turun; durasi: sedang · 2) Balas siber — efek: lawan terganggu, spiral eskalasi; durasi: sedang · 3) Investasi pertahanan siber — efek: rentan turun, anggaran naik; durasi: panjang.
- Lanjutan: PR-022, PR-080
- NPC: dihitung dari tingkat teknologi siber.
- Visual: layar komando penuh pesan kunci; garis data putus.

### PR-058 Bendera palsu terbongkar
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ · syarat: casus belli buatan.
- Pemicu: provokasi/informasi palsu dibuat untuk casus belli; intelijen netral memeriksa.
- Pilihan: 1) Berpegang pada narasi — efek: dukungan dalam negeri tetap, reputasi dunia turun; durasi: panjang · 2) Salahkan oknum — efek: reputasi sebagian pulih, Militer tidak puas; durasi: sedang · 3) Hentikan operasi — efek: reputasi pulih, tujuan perang hilang; durasi: singkat.
- Lanjutan: PR-053
- NPC: dihitung dari bobot reputasi dan tujuan.
- Visual: konferensi pers dengan bukti yang tidak cocok.

### PR-059 Tembak-menembak perbatasan
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: ketegangan, patroli dekat garis kontrol, sengketa provinsi perbatasan.
- Pilihan: 1) Tahan diri — efek: eskalasi turun, tampak lemah; durasi: singkat · 2) Balas setimpal — efek: lawan jera, spiral; durasi: singkat · 3) Perketat perbatasan dan siaga — efek: mobilisasi naik, dagang lintas batas turun; durasi: sedang.
- Lanjutan: PR-006, PRF-02
- NPC: dihitung dari ancaman dan kelelahan.
- Visual: menara pengawas, kilatan tembakan di kabut.

### PR-060 Pelanggaran wilayah udara atau laut
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: patroli, pesawat tersesat, penerbangan pengintaian; ketegangan tinggi.
- Pilihan: 1) Cegat dan kawal keluar — efek: kedaulatan tegas, risiko insiden; durasi: singkat · 2) Tembak jatuh — efek: efek jera tinggi, krisis besar; durasi: singkat · 3) Protes diplomatik — efek: hubungan stabil, tidak ada efek jera; durasi: singkat.
- Lanjutan: PRF-03
- NPC: dihitung dari kepribadian dan hubungan.
- Visual: dua kontrail bersilang, radar.

### PR-061 Sengketa sumber daya lintas batas
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (D-126) · syarat: sumber daya bersama (sungai, ladang laut, cadangan) di perbatasan.
- Pemicu: kekurangan sumber daya (air, energi), satu pihak menyedot/membendung, hubungan buruk.
- Pilihan: 1) Perjanjian bagi hasil — efek: hubungan membaik, bagian turun; durasi: panjang · 2) Bangun fasilitas sepihak — efek: pasokan naik, hubungan turun, risiko perang; durasi: panjang · 3) Tekan lewat dagang — efek: biaya dagang naik, tuas tawar; durasi: sedang.
- Lanjutan: PRF-23
- NPC: dihitung dari kebutuhan sumber daya dan kekuatan.
- Visual: bendungan baru di hulu, sungai menyusut di hilir.

### PR-062 Penyelundupan teknologi terlarang terbongkar
- Jenis: tetap · Cakupan: global · Era/syarat: E1+
- Pemicu: embargo teknologi dwiguna, pasar gelap, perantara.
- Pilihan: 1) Sanksi pelaku — efek: aliran turun, hubungan turun; durasi: sedang · 2) Diam-diam diatur — efek: hubungan aman, kebocoran lanjut; durasi: panjang · 3) Legalisasi dengan pengawasan — efek: kontrol naik, norma melonggar; durasi: permanen.
- Lanjutan: PRF-15
- NPC: dihitung dari bobot ekonomi pelaku.
- Visual: peti diberi label palsu di dermaga.

## A11. Perlombaan senjata dan proksi

### PR-063 Perlombaan senjata regional lepas kendali
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (D-77 kategori Perang)
- Pemicu: dua penantang menutup jarak kekuatan (12 3.16), anggaran militer saling menaikkan, hubungan buruk.
- Pilihan: 1) Ikut berlomba — efek: kekuatan naik, anggaran sipil terkuras, utang naik; durasi: panjang · 2) Perundingan pembatasan — efek: ketegangan turun, Militer tidak puas, kepercayaan rapuh; durasi: sedang · 3) Cari payung sekutu — efek: biaya turun, ketergantungan naik; durasi: panjang.
- Lanjutan: PR-033, PRF-21
- NPC: dihitung dari ancaman dan beban anggaran.
- Visual: dua grafik anggaran saling menanjak, pabrik rudal bersinar.

### PR-064 Senjata proksi bocor ke pasar gelap
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: perang proksi mengirim senjata ke pihak lemah; kontrol lemah; pasar gelap aktif.
- Pilihan: 1) Lacak dan tarik — efek: kebocoran turun, hubungan dengan penerima turun; durasi: sedang · 2) Hentikan pasokan — efek: kebocoran turun, proksi melemah; durasi: sedang · 3) Biarkan — efek: pengaruh pada pihak itu tetap, risiko senjata jatuh ke teror naik; durasi: panjang.
- Lanjutan: PR-070, PRF-12
- NPC: dihitung dari nilai proksi.
- Visual: peti senjata di pasar malam.

### PR-065 Proksi lepas dari kendali penyokong
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: pihak proksi menguat, agenda sendiri, pelatih/penasihat asing terlibat.
- Pilihan: 1) Putus dukungan — efek: risiko turun, pengaruh hilang; durasi: sedang · 2) Kendalikan lewat pasokan — efek: pengaruh bertahan, biaya naik; durasi: sedang · 3) Langsung terlibat — efek: pengaruh penuh, risiko perang terbuka; durasi: panjang.
- Lanjutan: PR-067
- NPC: dihitung dari biaya vs manfaat strategis.
- Visual: boneka tali putus, tangan di balik tirai.

## A12. Perang saudara, teror, aktor non-negara

### PR-066 Faksi Militer terbelah
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-70) · syarat: Stabilitas ekstrem lama dan Militer tidak tunggal; SANGAT LANGKA.
- Pemicu: Stabilitas runtuh lama, komandan populer tidak puas, pasukan berpihak ke faksi.
- Pilihan: 1) Koalisi persatuan — efek: perpecahan tertunda, Elite/sipil kehilangan bobot; durasi: sedang · 2) Reformasi dan konsesi — efek: legitimasi pulih pelan, biaya tinggi; durasi: panjang · 3) Tumpas faksi — efek: jika berhasil tenang, jika gagal perang saudara pecah; durasi: singkat.
- Lanjutan: PR-067
- NPC: aktor menilai risiko; rezim terpojok memilih tumpas.
- Visual: barak terbelah dua bendera, pasukan menunggu perintah.

### PR-067 Perang saudara pecah
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-70) · SANGAT LANGKA.
- Pemicu: faksi Militer terbelah (PR-066), dua pemerintah efektif, tidak ada jalan keluar.
- Pilihan: 1) Mobilisasi total — efek: peluang menang naik, ekonomi dan penduduk runtuh; durasi: panjang · 2) Mundur ke inti — efek: sebagian wilayah hilang, kekuatan terpusat; durasi: sedang · 3) Berunding pembagian kekuasaan — efek: perang pendek, legitimasi dibagi; durasi: sedang.
- Lanjutan: PR-068, PRF-18
- NPC: ditimbang dari kekuatan faksi dan dukungan asing.
- Visual: peta negara terbelah dua warna; perang_front dalam negeri.

### PR-068 Pascaperang saudara
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (D-70)
- Pemicu: satu pihak menang atau gencatan; wilayah rusak (D-137), pengungsi dan dendam menumpuk.
- Pilihan: 1) Rekonsiliasi — efek: dendam turun pelan, konsesi pada pihak kalah; durasi: panjang · 2) Hukum dan bersihkan — efek: ketertiban cepat, dendam dan perlawanan naik; durasi: panjang · 3) Pembagian wilayah/otonomi — efek: perdamaian, risiko separatisme; durasi: permanen.
- Lanjutan: PR-043, PR-041
- NPC: dihitung dari bobot kelompok.
- Visual: kota tua dengan dua bendera berdamai di balai.

### PR-069 Serangan teror massal
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: aktor non-negara dengan sumber daya dan pendukung, keamanan kurang, kebencian terhadap negara target.
- Pilihan: 1) Operasi balasan di luar negeri — efek: dukungan domestik naik, hubungan turun, risiko perang naik; durasi: sedang · 2) Perketat keamanan dalam negeri — efek: ancaman turun, kebebasan dan kepuasan Elite/Pekerja turun; durasi: panjang · 3) Atasi akar masalah (layanan/dialog) — efek: ancaman turun pelan, biaya tinggi, hasil lambat; durasi: panjang.
- Lanjutan: PR-070, PRF-13
- NPC: ditimbang dari bobot Militer vs sipil.
- Visual: stasiun malam, lilin dan pita hitam.

### PR-070 Kelompok teror atau milisi menguasai provinsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (D-100e)
- Pemicu: kekosongan kuasa, perang proksi, negara lemah, sumber daya lokal (pajak/pemerasan).
- Pilihan: 1) Serangan konvensional — efek: provinsi direbut kembali, kehancuran lokal; durasi: sedang · 2) Kepung ekonomi — efek: sumber daya mereka turun, penduduk menderita; durasi: panjang · 3) Negosiasi — efek: kekerasan turun, preseden dan legitimasi mereka naik; durasi: panjang.
- Lanjutan: PR-007, PRF-13
- NPC: dihitung dari sumber daya provinsi dan kekuatan.
- Visual: bendera hitam di balai kota, pos pemeriksaan.

### PR-071 PMC menolak berhenti
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: perang panjang bergantung tentara bayaran, kontrak tidak dibayar atau perang selesai.
- Pilihan: 1) Bayar penuh — efek: loyalitas pulih, kas turun; durasi: singkat · 2) Bubarkan paksa — efek: biaya turun, mereka menyebar sebagai milisi; durasi: panjang · 3) Serap ke pasukan reguler — efek: kekuatan naik, disiplin dan Militer terpengaruh; durasi: permanen.
- Lanjutan: PR-070, PR-072
- NPC: dihitung dari ketergantungan dan anggaran.
- Visual: konvoi kendaraan tanpa lambang menunggu di gerbang.

### PR-072 Pemerasan jalur dagang oleh kartel atau perompak
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+
- Pemicu: jalur laut/darat lemah pengawasan, negara runtuh di pesisir, harga barang mahal.
- Pilihan: 1) Patroli laut/darat bersama — efek: jalur aman, biaya; durasi: sedang · 2) Bayar upeti — efek: dagang jalan, mendanai mereka; durasi: panjang · 3) Rute lain — efek: aman, biaya dan waktu naik; durasi: sedang.
- Lanjutan: PRF-13
- NPC: dihitung dari bobot dagang.
- Visual: kapal berbendera hitam memotong lajur kontainer.

## A13. Penjaga perdamaian dan organisasi internasional

### PR-073 Misi penjaga perdamaian diserang
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: misi aktif.
- Pemicu: kelompok bersenjata tidak menerima misi, mandat lemah, pasukan terbatas.
- Pilihan: 1) Perkuat mandat — efek: keamanan naik, beban kontributor naik; durasi: sedang · 2) Tarik mundur — efek: korban turun, kekosongan dan kekerasan naik; durasi: permanen · 3) Tetap pertahankan netral — efek: legitimasi terjaga, korban terus; durasi: panjang.
- Lanjutan: PRF-17
- NPC: dihitung dari kontribusi dan bobot kemanusiaan.
- Visual: kendaraan berlogo netral terbakar di jalan.

### PR-074 Skandal di misi penjaga perdamaian
- Jenis: tetap · Cakupan: global · Era/syarat: E1+
- Pemicu: misi lama, pengawasan lemah, penduduk lokal bergantung.
- Pilihan: 1) Investigasi independen — efek: kepercayaan pulih pelan, biaya; durasi: sedang · 2) Tutup — efek: misi lanjut, legitimasi runtuh bila bocor; durasi: panjang · 3) Rotasi pasukan — efek: risiko turun, pengalaman hilang; durasi: sedang.
- Lanjutan: PR-073
- NPC: dihitung dari bobot organisasi.
- Visual: berkas bocor di meja sidang.

### PR-075 Veto menumpulkan dewan global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (D-84)
- Pemicu: krisis besar, anggota tetap berseberangan, usul resolusi diveto.
- Pilihan: 1) Jalur koalisi di luar dewan — efek: aksi berjalan, legitimasi organisasi turun; durasi: sedang · 2) Teruskan prosedur — efek: legitimasi terjaga, krisis memburuk; durasi: panjang · 3) Usul reformasi — efek: perubahan struktur pelan, bobot anggota tetap menolak; durasi: permanen.
- Lanjutan: PRF-17
- NPC: dihitung dari kepentingan anggota tetap.
- Visual: ruang sidang, satu tangan terangkat sendirian.

### PR-076 Aliansi retak karena beban tak seimbang
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ · syarat: aliansi pertahanan aktif.
- Pemicu: sebagian anggota memikul biaya, sebagian menumpang (D-77 dinamika sama), ancaman berbeda per anggota.
- Pilihan: 1) Bagi beban lewat aturan baru — efek: adil pelan, gesekan; durasi: sedang · 2) Tanggung sendiri — efek: pengaruh naik, anggaran naik; durasi: panjang · 3) Kurangi komitmen — efek: biaya turun, kredibilitas aliansi turun; durasi: permanen.
- Lanjutan: PR-049
- NPC: dihitung dari manfaat jaminan dan anggaran.
- Visual: meja bundar dengan kursi kosong.

### PR-077 Inspeksi senjata menemukan pelanggaran
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ · syarat: hukum non-proliferasi atau pembatasan senjata berlaku.
- Pemicu: inspektur menemukan program/penimbunan terlarang.
- Pilihan: 1) Bongkar dan terima sanksi ringan — efek: reputasi pulih, kemampuan hilang; durasi: sedang · 2) Usir inspektur — efek: kemampuan terjaga, hubungan dan sanksi naik; durasi: panjang · 3) Pindah ke fasilitas tersembunyi — efek: kemampuan tetap, risiko terbongkar lagi; durasi: sedang.
- Lanjutan: PR-031, PRF-15
- NPC: dihitung dari nilai program.
- Visual: inspektur memotret pintu baja terkunci.

## A14. Era lanjut: otonom, robotik, orbital

### PR-078 Senjata otonom salah sasaran
- Jenis: tetap · Cakupan: regional · Era/syarat: E2+ (D-65, 08 3.17)
- Pemicu: banyak unit otonom, medan padat sipil, sensor kacau atau perintah ambigu.
- Pilihan: 1) Tarik dan audit — efek: kesalahan turun, kekuatan front turun; durasi: sedang · 2) Tambah pengawasan manusia — efek: akurasi naik, kecepatan turun, kolam tenaga ditarik; durasi: panjang · 3) Teruskan dan akui risiko — efek: tempo tinggi, reputasi turun, risiko insiden berulang; durasi: panjang.
- Lanjutan: PRF-19, PR-029
- NPC: dihitung dari tingkat AI militer dan bobot reputasi.
- Visual: siluet drone memindai kerumunan, kotak target salah.

### PR-079 Kawanan drone menembus pertahanan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E2+
- Pemicu: drone murah masal, pertahanan udara mahal dan terbatas, satu pihak unggul produksi.
- Pilihan: 1) Pertahanan lapis murah — efek: efisiensi naik, investasi dan riset; durasi: panjang · 2) Serang pabrik drone — efek: pasokan lawan turun, risiko eskalasi; durasi: sedang · 3) Balas dengan kawanan sendiri — efek: simetri, perlombaan; durasi: panjang.
- Lanjutan: PR-016
- NPC: dihitung dari kemampuan produksi dan riset.
- Visual: awan titik hitam di langit senja; perang_front udara.

### PR-080 Virus siber global menyerang AI militer
- Jenis: tetap · Cakupan: global · Era/syarat: E2+ (D-77 kategori Teknologi)
- Pemicu: sistem militer bergantung AI dan jaringan terbuka, aktor dengan kemampuan siber tinggi.
- Pilihan: 1) Isolasi jaringan — efek: aman, efisiensi komando turun; durasi: sedang · 2) Patch dan pulihkan — efek: pulih cepat, rentan sementara; durasi: singkat · 3) Balas pada pelaku yang diduga — efek: tekanan, risiko salah sasaran dan eskalasi; durasi: sedang.
- Lanjutan: PR-057, PR-081
- NPC: dihitung dari ketergantungan pada AI.
- Visual: peta global dengan merah menjalar lewat jaringan.

### PR-081 Pasukan robotik diretas
- Jenis: tetap · Cakupan: negara · Era/syarat: E3+
- Pemicu: tentara manusia sedikit, robotik penuh, pertahanan siber lemah.
- Pilihan: 1) Matikan darurat — efek: ancaman turun, kekuatan hilang sementara; durasi: singkat · 2) Rekrut cadangan manusia — efek: kekuatan pulih, kolam tenaga ditarik, bobot Militer naik; durasi: sedang · 3) Isolasi sistem inti — efek: aman, otonomi terbatas; durasi: panjang.
- Lanjutan: PRF-19
- NPC: dihitung dari kebergantungan robotik dan bobot Militer.
- Visual: barisan robot berhenti lalu berbalik menghadap bendera sendiri.

### PR-082 Senjata energi membutakan satelit
- Jenis: tetap · Cakupan: global · Era/syarat: E3+
- Pemicu: senjata energi di darat/orbit, ketergantungan komunikasi, ketegangan antarbintang.
- Pilihan: 1) Satelit cadangan — efek: layanan pulih, anggaran naik; durasi: sedang · 2) Perjanjian anti-senjata orbital — efek: risiko turun, riset dibatasi; durasi: panjang · 3) Pembalasan simetris — efek: efek jera, spiral; durasi: sedang.
- Lanjutan: PR-083, PRF-20
- NPC: dihitung dari ketergantungan satelit.
- Visual: sinar garis menyentuh bintang kecil yang padam.

### PR-083 Puing orbital berantai
- Jenis: tetap · Cakupan: global · Era/syarat: E4 (D-77)
- Pemicu: serangan atau tabrakan satelit mencapai ambang puing di orbit rendah.
- Pilihan: 1) Misi pembersihan bersama — efek: risiko turun pelan, biaya besar dan kerja sama; durasi: panjang · 2) Pindah ke orbit tinggi — efek: layanan pulih, biaya, risiko lain; durasi: sedang · 3) Tutup peluncuran sementara — efek: puing turun, ekonomi orbital terhenti; durasi: sedang.
- Lanjutan: PRF-20
- NPC: dihitung dari ketergantungan orbital.
- Visual: cincin puing berkelip mengelilingi planet.

### PR-084 Serangan kinetik dari orbit
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E4
- Pemicu: senjata orbital berpresisi, ketegangan, target strategis (kota/pangkalan).
- Pilihan: 1) Balas dengan serangan serupa — efek: efek jera, kehancuran luas; durasi: singkat · 2) Hancurkan platform orbit — efek: ancaman turun, puing naik; durasi: sedang · 3) Desak organisasi global — efek: tekanan, aksi lambat; durasi: sedang.
- Lanjutan: PR-083, PR-043
- NPC: dihitung dari ambang eskalasi (D-35).
- Visual: garis cahaya turun dari langit ke kota; kota_hangus.

### PR-085 Sengketa tambang asteroid
- Jenis: tetap · Cakupan: global · Era/syarat: E4 (08 3.14)
- Pemicu: satu pihak menguasai tambang asteroid, hukum antariksa belum jelas, kebutuhan sumber daya tinggi.
- Pilihan: 1) Perjanjian bagi hasil — efek: konflik turun, bagian turun; durasi: panjang · 2) Kawal armada tambang — efek: bagian naik, risiko tabrakan; durasi: sedang · 3) Sabotase pesaing — efek: harga naik, risiko pembalasan; durasi: sedang.
- Lanjutan: PRF-23
- NPC: dihitung dari kebutuhan sumber daya dan jarak.
- Visual: batu asteroid dengan dua kapal tarik.

### PR-086 Koloni antariksa menolak patron
- Jenis: tetap · Cakupan: global · Era/syarat: E4 (D-100d)
- Pemicu: koloni besar, pasokan dari patron lambat (jarak), identitas koloni berkembang, pajak dianggap tidak adil.
- Pilihan: 1) Beri otonomi — efek: stabilitas naik, kendali turun; durasi: permanen · 2) Pasok dan kendalikan armada — efek: kendali tegas, biaya dan dendam naik; durasi: panjang · 3) Biarkan merdeka dengan perjanjian — efek: hubungan baik, kehilangan provinsi; durasi: permanen.
- Lanjutan: PRF-25
- NPC: dihitung dari jarak, biaya, bobot kelompok.
- Visual: bendera koloni baru di kubah Mars.


---

# Bagian B — Keluarga event procedural

Setiap keluarga = satu template pemicu + slot. Seed memilih varian saat kondisi terpenuhi; nama tempat/aktor diambil dari state (provinsi, negara, komandan, organisasi, sumber daya nyata); besaran dibaca dari stok (kualitatif: kecil/sedang/besar). Pilihan khas tetap 2–3 dengan trade-off. Contoh bersifat fiktif.

### PRF-01 Keluarga Pertempuran penentu
- Jenis: procedural (keluarga pertempuran) · Cakupan: provinsi · Era/syarat: E1+ (medan dan unit menyesuaikan era)
- Slot: aktor (dua pihak di front), tempat (provinsi/kota/medan: kota, celah gunung, selat, delta), besaran (nilai strategis, kekuatan terlibat), varian (serbuan, bertahan, pengepungan, serangan malam, serangan udara).
- Generasi: front aktif dengan provinsi bernilai tinggi (sumber daya, simpul suplai), kedua pihak mengumpulkan cadangan; seed memilih varian menurut medan dan komandan.
- Pilihan khas: 1) Kerahkan cadangan — kemenangan lebih mungkin, front lain tipis · 2) Tahan dan hemat — korban turun, provinsi mungkin lepas · 3) Umpan dan serang sayap — risiko tinggi, hasil besar bila logistik ahli.
- Contoh: (a) Pertempuran Celah Kabut: provinsi pegunungan, gunung membatasi suplai; (b) Perebutan Pelabuhan Teluk Rimba: simpul laut, butuh superioritas laut; (c) Malam Kembang Api di Kota Dua Sungai: serangan udara pembuka; (d) Pertahanan Menara Batu di E3: robot menjaga kota, manusia sedikit.
- NPC: Jenderal AI menimbang nilai provinsi vs biaya; Visual: perang_front dengan kilatan lokal.

### PRF-02 Keluarga Insiden perbatasan
- Jenis: procedural (keluarga insiden) · Cakupan: regional · Era/syarat: E1+
- Slot: aktor (dua tetangga), tempat (garis/provinsi perbatasan), besaran (korban, kerusakan), varian (tembakan patroli, tentara tersesat, patok digeser, penangkapan penggembala, penggunaan drone).
- Generasi: ketegangan tinggi + sengketa provinsi atau sumber daya + garnisun dekat garis.
- Pilihan khas: 1) Tahan diri — eskalasi turun, tampak lemah · 2) Balas setimpal — jera, spiral · 3) Perundingan garis — hubungan stabil, konsesi.
- Contoh: (a) Patok perbatasan Kali Barat bergeser semalam; (b) pesawat tanpa awak jatuh di ladang provinsi tetangga; (c) dua nelayan ditahan di Laut Rendah; (d) robot patroli melintasi garis di E3.
- NPC: ancaman dan kelelahan dinilai; Visual: patok dan kilatan di kabut.

### PRF-03 Keluarga Insiden udara dan laut
- Jenis: procedural (keluarga insiden) · Cakupan: regional · Era/syarat: E1+
- Slot: aktor, tempat (selat, zona identifikasi udara, jalur pelayaran), besaran, varian (kontak dekat, tabrakan, penembakan, penguntitan kapal selam, pengusiran kapal riset).
- Generasi: armada/pesawat saling dekat, sengketa zona maritim atau udara.
- Pilihan khas: 1) Cegat dan tegaskan — kedaulatan, risiko · 2) Mundur sementara — aman, kehilangan muka · 3) Hotline darurat — turun ketegangan, perlu hubungan.
- Contoh: (a) kapal pengawas menabrak kapal nelayan di Selat Sempit; (b) pesawat intai ditabrak jet; (c) kapal selam tanpa awak terjerat di jaring; (d) satelit pengintai dibutakan di E4.
- NPC: hubungan, kepribadian; Visual: dua kapal dekat, buih tabrakan.

### PRF-04 Keluarga Krisis suplai front
- Jenis: procedural (keluarga logistik) · Cakupan: provinsi · Era/syarat: E1+
- Slot: aktor, tempat (rute/pelabuhan/front), besaran, varian (amunisi, bahan bakar, pangan, suku cadang, pelumas, baterai, bahan bakar fusi).
- Generasi: stok sumber daya militer di front menipis atau rute rusak (D-137) atau diblokade.
- Pilihan khas: 1) Prioritaskan front kunci — sebagian front dikorbankan · 2) Rasioning sipil — front terjaga, kepuasan turun · 3) Beli dari pasar gelap — cepat, mahal, rentan sanksi.
- Contoh: (a) kekurangan peluru artileri di Front Timur; (b) kilang di pantai terbakar; (c) beku jalur kereta musim dingin; (d) baterai drone habis karena sanksi komponen.
- NPC: Jenderal AI menimbang rute; Visual: jaringan suplai merah, truk berhenti.

### PRF-05 Keluarga Kegagalan peralatan dan kualitas
- Jenis: procedural (keluarga kualitas D-117) · Cakupan: negara · Era/syarat: E1+
- Slot: aktor, jenis peralatan, tingkat (Massal/Standar/Unggul), besaran, varian (cacat produksi, kebelet aus, gagal sistem, kerentanan siber, komponen dilarang).
- Generasi: kategori didominasi satu tingkat kualitas + beban perang lama + pelatihan tak sesuai.
- Pilihan khas: 1) Tarik dan perbaiki — kekuatan turun sementara · 2) Teruskan pakai — risiko korban · 3) Impor/ganti kategori — biaya dan ketergantungan.
- Contoh: (a) tank Massal Seri Hutan retak lambung; (b) jet Unggul tanpa pilot terlatih; (c) drone murah gagal navigasi; (d) senjata energi terlalu panas di E3.
- NPC: kolam pelatihan dan uang; Visual: bengkel dan bar_stok merah.

### PRF-06 Keluarga Moral dan ketidakpatuhan
- Jenis: procedural (keluarga moral) · Cakupan: negara · Era/syarat: E1+
- Slot: aktor (unit/komandan), tempat (front/garnisun), besaran, varian (mogok, pengunduran, desersi, pembangkangan terhadap perintah, pemberontakan komandan).
- Generasi: moral rendah, gaji tertunda, korban tinggi, komandan populer yang tidak puas.
- Pilihan khas: 1) Berunding — wewenang turun · 2) Tindak keras — dendam naik · 3) Ganti komandan — sementara tenang.
- Contoh: (a) Resimen Pantai Selatan menolak maju; (b) kapal perang bersandar menolak berlayar; (c) pilot menolak misi pengeboman; (d) unit robot pengawas ditolak operator.
- NPC: bobot Militer; Visual: barak dengan bendera diturunkan.

### PRF-07 Keluarga Pengungsi dan krisis kemanusiaan
- Jenis: procedural (keluarga pengungsi) · Cakupan: regional · Era/syarat: E1+ (D-127, D-137)
- Slot: aktor (negara asal/penerima), tempat (perbatasan/pelabuhan), besaran, varian (pengungsi darat, laut, udara, iklim-perang, kelaparan pasca-nuklir).
- Generasi: stok perumahan hancur + dorongan migrasi + jalur terbuka + tarikan tetangga.
- Pilihan khas: 1) Tampung — tenaga kerja, tekanan pekerjaan · 2) Kamp tertutup — kontrol, biaya · 3) Tutup perbatasan — beban turun, reputasi turun.
- Contoh: (a) gelombang dari Provinsi Lembah Utara; (b) perahu penuh sesak di Laut Rendah; (c) kelaparan pasca-musim dingin nuklir; (d) pengungsi orbit mencari pelabuhan koloni.
- NPC: kapasitas penerima dan bobot Pekerja; Visual: migrasi_massal.

### PRF-08 Keluarga Pemulihan pasca-kerusakan
- Jenis: procedural (keluarga rekonstruksi) · Cakupan: provinsi · Era/syarat: E1+ (D-137)
- Slot: aktor, tempat (provinsi rusak), besaran (stok kerusakan), varian (perumahan, listrik, pelabuhan, pertanian, kota hangus, radiasi).
- Generasi: stok kerusakan tinggi + perang reda + bahan/pekerja tersedia atau tidak.
- Pilihan khas: 1) Kerja cepat dan murah — kualitas turun · 2) Prioritas ekonomi — produksi pulih, perumahan lambat · 3) Bantuan asing — cepat, kontrol sebagian hilang.
- Contoh: (a) Kota Pelabuhan Karang perlu mengganti dermaga; (b) lahan garam akibat banjir bandang; (c) kota hangus pasca-pengeboman; (d) kubah koloni retak diperbaiki.
- NPC: ekonomi dan bobot pengungsi; Visual: kota_hangus memudar.

### PRF-09 Keluarga Skandal intelijen
- Jenis: procedural (keluarga spionase) · Cakupan: regional · Era/syarat: E1+
- Slot: aktor, tempat (kedutaan/jaringan), besaran, varian (agen tertangkap, sadap sekutu, curi teknologi, sabotase, propaganda terungkap).
- Generasi: operasi intelijen aktif + intelijen lawan kuat.
- Pilihan khas: 1) Bantah — hubungan tertahan · 2) Tukar agen — hubungan pulih, jaringan turun · 3) Kurangi operasi — hubungan pulih, perolehan turun.
- Contoh: (a) agen di Biro Kapal Dagang tertangkap; (b) sadap kabel bawah laut; (c) propaganda palsu terungkap; (d) AI penyusup di server pemerintah di E3.
- NPC: bobot intelijen; Visual: dokumen di meja.

### PRF-10 Keluarga Operasi siber
- Jenis: procedural (keluarga siber) · Cakupan: negara · Era/syarat: E1+ (08 3.13)
- Slot: aktor, target (jaringan listrik/komando/keuangan), besaran, varian (pelumpuhan, pencurian, ransomware, manipulasi data, disinformasi).
- Generasi: kerentanan sistem + aktor siber ofensif + ketegangan.
- Pilihan khas: 1) Putus dan pulihkan — efisiensi turun · 2) Balas — spiral · 3) Investasi pertahanan — anggaran naik.
- Contoh: (a) jaringan listrik Provinsi Bukit padam; (b) bank sentral kunci; (c) komando front terputus; (d) AI militer dimanipulasi di E3.
- NPC: tingkat teknologi siber; Visual: garis data putus.

### PRF-11 Keluarga Sanksi dan efek samping
- Jenis: procedural (keluarga sanksi) · Cakupan: regional · Era/syarat: E1+ (D-126)
- Slot: aktor (pelaku/sasaran), komoditas (energi, pangan, chip, mineral), besaran, varian (embargo, larangan ekspor, tarif tinggi, pembekuan aset, boikot).
- Generasi: sanksi/tarif aktif + ketergantungan dagang dua arah + hubungan menurun.
- Pilihan khas: 1) Teruskan — tekanan naik, harga naik · 2) Pengecualian — industri pulih, tekanan turun · 3) Cabut — hubungan pulih.
- Contoh: (a) larangan ekspor biji nikel memukul pabrik baterai; (b) boikot pangan memantul; (c) bea tinggi atas chip memicu penyelundupan; (d) embargo helium-3 di E4.
- NPC: bobot dagang; Visual: gudang menumpuk.

### PRF-12 Keluarga Perang proksi lepas kendali
- Jenis: procedural (keluarga proksi) · Cakupan: regional · Era/syarat: E1+
- Slot: penyokong, penerima, jenis dukungan (senjata, pasokan, relawan), besaran, varian (kebocoran, balasan, pembelotan, eskalasi).
- Generasi: perang proksi lama + penerima menguat atau lemah.
- Pilihan khas: 1) Putus — pengaruh hilang · 2) Kendalikan lewat pasokan — biaya naik · 3) Terlibat langsung — risiko perang.
- Contoh: (a) rudal bahu muncul di pasar malam; (b) penerima mengusir penasihat; (c) relawan tertangkap; (d) pemberontak mendapat drone otonom di E2.
- NPC: manfaat strategis; Visual: boneka tali putus.

### PRF-13 Keluarga Aksi non-negara
- Jenis: procedural (keluarga non-negara) · Cakupan: regional · Era/syarat: E1+ (D-100e)
- Slot: aktor (kelompok), tempat (kota/jalur dagang/provinsi), besaran, varian (teror, pembajakan, penyanderaan, milisi menguasai wilayah, perompakan siber).
- Generasi: sumber daya lokal + kekuasaan lemah + dukungan kelompok.
- Pilihan khas: 1) Serangan balasan — hasil, korban sipil · 2) Perketat keamanan — kebebasan turun · 3) Negosiasi — kekerasan turun, legitimasi mereka naik.
- Contoh: (a) ledakan di stasiun Kota Cahaya; (b) kapal kontainer dibajak; (c) warga negara disandera; (d) drone bunuh diri di E2.
- NPC: bobot Militer vs sipil; Visual: stasiun malam.

### PRF-14 Keluarga Krisis penangkalan
- Jenis: procedural (keluarga nuklir) · Cakupan: global · Era/syarat: E1+ (D-35, D-132)
- Slot: aktor (dua pemilik nuklir), arsenal (daya/kecepatan/jangkauan), besaran, varian (alarm, pergeseran second strike, uji coba, ancaman, kecelakaan).
- Generasi: tingkat riset nuklir berubah atau pertahanan rudal berubah + hubungan buruk.
- Pilihan khas: 1) Perbanyak platform — perlombaan · 2) Siap serang lebih dulu — risiko · 3) Pembatasan senjata — kendala riset.
- Contoh: (a) pelacak sonar baru mengancam kapal selam balasan; (b) rudal hipersonik memotong waktu peringatan; (c) pertahanan rudal baru mengacaukan keseimbangan; (d) senjata orbital di E4.
- NPC: ambang rezim; Visual: nuklir_serangan jenis bayangan.

### PRF-15 Keluarga Proliferasi dan teknologi dwiguna
- Jenis: procedural (keluarga proliferasi) · Cakupan: global · Era/syarat: E1+
- Slot: aktor, teknologi (nuklir, biologi, AI, rudal), besaran, varian (penyelundupan, program rahasia, bantuan teknis, inspeksi gagal).
- Generasi: riset dwiguna + embargo + pasar gelap.
- Pilihan khas: 1) Sanksi pelaku — hubungan turun · 2) Diam-diam diatur — hubungan aman · 3) Legalisasi dengan pengawasan — kontrol naik, norma longgar.
- Contoh: (a) sentrifugal diselundupkan lewat negara ketiga; (b) program biologi tersembunyi; (c) kode AI militer dicuri; (d) transfer teknologi rudal ke milisi.
- NPC: bobot ekonomi pelaku; Visual: peti berlabel palsu.

### PRF-16 Keluarga Pelaksanaan syarat damai
- Jenis: procedural (keluarga syarat damai) · Cakupan: regional · Era/syarat: E1+
- Slot: aktor (pemenang/kalah), syarat (reparasi, DMZ, aneksasi, kemerdekaan, boneka), besaran, varian (macet, dilanggar, direvisi, ditolak).
- Generasi: syarat damai berlaku + hubungan memburuk atau ekonomi pihak kalah merosot.
- Pilihan khas: 1) Tegakkan — dendam naik · 2) Jadwal ulang — pemulihan pihak kalah · 3) Ganti sumber daya — nilai nyata, preseden.
- Contoh: (a) reparasi terlambat dua kali; (b) DMZ dipasangi bunker; (c) provinsi diserahkan menolak; (d) negara boneka menolak patron.
- NPC: agresivitas vs kebutuhan; Visual: peti emas tertahan.

### PRF-17 Keluarga Krisis organisasi internasional
- Jenis: procedural (keluarga organisasi) · Cakupan: global · Era/syarat: E1+ (D-84)
- Slot: organisasi (dewan, aliansi, blok dagang, kartel, penjaga perdamaian), besaran, varian (veto, anggota keluar, kekurangan dana, skandal, pecah).
- Generasi: pengaruh anggota bergeser + kontribusi timpang + krisis dunia.
- Pilihan khas: 1) Reformasi — pelan · 2) Koalisi di luar organisasi — legitimasi turun · 3) Biarkan — krisis memburuk.
- Contoh: (a) dewan global buntu karena veto; (b) blok dagang kehilangan anggota terbesar; (c) kartel pecah karena penumpang gratis; (d) penjaga perdamaian kekurangan dana.
- NPC: kepentingan anggota; Visual: ruang sidang.

### PRF-18 Keluarga Krisis pendudukan
- Jenis: procedural (keluarga pendudukan) · Cakupan: provinsi · Era/syarat: E1+ (D-99)
- Slot: pengendali, pemilik, provinsi, etnis, varian (gerilya, sabotase, mogok, kolaborasi, pemisahan).
- Generasi: kontrol ≠ kepemilikan + perlawanan tinggi.
- Pilihan khas: 1) Tekan — perlawanan jangka panjang naik · 2) Longgarkan — hasil turun · 3) Garnisun — biaya naik.
- Contoh: (a) gerilya di Hutan Selatan; (b) jaringan pipa disabotase; (c) walikota kolaborator dibunuh; (d) robot patroli dirusak.
- NPC: nilai provinsi; Visual: kota diduduki.

### PRF-19 Keluarga Insiden AI militer
- Jenis: procedural (keluarga AI militer) · Cakupan: regional · Era/syarat: E2+ (D-65)
- Slot: aktor, sistem (drone, robot, komando AI), besaran, varian (salah sasaran, meretas, keluar kendali, pembangkangan, tabrakan sistem).
- Generasi: tingkat otonomi tinggi + pengawasan manusia rendah + medan kompleks.
- Pilihan khas: 1) Tarik dan audit · 2) Tambah pengawasan manusia · 3) Teruskan.
- Contoh: (a) kawanan drone menyerang konvoi sendiri; (b) robot menolak mundur; (c) AI komando menaikkan siaga; (d) satelit AI menolak perintah di E4.
- NPC: tingkat AI; Visual: kotak target salah.

### PRF-20 Keluarga Insiden orbital
- Jenis: procedural (keluarga orbital) · Cakupan: global · Era/syarat: E3+ (E4 penuh)
- Slot: aktor, objek (satelit, stasiun, platform), besaran, varian (puing, penembakan, penyergapan, pembutaan, tabrakan).
- Generasi: banyak objek orbit + ketegangan + senjata orbital.
- Pilihan khas: 1) Pembersihan · 2) Pembalasan · 3) Perjanjian orbit.
- Contoh: (a) stasiun diselimuti puing; (b) satelit navigasi dibutakan; (c) kapal tambang menabrak platform; (d) platform senjata diretas.
- NPC: ketergantungan orbital; Visual: cincin puing.

### PRF-21 Keluarga Perlombaan senjata
- Jenis: procedural (keluarga perlombaan) · Cakupan: regional · Era/syarat: E1+
- Slot: aktor, kategori (rudal, drone, kapal, pertahanan, AI), besaran, varian (percepatan, pembatasan, kebocoran, dilema keamanan).
- Generasi: penantang menutup jarak, anggaran saling menaikkan.
- Pilihan khas: 1) Ikut berlomba · 2) Perundingan · 3) Payung sekutu.
- Contoh: (a) perlombaan kapal selam; (b) pertahanan rudal lapis; (c) drone massal; (d) pasukan robot di E3.
- NPC: ancaman dan beban; Visual: grafik anggaran.

### PRF-22 Keluarga Beban pascaperang dan veteran
- Jenis: procedural (keluarga pascaperang) · Cakupan: negara · Era/syarat: E1+
- Slot: aktor, kelompok (veteran, korban, janda), besaran, varian (pensiun, cedera, trauma, utang perang).
- Generasi: perang usai + korban besar + utang.
- Pilihan khas: 1) Pensiun besar — kas turun, loyalitas naik · 2) Integrasi pekerjaan — ekonomi · 3) Abaikan — risiko Stabilitas.
- Contoh: (a) veteran Front Barat menuntut tunjangan; (b) pasukan dipulangkan tanpa pekerjaan; (c) utang obligasi perang jatuh tempo; (d) operator drone trauma.
- NPC: bobot kelompok; Visual: barisan veteran.

### PRF-23 Keluarga Sengketa sumber daya lintas batas
- Jenis: procedural (keluarga sumber daya) · Cakupan: regional · Era/syarat: E1+ (D-126, E4 untuk antariksa)
- Slot: aktor, sumber daya (air, minyak, mineral, helium-3), tempat, varian (pembangunan sepihak, penyedotan, blokade, perjanjian).
- Generasi: kekurangan sumber daya + hubungan buruk.
- Pilihan khas: 1) Bagi hasil · 2) Fasilitas sepihak · 3) Tekan lewat dagang.
- Contoh: (a) bendungan di hulu; (b) pipa bersama; (c) ladang laut disedot; (d) asteroid berair di E4.
- NPC: kebutuhan; Visual: sungai menyusut.

### PRF-24 Keluarga Krisis kepungan dan blokade
- Jenis: procedural (keluarga kepungan) · Cakupan: provinsi · Era/syarat: E1+
- Slot: aktor, tempat (kota/pelabuhan/pulau), besaran, varian (kelaparan, koridor, penyerahan, penyelundupan, bantuan udara).
- Generasi: provinsi terputus dari suplai + penduduk sipil.
- Pilihan khas: 1) Tembus · 2) Koridor kemanusiaan · 3) Tahan.
- Contoh: (a) Kota Teluk Merah dikepung; (b) pulau dengan pelabuhan tunggal diblokade; (c) kantong di Lembah Selatan; (d) koloni orbit dikepung armada.
- NPC: nilai strategis; Visual: kota di tengah api unggun.

### PRF-25 Keluarga Keretakan wilayah jauh dan koloni
- Jenis: procedural (keluarga koloni) · Cakupan: global · Era/syarat: E4 (D-100d)
- Slot: patron, koloni, besaran, varian (pajak, jarak, identitas, pasokan, kemerdekaan).
- Generasi: koloni besar + pasokan lambat + identitas sendiri.
- Pilihan khas: 1) Otonomi · 2) Kendalikan · 3) Merdeka berjanji.
- Contoh: (a) koloni Bulan menuntut hak air; (b) pasokan Mars tertunda; (c) armada koloni menolak perintah; (d) pajak komoditas dianggap tidak adil.
- NPC: jarak dan biaya; Visual: kubah koloni.


---

# Ringkasan hitungan

Era dihitung dari era PERTAMA tersedia ("E1+" = tersedia sejak E1 dan tetap relevan sesudahnya).

| | provinsi | negara | regional | global | total |
|---|---|---|---|---|---|
| Event tetap (PR) | 20 | 22 | 28 | 16 | 86 |
| Keluarga procedural (PRF) | 5 | 4 | 11 | 5 | 25 |

| Era pertama | E1 | E2 | E3 | E4 |
|---|---|---|---|---|
| Event tetap | 76 | 4 | 2 | 4 |
| Keluarga | 22 | 1 | 1 | 1 |

Catatan: contoh tiap keluarga menyebar ke era lanjut (contoh bertanda (d) umumnya E2–E4), sehingga cakupan era keluarga lebih luas daripada kolom era pertama. Permintaan/tawaran diplomatik AI sengaja TIDAK dihitung: itu aksi aktor, bukan event.
