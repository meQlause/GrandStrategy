# UI 01 — Menu dan submenu

Tujuan: satu file yang menjelaskan SEMUA menu dan submenu game, apa yang dilihat pemain di tiap menu, dan apa yang bisa diatur.
Status: Draft — STRUKTUR menu (pengelompokan, jumlah menu) adalah **[USULAN]**; tuas di dalamnya diturunkan dari keputusan yang ada dan diberi ID-nya. Hal yang tidak tercakup keputusan mana pun ditandai **[USULAN]** di barisnya. Bahwa bilah tombol utama DIKELOMPOKKAN (dari 12 menjadi 5 tombol) dan isinya (5 tombol; Intelijen di dalam Dunia; satu tombol "Terapkan" per layar dengan pratinjau total biaya modal politik) sudah **[DISEPAKATI]** pengguna (2026-12-06, D-95). Butir individual di dalam layar yang ditandai **[USULAN]** tetap USULAN, kecuali provinsi (D-97 sampai D-104) yang kini [DISEPAKATI]; tidak ada layar atau kontrol manajemen provinsi (D-104). Fitur UI tambahan (mode peta, statistik, perbandingan negara, log kejadian, ensiklopedia, tutorial, autosave dan slot save, pengaturan notifikasi/jeda otomatis, pencarian negara, peringatan separatisme, perang proksi, seksi koloni antariksa, layar akhir dan game over) sudah **[DISEPAKATI]** ADA (D-105, D-106, 2026-12-06); tata letak dan detail persisnya tetap **[USULAN]**. Semuanya hanya UI/kenyamanan atau menampilkan mekanik yang sudah ada, tanpa mekanik simulasi baru.
Terkait: [README](../../README.md) · [Keputusan](../design/01-decisions.md) · [AGENTS](../../AGENTS.md) · [Waktu](../design/03-time.md) · [Ekonomi](../design/05-economy-resources.md) · [Masyarakat](../design/06-population-society.md) · [Politik](../design/07-politics-law.md) · [Perang](../design/08-war.md) · [Riset](../design/09-research-tech.md) · [AI](../design/10-ai-technology.md) · [Aktor](../design/11-actors-decisions.md) · [Masa depan](../design/12-procedural-future.md) · [Prototipe](../design/13-prototype-plan.md) · [Tombol](02-tombol.md)

Arah seni (gaya UI "Baja & perunggu" D-160, peta hidup D-120, sentuhan jiwa D-121; DISEPAKATI): bagian 10. **Tampilan, ukuran, susunan jendela, isi 18 tab, dan pembagian kerja UI: [03-gaya-ui](03-gaya-ui.md).** Untuk tampilan dan susunan layar, 03 yang menang; untuk arti tuas dan aturan main, dokumen ini yang menang.

Catatan lingkup: UI ini untuk FASE UNITY di ANDROID, touch-first (D-107 DISEPAKATI; rincian sentuh D-108 USULAN, prinsip 10). Prototipe konsol TIDAK punya UI (D-94), tetapi daftar tuas di dokumen ini sekaligus menjadi daftar masukan (input) yang perlu ada di prototipe (lihat bagian 8). Tidak ada rumus atau angka penyetelan di sini.

## 1. Prinsip UI

1. **Simulasi dalam, kontrol sederhana (D-66).** Sedikit tuas besar; kalkulasi tetap di bawah kap. Bila sebuah menu terasa penuh, itu tanda untuk menggabung atau mengotomatiskan, bukan menambah kontrol.
2. **Tooltip "mengapa" di setiap angka penting (D-57, D-66).** Setiap indikator dan setiap hasil bisa ditelusuri ke rantai sebabnya ("Stabilitas turun karena Pekerja kecewa karena harga pangan naik karena embargo").
3. **Pemain adalah bangsa (D-69).** Tidak ada layar parlemen, pemilu, partai, protes, mata-mata satu per satu, atau obligasi satu per satu.
4. **Kebijakan = pilih, bayar modal politik, tunggu masa transisi (D-67).** Anggaran = pilihan tingkat (D-124) yang berlaku langsung setelah Terapkan. Layar kebijakan menunjukkan status "berlaku / transisi".
5. **Penasihat dan otomasi (D-46, D-73).** Tiap layar domain punya satu toggle "Serahkan ke penasihat"; panel Penasihat (tombol di HUD) menampung daftar saran dan mode per domain.
6. **Event = pop-up 2–3 pilihan (D-73, D-77)** sebagai sumber cerita utama; bukan menu terpisah.
7. **Panel ringkas (D-78).** Perdagangan, cadangan, dan peringkat tampil sebagai panel ringkas, bukan tabel mentah. Tabel negara yang bisa diurutkan dan tabel Semua tuas boleh dipakai (D-160).
8. **Peta negara dengan provinsi (D-96); perang di front (D-32).** Peta dipakai untuk memilih negara dan provinsi (pemilik, pengendali, atribut) dan melihat front sebagai himpunan provinsi perbatasan **[DISEPAKATI, D-102]**; hanya untuk melihat, bukan mengelola: provinsi tidak punya bangunan/kebijakan/pajak (D-104). Pasukan tidak digerakkan antarprovinsi; front maju otomatis. Peta punya mode warna (bagian 4.5).
9. **Bilah utama = 5 tombol (permintaan pengguna 2026-12-06).** Dua belas menu lama terlalu banyak; kini dikelompokkan menjadi 5 layar bertab. Satu tombol "Terapkan" per layar, bukan per tab.
10. **Android saja, touch-first (D-107 DISEPAKATI).** Aturan sentuh rinci **[USULAN, D-108]**: landscape; 5 tombol utama di BILAH BAWAH; panel layar terbuka layar penuh atau setengah layar; TEKAN-LAMA menampilkan tooltip "kenapa" (tak ada hover; "klik" di dokumen ini berarti ketuk); target sentuh besar untuk tombol dan pilihan tingkat; peta: satu jari menggeser, dua jari cubit untuk zoom; tabel padat tetap tabel dengan baris lebih tinggi di ponsel (D-160); tanpa pintasan keyboard (diganti tombol cepat dan gestur). HUD di ponsel hanya menampilkan yang esensial; sisanya di laci "Lainnya" (bagian 4).

## 2. Ringkasan

### 2.1 Pohon menu **[USULAN]**

```
MENU UTAMA (luar permainan)
├─ Game Baru        (negara, seed, opsi)
├─ Muat Game
├─ Pengaturan       (Permainan · Tampilan & Audio)
├─ Bantuan          (Ensiklopedia · Tutorial)
└─ Keluar

DALAM PERMAINAN
├─ HUD (esensial selalu tampak)   tanggal · pause/kecepatan · lompat · indikator kunci · notifikasi · [Lainnya]
│   ├─ Laci "Lainnya"             Penasihat · Statistik · Log · Cari negara · pemimpin & agenda · Menu Jeda
│   ├─ Panel Penasihat & Otomasi (dari laci Lainnya)   daftar saran · mode per domain · serahkan dalam negeri · preferensi · jejak keputusan
│   ├─ Panel Statistik & Perbandingan   grafik sepanjang waktu · perbandingan negara berdampingan
│   └─ Panel Log Kejadian         apa yang terjadi saat waktu dipercepat
├─ Peta                       mode peta (politik · hubungan · ekonomi · stabilitas · front perang · iklim · etnis/agama · pendudukan · risiko separatisme)
├─ Menu Jeda                  simpan (beberapa slot) · muat · pengaturan · bantuan · keluar ke menu utama
├─ Bilah bawah (5 tombol layar, D-108):
├─ 1  Negara                  Ikhtisar · Kelompok & Stabilitas · Kesejahteraan & Kerja · Kebijakan & Teknologi · Arah Negara & Pemimpin
├─ 2  Ekonomi                 Anggaran & Pajak · Subsidi & Stimulus · Utang & Cadangan · Dagang
├─ 3  Militer                 Pasukan & Rekrutmen · Produksi & Stok · Front & Perang · Damai
├─ 4  Riset                   Riset · Program AI
├─ 5  Dunia                   Diplomasi · Organisasi Internasional · Intelijen · Event & Iklim · Peringkat & Kronik
├─ Pop-up & notifikasi        event 2–3 pilihan · krisis utang · riset selesai · event global
└─ Layar akhir                akhir 2500 (lanjut boleh) · game over (negara pemain dianeksasi/runtuh)
```

**Yang tampil sekarang 18 tab (D-160 DISEPAKATI):** Kelompok & Stabilitas masuk ke Ikhtisar, dan Subsidi & Stimulus disembunyikan sampai simulasinya ada. Sejak D-167 simulasinya ada dan tab itu tampil. Bilah bawah juga mendapat dua alat bantu, Semua tuas dan Bandingkan. Pohon di atas tetap menjadi daftar lengkap isinya.

Keterangan tambahan: seksi Koloni Antariksa (di Negara > Ikhtisar) dan peringatan separatisme (di Negara > Kelompok & Stabilitas) bukan layar baru; yang pertama baru muncul setelah teknologinya terbuka.

Asal tiap layar baru:

| Layar baru | Berasal dari menu lama |
|---|---|
| 1 Negara | Ikhtisar Negara + Masyarakat + Pemerintahan |
| 2 Ekonomi | Ekonomi + Perdagangan |
| 3 Militer | Militer (isi tidak berubah) |
| 4 Riset | Riset + Program AI |
| 5 Dunia | Diplomasi + Intelijen + Dunia |
| HUD > Penasihat | Penasihat & Otomasi (tidak lagi tombol bilah utama) |

### 2.2 Jumlah menu dan submenu **[USULAN]**

| Kelompok | Menu | Submenu / tab |
|---|---|---|
| Luar permainan | 1 (Menu Utama) | 5 (Game Baru, Muat, Pengaturan[2 tab], Bantuan, Keluar) |
| Selalu tampak | HUD (1 panel, termasuk tombol Penasihat, Statistik, Log, Cari negara) + Panel Penasihat (1) + Panel Statistik & Perbandingan (1) + Panel Log Kejadian (1) + Menu Jeda (1) | 0 |
| Dalam permainan | **5 layar** (semuanya bertab) | **20 tab**: Negara 5, Ekonomi 4, Militer 4, Riset 2, Dunia 5 |
| Pop-up | 1 sistem | 5 jenis |
| Layar akhir | 2 (akhir 2500, game over) | 0 |
| **Total** | **5 layar dalam permainan + Menu Utama + Menu Jeda + HUD + 3 panel (Penasihat, Statistik & Perbandingan, Log Kejadian) + 2 layar akhir** | **20 tab dalam permainan + 5 jenis pop-up** |

Sebelumnya: 12 menu, 26 tab. Tidak ada layar yang memakai tab dua tingkat; bagian di dalam satu tab (mis. Tarif, Sanksi, Ketergantungan di tab Dagang) adalah seksi pada satu halaman gulir, bukan tab.

## 3. Menu Utama (luar permainan)

| Layar | Isi / yang diatur | Dasar |
|---|---|---|
| Game Baru | (tutorial singkat ditawarkan di game pertama, bagian 4.4) Pilih negara dari dunia nyata tahun 2000 (peta negara dengan provinsi, ~190 negara); seed dunia (seed sama = dunia sama); opsi risiko AI (mati / realistis / fiksi ilmiah) | D-02, D-89, D-14 (seed) ; opsi risiko AI belum diputuskan (pertanyaan terbuka docs/10 3.8, usulan tiga posisi) **[USULAN]** |
| Muat Game | Daftar slot save (beberapa slot, termasuk slot autosave bergilir dan save sebelum keputusan besar), muat | D-14 (save/load penuh; autosave USULAN), D-106 |
| Pengaturan > Permainan | Sensitivitas "lompat sampai kejadian penting" (daftar pemicu penting), tingkat penasihat/otomasi bawaan, autosave (frekuensi dan jumlah slot bergilir), notifikasi dan jeda otomatis (per jenis kejadian: jeda otomatis / hanya notifikasi / diam) | docs/03 3.4 (sensitivitas bisa disesuaikan), D-106; sisanya **[USULAN]** |
| Pengaturan > Tampilan & Audio | Kualitas grafis (menggantikan resolusi), volume, bahasa, ukuran teks | **[USULAN]** (tak ada keputusan) |
| Bantuan | Ensiklopedia/glosarium dan Tutorial (bagian 4.4); sama dengan Bantuan di Menu Jeda | D-106 |
| Keluar | Keluar aplikasi | **[USULAN]** |

Tingkat kesulitan: belum ada keputusan (tetap pertanyaan terbuka setelah D-106); **tidak ditambahkan** (prinsip tanpa strategi dominan D-65 dan simulasi emergent membuat "kesulitan" lebih cocok datang dari pilihan negara awal). Lihat pertanyaan terbuka.

## 4. HUD (esensial selalu tampak; sisanya di laci "Lainnya")

Di ponsel (landscape, D-108 **[USULAN]**) HUD hanya menampilkan yang esensial: tanggal, pause/kecepatan, lompat, beberapa indikator kunci, notifikasi, dan tombol "Lainnya". Elemen bertanda (L) ada di dalam laci "Lainnya" (dibuka ketuk atau geser dari tepi kanan): Penasihat, Statistik, Log kejadian, Cari negara, pemimpin & agenda, Menu Jeda. Saran penasihat mendesak muncul lewat notifikasi dan lencana pada "Lainnya", jadi tidak terlewat. Akses ke 5 layar ada di bilah bawah.

| Elemen | Menampilkan / mengatur | Dasar |
|---|---|---|
| Tanggal | Tanggal dunia (tahun 2000–2500) | D-03 |
| Pause & kecepatan | Pause kapan saja; beberapa tingkat kecepatan; perintah diberikan saat pause atau saat waktu berjalan, berlaku mulai minggu yang tampil. Jeda sendiri saat ada kabar yang menunggu pemain | docs/03 3.3, D-168 |
| Lompat sampai penting | Tombol: jalan cepat sampai kejadian penting lalu pause otomatis | D-12 (USULAN); pemicu = data (perang, krisis utang, pemimpin baru, kebijakan selesai transisi, riset selesai, saran mendesak, bencana, negara baru) |
| Indikator kunci | Uang/neraca singkat, kepercayaan pemberi pinjaman (D-68), Stabilitas (D-70), posisi Arah Negara (D-72), peringkat & status kekuatan (D-85), modal politik (D-67) | tiap angka punya tooltip "mengapa" |
| Pemimpin & agenda (L) | Nama pemimpin, 1–2 sifat, agenda jangka menengah dan kemajuannya | D-69 |
| Notifikasi | Ikon peringatan ringkas (dependensi impor, cadangan menipis, saran penasihat mendesak); klik membuka layar terkait | D-78, D-80, D-75 |
| **Penasihat** (L) (tombol/potret penasihat) | Membuka Panel Penasihat & Otomasi (bagian 4.1); berkedip bila ada saran mendesak | D-46, D-73; penempatan di HUD atas permintaan pengguna **[USULAN]** |
| Akses layar | Bilah BAWAH ke 5 layar (Negara, Ekonomi, Militer, Riset, Dunia) | **[USULAN]**; jumlah 5 diminta pengguna |
| **Statistik** (L) (tombol) | Membuka Panel Statistik & Perbandingan (bagian 4.2) | D-106 |
| **Log kejadian** (L) (tombol, dengan penghitung entri baru) | Membuka Panel Log Kejadian (bagian 4.3) | D-106 |
| **Cari negara** (L) (kolom pencarian) | Ketik nama negara (papan ketik layar); hasil memusatkan peta dan membuka kartu negara (bagian 4.5) | D-106 |
| **Lainnya** (tombol laci) | Membuka/menutup laci; lencana bila ada saran mendesak atau log belum dibaca | D-108 **[USULAN]** |

### 4.1 Panel Penasihat & Otomasi (dibuka dari tombol Penasihat di HUD)

- **Tujuan:** menyerahkan urusan agar pemain fokus pada grand strategy (D-73, D-46).
- **Ditampilkan:** daftar saran dengan alasan ("defisit melebar karena penuaan; naikkan pajak atau turunkan tingkat belanja", D-75); kualitas penasihat naik dengan teknologi AI dunia (docs/11 3.9, USULAN); jejak keputusan "mengapa aktor ini melakukan itu".

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Per domain (anggaran, perdagangan, perang, riset, diplomasi rutin) | manual / saran / otomatis | domain dikendalikan penasihat atas nama pendukung pemain; sinkron dengan toggle "Serahkan ke penasihat" di tiap layar | D-46, D-73, D-36 |
| Serahkan seluruh urusan dalam negeri | aktif (akhir permainan) | pemain fokus ke luar negeri | D-73 |
| Preferensi otomasi (mis. hemat vs tumbuh) | pilih | arah keputusan otomatis | docs/11 3.9 **[USULAN]** |
| Terima / tolak / biarkan saran | per saran | -- | docs/11 3.9 **[USULAN]** |

- **Catatan:** Penasihat BUKAN lagi tombol bilah utama. Setiap layar domain tetap punya toggle "Serahkan ke penasihat" sendiri (satu per layar); mode per domain di panel ini tetap terpisah per domain (anggaran, perdagangan, perang, riset, diplomasi rutin), sehingga granularitas lama tidak hilang.

### 4.2 Panel Statistik & Perbandingan (tombol Statistik di HUD; atau Bandingkan di kartu negara)

- **Tujuan:** melihat tren sepanjang waktu dan membandingkan negara tanpa membuka tab satu per satu. Hanya tampilan atas data yang sudah dicatat tier tahunan; tidak ada mekanik baru (D-106).
- **Ditampilkan:** grafik per indikator (PDB/output, utang, Stabilitas, populasi, peringkat, dan sejenisnya) untuk negara kita dan negara pembanding; mode tabel perbandingan berdampingan (dua atau beberapa negara, indikator sejajar). Tooltip "mengapa" tetap berlaku pada titik grafik (D-57).
- **Diatur:** pilih indikator, rentang waktu (dekade / abad / seluruh permainan), tambah/ganti negara pembanding, mode grafik atau tabel. Tidak ada tuas permainan.
- **Resolusi riwayat [DISEPAKATI, D-135]:** grafik makin tua makin kasar (mingguan untuk masa terbaru, bulanan untuk masa menengah, tahunan untuk masa lama); grafik masa lalu kurang detail. Peta: zoom jauh melebur gedung menjadi blok kota, bangunan jauh berupa impostor/gambar datar, jumlah objek per petak dibatasi (D-109, D-125).

### 4.3 Panel Log Kejadian (tombol Log di HUD)

- **Tujuan:** menjawab "apa yang terjadi selagi waktu dipercepat atau dilompati?" Berbeda dari Kronik (buku sejarah permanen di Dunia > Peringkat & Kronik): log adalah daftar operasional terbaru, termasuk notifikasi yang ditutup atau tidak mengganggu karena diatur diam.
- **Ditampilkan:** entri bertanggal (perang, krisis, pemimpin baru, riset selesai, kebijakan selesai transisi, event global, negara baru, dst.), ditandai bila belum dibaca; klik entri membuka layar terkait.
- **Diatur:** filter kategori, tampilkan hanya "sejak terakhir dilihat". Setelah "Lompat sampai penting" panel dapat terbuka otomatis ke entri baru **[USULAN]**.

### 4.4 Bantuan: Ensiklopedia dan Tutorial (dari Menu Utama dan Menu Jeda)

- **Ensiklopedia/glosarium (sederhana dulu):** daftar istilah dengan arti singkat (bersumber dari glosarium proyek); istilah di tooltip dapat diklik untuk membuka entrinya. Dapat dicari dan disaring per kategori.
- **Tutorial/onboarding (sederhana dulu):** urutan petunjuk pendek untuk pertama kali bermain (waktu dan pause, membaca tooltip "mengapa", Terapkan dan modal politik, menyerahkan ke penasihat); dapat dilewati dan diulang kapan saja.

### 4.5 Peta: mode peta dan pencarian negara

- **Mode peta (menggantikan "lapisan data ringan" lama; D-106):** politik (pemilik), hubungan (dengan negara kita), ekonomi, stabilitas, front perang, iklim, etnis/agama, pendudukan, dan risiko separatisme (provinsi berisiko dari daftar di Negara > Kelompok & Stabilitas). Satu pilihan aktif pada satu waktu; semua hanya mewarnai data yang sudah ada.
- **Pencarian negara:** kolom di HUD; memilih hasil memusatkan peta dan membuka kartu negara (D-106).

### 4.6 Menu Jeda, simpan, dan jalan pintas sentuh

- **Simpan dan muat:** beberapa slot save bernama; autosave berkala dan sebelum keputusan besar ke slot bergilir (D-14 USULAN; D-106). Frekuensi diatur di Pengaturan > Permainan.
- **Notifikasi dan jeda otomatis:** per jenis kejadian (daftar sama dengan pemicu "lompat sampai penting": perang, krisis utang, pemimpin baru, kebijakan selesai transisi, riset selesai, saran mendesak, bencana, negara baru) pilih jeda otomatis / hanya notifikasi / diam. Pop-up berpilihan yang menuntut keputusan selalu menjeda **[USULAN]**.
- **Tanpa pintasan keyboard (D-107):** jalan pintas diganti tombol cepat (HUD, bilah bawah, laci Lainnya) dan gestur (geser, cubit, tekan-lama, geser tutup panel); tidak ada tab Pengaturan > Kontrol. Autosave sering dan resume cepat untuk sesi singkat (D-109).

## 5. Layar dalam permainan

Format tiap layar: Tujuan; Yang ditampilkan; Yang bisa diatur (tabel: tuas | pilihan | efek singkat | ID); Otomasi/penasihat; Catatan. Satu toggle "Serahkan ke penasihat" di kepala layar dan satu tombol "Terapkan" di kaki layar (untuk tuas berbasis kebijakan; tingkat anggaran tetap berlaku langsung).

### 5.1 Negara (dalam negeri, 5 tab)

- **Tujuan:** satu tempat untuk kabar bangsa, kesejahteraan rakyat, kebijakan, dan pemimpin. Tab Ikhtisar adalah tab bawaan dan pintu ke layar lain.
- **Ditampilkan:** lihat tiap tab di bawah.
- **Otomasi/penasihat:** satu toggle layar (menggabung toggle Masyarakat dan Pemerintahan lama) untuk saran layanan sosial, pensiun, dan urutan kebijakan; TIDAK ada otomasi penuh untuk pergeseran Arah Negara (disengaja agar arah bangsa tetap milik pemain; D-72).

**Tab Ikhtisar** (dulu menu Ikhtisar Negara)

- **Ditampilkan:** kartu ringkas tiap layar (Ekonomi dan utang/kepercayaan, Stabilitas dan empat kelompok, perang aktif, riset berjalan, event global aktif), peringkat kekuatan, agenda pemimpin, 3–5 peringatan teratas dari penasihat. Peta negara dengan negara tetangga dan front aktif; provinsi dapat dipilih di dalam kartu negara (D-96, D-32, D-102).
- **Diatur:** tidak ada tuas sendiri; hanya navigasi. Semua kartu dapat diklik untuk tooltip "mengapa" (D-57). **Koloni Antariksa:** kartu dan seksi "Koloni Antariksa" (daftar koloni, status pasokan/kebutuhan, tuntutan otonomi, latensi jaringan) hanya muncul setelah teknologi koloni terbuka (akhir permainan; D-100, D-106); hanya tampilan, koloni tetap provinsi/entitas yang dihitung sistem.

**Tab Kelompok & Stabilitas** (dulu Masyarakat > Kelompok & Stabilitas)

- **Ditampilkan:** Stabilitas dengan tooltip rincian per kelompok (kepuasan x bobot kekuasaan, D-70); empat kelompok: Pekerja, Kelas menengah, Elite/bisnis, Militer, masing-masing dengan kebutuhan teratas dan apa yang membuatnya puas/kecewa (D-71, D-24, D-31); struktur umur kasar dan tren penuaan (D-73); komposisi etnis/agama sebagai modifier (D-86, hanya tampilan); modifier aktif Stabilitas bertingkat (produktivitas, kebocoran pajak, brain drain, dst.; D-70); peringatan tingkat ekstrem (sangat langka): daftar provinsi berisiko separatisme / perang saudara / keruntuhan dengan penyebab utamanya (tooltip "mengapa"), dan tombol "Tampilkan di peta" yang menyalakan mode peta risiko separatisme (D-70, D-100, D-106; hanya mengekspos perhitungan yang sudah ada).
- **Diatur:** hanya tampilan; kelompok tidak punya tombol karena tidak ada partai/protes (D-69, D-70).

**Tab Kesejahteraan & Kerja** (gabungan Layanan Sosial + Tenaga Kerja + Imigrasi & Identitas lama; tiga seksi pada satu halaman)

| Seksi | Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|---|
| Layanan Sosial | Kesehatan | gratis universal dibiayai negara / asuransi wajib / swasta | biaya anggaran vs kepuasan | D-61 |
| Layanan Sosial | Pendidikan | gratis sampai universitas / gratis sampai SMA / berbayar | efek tertunda puluhan tahun | D-61 |
| Layanan Sosial | Pensiun | negara / tabungan wajib / tidak ada | beban penuaan | D-61, D-75 |
| Layanan Sosial | Kesejahteraan | tunjangan pengangguran / transfer tunai / UBI (era otomasi) | UBI tetap harus muncul dari mesin keputusan (opsi tersedia ketika teknologi membukanya) | D-61, D-43, D-30 |
| Tenaga Kerja | Upah minimum | naik / turun / hapus | upah pasar tidak ditetapkan langsung; hanya pengaruh tak langsung | D-60 |
| Tenaga Kerja | Hukum perburuhan | kemudahan PHK, hak mogok, jam kerja | produktivitas vs kepuasan Pekerja | D-60 |
| Tenaga Kerja | (lihat) upah pasar | hanya tampilan | dari penawaran-permintaan tenaga kerja | D-60, D-54 |
| Imigrasi | Kebijakan imigrasi | Tertutup / Selektif / Terbuka (tingkat, D-124) | arus migran, tenaga kerja, brain drain, identitas, keamanan | D-127, D-86 |

Gaji ASN/militer diatur di Ekonomi > Anggaran & Pajak (D-60). Modifier identitas (etnis/agama; D-86) tetap hanya tampilan di tab Kelompok & Stabilitas.

**Tab Kebijakan & Teknologi** (gabungan Pemerintahan > Kebijakan + Teknologi & Etika lama; pilih → bayar modal politik → masa transisi, D-67)

| Kelompok kebijakan | Contoh pilihan | Efek singkat | ID |
|---|---|---|---|
| Kebebasan | pers, ekspresi, internet, agama, berkumpul | kebutuhan kebebasan Kelas menengah; menggeser Arah Negara pelan | D-72, docs/07 3.5 |
| Keamanan | pengawasan, kekuasaan darurat/keadaan darurat | efektivitas vs pergeseran ke otoriter | D-72, docs/07 3.10 |
| Lingkungan | batas emisi, pajak karbon, hutan | CO2 global, biaya energi | docs/07 3.5 **[USULAN]** |
| Peradilan | anti-korupsi, hukuman mati, independensi pengadilan | korupsi, kebebasan | docs/07 3.5 **[USULAN]** |
| Regulasi teknologi: AI, rekayasa genetika, larangan kloning, augmentasi manusia | izinkan / batasi / larang | manfaat vs kontroversi etika; penduduk sangat religius lebih terganggu | D-43, D-86, docs/07 3.5, docs/09 3.8 |
| Hak AI / kewarganegaraan robot (masa depan) | muncul setelah teknologi | opsi kebijakan era akhir | docs/07 3.5 **[USULAN]** |
| Kebijakan baru dari teknologi | muncul otomatis saat teknologi membukanya | opsi baru di daftar | D-38, D-30 |

Setiap kebijakan menampilkan: biaya modal politik, lama transisi, kelompok yang diperkirakan senang/marah (dihitung dari efek pada kebutuhan, D-31), dan perkiraan dampak Stabilitas (D-67). Daftar menampilkan hanya yang "tersedia", diurut menurut saran penasihat.

**Tab Arah Negara & Pemimpin** (gabungan Arah Negara & Modal Politik + Pemimpin lama; hanya tampilan)

- **Ditampilkan:** Arah Negara (spektrum Demokratis ↔ Otoriter dengan panah arah pergeseran; D-72), modal politik dan penggunaannya (D-29, D-67); pemimpin: sifat, agenda, sisa waktu/rotasi otomatis tiap beberapa tahun (D-69). Tooltip menjelaskan efek posisi pada bobot kekuasaan, biaya/kecepatan kebijakan, modifier (D-72).
- **Diatur:** tidak ada; pemain tidak memilih atau menyingkirkan pemimpin (D-69).

- **Catatan:** kategori kebijakan adalah pengelompokan UI saja (docs/07 3.5). Satu tombol "Terapkan" di kaki layar mengesahkan semua perubahan kebijakan di tab Kesejahteraan & Kerja dan Kebijakan & Teknologi sekaligus, menampilkan total biaya modal politik dan lama transisi sebelum diklik (D-67).

### 5.2 Ekonomi (4 tab)

- **Tujuan:** mengatur uang negara dan aturan dagang; perdagangan itu sendiri berjalan otomatis (D-68, D-78).
- **Ditampilkan:** pendapatan, belanja, surplus/defisit (dan penyebabnya: resesi, penuaan, harga minyak, perang, D-75), inflasi, indikator kepercayaan pemberi pinjaman, harga dunia kategori utama.

**Tab Anggaran & Pajak** (gabungan Anggaran + Pajak lama)

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Tingkat belanja per kategori (militer, kesehatan, pendidikan, pensiun/kesejahteraan, infrastruktur, riset, dst.) | Sangat rendah ... Sangat tinggi tiap kategori (D-124) | berlaku langsung tanpa persetujuan parlemen | D-67, D-75 |
| Gaji ASN dan militer | naik / turun | memotong menghemat tetapi memarahkan keduanya, menekan Stabilitas dan efisiensi militer | D-60 |
| Pajak penghasilan, korporasi, PPN/konsumsi, bea masuk | naik/turun/tetap | penerimaan vs kepuasan kelompok (Elite untuk korporasi, dst.); butuh modal politik dan masa transisi | D-60, D-67 |
| Standar mutu nasional (penempatan USULAN) | longgar / sedang / ketat | ketat: barang lebih aman, awet, reputasi ekspor naik, tetapi biaya hidup naik; longgar: lebih murah, nilai ekspor turun; kualitas per sektor dipilih pasar otomatis | D-118, D-115 |

**Tab Subsidi & Stimulus**

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Subsidi konsumen: BBM, listrik, pangan | beri / cabut | populer tetapi membengkak dan sangat sulit dicabut (pencabutan bisa menjatuhkan Stabilitas) | D-62 |
| Subsidi sektor (pertanian, industri, cip, energi terbarukan) | pilih sektor | dorong sektor, biaya anggaran | D-62 |
| Stimulus: belanja proyek/infrastruktur, potong pajak, kredit murah/suku bunga rendah | aktifkan | memulihkan resesi, menambah utang; saat boom memicu inflasi | D-62, D-75 |
| Penyelamatan bank/perusahaan (bailout) | beri / tolak | cegah penularan, bisa memarahkan rakyat | D-62 |
| BUMN / nasionalisasi | nasionalisasi / privatisasi | kendali negara vs efisiensi | D-62 |
| Darurat: pembekuan upah / kontrol harga | aktifkan (krisis atau ekonomi komando) | menahan inflasi dengan biaya lain; tidak ada opsi selalu benar | D-60 |

Yang sudah jalan di simulasi (D-167): subsidi pangan dan energi, subsidi empat sektor, tiga jenis stimulus, kepemilikan negara, dan kontrol harga. Belum ada: penyelamatan bank dan pembekuan upah.

**Tab Utang & Cadangan** (gabungan Utang + Cadangan lama)

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| (Hanya lihat) kepercayaan pemberi pinjaman | indikator tunggal; bunga mengikuti otomatis | defisit otomatis jadi utang; tanpa mengelola obligasi | D-68, D-63 |
| Tawaran pinjaman bersyarat (negara lain / lembaga fiktif) | terima / tolak | dana dengan syarat diplomatik | D-63, D-84 |
| Opsi krisis utang: penghematan, cetak uang, restrukturisasi, default | pilih salah satu | HANYA muncul saat krisis utang (lewat pop-up, bagian 6). Selama daerah bergolak bisa diambil tiap bulan **[USULAN]** | D-68, D-63, D-166 |
| Surplus: bayar utang / cadangan / dana kekayaan negara | pilih tujuan | surplus tidak menganggur | D-75 |
| Target cadangan per kategori (pangan, energi, mineral, barang industri, cip, senjata & amunisi) | rendah / sedang / tinggi | tahan embargo dan perang panjang vs mahal, modal tertahan, bisa usang | D-80, D-65 |

Tab ini menampilkan "cukup untuk X bulan" per kategori (D-80); detail cadangan ada di sini, bukan di tab Dagang.

**Tab Dagang** (dulu menu Perdagangan; tiga seksi pada satu halaman)

| Seksi | Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|---|
| Tarif & Perjanjian | Tarif per kategori | rendah / sedang / tinggi | lindungi produsen vs harga/hubungan | D-78, D-60 |
| Tarif & Perjanjian | Perjanjian dagang dengan negara | usul / akhiri | mitra lebih dekat; memengaruhi pilihan pemasok otomatis | D-78, D-79, D-73 |
| Sanksi & Larangan Ekspor | Sanksi/embargo terhadap negara | pasang / cabut | memutus rute; membuka rantai cadangan–penjatahan lawan | D-78, D-80 |
| Sanksi & Larangan Ekspor | Larangan ekspor per kategori | aktifkan / cabut | amankan pasokan sendiri, merusak hubungan | D-78 |
| Panel Ketergantungan | (lihat saja) | -- | peringatan; saran penasihat | D-78 |

- **Panel Ketergantungan menampilkan:** ekspor/impor utama per kategori (pangan, energi, mineral, barang industri, cip/teknologi, senjata), mitra terbesar, peringatan ketergantungan impor/ekspor, neraca dagang, satu harga dunia per kategori (D-78). Pemasok impor dipilih sistem (D-79); pemain hanya melihat hasilnya.
- **Otomasi/penasihat:** satu toggle layar menyerahkan Ekonomi (anggaran) dan Dagang ke penasihat; mode per domain (anggaran, perdagangan) tetap terpisah di Panel Penasihat. Seluruh Anggaran dapat diserahkan (D-73); menteri keuangan memperingatkan defisit dan menyarankan (D-75); pemain tidak memilih pemasok satu per satu (D-79).
- **Catatan:** bank sentral sebagai menu sendiri (suku bunga, cetak uang rutin) adalah D-23 yang masih USULAN; di UI hanya muncul sebagai "kredit murah/suku bunga rendah" (D-62) dan "cetak uang" saat krisis (D-68). Blok dagang/uni ekonomi mengikat tarif (biaya kedaulatan); lihat Dunia > Organisasi Internasional (D-84). Satu tombol "Terapkan" per layar mengesahkan pajak, subsidi/stimulus, dan tarif.

### 5.3 Militer (4 tab; isi tidak berubah)

- **Tujuan:** menyiapkan dan menjalankan perang. Perang di front, bukan antarprovinsi (D-32).
- **Ditampilkan:** stok peralatan, amunisi, bahan bakar dengan "cukup untuk berapa lama" (D-81); kapasitas pabrik; moral/kepuasan Militer; ancaman terdeteksi (penimbunan lawan, D-81); daftar front (satu per pasangan negara bertetangga + teater laut dan udara) dengan status kekuatan, suplai, dan rute pasokan (D-32, D-33 USULAN).

**Tab Pasukan & Rekrutmen**

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Hukum rekrutmen | sukarela / wajib militer / mobilisasi total (saat perang) | mengurangi pekerja pabrik; rekrut lebih lemah dari veteran; beban anggaran | D-64 |
| Gaji dan upkeep | diatur di Ekonomi > Anggaran & Pajak | -- | D-60, D-64 |

**Tab Produksi & Stok**

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Prioritas produksi (tank, drone, pesawat, kapal, amunisi, dst.) | urutan/prioritas | pabrik menyesuaikan; ganti lini turunkan output sementara | D-68, D-64 |
| Kualitas produksi per kategori peralatan | massal / standar / unggul (nama kerja) | murah-cepat-lemah vs mahal-lambat-kuat; butuh prajurit terlatih bila unggul; ganti tingkat = alih lini | D-117, D-76 |
| Peningkatan: perluasan kapasitas, modernisasi alat lama, impor, produksi berlisensi, ekspor senjata | pilih | cepat tetapi bergantung (impor bisa diembargo) | D-64 |
| Kirim pasokan ke sekutu | kirim | sekutu dibantu tanpa ikut perang | D-81 |
| Target cadangan senjata & amunisi | rendah/sedang/tinggi | diatur di Ekonomi > Utang & Cadangan | D-80 |

**Tab Front & Perang**

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Penugasan pasukan ke front | pilih jumlah/alokasi per front | kekuatan per front; stok dikuras mingguan | D-32, D-34 |
| Prioritas front | serang / bertahan, per front | pasukan menyebar sendiri ke provinsi perbatasan front; front maju dan merebut provinsi otomatis, tanpa klik provinsi | D-98, D-104 |
| Kebijakan pendudukan | lunak / keras (satu pilihan untuk semua provinsi yang diduduki) | biaya, perlawanan, dan hasil dihitung otomatis; tanpa pengaturan per provinsi | D-99, D-104 |
| Kontrol: manual atau otomatis (jenderal AI) | per front atau semua | jenderal AI yang sama dengan NPC | D-36 **[USULAN]** |
| Menyatakan perang / casus belli | pilih target dan alasan | casus belli antara lain melindungi minoritas sekerabat | D-34, D-86(g) ; daftar casus belli **[USULAN]** |
| Eskalasi nuklir | tangga eskalasi | risiko global tertinggi | D-35 **[USULAN]** |

Aturan yang dilihat pemain: amunisi habis = tidak bisa bertempur; bahan bakar habis = tidak bisa bergerak (D-87, D-81). Dukungan perang = kepuasan (D-34).

**Tab Damai**

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Tawaran/terima gencatan dan syarat damai | jenis damai (aneksasi, kemerdekaan, reparasi) | memilih provinsi bernama yang berpindah tangan (bersama pangsa penduduk/sumber dayanya); mencentang provinsi di peta opsional | D-35, D-100, D-102, D-104 |
| Minta provinsi yang diduduki | tombol bawaan satu klik | mengisi syarat damai dengan semua provinsi yang kita duduki; tanpa memilih satu per satu | D-100, D-104 |

- **Otomasi/penasihat:** perang dapat diserahkan ke jenderal AI (D-36 USULAN); penasihat militer memberi saran (D-46).
- **Catatan:** tab Front & Perang menampilkan front sebagai himpunan provinsi perbatasan dan provinsi yang diduduki/dikepung (D-98, D-102) hanya sebagai tampilan; tidak ada kontrol per provinsi (D-104). Pengepungan muncul dari rute suplai putus, tanpa tombol (D-98).

### 5.4 Riset (2 tab)

- **Tujuan:** mengarahkan penelitian dan program AI tanpa mengelola rantai pasok satu per satu (D-68).
- **Otomasi/penasihat:** satu toggle layar (menggabung toggle Riset dan Program AI lama); riset dapat diserahkan ke penasihat (docs/11 3.9, USULAN); pilihan arah rancangan tetap pop-up kepada pemain (bagian 6).

**Tab Riset** (dulu menu Riset)

- **Setelah 2500 (bila pemain melanjutkan):** pohon teknologi sudah habis; tab menampilkan keterangan itu dan kontrol riset tidak menghasilkan teknologi baru (D-105). Tampilan saja; tidak ada kontrol baru.

- **Ditampilkan:** cabang teknologi dan kemajuan; tradisi nasional (negara makin mahir di bidang yang lama ditekuni; D-76); teknologi risiko tinggi/kontroversial (tanda peringatan); kemajuan difusi (mengejar lebih murah, D-40 USULAN).

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Anggaran riset | pilihan tingkat di Ekonomi > Anggaran & Pajak, tampil juga di sini | laju riset | D-67 |
| Fokus/cabang yang diteliti | pilih cabang (militer, energi, AI, pertanian, kedokteran, dst.) | arah riset | D-38 (teknologi = paket modifier), pemilihan cabang **[USULAN]** |
| Pilih arah rancangan saat riset selesai | 1 dari 2–3 arah (mis. berat / ringan / cerdas) dengan satu klik | varian unik negara dengan kuirk acak kecil; tak ada varian selalu terbaik | D-76, D-65 |
| Menerapkan teknologi berisiko | izinkan/larang di Negara > Kebijakan & Teknologi | -- | D-86, docs/09 3.8 |

**Tab Program AI** (dulu menu Program AI)

- **Ditampilkan:** tingkat AI negara (D-41 USULAN); kapasitas komputasi; ketergantungan pada cip impor/sewa komputasi dan energi (D-74, D-42); kebutuhan air pendingin dan listrik pusat data; usia generasi cip (cepat usang); dampak ke harga listrik dan CO2 (D-74).

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Pendanaan program AI | naik/turun | memajukan kapasitas AI | D-68 |
| Bangun kapasitas | pusat data / fab sendiri | impor cip lebih murah tetapi bisa diembargo; fab sendiri mahal tetapi mandiri | D-68, D-74 |
| Sewa komputasi dari negara lain | ya / tidak | cepat tetapi ketergantungan bisa diputus | D-74 |
| Regulasi AI | di Negara > Kebijakan & Teknologi | -- | D-43 |

- **Catatan:** rantai tambang → fab → pusat data berjalan di latar (D-68). Respons terhadap otomasi (pajak robot, UBI, pelatihan ulang, larangan) bukan tombol khusus; muncul dari mesin keputusan dan kebijakan di Negara (D-43).

### 5.5 Dunia (5 tab)

- **Tujuan:** hubungan antarnegara, operasi rahasia, dan gambaran dunia. Diplomasi dengan tuas sedikit (D-73).
- **Otomasi/penasihat:** satu toggle layar untuk diplomasi rutin; keputusan perang/aliansi sebaiknya tetap manual **[USULAN]**. Intelijen, Event & Iklim, dan Peringkat & Kronik tidak diserahkan (tidak ada tuas rutin).

**Tab Diplomasi** (dulu Diplomasi > Hubungan & Aksi)

- **Ditampilkan:** satu skor hubungan per negara (D-73) dengan tooltip penyebab (perdagangan, ideologi/Arah Negara D-72, kesamaan agama/etnis D-86, utang sebagai senjata D-63, aliansi); utang negara lain kepada kita; ancaman dari negara lain.

| Aksi | Efek singkat | ID |
|---|---|---|
| Aliansi (ajak/akhiri) | jaminan pertahanan, bisa menyeret perang | D-73, D-84 |
| Perjanjian dagang dan sanksi | satu pintu ke Ekonomi > Dagang | D-73, D-78 |
| Ancaman | tekan negara lain, memburukkan hubungan | D-73 |
| Bantuan | memperbaiki hubungan, biaya anggaran | D-73 |
| Pinjaman bersyarat / penagihan utang | utang sebagai senjata diplomasi | D-63 |
| Perang proksi | kirim senjata, pasokan, atau sukarelawan ke satu pihak dalam perang tanpa ikut perang; biaya kecil, risiko eskalasi dan reaksi pihak lawan; juga tersedia di kartu negara | docs/08 3.11, D-81, D-106 |

**Tab Organisasi Internasional** (nama asli di 2000, generik setelahnya; D-88)

| Tuas | Pilihan | Efek singkat | ID |
|---|---|---|---|
| Gabung / keluar | per organisasi | bonus dagang, jaminan pertahanan, biaya kedaulatan | D-84 |
| Usul resolusi atau sanksi | ajukan; anggota memilih otomatis | pengaruh sesuai ekonomi, kontribusi, kekuatan | D-84 |
| Sumbang dana (iuran) | naik/turun | pengaruh dan respons event global | D-84 |
| Dirikan organisasi baru | undang negara | blok baru (mis. pakta air) | D-84 |
| Kerja sama event global | gabung respons bersama | dinamika penumpang gratis | D-77, D-84 |

**Tab Intelijen** (dulu menu Intelijen; satu halaman sederhana)

- **Ditampilkan:** operasi tersedia dan hasilnya; deteksi persiapan lawan (penimbunan amunisi/bahan bakar, D-81); risiko ketahuan.

| Operasi | Efek singkat | ID |
|---|---|---|
| Curi teknologi | mendapat varian lawan, mungkin terdegradasi | D-73, D-76 |
| Sabotase | merusak stok/fasilitas lawan | D-73 |
| Propaganda | memengaruhi hubungan/Stabilitas lawan | D-73 |

- **Catatan:** espionase ditunda di prototipe (D-94). Jumlah target dan biaya per operasi belum diputuskan **[USULAN]**.

**Tab Event & Iklim** (gabungan Event Global + Iklim lama; dua seksi)

- **Event Global:** event aktif (Penyakit, Perang, Lingkungan, Alam, Ekonomi, Teknologi, Sosial) dengan fase awal → puncak → pemulihan; paparan, kerentanan, kapasitas respons negara kita; pilihan respons datang lewat pop-up (D-77). Tuas: ikut/tidak kerja sama global (vaksin bersama, perjanjian iklim) di tab Organisasi Internasional.
- **Iklim:** CO2 global, suhu, dampak ke panen/pesisir negara kita (D-49 USULAN, D-100). Tuas: kebijakan emisi di Negara > Kebijakan & Teknologi (Lingkungan).

**Tab Peringkat & Kronik** (gabungan Peringkat Kekuatan + Kronik & Skor Warisan lama; hanya tampilan)

- **Peringkat Kekuatan:** peringkat kualitatif keseluruhan dan per kategori (ekonomi, militer, teknologi, pengaruh, stabilitas, populasi), empat tingkat status (Adidaya, Kekuatan Besar, Kekuatan Regional, Negara Kecil), grafik sejarah 500 tahun "siapa adidaya per dekade" (D-85). Tanpa tuas.
- **Kronik & Skor Warisan:** kronik otomatis, era dominasi, tujuan per era, skor warisan (D-52 USULAN, D-73, D-85). Tanpa tuas. Kronik dan skor warisan yang sama tampil di layar akhir 2500 dan layar game over (bagian 6.1; D-105).

## 6. Pop-up dan notifikasi

| Jenis | Isi | Dasar |
|---|---|---|
| Event 2–3 pilihan | dipicu angka/kondisi; teks naratif template; pilihan bertarif konsekuensi jelas | D-73, D-54 |
| Krisis utang | opsi penghematan / cetak uang / restrukturisasi / default HANYA muncul saat krisis utang | D-68, D-63 |
| Riset selesai | pilih 1 dari 2–3 arah rancangan | D-76 |
| Event global | fase awal → puncak → pemulihan; pilihan respons dan kerja sama global | D-77 |
| Notifikasi ringan (tanpa pilihan) | pemimpin baru dan agenda, kebijakan selesai transisi, peringatan ketergantungan/cadangan, negara baru, perang dinyatakan | D-69, D-67, D-78, D-80, D-48 |

Pop-up berpilihan memicu pause otomatis (selaras "lompat sampai penting", D-12); notifikasi ringan mengikuti Pengaturan notifikasi dan jeda otomatis (bagian 4.6, D-106). Entri yang terlewat tersimpan di Panel Log Kejadian (bagian 4.3).

Pop-up event (D-138) menampilkan ILUSTRASI SVG beranimasi ringan di atas teks, lalu kartu pilihan; menyentuh/menahan kartu menampilkan tooltip efek dan durasinya (modifier, kelas durasi). Tidak ada kontrol permanen baru. Usulan diplomatik AI (ajak perang, aliansi, bantuan, damai, sanksi, pakta dagang; D-139) BUKAN event: tampil sebagai kartu terima/tolak memakai layar Dunia > Diplomasi dan pop-up yang sudah ada.

### 6.1 Layar akhir dan layar game over **[DISEPAKATI ADA, D-105]; tata letak USULAN**

| Layar | Muncul saat | Menampilkan | Pilihan pemain |
|---|---|---|---|
| Layar akhir | tahun 2500 tercapai | kronik, skor warisan, posisi negara pemain dalam peringkat kekuatan | lanjut bermain (tanpa riset baru), buka kronik/skor/peringkat, mulai game baru, keluar ke menu utama |
| Layar game over | negara pemain dianeksasi atau runtuh | kronik dan skor warisan sampai saat itu, rantai sebab akhir (tooltip "mengapa") | buka kronik/skor, muat save terakhir, game baru, keluar ke menu utama |

- Tidak ada layar kemenangan dini dan tidak ada pilihan melanjutkan sebagai negara pengganti/suksesor (D-105).
- Layar akhir hanya muncul sekali per permainan; bila pemain melanjutkan lalu negaranya dianeksasi atau runtuh, layar game over tetap muncul.

## 7. Kepadatan layar setelah pengelompokan

Pengguna menilai 12 tombol utama terlalu banyak (2026-12-06); kini 5. Yang sudah diselesaikan:

- **Bilah utama 12 → 5 tombol;** 26 tab + 5 layar tunggal → 20 tab; tidak ada tab dua tingkat. Setiap layar paling banyak 5 tab.
- **Penasihat & Otomasi** keluar dari bilah utama, pindah ke tombol Penasihat di HUD; tiap layar tetap punya satu toggle "Serahkan ke penasihat".
- **Ekonomi lama (5 tab)** dilipat menjadi 3 tab (Anggaran & Pajak, Subsidi & Stimulus, Utang & Cadangan) dan Perdagangan masuk sebagai tab Dagang; Subsidi & Stimulus tetap tab sendiri karena isinya 6 tuas berbeda.
- **Masyarakat lama (4 tab) dan Pemerintahan lama (4 tab)** dilipat: Layanan Sosial + Tenaga Kerja + Imigrasi menjadi satu tab (Kesejahteraan & Kerja); Kebijakan + Teknologi & Etika menjadi satu tab; Arah Negara + Pemimpin menjadi satu tab tampilan.
- **Satu "Terapkan" per layar** (dulu 9 tombol Terapkan per tab, kini Negara 1, Ekonomi 1, Militer 1 [hukum rekrutmen, tidak berubah]).
- **Diplomasi:** dua baris tombol-buka ke Perdagangan (perjanjian dagang, sanksi) digabung menjadi satu pintu ke Ekonomi > Dagang.

Yang masih padat dan sarannya:

- **Negara > Kebijakan & Teknologi** berisi banyak kebijakan: tampilkan hanya yang "tersedia", sembunyikan yang tak relevan, urutkan menurut saran penasihat.
- **Dunia** memuat 28 kontrol tetapi kebanyakan tampilan atau tombol-buka; tab Diplomasi dan Organisasi Internasional adalah yang paling aktif.
- **Militer** sebagian besar bisa diotomasi (prioritas produksi, jenderal AI); pemain cukup menentukan hukum rekrutmen, prioritas tiap front, satu kebijakan pendudukan, perang/damai, dan target cadangan.
- Intelijen dan Program AI sengaja dibuat satu halaman sederhana (D-73, D-68).

## 8. Ruang lingkup prototipe (masukan per D-94 / docs/13)

Pengelompokan layar tidak mengubah daftar tuas; hanya menempatkannya ulang.

| Tuas | Prototipe | Keterangan |
|---|---|---|
| Pajak, tingkat anggaran, satu-dua kebijakan sosial | MASUK (masukan konsol) | D-94 |
| Target cadangan rendah/sedang/tinggi (kategori sederhana) | MASUK | D-94 |
| Kepercayaan pemberi pinjaman (hanya keluaran) dan opsi krisis utang | MASUK | D-94, D-68 |
| Hukum rekrutmen, penugasan pasukan ke front, prioritas produksi sederhana | MASUK (sederhana) | D-94 |
| Tarif, perjanjian dagang, sanksi | sebagian (otomatis; tarif/embargo minimal) | D-94 |
| Rotasi pemimpin, Stabilitas, Arah Negara, peringkat kekuatan | keluaran saja | D-94 |
| Respons event global 1–2 | MASUK | D-94 |
| Varian riset, organisasi internasional, intelijen, rantai AI, modifier etnis/agama | DITUNDA | D-94 |
| Penasihat/otomasi (Panel Penasihat di HUD), diplomasi mendalam, kronik panjang, UI | DITUNDA | docs/13 |

Bila pengguna menginginkan pemain manusia di prototipe, tuas yang masuk dipilih dari baris MASUK. Pemain tiruan (bot) dapat memakai daftar yang sama.

## 9. Pertanyaan terbuka

1. (Terjawab 2026-12-06, D-95 DISEPAKATI: pengelompokan 5 tombol, Intelijen di Dunia, dan satu Terapkan per layar disetujui.)
2. (Terjawab 2026-12-06, D-104 DISEPAKATI: granularitas menengah, unit admin-1 kecil digabung; provinsi tidak dikelola satu per satu.)
3. Toggle risiko AI (mati / realistis / fiksi ilmiah) masih pertanyaan terbuka di docs/10 3.8; apakah masuk Game Baru atau Pengaturan?
4. Tingkat kesulitan: tidak ada keputusan; ditambahkan atau tidak? (TETAP TERBUKA setelah D-106.)
5. Kontrol perang manual/otomatis/keduanya (D-36) menentukan isi tab Front & Perang.
6. Daftar casus belli, jenis damai, tangga nuklir (D-35, D-100) belum diperinci.
7. Apakah ada pengaturan "sensitivitas lompat sampai penting" per kategori kejadian? (Sebagian: pengaturan notifikasi dan jeda otomatis per jenis, D-106.)
8. Bahasa UI dan aksesibilitas (ukuran teks, mode buta warna): belum dibahas.
9. (Terjawab 2026-12-06, D-106 DISEPAKATI: peta punya mode peta, bagian 4.5.)
10. Pengaturan sensitivitas lompat per kategori (no. 7): sebagian terjawab oleh pengaturan notifikasi dan jeda otomatis per jenis kejadian (D-106); daftar jenis dan bawaannya belum diperinci.
11. Isi tutorial dan ensiklopedia (sederhana dulu): urutan langkah dan cakupan istilah belum diperinci.
12. Apakah gaya UI berganti lagi di era jauh (dulu D-119: digital, lalu hologram)? Selama belum dijawab, UI tetap Baja & perunggu (D-160).

## 10. Arah seni dan peta hidup (D-160, D-120, D-121, D-125, D-128 sampai D-131, D-136, D-149, D-150, D-154 DISEPAKATI; detail USULAN; gaya atlas D-128/D-129 = wajah zoom jauh menurut D-154)

Murni presentasi: membaca state simulasi, tanpa mekanik baru dan tanpa kontrol baru (tidak ada perubahan di [02-tombol](02-tombol.md)).

### 10.1 Gaya UI: Baja & perunggu (D-160) **[DISEPAKATI]**

- Antarmuka ala game strategi PC: jendela bertumpuk di atas peta, data di kiri, tuas di kanan, dengan grafik dan tabel. Bahannya baja sikat gelap dan perunggu; merah tua hanya untuk tombol yang menjalankan sesuatu.
- Satu gaya sepanjang permainan. Apakah UI berganti gaya lagi di era jauh = pertanyaan terbuka (bagian 9).
- Rincian warna, huruf, gambar, jendela, dan isi tab: [03-gaya-ui](03-gaya-ui.md).
- Riwayat: D-119 (DIGANTI) memakai kertas atlas di era awal, lalu digital sekitar 2100, lalu hologram 2300+, mengikuti tingkat teknologi simulasi.

### 10.2 Peta hidup (D-120) dan peta 2.5D (D-125)

- Peta = geografi bumi nyata, 2.5D (kamera miring: miring lebih saat zoom dekat, hampir tegak saat zoom jauh), dibuat dengan Blender; medan dari data elevasi (DEM) domain publik. SVG hanya untuk simbol unit (ikon UI dan HUD: D-160). Gaya **[DISEPAKATI, D-154]** = peta berkualitas grand strategy modern (tolok ukur minimal Victoria 3; inspirasi genre, bukan salinan), SATU ARAH TETAP sepanjang 500 tahun dengan dua wajah menurut zoom dan transisi halus: zoom dekat-menengah = medan 3D realistis yang sedikit dilukis (bukan foto satelit; mesh dari DEM, material per kelompok tutupan lahan, colormap NASA Blue Marble sebagai tint regional), zoom jauh = ikhtisar bergaya ilustrasi atlas hijau (D-128/D-129); peta hidup penuh (kota khas wilayah dan era, sawah/tambang/pelabuhan/hutan dari data, kapal dan kereta di jalur dagang, asap dan polusi, efek perang dan pembangunan), atmosfer (cuaca, awan, cahaya hangat, AO, color grading; siang penuh D-148), perbatasan halus distance field dengan tint negara kuat di zoom jauh dan memudar saat dekat, tingkat kualitas Tinggi/Sedang/Rendah untuk Android; low-poly hanya LOD zoom jauh. Peta TIDAK digaya ulang per era (menggantikan bagian itu di D-119/D-120/D-125); yang berubah adalah isinya, digerakkan state simulasi, dan HUD memakai satu gaya (10.1).

- Kota menjalar/menyusut mengikuti populasi dan urbanisasi (pinggiran merambat, kota bisa menyatu jadi megapolitan), menyala di malam hari, berasap/aktif bila industri aktif.
- Arsitektur bangunan berganti mengikuti tingkat teknologi negara (bangunan biasa, gedung tinggi, futuristik/menara raksasa), tetap digambar dalam arah visual yang sama menurut zoom (D-154).
- Infrastruktur muncul dari state (jalan, rel, pelabuhan, bendungan, pembangkit, landmark megaproyek); kerusakan perang lalu pembangunan ulang tampak di peta.
- Hutan muncul/menyusut mengikuti tata guna lahan, deforestasi, dan iklim; bergoyang pelan; berubah per musim.
- Landmark: ikon per negara. Negara nyata 2000 memakai landmark nyata yang dikenali (stilisasi); landmark procedural lahir belakangan dari teknologi dan megaproyek emergent; bisa rusak/runtuh karena perang atau bencana dan masuk kronik.
- Siklus siang-malam (D-136, lihat 10.2.4), musim, asap/api di front perang.
- Aset peta per teknologi dan event (D-155 DISEPAKATI): tiap teknologi dan event yang terlihat dari udara punya aset sendiri, sering beranimasi, yang tumbuh dari state (teknologi diriset ditambah kapasitas/stok yang sesuai), bukan skrip; pemetaannya hidup di data. Jaringan (jalan, rel, pelabuhan, bandara) dengan kendaraan bergerak, energi, industri, pedesaan, militer, dan efek event sementara (perang, alam, wabah, krisis, masa depan) mengikuti urutan di [14](../design/14-roadmap.md). Animasi lewat shader/GPU instancing. Hanya presentasi, tanpa kontrol baru.

#### 10.2.1 Palet Atlas Hijau (D-129) **[DISEPAKATI; wajah zoom jauh menurut D-154]**

- Berlaku untuk wajah zoom jauh (peta ikhtisar bergaya ilustrasi, D-154): gaya atlas/tinta, palet hijau: daratan hijau sage/zamrud, hutan hijau tua, laut cetak teal, garis tinta hijau tua, sorotan krem kertas terang; bangunan krem terang bertepi tinta hijau. Menggantikan hanya warna krem/sepia pada D-128 (ditandai DIGANTI di sana). Zoom dekat-menengah memakai medan 3D realistis yang sedikit dilukis (D-154). Gaya HUD/UI diatur terpisah (10.1).

#### 10.2.2 Isi peta mengikuti state simulasi, bukan kalender (D-130) **[DISEPAKATI]**

- Elemen peta muncul hanya bila kondisinya di simulasi terpenuhi: teknologi diriset, infrastruktur terbangun (stok/tingkat), populasi/urbanisasi, ekonomi. Contoh: tanpa riset kereta api selesai, tidak ada rel, sekalipun tahun 2500.
- Berlaku untuk rel, gedung pencakar langit/menara futuristik (teknologi arsitektur), pelabuhan, tanggul laut, bendungan, pembangkit, landmark megaproyek. Hutan mengikuti tata guna lahan; kerusakan perang mengikuti pertempuran nyata. Tidak ada konten ditambah/ditingkatkan oleh tanggal.
- PER NEGARA: dua negara bertetangga bisa tampak sangat berbeda pada tahun yang sama. Kaitan: D-120 (peta hidup), D-128, [09](../design/09-research-tech.md) 3.12 (teknologi membuka konten peta), D-76 (varian).

#### 10.2.3 Landmark procedural dan pilih 1 dari 3 (D-131) **[DISEPAKATI]**

- Landmark masa depan dibangkitkan dari kit bagian (alas, badan, mahkota, ornamen, proporsi) menurut budaya/gaya negara, tingkat teknologi, dan seed; rincian di [12](../design/12-procedural-future.md) 3.19. Landmark nyata 2000 tetap model stilisasi buatan tangan.
- Saat landmark/megaproyek selesai, pemain memilih 1 dari 3 rancangan dengan satu ketukan (pola D-76). Penempatan UI **[USULAN]**: pop-up pilihan kejadian (bagian 6), bukan kontrol permanen baru; tidak ada perubahan di [02-tombol](02-tombol.md). AI memilih lewat mesin keputusan biasa.
#### 10.2.4 Siklus siang–malam otomatis (D-136) **[DISEPAKATI]**

- Peta berganti siang → senja → malam → fajar secara otomatis dan pelan saat waktu berjalan; murni presentasi, tanpa tombol tema dan tanpa kontrol baru (tidak ada perubahan di [02-tombol](02-tombol.md)).
- Riwayat (D-136 sudah direvisi D-148: peta selalu siang penuh): malam tetap gaya atlas hijau (D-128, D-129) tetapi gelap: laut biru tua, daratan hijau gelap dengan kontur tinta samar, lampu kota hangat yang kepadatannya mengikuti ukuran kota, jalan/rel sebagai garis cahaya tipis, pelabuhan terang, pedesaan gelap.
- Lampu MENGIKUTI STATE (D-130): hanya di tempat yang sudah teraliri listrik; kota kekurangan energi atau terkena pemadaman perang tampak redup/gelap; serangan pada pembangkit memadamkan lampu berantai mengikuti jaringan; kota hancur kehilangan lampunya.
- Android: lampu sebagai tekstur emisif yang dibaking + pergantian palet bertahap (murah), selaras D-109, D-125, D-135 prinsip 7. HUD tetap mengikuti 10.1 (tidak ikut siklus kecuali keterbacaan menuntut kontras).

- Render peta HD **[DISEPAKATI, D-149 sampai D-153; dataset akhir D-151 menunggu cek lisensi]**: URP + Linear; detail dari data raster geografi nyata yang dishade di shader dan di-stream sebagai piramida tile, mesh medan LOD, pencahayaan matahari realistis dari DEM + AO di zoom dekat, batas/pantai/sungai sebagai garis overlay bertebal konstan (SDF; kontur dan garis tinta untuk wajah zoom jauh), laut berkedalaman nyata dengan buih pantai dan kilau matahari, props 3D ter-instance, color grading, tingkat kualitas untuk Android (dua wajah menurut zoom, D-154). Blender tetap untuk props dan bake berat. Hanya presentasi.
- Performa: sprite/props batched/instanced, tekstur baked + mesh ringan, tiling/streaming, tekstur terkompresi, level detail menurut zoom, setelan kualitas grafis (Pengaturan > Tampilan & Audio, sudah ada) dapat menurunkan animasi ([03](../design/03-time.md) 3.8).

### 10.3 Sentuhan jiwa (D-121)

- Penasihat berkepribadian sesuai sifat pemimpin saat ini.
- Momen besar (krisis utang, pergantian adidaya, keruntuhan) = halaman kronik sinematik dengan ilustrasi.
- Warna negara konsisten di peta, grafik, dan bendera.
- Audio: musik ambient berevolusi per era; bunyi khas pada "Terapkan" (dulu bunyi segel; disesuaikan dengan D-160). **[USULAN]** untuk detail audio persisnya.
