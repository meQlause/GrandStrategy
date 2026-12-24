# Penduduk dan ekonomi sampai 2500

Keputusan: D-168. Status 24 Des 2026: **SELESAI, siap digabung.** Dibangun di atas `93ff048`. C# di `src/` berubah, jadi DLL perlu dibangun ulang. Tidak ada berkas data baru, tetapi `world.json`, `growth.json`, dan `actors.json` di `data/world2000` harus ikut tersalin ke `StreamingAssets`. **Belum dijalankan:** NUnit asli, linter, CSharpier, Unity, ponsel.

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

HASIL_UJI
