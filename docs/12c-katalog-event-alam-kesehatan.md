# 12c — Katalog Event Alam, Iklim, Lingkungan, Kesehatan, dan Bencana

Tujuan: katalog event tetap dan keluarga event procedural untuk alam, iklim, lingkungan, kesehatan, dan bencana. Dipakai sebagai sumber isi pop-up (D-73) dan event global (D-77).
Status: DISEPAKATI D-138 (isi katalog bersifat daftar kandidat; angka penyetelan di `data/*.json`, bukan di dokumen ini).
Terkait: [12 Masa depan procedural](12-procedural-future.md) · [05 Ekonomi](05-economy-resources.md) · [06 Populasi](06-population-society.md) · [01-decisions](01-decisions.md) (D-49, D-65, D-66, D-73, D-77, D-127, D-130, D-136, D-137)

## Aturan umum

- Event dipicu oleh angka/kondisi simulasi (stok CO₂/suhu, pangan, air, kapasitas kesehatan, stok kerusakan), bukan tanggal atau skrip. Bencana alam acak (gempa, letusan, supervolcano, asteroid, badai matahari) = satu-satunya sumber murni acak, berbasis data dan sangat langka (D-77).
- Tanpa angka penyetelan di dokumen ini. Durasi memakai kata: singkat, sedang, panjang, permanen, memudar.
- Setiap pilihan punya lawan (D-65); tidak ada pilihan yang selalu menang. NPC memutuskan lewat skor ramalan yang sama dengan pemain (D-66).
- Kerusakan = stok per provinsi (D-137); pemulihan = resep bahan + pekerja + uang. Peta mengikuti state simulasi (D-130); malam mengikuti D-136.
- Nama peristiwa generik; tidak menyalin event, nama, atau kejadian nyata dari game atau sejarah lain.
- Era dipakai label: awal (2000-an), krisis iklim (2050-an ke atas), masa depan procedural, antariksa (2200+).


## Indeks

| Cakupan | Event tetap (ID) |
|---|---|
| provinsi (27) | AL-001…AL-076 (daftar: 001, 002, 003, 004, 005, 006, 007, 008, 009, 010, 011, 012, 013, 014, 015, 016, 017, 018, 019, 020, 021, 022, 023, 073, 074, 075, 076) |
| negara (26) | AL-024…AL-078 (daftar: 024, 025, 026, 027, 028, 029, 030, 031, 032, 033, 034, 035, 036, 037, 038, 039, 040, 041, 042, 043, 044, 045, 046, 047, 048, 078) |
| regional (12) | AL-049…AL-060 (daftar: 049, 050, 051, 052, 053, 054, 055, 056, 057, 058, 059, 060) |
| global (13) | AL-061…AL-077 (daftar: 061, 062, 063, 064, 065, 066, 067, 068, 069, 070, 071, 072, 077) |

Total event tetap: 78. Total keluarga procedural: 25 (ALF-01…ALF-25).

## A. Event tetap

### AL-001 Gempa darat besar
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Acak sangat langka per provinsi di zona patahan (D-77); keparahan naik bila bangunan rapuh dan kapasitas respons rendah
- Pilihan: 1) Bangun cepat — efek: stok kerusakan perumahan turun cepat, utang naik; durasi: sedang · 2) Bangun bertahap — efek: hemat, pengungsi tertahan, migrasi keluar naik; durasi: panjang · 3) Minta bantuan asing — efek: pulih cepat dan murah, hubungan donor membaik, ketergantungan/pengaruh asing naik; durasi: sedang
- Lanjutan: AL-002, AL-016, AL-038
- NPC: Negara kaya bangun cepat; miskin minta bantuan; ramalan menimbang utang vs Stabilitas
- Visual: gempa_tsunami: tanah retak, bangunan runtuh, kota provinsi bertanda puing

### AL-002 Tsunami pesisir
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Menyusul gempa/longsor bawah laut/letusan; pesisir padat, tanpa tanggul atau peringatan dini memperparah
- Pilihan: 1) Evakuasi ke pedalaman — efek: korban dan stok kerusakan pesisir dibiarkan, migrasi internal naik; durasi: permanen · 2) Tanggul dan peringatan dini — efek: mahal, kerusakan masa depan turun; durasi: panjang · 3) Pulihkan apa adanya — efek: murah, risiko berulang tetap; durasi: memudar
- Lanjutan: AL-019, AL-038
- NPC: Negara dengan pelabuhan penting memilih tanggul; hemat memilih apa adanya
- Visual: gempa_tsunami: air surut lalu gelombang menyapu garis pantai, garam menandai lahan

### AL-003 Letusan gunung berapi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Acak langka di provinsi bergunung api; keparahan menurut kepadatan sekitar kawah
- Pilihan: 1) Evakuasi luas dan zona terlarang — efek: korban turun, output/panen lahan hilang sementara; durasi: sedang · 2) Evakuasi terbatas — efek: ekonomi jalan, risiko korban naik; durasi: singkat · 3) Bantuan lalu kelola abu — efek: abu merusak panen dulu, menyuburkan tanah bertahun-tahun kemudian; durasi: panjang
- Lanjutan: AL-058, AL-038
- NPC: Ramalan menimbang korban vs output; kaya cenderung evakuasi luas
- Visual: letusan_merapi: kolom abu naik, awan menutup provinsi, tanah menggelap lalu menghijau

### AL-004 Longsor besar
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Hujan ekstrem panjang di lereng gundul dekat permukiman
- Pilihan: 1) Relokasi permukiman — efek: pengungsi naik, bahaya turun; durasi: panjang · 2) Tanam ulang dan terasering — efek: murah, perlindungan lambat; durasi: panjang · 3) Perbaiki jalan saja — efek: dagang cepat pulih, risiko tetap; durasi: memudar
- Lanjutan: AL-005
- NPC: Pilihan murah dominan kecuali kejadian berulang
- Visual: Tanah meluncur menutup jalan, rumah miring

### AL-005 Banjir bandang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Hujan ekstrem + lahan gundul/urbanisasi padat di lembah
- Pilihan: 1) Pompa dan tanggul darurat — efek: kerusakan turun, biaya besar; durasi: sedang · 2) Kanal pengalihan — efek: mahal, risiko banjir turun; durasi: permanen · 3) Kompensasi korban saja — efek: murah, kepuasan naik sebentar; durasi: singkat
- Lanjutan: AL-006, AL-014
- NPC: Menimbang utang vs kepuasan Pekerja
- Visual: banjir_naik_muka_laut: air cokelat naik di lembah

### AL-006 Banjir sungai musiman meluas
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Musim hujan kuat + sedimentasi dan tanggul usang
- Pilihan: 1) Naikkan tanggul — efek: aman, mahal; durasi: panjang · 2) Zona luapan terkendali — efek: lahan sengaja digenangi, pangan turun sementara, tanah subur; durasi: sedang · 3) Pindahkan desa rawan — efek: migrasi internal naik; durasi: permanen
- Lanjutan: AL-027
- NPC: Provinsi pertanian cenderung zona luapan
- Visual: Sungai meluap melewati garis tanggul

### AL-007 Badai/topan pantai
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era; menguat di krisis iklim
- Pemicu: Suhu laut tinggi + provinsi pesisir; peluang naik dengan suhu global
- Pilihan: 1) Evakuasi dini — efek: korban kecil, output berhenti singkat; durasi: singkat · 2) Perkuat bangunan dan pelabuhan — efek: stok infrastruktur naik, biaya; durasi: panjang · 3) Pasrah dan pulihkan — efek: hemat, kerusakan besar; durasi: sedang
- Lanjutan: AL-005, AL-057
- NPC: Negara kaya perkuat; rawan utang pasrah
- Visual: Pusaran awan mendekat, atap beterbangan

### AL-008 Kekeringan provinsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Curah hujan turun lama + cadangan air provinsi rendah
- Pilihan: 1) Jatah air ke kota — efek: pangan pertanian turun, kota stabil; durasi: sedang · 2) Impor air/pangan — efek: harga dan utang naik; durasi: singkat · 3) Sumur dalam dan irigasi — efek: hasil naik, air tanah menyusut; durasi: panjang
- Lanjutan: AL-024, AL-046
- NPC: Menimbang pangan vs air tanah; sering sumur dalam
- Visual: kekeringan_gagal_panen: ladang retak, sungai menyempit

### AL-009 Kebakaran hutan provinsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era; menguat bila panas dan kering
- Pemicu: Musim kering + hutan lebat/gambut + pemicu manusia
- Pilihan: 1) Pemadam udara — efek: hutan selamat, biaya tinggi; durasi: singkat · 2) Sekat api dan bakar terkendali — efek: kehilangan hutan sedang, risiko masa depan turun; durasi: sedang · 3) Lindungi permukiman saja — efek: hutan hangus luas, emisi CO₂ naik; durasi: panjang
- Lanjutan: AL-034, AL-039
- NPC: Negara miskin memilih opsi murah
- Visual: kebakaran_hutan: garis api, asap menutup, hutan menghitam

### AL-010 Gelombang panas kota
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era krisis iklim ke atas
- Pemicu: Suhu tinggi + kota padat beton + pendingin/listrik terbatas
- Pilihan: 1) Pusat pendingin publik — efek: kematian turun, tagihan listrik naik; durasi: singkat · 2) Batasi jam kerja luar — efek: output turun, kesehatan terjaga; durasi: singkat · 3) Penghijauan kota — efek: mahal, efek panas turun; durasi: panjang
- Lanjutan: AL-033
- NPC: Negara kaya memilih infrastruktur
- Visual: Matahari putih, aspal bergetar, ikon termometer

### AL-011 Tumpahan bahan beracun
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Pabrik/tambang/pipa dengan pengawasan lemah
- Pilihan: 1) Bersihkan penuh dan tuntut pelaku — efek: mahal, lahan pulih; durasi: sedang · 2) Tutup sebagian dan pantau — efek: hemat, penyakit kronis naik; durasi: panjang · 3) Tutupi dan bungkam — efek: Stabilitas tenang kini, kepercayaan hilang bila terbongkar; durasi: memudar
- Lanjutan: AL-022, AL-041
- NPC: Rezim represif memilih bungkam
- Visual: Genangan warna ganjil menyebar di sungai

### AL-012 Bendungan jebol
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Bendungan tua + hujan ekstrem atau gempa
- Pilihan: 1) Bangun ulang lebih kuat — efek: listrik/irigasi pulih, mahal; durasi: panjang · 2) Biarkan lembah jadi lahan basah — efek: energi hilang, ekologi pulih; durasi: permanen · 3) Pindahkan korban saja — efek: hemat, aset hilang; durasi: memudar
- Lanjutan: AL-005
- NPC: Menimbang energi vs ekologi
- Visual: Dinding air runtuh melintasi lembah

### AL-013 Kebocoran reaktor lokal
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era nuklir sipil
- Pemicu: Reaktor tua + perawatan gagal atau bencana alam; radiasi jadi stok provinsi
- Pilihan: 1) Zona eksklusi — efek: korban turun, provinsi tak berpenghuni lama; durasi: permanen · 2) Dekontaminasi besar — efek: mahal, radiasi turun cepat; durasi: panjang · 3) Tutup reaktor lain — efek: pasokan energi turun, risiko turun; durasi: permanen
- Lanjutan: AL-036
- NPC: Menimbang energi vs keselamatan; rezim kuat cenderung menyembunyikan
- Visual: Awan hijau samar, penanda radiasi menyebar

### AL-014 Wabah air kotor (kolera)
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Banjir/kamp padat + air bersih langka
- Pilihan: 1) Air bersih dan rehidrasi massal — efek: kematian turun, biaya sedang; durasi: sedang · 2) Karantina area — efek: penyebaran turun, output turun; durasi: singkat · 3) Bantuan lembaga asing — efek: cepat, pengaruh asing naik; durasi: sedang
- Lanjutan: AL-015, AL-016
- NPC: Kapasitas kesehatan menentukan
- Visual: pandemi: bintik penyakit menyebar di peta lokal

### AL-015 Epidemi di kamp pengungsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Arus pengungsi besar (D-127) + kepadatan + sanitasi lemah
- Pilihan: 1) Perluas kamp dan klinik — efek: korban turun, biaya naik; durasi: sedang · 2) Relokasi tersebar — efek: penyebaran turun, gesekan dengan warga lokal naik; durasi: sedang · 3) Tutup kamp dari luar — efek: murah, hubungan bilateral dan kemanusiaan turun; durasi: singkat
- Lanjutan: AL-052, ALF-17
- NPC: Penerima kaya memperluas; stabilitas rendah menutup
- Visual: Tenda padat, ikon tanda silang

### AL-016 Rumah sakit kewalahan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Korban massal (bencana/wabah) melebihi kapasitas layanan
- Pilihan: 1) Rumah sakit lapangan — efek: kapasitas naik cepat, biaya besar; durasi: singkat · 2) Prioritaskan kelompok produktif — efek: output terjaga, keadilan turun; durasi: sedang · 3) Impor tenaga medis — efek: hubungan membaik, ketergantungan naik; durasi: sedang
- Lanjutan: AL-029
- NPC: Menimbang keadilan vs output
- Visual: Antrean panjang, ikon palang merah

### AL-017 Penurunan tanah kota pesisir
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era krisis iklim ke atas
- Pemicu: Air tanah disedot berlebih + muka laut naik + kota besar di dataran rendah
- Pilihan: 1) Larang sedot air tanah — efek: air kota langka, penurunan berhenti; durasi: sedang · 2) Tanggul laut raksasa — efek: sangat mahal, perlindungan lama; durasi: permanen · 3) Pindahkan pusat kota — efek: migrasi internal naik; durasi: permanen
- Lanjutan: AL-018, AL-046
- NPC: Negara kaya tanggul; miskin pindah
- Visual: banjir_naik_muka_laut: jalan kota perlahan di bawah pasang

### AL-018 Banjir rob kota pesisir
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era krisis iklim ke atas
- Pemicu: Muka laut tinggi + badai pasang + tanggul tak memadai
- Pilihan: 1) Tanggul dan pompa — efek: melindungi, utang naik; durasi: panjang · 2) Zonasi mundur — efek: nilai aset turun, pesisir ditinggalkan bertahap; durasi: permanen · 3) Rumah panggung dan adaptasi — efek: hemat, kerentanan tetap; durasi: sedang
- Lanjutan: AL-047
- NPC: Prioritas aset ekonomi menentukan
- Visual: banjir_naik_muka_laut: garis air menenggelamkan blok kota

### AL-019 Salinisasi lahan sawah
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era; khas pasca tsunami atau muka laut naik
- Pemicu: Air asin masuk delta/lahan pertanian
- Pilihan: 1) Tanaman tahan garam — efek: panen pulih lambat, riset naik; durasi: panjang · 2) Pembilasan dan irigasi — efek: memakai air tawar yang langka; durasi: sedang · 3) Alih fungsi ke tambak — efek: panen padi hilang, pangan laut naik; durasi: permanen
- Lanjutan: AL-032
- NPC: Menimbang pangan vs air
- Visual: Kerak putih di petak sawah

### AL-020 Wabah belalang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Cuaca basah lalu kering + pengawasan hama lemah
- Pilihan: 1) Semprot massal — efek: panen selamat, pencemaran naik; durasi: singkat · 2) Pengendalian hayati — efek: hemat, lambat; durasi: sedang · 3) Lepas cadangan pangan — efek: stabil, cadangan turun; durasi: singkat
- Lanjutan: AL-024
- NPC: Menimbang pencemaran vs panen
- Visual: Awan serangga menutup ladang

### AL-021 Badai debu dan penggurunan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era krisis iklim ke atas
- Pemicu: Tutupan lahan hilang + kering lama
- Pilihan: 1) Sabuk hijau — efek: panen pulih pelan, murah; durasi: panjang · 2) Pindahkan peternakan — efek: tanah pulih, ekonomi lokal turun; durasi: sedang · 3) Biarkan beradaptasi — efek: kerusakan lahan bertambah; durasi: permanen
- Lanjutan: AL-039
- NPC: Menimbang lahan vs uang
- Visual: Dinding cokelat menutup horizon

### AL-022 Pencemaran sungai oleh tambang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Tambang dengan limbah di hulu permukiman
- Pilihan: 1) Hentikan tambang — efek: pendapatan turun, sungai pulih; durasi: sedang · 2) Olah limbah — efek: biaya naik, pencemaran turun; durasi: panjang · 3) Kompensasi warga saja — efek: pencemaran tetap; durasi: memudar
- Lanjutan: AL-011, AL-041
- NPC: Negara bergantung ekspor memilih kompensasi
- Visual: Sungai berubah warna di hilir

### AL-023 Semburan gas dan lumpur
- Jenis: tetap · Cakupan: provinsi · Era/syarat: semua era
- Pemicu: Pengeboran/penambangan di lapisan bertekanan
- Pilihan: 1) Hentikan operasi dan bendung — efek: mahal, perumahan terlindungi; durasi: sedang · 2) Alirkan ke laut — efek: hemat, ekologi rusak; durasi: panjang · 3) Pindahkan desa — efek: migrasi naik; durasi: permanen
- Lanjutan: AL-011
- NPC: Menimbang uang vs ekologi
- Visual: Lumpur menggenangi desa

### AL-024 Gagal panen nasional
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Cuaca ekstrem panjang/hama + stok pangan menipis
- Pilihan: 1) Impor pangan — efek: harga domestik stabil, devisa turun/utang naik; durasi: sedang · 2) Jatah pangan — efek: adil, kepuasan turun; durasi: singkat · 3) Lepas cadangan nasional — efek: tenang kini, cadangan menipis; durasi: singkat
- Lanjutan: AL-025, ALF-09
- NPC: Menimbang utang vs cadangan
- Visual: kekeringan_gagal_panen: ladang menguning gagal

### AL-025 Kelaparan
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Pangan di bawah kebutuhan lama + daya beli runtuh
- Pilihan: 1) Bantuan pangan asing — efek: tertolong, ketergantungan naik; durasi: sedang · 2) Distribusi paksa — efek: korban turun, kebebasan turun; durasi: singkat · 3) Subsidi pangan darurat — efek: korban turun, utang naik; durasi: sedang
- Lanjutan: AL-037, AL-051
- NPC: Rezim otoriter memilih paksa
- Visual: Antrean panjang, ikon mangkuk kosong

### AL-026 Gagal monsun
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era; menguat di krisis iklim
- Pemicu: Pola hujan musiman bergeser/gagal + pertanian bergantung hujan
- Pilihan: 1) Irigasi darurat — efek: panen selamat, air/energi terpakai; durasi: sedang · 2) Beralih tanaman tahan kering — efek: panen turun kini, ketahanan naik; durasi: panjang · 3) Impor besar — efek: utang naik; durasi: singkat
- Lanjutan: AL-024, AL-035
- NPC: Ketergantungan hujan menentukan
- Visual: Awan tak turun, sungai surut

### AL-027 Banjir sungai raksasa
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Hujan ekstrem di cekungan besar + dataran padat
- Pilihan: 1) Evakuasi besar dan relokasi — efek: korban turun, migrasi naik; durasi: sedang · 2) Tanggul cepat — efek: mahal, aman bertahun; durasi: panjang · 3) Minta bantuan asing — efek: cepat, pengaruh asing naik; durasi: sedang
- Lanjutan: AL-038, AL-014
- NPC: Negara kaya tanggul
- Visual: banjir_naik_muka_laut: sungai melebar menelan dataran

### AL-028 Kabut asap kota besar
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era; industri dan krisis energi
- Pemicu: Polusi udara menumpuk + listrik batu bara tinggi
- Pilihan: 1) Batasi kendaraan dan pabrik — efek: udara membaik, output turun; durasi: sedang · 2) Penyaring udara massal — efek: penyakit turun, mahal; durasi: panjang · 3) Abaikan — efek: penyakit pernapasan naik, kesehatan turun; durasi: panjang
- Lanjutan: AL-029
- NPC: Rezim fokus pertumbuhan mengabaikan
- Visual: Langit kelabu, kota samar

### AL-029 Keruntuhan sistem kesehatan
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Beban kasus tinggi lama + anggaran dan tenaga medis rendah
- Pilihan: 1) Suntik dana darurat — efek: kapasitas pulih, utang naik; durasi: sedang · 2) Kerja sama swasta — efek: cepat, kesenjangan akses naik; durasi: sedang · 3) Impor tenaga medis — efek: cepat, pengaruh asing naik; durasi: singkat
- Lanjutan: ALF-18, AL-016
- NPC: Menimbang utang vs akses
- Visual: Rumah sakit kosong obat, lampu padam

### AL-030 Gelombang kuman kebal obat
- Jenis: tetap · Cakupan: negara · Era/syarat: era 2000-an ke atas
- Pemicu: Penggunaan antibiotik berlebih + kesehatan lemah
- Pilihan: 1) Atur resep antibiotik — efek: penyebaran melambat, akses obat turun; durasi: panjang · 2) Riset obat baru — efek: hasil lama, biaya tinggi; durasi: panjang · 3) Karantina rumah sakit — efek: singkat, beban naik; durasi: singkat
- Lanjutan: AL-070, ALF-15
- NPC: Negara riset kuat memilih riset
- Visual: Kuman hijau di kaca preparat

### AL-031 Penolakan vaksin dan wabah campak
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era; media kuat
- Pemicu: Kepercayaan publik rendah + cakupan imunisasi turun
- Pilihan: 1) Wajibkan imunisasi — efek: wabah turun, kebebasan turun; durasi: sedang · 2) Edukasi dan insentif — efek: lambat, hemat gesekan; durasi: panjang · 3) Biarkan — efek: wabah berulang; durasi: memudar
- Lanjutan: ALF-14
- NPC: Liberal memilih edukasi; otoriter wajib
- Visual: Ikon jarum dan peta wabah

### AL-032 Perikanan nasional runtuh
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Penangkapan berlebih + laut panas/tercemar
- Pilihan: 1) Moratorium tangkap — efek: nelayan menganggur, stok pulih; durasi: sedang · 2) Subsidi alih profesi — efek: hemat, utang naik; durasi: panjang · 3) Perluas armada ke laut asing — efek: sengketa naik; durasi: singkat
- Lanjutan: AL-067, AL-056
- NPC: Menimbang pangan vs hubungan
- Visual: Jaring kosong, ikon ikan merah

### AL-033 Gelombang panas nasional dan listrik padam
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Suhu ekstrem + permintaan pendingin melebihi pasokan
- Pilihan: 1) Jatah listrik bergilir — efek: industri turun, kematian turun; durasi: singkat · 2) Impor energi darurat — efek: utang naik; durasi: singkat · 3) Bangun pembangkit baru — efek: lama, emisi tergantung jenis; durasi: panjang
- Lanjutan: AL-010, AL-035
- NPC: Menimbang industri vs rumah tangga
- Visual: Peta nasional bergantian padam lampu

### AL-034 Asap kebakaran hutan nasional
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Kebakaran luas + angin membawa asap ke kota
- Pilihan: 1) Padam terkoordinasi — efek: mahal, hubungan baik; durasi: sedang · 2) Fokus domestik — efek: murah, tetangga marah; durasi: singkat · 3) Larang pembukaan lahan — efek: industri turun, hutan lestari; durasi: panjang
- Lanjutan: AL-049
- NPC: Menimbang ekonomi vs hubungan
- Visual: kebakaran_hutan: asap menyeberang perbatasan

### AL-035 Waduk surut dan PLTA lumpuh
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Kekeringan panjang + ketergantungan PLTA
- Pilihan: 1) Alihkan ke pembangkit fosil — efek: emisi naik; durasi: sedang · 2) Hemat energi paksa — efek: industri turun; durasi: singkat · 3) Surya/angin darurat — efek: mahal, bersih; durasi: panjang
- Lanjutan: AL-033
- NPC: Menimbang emisi vs biaya
- Visual: Waduk menghitam di tepinya

### AL-036 Provinsi radiasi pasca-nuklir
- Jenis: tetap · Cakupan: negara · Era/syarat: era nuklir/perang
- Pemicu: Ledakan atau kebocoran besar membuat provinsi terpapar radiasi (D-137)
- Pilihan: 1) Zona terlarang — efek: korban turun, wilayah huni hilang; durasi: permanen · 2) Dekontaminasi besar — efek: radiasi turun lambat, biaya besar; durasi: panjang · 3) Riset dekontaminasi bersama — efek: peluruhan dipercepat, hubungan membaik; durasi: panjang
- Lanjutan: ALF-19, AL-066
- NPC: Menimbang uang vs wilayah
- Visual: aftermath/kota_hangus: puing dan lingkaran penanda radiasi

### AL-037 Pengungsi iklim dalam negeri
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Provinsi tak layak huni akibat banjir/kering/panas
- Pilihan: 1) Program pindah terencana — efek: mahal, adil; durasi: panjang · 2) Biarkan pindah sendiri — efek: kota tujuan sesak; durasi: sedang · 3) Tahan di tempat — efek: gesekan dan korban naik; durasi: singkat
- Lanjutan: AL-051
- NPC: Menimbang biaya vs Stabilitas
- Visual: Garis orang bergerak ke pusat kota

### AL-038 Rekonstruksi pasca bencana
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Stok kerusakan besar lintas provinsi (D-137)
- Pilihan: 1) Bangun cepat dengan utang — efek: pulih cepat, utang naik; durasi: sedang · 2) Bangun bertahap — efek: hemat, lama; durasi: panjang · 3) Minta bantuan asing — efek: cepat dan murah, ketergantungan naik; durasi: sedang
- Lanjutan: ALF-20
- NPC: Menimbang utang vs ketergantungan
- Visual: aftermath: puing berganti kerangka bangunan baru

### AL-039 Restorasi ekosistem nasional
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Hutan/lahan basah rusak + anggaran lingkungan tersedia
- Pilihan: 1) Tanam ulang masif — efek: serapan CO₂ naik, mahal; durasi: panjang · 2) Lindungi dan pulih alami — efek: hemat, lambat; durasi: panjang · 3) Restorasi berbasis komunitas — efek: pekerjaan naik, hasil bervariasi; durasi: sedang
- Lanjutan: –
- NPC: Menimbang uang vs tenaga
- Visual: Tunas tumbuh di lahan hangus, hijau kembali

### AL-040 Badai matahari melumpuhkan jaringan listrik
- Jenis: tetap · Cakupan: negara · Era/syarat: era listrik padat
- Pemicu: Hantaman badai surya + jaringan listrik rentan
- Pilihan: 1) Matikan jaringan pelindung — efek: pulih cepat, output turun singkat; durasi: singkat · 2) Pasokan cadangan darurat — efek: mahal; durasi: sedang · 3) Perkuat jaringan — efek: risiko turun, biaya; durasi: permanen
- Lanjutan: AL-063
- NPC: Menimbang biaya vs risiko
- Visual: Lampu kota padam bergelombang

### AL-041 Pencemaran tanah dan makanan
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Limbah industri, pestisida, logam berat menumpuk
- Pilihan: 1) Larang dan tuntut — efek: ekonomi lokal turun, aman; durasi: panjang · 2) Pantau dan beri label — efek: hemat, risiko tetap; durasi: sedang · 3) Bersihkan lahan — efek: mahal, panen pulih; durasi: panjang
- Lanjutan: AL-011
- NPC: Menimbang ekonomi vs kesehatan
- Visual: Titik kuning di lahan

### AL-042 Hilangnya penyerbuk
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Pestisida + perubahan iklim menurunkan serangga
- Pilihan: 1) Larang pestisida — efek: panen turun dulu, pulih; durasi: panjang · 2) Penyerbuk buatan — efek: mahal, panen terjaga; durasi: sedang · 3) Abaikan — efek: panen turun; durasi: permanen
- Lanjutan: AL-024
- NPC: Menimbang panen kini vs masa depan
- Visual: Bunga tanpa lebah

### AL-043 Wabah penyakit ternak (zoonosis)
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Kepadatan ternak + kontak hewan-manusia
- Pilihan: 1) Musnahkan massal — efek: pangan turun, risiko manusia turun; durasi: sedang · 2) Vaksinasi ternak — efek: hemat, lambat; durasi: sedang · 3) Pantau saja — efek: risiko melompat ke manusia; durasi: memudar
- Lanjutan: ALF-14
- NPC: Menimbang pangan vs risiko
- Visual: Kandang kosong, ikon virus

### AL-044 Krisis sampah dan mikroplastik
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era
- Pemicu: Konsumsi tinggi + pengelolaan sampah lemah
- Pilihan: 1) Daur ulang industri — efek: biaya naik, polusi turun; durasi: panjang · 2) Ekspor sampah — efek: hubungan rusak; durasi: singkat · 3) Larang plastik sekali pakai — efek: industri turun; durasi: sedang
- Lanjutan: AL-032
- NPC: Menimbang industri vs lingkungan
- Visual: Pantai penuh sampah

### AL-045 Beban penyakit kronis
- Jenis: tetap · Cakupan: negara · Era/syarat: semua era; kemakmuran dan penuaan
- Pemicu: Gaya hidup, penuaan, polusi menaikkan beban kasus
- Pilihan: 1) Pencegahan nasional — efek: mahal kini, hemat nanti; durasi: panjang · 2) Perluas rumah sakit — efek: kapasitas naik, utang naik; durasi: sedang · 3) Bebankan ke warga — efek: kepuasan turun; durasi: sedang
- Lanjutan: AL-029
- NPC: Menimbang utang vs kepuasan
- Visual: Garis grafik beban naik

### AL-046 Air tanah habis
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Penyedotan melebihi pengisian lama
- Pilihan: 1) Alihkan pertanian ke hemat air — efek: panen turun, air pulih; durasi: panjang · 2) Desalinasi — efek: mahal, energi naik; durasi: panjang · 3) Impor air lewat perjanjian — efek: ketergantungan; durasi: sedang
- Lanjutan: AL-025, AL-050
- NPC: Menimbang pangan vs energi
- Visual: Sumur kering, ikon tetes

### AL-047 Negara pulau terancam tenggelam
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Muka laut naik + elevasi rendah
- Pilihan: 1) Bangun tanggul/pulau buatan — efek: sangat mahal; durasi: permanen · 2) Migrasi terencana — efek: wilayah hilang, hubungan baik dengan penerima; durasi: permanen · 3) Tuntut kompensasi global — efek: tekanan diplomasi, hasil bervariasi; durasi: sedang
- Lanjutan: AL-037
- NPC: Menimbang uang vs kedaulatan
- Visual: Pulau menyusut jadi garis

### AL-048 Gletser menyusut, hulu sungai kering
- Jenis: tetap · Cakupan: negara · Era/syarat: era krisis iklim ke atas
- Pemicu: Suhu tinggi + sungai bergantung es/salju
- Pilihan: 1) Bendung hulu — efek: air terjaga, hilir kesal; durasi: panjang · 2) Kerja sama air hilir — efek: hubungan baik, kendali berkurang; durasi: panjang · 3) Hemat air nasional — efek: tenaga industri turun; durasi: panjang
- Lanjutan: AL-050
- NPC: Menimbang kendali vs hubungan
- Visual: Gletser menyempit di puncak

### AL-049 Asap lintas batas
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Kebakaran besar di satu negara + tetangga terpapar
- Pilihan: 1) Pakta kabut asap — efek: hubungan baik, kewajiban; durasi: panjang · 2) Sanksi diplomatik — efek: tegang; durasi: sedang · 3) Bantuan pemadam — efek: hubungan naik; durasi: singkat
- Lanjutan: –
- NPC: Menimbang hubungan vs kedaulatan
- Visual: kebakaran_hutan: asap melintasi perbatasan

### AL-050 Sengketa air sungai lintas batas
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Hulu membendung + hilir kekurangan
- Pilihan: 1) Perjanjian bagi air — efek: stabil, kompromi; durasi: panjang · 2) Ancaman/tekanan militer — efek: risiko konflik naik; durasi: sedang · 3) Bendungan sendiri — efek: pasokan naik, hubungan rusak; durasi: panjang
- Lanjutan: AL-046
- NPC: Menimbang kekuatan vs hubungan
- Visual: Sungai dibelah garis perbatasan

### AL-051 Gelombang pengungsi iklim
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Negara tetangga tak layak huni + jarak dekat (D-127)
- Pilihan: 1) Terima terkendali — efek: tenaga kerja naik, tekanan tinggi; durasi: sedang · 2) Tutup perbatasan — efek: hubungan rusak, tekanan turun; durasi: singkat · 3) Dukung di tempat asal — efek: mahal, dorongan turun; durasi: panjang
- Lanjutan: AL-015
- NPC: Menimbang tenaga kerja vs Stabilitas
- Visual: Panah migrasi melintasi perbatasan

### AL-052 Epidemi regional
- Jenis: tetap · Cakupan: regional · Era/syarat: semua era
- Pemicu: Penyakit menyebar lewat jaringan dagang dan perbatasan padat
- Pilihan: 1) Tutup perbatasan — efek: penyebaran turun, dagang turun; durasi: sedang · 2) Respons bersama regional — efek: hasil baik, biaya dibagi; durasi: sedang · 3) Respons sendiri — efek: hemat, risiko; durasi: singkat
- Lanjutan: ALF-14
- NPC: Menimbang dagang vs kesehatan
- Visual: pandemi: bintik penyakit menyebar di peta regional

### AL-053 Tsunami lintas samudra
- Jenis: tetap · Cakupan: regional · Era/syarat: semua era
- Pemicu: Gempa/letusan bawah laut besar; banyak pesisir terdampak (D-77)
- Pilihan: 1) Peringatan dini regional — efek: korban turun, biaya dibagi; durasi: permanen · 2) Bantuan multinasional — efek: cepat, pengaruh asing; durasi: sedang · 3) Sendiri-sendiri — efek: kacau; durasi: sedang
- Lanjutan: AL-002
- NPC: Menimbang kerja sama vs kedaulatan
- Visual: gempa_tsunami: gelombang melintasi laut

### AL-054 Mega-kekeringan regional
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Pola atmosfer bergeser + banyak negara kering
- Pilihan: 1) Bagi air regional — efek: stabil, kompromi; durasi: panjang · 2) Berebut air — efek: konflik naik; durasi: sedang · 3) Impor pangan bersama — efek: utang; durasi: singkat
- Lanjutan: AL-050
- NPC: Menimbang konflik vs kompromi
- Visual: Peta menguning di satu wilayah

### AL-055 Kebakaran hutan raksasa lintas negara
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Hutan sangat kering + panas luas
- Pilihan: 1) Pasukan pemadam gabungan — efek: mahal, hubungan naik; durasi: sedang · 2) Sekat api bersama — efek: panjang, hemat nanti; durasi: panjang · 3) Biarkan — efek: emisi CO₂ naik; durasi: panjang
- Lanjutan: AL-049
- NPC: Menimbang uang vs emisi
- Visual: kebakaran_hutan: garis api melintasi banyak provinsi

### AL-056 Pemutihan karang dan perikanan regional
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Laut panas + terumbu karang rusak
- Pilihan: 1) Cagar laut bersama — efek: tangkapan turun, ekosistem pulih; durasi: panjang · 2) Subsidi nelayan — efek: hemat, ekologi turun; durasi: sedang · 3) Batasi wisata bahari — efek: pendapatan turun; durasi: sedang
- Lanjutan: AL-067
- NPC: Menimbang uang vs ekologi
- Visual: Karang pucat berganti putih

### AL-057 Badai tropis lintas negara
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Suhu laut tinggi + jalur melintasi beberapa negara
- Pilihan: 1) Evakuasi terkoordinasi — efek: korban turun; durasi: singkat · 2) Bantuan pascabadai — efek: hubungan naik, biaya; durasi: sedang · 3) Infrastruktur tahan badai bersama — efek: mahal; durasi: panjang
- Lanjutan: AL-007
- NPC: Menimbang kerja sama vs hemat
- Visual: Spiral awan melintasi peta

### AL-058 Abu vulkanik menutup lalu lintas udara
- Jenis: tetap · Cakupan: regional · Era/syarat: semua era; penerbangan padat
- Pemicu: Letusan besar + abu terbawa angin
- Pilihan: 1) Tutup wilayah udara — efek: dagang turun, aman; durasi: singkat · 2) Rute alternatif — efek: mahal; durasi: singkat · 3) Kompensasi maskapai — efek: utang naik; durasi: singkat
- Lanjutan: AL-003
- NPC: Menimbang dagang vs keselamatan
- Visual: letusan_merapi: awan abu menyebar sampai peta regional

### AL-059 Pakta restorasi regional
- Jenis: tetap · Cakupan: regional · Era/syarat: era krisis iklim ke atas
- Pemicu: Krisis lingkungan membuat negara sadar kepentingan bersama (D-84)
- Pilihan: 1) Gabung penuh — efek: kewajiban naik, ekologi pulih; durasi: panjang · 2) Gabung sebagian — efek: kompromi; durasi: sedang · 3) Tak ikut — efek: penumpang gratis, reputasi turun; durasi: sedang
- Lanjutan: AL-039
- NPC: Menimbang beban vs reputasi
- Visual: Garis hijau menyambung beberapa negara

### AL-060 Vaksin regional tak efektif
- Jenis: tetap · Cakupan: regional · Era/syarat: era pandemi
- Pemicu: Vaksin bersama gagal menghadapi varian
- Pilihan: 1) Danai riset ulang — efek: mahal, solusi nanti; durasi: sedang · 2) Karantina ketat — efek: dagang turun; durasi: singkat · 3) Bantu negara miskin dulu — efek: hubungan naik; durasi: sedang
- Lanjutan: ALF-14
- NPC: Menimbang dana vs hubungan
- Visual: Jarum patah di peta

### AL-061 Supervolcano
- Jenis: tetap · Cakupan: global · Era/syarat: semua era; sangat langka acak (D-77)
- Pemicu: Acak sangat langka; tak bisa dicegah. Abu dan sulfur menahan sinar matahari
- Pilihan: 1) Lepas cadangan pangan — efek: tenang kini, cadangan menipis; durasi: sedang · 2) Rasionalisasi pangan — efek: kepuasan turun, bertahan; durasi: sedang · 3) Penampungan dan migrasi ke khatulistiwa — efek: mahal, aman; durasi: panjang
- Lanjutan: AL-068, AL-066
- NPC: Menimbang cadangan vs ketertiban
- Visual: letusan_merapi: kaldera raksasa, langit menggelap

### AL-062 Asteroid
- Jenis: tetap · Cakupan: global · Era/syarat: semua era; sangat langka acak (D-77)
- Pemicu: Acak sangat langka; dampak menurut ukuran/lokasi; terdeteksi dini bila riset pengawasan ada
- Pilihan: 1) Belokkan lewat riset/peluncuran — efek: mahal, aman; durasi: panjang · 2) Evakuasi zona dampak — efek: korban turun; durasi: singkat · 3) Perkuat bungker dan cadangan — efek: hemat, kerusakan terjadi; durasi: panjang
- Lanjutan: AL-061, AL-066
- NPC: Menimbang uang vs risiko
- Visual: Titik cahaya tumbuh di langit, kawah di peta

### AL-063 Badai matahari global
- Jenis: tetap · Cakupan: global · Era/syarat: era listrik padat; sangat langka acak (D-77)
- Pemicu: Acak langka; jaringan listrik dan satelit rentan
- Pilihan: 1) Matikan jaringan pelindung — efek: pulih cepat; durasi: singkat · 2) Cadangan komunikasi — efek: mahal; durasi: sedang · 3) Perkuat transformator dan satelit — efek: lama; durasi: permanen
- Lanjutan: AL-040, ALF-23
- NPC: Menimbang biaya vs risiko
- Visual: Aurora merah, satelit berkedip padam

### AL-064 Pandemi global
- Jenis: tetap · Cakupan: global · Era/syarat: semua era
- Pemicu: Penyakit baru lolos kontrol + jaringan dagang padat
- Pilihan: 1) Lockdown ketat — efek: kematian turun, ekonomi turun; durasi: sedang · 2) Lindungi kelompok rentan — efek: seimbang, sebagian kematian naik; durasi: sedang · 3) Biarkan menyebar — efek: ekonomi terjaga, kematian naik, kepuasan turun; durasi: singkat
- Lanjutan: ALF-14, AL-029
- NPC: Menimbang ekonomi vs kematian
- Visual: pandemi: titik infeksi menyebar dari hub dagang

### AL-065 Lapisan es runtuh
- Jenis: tetap · Cakupan: global · Era/syarat: era krisis iklim ke atas
- Pemicu: CO₂/suhu global melewati titik kritis (3.15)
- Pilihan: 1) Adaptasi pesisir masif — efek: mahal, bertahap; durasi: panjang · 2) Geoengineering — efek: suhu turun, efek samping; durasi: panjang · 3) Pindah ke pedalaman — efek: migrasi besar; durasi: permanen
- Lanjutan: AL-018, AL-047
- NPC: Menimbang risiko vs biaya
- Visual: banjir_naik_muka_laut: garis pantai melompat ke dalam

### AL-066 Musim dingin nuklir
- Jenis: tetap · Cakupan: global · Era/syarat: era nuklir; setelah perang nuklir besar
- Pemicu: Banyak ledakan nuklir + asap di atmosfer masuk sistem iklim (3.5)
- Pilihan: 1) Rasionalisasi pangan — efek: bertahan, kepuasan turun; durasi: sedang · 2) Rumah kaca dan pangan sintetis — efek: mahal, aman; durasi: panjang · 3) Migrasi ke khatulistiwa — efek: gesekan naik; durasi: sedang
- Lanjutan: AL-068, AL-025
- NPC: Menimbang cadangan vs ketertiban
- Visual: Langit kelabu, salju di wilayah tropis

### AL-067 Runtuhnya laut dan perikanan global
- Jenis: tetap · Cakupan: global · Era/syarat: era krisis iklim ke atas
- Pemicu: Laut asam/panas + penangkapan berlebih
- Pilihan: 1) Moratorium global — efek: pangan laut turun, pulih; durasi: panjang · 2) Budi daya laut — efek: mahal, aman; durasi: panjang · 3) Subsidi tetap — efek: utang, laut makin rusak; durasi: sedang
- Lanjutan: AL-032
- NPC: Menimbang pangan vs ekologi
- Visual: Laut berubah dari biru ke abu

### AL-068 Gagal panen global
- Jenis: tetap · Cakupan: global · Era/syarat: semua era; menguat bila iklim buruk
- Pemicu: Suhu/kering/hama serentak di beberapa sentra
- Pilihan: 1) Larang ekspor — efek: domestik aman, hubungan rusak; durasi: singkat · 2) Cadangan global bersama — efek: hubungan naik, penumpang gratis; durasi: sedang · 3) Beli di pasar — efek: harga melonjak; durasi: singkat
- Lanjutan: AL-025, AL-051
- NPC: Menimbang domestik vs hubungan
- Visual: kekeringan_gagal_panen: peta dunia menguning

### AL-069 Pandemi buatan
- Jenis: tetap · Cakupan: global · Era/syarat: era bioteknologi
- Pemicu: Bioteknologi murah + pengawasan lemah (3.15)
- Pilihan: 1) Pengawasan lab ketat — efek: risiko turun, riset lambat; durasi: panjang · 2) Riset penangkal — efek: hasil lama, bisa disalahgunakan; durasi: panjang · 3) Tutup perbatasan — efek: singkat; durasi: singkat
- Lanjutan: AL-064
- NPC: Menimbang riset vs keamanan
- Visual: Tabung lab retak, titik infeksi menyebar

### AL-070 Resistansi antibiotik global
- Jenis: tetap · Cakupan: global · Era/syarat: era 2050 ke atas
- Pemicu: Kuman kebal tersebar lewat jaringan
- Pilihan: 1) Atur global — efek: akses turun; durasi: panjang · 2) Dana riset obat baru — efek: mahal; durasi: panjang · 3) Terapi alternatif — efek: riset; durasi: panjang
- Lanjutan: ALF-15
- NPC: Menimbang akses vs risiko
- Visual: Piringan petri dipenuhi koloni kuman

### AL-071 Titik kritis hutan hujan atau arus laut
- Jenis: tetap · Cakupan: global · Era/syarat: era krisis iklim ke atas
- Pemicu: Tekanan iklim + deforestasi melewati ambang
- Pilihan: 1) Moratorium deforestasi — efek: pendapatan turun; durasi: panjang · 2) Geoengineering — efek: efek samping; durasi: panjang · 3) Adaptasi — efek: hemat, kerusakan terjadi; durasi: permanen
- Lanjutan: AL-065
- NPC: Menimbang ekonomi vs lingkungan
- Visual: Hutan menguning, pola arus berbelok

### AL-072 Geoengineering berbalik
- Jenis: tetap · Cakupan: global · Era/syarat: era krisis iklim ke atas
- Pemicu: Proyek pendinginan atmosfer berhasil sebagian lalu berbalik
- Pilihan: 1) Hentikan dan terima suhu naik — efek: risiko; durasi: sedang · 2) Lanjutkan dengan risiko — efek: pendinginan, efek samping hujan; durasi: panjang · 3) Gabung pakta pengawasan — efek: hubungan baik; durasi: panjang
- Lanjutan: AL-065
- NPC: Menimbang risiko vs manfaat
- Visual: Cerobong penyebar aerosol di langit

### AL-073 Dekompresi habitat luar bumi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era antariksa
- Pemicu: Koloni berkubah/modul + kerusakan struktural
- Pilihan: 1) Segel modul dan relokasi — efek: korban turun, hunian turun; durasi: sedang · 2) Perbaiki cepat — efek: mahal; durasi: singkat · 3) Evakuasi ke Bumi — efek: koloni runtuh; durasi: permanen
- Lanjutan: ALF-22
- NPC: Menimbang koloni vs biaya
- Visual: Kubah retak, udara putih keluar

### AL-074 Badai radiasi di koloni
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era antariksa
- Pemicu: Flare surya + perisai koloni lemah
- Pilihan: 1) Berlindung bawah tanah — efek: produksi turun, aman; durasi: singkat · 2) Perkuat perisai — efek: mahal, risiko turun; durasi: permanen · 3) Lanjut bekerja — efek: kesehatan turun; durasi: memudar
- Lanjutan: AL-063
- NPC: Menimbang produksi vs keselamatan
- Visual: Aurora oranye melengkung, ikon radiasi

### AL-075 Daur ulang habitat gagal
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era antariksa
- Pemicu: Siklus air/udara koloni rusak
- Pilihan: 1) Jatah ketat — efek: kepuasan turun; durasi: singkat · 2) Pasok darurat dari Bumi — efek: mahal, ketergantungan; durasi: sedang · 3) Perbaiki siklus — efek: lama, hemat; durasi: panjang
- Lanjutan: AL-076
- NPC: Menimbang pasokan vs hemat
- Visual: Pipa berkarat, tetes air

### AL-076 Epidemi di habitat tertutup
- Jenis: tetap · Cakupan: provinsi · Era/syarat: era antariksa
- Pemicu: Kepadatan tinggi + udara bersama + layanan kesehatan kecil
- Pilihan: 1) Karantina modul — efek: penyebaran turun, produksi turun; durasi: singkat · 2) Obat dari Bumi — efek: mahal, tergantung; durasi: sedang · 3) Pisah koloni — efek: kapasitas hilang; durasi: sedang
- Lanjutan: ALF-14
- NPC: Menimbang produksi vs kesehatan
- Visual: Modul terpisah, titik hijau menyebar

### AL-077 Puing orbit berantai
- Jenis: tetap · Cakupan: global · Era/syarat: era antariksa
- Pemicu: Tabrakan satelit + puing menumpuk
- Pilihan: 1) Pembersih orbit — efek: mahal; durasi: panjang · 2) Hentikan peluncuran — efek: kerugian; durasi: sedang · 3) Perisai satelit — efek: hemat; durasi: panjang
- Lanjutan: AL-063
- NPC: Menimbang kemajuan vs risiko
- Visual: Awan titik mengorbit

### AL-078 Beban penyakit megakota
- Jenis: tetap · Cakupan: negara · Era/syarat: era masa depan procedural
- Pemicu: Kepadatan megakota + polusi + layanan tertinggal
- Pilihan: 1) Dekonsentrasi kota — efek: mahal, panjang; durasi: panjang · 2) Layanan kesehatan tersebar — efek: hemat, bertahap; durasi: sedang · 3) Abaikan — efek: kesehatan turun; durasi: memudar
- Lanjutan: AL-029
- NPC: Menimbang biaya vs kesehatan
- Visual: Gedung menjulang, kabut hijau

## B. Keluarga event procedural

### ALF-01 Keluarga Gempa
- Cakupan: provinsi, regional (guncangan susulan) · Slot: lokasi patahan, kekuatan (kualitatif), kedalaman, kerapuhan bangunan, kepadatan
- Generasi: Acak langka dari data zona seismik (D-77) per seed; keparahan = kekuatan x kerapuhan x kepadatan; susulan bila stok kerusakan tinggi
- Pilihan tipikal: bangun cepat / bertahap / bantuan asing; relokasi / perkuat bangunan (selalu ada lawan, D-65)
- Contoh: (1) Gempa dangkal di kota pelabuhan tua — rumah runtuh, pelabuhan lumpuh · (2) Gempa dalam di dataran padat — luas tapi ringan, retak jaringan listrik · (3) Rentetan susulan di kamp pengungsi — risiko epidemi · (4) Gempa di zona tambang — longsor tambang, pencemaran
- Visual: gempa_tsunami (animasi pop-up SVG disesuaikan slot)

### ALF-02 Keluarga Tsunami
- Cakupan: provinsi, regional · Slot: sumber (gempa/letusan/longsor laut), tinggi gelombang, jarak, peringatan dini, tanggul
- Generasi: Dari ALF-01/ALF-03 bila sumber di laut; efek pesisir menurut kepadatan dan tanggul (D-130)
- Pilihan tipikal: evakuasi permanen / tanggul / pulih apa adanya (selalu ada lawan, D-65)
- Contoh: (1) Gelombang menyapu delta padi — salinisasi · (2) Gelombang menghantam pelabuhan kontainer — dagang tersendat · (3) Gelombang kecil karena tanggul — kerusakan ringan · (4) Tsunami lintas samudra — beberapa negara
- Visual: gempa_tsunami (animasi pop-up SVG disesuaikan slot)

### ALF-03 Keluarga Letusan gunung berapi
- Cakupan: provinsi, regional, global (sangat langka) · Slot: jenis gunung, skala letusan, arah angin, kepadatan lereng
- Generasi: Acak langka per gunung; skala kecil sering, raksasa (supervolcano) murni acak sangat langka (D-77); abu menyebar sesuai arah angin
- Pilihan tipikal: evakuasi luas / terbatas / kelola abu (selalu ada lawan, D-65)
- Contoh: (1) Letusan sedang di lereng padat — evakuasi, panen terkubur lalu subur · (2) Letusan abu menutup penerbangan regional · (3) Letusan di pulau terpencil — tsunami lokal · (4) Letusan raksasa — musim dingin vulkanik global
- Visual: letusan_merapi (animasi pop-up SVG disesuaikan slot)

### ALF-04 Keluarga Badai dan topan
- Cakupan: provinsi, regional · Slot: jalur, kekuatan, suhu laut, ketahanan bangunan
- Generasi: Peluang naik dengan suhu laut (D-49) ke provinsi pesisir; kekuatan menurut energi laut
- Pilihan tipikal: evakuasi dini / perkuat / pasrah (selalu ada lawan, D-65)
- Contoh: (1) Topan di jalur pelabuhan — dagang tersendat · (2) Badai berurutan musim ini — kapasitas pemulihan habis · (3) Badai pasang di delta — banjir rob · (4) Badai di lepas pantai — perikanan rusak
- Visual: banjir_naik_muka_laut (animasi pop-up SVG disesuaikan slot)

### ALF-05 Keluarga Banjir dan muka laut
- Cakupan: provinsi, negara · Slot: sumber (hujan/sungai/laut), kedalaman, tanggul, tutupan lahan
- Generasi: Dari curah hujan ekstrem + tutupan lahan hilang + muka laut naik (D-49)
- Pilihan tipikal: tanggul / zonasi mundur / kompensasi (selalu ada lawan, D-65)
- Contoh: (1) Banjir kilat di lembah gundul · (2) Banjir sungai musiman di sawah · (3) Rob di kota pesisir yang menurun · (4) Dataran delta hilang permanen
- Visual: banjir_naik_muka_laut (animasi pop-up SVG disesuaikan slot)

### ALF-06 Keluarga Kekeringan
- Cakupan: provinsi, negara, regional · Slot: luas, durasi, ketergantungan hujan, cadangan air
- Generasi: Dari curah hujan turun + air tanah menipis + suhu naik
- Pilihan tipikal: jatah air / impor / sumur dalam / ganti tanaman (selalu ada lawan, D-65)
- Contoh: (1) Kekeringan di provinsi lumbung · (2) Waduk surut — listrik dan pangan terpukul · (3) Mega-kekeringan regional · (4) Sungai hulu menyusut — sengketa hilir
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-07 Keluarga Gelombang panas
- Cakupan: provinsi, negara · Slot: suhu puncak, durasi, kepadatan kota, daya pendingin
- Generasi: Dari suhu global (D-49) + kota padat + listrik terbatas
- Pilihan tipikal: pusat pendingin / batasi jam kerja / penghijauan (selalu ada lawan, D-65)
- Contoh: (1) Panas kota di dataran padat · (2) Panas panjang saat PLTA surut · (3) Panas di kamp pengungsi · (4) Panas di habitat luar bumi (sistem pendingin)
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-08 Keluarga Kebakaran hutan dan lahan
- Cakupan: provinsi, negara, regional · Slot: tipe vegetasi, kekeringan, angin, pemicu
- Generasi: Dari kekeringan + panas + hutan lebat + pemicu manusia
- Pilihan tipikal: pemadam / sekat api / lindungi permukiman (selalu ada lawan, D-65)
- Contoh: (1) Kebakaran gambut — asap lintas batas · (2) Kebakaran hutan di tepi kota · (3) Api di lahan tebu — emisi, panen hilang · (4) Kebakaran besar lintas negara
- Visual: kebakaran_hutan (animasi pop-up SVG disesuaikan slot)

### ALF-09 Keluarga Gagal panen dan kelaparan
- Cakupan: negara, regional, global · Slot: tanaman terdampak, penyebab (cuaca/hama/pencemaran), stok pangan
- Generasi: Dari modifier panen iklim + hama + perang + harga; ambang stok pangan terhadap kebutuhan
- Pilihan tipikal: impor / jatah / cadangan / bantuan asing (selalu ada lawan, D-65)
- Contoh: (1) Gagal panen padi nasional · (2) Gagal panen gandum di beberapa sentra sekaligus · (3) Kelaparan di provinsi terblokade · (4) Gagal panen karena hilangnya penyerbuk
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-10 Keluarga Krisis air
- Cakupan: provinsi, negara, regional · Slot: sumber (sungai/air tanah/gletser), pengguna, pencemaran
- Generasi: Dari air terpakai melebihi pasokan + iklim; pakta atau sengketa lintas batas
- Pilihan tipikal: desalinasi / hemat / perjanjian / bendung (selalu ada lawan, D-65)
- Contoh: (1) Kota kehabisan air bersih · (2) Sengketa bendungan hulu · (3) Air tanah asin di pesisir · (4) Krisis air di koloni luar bumi
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-11 Keluarga Runtuhnya perikanan dan ekosistem laut
- Cakupan: negara, regional, global · Slot: spesies, tekanan tangkap, suhu/keasaman laut
- Generasi: Dari penangkapan berlebih + laut panas + pencemaran
- Pilihan tipikal: moratorium / budi daya / subsidi (selalu ada lawan, D-65)
- Contoh: (1) Stok ikan utama menghilang · (2) Karang memutih · (3) Zona mati di muara · (4) Ledakan ubur-ubur menutup pelabuhan
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-12 Keluarga Pencemaran dan tumpahan
- Cakupan: provinsi, negara · Slot: zat, sumber, media (udara/air/tanah), pengawasan
- Generasi: Dari industri/tambang/transportasi + pengawasan lemah + kecelakaan acak kecil
- Pilihan tipikal: bersihkan / pantau / tutupi (selalu ada lawan, D-65)
- Contoh: (1) Tumpahan minyak di perairan padat · (2) Limbah tambang di sungai · (3) Kabut asap beracun · (4) Pestisida di sumber air
- Visual: kebakaran_hutan (animasi pop-up SVG disesuaikan slot)

### ALF-13 Keluarga Titik kritis iklim
- Cakupan: regional, global · Slot: komponen (lapisan es/hutan hujan/arus laut/permafrost), ambang, tingkat
- Generasi: Dari stok CO₂/suhu melewati ambang (3.15); dampak ke muka laut/panen/pesisir
- Pilihan tipikal: adaptasi / geoengineering / pindah (selalu ada lawan, D-65)
- Contoh: (1) Lapisan es runtuh · (2) Hutan hujan beralih savana · (3) Arus laut berbelok · (4) Permafrost melepas metana
- Visual: banjir_naik_muka_laut (animasi pop-up SVG disesuaikan slot)

### ALF-14 Keluarga Pandemi procedural
- Cakupan: negara, regional, global · Slot: asal (zoonosis/lab/pasar/kamp), daya tular, keparahan, masa inkubasi, varian
- Generasi: Dari probabilitas kondisi (kepadatan, kontak hewan-manusia, bioteknologi risiko) + jaringan dagang (blok 7); sifat diundi dari seed; hub dagang terinfeksi dulu
- Pilihan tipikal: lockdown / lindungi rentan / biarkan / riset vaksin (selalu ada lawan, D-65)
- Contoh: (1) Daya tular tinggi keparahan rendah — ekonomi dilumpuhkan, kematian sedikit · (2) Daya tular rendah keparahan tinggi — lokal tapi mematikan · (3) Menular lewat udara dari ternak · (4) Varian kebal vaksin muncul · (5) Menular lewat air di megakota
- Visual: pandemi (animasi pop-up SVG disesuaikan slot)

### ALF-15 Keluarga Resistansi antibiotik
- Cakupan: negara, global · Slot: jenis kuman, kelas obat yang kebal, jalur penyebaran
- Generasi: Dari pemakaian antibiotik berlebih (sistem kesehatan lemah) + perjalanan; riset obat baru menurunkan
- Pilihan tipikal: atur resep / riset obat / fag (selalu ada lawan, D-65)
- Contoh: (1) Infeksi rumah sakit kebal obat · (2) TBC resisten menyebar · (3) Pneumonia kebal di megakota · (4) Obat terakhir gagal
- Visual: pandemi (animasi pop-up SVG disesuaikan slot)

### ALF-16 Keluarga Pandemi buatan (bioteknologi)
- Cakupan: negara, global · Slot: pelaku (lab/teror/kecelakaan), patogen, penangkal ada atau tidak
- Generasi: Dari bioteknologi murah + pengawasan lemah + niat aktor; sangat langka
- Pilihan tipikal: pengawasan lab / riset penangkal / tutup perbatasan (selalu ada lawan, D-65)
- Contoh: (1) Kebocoran lab riset · (2) Serangan terarah pada pertanian · (3) Patogen terancang menarget satu populasi · (4) Penangkal terlambat
- Visual: pandemi (animasi pop-up SVG disesuaikan slot)

### ALF-17 Keluarga Epidemi di kamp pengungsi
- Cakupan: provinsi, regional · Slot: penyakit, kepadatan, sanitasi, kapasitas klinik
- Generasi: Dari arus pengungsi (D-127) + sanitasi + kepadatan
- Pilihan tipikal: perluas klinik / relokasi / tutup (selalu ada lawan, D-65)
- Contoh: (1) Kolera di kamp perbatasan · (2) Campak di tenda sesak · (3) Kelaparan dan penyakit di musim dingin · (4) Penyakit kulit di kamp panas
- Visual: pandemi (animasi pop-up SVG disesuaikan slot)

### ALF-18 Keluarga Keruntuhan sistem kesehatan
- Cakupan: provinsi, negara · Slot: penyebab (anggaran/perang/pandemi), layanan yang runtuh
- Generasi: Dari kapasitas layanan jatuh di bawah beban kasus; tenaga medis hilang
- Pilihan tipikal: suntik dana / swasta / impor tenaga (selalu ada lawan, D-65)
- Contoh: (1) Rumah sakit tanpa obat · (2) Dokter beremigrasi · (3) Layanan kampung tutup · (4) Kematian ibu dan anak naik
- Visual: pandemi (animasi pop-up SVG disesuaikan slot)

### ALF-19 Keluarga Penyakit radiasi dan dampak nuklir
- Cakupan: provinsi, negara, regional · Slot: tingkat radiasi, luas, waktu paruh
- Generasi: Dari ledakan/kebocoran memberi stok radiasi per provinsi (D-137); peluruhan alami atau dipercepat riset
- Pilihan tipikal: zona terlarang / dekontaminasi / riset (selalu ada lawan, D-65)
- Contoh: (1) Wilayah huni hilang · (2) Ekspor pangan ditolak mitra · (3) Penyakit kanker naik di provinsi tetangga · (4) Pengungsi radiasi lintas negara
- Visual: aftermath/kota_hangus (animasi pop-up SVG disesuaikan slot)

### ALF-20 Keluarga Pemulihan dan rekonstruksi
- Cakupan: provinsi, negara · Slot: stok kerusakan (perumahan/infrastruktur/produksi/lahan), laju bahan dan pekerja
- Generasi: Dihasilkan otomatis setelah event kerusakan besar (D-137) untuk tiga pilihan; laju dari ekonomi
- Pilihan tipikal: bangun cepat / bertahap / bantuan asing (selalu ada lawan, D-65)
- Contoh: (1) Perumahan dulu · (2) Infrastruktur dulu · (3) Pulihkan lahan pertanian · (4) Rekonstruksi dengan standar tahan bencana
- Visual: aftermath (animasi pop-up SVG disesuaikan slot)

### ALF-21 Keluarga Restorasi ekosistem
- Cakupan: provinsi, negara, regional · Slot: ekosistem, tingkat rusak, anggaran, pemangku kepentingan
- Generasi: Dipicu bila anggaran lingkungan dan kondisi mengizinkan; hutan tumbuh pelan
- Pilihan tipikal: tanam ulang / lindungi alami / komunitas (selalu ada lawan, D-65)
- Contoh: (1) Lahan gambut dibasahi ulang · (2) Mangrove pesisir · (3) Terumbu karang · (4) Pemulihan satwa kunci
- Visual: kebakaran_hutan (animasi pop-up SVG disesuaikan slot)

### ALF-22 Keluarga Bahaya habitat luar bumi
- Cakupan: provinsi (koloni) · Slot: jenis habitat, sistem rusak, kapasitas pasokan
- Generasi: Dari kondisi koloni (perisai, daur ulang, kepadatan) + kejadian acak kecil
- Pilihan tipikal: segel / perbaiki / evakuasi (selalu ada lawan, D-65)
- Contoh: (1) Kebocoran udara · (2) Perisai radiasi gagal · (3) Pasokan air terganggu · (4) Gempa bulan atau badai debu
- Visual: gempa_tsunami (animasi pop-up SVG disesuaikan slot)

### ALF-23 Keluarga Badai surya dan bahaya antariksa
- Cakupan: negara, global, koloni · Slot: kekuatan, jaringan rentan, satelit
- Generasi: Acak langka (D-77); dampak menurut ketergantungan listrik/satelit
- Pilihan tipikal: matikan pelindung / cadangan / perkuat (selalu ada lawan, D-65)
- Contoh: (1) Satelit komunikasi padam · (2) Jaringan listrik trafo · (3) Awak orbit berlindung · (4) Puing orbit meningkat
- Visual: aftermath (animasi pop-up SVG disesuaikan slot)

### ALF-24 Keluarga Penyakit tanaman dan ternak
- Cakupan: provinsi, negara, regional · Slot: spesies, patogen/hama, kepadatan, ketahanan
- Generasi: Dari monokultur + iklim + pengawasan lemah
- Pilihan tipikal: musnahkan / vaksin / tanaman tahan (selalu ada lawan, D-65)
- Contoh: (1) Jamur gandum · (2) Flu unggas · (3) Penyakit kaki dan mulut · (4) Hama kentang
- Visual: kekeringan_gagal_panen (animasi pop-up SVG disesuaikan slot)

### ALF-25 Keluarga Pengungsian akibat lingkungan
- Cakupan: negara, regional · Slot: sumber (banjir/kering/laut naik), skala, tujuan
- Generasi: Dari stok kerusakan + migrasi dorong-tarik (D-127)
- Pilihan tipikal: terima / tutup / dukung asal (selalu ada lawan, D-65)
- Contoh: (1) Pengungsi banjir · (2) Pengungsi kekeringan · (3) Pengungsi pulau tenggelam · (4) Pengungsi pasca nuklir
- Visual: aftermath (animasi pop-up SVG disesuaikan slot)

## C. Pemeriksaan
- Tanpa angka penyetelan; tanpa tanggal/skrip; pilihan selalu trade-off; bencana acak hanya yang disebut D-77.
