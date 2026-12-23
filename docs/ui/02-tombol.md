# UI 02 — Tombol dan kontrol dalam permainan

Tujuan: satu file yang mendata SEMUA tombol, sub-tombol (tab), pilihan tingkat, pilihan, dan toggle di layar permainan, dan apa yang terjadi saat tiap kontrol ditekan atau diubah.
Status: Draft — **[USULAN]** mengikuti D-95. Tata letak layar dan jenis kontrol adalah usulan; tiap kontrol diturunkan dari keputusan yang ada (ID di kolom terakhir). Kontrol yang tidak tercakup keputusan mana pun ditandai **[USULAN]** di barisnya. Struktur (5 tombol, Intelijen di dalam Dunia, satu "Terapkan" per layar dengan pratinjau total biaya modal politik) sudah **[DISEPAKATI]** pengguna (2026-12-06, D-95); butir individual bertanda USULAN tetap USULAN. Fitur UI tambahan (mode peta, statistik, perbandingan negara, log kejadian, ensiklopedia, tutorial, autosave/slot save, notifikasi dan jeda otomatis, pencarian negara, peringatan separatisme, perang proksi, seksi koloni antariksa, layar akhir dan game over) sudah **[DISEPAKATI]** ADA (D-105, D-106, 2026-12-06); penempatan dan detail persisnya tetap USULAN. Platform: ANDROID SAJA, UI sentuh sejak awal **[DISEPAKATI]** (D-107); pintasan keyboard dihapus; aturan sentuh rinci **[USULAN]** (D-108, bagian 1.1). Tidak ada rumus atau angka penyetelan.
Terkait: [01-menus](01-menus.md) (daftar menu, tab, HUD, pop-up yang sama; dokumen ini adalah inventaris kontrolnya) · [README](../../README.md) · [Keputusan](../design/01-decisions.md) · [AGENTS](../../AGENTS.md)

Catatan lingkup: UI ini untuk FASE UNITY di ANDROID (D-107); prototipe konsol tanpa UI (D-94). Struktur 5 layar, 20 tab, HUD (dengan tombol Penasihat), dan 5 jenis pop-up persis sama dengan 01-menus. Bila dua dokumen berbeda, 01-menus yang menang dan dokumen ini diperbaiki. Susunan layar terbaru (18 tab, jendela bertumpuk, Semua tuas, Bandingkan; D-160) ada di [03-gaya-ui](03-gaya-ui.md).

## 1. Jenis kontrol (legenda)

| Jenis | Arti | Contoh |
|---|---|---|
| Tombol | aksi sekali klik | Terapkan kebijakan, Nyatakan perang |
| Tombol-buka | membuka layar, tab, atau kartu lain | Bilah menu, ikon notifikasi |
| Pilihan tingkat | tombol tersegmentasi (atau stepper) 3 atau 5 tingkat tanpa slider (D-124); tiap tingkat menampilkan pratinjau efek dan biaya | belanja per kategori: Sangat rendah ... Sangat tinggi |
| Pilihan | dropdown/radio dengan beberapa tingkat kualitatif | rendah / sedang / tinggi |
| Toggle | hidup / mati | Serahkan ke penasihat |
| Kartu pilihan | pop-up berisi 2–3 pilihan dengan konsekuensi terlihat | event, riset selesai |

Aturan umum:

- Setiap kontrol dan setiap angka di dekatnya punya tooltip "kenapa" (D-66, D-57): apa yang diubah, siapa senang/marah, rantai sebabnya.
- Kebijakan = pilih, bayar modal politik, tunggu masa transisi (D-67); tombol **Terapkan** menampilkan biaya modal politik dan lama transisi sebelum diklik. Pilihan tingkat anggaran berlaku langsung setelah Terapkan (D-67).
- **Satu "Terapkan" per layar** (di kaki layar), bukan per tab: mengesahkan semua perubahan berbasis kebijakan di semua tab layar itu sekaligus dengan pratinjau biaya gabungan. Militer sudah hanya punya satu (hukum rekrutmen).
- Tindakan berat atau sulit dibatalkan meminta **dialog konfirmasi** **[USULAN]**: nyatakan perang, eskalasi nuklir, akhiri aliansi, keluar organisasi, default utang, cetak uang, cabut subsidi konsumen, nasionalisasi/privatisasi, larangan ekspor, pasang sanksi.
- Kontrol berulang per kategori (mis. tarif tiap kategori dagang) dihitung SATU baris di inventaris.
- Setiap layar domain punya SATU toggle "Serahkan ke penasihat" (manual / saran / otomatis, D-46, D-73) di kepala layar, yang mencerminkan mode per domain di Panel Penasihat (bagian 6.6).

### 1.1 Aturan sentuh (D-107 DISEPAKATI; rincian D-108 **[USULAN]**)

Target: Android saja, touch-first sejak awal. Di seluruh dokumen ini, "klik" berarti ketuk (tap) dan "hover" tidak ada.

- Orientasi LANDSCAPE **[USULAN]** (peta dunia butuh lebar).
- Lima tombol utama di BILAH BAWAH; panel layar terbuka layar penuh atau setengah layar **[USULAN]**.
- TEKAN-LAMA (long-press) pada kontrol atau angka menampilkan tooltip "kenapa" (menggantikan hover); ketuk biasa tetap menjalankan aksi **[USULAN]**.
- Target sentuh besar untuk tombol dan pilihan tingkat; TANPA slider (D-124): tuas angka berupa tombol tingkat tersegmentasi atau stepper lima langkah **[DISEPAKATI, D-124]**.
- Peta: satu jari menggeser, dua jari cubit untuk zoom, ketuk memilih negara atau provinsi **[USULAN]**.
- Tabel padat menjadi kartu atau daftar yang bisa digulir **[USULAN]**.
- TIDAK ADA pintasan keyboard (dihapus, D-107). Penggantinya: tombol cepat (HUD, bilah bawah, laci "Lainnya") dan gestur (geser, cubit, tekan-lama, tutup panel dengan geser atau tombol kembali Android). Gestur tidak dihitung sebagai kontrol.
- Kepadatan HUD: hanya yang esensial selalu tampak (tanggal, pause/kecepatan, lompat, beberapa indikator kunci, notifikasi); sisanya masuk laci "Lainnya" (bagian 3) **[USULAN]**.

## 2. Tata letak layar **[DIGANTI, lihat [03-gaya-ui](03-gaya-ui.md) bagian 6; D-160]**

Gambar di bawah dipertahankan untuk sejarah. Isi laci "Lainnya" tetap berlaku sampai tempat barunya ditentukan.

```
LANDSCAPE PONSEL (esensial saja di HUD)
+--------------------------------------------------------------------------+
| HUD: Tanggal  [||/>] [Kec] [Lompat] | Uang Stabilitas Kepercayaan | [Ntf] |
|                                     (indikator kunci, ketuk=buka)  [Lainnya]|
+--------------------------------------------------------------------------+
|                                                              | KOLOM     |
|                PETA NEGARA + PROVINSI (D-96)                 | NOTIFIKASI|
|   geser 1 jari · cubit 2 jari · ketuk = pilih negara/provinsi| (ringan,  |
|   tekan-lama = tooltip "kenapa" · [Mode] peta               |  ketuk =  |
|                                                              |  buka)    |
|   +------------------------------------------------------+   |           |
|   | PANEL LAYAR (setengah/penuh layar; tab di atas,      |   |           |
|   | kartu/daftar gulir di tengah, [Terapkan] di kaki)    |   |           |
|   +------------------------------------------------------+   |           |
+--------------------------------------------------------------------------+
| BILAH BAWAH:  [1 Negara] [2 Ekonomi] [3 Militer] [4 Riset] [5 Dunia]     |
+--------------------------------------------------------------------------+
Laci "Lainnya" (geser dari kanan/ketuk [Lainnya]): Penasihat · Statistik ·
Log kejadian · Cari negara · Potret pemimpin & agenda · Menu Jeda
   Pop-up (kartu pilihan) muncul di tengah dan memicu pause otomatis
   Notifikasi mendesak (saran penasihat) memberi lencana di [Ntf] dan [Lainnya]
```

- Bilah tombol utama (5 tombol) di BILAH BAWAH (D-108); panel layar terbuka setengah atau penuh layar dan menutup sebagian peta.
- Tombol/potret Penasihat ada di laci "Lainnya" (bagian HUD), bukan di bilah utama.
- Kolom notifikasi di sisi kanan menumpuk notifikasi ringan; pop-up berpilihan muncul di tengah.
- Statistik, Log kejadian, dan Cari negara ada di laci "Lainnya"; [Mode] di peta memilih mode peta (bagian 7). Panel-panel ini terbuka seperti Panel Penasihat dan bukan layar baru di bilah utama (bilah tetap 5 tombol).

## 3. Tombol HUD (esensial selalu tampak; sisanya di laci "Lainnya")

Di ponsel HUD hanya menampilkan yang esensial **[USULAN, D-108]**: tanggal, pause, kecepatan, lompat, beberapa indikator kunci, notifikasi, dan tombol Lainnya. Kontrol bertanda (L) berada di dalam laci "Lainnya" dan tidak selalu tampak.

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Pause | Tombol / Toggle | jalan / berhenti | berhenti kapan saja; perintah diberikan saat pause dan berlaku tick berikutnya | gratis | docs/03 3.3 |
| Kecepatan | Pilihan | beberapa tingkat dari lambat ke cepat (jumlah tingkat belum ditetapkan) | mengubah laju waktu dunia | gratis | docs/03 3.3 |
| Lompat sampai penting | Tombol | satu klik | jalan cepat sampai kejadian penting (perang, krisis utang, pemimpin baru, kebijakan selesai transisi, riset selesai, saran mendesak, bencana, negara baru) lalu pause otomatis | hanya saat damai; sensitivitas diatur di Pengaturan | D-12 |
| Notifikasi | Tombol-buka | ikon peringatan dengan penghitung | membuka layar terkait (dependensi impor, cadangan menipis, saran penasihat mendesak) | -- | D-78, D-80, D-75 |
| Potret pemimpin (L) | Tombol-buka | -- | membuka Negara > Arah Negara & Pemimpin (sifat, agenda, rotasi) | tampilan saja | D-69 |
| **Tombol Penasihat** (L) (potret/ikon penasihat) | Tombol-buka | -- | membuka Panel Penasihat & Otomasi (bagian 6.6); saran mendesak memberi lencana di Notifikasi dan Lainnya | -- | D-46, D-73; penempatan di HUD **[USULAN]** |
| Indikator Uang/neraca | Tombol-buka | -- | membuka Ekonomi > Anggaran & Pajak | -- | D-75 |
| Indikator Kepercayaan pemberi pinjaman / utang | Tombol-buka | -- | membuka Ekonomi > Utang & Cadangan | -- | D-68 |
| Indikator Stabilitas | Tombol-buka | -- | membuka Negara > Kelompok & Stabilitas | -- | D-70 |
| Indikator Arah Negara | Tombol-buka | -- | membuka Negara > Arah Negara & Pemimpin | -- | D-72 |
| Indikator Peringkat & status kekuatan | Tombol-buka | -- | membuka Dunia > Peringkat & Kronik | -- | D-85 |
| Indikator Modal politik | Tombol-buka | -- | membuka Negara > Kebijakan & Teknologi | -- | D-67 |
| Tombol Menu Jeda (L) | Tombol-buka | -- | membuka Menu Jeda (bagian 4) dan memberhentikan waktu | -- | **[USULAN]** |
| **Statistik** (L) | Tombol-buka | -- | membuka Panel Statistik & Perbandingan (bagian 6.7) | -- | D-106 |
| **Log kejadian** (L) | Tombol-buka | penghitung entri baru | membuka Panel Log Kejadian (bagian 6.8) | -- | D-106 |
| **Cari negara** (L) | Tombol-buka | kolom teks (papan ketik layar) | ketuk dan ketik nama; memilih hasil memusatkan peta dan membuka kartu negara (bagian 7) | -- | D-106 |

| **Lainnya** | Tombol-buka | -- | membuka/menutup laci "Lainnya" berisi kontrol bertanda (L): Penasihat, Statistik, Log kejadian, Cari negara, Potret pemimpin, Menu Jeda; lencana bila ada saran mendesak atau log belum dibaca | -- | D-108 **[USULAN]** |

Tanggal (D-03) hanya tampilan, bukan tombol. Ketuk pada lencana negara/pemimpin memusatkan peta ke negara kita (menggantikan pintasan "kembali ke negara kita"). Total HUD: 17 kontrol (dulu 12; +Penasihat, +Statistik, +Log kejadian, +Cari negara, +Lainnya). Kontrol (L) hanya dipindah ke laci; jumlahnya tidak berkurang.

## 4. Menu Jeda

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Simpan | Tombol | beberapa slot save bernama (slot baru atau timpa) | menyimpan permainan | -- | D-14, D-106 |
| Muat | Tombol-buka | daftar slot, termasuk slot autosave bergilir | memuat save (konfirmasi bila ada progres belum disimpan) | -- | D-14, D-106 |
| Pengaturan | Tombol-buka | Permainan · Tampilan & Audio | membuka pengaturan (sensitivitas lompat, penasihat bawaan, kualitas grafis, volume, bahasa, ukuran teks; autosave dan notifikasi/jeda otomatis di tab Permainan; kontrol baru di bagian 4.1) | -- | docs/03 3.4; sisanya **[USULAN]** |
| Ensiklopedia | Tombol-buka | -- | membuka Bantuan > Ensiklopedia (bagian 6.9) | -- | D-106 |
| Tutorial | Tombol-buka | -- | membuka Bantuan > Tutorial (bagian 6.9) | -- | D-106 |
| Keluar ke menu utama | Tombol | -- | kembali ke Menu Utama (dengan konfirmasi) | -- | **[USULAN]** |

Total Menu Jeda: 6 kontrol (dulu 4; +Ensiklopedia, +Tutorial). Menu Utama punya Bantuan yang sama (Ensiklopedia, Tutorial).

### 4.1 Pengaturan: kontrol baru (D-106)

Pengaturan lama (sensitivitas lompat, penasihat bawaan, kualitas grafis menggantikan resolusi, volume, bahasa, ukuran teks) tetap dihitung di bawah tombol Pengaturan di atas; hanya kontrol baru yang dihitung di sini.

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Autosave | Pilihan | mati / jarang / sedang / sering; jumlah slot bergilir | menyimpan otomatis berkala dan sebelum keputusan besar ke slot bergilir terpisah dari slot manual | -- | D-14, D-106 |
| Notifikasi dan jeda otomatis | Pilihan | per jenis kejadian (perang, krisis utang, pemimpin baru, kebijakan selesai transisi, riset selesai, saran mendesak, bencana, negara baru): jeda otomatis / hanya notifikasi / diam | menentukan kejadian mana yang menghentikan waktu; pop-up berpilihan yang menuntut keputusan selalu menjeda **[USULAN]**; entri yang diam tetap masuk Log Kejadian | -- | D-12, D-106 |

Tab Pengaturan > Kontrol (pintasan keyboard) DIHAPUS (D-107): tab itu hanya berisi pintasan, sehingga autosave dan notifikasi/jeda otomatis tetap di tab Permainan dan Pengaturan kini 2 tab.

Total Pengaturan baru: 2 kontrol (dulu 3; "Ubah pintasan keyboard" dihapus).

### 4.2 Pintasan keyboard: DIHAPUS (D-107)

Android saja, tanpa papan ketik fisik: pintasan keyboard dari D-106 diganti tombol cepat dan gestur, tanpa menambah aksi.

| Dulu (pintasan untuk) | Sekarang |
|---|---|
| pause/lanjut, kecepatan, lompat | tombol HUD yang selalu tampak (bagian 3) |
| lima layar, pindah tab | bilah bawah (bagian 5), tab di panel layar, geser samping antartab **[USULAN]** |
| Penasihat, Statistik, Log, Menu Jeda, Ensiklopedia | laci "Lainnya" dan Menu Jeda |
| cari negara, ganti mode peta, kembali ke negara kita | Cari negara di laci; tombol [Mode] di peta; ketuk lencana negara |
| simpan cepat | Menu Jeda > Simpan; autosave sering (D-109) |
| tutup panel/pop-up | tombol tutup, geser panel ke bawah, atau tombol kembali Android |

## 5. Bilah tombol utama (5 tombol)

Dikelompokkan dari 12 tombol atas permintaan pengguna (2026-12-06). Penasihat & Otomasi tidak lagi di bilah ini (pindah ke HUD, bagian 3).

| Tombol | Jenis | Membuka | Berasal dari | ID |
|---|---|---|---|---|
| 1 Negara | Tombol-buka | layar 1 (5 tab: Ikhtisar · Kelompok & Stabilitas · Kesejahteraan & Kerja · Kebijakan & Teknologi · Arah Negara & Pemimpin) | Ikhtisar Negara + Masyarakat + Pemerintahan | D-95, D-70, D-72 |
| 2 Ekonomi | Tombol-buka | layar 2 (4 tab: Anggaran & Pajak · Subsidi & Stimulus · Utang & Cadangan · Dagang) | Ekonomi + Perdagangan | D-95, D-67, D-78 |
| 3 Militer | Tombol-buka | layar 3 (4 tab: Pasukan & Rekrutmen · Produksi & Stok · Front & Perang · Damai) | Militer (tidak berubah) | D-95, D-32 |
| 4 Riset | Tombol-buka | layar 4 (2 tab: Riset · Program AI) | Riset + Program AI | D-95, D-76, D-68 |
| 5 Dunia | Tombol-buka | layar 5 (5 tab: Diplomasi · Organisasi Internasional · Intelijen · Event & Iklim · Peringkat & Kronik) | Diplomasi + Intelijen + Dunia | D-95, D-73, D-77, D-85 |

Total bilah: 5 kontrol (dulu 12), di bagian BAWAH layar (D-108). Tombol yang sedang menunggu perhatian (saran mendesak, krisis) bisa berkedip **[USULAN]**.

## 6. Kontrol per layar

Kolom tiap tabel: Kontrol | Jenis | Pilihan/rentang (kualitatif) | Apa yang terjadi saat ditekan/diubah | Biaya/syarat | ID. Jumlah kontrol = jumlah baris tabel kontrol. Setiap layar: toggle penasihat di kepala; tombol "Terapkan" di kaki (kecuali Dunia, tanpa kebijakan berbasis modal politik, dan Riset).

### 6.1 Negara (5 tab)

```
Negara
├─ [toggle] Serahkan ke penasihat
├─ Ikhtisar                    (tab bawaan; navigasi)
├─ Kelompok & Stabilitas       (lihat saja)
├─ Kesejahteraan & Kerja       (seksi: Layanan Sosial · Tenaga Kerja · Imigrasi)
├─ Kebijakan & Teknologi
├─ Arah Negara & Pemimpin      (lihat saja)
└─ [Terapkan]                  (kaki layar; satu untuk semua tab)
```

| Kontrol (kepala / kaki) | Jenis | Pilihan | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Serahkan dalam negeri ke penasihat | Toggle | manual / saran / otomatis; Arah Negara TIDAK pernah otomatis | penasihat menyarankan layanan, pensiun saat penuaan memburuk, dan mengurutkan kebijakan menurut saran | -- | D-75, D-46, D-72 |
| Terapkan perubahan | Tombol | -- | mengesahkan semua perubahan kebijakan di tab Kesejahteraan & Kerja dan Kebijakan & Teknologi; status "transisi" lalu "berlaku" | modal politik gabungan, masa transisi (pratinjau sebelum klik) | D-67 |

**Tab Ikhtisar**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Kartu ringkas tiap bidang (Ekonomi, Stabilitas dan kelompok, Utang, Perang, Riset, Event Global) | Tombol-buka | satu kartu per bidang | membuka layar/tab terkait; tekan-lama = tooltip "kenapa" | -- | D-57, D-95 |
| Kartu peringkat dan agenda pemimpin | Tombol-buka | -- | membuka Dunia > Peringkat & Kronik atau Negara > Arah Negara & Pemimpin | -- | D-85, D-69 |
| Peringatan penasihat teratas | Tombol-buka | 3–5 saran | membuka Panel Penasihat pada saran itu | -- | D-46 |
| Peta mini | Tombol-buka | negara / front | klik negara membuka kartu negara (bagian 7); provinsi hanya dilihat di dalam kartu | -- | D-96, D-32, D-102 |
| Kartu Koloni Antariksa (muncul hanya setelah teknologi koloni terbuka) | Tombol-buka | kondisional; tersembunyi sebelum teknologi terbuka | membuka seksi Koloni Antariksa di Ikhtisar | akhir permainan | D-100, D-53 **[USULAN]**, D-106 |
| Daftar koloni dan statusnya (seksi Koloni Antariksa) | Tombol-buka (lihat saja) | tiap koloni: pasokan/kebutuhan, tuntutan otonomi, latensi jaringan | tooltip penyebab; klik membuka kartu koloni; tanpa tuas baru | -- | D-100, D-106 |

**Tab Kelompok & Stabilitas**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Kartu kelompok (Pekerja, Kelas menengah, Elite/bisnis, Militer) | Tombol-buka (lihat saja) | 4 kartu | tooltip kebutuhan teratas dan penyebab puas/kecewa; tanpa tombol aksi (tak ada partai/protes) | -- | D-71, D-69, D-70 |
| Rincian Stabilitas dan modifier aktif | Tombol-buka (lihat saja) | -- | membuka rincian kepuasan x bobot kekuasaan dan modifier bertingkat | -- | D-70 |
| Modifier identitas (etnis/agama) | Tombol-buka (lihat saja) | -- | tooltip efek pada Stabilitas dan integrasi | -- | D-86 |
| Daftar provinsi berisiko (separatisme / perang saudara / keruntuhan) | Tombol-buka (lihat saja) | provinsi berisiko dengan penyebab utama; hanya terisi saat risiko tingkat ekstrem ada | tooltip rantai sebab (D-57); klik memilih provinsi di peta; tanpa tuas | -- | D-70, D-100, D-106 |
| Tampilkan di peta (risiko separatisme) | Tombol | -- | menyalakan mode peta risiko separatisme (bagian 7) | -- | D-106 |

**Tab Kesejahteraan & Kerja**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| **Layanan Sosial** · Kesehatan | Pilihan | gratis universal / asuransi wajib / swasta | biaya anggaran vs kepuasan | modal politik, transisi | D-61 |
| Pendidikan | Pilihan | gratis sampai universitas / sampai SMA / berbayar | efek tertunda puluhan tahun | modal politik, transisi | D-61 |
| Pensiun | Pilihan | negara / tabungan wajib / tidak ada | beban penuaan | modal politik, transisi | D-61, D-75 |
| Kesejahteraan | Pilihan | tunjangan pengangguran / transfer tunai / UBI | UBI muncul hanya ketika teknologi membukanya | modal politik, transisi | D-61, D-43, D-30 |
| **Tenaga Kerja** · Upah minimum | Pilihan | naik / turun / hapus | upah pasar hanya terpengaruh tak langsung | modal politik, transisi | D-60 |
| Hukum perburuhan (PHK, hak mogok, jam kerja) | Pilihan | longgar / sedang / ketat per aspek | produktivitas vs kepuasan Pekerja | modal politik, transisi | D-60 |
| Upah pasar | Tombol-buka (lihat saja) | -- | tooltip penawaran-permintaan tenaga kerja | -- | D-60, D-54 |
| **Imigrasi** · Kebijakan imigrasi | Pilihan tingkat (3, D-124) | Tertutup / Selektif (utamakan terdidik) / Terbuka | arus migran masuk/keluar, tenaga kerja, brain drain, identitas, keamanan; pratinjau efek dan biaya | modal politik, transisi | D-127, D-86 |

Gaji ASN/militer ada di Ekonomi > Anggaran & Pajak, tidak diulang di sini (D-60).

**Tab Kebijakan & Teknologi**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Filter/urut daftar | Pilihan | tersedia / berlaku / transisi; urut saran | menyembunyikan yang tak relevan | -- | **[USULAN]** (01-menus 7) |
| Daftar kebijakan: Kebebasan | Pilihan | per kebijakan: pers, ekspresi, internet, agama, berkumpul | menggeser Arah Negara pelan; kebutuhan Kelas menengah | modal politik, transisi | D-72, docs/07 3.5 |
| Daftar kebijakan: Keamanan | Pilihan | pengawasan, kekuasaan darurat | efektivitas vs pergeseran ke otoriter | modal politik, transisi | D-72, docs/07 3.10 |
| Daftar kebijakan: Lingkungan | Pilihan | batas emisi, pajak karbon, hutan | CO2 global, biaya energi | modal politik, transisi | docs/07 3.5 **[USULAN]** |
| Daftar kebijakan: Peradilan | Pilihan | anti-korupsi, hukuman mati, independensi pengadilan | korupsi, kebebasan | modal politik, transisi | docs/07 3.5 **[USULAN]** |
| Pratinjau dampak | Tombol-buka | -- | menampilkan biaya modal politik, lama transisi, kelompok senang/marah, perkiraan dampak Stabilitas | -- | D-31, D-67 |
| Regulasi teknologi (AI, rekayasa genetika, kloning, augmentasi) | Pilihan | izinkan / batasi / larang per teknologi | manfaat vs kontroversi; penduduk religius lebih terganggu | modal politik, transisi | D-43, D-86, docs/09 3.8 |
| Hak AI / kewarganegaraan robot | Pilihan | muncul setelah teknologi | opsi era akhir | modal politik | docs/07 3.5 **[USULAN]** |

Kebijakan baru dari teknologi muncul otomatis di daftar (D-38, D-30), bukan kontrol baru.

**Tab Arah Negara & Pemimpin**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Spektrum Arah Negara dan modal politik | Tombol-buka (lihat saja) | Demokratis ↔ Otoriter, panah arah | tooltip efek posisi pada bobot kekuasaan, biaya/kecepatan kebijakan | -- | D-72, D-29, D-67 |
| Kartu pemimpin | Tombol-buka (lihat saja) | sifat, agenda, sisa waktu | pemimpin berganti otomatis; pemain tidak memilih/menyingkirkan | -- | D-69 |

Jumlah Negara: kepala 1 + kaki 1 + Ikhtisar 6 + Kelompok 5 + Kesejahteraan 8 + Kebijakan 8 + Arah & Pemimpin 2 = **31** (dulu 27; +2 koloni antariksa, +2 peringatan separatisme, D-106).

### 6.2 Ekonomi (4 tab)

```
Ekonomi
├─ [toggle] Serahkan ke penasihat
├─ Anggaran & Pajak
├─ Subsidi & Stimulus
├─ Utang & Cadangan
├─ Dagang                      (seksi: Tarif & Perjanjian · Sanksi & Larangan Ekspor · Panel Ketergantungan)
└─ [Terapkan]                  (kaki layar; satu untuk semua tab)
```

| Kontrol (kepala / kaki) | Jenis | Pilihan | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Serahkan Ekonomi dan Dagang ke penasihat | Toggle | manual / saran / otomatis | penasihat menyetel tingkat anggaran dan mengurus aturan dagang atas nama pemain; kembali manual kapan saja; mode anggaran dan perdagangan tetap terpisah di Panel Penasihat | -- | D-73, D-46 |
| Terapkan perubahan | Tombol | -- | mengesahkan perubahan pajak, subsidi/stimulus, dan tarif; status "transisi" lalu "berlaku" | modal politik gabungan, masa transisi | D-67 |

**Tab Anggaran & Pajak**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Tingkat belanja per kategori (militer, kesehatan, pendidikan, pensiun/kesejahteraan, infrastruktur, riset, dst.) | Pilihan tingkat | Sangat rendah ... Sangat tinggi per kategori | berlaku langsung; defisit/surplus berubah, indikator utang bergeser | tanpa modal politik; defisit jadi utang otomatis | D-67, D-75, D-68 |
| Gaji ASN | Pilihan | turun / tetap / naik | memotong menghemat tetapi memarahkan ASN | menekan Stabilitas | D-60 |
| Gaji militer | Pilihan | turun / tetap / naik | memotong menghemat tetapi menurunkan efisiensi dan kepuasan Militer | menekan Stabilitas | D-60 |
| Tarif pajak (penghasilan, korporasi, PPN/konsumsi, bea masuk) | Pilihan | turun / tetap / naik per jenis | menyusun perubahan; pratinjau penerimaan dan siapa marah | modal politik, masa transisi | D-60, D-67 |
| Standar mutu nasional | Pilihan | longgar / sedang / ketat | ketat: lantai kualitas naik (barang lebih aman dan awet, reputasi ekspor naik) tetapi harga dan biaya hidup naik; longgar: lebih murah, biaya hidup turun, nilai ekspor turun; kualitas per sektor dipilih pasar otomatis; tooltip "mengapa" | transisi, produsen menyesuaikan bertahap | D-118, D-115, D-66 |

**Tab Subsidi & Stimulus**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Subsidi konsumen (BBM, listrik, pangan) | Toggle | beri / cabut per barang | populer tetapi membengkak; pencabutan bisa menjatuhkan Stabilitas | konfirmasi saat mencabut; beban anggaran | D-62 |
| Subsidi sektor (pertanian, industri, cip, energi terbarukan) | Pilihan | pilih sektor | mendorong sektor | beban anggaran | D-62 |
| Stimulus (proyek/infrastruktur, potong pajak, kredit murah) | Pilihan | aktifkan jenis tertentu | memulihkan resesi; menambah utang, memicu inflasi saat boom | utang naik | D-62, D-75 |
| Penyelamatan bank/perusahaan (bailout) | Tombol | beri / tolak | mencegah penularan; bisa memarahkan rakyat | beban anggaran, konfirmasi | D-62 |
| BUMN / nasionalisasi | Tombol | nasionalisasi / privatisasi | kendali negara vs efisiensi | konfirmasi | D-62 |
| Darurat: pembekuan upah / kontrol harga | Toggle | hidup / mati | menahan inflasi dengan biaya lain | hanya saat krisis atau ekonomi komando | D-60 |

**Tab Utang & Cadangan**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Indikator kepercayaan pemberi pinjaman | Tombol-buka (lihat saja) | satu indikator | membuka tooltip rantai sebab; bunga mengikuti otomatis | tanpa pengelolaan obligasi | D-68, D-63 |
| Terima pinjaman bersyarat | Tombol | -- | dana masuk, syarat diplomatik berlaku | konfirmasi memuat syarat | D-63, D-84 |
| Tolak pinjaman bersyarat | Tombol | -- | tawaran ditutup | -- | D-63 |
| Tujuan surplus | Pilihan | bayar utang / cadangan / dana kekayaan negara | surplus tidak menganggur | hanya saat surplus | D-75 |
| Target cadangan per kategori (pangan, energi, mineral, barang industri, cip, senjata & amunisi) | Pilihan | rendah / sedang / tinggi | tahan embargo dan perang panjang vs mahal; tampil "cukup untuk X bulan" | modal tertahan, bisa usang | D-80, D-65 |

Opsi krisis (penghematan, cetak uang, restrukturisasi, default) TIDAK ada di tab ini; hanya lewat pop-up saat krisis (bagian 8, D-68).

**Tab Dagang**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| **Tarif & Perjanjian** · Tarif per kategori | Pilihan | rendah / sedang / tinggi | lindungi produsen vs harga dan hubungan | modal politik, transisi | D-78, D-60 |
| Usul perjanjian dagang | Tombol | pilih negara | mitra lebih dekat; memengaruhi pilihan pemasok otomatis | negara itu menerima atau menolak | D-78, D-79, D-73 |
| Akhiri perjanjian dagang | Tombol | pilih perjanjian | hubungan memburuk | konfirmasi | D-78 |
| **Sanksi & Larangan Ekspor** · Sanksi/embargo | Tombol | pasang / cabut per negara | memutus rute; membuka rantai cadangan-penjatahan lawan | konfirmasi; hubungan memburuk | D-78, D-80 |
| Larangan ekspor per kategori | Toggle | aktifkan / cabut | amankan pasokan sendiri, merusak hubungan | konfirmasi | D-78 |
| **Panel Ketergantungan** · peringatan | Tombol-buka (lihat saja) | impor/ekspor utama, mitra, neraca | membuka saran penasihat; tak ada kontrol pemasok (D-79) | -- | D-78, D-79 |

Jumlah Ekonomi: kepala 1 + kaki 1 + Anggaran & Pajak 5 + Subsidi & Stimulus 6 + Utang & Cadangan 5 + Dagang 6 = **24**.

### 6.3 Militer (4 tab; isi tidak berubah)

```
Militer
├─ [toggle] Serahkan ke jenderal AI / penasihat
├─ Pasukan & Rekrutmen
├─ Produksi & Stok
├─ Front & Perang
└─ Damai
```

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Serahkan perang ke jenderal AI | Toggle | manual / saran / otomatis | jenderal AI yang sama dengan NPC menjalankan front | -- | D-36 **[USULAN]**, D-46 |
| **Pasukan & Rekrutmen** · Hukum rekrutmen | Pilihan | sukarela / wajib militer / mobilisasi total (hanya saat perang) | mengurangi pekerja pabrik; rekrut lebih lemah dari veteran | modal politik, beban anggaran | D-64 |
| Terapkan hukum rekrutmen | Tombol | -- | mengesahkan | modal politik, transisi | D-67 |
| **Produksi & Stok** · Prioritas produksi (tank, drone, pesawat, kapal, amunisi) | Pilihan | urutan prioritas | ganti lini menurunkan output sementara | -- | D-68, D-64 |
| **Produksi & Stok** · Kualitas produksi per kategori peralatan | Pilihan | massal / standar / unggul (nama kerja) | massal: murah, cepat, bisa dipakai rekrut biasa tetapi lemah dan cepat aus; unggul: sebaliknya, butuh prajurit terlatih; ganti tingkat = alih lini produksi, tidak instan; tooltip "mengapa" | output turun selama transisi, beban anggaran | D-117, D-76, D-65 |
| Peningkatan (perluasan kapasitas, modernisasi, impor, lisensi, ekspor senjata) | Pilihan | pilih jalur | cepat tetapi bergantung (impor bisa diembargo) | beban anggaran | D-64 |
| Kirim pasokan ke sekutu | Tombol | pilih sekutu | sekutu dibantu tanpa ikut perang | stok berkurang | D-81 |
| Target cadangan senjata & amunisi | Tombol-buka | -- | membuka Ekonomi > Utang & Cadangan (satu tempat, tidak diduplikasi) | -- | D-80 |
| **Front & Perang** · Penugasan pasukan ke front | Pilihan tingkat | alokasi per front: Rendah / Normal / Tinggi | kekuatan per front; stok dikuras mingguan | stok tidak boleh habis | D-32, D-34, D-81 |
| Prioritas front | Pilihan | serang / bertahan, per front | pasukan menyebar sendiri ke provinsi perbatasan front; front maju dan merebut provinsi otomatis, tanpa klik provinsi | -- | D-98, D-104 |
| Kebijakan pendudukan | Pilihan | lunak / keras (satu untuk semua provinsi yang diduduki) | biaya, perlawanan, dan hasil dihitung otomatis; tidak ada kontrol per provinsi | -- | D-99, D-104 |
| Kontrol front | Toggle | manual / otomatis, per front atau semua | jenderal AI mengambil alih | -- | D-36 **[USULAN]** |
| Nyatakan perang | Tombol | pilih target dan casus belli | memulai perang; dukungan perang = kepuasan | dialog konfirmasi; daftar casus belli **[USULAN]** | D-34, D-86(g) |
| Eskalasi nuklir | Tombol | tangga eskalasi bertahap | risiko global tertinggi | dialog konfirmasi berlapis | D-35 **[USULAN]** |
| **Damai** · Usulkan damai / gencatan | Tombol | jenis damai (aneksasi, kemerdekaan, reparasi) dengan pemilihan provinsi bernama yang dipindahkan (mencentang di peta, opsional) | memindahkan provinsi bernama (bersama pangsa penduduk/sumber dayanya) | lawan menerima atau menolak | D-35, D-100, D-102, D-104 |
| Minta provinsi yang diduduki | Tombol | bawaan satu klik | mengisi syarat damai dengan semua provinsi yang kita duduki | -- | D-100, D-104 |
| Terima / tolak tawaran damai | Tombol | terima / tolak | mengakhiri atau melanjutkan perang | konfirmasi | D-35 **[USULAN]** |

Amunisi habis = tidak bisa bertempur; bahan bakar habis = tidak bisa bergerak (D-87, D-81); pengepungan (provinsi terputus dari suplai) tanpa tombol (D-98); Front & Perang menampilkan front sebagai himpunan provinsi perbatasan hanya untuk dilihat; tidak ada kontrol manajemen per provinsi (D-102, D-104). Jumlah Militer: **17** (13 + Prioritas front + Kebijakan pendudukan + Minta provinsi yang diduduki + Kualitas produksi).

### 6.4 Riset (2 tab)

```
Riset
├─ [toggle] Serahkan ke penasihat
├─ Riset
│   ├─ Pilihan tingkat anggaran riset
│   ├─ Fokus cabang
│   └─ Teknologi berisiko / arah rancangan
└─ Program AI
    ├─ Pendanaan
    ├─ Bangun kapasitas
    └─ Sewa komputasi
```

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Serahkan Riset dan Program AI ke penasihat | Toggle | manual / saran / otomatis | penasihat memilih cabang dan menyetel pendanaan AI; arah rancangan tetap pop-up ke pemain | -- | docs/11 3.9 **[USULAN]**, D-46 |
| **Riset** · Anggaran riset | Pilihan tingkat | Sangat rendah ... Sangat tinggi | laju riset; tuas yang sama dengan Ekonomi > Anggaran & Pajak | beban anggaran | D-67 |
| Fokus cabang (militer, energi, AI, pertanian, kedokteran, dst.) | Pilihan | pilih cabang | mengarahkan riset | -- | D-38; pemilihan cabang **[USULAN]** |
| Tinjau teknologi berisiko | Tombol-buka | -- | membuka Negara > Kebijakan & Teknologi | -- | D-86, docs/09 3.8 |
| Buka lagi pilihan arah rancangan yang tertunda | Tombol-buka | -- | membuka kartu riset selesai yang belum dipilih | -- | D-76 **[USULAN]** |
| **Program AI** · Pendanaan program AI | Pilihan tingkat | Sangat rendah ... Sangat tinggi | memajukan kapasitas AI | beban anggaran | D-68 |
| Bangun kapasitas | Pilihan | pusat data / fab sendiri | cip impor lebih murah tetapi bisa diembargo; fab sendiri mahal tetapi mandiri | air pendingin, listrik, anggaran | D-68, D-74 |
| Sewa komputasi dari negara lain | Toggle | ya / tidak | cepat tetapi ketergantungan bisa diputus | hubungan baik | D-74 |

Regulasi AI ada di Negara > Kebijakan & Teknologi (D-43). Setelah 2500 (bila pemain melanjutkan setelah layar akhir) pohon teknologi sudah habis: kontrol Riset ditampilkan dengan keterangan itu dan tidak menghasilkan teknologi baru (D-105); tidak ada kontrol baru. Tingkat riset dan sumbu riset (D-132) serta pembatas SDM (D-133) tidak menambah kontrol: pemain hanya memakai Anggaran riset, tuas anggaran pendidikan yang sudah ada, dan pilihan arah rancangan. Jumlah Riset: kepala 1 + Riset 4 + Program AI 3 = **8**.

### 6.5 Dunia (5 tab)

```
Dunia
├─ [toggle] Serahkan diplomasi rutin ke penasihat
├─ Diplomasi
├─ Organisasi Internasional
├─ Intelijen
├─ Event & Iklim              (lihat saja; seksi Event Global · Iklim)
└─ Peringkat & Kronik         (lihat saja; seksi Peringkat Kekuatan · Kronik & Skor Warisan)
```

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Serahkan diplomasi rutin ke penasihat | Toggle | manual / saran / otomatis; perang dan aliansi sebaiknya tetap manual | penasihat mengurus aksi rutin | -- | D-46, D-73 **[USULAN]** untuk batas |

**Tab Diplomasi**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Daftar negara + skor hubungan | Tombol-buka | pilih negara | membuka kartu negara; tooltip penyebab skor | -- | D-73 |
| Ajak aliansi | Tombol | pilih negara | jaminan pertahanan; bisa menyeret perang | negara menerima; hubungan baik | D-73, D-84 |
| Akhiri aliansi | Tombol | pilih aliansi | hubungan memburuk | dialog konfirmasi | D-73, D-84 |
| Perjanjian dagang dan sanksi | Tombol-buka | -- | satu pintu ke Ekonomi > Dagang (Tarif & Perjanjian; Sanksi) | -- | D-73, D-78 |
| Ancaman | Tombol | pilih negara | menekan negara lain, memburukkan hubungan | konfirmasi | D-73 |
| Bantuan | Tombol | pilih negara | memperbaiki hubungan | beban anggaran | D-73 |
| Pinjaman bersyarat | Tombol | pilih negara | utang sebagai senjata diplomasi | dana keluar | D-63 |
| Tagih utang | Tombol | pilih negara | menekan negara berutang | hubungan memburuk | D-63 |
| Perang proksi | Tombol | pilih pihak penerima dalam suatu perang; jenis dukungan: senjata / pasokan / sukarelawan | memindahkan stok ke pihak itu tanpa ikut perang; risiko eskalasi dan reaksi pihak lawan; juga tersedia di kartu negara | stok/dana berkurang, dialog konfirmasi, hubungan dengan pihak lawan memburuk | docs/08 3.11, D-81, D-106 |

**Tab Organisasi Internasional** (nama asli di 2000, generik setelahnya; D-88)

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Gabung | Tombol | per organisasi | bonus dagang, jaminan pertahanan | biaya kedaulatan | D-84 |
| Keluar organisasi | Tombol | per organisasi | kehilangan manfaat, hubungan berubah | dialog konfirmasi | D-84 |
| Usul resolusi atau sanksi | Tombol | ajukan; anggota memilih otomatis | pengaruh sesuai ekonomi, kontribusi, kekuatan | pengaruh | D-84 |
| Iuran / sumbangan dana | Pilihan | turun / tetap / naik | pengaruh dan respons event global | beban anggaran | D-84 |
| Dirikan organisasi baru | Tombol | undang negara | blok baru | negara menerima | D-84 |
| Kerja sama event global | Toggle | ikut / tidak | gabung respons bersama; penumpang gratis | beban anggaran | D-77, D-84 |

**Tab Intelijen** (satu halaman sederhana; tanpa mengelola mata-mata satu per satu, D-73; espionase ditunda di prototipe, D-94)

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Pilih negara target | Pilihan | daftar negara | menentukan sasaran operasi | jumlah target belum diputuskan **[USULAN]** | D-73 |
| Jalankan operasi: Curi teknologi | Tombol | -- | mendapat varian lawan, mungkin terdegradasi | risiko ketahuan, biaya; konfirmasi **[USULAN]** | D-73, D-76 |
| Jalankan operasi: Sabotase | Tombol | -- | merusak stok/fasilitas lawan | risiko ketahuan, hubungan | D-73 |
| Jalankan operasi: Propaganda | Tombol | -- | memengaruhi hubungan/Stabilitas lawan | risiko ketahuan | D-73 |
| Deteksi persiapan lawan | Tombol-buka (lihat saja) | penimbunan amunisi/bahan bakar | tooltip dan peringatan | -- | D-81 |

**Tab Event & Iklim**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| **Event Global** · Daftar event aktif | Tombol-buka | 7 jenis, fase awal/puncak/pemulihan | membuka detail paparan, kerentanan, kapasitas respons | -- | D-77 |
| Respons / kerja sama | Tombol-buka | -- | membuka kartu respons atau tab Organisasi Internasional | sesuai pilihan | D-77, D-84 |
| **Iklim** · Kebijakan emisi | Tombol-buka | -- | membuka Negara > Kebijakan & Teknologi (Lingkungan) | -- | D-49 **[USULAN]**, D-100 |

**Tab Peringkat & Kronik**

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| **Peringkat Kekuatan** · Pilih kategori | Pilihan | keseluruhan / ekonomi / militer / teknologi / pengaruh / stabilitas / populasi | mengganti urutan tampilan | -- | D-85 |
| Grafik sejarah adidaya | Pilihan | per dekade | menelusuri siapa adidaya | -- | D-85 |
| **Kronik & Skor Warisan** · Kronik per era | Tombol-buka | era | membuka kronik otomatis | -- | D-52 **[USULAN]**, D-85 |
| Skor warisan dan tujuan era | Tombol-buka | -- | membuka rincian skor | -- | D-73, D-85 |

Jumlah Dunia: kepala 1 + Diplomasi 9 + Organisasi 6 + Intelijen 5 + Event & Iklim 3 + Peringkat & Kronik 4 = **28** (dulu 27; +Perang proksi, D-106). Kronik dan skor warisan yang sama tampil di layar akhir dan game over (bagian 6.10).

### 6.6 Panel Penasihat & Otomasi (dibuka dari tombol Penasihat di HUD)

```
Panel Penasihat & Otomasi
├─ Daftar saran (Terima · Tolak · Biarkan)
├─ Per domain: manual / saran / otomatis
├─ Serahkan urusan dalam negeri
├─ Preferensi otomasi
└─ Jejak keputusan
```

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Mode per domain (anggaran, perdagangan, perang, riset, diplomasi rutin) | Pilihan | manual / saran / otomatis | domain dikendalikan penasihat atas nama pemain; sinkron dengan toggle di kepala tiap layar | -- | D-46, D-73, D-36 |
| Serahkan seluruh urusan dalam negeri | Toggle | hidup / mati | pemain fokus ke luar negeri; tersedia akhir permainan | konfirmasi | D-73 |
| Preferensi otomasi | Pilihan | mis. hemat / seimbang / tumbuh | arah keputusan otomatis | -- | docs/11 3.9 **[USULAN]** |
| Terima / tolak / biarkan saran | Tombol | tiga tombol per saran | terima = jalankan; tolak/biarkan = buang atau tunda | -- | docs/11 3.9 **[USULAN]** |
| Jejak keputusan | Tombol-buka | -- | menampilkan "mengapa aktor ini melakukan itu" | -- | docs/11 3.9, D-46 |

Jumlah Panel Penasihat: **5**.

### 6.7 Panel Statistik & Perbandingan (dibuka dari tombol Statistik di HUD atau Bandingkan di kartu negara; D-106)

Hanya tampilan atas data yang sudah dicatat tier tahunan; tidak ada mekanik baru.

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Pilih indikator | Pilihan | PDB/output, utang, Stabilitas, populasi, peringkat, dan sejenisnya | mengganti grafik; tooltip "mengapa" pada titik grafik (D-57) | -- | D-106 |
| Rentang waktu | Pilihan | dekade / abad / seluruh permainan | mengubah rentang sumbu waktu | -- | D-106 |
| Negara pembanding | Pilihan | tambah/ganti negara (dengan pencarian) | menambah garis atau kolom pembanding | -- | D-106 |
| Mode tampilan | Pilihan | grafik / tabel berdampingan | beralih antara grafik waktu dan perbandingan sisi-ke-sisi | -- | D-106 |

Jumlah Panel Statistik & Perbandingan: **4**.

### 6.8 Panel Log Kejadian (dibuka dari tombol Log kejadian di HUD; D-106)

Daftar operasional "apa yang terjadi selagi waktu dipercepat"; berbeda dari Kronik (buku sejarah permanen, Dunia > Peringkat & Kronik).

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Filter kategori | Pilihan | perang / ekonomi / politik / riset / dunia dan event / lainnya | menyaring entri | -- | D-106 |
| Hanya sejak terakhir dilihat | Toggle | hidup / mati | menampilkan entri yang belum dibaca | -- | D-106 |
| Buka entri | Tombol-buka | klik satu entri | membuka layar/tab terkait kejadian itu | -- | D-106 |

Jumlah Panel Log Kejadian: **3**.

### 6.9 Bantuan: Ensiklopedia dan Tutorial (dari Menu Utama dan Menu Jeda; sederhana dulu; D-106)

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Cari istilah | Pilihan | kolom pencarian | membuka entri ensiklopedia/glosarium (istilah di tooltip juga dapat diklik) | -- | D-106 |
| Kategori ensiklopedia | Pilihan | ekonomi / masyarakat / politik / perang / riset / antarmuka | menyaring daftar istilah | -- | D-106 |
| Mulai / ulangi tutorial | Tombol | -- | menjalankan urutan petunjuk pendek; dapat diulang kapan saja | -- | D-106 |
| Petunjuk tutorial | Toggle | hidup / mati (lewati) | menampilkan atau menyembunyikan petunjuk saat bermain | -- | D-106 |

Jumlah Bantuan: **4**.

### 6.10 Layar akhir dan layar game over (D-105; tata letak USULAN)

Layar akhir muncul saat tahun 2500 tercapai; layar game over muncul bila negara pemain dianeksasi atau runtuh. Tidak ada layar kemenangan dini dan tidak ada pilihan berpindah ke negara pengganti.

| Layar | Kontrol | Jenis | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Layar akhir (2500) | Lanjutkan bermain | Tombol | menutup layar dan melanjutkan permainan; tidak ada riset baru karena pohon teknologi habis | hanya sekali muncul per permainan | D-105 |
| | Buka kronik | Tombol-buka | membuka kronik lengkap permainan ini | -- | D-105, D-52 **[USULAN]** |
| | Buka skor warisan dan peringkat | Tombol-buka | membuka rincian skor warisan dan posisi negara pemain dalam peringkat kekuatan | -- | D-105, D-85 |
| | Game baru | Tombol | membuka Menu Utama > Game Baru | konfirmasi | D-105 |
| | Keluar ke menu utama | Tombol | kembali ke Menu Utama | konfirmasi | D-105 |
| Layar game over | Buka kronik | Tombol-buka | membuka kronik sampai saat negara hilang, termasuk rantai sebab akhir | -- | D-105 |
| | Buka skor warisan | Tombol-buka | membuka skor warisan sampai saat itu | -- | D-105, D-85 |
| | Muat save terakhir | Tombol-buka | membuka daftar slot (termasuk autosave) untuk dimuat | -- | D-105, D-106 |
| | Game baru | Tombol | membuka Menu Utama > Game Baru | konfirmasi | D-105 |
| | Keluar ke menu utama | Tombol | kembali ke Menu Utama | konfirmasi | D-105 |

Jumlah layar akhir: akhir 5 + game over 5 = **10**.

## 7. Interaksi peta

Peta memilih negara dan provinsi (hanya melihat) dan menampilkan front sebagai himpunan provinsi perbatasan **[DISEPAKATI, D-102]**; tidak ada gerak pasukan antarprovinsi (D-32, D-96).

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Klik negara (atau provinsi) | Tombol-buka | negara mana pun; provinsi dipilih di kartu negara dan menampilkan pemilik, pengendali, dan atribut provinsi (tanpa tuas) | membuka kartu negara (di bawah) | -- | D-96, D-102, D-104 |
| Klik garis front | Tombol-buka | front aktif | membuka Militer > Front & Perang pada front itu | -- | D-32 |
| Mode peta | Pilihan | politik / hubungan / ekonomi / stabilitas / front perang / iklim / etnis-agama / pendudukan / risiko separatisme | mewarnai peta dengan data yang sudah ada; satu mode aktif; ketuk untuk berganti | -- | D-106 (menggantikan "lapisan data" USULAN) |

**Kartu negara** (muncul saat klik negara; menampilkan skor hubungan dengan tooltip penyebab):

| Kontrol | Jenis | Pilihan/rentang | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Diplomasi | Tombol-buka | -- | Dunia > Diplomasi untuk negara itu | -- | D-73 |
| Dagang | Tombol-buka | -- | Ekonomi > Dagang (Tarif & Perjanjian) untuk negara itu | -- | D-78 |
| Intelijen | Tombol-buka | -- | Dunia > Intelijen dengan negara itu sebagai target | -- | D-73 |
| Perang | Tombol | -- | membuka dialog Nyatakan perang (target dan casus belli) | konfirmasi | D-34 |
| Usulkan damai | Tombol | -- | hanya saat sedang berperang; membuka Militer > Damai | lawan menerima atau menolak | D-35 **[USULAN]** |
| Bantuan | Tombol | -- | aksi cepat bantuan | beban anggaran | D-73 |
| Kirim pasokan | Tombol | -- | hanya untuk sekutu | stok berkurang | D-81 |
| Perang proksi | Tombol | -- | jalan pintas ke aksi Dunia > Diplomasi > Perang proksi; hanya bila negara itu terlibat perang | stok/dana berkurang, konfirmasi | docs/08 3.11, D-106 |
| Bandingkan | Tombol-buka | -- | membuka Panel Statistik & Perbandingan dengan negara itu sebagai pembanding (bagian 6.7) | -- | D-106 |

Jumlah peta 3 + kartu negara 9 = **12** (dulu 10; +Perang proksi, +Bandingkan; "Lapisan data peta" diganti "Mode peta" tanpa menambah jumlah). Pencarian negara ada di HUD (bagian 3).

## 8. Pop-up (5 jenis)

Pop-up berpilihan selalu memicu pause otomatis (D-12); notifikasi ringan mengikuti Pengaturan notifikasi dan jeda otomatis (bagian 4.1, D-106). Angka "maksimum" = jumlah pilihan paling banyak.

Pop-up event memuat ilustrasi SVG beranimasi (D-138, tanpa kontrol); tiap kartu pilihan menampilkan tooltip efek dan durasi (sentuh-tahan, D-108). Kartu usulan diplomatik AI (terima/tolak, D-139) memakai pop-up/layar Diplomasi yang ada; tidak ada kontrol permanen baru.

| Jenis | Kontrol | Jenis kontrol | Apa yang terjadi | Biaya/syarat | ID |
|---|---|---|---|---|---|
| Event 2–3 pilihan | Kartu pilihan A / B / (C) | Kartu pilihan (maks 3) | menjalankan konsekuensi yang terlihat di kartu; tak ada pilihan yang selalu terbaik | sesuai kartu | D-73, D-54, D-65 |
| Krisis utang | Penghematan | Kartu pilihan | memotong belanja, menekan Stabilitas | hanya saat krisis | D-68, D-63 |
| | Cetak uang | Kartu pilihan | menyelamatkan sementara, inflasi | hanya saat krisis; konfirmasi | D-68 |
| | Restrukturisasi | Kartu pilihan | utang dijadwal ulang, kepercayaan terdampak | hanya saat krisis | D-68, D-63 |
| | Default | Kartu pilihan | utang dihapus, kepercayaan hancur | hanya saat krisis; dialog konfirmasi | D-68, D-63 |
| Riset selesai | Arah rancangan A / B / (C) | Kartu pilihan (2–3, satu klik) | menetapkan varian unik negara dengan kuirk acak kecil | tak ada varian selalu terbaik | D-76, D-65 |
| Event global | Respons A / B | Kartu pilihan | respons nasional pada fase aktif | sesuai kartu | D-77 |
| | Kerja sama global | Toggle / Tombol | gabung respons bersama (vaksin, iklim) | beban anggaran | D-77, D-84 |
| | Abaikan / tunda | Tombol | lanjut tanpa respons tambahan | dampak penuh | D-77 **[USULAN]** |
| Notifikasi ringan | Buka layar terkait | Tombol-buka | mengarah ke pemimpin baru, kebijakan selesai, peringatan, negara baru, perang dinyatakan | -- | D-69, D-67, D-78, D-80, D-48 |
| | Tutup | Tombol | menutup tanpa pilihan | -- | D-73 |

Jumlah pop-up (hitung maksimum): event 3 + krisis 4 + riset 3 + global 4 (A, B, kerja sama, abaikan) + notifikasi 2 = **16**.

## 9. Ringkasan jumlah kontrol

| Bagian | Kontrol | Sebelum D-106 |
|---|---|---|
| HUD | 17 | 13 |
| Menu Jeda | 6 | 4 |
| Pengaturan (kontrol baru, 4.1) | 2 | 0 |
| Bilah tombol utama | 5 | 5 |
| Panel Penasihat & Otomasi | 5 | 5 |
| Panel Statistik & Perbandingan | 4 | 0 |
| Panel Log Kejadian | 3 | 0 |
| Bantuan (Ensiklopedia & Tutorial) | 4 | 0 |
| 1 Negara | 31 | 27 |
| 2 Ekonomi | 24 | 23 |
| 3 Militer | 17 | 16 |
| 4 Riset | 8 | 8 |
| 5 Dunia | 28 | 27 |
| Peta + kartu negara | 12 | 10 |
| Pop-up (maksimum) | 16 | 16 |
| Layar akhir + game over | 10 | 0 |
| **Total** | **192** | **155** |

Subtotal 5 layar = 108 kontrol (Negara 31 + Ekonomi 24 + Militer 17 + Riset 8 + Dunia 28; sebelum D-106: 101). Banyak di antaranya "lihat saja" (tombol info) atau tombol-buka, bukan tuas. Nilai 192 = 155 + 36 (D-106) − 1 + 1 (D-107: "Ubah pintasan keyboard" dihapus, tombol "Lainnya" ditambah). Nilai 155 sendiri berasal dari 167 (12 menu lama) − 7 (bilah 12 → 5) + 1 (tombol Penasihat di HUD) − 10 (penggabungan di bawah) + 3 (D-104: Prioritas front, Kebijakan pendudukan, Minta provinsi yang diduduki) + 1 (D-117: Kualitas produksi). Tambahan D-106 semula 36 (HUD +3, Menu Jeda +2, Pengaturan baru +3, Negara +4, Dunia +1, Peta dan kartu negara +2, Panel Statistik 4, Panel Log 3, Bantuan 4, Layar akhir dan game over 10); setelah D-107: HUD +1 (Lainnya) dan Pengaturan baru −1 (pintasan), jadi netto tetap 36 (total 191 dengan D-117; +1 Standar mutu nasional, D-118, jadi 192). Pintasan keyboard sudah tidak ada (4.2); gestur tidak dihitung. Bilah utama tetap 5 tombol dan jumlah tab tetap 20.

Daftar penggabungan kontrol yang menurunkan jumlah (tuas tidak ada yang dihapus; hanya baris duplikat dilebur):

| Layar | Penggabungan | Selisih |
|---|---|---|
| Negara | toggle penasihat Masyarakat + Pemerintahan menjadi satu toggle layar | −1 |
| Negara | 5 tombol Terapkan (layanan, tenaga kerja, imigrasi, kebijakan, teknologi) menjadi satu "Terapkan perubahan" | −4 |
| Ekonomi | toggle penasihat Ekonomi + Perdagangan menjadi satu | −1 |
| Ekonomi | 3 tombol Terapkan (pajak, subsidi, tarif) menjadi satu | −2 |
| Riset | toggle penasihat Riset + Program AI menjadi satu | −1 |
| Dunia | baris "Perjanjian dagang" + "Sanksi" di Diplomasi (hanya tombol-buka ke Perdagangan) menjadi satu pintu ke Ekonomi > Dagang | −1 |
| **Total** | | **−10** |

Kepadatan setelah pengelompokan (selaras 01-menus bagian 7):

| Layar | Kontrol | Tab | Catatan |
|---|---|---|---|
| Negara | 31 | 5 | Kebijakan & Teknologi paling padat: tampilkan hanya kebijakan "tersedia", urut saran penasihat |
| Dunia | 28 | 5 | banyak lihat saja; tab Diplomasi dan Organisasi yang aktif; sembunyikan aksi tak relevan di kartu negara |
| Ekonomi | 24 | 4 | tab Subsidi & Stimulus 6 kontrol; penasihat mengurus anggaran |
| Militer | 16 | 4 | prioritas produksi dan penugasan front bisa diserahkan ke jenderal AI |
| Riset | 8 | 2 | ringan |

## 10. Pertanyaan terbuka

1. (Terjawab 2026-12-06, D-95 DISEPAKATI: 5 layar, Intelijen di Dunia, satu Terapkan per layar dengan pratinjau biaya gabungan.)
2. (Terjawab 2026-12-06, D-104 DISEPAKATI: granularitas menengah; provinsi tidak dikelola satu per satu.)
3. Jumlah tingkat kecepatan (konsep saja, belum ditetapkan)?
4. Kontrol perang manual/otomatis/keduanya (D-36) menentukan isi Front & Perang.
5. Daftar casus belli, jenis damai, tangga nuklir (D-35, D-100) belum diperinci.
6. Daftar lengkap dialog konfirmasi dan apakah pemain bisa mematikannya.
7. (Terjawab sebagai USULAN, D-108: bilah di bawah; panel setengah atau penuh layar.) Apakah peta tetap tampak sebagian saat panel layar terbuka (usulan: ya pada panel setengah layar).
8. (Terjawab 2026-12-06, D-106 DISEPAKATI: peta punya mode peta, bagian 7.)
9. Apakah ada tombol "batalkan transisi kebijakan" (tidak ada dasar keputusan; tidak ditambahkan).
10. (Pintasan keyboard: dihapus, D-107.) Aksesibilitas: belum dibahas (ukuran teks dan target sentuh besar sudah ada di bagian 1.1).
13. (Terjawab D-110, DISEPAKATI 2026-12-06: target minimum perangkat kelas menengah; HP kelas bawah bukan target.) Spesifikasi minimum perangkat Android.
11. Tingkat kesulitan: TETAP TERBUKA (ditambahkan atau tidak?).
12. Isi tutorial, ensiklopedia, dan daftar jenis kejadian untuk jeda otomatis belum diperinci.
