# 29. Pohon riset besar

Status: kode dan data lengkap, uji keseimbangan sampai 2500 belum selesai, belum digabung ke `main`, belum dibuka di Unity (2026-12-24). Keputusan: D-172. Bahan lanjutan: `docs/lanjut/riset/`.

## Isi

| Bagian | Letak |
|---|---|
| Teknologi, cabang, lajur, keluarga prosedural | `data/world2000/technologies.json` (salinan sama di `world2000_subset`) |
| Laju, fokus, saluran efek, tingkat turunan | `data/world2000/research.json`, bagian `tree` |
| Drone | `stocks.json`, `recipes.json`, `rankings.json`, `war.json` bagian `drones`, kapasitas di `countries.json` |
| Mesin pohon | `src/Research/Tech*.cs` |
| Pemuat dan pemeriksa data | `src/Data/TechLoader.cs`, `TechRulesLoader.cs`, `TechCheck.cs`, `DroneLoader.cs` |
| Sambungan ke simulasi | `src/Sim/TechDesk.cs`, `ResearchTech.cs`, `TechFocusStep.cs`, `TechNeeds.cs`, `DroneStrike.cs` |
| Bacaan untuk layar | `Simulation.Tech` (`TechBoard`), `CountrySnapshot.Techs` |
| Perintah pemain | `PlayerDesk.SetResearchFocus`, `SetResearchGoal`, `SetResearchDesign` |
| Layar | `unity/Assets/Scripts/UI/Tech/` |

`data/proto3` tidak punya pohon dan tetap memakai cabang bertingkat yang lama. Tanpa `technologies.json`, `Simulation.Tech` bernilai kosong.

## Cara kerja

1. Tiap dunia menyusun pohonnya sekali dari seed: teknologi tetap ditambah keluarga yang hidup di dunia itu.
2. Tiap bulan kapasitas riset negara dibagi ke cabang menurut fokusnya. Tiap cabang mengerjakan satu teknologi.
3. Teknologi selesai: poinnya masuk ke saluran efek, lalu saluran itu menulis pengali ke `ModifierSet` negara (sumber `riset:<saluran>`).
4. Bila teknologi itu tercatat di `tree.lines`, tingkat cabang lama ikut naik. Peta, rudal, nuklir, AI, dan kota membaca `TechTiers` seperti sebelumnya.
5. Saluran ekonomi mulai dari nol di tahun 2000, supaya kalibrasi dolar D-161 tidak bergeser. Saluran perang tidak, karena perbedaan mutu tentara tahun 2000 memang nyata.

`TechDesk.Fork` untuk ramalan berbagi hitungan "berapa negara sudah punya" dengan dunia asli dan tidak mengubahnya. Untuk salinan dunia penuh, `TechWorld.Clone` sudah ada dan `TechState.Clone` menyalin semua isi negara.

## Menambah teknologi

Tambah satu baris di `technologies.json` (dua folder data), dengan `needs` berisi kelompok syarat: semua kelompok wajib, dan satu saja dari tiap kelompok cukup. Pemeriksa menolak id kembar, syarat yang tidak dikenal, lajur yang salah, dan rancangan tanpa bobot lengkap. Peta bisa memakai `{"source": "tech", "key": "<id>", "min": 1}`.

## Hasil pengukuran (2026-12-24)

- **Tes:** 903 tes lulus, 0 gagal, pada kode terakhir, dengan pengganti NUnit.
- **Kecepatan:** setahun simulasi 192 negara 3,29 detik dibanding 3,09 detik di `main`, sekitar 6% lebih lama. Minggu pergantian tahun sekitar 10% lebih lama. Diukur sebelum `TechPlanner` ditambahkan.
- **Keseimbangan, setelan sekarang:** dua seed baru berjalan sampai 2105 dan 2106. Tahun 2105: tiap cabang menjadi fokus utama 16 sampai 55 negara, dunia menguasai 393 dari 935 teknologi, negara tengah 232, negara terdepan 380, dan 191 dari 192 negara masih ada. Tidak ada rancangan yang dipilih lebih dari 90% negara.
- **Keseimbangan, setelan sebelumnya:** dua seed sampai 2220. Hasil ekonomi dan jumlah penduduk dunia sama atau lebih tinggi dari `main`. Belum ada setelan yang dijalankan sampai 2500.
- **Fokus cabang:** setelah 50 tahun cabang utama maju sekitar 10 tahun lebih awal. Pengaruhnya pada kekuatan perang masih kecil (darat 46 banding 44).
- **Drone:** drone matang melukai sekitar 0,3% sampai 0,7% pasukan yang tidak siap tiap minggu, dan menghabiskan 40% sampai 60% stoknya dalam 12 minggu.

## Yang belum

- **Belum dicoba di Unity atau ponsel.** Skripnya dikompilasi terhadap pustaka acuan Unity 2021.3, bukan Unity 6.
- Linter penuh, CSharpier, dan NUnit asli belum dijalankan; tes memakai pengganti NUnit.
- Logo per teknologi dibuat di tugas lain. Sekarang tiap simpul memakai ikon cabang atau lajur (`TechIcons.cs`).
- Opsi hukum per teknologi, kecelakaan teknologi berisiko, dan lisensi varian belum ada.
- Penasihat otomatis belum menyetel fokus riset pemain. Tanpa pilihan pemain, semua cabang dibagi rata.
