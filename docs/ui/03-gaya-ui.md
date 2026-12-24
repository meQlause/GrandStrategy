# UI 03 — Gaya UI dan panduan pengerjaan

Tujuan: panduan lengkap untuk membangun UI baru "Baja & perunggu" di Unity, dari gambar sampai pembagian kerja. Orang yang belum pernah ikut membahasnya bisa mulai Bagian 1 hanya dari dokumen ini.
Status: Gaya, susunan jendela, dan 18 tab **[DISEPAKATI]** (D-160, 2026-12-23). Cara menulis kodenya **[USULAN]**: boleh diganti asal hasilnya sama. Belum ada bagian yang dibangun di Unity, dan impor gambarnya belum dicoba di Unity.
Terkait: [Menu](01-menus.md) · [Tombol](02-tombol.md) · [Keputusan](../design/01-decisions.md) · [Standar koding](../../CODING_STANDARDS.md) · [AGENTS](../../AGENTS.md)

Dokumen ini menang untuk TAMPILAN dan susunan layar. Untuk arti tiap tuas dan aturan main, [01-menus](01-menus.md) tetap yang menang. Angka di sini adalah ukuran tampilan, bukan angka penyetelan simulasi. Semua angka negara di gambar contoh hanya karangan.

## 1. Arah

- Antarmuka ala game strategi PC: jendela bertumpuk di atas peta, data di kiri, tuas di kanan, tabel rapat, dan banyak grafik. Bukan tampilan kartu ala game ponsel.
- Bahan: baja sikat gelap, bingkai perunggu, merah tua hanya untuk tombol yang menjalankan sesuatu. Tidak ada kertas, tinta, atau segel lilin.
- Peta tetap cerah (D-156) dan selalu terlihat di belakang jendela.
- Target tetap Android (D-107). "Layar lebar" di dokumen ini berarti tablet, emulator, dan Game view di editor. "Ponsel" berarti ponsel mendatar.
- Gaya ini satu bahan sepanjang permainan. Apakah tampilannya berganti lagi di era jauh **belum diputuskan** (bagian 12).

![Layar lebar dengan jendela Ekonomi dan Kenapa](gambar/pc-susunan.webp)

Mockup interaktifnya dipegang pengguna dengan nama "Rancangan UI GrandStrategy". Gambar di folder [gambar](gambar/) diambil dari sana.

## 2. Satuan ukuran

Semua ukuran di bawah memakai **satuan rancangan**: layar lebar 1440×810, ponsel 880×406. Jangan menyalin angkanya langsung ke `RectTransform`, karena canvas game memakai acuan 1920×1080 dengan match 0.5.

```
s_lebar  = min(lebarSafeRoot / 1440, tinggiSafeRoot / 810)
s_ponsel = min(lebarSafeRoot / 880,  tinggiSafeRoot / 406)
ukuran di canvas = ukuran rancangan × s
```

- `lebarSafeRoot` dan `tinggiSafeRoot` adalah `rect` milik SafeRoot dalam satuan canvas, dibaca setelah layout pertama. Di 1920×1080, s_lebar = 1,333. Di ponsel 2400×1080, s_ponsel kira-kira 2,38.
- Pilih susunan ponsel bila tinggi layar di bawah 600 dp: `Screen.height / (Screen.dpi / 160)`. Bila `Screen.dpi` nol, pakai susunan lebar. Taruh ambang 600 di `ui_touch.json`.
- Mencoba ponsel di editor: pakai Device Simulator, karena Game view biasa melaporkan dpi monitor.
- Ukuran huruf dibulatkan setelah dikali s.

## 3. Warna

| Nama | Nilai | Dipakai untuk |
|---|---|---|
| panel | #2b2e31 | Warna dasar panel (sudah ada di `bahan_baja`) |
| ceruk | #16191b | Kotak cekung: grafik, tabel, angka ringkas |
| ceruk tepi | #0b0d0e | Tepi ceruk, alur batang, takik kosong |
| baja terang | #4b5054 | Permukaan yang menonjol |
| garis | #45494c | Garis pemisah |
| perunggu | #c49c60 | Bingkai, ikon biasa |
| perunggu terang | #e6c48c | Judul bagian, ikon dan tab terpilih, label Baru |
| perunggu isi | #b98a48 | Takik terisi, garis kecil |
| pilihan | #4a3d28 | Latar baris yang dipilih atau diubah |
| merah tombol | #8f271d | Terapkan dan Terima saja |
| merah ubahan | #c9452f | Takik dan pilihan yang belum diterapkan |
| teks | #ece8df | Tulisan utama |
| teks redup | #b3b2ad | Keterangan, kepala tabel |
| naik | #8fcf7a | Perubahan yang baik |
| turun | #f08a72 | Perubahan yang buruk |

- Warna grafik, urutannya tetap: #4f93d6, #d9772f, #2fa58a, #b06bc4, #b8922a. Sudah diuji untuk buta warna di atas ceruk. Lebih dari lima seri: gabung jadi "Lainnya" atau pecah grafiknya. Warna mengikuti negara atau barangnya, bukan urutan peringkatnya.
- Naik dan turun selalu disertai tanda panah, jadi tidak bergantung pada warna. Utang dan pengangguran dibalik: turun itu baik.
- Garis pemisah baris: satu garis hitam 50%, di bawahnya garis putih 7%. Ini yang membuat permukaannya terasa seperti logam.

## 4. Huruf

| Peran | Huruf | Layar lebar | Ponsel |
|---|---|---|---|
| Judul jendela | Archivo-Judul | 19 | 16 |
| Judul event | Archivo-Judul | 25 | 25 |
| Judul bagian | Archivo-Subjudul | 14,5 | 14,5 |
| Nama negara di bilah atas | Archivo-Subjudul | 19 | 15 |
| Tombol bilah bawah | Archivo-Subjudul | 15 | 13,5 |
| Tanggal | Archivo-Subjudul | 20 | 15 |
| Angka indikator | ArchivoNarrow-700 | 18 | 15 |
| Angka ringkas | ArchivoNarrow-700 | 19 | 19 |
| Tombol | ArchivoNarrow-700 | 14,5 | 14,5 |
| Nama tuas, tab | ArchivoNarrow-600 | 14 | 14 |
| Isi | ArchivoNarrow-500 | 14 | 14 |
| Keterangan kecil | ArchivoNarrow-500 | 12,5 | 12 |

12 adalah ukuran terkecil. Angka di tabel rata kanan.

### 4.1 Mengganti huruf bawaan **[belum ada di repo]**

Sekarang semua tulisan memakai `LegacyRuntime.ttf` lewat `UiFactory.DefaultFont()`. Huruf barunya **belum dimasukkan ke repo**, jadi ini langkah pertama Bagian 1.

1. Sumber: `ofl/archivo/Archivo[wdth,wght].ttf` dan `ofl/archivonarrow/ArchivoNarrow[wght].ttf` di repo `google/fonts` di GitHub.
2. Kedua berkas itu variable font, sedangkan `UnityEngine.UI.Text` tidak bisa memilih ketebalannya. Potong dulu jadi berkas statis dengan `fonttools` (perintah ini sudah dicoba dan jalan):

```
pip install fonttools
fonttools varLib.instancer "Archivo[wdth,wght].ttf" wdth=112 wght=700 -o Archivo-Judul.ttf
fonttools varLib.instancer "Archivo[wdth,wght].ttf" wdth=104 wght=700 -o Archivo-Subjudul.ttf
fonttools varLib.instancer "ArchivoNarrow[wght].ttf" wght=500 -o ArchivoNarrow-500.ttf
fonttools varLib.instancer "ArchivoNarrow[wght].ttf" wght=600 -o ArchivoNarrow-600.ttf
fonttools varLib.instancer "ArchivoNarrow[wght].ttf" wght=700 -o ArchivoNarrow-700.ttf
```

3. Taruh kelima TTF di `unity/Assets/Resources/UI/Baja/Huruf/` beserta `OFL.txt` milik masing-masing keluarga. Import: Character = Dynamic, Include Font Data = nyala. Totalnya sekitar 0,45 MB.
4. Ganti `DefaultFont()` dengan pemilihan huruf per peran, misalnya `UiFactory.FontOf(UiFontRole role)`. Hentikan pemakaian `FontStyle.Bold` (ada di `HudUi.Txt`), karena Unity akan menebalkan huruf secara tiruan. Untuk tebal, pakai berkas 700.
5. Tanda ▲ ▼ ● tidak ada di kedua huruf ini, dan `HudNumbers.cs` sekarang memakai ▲ ▼. Ganti dengan gambar `panah_naik` dan `panah_turun` yang diwarnai. Tanda −, ₂, °, dan × tersedia.

Lisensi: SIL Open Font License 1.1 untuk keduanya. Boleh dipakai dan dibundel di game komersial. Syaratnya, teks lisensi dan hak cipta ikut disertakan, dan hurufnya tidak dijual sendiri. Hak cipta: "Copyright 2020 The Archivo Project Authors" dan "Copyright 2019 The Archivo Narrow Project Authors".

Tetap di `UnityEngine.UI.Text` untuk Bagian 1. TextMeshPro lebih tajam, tapi semua berkas UI memakai `Text`, jadi pindahnya sebaiknya tugas terpisah.

## 5. Gambar

Semua ada di `unity/Assets/Resources/UI/Baja/`, dimuat dengan `Resources.Load<Sprite>("UI/Baja/<nama>")`. Berkas `.meta` sudah disiapkan, jadi tidak perlu mengatur import satu per satu.

![Semua gambar dan ikon UI](gambar/lembar-gambar-ui.webp)

**Aturan skala.** Setiap 3,75 piksel gambar = 1 satuan rancangan. Karena itu, untuk semua `Image` bertipe Sliced dan Tiled:

```
image.pixelsPerUnitMultiplier = 3.75f / s
```

Tanpa baris ini bingkai dan sudutnya akan terlalu besar. Contoh: di 1920×1080 nilainya 2,81, di ponsel 2400×1080 kira-kira 1,58.

**Setelan import di `.meta`:** Sprite (2D and UI), Single, Full Rect, Pixels Per Unit 100, tanpa mip map, Alpha Is Transparency nyala, Bilinear, Clamp. Pengecualian: `bahan_baja` memakai Repeat, dan `kilau_*`, `bayangan`, `tepi_peta` tanpa kompresi supaya gradasinya tidak bergaris. Batas 9-slice ditulis dengan urutan Unity: kiri, bawah, kanan, atas.

| Gambar | Ukuran px | Batas 9-slice | Image Type | Dipakai untuk |
|---|---|---|---|---|
| `bingkai_jendela` | 512×512 | 120, 120, 120, 120 | Sliced | Bingkai jendela, digambar paling atas, tengahnya kosong |
| `tombol` | 144×108 | 24, 24, 24, 24 | Sliced | Tombol biasa |
| `tombol_tekan` | 144×108 | 24, 24, 24, 24 | Sliced | Tombol ditekan, juga pilihan aktif |
| `tombol_mati` | 144×108 | 24, 24, 24, 24 | Sliced | Tombol tidak bisa dipakai |
| `tombol_utama` | 144×108 | 24, 24, 24, 24 | Sliced | Terapkan dan Terima |
| `tombol_utama_tekan` | 144×108 | 24, 24, 24, 24 | Sliced | Terapkan ditekan |
| `tombol_utama_mati` | 144×108 | 24, 24, 24, 24 | Sliced | Terapkan tidak bisa dipakai |
| `medali` | 192×192 | tidak | Simple | Lingkaran ikon |
| `emblem` | 288×288 | tidak | Simple | Lingkaran bendera negara di kiri atas |
| `topeng_bulat` | 256×256 | tidak | Simple | Topeng untuk bendera dan potret |
| `bahan_baja` | 1024×1024 | tidak | Tiled | Dasar panel dan bilah, diulang (Tiled) |
| `kilau_bilah` | 8×128 | tidak | Simple | Lapisan di atas bahan_baja untuk bilah atas dan bawah |
| `kilau_panel` | 8×128 | tidak | Simple | Lapisan 120 px teratas jendela |
| `kilau_kaki` | 8×128 | tidak | Simple | Lapisan kaki jendela |
| `kilau_isi` | 8×64 | tidak | Simple | Lapisan mengilap di atas isi batang grafik |
| `ceruk` | 128×128 | 52, 52, 52, 52 | Sliced | Kotak cekung untuk grafik, angka ringkas, dan tabel dampak |
| `ceruk_pilih` | 128×128 | 52, 52, 52, 52 | Sliced | Kotak cekung yang sedang dipilih (saringan, fokus provinsi) |
| `baris_aksi` | 96×96 | 16, 16, 16, 16 | Sliced | Tombol aksi lebar dengan ikon, judul, dan biaya |
| `baris_aksi_tekan` | 96×96 | 16, 16, 16, 16 | Sliced | Tombol aksi ditekan |
| `baris_aksi_mati` | 96×96 | 16, 16, 16, 16 | Sliced | Tombol aksi terkunci |
| `kartu_kabar` | 96×96 | 16, 16, 16, 16 | Sliced | Pemberitahuan di peta |
| `kartu_kabar_penting` | 96×96 | 16, 16, 16, 16 | Sliced | Pemberitahuan yang butuh keputusan |
| `label_kota` | 96×96 | 16, 16, 16, 16 | Sliced | Label kota di peta |
| `satuan` | 96×96 | 16, 16, 16, 16 | Sliced | Penanda pasukan di peta |
| `keterangan` | 96×96 | 16, 16, 16, 16 | Sliced | Kotak keterangan tekan-lama dan pesan singkat |
| `tab` | 96×124 | 12, 4, 12, 18 | Sliced | Tab lain |
| `tab_pilih` | 96×124 | 12, 4, 12, 18 | Sliced | Tab terpilih |
| `takik_kosong` | 120×84 | 28, 0, 28, 0 | Sliced | Takik tuas belum terisi |
| `takik_isi` | 120×84 | 28, 0, 28, 0 | Sliced | Takik tuas terisi |
| `takik_naik` | 120×84 | 28, 0, 28, 0 | Sliced | Takik yang ditambah, belum diterapkan |
| `takik_turun` | 120×84 | 28, 0, 28, 0 | Sliced | Takik yang dikurangi, belum diterapkan |
| `takik_penanda` | 32×20 | tidak | Simple | Segitiga kecil di bawah posisi sekarang |
| `permata_kosong` | 96×96 | tidak | Simple | Pilihan kosong di tabel tarif, cadangan, dan syarat |
| `permata_isi` | 96×96 | tidak | Simple | Pilihan sekarang |
| `permata_ubah` | 96×96 | tidak | Simple | Pilihan baru, belum diterapkan |
| `permata_asal` | 96×96 | tidak | Simple | Pilihan sekarang yang sedang diganti |
| `panah_naik` | 64×64 | tidak | Simple | Tanda naik, putih untuk diwarnai |
| `panah_turun` | 64×64 | tidak | Simple | Tanda turun, putih untuk diwarnai |
| `batang_alur` | 48×36 | 4, 4, 4, 4 | Sliced | Alur batang grafik |
| `batang_isi` | 48×36 | 4, 4, 4, 4 | Sliced | Isi batang, abu-abu terang untuk diwarnai lewat Image.color |
| `sakelar_mati` | 100×48 | tidak | Simple | Kamu pegang |
| `sakelar_hidup` | 100×48 | tidak | Simple | Penasihat jalan |
| `penunjuk` | 48×96 | tidak | Simple | Penunjuk di garis Arah Negara |
| `bayangan` | 256×256 | 112, 112, 112, 112 | Sliced | Bayangan di belakang jendela, dilebihkan 17 px mockup ke tiap sisi |
| `tepi_peta` | 480×272 | tidak | Simple | Tepi gelap di atas peta, direntang selayar |

Catatan pemakaian:

- **Panel dan jendela**, dari bawah ke atas: `bayangan` (dilebihkan 17 ke tiap sisi) → `bahan_baja` Tiled → `kilau_panel` setinggi 120 di atas → isi → `bingkai_jendela` dilebihkan 7 ke tiap sisi. Matikan `raycastTarget` pada bayangan, kilau, dan bingkai, supaya isi di bawahnya tetap bisa ditekan.
- **Bilah atas dan bawah**: `bahan_baja` Tiled + `kilau_bilah`, dengan garis perunggu setebal 3 di sisi yang menghadap peta.
- **Tombol**: pakai `Selectable.Transition.SpriteSwap`. Biasa: `tombol`, `tombol_tekan`, `tombol_mati`. Merah: `tombol_utama`, `tombol_utama_tekan`, `tombol_utama_mati`. `Image.color` tetap putih, karena warnanya sudah ada di gambar.
- **Batang grafik**: `batang_alur` di belakang, `batang_isi` diwarnai lewat `Image.color`.
- **Ikon** diwarnai lewat `Image.color`: perunggu untuk biasa, perunggu terang untuk terpilih, putih di atas merah. Beri bayangan 1 ke bawah.
- Bila jumlah draw call terasa berat, masukkan folder `Baja` ke satu Sprite Atlas, kecuali `bahan_baja`, karena gambar yang diulang perlu tekstur sendiri.

### 5.1 Ikon

75 ikon 128×128 di `Baja/Ikon/`, putih dengan latar transparan:

`anggaran`, `anggaran_militer`, `anggaran_riset`, `armada`, `bandingkan`, `bantuan`, `barang_industri`, `bendera`, `benih`, `birokrasi`, `buka_tutup`, `cari`, `cip`, `daftar`, `damai`, `darat`, `dunia`, `ekonomi`, `energi`, `front`, `grafik`, `iklim`, `imigrasi`, `infrastruktur`, `intelijen`, `investasi`, `jaminan_pendapatan`, `kargo`, `kebebasan_sipil`, `kejadian`, `kenapa`, `kepercayaan`, `kepuasan`, `kesehatan`, `kesejahteraan`, `kronik`, `kualitas_produksi`, `menu`, `militer`, `mineral`, `modal_politik`, `mode_peta`, `negara`, `nuklir`, `organisasi`, `output`, `pajak_karbon`, `pajak_konsumsi`, `pajak_penghasilan`, `pajak_perusahaan`, `pakta_dagang`, `pangan`, `pelabuhan`, `pendidikan`, `peringatan`, `peringkat`, `pertahanan`, `pesawat`, `program_ai`, `propaganda`, `provinsi`, `rekrutmen`, `riset`, `rudal`, `rumah`, `sabotase`, `sanksi`, `sasaran`, `semua_tuas`, `serangan_strategis`, `stabilitas`, `standar_mutu`, `terkunci`, `tutup`, `wisata`.

Lisensi: Phosphor Icons, gaya fill (`tutup` dari gaya bold), MIT, Copyright (c) 2023 Phosphor Icons. Boleh untuk game komersial, asal teks lisensinya ikut. Teksnya ada di `Baja/Ikon/LISENSI_PHOSPHOR.txt`. Karena berada di `Resources`, teks itu ikut terbawa ke dalam build. Tampilkan juga di halaman kredit bersama lisensi huruf.

Bingkai, tombol, medali, dan tekstur dibuat khusus untuk game ini, jadi tidak ada lisensi pihak lain.

## 6. Susunan layar

| Bagian | Layar lebar | Ponsel |
|---|---|---|
| Bilah atas | tinggi 56 | 46, tertutup saat jendela penuh terbuka |
| Bilah bawah | 56 | 52 |
| Emblem negara | 74, menjorok 20 ke bawah bilah | 58, menjorok 14 |
| Pantauan (kanan) | lebar 232 | 206, bawaannya terlipat (lebar 134), hilang saat ada jendela |
| Pemberitahuan | lebar 262, tinggi 52 per kartu, di kiri Pantauan | sama, hilang saat ada jendela |
| Jendela utama | lebar 796, tinggi maks. 664, mulai di (12, 78) | penuh sampai bilah bawah |
| Jendela samping | lebar 372, mulai di (820, 78) | lebar 352, menempel di kanan, peta tetap terlihat |

- **Bilah atas**: emblem + nama negara dan peringkat, enam indikator (stabilitas, kepuasan, output, anggaran, kepercayaan, modal politik). Tiap indikator: ikon, nama, angka, perubahan, garis kecil. Modal politik memakai empat belah ketupat. Tekan indikator untuk membuka jendela Kenapa.
- **Bilah bawah**: Negara, Ekonomi, Militer, Riset, Dunia, pemisah, Semua tuas, Bandingkan, lalu tanggal dan tiga tombol giliran (+1 minggu, +1 bulan, +1 tahun; D-147). Dua tombol tambahan itu alat bantu dan bukan layar keenam. Di ponsel keduanya hanya ikon.
- **Pantauan**: Provinsi, Pasukan, Riset berjalan, Perjanjian. Tiap baris membuka jendelanya.
- **Penasihat, Statistik, Log, Cari negara, Menu Jeda, dan mode peta** tetap ada (laci "Lainnya", [01-menus](01-menus.md) bagian 4). Mockup belum menggambar tempatnya. Tentukan di Bagian 4, dan jangan hapus fungsinya sebelum itu.

![Layar lebar tanpa jendela](gambar/pc-peta.webp)

## 7. Jendela

**Bagian jendela, dari atas:**

| Bagian | Layar lebar | Ponsel |
|---|---|---|
| Kepala: medali 36, judul, sakelar penasihat, tombol tutup | 46 | 46, tab ada di dalam kepala |
| Tab | 31 | 42, digeser mendatar bila tidak muat |
| Isi: dua kolom sama lebar, masing-masing bisa digulir | sisa ruang | sisa ruang |
| Kaki: ringkasan, pratinjau, Batal, Terapkan | 56 | 48 |

Jarak isi dari tepi jendela 18, dari garis tengah 14.

**Perilaku di layar lebar:**

1. Jendela digeser lewat kepalanya. Gerakan di bawah 5 dianggap tekan, bukan geser. Minimal sebagian kepala selalu tersisa di layar.
2. Menekan bagian mana pun dari jendela membawanya ke depan. Jendela di belakang diredupkan ke 86%.
3. Membuka layar utama lain menggantikan layar utama yang belum pernah digeser. Yang sudah digeser tetap terbuka.
4. Jendela yang jatuh di posisi yang sama digeser 26 ke kanan dan ke bawah.
5. Menekan lagi tombol bilah bawah milik jendela terdepan akan menutupnya.
6. Posisi gulir tidak berubah saat isi disegarkan.
7. Perubahan tuas berlaku bersama untuk semua jendela, dan dibatalkan saat jendela terakhir ditutup.

**Perilaku di ponsel:** satu jendela utama memenuhi layar. Jendela samping menggantikannya. Tidak ada geser jendela. Tombol kembali Android menutup jendela terdepan.

**Kaki jendela:** tampil bila ada tuas. Di ponsel hanya tampil setelah ada ubahan, supaya ruangnya tidak terbuang. Isinya: jumlah ubahan dan biaya modal politik, pratinjau empat angka (Stabilitas, Kepuasan, Kepercayaan, Utang), Batal, Terapkan. Terapkan mati bila tidak ada ubahan atau modal politik kurang, dan kekurangannya ditulis. Satu Terapkan per layar tetap berlaku (D-95).

**Sakelar penasihat** ada di kepala layar utama selain Dunia. Tulisannya "Kamu pegang" atau "Penasihat jalan".

**Keterangan:** tekan-lama membuka kotak `keterangan` (D-107). Bila ada kursor, kotak yang sama muncul saat kursor lewat. Tidak boleh ada informasi yang hanya muncul lewat kursor.

![Ponsel: tabel dampak terbuka di dalam daftar tuas](gambar/hp-ekonomi.webp)

## 8. Baris tuas

Satu baris = ikon 18, nama, label Baru bila perlu, deret takik, nama tingkat. Tinggi 33 di layar lebar, 44 di ponsel. Deret takik selebar 106 di layar lebar, 172 di ponsel, dibagi rata menurut jumlah tingkat (2, 3, atau 5). Tidak ada slider (D-124).

| Keadaan takik | Gambar |
|---|---|
| Sampai tingkat sekarang | `takik_isi` |
| Di atas tingkat sekarang | `takik_kosong` |
| Ditambah, belum diterapkan | `takik_naik` |
| Dikurangi, belum diterapkan | `takik_turun` |
| Posisi yang sedang berlaku | `takik_penanda` di bawah takiknya |

- Tinggi `Image` takik 16,8 di layar lebar dan 22,4 di ponsel, lebarnya mengikuti ruang. Khusus takik di layar lebar, pengali pikselnya 5 / s supaya kemiringannya tetap. Daerah tekannya **seluruh tinggi baris**, bukan hanya gambarnya.
- Menekan takik memilih tingkat itu. Menekan nama membuka **tabel dampak**: satu baris per tingkat, kolom Stabilitas, Kepuasan, Kepercayaan, Utang, Biaya. Baris tabel juga bisa ditekan. Di layar lebar tabelnya menetap di bawah daftar tuas. Di ponsel tabel terbuka tepat di bawah barisnya, satu per satu.
- Tarif, larangan ekspor, dan cadangan memakai **tabel pilihan**: barang ke bawah, tingkat ke samping, dengan `permata_kosong`, `permata_isi`, `permata_ubah`, `permata_asal`. Ukuran permata 21 di layar lebar, 25 di ponsel.
- Tindakan sekali jalan (operasi, pakta, bantuan, perang) memakai **baris aksi** setinggi 47: medali 34, judul, satu kalimat, biaya. Yang terkunci memakai `baris_aksi_mati`, ikon gembok, dan syaratnya ditulis. Perang selalu minta konfirmasi.
- Efek dan biaya per tingkat dibaca dari simulasi dan data, jangan ditulis di kode UI.

## 9. Grafik dan tabel

- Grafik berada di dalam `ceruk`. Garis setebal 2,2, titik di ujung, dan angka akhir ditulis di kanan. Garis bantu mendatar putih 9%, tiga sampai lima buah. Satu grafik hanya punya satu sumbu nilai.
- Satu seri: tanpa legenda, area di bawah garis diisi tipis. Dua seri atau lebih: legenda di bawah grafik.
- Tekan dan geser di grafik menampilkan garis tegak dan angka semua seri pada tahun itu. Tiap grafik punya tombol Tabel untuk melihat angkanya.
- Ambang penting memakai garis putus-putus warna turun dengan tulisan, misalnya "Krisis di bawah 40%".
- Peringkat dibalik: nomor 1 di atas.
- Batang: tinggi 9. Batang penyebab membagi dari tengah, positif ke kanan (biru), negatif ke kiri (oranye). Baris data 25 di layar lebar, 27 di ponsel.
- Tabel negara: kepala tabel bisa ditekan untuk mengurutkan. Tinggi baris 32 di layar lebar, 42 di ponsel. Baris negara sendiri memakai perunggu terang.

## 10. Isi 18 tab

Dari 20 tab di D-95, dua tidak punya tab sendiri: **Kelompok & Stabilitas** masuk ke Ikhtisar, dan **Subsidi & Stimulus** baru muncul di Ekonomi bila tuasnya ada di data. Kolom kiri selalu data, kolom kanan tuas atau tindakan. Kata "baru" berarti belum punya tombol di game sekarang.

### 10.1 Negara

| Tab | Kiri | Kanan |
|---|---|---|
| Ikhtisar | Tabel kelompok (jumlah, pengaruh, puas), grafik kepuasan, penduduk | Daftar provinsi, grafik stabilitas, penyebab 12 bulan, struktur umur |
| Kesejahteraan & kerja | Standar hidup, pengangguran, lansia, penduduk | Anggaran kesehatan, pendidikan, kesejahteraan, jaminan pendapatan, imigrasi |
| Kebijakan & teknologi | Korupsi, modal politik, emisi, stabilitas dan penyebabnya | Kebebasan sipil, birokrasi, pajak karbon |
| Arah Negara | Posisi Demokratis–Otoriter, kepercayaan pemberi pinjaman | Pemimpin, agenda dan kemajuannya, pengaruh pemimpin |

![Tab Ikhtisar](gambar/tab-negara-1-ikhtisar.webp)
![Tab Kesejahteraan & kerja](gambar/tab-negara-2-kesejahteraan-kerja.webp)
![Tab Kebijakan & teknologi](gambar/tab-negara-3-kebijakan-teknologi.webp)
![Tab Arah Negara](gambar/tab-negara-4-arah-negara.webp)

### 10.2 Ekonomi

| Tab | Kiri | Kanan |
|---|---|---|
| Anggaran & pajak | Pendapatan, belanja, saldo, output dibanding tetangga, belanja per bidang | Pajak penghasilan, konsumsi, perusahaan (baru), infrastruktur, belanja investasi, standar mutu |
| Utang & cadangan | Utang dengan batas waspada, kepercayaan dan penyebabnya | Target cadangan lima barang, lima pilihan krisis utang (baru) |
| Dagang | Ekspor dan impor, selisih per barang, ketergantungan impor | Tarif lima barang, larangan ekspor tiga barang, harga dunia |

![Tab Anggaran & pajak](gambar/tab-ekonomi-1-anggaran-pajak.webp)
![Tab Utang & cadangan](gambar/tab-ekonomi-2-utang-cadangan.webp)
![Tab Dagang](gambar/tab-ekonomi-3-dagang.webp)

### 10.3 Militer

| Tab | Kiri | Kanan |
|---|---|---|
| Pasukan | Pasukan, kelelahan, kekuatan sejak 2000, perbandingan dengan tetangga | Anggaran militer, rekrutmen, kualitas produksi |
| Produksi & stok | Stok perang, cukup untuk berapa bulan | Kualitas produksi, anggaran militer, cadangan industri dan energi |
| Front & perang | Kekuatan di front, suplai, pasukan di garis depan | Kirim bantuan, dukung satu pihak, tangga nuklir tiga langkah (semua baru) |
| Damai | Wilayah yang dikuasai, kekuatan di front | Syarat damai termasuk minta wilayah (baru), kirim tawaran, terima atau tolak tawaran masuk (baru) |

![Tab Pasukan](gambar/tab-militer-1-pasukan.webp)
![Tab Produksi & stok](gambar/tab-militer-2-produksi-stok.webp)
![Tab Front & perang](gambar/tab-militer-3-front-perang.webp)
![Tab Damai](gambar/tab-militer-4-damai.webp)

### 10.4 Riset

| Tab | Kiri | Kanan |
|---|---|---|
| Riset | Pengetahuan dibanding dunia, bagian pohon yang dikuasai per cabang | Tombol Buka pohon riset, penelitian yang berjalan, anggaran riset |
| Program AI | Tingkat AI, otomasi kerja, stok cip, kapasitas komputasi, dampak otomasi | Anggaran riset, program AI |

![Tab Riset](gambar/tab-riset-1-riset.webp)
![Tab Program AI](gambar/tab-riset-2-program-ai.webp)

**Pohon riset [USULAN, D-172]** adalah jendela penuh di atas bilah bawah. Dibuka dari tab Riset atau dari Pantauan.

- **Kepala:** Semua cabang, nama cabang, dan fokus tiga takik (Rendah, Normal, Utama).
- **Kiri:** daftar cabang. Batang kecilnya menunjukkan bagian yang sudah dikuasai, dan panah menandai cabang utama.
- **Tengah:** pohon satu cabang, digeser mendatar, satu baris per lajur. Perunggu = dikuasai, biru = sedang diteliti, tepi terang = siap diteliti, abu-abu = terkunci, tanda tanya = belum terbayang.
- **Kanan (setelah satu teknologi diketuk):** syarat yang bisa diketuk, dua atau tiga rancangan dengan untung hijau dan rugi merah, lalu tombol Jadikan tujuan.
- **Semua cabang:** 18 cabang sekaligus, lengkap dengan yang sedang diteliti dan takik fokusnya.
- Tiap teknologi punya tempat logo di dalam medali. Sekarang berisi ikon cabang atau lajur.

### 10.5 Dunia

| Tab | Kiri | Kanan |
|---|---|---|
| Diplomasi | Tabel hubungan dan kekuatan, dagang | Negara terpilih: aliansi, akhiri aliansi (baru), pakta dagang, akhiri pakta (baru), sanksi, bantuan (baru), perang |
| Organisasi | Organisasi kita, keluar (baru), yang bisa diikuti (baru) | Dirikan aliansi militer, blok ekonomi, badan riset (baru) |
| Intelijen | Peluang dan risiko ketahuan, pilih sasaran | Curi teknologi, sabotase (baru), propaganda (baru) |
| Iklim | Suhu dunia, CO₂ | Dampak ke kita, pajak karbon |
| Peringkat | Peringkat dari masa ke masa, tabel negara | Skor enam bidang |

![Tab Diplomasi](gambar/tab-dunia-1-diplomasi.webp)
![Tab Organisasi](gambar/tab-dunia-2-organisasi.webp)
![Tab Intelijen](gambar/tab-dunia-3-intelijen.webp)
![Tab Iklim](gambar/tab-dunia-4-iklim.webp)
![Tab Peringkat](gambar/tab-dunia-5-peringkat.webp)

### 10.6 Jendela tambahan

- **Semua tuas** (besar): semua tuas dalam satu tabel dengan saringan Rakyat, Kebijakan, Pajak & belanja, Dagang, Cadangan, Militer, Riset. Kolomnya takik, tingkat, empat efek, biaya. Angka redup = efek kalau naik satu tingkat.
- **Bandingkan negara** (besar): saringan Output, Peringkat, Kekuatan, Dagang, satu grafik besar, dan tabel negara yang bisa diurutkan.
- **Kenapa** (samping): grafik sejak 2000, penyebab 12 bulan, arah kalau tidak diubah, tombol Buka tuas terkait.
- **Negara** (samping): sama dengan kolom kanan Diplomasi, ditambah perbandingan dengan kita.
- **Provinsi** (samping): kemajuan, stabilitas, fokus 7 jenis (baru), integrasi Standar/Lunak/Keras untuk provinsi hasil perang (baru). Tidak ada kontrol provinsi lain (D-104, D-141, D-145).
- **Event** (tengah, peta diredupkan): lebar 760, gambar 320 di kiri, dua atau tiga pilihan dengan akibatnya di kanan. Untuk gambarnya, pakai klip event yang sudah ada di game.

![Jendela Semua tuas](gambar/jendela-semua-tuas.webp)
![Jendela Bandingkan negara](gambar/jendela-bandingkan.webp)
![Jendela Kenapa, Negara, Provinsi, dan Event](gambar/jendela-samping.webp)

### 10.7 Contoh di ponsel

![Ponsel tanpa jendela](gambar/hp-peta.webp)
![Ponsel, tab Kesejahteraan & kerja](gambar/hp-negara.webp)
![Ponsel, Semua tuas](gambar/hp-semua-tuas.webp)

## 11. Pembagian kerja

Urutan: **1 → (2 dan 3 barengan) → 4**. Semua langsung ke `main`. Bagian 2 dan 3 tidak boleh mengubah berkas yang sama.

| Bagian | Milik siapa |
|---|---|
| 1. Dasar gaya | `UiFactory`, `UiTouchSettings`, `EraThemeAndAudio`, `Hud/HudStyle`, `Hud/HudUi`, `Hud/HudNumbers`, `Hud/HudScreenCard`, folder baru `UI/Windows`, `ui_hud.json`, `ui_touch.json` |
| 2. Grafik | Unity: folder baru `UI/Charts`, `Hud/SparklineGraphic`, `Hud/KenapaPanel`, `Hud/KenapaRowView`, `CampaignPanelsController`, `DeepSystemsFormatter`. Simulasi: `HistoryBook`, `HudDesk`, `FinanceReading`, `CountrySnapshot`, `SnapshotBuilder` |
| 3. Tuas | Unity: `PolicyPanelController` (dipecah), folder baru `UI/Levers`, `Hud/LeverView`, `Hud/LeverTrialView`, `GameSession`. Simulasi: `PlayerDesk`, `PlayerCommand`, `EventDesk`, `WarDesk`, `FiscalPolicy`, `Simulation`, `actors.json` |
| 4. Poles | `Hud/HudTopBar`, `Hud/HudBottomBar`, `Hud/HudDrawer`, `HudController`, `StartMenuController`, `WorldPanelsController`, `ChroniclePanelController`, `MapModePicker`, dan sisa kartu di `Hud/` |

### 11.1 Bagian 1: Dasar gaya

**Kondisi kode sekarang yang perlu diketahui**

- Tampilan dibuat seluruhnya dari kode, tanpa prefab. Panel = `Image` warna polos + `Outline`.
- `EraThemeAndAudio` mencari panel dengan **mencocokkan warna persis** terhadap konstanta di `UiFactory`, lalu mengganti warnanya saat tingkat AI naik. Begitu panel memakai gambar, cara ini tidak cocok lagi: bingkainya akan ikut diwarnai atau terlewat.
- `UiFactory.ActionButton` memilih warna tulisan dari terang gelapnya latar, dan `SetButtonActive` mengganti `Image.color`. Keduanya perlu beralih ke gambar.
- `HudScreenCard` memakai jangkar persen (0,55 sampai 0,996 lebar layar), dan `HudController` membuatnya satu untuk kelima layar.
- Dua tempat menulis warna gelap kertas langsung di kode: `StartMenuController` (latar menu) dan `PolicyPanelController` (alur stabilitas dan tombol perang). Ganti di Bagian 1, sebelum Bagian 3 memecah berkasnya.
- `ui_hud.json` dan konstanta warna `UiFactory` adalah dua sumber warna terpisah. Satukan ke `ui_hud.json`.

**Langkah**

1. Masukkan huruf (bagian 4.1).
2. Buat penghitung skala `s` dan pilihan susunan lebar/ponsel (bagian 2) di `UI/Windows`, misalnya `UiMetrics`.
3. Buat pemuat gambar yang menyimpan sprite dan memasang `pixelsPerUnitMultiplier` (bagian 5), misalnya `UiSkin`.
4. Isi ulang warna `ui_hud.json`:

| Kunci | Nilai baru | | Kunci | Nilai baru |
|---|---|---|---|---|
| `paper` | #2b2e31 | | `good` | #8fcf7a |
| `paperDark` | #16191b | | `bad` | #f08a72 |
| `paperSelected` | #4a3d28 | | `accent` | #8f271d |
| `ink` | #0b0d0e | | `badge` | #c9452f |
| `text` | #ece8df | | `navActive` | #4a3d28 |
| `muted` | #b3b2ad | | `turnText` | #ece8df |
| `line` | #45494c | | (baru) `bronze`, `bronzeLight`, `bronzeFill` | #c49c60, #e6c48c, #b98a48 |

   Nama `paper` dan `ink` sebaiknya diganti jadi `panel` dan `edge` di langkah yang sama, karena baru Bagian 1 yang memegang semua berkas ini. `accent` dipakai sebagai latar tombol, jadi nilainya merah. Untuk tanda aktif di `HudBottomBar`, pakai `bronzeLight`.
5. Ubah `UiFactory`: `Panel`, `BorderedPanel`, `ActionButton`, `CloseButton`, `ScrollBox`, `SetButtonActive` memakai gambar baru. Hapus `Outline` dan konstanta warna kertas. Pertahankan tanda tangan fungsinya sebisa mungkin supaya layar lain ikut berubah tanpa disentuh.
6. `EraThemeAndAudio`: hapus `RegisterSurfaces` dan pergantian warna, simpan bunyi dan `LowGraphicsMode`. `EraName` tampil di bilah atas ("Atlas"), jadi hapus pemakaiannya di `HudController`. Selain langkah ini dan langkah 8, Bagian 1 tidak perlu menyentuh `HudController`.
7. Buat kerangka jendela di `UI/Windows`: jendela (kepala, tab, dua kolom, kaki), tumpukan jendela (depan, geser, tutup, aturan bagian 7), dan daftar isi kolom.
8. Pindahkan isi `HudScreenCard` lama ke kerangka itu. Tuas lama tetap harus jalan lewat `PolicyPanelController` di kolom kanan, dan kolom kiri boleh kosong dulu.
9. Setel daerah tekan: baris minimal 44 satuan rancangan di ponsel, tombol tutup 44×44.

**Titik sambung untuk Bagian 2 dan 3.** Buat 18 tab lebih dulu. Isi tiap kolom adalah daftar potongan yang didaftarkan per (layar, tab, sisi, urutan). Bagian 1 membuat dua berkas pendaftar kosong: `UI/Charts/ChartSections.cs` milik Bagian 2, dan `UI/Levers/LeverSections.cs` milik Bagian 3. Semua grafik, batang, tabel negara, dan angka ringkas didaftarkan Bagian 2, di kolom mana pun letaknya. Semua tuas, tabel pilihan, dan baris aksi didaftarkan Bagian 3. Dengan begitu keduanya tidak menyentuh kerangka jendela atau berkas satu sama lain. Jendela Bandingkan dan Kenapa milik Bagian 2. Semua tuas, Negara, Provinsi, dan Event milik Bagian 3.

**Selesai bila**

- Kelima layar terbuka sebagai jendela berbingkai baja dengan 18 tab, dan semua tuas lama masih bisa diubah dan diterapkan.
- Di layar lebar: dua jendela bisa ditumpuk, digeser, dan dibawa ke depan. Di ponsel: satu jendela penuh dan tab bisa ditekan.
- Tidak ada warna kertas tersisa di game, termasuk menu awal, kronik, dan jendela pop-up.
- Tulisan memakai huruf baru, tidak ada kotak kosong di "▲ ▼ − CO₂ °".
- Sudut bingkai tidak gepeng di 1920×1080, 2400×1080, dan tablet 4:3.
- Naik tingkat AI tidak mengubah warna UI dan tidak menimbulkan error.
- Lolos linter dan standar koding, lalu dicoba di ponsel sungguhan.

### 11.2 Bagian 2: Grafik

- Buat: grafik banyak garis, area bertumpuk, batang, batang dua arah, garis kecil, tabel negara yang bisa diurutkan, jendela Bandingkan. `SparklineGraphic` bisa jadi dasar penggambar garisnya.
- Data siap pakai: simulasi mencatat 25 stok semua negara sejak 2000, dan UI belum membacanya. Delapan dari 12 grafik langsung bisa: indikator utama, penduduk dan stok, belanja per bidang, kepuasan kelompok, ekspor impor per barang, penyebab, skor enam bidang, dan pergantian adidaya.
- Tinggal dibuka ke UI: pendapatan per jenis pajak, struktur umur.
- Perlu direkam dulu: output, utang, stabilitas, dan peringkat jangka panjang; CO₂ dan suhu dunia. Rekam di simulasi, bukan di Unity, karena save memutar ulang perintah pemain sehingga rekamannya ikut kembali.
- Selesai bila semua kolom data di bagian 10 terisi angka simulasi, tanpa angka contoh.

### 11.3 Bagian 3: Tuas

20 dari 59 mekanisme belum punya tombol.

| Tinggal dibuatkan UI (simulasi sudah menerima perintahnya) | Perlu perintah baru di simulasi |
|---|---|
| Pilih arah rancangan riset | Pilihan saat event, 19 jenis |
| Sabotase | Lima pilihan krisis utang |
| Propaganda | Terima atau tolak tawaran damai |
| Dirikan organisasi | Minta wilayah yang diduduki |
| Gabung organisasi | Kirim bantuan |
| Keluar organisasi | Dukung satu pihak dalam perang |
| Akhiri aliansi | Pajak perusahaan |
| Akhiri pakta dagang | Ancaman nuklir |
| Fokus provinsi, 7 jenis | Serangan nuklir taktis |
| Kebijakan integrasi provinsi | Serangan nuklir strategis |

- Dua masalah yang ikut dibereskan: kelima bidang mulai dalam mode otomatis sehingga penasihat menggeser tuas pemain, dan pilihan krisis utang tidak pernah muncul bila ekonomi dipegang manual.
- Subsidi, stimulus, upah minimum, dan BUMN belum ada di simulasi, jadi tidak dibuatkan tuas.
- Selesai bila semua tuas dan tindakan di bagian 10 jalan, pratinjau di kaki jendela berasal dari simulasi, dan save lama masih bisa dimuat.

### 11.4 Bagian 4: Poles

- Mulai setelah Bagian 2 dan 3 ada di `main`. Setelah keduanya digabung, bangun ulang dan salin DLL simulasi: `dotnet build src/Sim -c Release`, lalu `tools/sync/sync_sim_dlls.ps1`.
- Bilah atas dan bawah, Pantauan, pemberitahuan, menu awal, pencarian, log, kronik, mode peta, label kota dan pasukan, dan tempat untuk laci "Lainnya".
- Animasi pendek saja: jendela muncul 0,15 detik, takik terisi 0,1 detik. Matikan di mode grafis rendah.
- Bunyi: klik logam pendek untuk tombol dan takik, dentang rendah untuk Terapkan. Rinciannya **[USULAN]**.

## 12. Belum diputuskan

1. Apakah UI berganti gaya lagi di era jauh (D-119 dulu: digital, lalu hologram). Selama belum diputuskan, UI tetap baja. Kalau nanti dipakai, tiap era perlu satu set gambar baru dengan nama berkas yang sama, bukan hanya ganti warna.
2. Tempat laci "Lainnya" dan mode peta di susunan baru.
3. Pindah ke TextMeshPro atau tidak.
4. Potret pemimpin belum ada gambarnya. Sementara pakai `medali` dengan ikon `modal_politik`. Potongan bulatnya memakai `topeng_bulat`.
