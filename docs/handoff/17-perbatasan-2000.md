# Perbatasan dan laut tahun 2000

Tujuan: tetangga darat dan laut tiap provinsi mengikuti peta asli per 1 Januari 2000 (D-02, D-15, D-97).
Status 24 Des 2026: **SELESAI, siap dipasang di PC.** Cabang `perbatasan-tahun-2000`, di atas `ekonomi-dolar` 446cfb6. Isinya perbatasan darat, 28 laut, pembetulan pemisahan wilayah, bahan bakar pendaratan yang lebih hemat, dan negara komputer yang jarang mencaplok (D-163), semuanya disetujui Ardial. C# di `src/` ikut berubah, jadi DLL perlu dibangun ulang. **Belum dijalankan:** tes lewat NUnit asli, linter, Unity, ponsel.

## 1. Sebab kelirunya

`link_regional_neighbours` di `tools/world2000/convert_world2000.py` hanya tahu 35 pasangan perbatasan nyata. Negara lain dipasangkan dua-dua menurut urutan daftar di dalam kelompok laut tebakan. Akibatnya:

- 59 dari 99 pasangan negara keliru (Afganistan dan Albania, Thailand dan Togo, Tajikistan dan Tonga), dan 259 perbatasan nyata tidak ada.
- Laut ditebak dari keanggotaan organisasi, jadi 42 negara tanpa pantai punya pelabuhan. Hanya provinsi pertama yang punya laut.
- Semua perbatasan luar menempel di provinsi pertama.

Bagian itu dihapus. Konverter sekarang membaca `sources/world2000/normalized/borders_2000.json` dan berhenti dengan galat bila ada provinsi yang tidak punya tempat di peta.

## 2. Alur baru

| Langkah | Berkas |
|---|---|
| Letak provinsi (titik acuan, provinsi pertama = ibu kota) | `sources/world2000/borders/provinces_2000.json` |
| Koreksi ke tahun 2000, wilayah sengketa, pembagian laut | `sources/world2000/borders/rules_2000.json` |
| Hitung tetangga, panjang batas, dan pantai | `python sources/world2000/build_borders.py` (butuh numpy dan shapely, sekitar 35 detik, mengunduh Natural Earth bila belum ada) |
| Hasil: tetangga, laut, nama, pusat, dan unit admin-1 tiap provinsi | `sources/world2000/normalized/borders_2000.json` |
| Isi ke data game | `python tools/world2000/convert_world2000.py` |
| Periksa | `python sources/world2000/check_borders.py` |

Dari data game, hanya `countries.json` (`neighbours` dan `seaZones`) dan `war.json` (`naval.zones`, `fuelCost`, dan `settlement`) yang berubah, di `data/world2000` dan `data/world2000_subset`. `fuelCost` juga diubah di `data/proto3/war.json`, karena konverter menyalin aturan perang dari sana. Jumlah provinsi tetap 256. `centre` dan `units` di `borders_2000.json` bisa dipakai untuk panah serangan dan tekstur ID provinsi.

## 3. Aturan yang dipakai

- **Darat:** dua provinsi bertetangga bila batasnya di peta minimal 0,3 km. Sungai dan danau di garis batas dihitung. Titik temu (Botswana dan Zambia) tidak dihitung.
- **Laut:** 28 laut, batasnya di `zones` dalam `rules_2000.json` (nama laut Natural Earth ditambah kotak lintang dan bujur). Satu provinsi bisa punya beberapa laut, diurutkan dari garis pantai terpanjang. Sebuah laut dihitung bila garis pantainya minimal 20 km atau 10% dari pantai provinsi itu.
- **Serangan lewat laut:** hanya ke negara yang berbagi laut. Benin menjangkau 12 negara di sekitar Teluk Guinea, sebelumnya 66 negara. Inggris dan Argentina, misalnya, tidak lagi terhubung.
- **Tanpa laut:** Kaspia dan Arktik.
- **Pulau:** hanya terhubung lewat laut, kecuali pulau yang dibagi (Kalimantan, Papua, Irlandia, Hispaniola). Jembatan dan terowongan tidak dihitung. Tiga sambungan feri menjaga pulau satu negara tetap tersambung (Jawa dengan Sumatra dan Kalimantan, Semenanjung Malaysia dengan Sabah dan Sarawak).
- **Eksklave:** Kaliningrad, Cabinda, Nakhchivan, dan Alaska ikut negaranya, jadi Rusia bertetangga dengan Polandia dan Lituania.

## 4. Keadaan 1 Januari 2000

| Wilayah | Di data |
|---|---|
| Serbia, Montenegro, Kosovo | satu negara, `yug` |
| Sudan Selatan | bagian `sdn`, jadi provinsi kedua |
| Krimea | Ukraina |
| Hong Kong dan Makau | Tiongkok |
| Timor Timur | pemerintahan PBB, bukan negara di daftar game, tidak punya tetangga |
| Tepi Barat dan Gaza | bukan negara di daftar game; Israel tetap bertetangga dengan Mesir dan Yordania |

## 5. Pilihan yang masih milik Ardial

1. **Sahara Barat.** Natural Earth dan peta game memakai garis kendali: bagian barat ikut Maroko, bagian timur kosong. Jadi Maroko dan Mauritania tidak bertetangga.
2. **Kashmir** mengikuti kendali di lapangan: Pakistan bertetangga dengan Tiongkok, India tidak dengan Afganistan.
3. **Taiwan, Somaliland, Siprus Utara:** Taiwan negara sendiri seperti di daftar game, dua lainnya ikut Somalia dan Siprus.
4. **Wilayah seberang laut** seperti Guyana Prancis, Ceuta, dan Melilla tidak memberi tetangga. Kalau Guyana Prancis dihitung, Brasil bisa menyerang Prancis lewat darat.
5. **Krimea di gambar peta.** Tekstur ID (`world_z0_id.png`) mewarnainya sebagai Rusia. Datanya sudah benar, gambarnya belum.

## 6. Pemeriksaan

- 299 pasangan negara cocok dengan daftar batas CIA World Factbook. Empat beda disengaja dan dicatat di `factbook_land_borders.json`. Pencocokan memakai edisi masa kini yang dipetakan ke negara tahun 2000, karena edisi 2000 tidak bisa dibuka dari cloud.
- Konverter dijalankan ulang: berkas data selain `countries.json` dan `war.json` isinya sama.
- Data yang sama dan seed yang sama dijalankan dua kali: hasilnya sama persis. Di `proto3` hanya `fuelCost` yang berubah.
- Tes proyek dijalankan di cloud lewat pengganti NUnit kecil buatan sendiri: 756 lulus, 0 gagal (Core 124, Data 123, Trade 29, Actors 51, War 40, Economy 64, Events 15, Research 25, Society 44, Sim 226, Console 15).
- Peta 16 negara (`world2000_subset`): perang 3 kali per percobaan sebelum, 1 sampai 5 sesudah. Output 2025 $42,6 sampai $49,5 triliun sebelum, $46,5 sampai $50,9 triliun sesudah.
- Waktu hitung per minggu: naik sekitar 11% pada 6 tahun pertama, diukur di komputer cloud. Ukur di ponsel dengan `tools/bench`.

Simulasi 192 negara, seed 1, 2, 3 selama 50 tahun. Kolom ketiga memakai perbatasan, 28 laut, pembetulan pemisahan wilayah, dan bahan bakar hemat. Kolom terakhir menambah aturan bagian 9 dan itulah isi cabang ini:

| Hal | Sebelum | Tanpa aturan mencaplok | Isi cabang |
|---|---|---|---|
| Perang yang dimulai sampai 2050 | 57 sampai 63 | 89 sampai 99 | 45 sampai 48 |
| Di antaranya antartetangga darat di dunia nyata | 8 sampai 11 | 67 sampai 68 | 36 sampai 40 |
| Di antaranya tidak terhubung darat maupun laut dekat | 41 sampai 46 | 0 | 0 |
| Perang yang berlangsung 8 tahun atau lebih | 11 sampai 16 | 1 sampai 3 | 1 sampai 5 |
| Provinsi direbut selama perang | 50 sampai 53 | 115 sampai 134 | 53 sampai 54 |
| Negara dicaplok sampai hilang | 47 sampai 48 | 83 sampai 93 | 0 |
| Negara yang masih hidup 2025 / 2050 | 155 / 146 sampai 149 | 131 sampai 135 / 111 sampai 116 | 192 / 192 |
| Output dunia 2025 | $69,0 sampai $69,7 triliun | $68,0 sampai $68,8 triliun | $71,5 sampai $72,9 triliun |
| Output dunia 2050 | $130 sampai $143 triliun | $160 sampai $168 triliun | $160 sampai $166 triliun |
| Amerika Serikat 2025 | $21,7 sampai $22,5 triliun | $20,5 sampai $21,7 triliun | $21,1 sampai $22,7 triliun |
| Dagang per output dunia 2025 | 15,7 sampai 16,2% | 16,7 sampai 17,9% | 15,3 sampai 16,0% |
| Krisis utang 2025 | 29 sampai 33 negara | 24 sampai 28 negara | 43 sampai 48 negara |
| Indonesia 2025 | $410 sampai $430 miliar | $390 sampai $430 miliar | $420 sampai $450 miliar |
| Tiongkok 2050 | $16 sampai $18 triliun | $19 sampai $23 triliun | $20 sampai $25 triliun |
| Jerman 2050 | $4,9 sampai $5,2 triliun | $2,8 sampai $4,1 triliun | $4,5 sampai $5,0 triliun |

Output 2025 sekitar 4% di atas setelan awal $69 triliun, dan krisis utang naik dari sekitar 20% ke 24% negara yang hidup, karena negara kecil tidak lagi hilang.

Ekonomi tidak disetel ulang.

## 7. Pemisahan wilayah: sudah dibetulkan

`SecessionNaming.PopShare` dan `Annexation.Transfer` dulu menjumlah pangsa provinsi tanpa melihat ukuran negara asalnya, jadi Luksemburg dihitung sebesar satu negara penuh. Prancis turun dari $2,1 ke $1,2 triliun setelah Luksemburg lepas, dan Tiongkok dari $13,4 ke $3,1 triliun setelah Laos dan Thailand lepas. Sekarang tiap provinsi ditimbang dengan `HomeScale`, yaitu jumlah kapasitas negara asalnya. Dengan data yang sama, output Tiongkok tahun 2050 naik dari $7 sampai $12 triliun menjadi $14 sampai $18 triliun, dan Jerman dari $0,7 sampai $1,4 triliun menjadi $2,0 sampai $3,0 triliun.

`OccupationLevy` memakai pangsa provinsi dengan cara serupa. Belum diperiksa lebih jauh dan tidak diubah.

## 8. Perang laut macet: sudah dibetulkan

Pendaratan memakan bahan bakar `fuelCost` × armada tiap minggu. Dengan nilai lama 0,2, bahan bakar habis sebelum 40 minggu yang dibutuhkan untuk merebut provinsi, dan makin besar armadanya makin cepat habis. Contoh: Amerika Serikat menyerang Antigua dan Barbuda pada 2013 dengan bahan bakar 4.296, habis dalam setahun, lalu perangnya terbuka sampai 2050 dan ekonominya tertahan. Dengan laut yang kecil ini terjadi di dua dari tiga seed, jadi output dunia 2025 turun ke $60 triliun.

Atas persetujuan Ardial, `fuelCost` menjadi 0,02. Perang laut sekarang selesai dan output 2025 kembali.

Dengan perang yang bisa selesai, negara lebih sering direbut. Itu ditangani di bagian 9.

## 9. Negara komputer jarang mencaplok (D-163)

Di cabang `pendudukan-negara-kalah`, ganti rugi di bagian ini sudah diganti masa pendudukan; lihat [handoff 19](19-pendudukan.md).

Ardial memilih "Lebih jarang" pada 24 Des 2026. Sebab lamanya ada dua:

- Mesin keputusan menilai wilayah dari `ResourceShare`, yang jumlahnya 1 di setiap negara. Liechtenstein jadi bernilai sebesar satu negara penuh, dan hampir semua perang dimulai karena itu.
- Kemenangan total selalu berakhir dengan pencaplokan, padahal sebagian besar negara hanya punya satu provinsi.

Sekarang:

- **Nilai wilayah** (`Sphere`, `HomeScale.Land`) sebanding dengan ukuran ekonomi negara asalnya.
- **Akhir perang** (`Victory`): negara komputer mengambil ganti rugi, menandatangani gencatan senjata, lalu mundur. Negara yang kalah tetap ada dan dihitung sebagai pengaruh pemenang sampai gencatan senjata habis, jadi perang masih punya alasan.
- **Pencaplokan** terjadi bila lawan yang sama sudah kalah total berulang kali (`defeatsToAnnex`), atau kedua pihak berasal dari negara yang sama.
- **Pemain** tetap mencaplok setelah menang total, seperti sebelumnya. Bila pemain yang kalah total dari negara komputer, aturan yang sama berlaku: pemain membayar ganti rugi dan negaranya tetap ada.

Angkanya di `settlement` dalam `tools/world2000/war_tuning.json`, disalin konverter ke `war.json`. `proto3` tidak punya bagian itu, jadi di sana kemenangan total tetap berarti pencaplokan.

Dua percobaan 100 tahun: 75 dan 91 perang, dan 3 negara dicaplok di masing-masing, yang pertama pada 2051. Dengan `defeatsToAnnex` 2, dalam 50 tahun ada 4 sampai 6 negara yang dicaplok. Angka 3 dipakai karena paling dekat dengan dunia nyata.

## 10. Pemasangan

1. Gabungkan cabang ini setelah `ekonomi-dolar`. Bila `countries.json` atau `war.json` konflik, ambil versi mana pun lalu jalankan konverter dan `check_borders.py`.
2. Jalankan tes, linter, lalu `tools/sync/sync_sim_dlls.ps1`.
3. Simpanan lama memutar ulang perintah, jadi berakhir di dunia yang berbeda.
4. Tes baru: `World2000BorderTests`, `SecessionScaleTests`, `ProvinceScaleTests`, `VictoryTests`.

## Sumber

- Natural Earth 1:10m v5.1.2, domain publik: https://github.com/nvkelso/natural-earth-vector
- CIA World Factbook, domain publik, lewat https://github.com/factbook/factbook.json (CC0), hanya untuk mencocokkan
- CShapes 2.0 tidak dipakai karena lisensinya melarang penggunaan komersial. Rincian lisensi: `sources/world2000/borders/borders.source.json`
