# 12b — Katalog Event Ekonomi, Keuangan, Sumber Daya, Energi, Teknologi, dan AI

Tujuan: katalog event konkret (tetap) dan keluarga event procedural untuk domain ekonomi, keuangan, perdagangan, sumber daya, industri, energi, riset/teknologi, dan AI, sebagai bahan data (template naratif + pemicu + paket pilihan) bagi pembangkit event ([12](../design/12-procedural-future.md) 3.2, 3.15).
Status: DISEPAKATI D-138 (kerangka katalog event). Isi tiap entri adalah konten data yang boleh direvisi lewat prototipe; belum ada angka penyetelan.
Terkait: [05](../design/05-economy-resources.md) · [09](../design/09-research-tech.md) · [09a](09a-katalog-teknologi.md) · [09b](09b-katalog-teknologi.md) · [10](../design/10-ai-technology.md) · [11](../design/11-actors-decisions.md) · [12](../design/12-procedural-future.md) · [01-decisions](../design/01-decisions.md) (D-42, D-43, D-65, D-66, D-73, D-74, D-77, D-115, D-118, D-122..D-124, D-126, D-127, D-132..D-134, D-137, D-139)

## Aturan baca (berlaku untuk semua entri)

- **Pemicu = kondisi kualitatif pada stok, kebutuhan, harga, jaringan, atau teknologi yang sudah dimiliki**, bukan tanggal dan bukan skrip (AGENTS.md, D-77). Kolom "Era/syarat" hanya menandai KAPAN kondisi itu mungkin terpenuhi: E1 = realistis awal (teknologi 2000-an sampai paruh pertama abad 21), E2 = realistis lanjut (sampai 2100), E3 = procedural (2100–2300), E4 = 2300+ dan antariksa. Era bukan jadwal.
- **Tanpa angka penyetelan.** Arah efek kualitatif (naik/turun/geser). Besar efek, ambang, dan peluang hidup di `data/*/*.json` (D-111).
- **Pilihan = pop-up 2–3 pilihan (D-73)**, tiap pilihan punya lawan (D-65); hasil = paket modifier dan perubahan stok; tooltip "mengapa" menjelaskan rantai sebab (D-66). Pilihan bergaya kebijakan (pajak robot, UBI, pelatihan ulang, larangan) adalah OPSI dari data hukum ([07](../design/07-politics-law.md)) yang tersedia bila relevan, diterapkan sekali lewat event; tidak ada jawaban skrip atas otomatisasi (D-43).
- **Durasi:** singkat (beberapa tick bulanan), sedang (beberapa tahun), panjang (puluhan tahun), permanen (mengubah stok/hukum), memudar (kuat lalu meluruh).
- **NPC:** negara AI memilih lewat mesin keputusan yang sama (D-45, D-123): tiap pilihan = kandidat yang dinilai lewat perkiraan (forecast) terhadap kebutuhan kelompok pendukung, horison dan sifat pemimpin, Arah Negara. Kolom NPC hanya meringkas kecenderungan tipikal.
- **Visual:** satu ide ilustrasi SVG animasi untuk pop-up (+ animasi peta bila ada), pipeline aset SVG (D-116).
- **D-139:** tawaran/permintaan dari negara AI BUKAN event. Tawaran pakta dagang, undangan kartel, permintaan pinjaman/bantuan, sanksi bersama, ajakan aliansi adalah aksi aktor dari mesin keputusan dan tampil sebagai kartu proposal diplomatik ([11](../design/11-actors-decisions.md)). Katalog ini hanya memuat event yang dipicu kondisi (mis. kartel yang SUDAH ada mulai pecah; perang tarif yang SUDAH berjalan memukul ekspor).
- **ID:** `EK-`/`EKF-` milik dokumen ini. Lanjutan ke katalog lain ditulis sebagai kategori ("event pangan", "event keamanan"), bukan ID.
- **Keluarga procedural:** membangkitkan event konkret dari STATE (stok, harga, teknologi yang dimiliki, geografi provinsi) + SEED; teks dari template naratif kecil; pilihan dari daftar aksi data. Menambah keluarga = menambah data.

## Indeks

**Event tetap (92):** provinsi EK-001..020 · negara EK-021..062 · regional EK-063..072 · global EK-073..086 · antariksa/2300+ EK-087..092 (cakupan negara atau global, ditandai tiap entri).
**Keluarga procedural (24):** EKF-01..EKF-24 (bagian D); rekap pembagian cakupan/era di bagian E.

---

## A. Event tetap — provinsi

### EK-001 Mogok pelabuhan utama
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; provinsi berpelabuhan besar
- Pemicu: kebutuhan upah/pekerjaan Pekerja tak terpenuhi, biaya hidup naik, pelabuhan menopang banyak dagang; makin kuat saat otomatisasi pelabuhan menggantikan pekerja
- Pilihan: 1) Penuhi tuntutan — efek: upah pelabuhan naik, biaya dagang naik sedikit, kepuasan Pekerja naik; durasi: sedang · 2) Kerahkan pengganti/aparat — efek: arus barang pulih cepat, kepuasan Pekerja dan Stabilitas provinsi turun, risiko mogok meluas; durasi: memudar · 3) Percepat otomatisasi pelabuhan — efek: arus pulih setelah jeda, produktivitas naik, pekerja pelabuhan menganggur; durasi: panjang
- Lanjutan: EK-039
- NPC: Elite berkuasa dan aparat kuat condong 2; Pekerja berkuasa 1; negara teknologi tinggi 3
- Visual: derek berhenti, kapal menumpuk di dermaga; peta: ikon pelabuhan berkedip merah, garis dagang menipis

### EK-002 Mogok tambang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; provinsi bertambang, hukum memberi hak mogok
- Pemicu: harga komoditas tinggi tetapi upah tertinggal, atau keselamatan buruk setelah kecelakaan
- Pilihan: 1) Naikkan upah dan standar keselamatan — efek: output pulih, biaya naik, margin ekspor turun; durasi: panjang · 2) Tunggu mereda — efek: output turun, pasokan mineral ke hilir tersendat, kepuasan Pekerja turun; durasi: singkat · 3) Percepat penambangan otonom — efek: output jangka panjang naik, pekerja tambang kehilangan kerja, protes naik; durasi: permanen
- Lanjutan: EK-039, EK-004
- NPC: harga tinggi condong 1; negara pelit modal 2
- Visual: kereta tambang kosong, lampu helm berjajar di gerbang; peta: ikon tambang abu-abu

### EK-003 Pemadaman berantai jaringan listrik provinsi
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; jaringan tua atau bergantung satu pembangkit
- Pemicu: permintaan melampaui pasokan, stok infrastruktur listrik rusak (D-137), cuaca ekstrem merusak transmisi
- Pilihan: 1) Pemulihan darurat besar — efek: kerusakan infrastruktur cepat berkurang, kas turun, kebutuhan bahan konstruksi naik; durasi: singkat · 2) Jatah listrik bergilir — efek: kas hemat, output industri dan kepuasan Kelas menengah turun; durasi: sedang · 3) Investasi jaringan pintar/mikrojaringan — efek: kerugian berlanjut dulu, ketahanan naik; durasi: panjang
- Lanjutan: EK-072
- NPC: kaya 3, miskin 2, Stabilitas rendah 1
- Visual: kota gelap kecuali satu blok; peta: lampu provinsi padam bergantian

### EK-004 Penemuan ladang minyak atau gas baru
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; geologi sedimen, teknologi eksplorasi ada
- Pemicu: harga energi tinggi lama mendorong eksplorasi; cadangan "terbukti" naik (05 bagian 3.1)
- Pilihan: 1) Bor cepat untuk ekspor — efek: penerimaan naik, cadangan menyusut cepat, risiko penyakit komoditas (EK-049); durasi: panjang · 2) Kelola lewat dana kekayaan negara — efek: penerimaan tertahan, tabungan naik, kepuasan sekarang tak naik; durasi: panjang · 3) Tinggalkan demi lingkungan — efek: emisi dan pendapatan tak naik, reputasi iklim naik; durasi: permanen
- Lanjutan: EK-028, EK-049
- NPC: horison pendek dan Elite berkuasa 1; teknokrat sabar 2
- Visual: menara bor menyala di cakrawala; peta: ikon sumber daya baru berkilau

### EK-005 Kota tambang kehabisan cadangan
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; cadangan provinsi menipis
- Pemicu: deplesi + kenaikan harga tak lagi menutup ongkos ekstraksi
- Pilihan: 1) Diversifikasi kawasan — efek: biaya besar, pekerja pindah sektor bertahap, kepuasan lokal pulih pelan; durasi: panjang · 2) Subsidi agar tambang hidup — efek: pekerjaan bertahan, anggaran bocor, produksi tak efisien; durasi: sedang · 3) Biarkan kota menyusut — efek: kas hemat, emigrasi dan kepuasan provinsi anjlok, ketimpangan regional naik; durasi: permanen
- Lanjutan: EK-012
- NPC: negara kaya 1; Pekerja kuat 2; efisiensi dingin 3
- Visual: menara pengangkat berkarat, jendela rumah menutup; peta: provinsi memudar

### EK-006 Gelembung properti kota pecah
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; kota besar berkredit murah
- Pemicu: harga aset naik karena ekspektasi, stok perumahan jauh melebihi permintaan nyata, suku bunga naik
- Pilihan: 1) Selamatkan pengembang dan bank daerah — efek: penularan tertahan, utang negara naik, rakyat marah; durasi: sedang · 2) Biarkan koreksi — efek: harga turun tajam, bank daerah goyah, konstruksi runtuh, penularan (EK-025 bila banyak kota); durasi: singkat · 3) Beli rumah kosong untuk perumahan murah — efek: biaya hidup warga miskin turun, kas turun, stok perumahan terserap; durasi: panjang
- Lanjutan: EK-025, EK-032
- NPC: tergantung kekuasaan Elite dan kepercayaan pemberi pinjaman
- Visual: gedung setengah jadi dengan derek diam, papan "dijual"; peta: provinsi pesisir kemerahan

### EK-007 Insiden pembangkit nuklir sipil
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; negara punya reaktor sipil
- Pemicu: reaktor tua, pengawasan lemah, tekanan produksi, atau bencana alam (risiko teknologi sebagai probabilitas dari kondisi, 09 bagian 3.7)
- Pilihan: 1) Hentikan reaktor sejenis — efek: pasokan listrik turun, harga naik, kepercayaan pulih, emisi naik bila diganti fosil; durasi: panjang · 2) Tutup fasilitas ini, perketat pengawasan — efek: biaya dekontaminasi (stok radiasi provinsi, D-137), reaktor lain jalan; durasi: sedang · 3) Tutupi dan lanjutkan — efek: biaya hemat, risiko terbongkar dengan kepercayaan anjlok; durasi: memudar
- Lanjutan: EK-041
- NPC: otoriter berpotensi 3; demokrasi dengan Kelas menengah kuat 1 atau 2
- Visual: kubah reaktor berasap, sirene; peta: lingkaran radiasi menyempit seiring waktu

### EK-008 Ledakan kilang atau pabrik kimia
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; provinsi industri berat
- Pemicu: aset tua, keselamatan dikorbankan demi laba, rantai pasok tertekan
- Pilihan: 1) Bangun ulang berstandar ketat — efek: output pulih lambat, biaya naik, kecelakaan jarang; durasi: panjang · 2) Bangun ulang secepatnya — efek: output pulih cepat, risiko tetap tinggi; durasi: sedang · 3) Relokasi ke kawasan khusus — efek: biaya besar, polusi kota turun, pekerjaan pindah; durasi: permanen
- Lanjutan: EK-020, EK-017
- NPC: bobot Elite/bisnis dan kapasitas negara
- Visual: bola api di balik tangki, asap hitam; peta: ikon api lalu abu

### EK-009 Bendungan atau tanggul besar gagal
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; bendungan/irigasi raksasa terbangun
- Pemicu: stok infrastruktur air rusak, hujan ekstrem, perawatan ditunda
- Pilihan: 1) Bangun ulang tahan iklim — efek: pasokan air/listrik pulih lambat, kas turun, ketahanan naik; durasi: panjang · 2) Perbaiki seperti semula — efek: pulih cepat, risiko berulang; durasi: sedang · 3) Alih ke sumber lain (pompa-simpan, desalinasi, surya) — efek: biaya transisi, pasokan berpindah; durasi: panjang
- Lanjutan: EK-003, EK-061
- NPC: kapasitas fiskal; negara miskin cenderung 2 dan mencari bantuan
- Visual: tembok air menjebol lembah; peta: sungai melebar, hilir ditutup biru

### EK-010 Pusat data menguras air provinsi kering
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (Pusat data hiperskala)
- Pemicu: banyak pusat data, air pendingin bersaing dengan pertanian dan rumah tangga, kekeringan memperburuk (D-74)
- Pilihan: 1) Batasi air pusat data — efek: komputasi dan investasi asing turun, kebutuhan air warga dan petani terjaga; durasi: sedang · 2) Biarkan dan subsidi air — efek: komputasi naik, kas turun, panen dan kepuasan petani turun; durasi: sedang · 3) Wajibkan pendingin hemat air atau pindah ke provinsi basah — efek: biaya industri naik, kebutuhan air turun; durasi: panjang
- Lanjutan: EK-041, EK-061
- NPC: pengejar AI memilih 2; negara kering dengan petani kuat 1
- Visual: menara pendingin berembun di samping sawah retak; peta: air provinsi menyusut

### EK-011 Kota pabrik tutup karena pabrik lampu mati
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E2+ (Pabrik lampu mati)
- Pemicu: otomatisasi penuh lebih murah daripada upah, pekerja terdidik langka; pekerja provinsi kehilangan lapangan kerja
- Pilihan: 1) Pelatihan ulang dan transisi kerja — efek: biaya tinggi, hasil tertunda lama, pekerja pindah ke jasa/teknis; durasi: panjang · 2) Pajak atas otomasi dan alihkan ke tunjangan — efek: penerimaan naik, otomasi melambat, Elite marah, Stabilitas tertahan; durasi: sedang · 3) Biarkan pasar bekerja — efek: output naik, ketimpangan dan pengangguran naik, migrasi keluar; durasi: panjang
- Lanjutan: EK-039, EK-056
- NPC: muncul dari bobot kelompok; Pekerja kuat 2, Elite kuat 3, teknokrat horison panjang 1
- Visual: lini perakitan tanpa orang, hanya lengan robot; peta: provinsi industri dari asap ke lampu dingin

### EK-012 Kawasan ekonomi khusus lesu atau melonjak
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; zona ekonomi khusus terbangun
- Pemicu: biaya tenaga kerja relatif, infrastruktur pelabuhan/listrik, hubungan dengan pasar tujuan
- Pilihan: 1) Perluas insentif — efek: investasi asing naik, penerimaan pajak turun, buruh tertekan; durasi: sedang · 2) Naikkan syarat lingkungan/upah — efek: investor selektif, mutu produksi naik (D-118), arus investasi turun; durasi: panjang · 3) Sambungkan ke rantai pasok lebih dalam — efek: biaya infrastruktur naik, daya saing ekspor naik; durasi: panjang
- Lanjutan: EK-062
- NPC: miskin pengejar pertumbuhan 1; kaya premium 2 atau 3
- Visual: dermaga berkontainer, cerobong rapi; peta: kawasan menyala ungu di pesisir

### EK-013 Gagal panen lokal dan lumbung kosong
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; provinsi agraris
- Pemicu: kebutuhan pangan tak terpenuhi, lahan rusak atau iklim memburuk, cadangan pangan nasional tipis (D-80)
- Pilihan: 1) Lepas cadangan dan impor — efek: harga stabil, cadangan menyusut, kas turun; durasi: singkat · 2) Jatah dan kontrol harga — efek: harga tertahan, pasar gelap tumbuh; durasi: sedang · 3) Biarkan harga naik, bantu tunai kelompok miskin — efek: biaya hidup naik (D-115), kas turun lebih sedikit, protes kelas tengah; durasi: sedang
- Lanjutan: EK-081 (bila banyak provinsi sekaligus)
- NPC: cadangan dan kapasitas fiskal
- Visual: ladang kuning layu, karung kosong; peta: provinsi kuning dengan panah impor

### EK-014 Kebocoran laboratorium biotek
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E2+ (Biologi sintetis, Pabrik sel)
- Pemicu: risiko teknologi naik karena persaingan riset, pengawasan lemah, atau riset ilegal (09 bagian 3.7)
- Pilihan: 1) Karantina dan buka data — efek: penyebaran tertahan, ekonomi provinsi terpukul, reputasi riset terjaga; durasi: sedang · 2) Tutup laboratorium dan batasi riset — efek: risiko turun, riset biotek tertinggal, ilmuwan emigrasi (EK-035); durasi: panjang · 3) Rahasiakan — efek: ekonomi tak terganggu, risiko wabah besar dan sanksi reputasi bila terbongkar; durasi: memudar
- Lanjutan: event penyakit (katalog kesehatan), EK-035
- NPC: otoriter 3; negara peneliti terbuka 1
- Visual: pintu laboratorium bertanda bahaya hayati; peta: kubah karantina

### EK-015 Pelabuhan lumpuh serangan siber
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (Pelabuhan otomatis; Perang siber ofensif ada di dunia)
- Pemicu: pelabuhan otomatis berpertahanan lemah, hubungan buruk dengan negara berkemampuan siber
- Pilihan: 1) Operasi manual sementara — efek: arus turun, biaya naik; durasi: singkat · 2) Bayar/negosiasi pemulihan — efek: pulih cepat, preseden buruk, dana keluar; durasi: singkat · 3) Investasi pertahanan dan segmentasi — efek: biaya, arus lambat sementara, ketahanan naik; durasi: panjang
- Lanjutan: EK-079
- NPC: teknologi siber tinggi memilih 3
- Visual: layar kontrol merah, derek membeku; peta: titik pelabuhan putus dari jalur laut

### EK-016 Kerusuhan harga bahan bakar kota
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; subsidi BBM ada atau baru dicabut
- Pemicu: harga energi naik, subsidi dicabut atau tak terbiayai (D-62), biaya hidup tertekan (D-115)
- Pilihan: 1) Pulihkan subsidi — efek: harga turun, anggaran membengkak, ketergantungan naik; durasi: panjang · 2) Bantuan tunai terarah — efek: kelompok miskin terbantu, kas turun lebih sedikit, birokrasi bocor; durasi: sedang · 3) Tahan dan kirim aparat — efek: Stabilitas turun, represi menahan sementara; durasi: memudar
- Lanjutan: EK-031
- NPC: demokratis 2; otoriter 3; populis 1
- Visual: antrean di SPBU, ban terbakar; peta: kota bergelombang merah

### EK-017 Pencemaran tailing tambang tanah jarang
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (Pengolahan tanah jarang)
- Pemicu: permintaan elektronik dan baterai mendorong penambangan, regulasi lingkungan lemah
- Pilihan: 1) Tutup tambang dan pulihkan — efek: ekspor mineral strategis turun, lahan pulih, harga dunia naik; durasi: panjang · 2) Wajibkan pengolahan bersih — efek: biaya naik, ekspor bertahan, margin turun; durasi: sedang · 3) Abaikan — efek: ekspor tinggi sekarang, lahan rusak, penyakit, protes lokal; durasi: memudar
- Lanjutan: EK-083
- NPC: pemasok dengan hubungan baik cenderung 2
- Visual: sungai merah pekat di bawah tambang; peta: lahan rusak abu-abu

### EK-018 Klaster teknologi menarik talenta
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; universitas riset + investasi
- Pemicu: stok peneliti terkonsentrasi di satu provinsi, anggaran riset tinggi (D-133)
- Pilihan: 1) Perluas dan tarik talenta asing — efek: peneliti naik (brain gain), biaya hidup provinsi naik, kecemburuan antarprovinsi; durasi: panjang · 2) Sebar ke provinsi lain — efek: ketimpangan regional turun, efisiensi klaster turun; durasi: panjang · 3) Biarkan swasta mengatur — efek: laju riset naik tanpa biaya, ketimpangan dan perumahan mahal naik; durasi: sedang
- Lanjutan: EK-036
- NPC: teknokrat 1 atau 2; Elite 3
- Visual: menara kaca dan laboratorium malam; peta: titik cahaya dengan garis ke universitas

### EK-019 Megaproyek membengkak dan molor
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+ (Kereta cepat, Terowongan dan jembatan bentang sangat panjang, Menara futuristik)
- Pemicu: proyek besar berjalan, harga bahan naik, kebocoran/korupsi tinggi
- Pilihan: 1) Tambah dana sampai selesai — efek: kas turun, utang naik, prestise naik saat selesai; durasi: sedang · 2) Kecilkan lingkup — efek: biaya terkendali, manfaat dagang lebih kecil; durasi: panjang · 3) Hentikan — efek: kas aman, modal hangus, prestise turun; durasi: permanen
- Lanjutan: EK-051, EK-021 (bila utang sudah tinggi)
- NPC: horison panjang 2; ambisius 1
- Visual: kerangka jembatan terputus di tengah sungai; peta: garis proyek putus-putus jadi solid atau pudar

### EK-020 Polusi udara industri dan protes kota
- Jenis: tetap · Cakupan: provinsi · Era/syarat: E1+; provinsi padat industri fosil
- Pemicu: kualitas udara memburuk, Kelas menengah menuntut lingkungan
- Pilihan: 1) Pasang pengendalian polusi — efek: biaya pabrik naik, output turun sedikit, kesehatan membaik; durasi: panjang · 2) Pindahkan pabrik — efek: biaya besar, polusi pindah ke provinsi lain; durasi: panjang · 3) Abaikan — efek: output terjaga, penyakit dan protes naik, kelas menengah pindah; durasi: memudar
- Lanjutan: EK-059
- NPC: kaya 1, miskin sering 3
- Visual: kabut cokelat di atas cerobong; peta: warna cokelat tebal

---

## B. Event tetap — negara

### EK-021 Krisis utang negara
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; kepercayaan pemberi pinjaman runtuh (05 bagian 3.11)
- Pemicu: rasio utang tinggi, riwayat inflasi buruk, Stabilitas turun; tak bisa menerbitkan utang baru dengan bunga wajar
- Pilihan: 1) Penghematan — efek: defisit menyempit, Stabilitas dan pertumbuhan turun; durasi: sedang · 2) Cetak uang — efek: defisit tertutup, inflasi naik, tabungan rusak (peluang EK-023, EK-058); durasi: memudar · 3) Restrukturisasi — efek: beban bunga turun, reputasi kreditur turun, akses pinjaman tertahan; durasi: sedang · (default muncul sebagai opsi saat kepercayaan nol: tak bisa meminjam lama, modal lari)
- Lanjutan: EK-022, EK-025, EK-026, EK-077
- NPC: populis 2, teknokrat 3, dilihat dari kekuasaan Pekerja/Elite dan horison
- Visual: grafik bunga menukik, gerbang bank tertutup; peta: negara berkedip, panah kredit mengering

### EK-022 Kepercayaan mata uang runtuh
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: kepercayaan mata uang (stok) turun karena inflasi/utang/Stabilitas; kurs jatuh
- Pilihan: 1) Naikkan suku bunga tajam — efek: mata uang pulih, kredit dan investasi seret, rumah tangga berutang terbebani; durasi: sedang · 2) Kontrol modal dan kurs — efek: pelarian modal tertahan, investasi asing turun, pasar gelap valas; durasi: sedang · 3) Biarkan jatuh — efek: ekspor kompetitif, impor pangan/energi mahal, biaya hidup naik (D-115); durasi: panjang
- Lanjutan: EK-023, EK-026
- NPC: pengimpor energi 1 atau 2; eksportir 3
- Visual: lembaran uang menyusut, papan kurs merah; peta: panah modal keluar

### EK-023 Lonjakan inflasi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: uang beredar melebihi barang, atau harga energi/pangan naik tajam, upah-harga saling kejar
- Pilihan: 1) Perketat moneter — efek: inflasi turun, pertumbuhan dan lapangan kerja turun, bunga utang naik; durasi: sedang · 2) Kontrol harga dan beku upah (kebijakan darurat) — efek: harga tertahan, kelangkaan dan pasar gelap, investasi turun; durasi: sedang · 3) Subsidi dan transfer kelompok rentan — efek: kepuasan Pekerja terjaga, defisit naik, inflasi lebih lama; durasi: panjang
- Lanjutan: EK-022, EK-058
- NPC: teknokrat 1; populis 3; negara komando 2
- Visual: troli dengan label harga berganti cepat; peta: negara oranye

### EK-024 Deflasi dan stagnasi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; negara kaya/menua
- Pemicu: konsumsi lemah, penuaan, utang swasta tinggi, kapasitas berlebih
- Pilihan: 1) Stimulus fiskal besar — efek: permintaan naik, utang naik; durasi: sedang · 2) Longgarkan moneter berani — efek: harga naik kembali, risiko gelembung aset (EK-032); durasi: sedang · 3) Reformasi struktural (imigrasi, pasar kerja) — efek: lambat, kelompok terdampak menolak; durasi: panjang
- Lanjutan: EK-032, EK-048
- NPC: horison panjang 3; bobot kekuasaan dan penuaan menentukan
- Visual: etalase kosong, label harga turun; peta: negara biru pucat

### EK-025 Krisis perbankan (penarikan dana massal)
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; sektor keuangan besar
- Pemicu: gelembung aset pecah, kepercayaan menurun, utang swasta tinggi
- Pilihan: 1) Selamatkan bank besar — efek: sistem selamat, utang naik, rakyat marah; durasi: panjang · 2) Biarkan bank gagal, lindungi simpanan kecil — efek: koreksi sehat, resesi dalam, elite rugi; durasi: sedang · 3) Nasionalisasi bank — efek: kontrol negara naik, efisiensi turun, investor asing kabur; durasi: permanen
- Lanjutan: EK-063, EK-073
- NPC: kekuasaan Elite, kapasitas fiskal, penularan regional
- Visual: antrean di bank, pintu tertutup; peta: jaringan keuangan berkedip, menular ke tetangga

### EK-026 Pelarian modal
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+
- Pemicu: pajak penghasilan/korporasi tinggi (D-122), kepercayaan mata uang rendah, Stabilitas turun
- Pilihan: 1) Kontrol modal — efek: arus keluar tertahan, investasi asing menjauh, pasar gelap; durasi: sedang · 2) Turunkan pajak dan beri jaminan — efek: modal bertahan, penerimaan turun, kelompok miskin marah; durasi: panjang · 3) Biarkan keluar — efek: kas dan investasi turun, tekanan pada mata uang; durasi: panjang
- Lanjutan: EK-022, EK-027
- NPC: kekuasaan Elite menentukan
- Visual: koper uang melintasi perbatasan; peta: panah keluar dari ibu kota

### EK-027 Skandal penghindaran pajak elite
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; ekonomi informal atau rekening luar negeri besar
- Pemicu: kapasitas pemungutan rendah, ketimpangan tinggi, kebocoran terbongkar
- Pilihan: 1) Penindakan keras (audit, aset disita) — efek: penerimaan naik, Elite/bisnis marah, sebagian modal lari; durasi: sedang · 2) Amnesti pajak — efek: modal pulang, penerimaan sesaat naik, Kelas menengah marah; durasi: singkat · 3) Biarkan — efek: kepercayaan publik dan Stabilitas turun, korupsi menguat; durasi: memudar
- Lanjutan: EK-026, EK-056
- NPC: pemimpin Korup condong 3 atau 2
- Visual: dokumen bocor beterbangan, kapal pesiar; peta: aliran uang ke pulau pajak

### EK-028 Ledakan harga komoditas
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; eksportir satu komoditas
- Pemicu: permintaan dunia tinggi, pasokan dunia ketat, cadangan negara melimpah
- Pilihan: 1) Belanjakan (subsidi, proyek, pemilih) — efek: kepuasan naik cepat, ketergantungan naik, tabungan nol; durasi: memudar · 2) Dana kekayaan negara — efek: tabungan naik, kepuasan sekarang tak naik; durasi: panjang · 3) Diversifikasi (industri, pendidikan) — efek: biaya sekarang, daya tahan naik, hasil lambat; durasi: panjang
- Lanjutan: EK-029, EK-049
- NPC: horison; sifat boros memilih 1
- Visual: kilang menyala emas, uang naik; peta: eksportir menyala

### EK-029 Harga komoditas anjlok
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; eksportir satu komoditas, sering setelah EK-028
- Pemicu: pasokan dunia melebihi permintaan, teknologi pengganti, atau penemuan besar (energi murah)
- Pilihan: 1) Potong anggaran — efek: defisit menyempit, subsidi dan gaji turun, Stabilitas turun; durasi: sedang · 2) Pinjam dan bertahan — efek: kepuasan terjaga, utang naik (EK-021); durasi: singkat · 3) Reformasi dan diversifikasi cepat — efek: biaya transisi, pekerja pindah sektor, hasil lambat; durasi: panjang
- Lanjutan: EK-021, EK-049
- NPC: cadangan keuangan menentukan
- Visual: grafik menukik di depan menara bor berhenti; peta: eksportir meredup

### EK-030 Mogok umum sektor energi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; sektor energi terorganisasi
- Pemicu: upah tertinggal dari harga, otomatisasi, privatisasi; Pekerja berkuasa
- Pilihan: 1) Penuhi tuntutan — efek: pasokan pulih, biaya energi naik; durasi: sedang · 2) Paksa kembali kerja (darurat) — efek: pasokan pulih cepat, Stabilitas dan Pekerja marah; durasi: memudar · 3) Impor energi darurat dan tunggu — efek: kas turun, tuntutan membesar; durasi: singkat
- Lanjutan: EK-003, EK-074
- NPC: hukum perburuhan dan kapasitas aparat
- Visual: pipa dan turbin berhenti, spanduk pekerja; peta: titik pembangkit padam

### EK-031 Pencabutan subsidi memicu protes nasional
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; subsidi BBM/listrik/pangan permanen (D-62)
- Pemicu: kas menipis atau krisis utang, penasihat keuangan menyarankan pencabutan
- Pilihan: 1) Cabut bertahap dengan bantuan tunai — efek: kas pulih pelan, protes terkendali, biaya birokrasi; durasi: sedang · 2) Cabut sekaligus — efek: kas pulih cepat, kerusuhan dan Stabilitas turun tajam; durasi: singkat · 3) Pertahankan — efek: Stabilitas aman, defisit memburuk; durasi: panjang
- Lanjutan: EK-016, EK-021
- NPC: kapasitas dan horison
- Visual: harga di pompa berganti, massa berbaris; peta: kota memerah

### EK-032 Gelembung aset nasional pecah
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; pasar modal/properti/aset digital besar
- Pemicu: harga aset terbang karena ekspektasi, kredit murah, spekulasi
- Pilihan: 1) Intervensi pasar (beli aset) — efek: harga stabil, utang naik, moral hazard; durasi: sedang · 2) Biarkan koreksi — efek: tabungan Kelas menengah rugi, resesi, bank goyah (EK-025); durasi: singkat · 3) Perketat regulasi — efek: gelembung lebih jarang, inovasi dan investasi turun; durasi: panjang
- Lanjutan: EK-025, EK-073
- NPC: pro-pasar 2, intervensionis 1, teknokrat 3
- Visual: grafik naik tajam lalu pecah seperti balon; peta: pusat keuangan memerah

### EK-033 Kelangkaan cip menjatuhkan produksi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; industri bergantung impor cip
- Pemicu: rantai pasok cip terganggu (embargo, bencana, permintaan AI melonjak), cadangan cip rendah (D-80)
- Pilihan: 1) Cari pemasok alternatif mahal — efek: produksi pulih sebagian, biaya naik; durasi: sedang · 2) Subsidi fab sendiri — efek: ketergantungan turun jangka panjang, kas turun, hasil lama; durasi: panjang · 3) Utamakan cip untuk AI/militer — efek: program strategis jalan, barang konsumsi langka, Kelas menengah marah; durasi: sedang
- Lanjutan: EK-034, EK-075
- NPC: negara berfab 2; bergantung impor 1
- Visual: lini mobil menunggu satu keping cip; peta: jalur cip dari fab ke pabrik putus

### EK-034 Embargo cip menghentikan program AI
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; program AI bergantung impor cip (D-74)
- Pemicu: hubungan memburuk, pemasok melarang ekspor cip (D-126), stok cip terpakai
- Pilihan: 1) Bangun fab sendiri — efek: biaya sangat besar, lambat, kemandirian naik; durasi: panjang · 2) Sewa komputasi dari negara lain — efek: AI jalan segera, ketergantungan baru yang bisa diputus; durasi: sedang · 3) Pivot ke AI hemat cip — efek: kemampuan tertinggal, kebutuhan energi dan cip turun; durasi: panjang
- Lanjutan: EK-033, EK-075
- NPC: kemampuan industri; kemandirian vs kecepatan
- Visual: rak server separuh kosong, peti cip berhenti di perbatasan; peta: garis ekspor cip putus merah

### EK-035 Brain drain peneliti
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; terdidik banyak tetapi upah riset rendah atau tak stabil (D-127, D-133)
- Pemicu: stok peneliti turun karena emigrasi; negara lain menarik dengan gaji dan fasilitas
- Pilihan: 1) Naikkan anggaran dan gaji riset — efek: peneliti bertahan, kas turun, sektor lain kekurangan tenaga; durasi: panjang · 2) Batasi emigrasi terdidik — efek: peneliti bertahan sebentar, kebebasan akademik dan reputasi turun; durasi: memudar · 3) Rangkul diaspora — efek: pengetahuan kembali, stok peneliti tak pulih; durasi: sedang
- Lanjutan: EK-036
- NPC: terbuka 3, otoriter 2, kaya 1
- Visual: koper ilmuwan di bandara, laboratorium kosong; peta: panah talenta keluar dari universitas

### EK-036 Brain gain: peneliti asing membanjir
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; gaji riset tinggi, stabil, imigrasi Selektif/Terbuka
- Pemicu: tetangga mengalami krisis atau perang; negara berdana riset dan fasilitas
- Pilihan: 1) Terbuka luas — efek: peneliti naik, tekanan perumahan dan Pekerja lokal, etnis lebih beragam (D-86); durasi: panjang · 2) Selektif (terdidik saja) — efek: peneliti naik, negara asal marah, arus kecil; durasi: sedang · 3) Batasi — efek: stabilitas sosial terjaga, peluang riset terlewat; durasi: panjang
- Lanjutan: EK-018
- NPC: teknokrat 2; populis 3
- Visual: antrean imigrasi dengan koper alat laboratorium; peta: garis hijau masuk ke klaster teknologi

### EK-037 Pencurian teknologi terbongkar
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (Spionase industri dan pencurian teknologi)
- Pemicu: kita atau mitra kehilangan paten/rancangan; kontra-intelijen menangkap pelaku
- Pilihan: 1) Sanksi dan tuntutan — efek: hubungan dengan pelaku turun (D-126), dagang terganggu, pencurian lebih jarang; durasi: sedang · 2) Perketat kontra-intelijen diam-diam — efek: hubungan terjaga, biaya naik, sebagian teknologi tetap bocor; durasi: sedang · 3) Balas mencuri — efek: riset naik, hubungan dan reputasi turun; durasi: panjang
- Lanjutan: EK-038, EK-053
- NPC: kekuatan siber dan hubungan dagang
- Visual: berkas digital berpindah antar layar, stempel "terbongkar"; peta: garis merah dari laboratorium ke pelaku

### EK-038 Sengketa lisensi dan paten
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; industri bergantung teknologi asing
- Pemicu: pemilik teknologi menuntut royalti, industri kita bergantung padanya
- Pilihan: 1) Bayar lisensi — efek: akses stabil, uang keluar, ketergantungan tetap; durasi: panjang · 2) Produksi lokal tanpa izin — efek: biaya turun, hubungan dan reputasi riset turun; durasi: sedang · 3) Riset alternatif sendiri — efek: biaya riset, kemandirian jangka panjang, hasil lambat; durasi: panjang
- Lanjutan: EK-037
- NPC: kemampuan riset
- Visual: dokumen paten bercap, mesin berlabel ganda; peta: garis royalti ke negara asal

### EK-039 Guncangan otomatisasi: PHK massal
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+ (Otomatisasi industri, Agen otonom dan robotika cerdas)
- Pemicu: kebutuhan pekerjaan Pekerja tak terpenuhi karena otomasi lebih murah daripada upah; Stabilitas mulai turun (D-43)
- Pilihan (diambil dari data opsi kebijakan yang tersedia, bukan skrip): 1) Pajak robot dan tunjangan — efek: penerimaan naik, otomasi melambat, Elite marah; durasi: panjang · 2) Pelatihan ulang besar — efek: hasil tertunda lama, biaya tinggi, pekerja pindah sektor; durasi: panjang · 3) Pendapatan dasar universal — efek: Stabilitas tertahan, pajak naik besar, Elite marah; durasi: permanen · (bila hukum memungkinkan) 4) Atur/larang otomasi tertentu — efek: pekerja terlindungi, produktivitas dan daya saing turun
- Lanjutan: EK-040, EK-056, EK-011
- NPC: mesin keputusan menilai tiap opsi lewat forecast kebutuhan Pekerja dan Elite
- Visual: robot mengangkat kotak sementara pekerja melepas topi; peta: provinsi industri dengan ikon pekerja pergi

### EK-040 Protes pekerja kantor tergantikan AI
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+ (AI generatif dan asisten, Birokrasi AI)
- Pemicu: Kelas menengah kehilangan pekerjaan jasa karena AI; kebutuhan pendapatan dan status turun
- Pilihan: 1) Lindungi profesi lewat regulasi — efek: Kelas menengah terlindungi, adopsi AI melambat, negara lain unggul; durasi: panjang · 2) Insentif transisi (pelatihan, pajak ringan) — efek: pekerja pindah ke peran baru, biaya tinggi; durasi: sedang · 3) Biarkan adopsi — efek: produktivitas naik, kelas menengah menyusut dan marah, ketimpangan naik; durasi: panjang
- Lanjutan: EK-039, EK-056
- NPC: kekuasaan kelompok
- Visual: meja kantor dengan layar hidup tanpa orang; peta: kota jasa jadi abu-abu

### EK-041 Lonjakan harga listrik akibat pusat data
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (Pusat data hiperskala)
- Pemicu: banyak pusat data menaikkan permintaan listrik, pasokan tetap, harga listrik naik bagi rakyat dan pabrik (D-74)
- Pilihan: 1) Prioritaskan rumah tangga dan pabrik, batasi pusat data — efek: harga stabil, AI dan komputasi melambat; durasi: sedang · 2) Bangun pasokan cepat (gas/batubara) — efek: harga turun, CO₂ naik, biaya modal; durasi: panjang · 3) Wajibkan pusat data menyediakan pembangkit sendiri (surya, reaktor kecil) — efek: investasi naik, AI lebih lambat, beban jaringan turun; durasi: panjang
- Lanjutan: EK-010, EK-062
- NPC: pengejar AI memilih 2 atau 3
- Visual: meteran listrik melonjak, server bersinar jauh; peta: provinsi pusat data bersinar, sekitarnya meredup

### EK-042 Jatuh pasar kilat: AI trading
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+ (Perdagangan algoritmik + AI level 2–3)
- Pemicu: pasar didominasi algoritme AI, pengawasan lemah (opsi risiko AI, 10 bagian 3.8)
- Pilihan: 1) Hentikan perdagangan sementara dan audit — efek: pasar pulih, kepercayaan investor turun; durasi: singkat · 2) Batasi perdagangan algoritmik permanen — efek: risiko turun, likuiditas dan efisiensi turun; durasi: permanen · 3) Biarkan koreksi — efek: kerugian besar, penularan ke bank dan luar negeri; durasi: singkat
- Lanjutan: EK-032, EK-073
- NPC: kapasitas regulasi
- Visual: grafik jatuh vertikal dalam detik, lampu merah; peta: bursa memerah, gelombang ke bursa lain

### EK-043 Keputusan aneh AI pemerintah
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+ (Birokrasi AI)
- Pemicu: tujuan yang ditetapkan menyimpang dari kebutuhan nyata rakyat; pengawasan manusia tipis (10 bagian 3.8)
- Pilihan: 1) Perketat pengawasan manusia — efek: efisiensi turun, kesalahan sistematis berkurang, biaya birokrasi naik; durasi: panjang · 2) Perbaiki tujuan dan data — efek: tata kelola membaik pelan, kesalahan terulang sebentar; durasi: sedang · 3) Biarkan AI mengatur — efek: efisiensi tinggi, kebijakan menjauh dari kebutuhan sebagian kelompok, kepercayaan turun; durasi: memudar
- Lanjutan: EK-044
- NPC: otoriter/teknokrat 3; demokrasi 1
- Visual: layar kebijakan dengan hasil aneh, warga bingung; peta: provinsi menerima jatah terbalik

### EK-044 Insiden AI tak terkendali
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+ (AGI, Agen otonom); tingkat AI tinggi
- Pemicu: probabilitas dari tingkat AI, otonomi, pengawasan, dan tekanan perlombaan (10 bagian 3.8)
- Pilihan: 1) Matikan dan isolasi sistem — efek: kemampuan AI turun, infrastruktur terhenti sementara, risiko mereda; durasi: sedang · 2) Pagar keselamatan (keselarasan AI) — efek: kemampuan turun sedikit, kepercayaan naik, biaya riset keselamatan; durasi: panjang · 3) Lanjutkan, tangani nanti — efek: kemampuan tetap, risiko eskalasi ke EK-080; durasi: memudar
- Lanjutan: EK-080, EK-045
- NPC: tekanan perlombaan menaikkan 3; yang tertinggal enggan 1
- Visual: kaca pecah di ruang kontrol, kode mengalir merah; peta: ikon pusat data berdenyut

### EK-045 Riset gelap terbongkar
- Jenis: tetap · Cakupan: negara · Era/syarat: E2+; teknologi dilarang oleh hukum (09 bagian 3.8)
- Pemicu: negara menjalankan riset ilegal (biotek, AI) karena tekanan kompetisi; insiden bocor
- Pilihan: 1) Akui dan legalkan dengan regulasi — efek: riset berlanjut, reaksi kelompok religius/etis, reputasi turun; durasi: panjang · 2) Hentikan dan tutup — efek: risiko turun, ketertinggalan, kepercayaan pulih sebagian; durasi: sedang · 3) Alihkan ke luar negeri — efek: risiko tersebar, hubungan dengan tuan rumah terikat; durasi: sedang
- Lanjutan: EK-014, EK-044
- NPC: tekanan kompetisi menaikkan 1
- Visual: dokumen rahasia terbakar, lampu merah laboratorium; peta: ikon laboratorium bergaris gelap

### EK-046 Terobosan riset mendadak
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; pengetahuan matang, kebebasan akademik, kolaborasi (09 bagian 3.6)
- Pemicu: pengetahuan satu cabang matang dan peneliti cukup (D-133)
- Pilihan: 1) Dana penuh untuk penerapan — efek: tech maju ke tingkat berikutnya, kas turun, cabang lain tertinggal; durasi: panjang · 2) Buka ke publik/kolaborasi — efek: reputasi naik, difusi ke negara lain cepat, keunggulan menipis; durasi: panjang · 3) Rahasiakan untuk militer — efek: keunggulan militer naik, kecurigaan negara lain, sipil lambat; durasi: panjang
- Lanjutan: EK-047, EK-037
- NPC: arah varian cabang
- Visual: tabung laboratorium bersinar, grafik naik; peta: titik riset menyala dengan garis difusi

### EK-047 Jalan buntu riset
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; riset mahal (fusi, biologi, eksotis)
- Pemicu: dana besar tanpa SDM memberi hasil makin kecil (D-133); jalur menjanjikan tak berujung
- Pilihan: 1) Lanjutkan dengan dana besar — efek: peluang hasil naik, kas tersedot; durasi: panjang · 2) Alihkan dana ke cabang lain — efek: cabang lain maju, cabang ini tertunda; durasi: panjang · 3) Bagi risiko lewat kerja sama internasional — efek: biaya turun, hasil dibagi, ketergantungan; durasi: panjang
- Lanjutan: –
- NPC: ambisius 1; hemat 2
- Visual: papan tulis penuh coretan lalu dihapus; peta: lajur teknologi memudar

### EK-048 Defisit struktural penuaan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; struktur umur menua (D-115)
- Pemicu: pensiun dan kesehatan naik, pembayar pajak berkurang (05 bagian 3.4)
- Pilihan: 1) Naikkan usia pensiun dan pajak — efek: defisit menyempit, kelompok tua marah; durasi: panjang · 2) Imigrasi Selektif — efek: pembayar pajak naik, etnis lebih beragam, tekanan Pekerja lokal; durasi: panjang · 3) Pinjam dan tunda — efek: kepuasan terjaga, utang naik, kepercayaan turun; durasi: memudar
- Lanjutan: EK-021
- NPC: komposisi kelompok
- Visual: kursi roda dan bangku sekolah kosong; peta: negara menua

### EK-049 Penyakit komoditas: ekspor lain mati
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; sektor sumber daya mendominasi kurs dan investasi
- Pemicu: boom komoditas memperkuat mata uang, industri lain tak bersaing
- Pilihan: 1) Subsidi industri non-komoditas — efek: industri bertahan, kas dan efisiensi turun; durasi: sedang · 2) Dana kekayaan negara menahan kurs — efek: kurs terkendali, tabungan naik; durasi: panjang · 3) Biarkan — efek: ketergantungan naik, rentan EK-029; durasi: panjang
- Lanjutan: EK-029
- NPC: teknokrat 2, populis 3
- Visual: pabrik tekstil menutup di bawah menara bor; peta: sektor industri meredup

### EK-050 Dana kekayaan negara jadi rebutan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; surplus besar disimpan (D-75)
- Pemicu: tabungan negara menumpuk, kelompok menuntut pembagian
- Pilihan: 1) Pertahankan sebagai tabungan generasi — efek: ketahanan krisis naik, kepuasan sekarang tak naik; durasi: panjang · 2) Bagikan tunai — efek: kepuasan naik, inflasi, dana menyusut; durasi: memudar · 3) Investasi industri/pendidikan — efek: pertumbuhan jangka panjang, hasil tertunda, risiko salah alokasi; durasi: panjang
- Lanjutan: EK-029
- NPC: horison pemimpin
- Visual: brankas penuh dengan banyak tangan; peta: tabungan negara sebagai kolam emas

### EK-051 Megaproyek landmark rampung
- Jenis: tetap · Cakupan: negara · Era/syarat: E3+ (Arkologi, Menara futuristik, Elevator antariksa)
- Pemicu: proyek besar selesai dengan modal dan SDM terpenuhi; pilihan 1 dari 3 (D-131)
- Pilihan: 1) Dedikasikan untuk ekonomi (zona dagang) — efek: pendapatan naik, prestise stabil; durasi: panjang · 2) Dedikasikan untuk sains — efek: riset naik, biaya perawatan; durasi: panjang · 3) Dedikasikan untuk keamanan — efek: kemampuan pertahanan naik, ketegangan regional naik; durasi: panjang
- Lanjutan: –
- NPC: kebutuhan paling tak terpenuhi
- Visual: peresmian dengan lampu dan kembang api; peta: ikon landmark baru bersinar

### EK-052 Kartel yang kita ikuti mulai pecah
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; kita anggota organisasi kartel komoditas yang sudah terbentuk (D-84)
- Pemicu: harga kartel di atas pasar, anggota melanggar kuota, pasokan luar naik
- Pilihan: 1) Patuhi kuota — efek: harga terjaga, pendapatan ekspor tertahan, anggota menyimpang lebih untung; durasi: sedang · 2) Ikut melanggar — efek: pendapatan naik cepat, harga turun, hubungan dengan anggota turun, kartel runtuh; durasi: singkat · 3) Keluar — efek: bebas produksi, hubungan dengan anggota memburuk, harga turun; durasi: permanen
- Lanjutan: EK-029, EK-069
- NPC: kebutuhan fiskal mendesak mendorong melanggar
- Visual: gelas minyak terisi bergantian, jabat tangan retak; peta: garis anggota kartel putus

### EK-053 Perang tarif memukul eksportir
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; tarif balasan sedang berjalan (D-126)
- Pemicu: tarif tinggi dari mitra, ekspor kehilangan pasar, hubungan bilateral memburuk
- Pilihan: 1) Balas tarif — efek: industri domestik terlindungi, harga konsumen naik, hubungan turun lebih dalam; durasi: sedang · 2) Cari pasar lain — efek: ekspor pulih bertahap, biaya logistik naik; durasi: panjang · 3) Tarik tarif dan negosiasi — efek: hubungan pulih pelan, industri sempat tertekan, reputasi tegas turun; durasi: sedang
- Lanjutan: EK-071, EK-064
- NPC: kekuasaan Elite ekspor
- Visual: peti kontainer bercap tarif bertumpuk; peta: garis dagang menipis

### EK-054 Satu pemasok kritis memutus pasokan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; ketergantungan impor pada satu negara
- Pemicu: hubungan memburuk atau bencana di negara pemasok; cadangan tak cukup (D-80)
- Pilihan: 1) Lepas cadangan dan cari pemasok lain — efek: waktu terbeli, biaya naik; durasi: sedang · 2) Bangun produksi sendiri — efek: biaya tinggi, ketergantungan turun; durasi: panjang · 3) Beri konsesi — efek: pasokan pulih, kedaulatan dan reputasi turun; durasi: sedang
- Lanjutan: EK-055, EK-033
- NPC: cadangan dan kapasitas industri
- Visual: pipa dengan katup tertutup, kapal menunggu; peta: garis pasokan putus

### EK-055 Cadangan menipis dan penjatahan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; cadangan kritis hampir habis
- Pemicu: impor terputus lama, cadangan terpakai (D-80)
- Pilihan: 1) Penjatahan merata — efek: Stabilitas terjaga, Kelas menengah marah, pasar gelap; durasi: sedang · 2) Prioritaskan militer dan industri strategis — efek: kemampuan strategis terjaga, rakyat marah; durasi: sedang · 3) Biarkan harga naik — efek: yang kaya tetap makan, protes dan kelaparan; durasi: singkat
- Lanjutan: EK-081
- NPC: otoriter 2, demokrasi 1
- Visual: rak kosong, antrean kupon; peta: provinsi merah dengan ikon jatah

### EK-056 Ketimpangan ekstrem memicu gerakan redistribusi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; otomasi menggeser pendapatan ke pemilik modal
- Pemicu: distribusi uang/modal timpang, kepuasan Pekerja menurun
- Pilihan: 1) Pajak progresif dan transfer — efek: ketimpangan turun, modal lari, Elite marah; durasi: panjang · 2) Redistribusi kepemilikan (saham pekerja, nasionalisasi) — efek: kepemilikan bergeser, investasi turun, Stabilitas naik; durasi: permanen · 3) Represi — efek: Stabilitas tertahan, tekanan menumpuk; durasi: memudar
- Lanjutan: EK-026
- NPC: bobot kekuasaan
- Visual: menara kaca vs tenda pinggir kota; peta: garis ketimpangan

### EK-057 Perusahaan strategis di ambang bangkrut
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; perusahaan energi/cip/pangan
- Pemicu: kerugian beruntun, harga input naik, kredit mengetat
- Pilihan: 1) Bailout — efek: pekerjaan dan kapasitas bertahan, utang naik, rakyat marah; durasi: sedang · 2) Nasionalisasi — efek: kontrol naik, efisiensi turun, investor asing kabur; durasi: permanen · 3) Biarkan bangkrut — efek: kapasitas hilang, pekerja menganggur, pesaing asing mengambil alih; durasi: panjang
- Lanjutan: EK-025
- NPC: kepentingan strategis
- Visual: gerbang pabrik berantai, pekerja di luar; peta: ikon pabrik berkedip

### EK-058 Hiperinflasi
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; pencetakan uang berulang
- Pemicu: cetak uang menutup defisit berulang, kepercayaan mata uang nol
- Pilihan: 1) Mata uang asing atau baru — efek: harga stabil, kedaulatan moneter hilang; durasi: permanen · 2) Penghematan keras — efek: inflasi turun, ekonomi runtuh dulu, Stabilitas rendah; durasi: sedang · 3) Teruskan — efek: tabungan hancur, kepercayaan nol; durasi: memudar
- Lanjutan: EK-021
- NPC: kapasitas dan sifat pemimpin
- Visual: gerobak uang untuk sepotong roti; peta: negara merah tua

### EK-059 Biaya hidup mencekik
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; porsi pendapatan untuk kebutuhan pokok tinggi (D-115)
- Pemicu: harga pangan/energi naik, upah tertinggal; kelahiran dan konsumsi turun
- Pilihan: 1) Subsidi kebutuhan pokok — efek: biaya hidup turun, defisit naik; durasi: panjang · 2) Pajak konsumsi dilonggarkan — efek: harga turun, penerimaan turun; durasi: sedang · 3) Standar mutu nasional longgar — efek: biaya hidup turun, mutu dan nilai ekspor turun (D-118); durasi: sedang
- Lanjutan: EK-023
- NPC: kelompok Pekerja/miskin besar
- Visual: dompet menyusut di depan keranjang; peta: indikator biaya hidup merah

### EK-060 Serangan siber ke sektor keuangan
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+ (Perbankan daring, Perang siber ofensif ada)
- Pemicu: pertahanan infrastruktur kritis lemah, hubungan buruk dengan negara siber
- Pilihan: 1) Bekukan sistem dan pulihkan — efek: kerugian terkendali, ekonomi berhenti sementara; durasi: singkat · 2) Bayar tebusan — efek: pulih cepat, preseden buruk; durasi: singkat · 3) Investasi pertahanan siber — efek: biaya tinggi, ketahanan naik; durasi: panjang
- Lanjutan: EK-025
- NPC: teknologi siber
- Visual: layar bank dikunci merah, kode berjatuhan; peta: simpul keuangan merah

### EK-061 Kelangkaan air untuk industri dan kota
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; negara kering, krisis iklim
- Pemicu: stok air tawar rendah, pertanian/industri/pusat data bersaing
- Pilihan: 1) Desalinasi besar — efek: pasokan naik, listrik dan biaya naik; durasi: panjang · 2) Penjatahan air — efek: pasokan terkendali, produksi turun; durasi: sedang · 3) Impor pangan, kurangi pertanian boros — efek: air hemat, ketergantungan pangan naik; durasi: panjang
- Lanjutan: EK-067
- NPC: kaya 1, miskin 2
- Visual: waduk kering, tanah retak; peta: air provinsi menyusut

### EK-062 Gelombang investasi asing deras
- Jenis: tetap · Cakupan: negara · Era/syarat: E1+; stabilitas dan imbal hasil tinggi
- Pemicu: arus modal masuk karena stabilitas dan prospek (05 bagian 3.3)
- Pilihan: 1) Terima penuh — efek: pertumbuhan naik, kepemilikan asing naik, rentan penularan; durasi: panjang · 2) Batasi sektor strategis — efek: kedaulatan terjaga, investasi turun; durasi: panjang · 3) Arahkan ke infrastruktur dan SDM — efek: manfaat jangka panjang, tak semua investor mau; durasi: panjang
- Lanjutan: EK-026
- NPC: kaya 2, miskin 1
- Visual: truk dan derek baru di lahan kosong; peta: panah modal masuk


---

## C. Event tetap — regional, global, antariksa dan 2300+

### EK-063 Penularan krisis keuangan regional
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; beberapa negara terhubung kuat lewat dagang dan utang
- Pemicu: satu negara di jaringan mengalami krisis utang/perbankan (EK-021, EK-025); tetangga berutang atau berdagang banyak dengannya
- Pilihan: 1) Tutup perbatasan modal — efek: penularan tertahan, investasi regional turun, hubungan dengan tetangga memburuk; durasi: sedang · 2) Pinjaman penyangga dari cadangan sendiri — efek: tetangga selamat, kas turun, hubungan membaik; durasi: sedang · 3) Biarkan dan lindungi bank sendiri — efek: kerugian terkendali, tetangga jatuh, ekspor ke sana hilang; durasi: singkat
- Lanjutan: EK-073, EK-021
- NPC: jaringan dagang dan tingkat paparan menentukan; paparan tinggi memilih 2
- Visual: domino negara-negara jatuh berurutan; peta: warna merah menjalar sepanjang garis dagang

### EK-064 Blok dagang retak
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; blok dagang yang sudah terbentuk
- Pemicu: anggota mengalami defisit dagang berat, hubungan antaranggota memburuk, perang tarif (EK-053) membelah kepentingan
- Pilihan: 1) Pertahankan blok dengan konsesi — efek: dagang antaranggota terjaga, biaya konsesi, ketidakpuasan kelompok yang dirugikan; durasi: sedang · 2) Keluar dari blok — efek: kebebasan tarif, akses pasar turun, hubungan turun; durasi: permanen · 3) Tuntut reformasi aturan blok — efek: peluang renegosiasi, hubungan menegang; durasi: sedang
- Lanjutan: EK-071
- NPC: neraca dagang dan kekuasaan Elite ekspor
- Visual: peta kawasan dengan blok berupa puzzle retak, bendera tiap negara tercabut; peta: garis blok tebal menjadi tipis

### EK-065 Jalur pelayaran vital tersumbat
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (Terusan dan jalur air dalam, Kapal kontainer raksasa)
- Pemicu: kapal raksasa kandas, blokade, atau konflik menutup selat; banyak dagang melewati satu jalur
- Pilihan: 1) Putar lewat jalur jauh — efek: ongkos dagang naik, harga impor naik, waktu pasokan lama; durasi: singkat · 2) Amankan jalur dengan armada — efek: arus pulih, kas militer dan hubungan dengan pihak penghalang memburuk; durasi: sedang · 3) Bangun rute alternatif (rel, pipa, terusan baru) — efek: biaya sangat besar, ketergantungan jangka panjang turun; durasi: permanen
- Lanjutan: EK-054, EK-074
- NPC: negara maritim 2; negara kontinental 1
- Visual: kapal raksasa melintang menyumbat terusan; peta: lalu lintas kapal menumpuk, rute alternatif melengkung

### EK-066 Pipa gas diputus atau disabotase
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; negara pengimpor bergantung pipa lintas batas
- Pemicu: hubungan antara pemasok dan pengimpor memburuk, atau sabotase tak diakui; cadangan energi pengimpor rendah (D-80)
- Pilihan: 1) Beralih ke pemasok lain (gas cair) — efek: biaya naik, pasokan stabil dalam waktu, harga energi regional naik; durasi: sedang · 2) Percepat transisi (surya, nuklir, penyimpanan) — efek: biaya besar, ketergantungan turun permanen; durasi: panjang · 3) Konsesi kepada pemasok — efek: pasokan pulih, kedaulatan dan hubungan sekutu turun; durasi: sedang
- Lanjutan: EK-074, EK-054
- NPC: kapasitas energi alternatif menentukan
- Visual: pipa putus menyemburkan api di tengah salju; peta: garis pipa putus

### EK-067 Sengketa air sungai lintas negara
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; negara hilir bergantung sungai yang dibendung hulu
- Pemicu: bendungan hulu menurunkan debit, kekeringan memperburuk, kebutuhan air pertanian tak terpenuhi
- Pilihan: 1) Perjanjian pembagian air bersama — efek: debit stabil, kedaulatan hulu dibatasi, hubungan membaik; durasi: panjang · 2) Tekanan ekonomi pada hulu (tarif, sanksi) — efek: tekanan naik, hubungan turun, risiko balasan; durasi: sedang · 3) Bangun cadangan dan desalinasi sendiri — efek: biaya besar, ketergantungan turun, tegangan reda; durasi: panjang
- Lanjutan: EK-061; motif konflik di katalog keamanan
- NPC: kekuatan relatif hulu-hilir dan hubungan
- Visual: sungai bercabang dengan bendungan di hulu dan sawah kering di hilir; peta: debit sungai sebagai garis tipis

### EK-068 Perlombaan subsidi fab regional
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (Manufaktur semikonduktor, Litografi canggih)
- Pemicu: kelangkaan cip membuat banyak negara di kawasan menyubsidi fab; kapasitas melebihi permintaan dalam waktu
- Pilihan: 1) Ikut berlomba — efek: kapasitas lokal naik, kas turun, risiko kelebihan kapasitas (harga cip jatuh); durasi: panjang · 2) Spesialisasi (cip tertentu, material, lisensi) — efek: biaya lebih rendah, ketergantungan sebagian tetap; durasi: panjang · 3) Beli dari yang menang — efek: kas hemat, ketergantungan tinggi, rentan embargo; durasi: sedang
- Lanjutan: EK-075, EK-070
- NPC: kemampuan industri
- Visual: kota-kota berlomba membangun menara fab; peta: ikon fab bermunculan lalu sebagian padam

### EK-069 Kartel regional pecah karena anggota menyimpang
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; organisasi kartel komoditas regional sudah ada (D-84)
- Pemicu: harga kartel jauh di atas pasar, banyak anggota melanggar, pesaing luar masuk (lihat EK-052 dari sudut anggota)
- Pilihan: 1) Disiplinkan anggota (sanksi internal) — efek: kuota ditegakkan, hubungan antaranggota turun, anggota keluar; durasi: sedang · 2) Longgarkan kuota — efek: harga turun, pangsa pasar naik, pendapatan unit turun; durasi: sedang · 3) Bubarkan dan bersaing bebas — efek: harga jatuh, pasar efisien, eksportir lemah terpukul; durasi: permanen
- Lanjutan: EK-029, EK-074
- NPC: negara pengatur kartel memilih 1; yang butuh uang 2
- Visual: kartel digambarkan cincin yang membesar lalu putus; peta: garis anggota pecah satu per satu

### EK-070 Dumping murah dari raksasa industri
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; negara industri besar kelebihan kapasitas mengekspor di bawah ongkos
- Pemicu: kelebihan kapasitas (baja, panel surya, kendaraan listrik), pasar domestik jenuh, tetangga mengimpor murah
- Pilihan: 1) Tarif antidumping — efek: industri lokal terlindungi, harga naik, hubungan turun (D-126); durasi: sedang · 2) Biarkan impor murah — efek: biaya hidup turun, industri lokal runtuh, ketergantungan naik; durasi: panjang · 3) Modernisasi industri dan kejar kualitas (D-118) — efek: biaya besar, daya saing naik, hasil lambat; durasi: panjang
- Lanjutan: EK-053
- NPC: industri lokal kuat memilih 1; Kelas menengah konsumen 2
- Visual: gelombang kontainer membanjiri dermaga, pabrik lokal berhenti; peta: panah ekspor tebal masuk ke kawasan

### EK-071 Spiral perang tarif regional
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+; banyak negara saling menaikkan tarif
- Pemicu: tarif balasan berantai (D-126), harga naik dan dagang antarnegara turun, hubungan bilateral turun di banyak pasangan
- Pilihan: 1) Inisiatif gencatan tarif — efek: dagang pulih, hubungan membaik pelan, industri yang terlindungi marah; durasi: sedang · 2) Perkuat tarif — efek: industri domestik terlindungi, harga konsumen naik, dagang turun; durasi: sedang · 3) Alihkan ke mitra di luar kawasan — efek: pasar baru, biaya logistik naik, pengaruh kawasan turun; durasi: panjang
- Lanjutan: EK-064, EK-073
- NPC: jaringan dagang dan kekuasaan kelompok
- Visual: tembok tarif bersusun naik di perbatasan; peta: garis dagang kawasan menipis dan memerah

### EK-072 Blackout lintas negara
- Jenis: tetap · Cakupan: regional · Era/syarat: E1+ (Transmisi HVDC antarwilayah, Jaringan pintar); jaringan listrik lintas negara terhubung
- Pemicu: satu pembangkit besar atau jalur transmisi gagal, permintaan puncak, beban saling terhubung tanpa cadangan
- Pilihan: 1) Putus sambungan untuk menyelamatkan jaringan sendiri — efek: jaringan sendiri selamat, tetangga gelap, hubungan turun; durasi: singkat · 2) Bantu tetangga dengan beban bergilir — efek: padam lebih merata, hubungan naik, industri sendiri tertekan; durasi: singkat · 3) Investasi penyangga regional (penyimpanan, mikrojaringan) — efek: biaya bersama, ketahanan jaringan naik; durasi: panjang
- Lanjutan: EK-003
- NPC: cadangan energi dan hubungan
- Visual: kota-kota menggelap seperti domino di peta malam; peta: lampu padam menjalar lintas batas

### EK-073 Krisis finansial global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; utang dan aset dunia menumpuk, jaringan keuangan padat
- Pemicu: banyak negara dengan gelembung aset (EK-032) atau perbankan rapuh (EK-025) sekaligus; kepercayaan dunia turun; utang dunia melewati ambang (D-77)
- Pilihan: 1) Stimulus besar dan penyelamatan bank — efek: pemulihan lebih cepat, utang naik, rakyat marah; durasi: sedang · 2) Penghematan — efek: defisit terkendali, resesi lebih dalam, Stabilitas turun; durasi: sedang · 3) Lindungi diri (kontrol modal, cadangan) — efek: kerusakan terbatas, dagang dan investasi turun; durasi: sedang
- Lanjutan: EK-077, EK-021
- NPC: dampak per negara bergantung paparan, kerentanan, kapasitas respons (D-77)
- Visual: bursa dunia berurutan memerah, peta bola dunia berdenyut; peta: gelombang merah dari pusat keuangan ke luar

### EK-074 Guncangan harga minyak
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; energi fosil masih penopang utama
- Pemicu: pasokan terputus (konflik, kartel menahan, deplesi), cadangan pengimpor rendah (D-77)
- Pilihan: 1) Lepas cadangan strategis — efek: harga tertahan, cadangan menipis; durasi: singkat · 2) Subsidi BBM — efek: rakyat terlindungi, defisit membengkak (EK-031 kelak); durasi: sedang · 3) Percepat transisi ke energi lain — efek: biaya besar, ketergantungan turun jangka panjang; durasi: panjang
- Lanjutan: EK-023, EK-066
- NPC: pengekspor untung, pengimpor memilih berdasarkan cadangan dan kapasitas
- Visual: pompa bensin dengan angka berlari, kapal tanker berputar balik; peta: harga energi dunia sebagai gradasi

### EK-075 Kelangkaan cip global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; rantai pasok cip terkonsentrasi di sedikit negara
- Pemicu: permintaan AI melonjak, fab terkonsentrasi dihantam bencana/embargo, stok cadangan cip rendah (D-74, D-77)
- Pilihan: 1) Prioritaskan sektor strategis — efek: AI dan militer jalan, barang konsumsi langka; durasi: sedang · 2) Tingkatkan fab sendiri — efek: biaya besar, ketahanan naik jangka panjang; durasi: panjang · 3) Sewa komputasi dan beli cip bekas — efek: AI jalan terbatas, ketergantungan naik; durasi: sedang
- Lanjutan: EK-033, EK-068
- NPC: negara berfab 1; pengimpor 3
- Visual: rak kosong di toko elektronik, jalur cip dunia putus di satu titik; peta: simpul fab berkedip

### EK-076 Fusi komersial: minyak mendadak tak berharga
- Jenis: tetap · Cakupan: global · Era/syarat: E2+ (Fusi komersial berhasil di sebagian seed)
- Pemicu: satu negara atau konsorsium berhasil fusi komersial, harga listrik jatuh, permintaan energi fosil menyusut (12 bagian 3.15)
- Pilihan: 1) Beralih cepat ke fusi/energi bersih — efek: biaya transisi, keunggulan energi, penerimaan ekspor fosil turun; durasi: panjang · 2) Lindungi industri fosil (subsidi, tarif) — efek: pekerjaan bertahan, ketertinggalan, kas tersedot; durasi: sedang · 3) Jual cadangan dan diversifikasi cepat — efek: uang masuk sekarang, kehilangan sumber pendapatan lama; durasi: panjang
- Lanjutan: EK-029, EK-049
- NPC: eksportir fosil memilih 2 dulu, lalu 3
- Visual: menara bor tak menyala di depan bola plasma biru; peta: sumber daya energi fosil memudar

### EK-077 Utang dunia menumpuk: krisis berantai
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; utang dunia melewati ambang, banyak negara berbunga tinggi (D-77)
- Pemicu: banyak kreditur menahan pinjaman, beberapa default, bunga naik di banyak negara
- Pilihan: 1) Restrukturisasi koordinasi — efek: tekanan turun, hubungan kreditur-debitur terjaga, kreditur rugi; durasi: sedang · 2) Cetak uang dan tunda — efek: inflasi regional/global naik; durasi: memudar · 3) Lindungi aset sendiri, hentikan pinjaman — efek: sendiri aman, negara miskin terpuruk, hubungan turun; durasi: sedang
- Lanjutan: EK-073, EK-021
- NPC: kreditur besar 3; debitur 1
- Visual: tumpukan koin menjulang menutup peta; peta: negara berutang berwarna merah di seluruh dunia

### EK-078 Badai matahari melumpuhkan jaringan
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; kejadian alam acak sangat langka (D-77); dampak lebih besar bagi negara bergantung elektronik dan AI
- Pemicu: acak, berbasis data; kerugian menurut kerentanan (pusat data, satelit, jaringan listrik)
- Pilihan: 1) Matikan jaringan sementara (lindungi aset) — efek: kerusakan permanen berkurang, ekonomi berhenti sementara; durasi: singkat · 2) Biarkan berjalan — efek: ekonomi jalan, kerusakan transformator dan satelit; durasi: sedang · 3) Bangun cadangan dan pelindung (investasi tahan badai) — efek: biaya, ketahanan naik; durasi: panjang
- Lanjutan: EK-003, EK-079
- NPC: kerentanan teknologi menentukan
- Visual: lidah api matahari dan aurora memutih; peta: satelit dan jaringan listrik berkedip merah

### EK-079 Virus siber global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (Perang siber ofensif atau Senjata siber otonom); jaringan terhubung luas
- Pemicu: kerentanan perangkat lunak umum dieksploitasi, pertahanan siber tertinggal
- Pilihan: 1) Isolasi jaringan nasional — efek: virus tertahan, dagang digital terputus; durasi: singkat · 2) Pemutakhiran massal dan pemulihan — efek: pulih bertahap, biaya tinggi; durasi: sedang · 3) Serang balik dan cari pelaku — efek: tekanan naik, risiko eskalasi, hubungan turun; durasi: sedang
- Lanjutan: EK-015, EK-060
- NPC: kemampuan siber dan hubungan
- Visual: peta dunia dengan titik merah menyebar seperti jamur; peta: infeksi menyebar lewat kabel laut

### EK-080 Insiden AI global
- Jenis: tetap · Cakupan: global · Era/syarat: E3+ (AGI, Superintelijen opsional); perlombaan AI ketat
- Pemicu: banyak negara menekan keselamatan demi kecepatan; sistem terhubung luas gagal atau menyimpang (D-77, 10 bagian 3.8)
- Pilihan: 1) Moratorium internasional atas AI mutakhir — efek: risiko turun, kemajuan AI melambat, yang tak patuh untung; durasi: panjang · 2) Kerja sama keselamatan terbuka — efek: berbagi riset keselamatan, keunggulan negara maju menipis; durasi: panjang · 3) Lanjutkan perlombaan — efek: kemampuan naik, risiko eskalasi dan insiden berikutnya naik; durasi: memudar
- Lanjutan: EK-086, EK-044
- NPC: tertinggal 3; unggul 2 atau 3; menurut dilema keamanan
- Visual: peta dunia dengan simpul AI yang berdenyut sinkron lalu padam; peta: simpul pusat data berkedip

### EK-081 Gagal panen global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; iklim memburuk, banyak negara kekurangan sekaligus (D-77)
- Pemicu: CO₂ global tinggi, kekeringan luas, cadangan pangan dunia rendah
- Pilihan: 1) Larang ekspor pangan — efek: rakyat sendiri aman, harga dunia naik tajam, hubungan turun (D-126); durasi: sedang · 2) Lepas cadangan dan jual — efek: pendapatan naik, cadangan menipis; durasi: singkat · 3) Investasi pertanian tahan iklim — efek: biaya, ketahanan naik; durasi: panjang
- Lanjutan: EK-055
- NPC: eksportir untung memilih 2; pengimpor 3
- Visual: ladang kuning di seluruh dunia, lumbung kosong; peta: harga pangan dunia

### EK-082 Runtuhnya perikanan laut
- Jenis: tetap · Cakupan: global · Era/syarat: E1+; penangkapan berlebihan dan laut memanas
- Pemicu: stok ikan dunia menipis, perikanan tangkap tak dibatasi (09a Perikanan tangkap dan pemantauan stok)
- Pilihan: 1) Kuota ketat dan pemantauan — efek: stok pulih pelan, pendapatan nelayan turun; durasi: panjang · 2) Alihkan ke akuakultur industri — efek: biaya awal, pasokan stabil, polusi lokal; durasi: panjang · 3) Tangkap terus — efek: pendapatan sekarang, stok runtuh, pangan laut hilang; durasi: memudar
- Lanjutan: EK-081
- NPC: negara pesisir miskin 3; kaya 2
- Visual: jaring kosong, tulang ikan; peta: zona perikanan memudar

### EK-083 Kelangkaan mineral strategis
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (Baterai litium, Pengolahan tanah jarang); rantai pasok terkonsentrasi
- Pemicu: permintaan baterai dan elektronik naik, pasokan terbatas dan terkonsentrasi
- Pilihan: 1) Daur ulang dan substitusi — efek: ketergantungan turun, biaya awal; durasi: panjang · 2) Kuasai tambang di luar negeri — efek: pasokan naik, hubungan dan reputasi risiko; durasi: panjang · 3) Timbun cadangan — efek: tahan guncangan, harga naik bagi pihak lain, uang tertahan; durasi: sedang
- Lanjutan: EK-075, EK-017
- NPC: pengimpor 1 atau 3; pemasok mengatur ekspor
- Visual: kapal tambang dan peta mineral dengan titik-titik terbatas; peta: simpul pemasok mineral

### EK-084 Demam aset digital global
- Jenis: tetap · Cakupan: global · Era/syarat: E1+ (Aset kripto, Kontrak pintar dan platform terdesentralisasi, Mata uang digital bank sentral)
- Pemicu: spekulasi menyebar lewat jaringan, kepercayaan mata uang di beberapa negara rendah, regulasi lemah
- Pilihan: 1) Larang aset digital — efek: risiko turun, modal lari ke luar, inovasi turun; durasi: sedang · 2) Atur dan pajaki — efek: penerimaan naik, spekulasi sebagian tetap; durasi: panjang · 3) Biarkan — efek: modal masuk, risiko gelembung (EK-032) dan penipuan naik; durasi: memudar
- Lanjutan: EK-032, EK-073
- NPC: kepercayaan mata uang rendah cenderung 3; stabil 2
- Visual: koin emas berputar di atas peta lalu retak; peta: aliran modal digital

### EK-085 Musim dingin riset
- Jenis: tetap · Cakupan: global · Era/syarat: E3+; banyak negara mengalami hasil menurun dan pembiayaan menyusut
- Pemicu: banyak jalan buntu (EK-047), pendanaan menyusut setelah krisis, stok peneliti stagnan (D-133)
- Pilihan: 1) Pertahankan anggaran riset — efek: kemajuan terjaga, kas tertekan; durasi: panjang · 2) Alihkan ke terapan murah — efek: hasil cepat, kemajuan fundamental melambat; durasi: sedang · 3) Biarkan — efek: kas hemat, tertinggal dari yang tetap berinvestasi; durasi: panjang
- Lanjutan: –
- NPC: kekayaan dan horison
- Visual: laboratorium diselimuti salju, lampu satu per satu padam; peta: indikator riset dunia menurun

### EK-086 Perlombaan AI mengunci
- Jenis: tetap · Cakupan: global · Era/syarat: E3+; beberapa negara hampir setara kemampuan AI
- Pemicu: tak ada negara mau tertinggal, jaringan aliansi terkunci (D-77), keselamatan dikorbankan
- Pilihan: 1) Perjanjian pembatasan AI mutakhir (bila ada kerangka) — efek: risiko turun, verifikasi sulit, yang tak patuh untung; durasi: panjang · 2) Percepat dan sembunyikan — efek: keunggulan naik, risiko insiden, hubungan turun; durasi: sedang · 3) Fokus AI sempit yang aman — efek: kemampuan tertinggal, risiko rendah; durasi: panjang
- Lanjutan: EK-080
- NPC: dilema keamanan menentukan
- Visual: dua piramida cip saling meninggi; peta: simpul AI saling terhubung garis merah

### EK-087 Demam emas asteroid
- Jenis: tetap · Cakupan: global · Era/syarat: E4 (Penambangan asteroid); beberapa negara menambang
- Pemicu: penambangan asteroid memasok mineral murah, banyak aktor masuk, harga mineral bumi jatuh
- Pilihan: 1) Ikut menambang — efek: pasokan naik, modal besar, risiko kelebihan pasokan; durasi: panjang · 2) Lindungi tambang bumi (tarif) — efek: pekerja bumi terlindungi, ongkos tinggi; durasi: sedang · 3) Spesialisasi pengolahan — efek: nilai tambah, ketergantungan pada pasokan antariksa; durasi: panjang
- Lanjutan: EK-091
- NPC: negara pengimpor mineral 1; pemasok bumi 2
- Visual: asteroid ditarik pengepung, harga mineral jatuh; peta: harga mineral dunia menurun

### EK-088 Puing orbital melumpuhkan lalu lintas antariksa
- Jenis: tetap · Cakupan: global · Era/syarat: E3+ (Pembersihan puing orbital belum cukup); banyak satelit dan stasiun
- Pemicu: kepadatan orbit tinggi, senjata antisatelit dipakai atau tabrakan beruntun
- Pilihan: 1) Bersihkan orbit bersama — efek: biaya tinggi, penumpang gratis, orbit pulih; durasi: panjang · 2) Pindahkan aset ke orbit tinggi — efek: biaya, risiko turun, kapasitas turun; durasi: sedang · 3) Biarkan — efek: layanan satelit menurun, peluncuran berisiko; durasi: panjang
- Lanjutan: EK-092
- NPC: ketergantungan satelit menentukan
- Visual: awan puing melingkar mengelilingi bumi; peta: orbit sebagai cincin penuh titik

### EK-089 Koloni tak swasembada
- Jenis: tetap · Cakupan: negara · Era/syarat: E4 (Habitat dan daur hidup tertutup, Koloni dan habitat); koloni mengandalkan pasokan induk
- Pemicu: pasokan induk tersendat, daur hidup tertutup gagal, utang koloni menumpuk
- Pilihan: 1) Kirim pasokan darurat — efek: koloni selamat, kas induk turun; durasi: sedang · 2) Beri otonomi lebih (swasembada paksa) — efek: koloni mandiri, kontrol induk turun, risiko pisah; durasi: panjang · 3) Kurangi koloni — efek: kas hemat, prestise dan sumber daya antariksa hilang; durasi: permanen
- Lanjutan: EK-091
- NPC: nilai strategis koloni
- Visual: kubah koloni dengan lampu redup dan kapal pasokan terlambat; peta: koloni berkedip merah

### EK-090 Helium-3 melonjak: energi bulan
- Jenis: tetap · Cakupan: global · Era/syarat: E4 (Pangkalan Bulan, Fusi lanjut)
- Pemicu: fusi lanjut bergantung helium-3 dari Bulan, pemasok terbatas
- Pilihan: 1) Kuasai penambangan Bulan — efek: energi murah, biaya modal besar, sengketa hak (EK-091); durasi: panjang · 2) Bergantung pada pemasok — efek: biaya rendah, ketergantungan tinggi; durasi: sedang · 3) Kembangkan fusi alternatif (tanpa helium-3) — efek: lambat, kemandirian naik; durasi: panjang
- Lanjutan: EK-091
- NPC: kapasitas antariksa
- Visual: gelas helium di atas cakrawala Bulan; peta: ikon pangkalan Bulan dengan panah energi

### EK-091 Sengketa hak tambang antariksa
- Jenis: tetap · Cakupan: global · Era/syarat: E4; banyak aktor menambang tubuh langit yang sama
- Pemicu: klaim bertumpuk, kehadiran tambang berdekatan, tak ada hukum antariksa mengikat
- Pilihan: 1) Bentuk rezim bersama (organisasi) — efek: biaya bagi, konflik turun; durasi: panjang · 2) Tegakkan klaim dengan armada — efek: akses naik, risiko eskalasi, kas militer tersedot; durasi: sedang · 3) Mundur ke wilayah lain — efek: konflik hindar, peluang hilang; durasi: panjang
- Lanjutan: EK-087, EK-092
- NPC: kekuatan antariksa
- Visual: dua kapal tambang berlomba ke satu asteroid; peta: wilayah klaim bersilang

### EK-092 Elevator antariksa gagal
- Jenis: tetap · Cakupan: negara · Era/syarat: E4 (Elevator antariksa)
- Pemicu: struktur bumi-langit terbebani, serangan atau puing, perawatan terlewat
- Pilihan: 1) Bangun kembali lebih kuat — efek: biaya sangat besar, kapasitas pulih, prestise naik; durasi: panjang · 2) Alihkan ke roket guna ulang — efek: biaya sedang, kapasitas turun, ketahanan naik; durasi: panjang · 3) Tinggalkan ke pihak lain — efek: kas hemat, kedaulatan antariksa turun; durasi: permanen
- Lanjutan: EK-088
- NPC: nilai strategis
- Visual: kabel raksasa terputus melengkung ke langit; peta: garis vertikal di khatulistiwa putus


---

## D. Keluarga event procedural

Format keluarga: **slot** (bagian yang diisi dari state/seed) · **pembangkitan** (kondisi dan sumber isi) · **pilihan khas** (selalu dengan lawan, D-65) · **contoh** (3–5 event konkret hasil bangkitan, hanya ilustrasi; nama sungguhan dibangkitkan dari template per seed). Tiap contoh memuat pemicu kualitatif singkat. Semua teks, kategori, dan pilihan adalah data; tanpa angka penyetelan.

### EKF-01 Keluarga Gejolak harga komoditas
- Cakupan: negara/global · Era: E1–E4 (komoditas berganti per era)
- Slot: komoditas (dari daftar sumber daya, 05 bagian 3.1) · arah (boom/jatuh) · pihak terdampak (eksportir/pengimpor) · pemicu pasokan/permintaan
- Pembangkitan: harga dunia suatu komoditas menyimpang jauh dari tren karena kesenjangan pasokan-permintaan; komoditas = yang paling bergerak; kunci pada eksportir/importir terbesar.
- Pilihan khas: belanjakan / tabung (dana kekayaan) / diversifikasi; atau lepas cadangan / subsidi / transisi
- Contoh: (1) Boom nikel karena baterai: eksportir nikel menikmati, pengimpor industri baterai menanggung biaya · (2) Anjlok gandum setelah panen melimpah: petani rugi, kelas kota diuntungkan · (3) Lonjakan litium saat kendaraan listrik meluas: pemasok mengatur ekspor · (4) Jatuh harga uranium karena reaktor modular menunda: tambang menutup · (5) Boom tanah jarang: negara pengolah memperketat ekspor

### EKF-02 Keluarga Mogok sektor kunci
- Cakupan: provinsi/negara · Era: E1–E3
- Slot: sektor (pelabuhan, energi, tambang, rel, pabrik cip, logistik) · kelompok pekerja · pemicu (upah, keselamatan, otomatisasi) · skala (provinsi/nasional)
- Pembangkitan: Pekerja berkuasa dan kebutuhan upah/pekerjaan tak terpenuhi di sektor yang strategis; makin besar bila ada tawaran otomasi.
- Pilihan khas: penuhi / paksa / otomatiskan (efek: kepuasan vs biaya vs pekerjaan)
- Contoh: (1) Mogok kereta barang saat musim panen: pangan dan dagang tertahan · (2) Mogok teknisi fab cip: kelangkaan cip lokal · (3) Mogok kru tanker saat harga energi tinggi · (4) Mogok operator pusat data karena beban kerja: komputasi terganggu · (5) Mogok pelaut: jalur pelayaran tertahan

### EKF-03 Keluarga Kegagalan infrastruktur
- Cakupan: provinsi · Era: E1–E4
- Slot: jenis infrastruktur (listrik, rel, jembatan, air, pipa, jaringan data) · penyebab (usia, cuaca, sabotase) · provinsi
- Pembangkitan: stok infrastruktur dengan perawatan rendah dan beban tinggi ditambah guncangan (D-137: stok kerusakan).
- Pilihan khas: perbaiki cepat / bangun ulang tahan / alih ke alternatif
- Contoh: (1) Jembatan utama retak: rute logistik terputus · (2) Jaringan listrik provinsi gagal saat gelombang panas · (3) Pipa air kota pecah beruntun · (4) Kabel laut terputus jangkar: dagang digital turun · (5) Terowongan kereta cepat banjir

### EKF-04 Keluarga Penemuan dan deplesi sumber daya
- Cakupan: provinsi · Era: E1–E4 (tubuh langit di E4)
- Slot: sumber daya · lokasi · kualitas (mudah/sulit) · isu sampingan (lingkungan, klaim)
- Pembangkitan: eksplorasi teknologi + harga tinggi → cadangan terbukti naik; atau ekstraksi lama → deplesi; pada E4 tubuh langit.
- Pilihan khas: eksploitasi cepat / simpan untuk generasi / bagi dengan mitra
- Contoh: (1) Cadangan gas dasar laut ditemukan · (2) Tambang tembaga tua menyusut: kota tambang terancam · (3) Ladang litium dalam garam ditemukan di provinsi kering · (4) Akuifer purba ditemukan · (5) Asteroid kaya logam ditemukan dalam jangkauan (E4)

### EKF-05 Keluarga Krisis keuangan negara
- Cakupan: negara · Era: E1–E4
- Slot: bentuk krisis (utang, mata uang, bank, inflasi) · pemicu (defisit, gelembung, impor energi) · sifat pemegang utang (domestik/asing)
- Pembangkitan: indikator kepercayaan pemberi pinjaman, kepercayaan mata uang, dan kesehatan bank bergerak sendiri-sendiri; yang melewati ambang memicu bentuk krisis; pilihan dari opsi 05 bagian 3.11.
- Pilihan khas: penghematan / cetak uang / restrukturisasi; kontrol modal / suku bunga / biarkan
- Contoh: (1) Kejutan impor energi memicu defisit dan krisis kurs · (2) Penuaan memukul pensiun, kreditur menaikkan bunga · (3) Bank daerah gagal dan menular ke bank nasional · (4) Inflasi dan tak percaya mata uang · (5) Utang valuta asing sulit dilunasi

### EKF-06 Keluarga Perang dagang dan tekanan ekonomi
- Cakupan: negara/regional · Era: E1–E4
- Slot: alat (tarif, embargo, larangan ekspor, sanksi) · sasaran · komoditas · pengaruh pada hubungan (D-126)
- Pembangkitan: setelah tindakan tekanan ekonomi oleh aktor (aksi dari mesin keputusan, bukan event): event konsekuensi memukul pihak ketiga dan eksportir; penilaian pembalasan lewat mesin keputusan biasa.
- Pilihan khas: balas / cari pasar lain / berunding
- Contoh: (1) Tarif baja memukul industri hilir negara kita · (2) Larangan ekspor cip memukul program AI (EK-034 versi lain) · (3) Embargo pangan memicu harga lokal naik · (4) Sanksi energi memutus pasokan regional · (5) Larangan ekspor tanah jarang menekan produsen baterai

### EKF-07 Keluarga Gangguan rantai pasok
- Cakupan: regional/global · Era: E1–E4
- Slot: simpul (pelabuhan, selat, fab, kilang, bank) · penyebab (bencana, konflik, siber) · komoditas
- Pembangkitan: jaringan perdagangan dengan titik tunggal gagal; dampak mengikuti ketergantungan per negara.
- Pilihan khas: lepas cadangan / pemasok baru / produksi sendiri
- Contoh: (1) Selat vital ditutup konflik: harga energi regional naik · (2) Fab terbesar kena gempa: kelangkaan cip · (3) Satu pelabuhan hub diretas · (4) Kilang pupuk berhenti: panen musim depan turun · (5) Satelit navigasi komersial padam: logistik kacau

### EKF-08 Keluarga Penularan keuangan regional
- Cakupan: regional · Era: E1–E3
- Slot: asal krisis · kanal penularan (dagang, utang, kepercayaan) · negara paparan tertinggi
- Pembangkitan: krisis di satu negara dengan banyak tautan utang/dagang; penularan lewat jaringan seperti pandemi (05 bagian 3.6).
- Pilihan khas: tutup modal / bantu tetangga / lindungi diri
- Contoh: (1) Default satu negara menjalar ke kreditur regional · (2) Bank besar gagal, simpul bank antarnegara · (3) Mata uang tetangga jatuh, ekspor kita kalah saing · (4) Gelembung properti di satu negara menarik modal regional

### EKF-09 Keluarga Guncangan otomatisasi
- Cakupan: negara · Era: E2–E4
- Slot: sektor yang terotomatisasi (industri, jasa, logistik, hukum, medis) · kelompok terpukul · tingkat AI/robot yang mendorong
- Pembangkitan: teknologi otomasi dimiliki dan lebih murah daripada upah di sektor itu; kebutuhan pekerjaan satu kelompok turun; opsi kebijakan diambil dari data hukum (D-43).
- Pilihan khas: pajak robot/tunjangan / pelatihan ulang / pendapatan dasar / larang atau atur / biarkan (tak semua tersedia; yang tersedia bergantung hukum)
- Contoh: (1) Truk otonom menggantikan sopir antarkota · (2) AI layanan hukum menggantikan staf paralegal · (3) Robot panen mengosongkan buruh musiman · (4) AI diagnosa menekan pendapatan teknisi laboratorium · (5) Pabrik lampu mati menutup kota pabrik

### EKF-10 Keluarga Strain pusat data dan energi
- Cakupan: provinsi/negara · Era: E1–E4
- Slot: sumber ketegangan (listrik, air, jaringan) · wilayah · kelompok terdampak
- Pembangkitan: jumlah pusat data dan komputasi tinggi relatif pasokan (D-74); pemicu: harga listrik naik, kekeringan, CO₂ naik.
- Pilihan khas: batasi / tambah pembangkit / wajibkan pembangkit sendiri
- Contoh: (1) Pusat data menaikkan harga listrik provinsi · (2) Pusat data menguras air tanah di wilayah kering · (3) Pusat data berbahan fosil menaikkan CO₂ nasional · (4) Pemadaman bergilir saat pelatihan model besar · (5) Pusat data menarik pembangkit nuklir kecil dan protes warga

### EKF-11 Keluarga Kecelakaan teknologi
- Cakupan: provinsi · Era: E1–E4
- Slot: teknologi (reaktor, kilang, biolab, hidrogen, geoengineering, elevator) · tingkat pengawasan · skala dampak
- Pembangkitan: probabilitas dari tingkat teknologi, pengawasan, tekanan kompetisi (09 bagian 3.7); kerusakan = stok per provinsi (D-137).
- Pilihan khas: bangun ulang aman / cepat / tutup dan larang; tutupi (risiko)
- Contoh: (1) Reaktor modular kecil bocor di wilayah terpencil · (2) Tangki hidrogen meledak di pelabuhan · (3) Geoengineering surya terputus mendadak: lonjakan suhu lokal · (4) Biolab kehilangan sampel · (5) Pabrik sel menumpahkan kultur ke sungai

### EKF-12 Keluarga Insiden AI
- Cakupan: negara/global · Era: E2–E4
- Slot: sistem (trading, tata kelola, infrastruktur, militer sipil) · mode gagal (salah tujuan, manipulasi, kegagalan beruntun) · tingkat AI
- Pembangkitan: probabilitas dari tingkat AI, pengawasan, kompetisi, keterhubungan; pada AGI ke atas insiden lebih besar.
- Pilihan khas: matikan / pagar keselamatan / lanjutkan
- Contoh: (1) AI logistik mengalihkan pasokan salah dan menimbulkan kelangkaan · (2) AI penetapan harga membuat kartel diam-diam · (3) AI energi mengabaikan batas demi efisiensi · (4) AI pemerintah memangkas layanan sesuai tujuan sempit · (5) Agen otonom menimbun cip

### EKF-13 Keluarga Terobosan dan jalan buntu riset
- Cakupan: negara · Era: E1–E4
- Slot: cabang riset (18 cabang, D-134) · tingkat teknologi · jenis (terobosan, jalan buntu, penemuan sampingan)
- Pembangkitan: pengetahuan, peneliti (D-133), kebebasan akademik dan kolaborasi; peluang dari kondisi (09 bagian 3.6).
- Pilihan khas: dana penuh / buka / rahasiakan; lanjutkan / alihkan / bagi risiko
- Contoh: (1) Terobosan baterai padat memangkas biaya penyimpanan · (2) Jalan buntu perovskit: kestabilan gagal · (3) Penemuan sampingan di material: komposit baru · (4) Terobosan penambangan otonom · (5) Jalan buntu fusi kurungan inersia

### EKF-14 Keluarga Perebutan talenta
- Cakupan: negara/regional · Era: E1–E4
- Slot: arah (keluar/masuk) · kelompok (peneliti, insinyur, dokter) · pemicu (krisis, gaji, kebebasan)
- Pembangkitan: stok peneliti/terdidik naik-turun lewat migrasi (D-127, D-133); gaji riset, stabilitas, dan hubungan bilateral.
- Pilihan khas: naikkan gaji / batasi keluar / rangkul diaspora / buka pintu
- Contoh: (1) Peneliti AI pindah ke negara berpusat data · (2) Dokter spesialis pergi setelah krisis · (3) Insinyur energi tertarik pembangunan reaktor tetangga · (4) Ilmuwan eksil membanjiri negara stabil · (5) Mahasiswa tak pulang setelah beasiswa

### EKF-15 Keluarga Spionase dan sengketa kekayaan intelektual
- Cakupan: negara · Era: E1–E4
- Slot: teknologi yang dicuri/diperebutkan · pelaku · saluran (siber, agen, orang dalam)
- Pembangkitan: kesenjangan teknologi dan intensitas spionase; kontra-intelijen menentukan terbongkar atau tidak.
- Pilihan khas: sanksi / kontra diam-diam / balas
- Contoh: (1) Cetak biru baterai bocor dari laboratorium · (2) Desain mesin dicuri pemasok · (3) Model AI dicuri lewat peretasan · (4) Peneliti ganda tertangkap · (5) Lisensi dipakai tanpa izin

### EKF-16 Keluarga Transisi energi dan aset terdampar
- Cakupan: negara/global · Era: E2–E4
- Slot: energi yang menurun · energi yang naik · aset terdampar (kilang, tambang, pembangkit) · wilayah tergantung
- Pembangkitan: teknologi pengganti menjadi lebih murah dari yang lama; aset lama kehilangan nilai (keusangan, D-74/D-80).
- Pilihan khas: lindungi yang lama / percepat transisi / ganti pelan dengan kompensasi
- Contoh: (1) Pembangkit batubara pensiun sebelum umur: tambang tutup · (2) Kilang minyak tua kehilangan pelanggan · (3) Gas jadi jembatan, lalu ditinggalkan · (4) Hidrogen hijau murah memukul impor gas · (5) Fusi murah membuat pembangkit fisi baru tak laku

### EKF-17 Keluarga Megaproyek
- Cakupan: provinsi/negara · Era: E1–E4
- Slot: jenis (bendungan, kereta cepat, kota mandiri, menara, terowongan, elevator) · pendanaan · risiko (biaya, politik, alam)
- Pembangkitan: proyek besar terbangun/berjalan dan kondisi anggaran, korupsi, kualitas konstruksi.
- Pilihan khas: tambah dana / kecilkan / hentikan; pilihan peruntukan 1 dari 3 saat rampung (D-131)
- Contoh: (1) Bendungan raksasa membengkak karena tanah labil · (2) Kereta cepat lintas provinsi dengan tarif tak terjangkau · (3) Kota mandiri berpenghuni sedikit · (4) Terowongan bawah laut menarik dagang · (5) Menara landmark jadi simbol protes

### EKF-18 Keluarga Gelembung aset dan koreksi
- Cakupan: negara · Era: E1–E4
- Slot: kelas aset (properti, saham, aset digital, kontrak pintar, aset antariksa) · fase (naik, pecah) · keterhubungan bank
- Pembangkitan: harga aset naik karena ekspektasi, kredit murah; pecah saat suku bunga naik atau berita buruk.
- Pilihan khas: intervensi / biarkan / perketat
- Contoh: (1) Gelembung properti di kota pelabuhan · (2) Gelembung saham AI saat model baru mengecewakan · (3) Gelembung aset digital lalu pecah · (4) Gelembung lahan pertanian karena krisis pangan · (5) Gelembung hak tambang antariksa

### EKF-19 Keluarga Skandal fiskal dan korupsi ekonomi
- Cakupan: negara · Era: E1–E4
- Slot: bentuk (penghindaran pajak, penggelapan proyek, suap kontrak, penyelewengan dana negara) · pelaku (elite, BUMN, pejabat) · skala
- Pembangkitan: kapasitas negara rendah, sifat pemimpin Korup, kebocoran tinggi; terbongkar karena media, audit, atau tekanan asing.
- Pilihan khas: tindak keras / amnesti / tutupi
- Contoh: (1) Dana bantuan bencana dibocorkan · (2) Kontrak infrastruktur disuap · (3) BUMN energi dipakai kroni · (4) Rekening luar negeri elite terbongkar · (5) Subsidi dipalsukan

### EKF-20 Keluarga Kerusakan lingkungan industri
- Cakupan: provinsi · Era: E1–E4
- Slot: sumber (kimia, tambang, pusat data, pabrik sel) · medium (air, udara, tanah, laut) · penduduk terdampak
- Pembangkitan: stok polusi provinsi naik karena industri tanpa pengendalian, kebutuhan lingkungan kelompok tak terpenuhi.
- Pilihan khas: bersihkan / pindahkan / abaikan
- Contoh: (1) Limbah pabrik menutup perikanan sungai · (2) Debu tambang merusak lahan padi · (3) Pembuangan panas pusat data menaikkan suhu sungai · (4) Plastik laut menutup pantai wisata · (5) Kultur pabrik sel mencemari akuifer

### EKF-21 Keluarga Ekonomi antariksa: ledakan dan keruntuhan
- Cakupan: negara/global · Era: E4
- Slot: aktivitas (penambangan, pabrik orbital, wisata, logistik) · fase · pasar yang terpengaruh
- Pembangkitan: teknologi antariksa matang, banyak aktor masuk, harga mineral/energi bergeser; kelebihan atau kekurangan pasokan.
- Pilihan khas: ikut / lindungi industri bumi / spesialisasi
- Contoh: (1) Boom pabrik orbital menekan manufaktur bumi · (2) Jatuhnya harga platinum karena tambang asteroid · (3) Wisata orbital meledak lalu runtuh setelah kecelakaan · (4) Logistik bulan jenuh · (5) Pasar air es antariksa melonjak

### EKF-22 Keluarga Koloni dan ketergantungan pasokan
- Cakupan: negara · Era: E4
- Slot: koloni (Bulan, Mars, orbit, tubuh lain) · kekurangan (air, udara, pangan, suku cadang) · penyebab
- Pembangkitan: koloni dengan daur hidup tak sempurna dan pasokan induk tersendat; kebutuhan koloni tak terpenuhi.
- Pilihan khas: kirim bantuan / beri otonomi / kurangi
- Contoh: (1) Pangkalan Bulan kekurangan suku cadang · (2) Koloni Mars dengan panen pertanian gagal · (3) Pabrik orbital tutup karena utang · (4) Koloni menuntut kemerdekaan ekonomi · (5) Koloni menemukan cadangan air dan menaikkan harga

### EKF-23 Keluarga Teknologi eksotis: peluang dan bahaya
- Cakupan: negara/global · Era: E3–E4 (rumpun eksotis, 09b bagian 4.19)
- Slot: keluarga eksotis (fisika, kesadaran, biologi pasca-manusia, gravitasi, manufaktur materi dasar, kontak, kosmologi, antarbintang, ketahanan peradaban) · hasil (kemajuan/kecelakaan/buntu) · skala
- Pembangkitan: kondisi prasyarat eksotis terpenuhi di sebagian seed; peluang dari data; sering jalan buntu, kadang mengubah banyak cabang.
- Pilihan khas: terapan kuat berbahaya / teori aman / kerja sama
- Contoh: (1) Uji medan terpadu menimbulkan anomali di provinsi pengujian · (2) Pikiran sintetis menuntut hak: kebijakan ekonomi tenaga kerja · (3) Perakit unsur mengguncang harga mineral · (4) Sinyal antarbintang menggeser prioritas riset · (5) Kapal generasi mengunci sumber daya negara

### EKF-24 Keluarga Pecahnya kartel dan blok ekonomi
- Cakupan: regional · Era: E1–E4
- Slot: organisasi/kartel · komoditas atau pasar · pemicu pecah (kuota, pesaing luar, perang tarif)
- Pembangkitan: organisasi ekonomi yang sudah ada (D-84) kehilangan kohesi karena anggota menyimpang; tawaran baru dari negara AI BUKAN event (D-139).
- Pilihan khas: disiplinkan / longgarkan / bubar / keluar
- Contoh: (1) Kartel energi pecah karena anggota menjual di bawah kuota · (2) Blok dagang kehilangan anggota akibat tarif · (3) Kartel mineral tersaingi tambang antariksa · (4) Serikat mata uang goyah saat satu anggota default

---

## E. Rekap

**Event tetap: 92** (selisih dengan target minimal 70 = cadangan untuk dibuang saat kalibrasi prototipe).
- Menurut cakupan: provinsi 20 (EK-001..020) · negara 44 (EK-021..062, EK-089, EK-092) · regional 10 (EK-063..072) · global 18 (EK-073..091 tanpa EK-089; 14 ekonomi/teknologi + 4 antariksa EK-087, 088, 090, 091).
- Menurut era mulai muncul (tanda "+" = tetap mungkin terjadi di era berikutnya selama kondisinya ada): E1 73 · E2 9 · E3 5 (EK-051, 080, 085, 086, 088) · E4 5 (EK-087, 089, 090, 091, 092). Sebagian besar event E1 tetap hidup di era berikutnya karena pemicunya kondisi, bukan tanggal; event E2–E4 menuntut teknologi yang baru terbuka.
- Menurut domain: keuangan/mata uang/utang EK-021..027, 032, 058, 060, 063, 073, 077, 084 · komoditas/sumber daya/perdagangan EK-004, 005, 013, 017, 028..029, 049..050, 052..055, 061, 065..071, 074, 081..083 · industri/energi/infrastruktur EK-001..003, 007..012, 015..016, 019..020, 030..031, 057, 059, 066, 072, 076 · riset/teknologi/AI EK-014, 018, 033..047, 062, 075, 078..080, 085..086 · antariksa EK-087..092.

**Keluarga procedural: 24** (masing-masing 3–5 contoh).
- Menurut cakupan: provinsi murni 4 (EKF-03, 04, 11, 20) · negara murni 7 (EKF-05, 09, 13, 15, 18, 19, 22) · regional murni 2 (EKF-08, 24) · lintas cakupan 11 (EKF-01, 02, 06, 07, 10, 12, 14, 16, 17, 21, 23: provinsi/negara, negara/regional, regional/global, atau negara/global).
- Menurut era: E1–E4 (hidup sepanjang permainan): EKF-01, 03, 04, 05, 06, 07, 10, 11, 13, 14, 15, 17, 18, 19, 20, 24 · mulai E2: EKF-09, 12, 16 · mulai E3: EKF-23 · hanya E4: EKF-21, 22 · E1–E3: EKF-02, 08.

**Catatan integrasi.**
- Event dengan efek lintas domain memicu event di katalog lain lewat kategori (event pangan, kesehatan, keamanan, politik) tanpa ID lintas dokumen.
- Pembangkit procedural memeriksa Era/syarat sebagai syarat teknologi (tech yang dimiliki di negara/dunia), bukan sebagai tanggal.
- Tidak ada event yang berisi tawaran dari negara AI (D-139); kartu proposal diplomatik berada di [11](../design/11-actors-decisions.md).
- Pertanyaan terbuka: apakah event "Perlombaan AI mengunci" (EK-086) dan "Insiden AI global" (EK-080) perlu dikunci di balik opsi pengaturan risiko AI (10 bagian 3.8) atau selalu aktif.
