# Penduduk dan ekonomi sampai 2500

Keputusan: D-173. Status 24 Des 2026: **kode dan data jadi, uji sampai 2500 belum selesai.** Dibangun di atas `fde9a05` ditambah tuas ekonomi (D-167). C# di `src/` berubah, jadi DLL perlu dibangun ulang. Tidak ada berkas data baru, tetapi `world.json`, `growth.json`, dan `actors.json` di `data/world2000` harus ikut tersalin ke `StreamingAssets`. **Belum dijalankan:** NUnit asli, linter, CSharpier, Unity, ponsel.

## 1. Penyebabnya

Diuji dengan mematikan satu dugaan setiap kali. Negara komputer dibuat diam, benih 1, dan yang dihitung adalah negara dalam krisis utang pada tahun 2200:

| Yang diubah | Negara krisis |
|---|---|
| Apa adanya | 135 |
| Tanpa cadangan alam yang habis | 149 |
| Tanpa perubahan iklim | 129 |
| Tanpa beban pensiun | 67 |
| Umur lansia dibetulkan | 32 |

1. **Lansia hampir tidak meninggal.** Mereka hidup rata-rata 30 sampai 40 tahun lagi setelah umur 65. Pangsa lansia dunia 24% pada 2025 (aslinya 10%) dan 40% pada 2100. Pekerja habis, dan beban pensiun membuat negara berutang.
2. **Jumlah penduduk tidak ikut susunan umur.** `Demography.Step` memakai satu angka kematian untuk semua umur.
3. **Negara komputer tidak pernah menganggap melunasi utang itu berguna.** Utang hanya tercatat sebagai risiko, dan risiko hanya dihitung bila memburuk. Selain itu skala utangnya dibuat untuk tiga negara besar rekaan, padahal keluaran negara tengah di dunia 2000 sekitar seperduapuluhnya, jadi utang negara kecil tampak nyaris nol. Baru kelihatan setelah nomor 1 dibetulkan: krisis tetap naik ke sekitar 100 negara.

Catatan tentang ukurannya: yang menyusut adalah output dalam satuan simulasi (`Finance.Output`). Dalam dolar, yang dilihat pemain, output dunia tidak pernah menyusut karena produktivitas terus naik.

## 2. Perbaikannya

| Bagian | Isi | Tempat angkanya |
|---|---|---|
| Kematian menurut umur | Anak dan pekerja jarang meninggal, lansia jauh lebih sering. Jumlah penduduk memakai angka yang sama | `world.json`, `population.ageStructure.youngerDeathMultiplier`, `elderlyDeathMultiplier` |
| Menjelang pensiun | Usia kerja punya bagian tua, dan hanya bagian itu yang pensiun. Negara muda menua setelah generasinya sampai di sana | `ageStructure.seniors` |
| Rumah kosong | Bila penduduk menyusut, kelahiran sedikit naik sampai penyusutan mendatar. Hilang bila pendatang mengisi | `ageStructure.homes` |
| Beban pensiun | Batas mulainya diturunkan, karena pangsa lansia kini lebih kecil dan mirip aslinya | `ageStructure.defaultShares` |
| Laju pertumbuhan | Disetel ulang supaya PDB 2025 dan 2050 tetap mirip data asli | `growth_tuning.json` |
| Melunasi utang | Turunnya utang ikut dinilai baik, dengan skala yang cocok untuk negara kecil. Ini hanya data: `scoring.objectives` dan `forecast.debtOutputReference` | `economy_tuning.json`, blok `actors` |

- Tidak ada mekanisme yang dihapus dan tidak ada bonus pertumbuhan tetap.
- Semua kunci baru boleh tidak ada. Tanpa kunci itu hitungannya sama dengan dulu, jadi `data/proto3` tidak berubah.
- Saran penasihat dan mode otomatis pemain memakai penilaian yang sama, jadi keduanya kini juga menyarankan melunasi utang.
- **Simpanan lama** memutar ulang perintah dari awal, jadi dunianya akan berbeda dari saat disimpan.

## 3. Alur kode

- `AgeRules` memegang aturan umur. `SeniorRules` dan `HomeRules` berkas baru. `PopulationLoader` membacanya.
- `AgeStructure` punya dua isi baru, `Senior` (pangsa menjelang pensiun) dan `Room` (kelonggaran rumah). Keduanya ikut di `Clone()`. Salinan dunia yang lain harus membawanya juga.
- `AgeStructure.CrudeDeath` dipakai `Demography.Step`, jadi umur dan jumlah penduduk selalu sejalan.
- `MigrationNodes` memanggil `Age.Resettle` setelah perpindahan.
- `data/world2000*` dihasilkan `tools/world2000/convert_world2000.py`. Fungsi `overlay` menimpakan blok `population` dan `actors` dari `economy_tuning.json`.

## 4. Pemeriksaan

Semua angka dari dunia 192 negara, negara komputer semua, dan sudah memakai tuas ekonomi D-167. Uji dihentikan sebelum selesai: benih 1 sampai 2180, benih 2 sampai 2175, benih 3 sampai 2190.

| | Benih 1 | Benih 2 | Benih 3 |
|---|---|---|---|
| Output nyata 2025, juta satuan | 2,64 | 2,66 | 2,63 |
| Output nyata 2050 | 3,15 | 3,11 | 3,08 |
| Output nyata 2100 | 3,14 | 3,12 | 3,18 |
| Output nyata 2175 | 2,93 | 2,82 | 3,00 |
| Output dunia 2025, triliun dolar | 79,9 | 81,0 | 79,6 |
| Output dunia 2050, triliun dolar | 178 | 175 | 169 |
| Negara krisis utang 2025 | 24 | 28 | 28 |
| Negara krisis utang 2100 | 34 | 33 | 46 |
| Negara krisis utang 2175 | 53 | 72 | 58 |
| Pangsa lansia 2175 | 20% | 20% | 20% |
| Stabilitas tengah 2175 | 50% | 50% | 48% |
| Pangsa negara terbesar 2175 | 25% | 26% | 14% |

Pembanding sebelum perbaikan, benih 1 di `ef76f57`: output nyata 1,99 pada 2025, 2,02 pada 2100, 1,42 pada 2200, dan 0,47 pada 2500. Negara krisis utang 49 pada 2025, 96 pada 2100, 135 pada 2200. Tuas D-167 tanpa perbaikan ini: 121 dan 83 negara krisis pada 2100 (benih 1 dan 2).

- **Belum terbukti:** keadaan setelah 2190. Output nyata turun pelan sejak 2075 (sekitar 6 sampai 13% dalam seratus tahun), dan jumlah krisis masih merambat naik.
- **Tuas pada 2175:** hukum kerja ketat 4 sampai 8% negara, subsidi energi bersih 32 sampai 42%, subsidi pangan 41 sampai 47%, kepemilikan negara penuh 4 sampai 5%. Tidak ada tuas baru yang dipakai hampir semua negara. Pemeriksaan pada 2500 di handoff 22 bagian 6 belum diulang.
- **Turun mendadak:** beberapa dunia kehilangan 10 sampai 20% output dalam setahun lalu pulih. Dalam satu kasus yang ditelusuri, penyebabnya perang besar di Cina. Di benih 2 terjadi 2118 dan 2142, dan yang ini belum ditelusuri. Kejadian serupa ada juga tanpa perubahan utang.
- **Setelan utang yang dicoba** (benih 1): bobot -0,5 terlalu lemah, -1,5 menghasilkan 45 krisis pada 2150, -3 menghasilkan 34. Menambah kepercayaan pemberi pinjaman sebagai tujuan dicoba sekali, dan dunia itu justru dilanda perang besar, jadi tidak diteruskan. Tanpa perbaikan skala, hasilnya kira-kira setengah jalan.
- **Tes proyek** lewat pengganti NUnit, bersama tuas: semua tes selain Sim lulus, dan Sim bagian 0 sampai 3 dari 6 lulus. Bagian 4 dan 5 lulus tanpa tuas, tetapi belum dijalankan bersama tuas.
- **Waktu hitung** per minggu sebelum dan sesudah belum dibandingkan.
- **Keluaran konverter** sama isinya dengan data di repo.
- Alat uji dan cara memakainya: [docs/lanjut/ekonomi](../lanjut/ekonomi/README.md).
