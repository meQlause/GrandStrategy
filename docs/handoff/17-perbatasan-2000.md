# Perbatasan dan laut tahun 2000

Tujuan: tetangga darat dan laut tiap provinsi mengikuti peta asli per 1 Januari 2000 (D-02, D-15, D-97).
Status 24 Des 2026: selesai di cabang `perbatasan-tahun-2000`, di atas `ekonomi-dolar` 446cfb6. Hanya data dan alat Python yang berubah, tanpa C#. **Belum dijalankan:** tes proyek lewat NUnit, linter, Unity.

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

Dari data game, hanya `countries.json` di `data/world2000` dan `data/world2000_subset` yang berubah, dan hanya `neighbours` serta `seaZone` di dalamnya. Jumlah provinsi tetap 256. `centre` dan `units` di `borders_2000.json` bisa dipakai untuk panah serangan dan tekstur ID provinsi.

## 3. Aturan yang dipakai

- **Darat:** dua provinsi bertetangga bila batasnya di peta minimal 0,3 km. Sungai dan danau di garis batas dihitung. Titik temu (Botswana dan Zambia) tidak dihitung.
- **Laut:** tetap empat laut yang sudah ada di game. Tiap provinsi masuk ke laut yang garis pantainya paling panjang; provinsi lain di negara yang sama boleh mengambil laut keduanya bila bagiannya minimal 40%. Laut Baltik dan Barents ikut Atlantik, Laut Hitam ikut mediterania, Laut Merah dan Teluk Persia ikut Hindia, perairan Indonesia selain sisi Samudra Hindia ikut Pasifik.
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
6. **Empat laut itu lebar.** Benin masih bisa menyerang Latvia karena sama-sama di Atlantik. Laut yang lebih kecil butuh lebih dari satu laut per provinsi, jadi perlu perubahan C# (`ProvinceTraits.SeaZone`, `TerritoryMap`, `SeaRoutes`, `WarCandidates`, `ActivePartners`).

## 6. Pemeriksaan

- 299 pasangan negara cocok dengan daftar batas CIA World Factbook. Empat beda disengaja dan dicatat di `factbook_land_borders.json`. Pencocokan memakai edisi masa kini yang dipetakan ke negara tahun 2000, karena edisi 2000 tidak bisa dibuka dari cloud.
- Konverter dijalankan ulang: berkas data selain `countries.json` isinya sama.
- Data yang sama dan seed yang sama dijalankan dua kali: hasilnya sama persis. `proto3` tidak berubah.
- Empat berkas tes yang memuat data 2000 (`StartRelationTests`, `StartRelationDriftTests`, `PlayerChoiceTests`, `World2000ScaleTests`) lulus lewat pengganti NUnit kecil di cloud.

Simulasi 192 negara, seed 1, 2, 3 selama 50 tahun:

| Hal | Sebelum | Sesudah |
|---|---|---|
| Perang yang dimulai sampai 2050 | 57 sampai 63 | 75 sampai 84 |
| Di antaranya antartetangga darat di dunia nyata | 8 sampai 11 | 63 sampai 69 |
| Di antaranya tidak terhubung darat maupun laut | 38 sampai 42 | 0 |
| Provinsi direbut | 50 sampai 53 | 89 sampai 103 |
| Negara yang masih hidup 2025 / 2050 | 155 / 146 sampai 149 | 142 sampai 147 / 129 sampai 137 |
| Output dunia 2025 | $69,0 sampai $69,7 triliun | $68,7 sampai $69,5 triliun |
| Output dunia 2050 | $130 sampai $143 triliun | $124 sampai $143 triliun |
| Dagang per output dunia 2025 | 15,7 sampai 16,2% | 15,5 sampai 16,0% |
| Krisis utang 2025 | 29 sampai 33 negara | 28 sampai 37 negara |
| Indonesia 2025 | $410 sampai $430 miliar | $410 sampai $430 miliar |
| Tiongkok 2050 | $16 sampai $18 triliun | $7 sampai $12 triliun |
| Jerman 2050 | $4,9 sampai $5,2 triliun | $0,7 sampai $1,4 triliun |

Ekonomi tidak disetel ulang. Peta 16 negara, 30 tahun: perang 3 kali per percobaan sebelum, 1 sampai 3 sesudah. Waktu per minggu naik sekitar 14% pada 12 tahun pertama, dan 2 tahun pertama hampir sama. Ukur di ponsel dengan `tools/bench`.

## 7. Temuan lain: pemisahan wilayah terlalu mahal

Jatuhnya Tiongkok dan Jerman setelah 2035 bertepatan dengan pemisahan wilayah kecil. `SecessionNaming.PopShare` menjumlah pangsa provinsi tanpa melihat ukuran negara asalnya, jadi Luksemburg dihitung sebesar satu negara penuh. Contoh: Prancis turun dari $2,1 ke $1,2 triliun setelah Luksemburg lepas, dan Tiongkok dari $13,4 ke $3,1 triliun setelah Laos dan Thailand lepas. Ini sudah ada sebelumnya (Rusia turun dari $1,2 ke $0,4 triliun setelah Swiss dan Vatikan lepas). Dengan perbatasan yang benar, jumlahnya naik dari 1 sampai 5 menjadi 6 sampai 7 kali per 50 tahun. Belum diperbaiki.

## 8. Pemasangan

1. Gabungkan cabang ini setelah `ekonomi-dolar`. Bila `countries.json` konflik, ambil versi mana pun lalu jalankan konverter dan `check_borders.py`.
2. Jalankan tes, linter, lalu `tools/sync/sync_sim_dlls.ps1`.
3. Simpanan lama memutar ulang perintah, jadi berakhir di dunia yang berbeda.
4. Tambah tes: tetangga selalu dua arah, negara tanpa pantai tidak punya `seaZone`, dan contoh pasangan (`afg` dan `alb` tidak, `idn` dan `mys` ya).

## Sumber

- Natural Earth 1:10m v5.1.2, domain publik: https://github.com/nvkelso/natural-earth-vector
- CIA World Factbook, domain publik, lewat https://github.com/factbook/factbook.json (CC0), hanya untuk mencocokkan
- CShapes 2.0 tidak dipakai karena lisensinya melarang penggunaan komersial. Rincian lisensi: `sources/world2000/borders/borders.source.json`
