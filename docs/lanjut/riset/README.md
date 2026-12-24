# Bahan lanjutan pohon riset

Tujuan: semua yang dibutuhkan untuk melanjutkan pohon riset dan tidak ada di kode.
Status: pekerjaan berhenti 2026-12-24, belum digabung ke `main`. Hapus folder ini setelah pohon riset masuk `main`.
Terkait: [handoff 29](../../handoff/29-pohon-riset.md) · D-172 di [keputusan](../../design/01-decisions.md)

## Isi

| Berkas | Guna |
|---|---|
| `1-cabang-militer-udara.jpg`, `2-semua-cabang.jpg`, `3-energi-tahun-2175.jpg` | Rupa layar yang dituju |
| `daftar-teknologi.csv` | 1.009 id: 367 teknologi tetap dan 642 dari 156 keluarga prosedural. Id tidak boleh berubah, karena logo dan peta memakainya |
| `pembangkit/` | Pembuat `technologies.json` dan bagian `tree` di `research.json` |
| `uji/` | Pengganti NUnit, pemeriksa aturan, dan alat ukur |
| `layar/` | Penggambar layar tiruan dari bacaan simulasi (PIL) |

Semua skrip berisi jalur mutlak (`/home/user/grandstrategy`, `/root/work`, `~/work`) dari komputer lama. Sesuaikan dulu. Di komputer lama folder `uji/` tersebar: `nunit`, `runner`, dan `*.sh` di `~/work/shim`, `lab` di `~/work/lab`, `drone` di `~/work/dlab`, `fokus` di `~/work/flab`, `aturan` di `~/work/rr`. Berkas C# dan proyeknya diberi akhiran `.txt` supaya tidak ikut diperiksa linter repo; hapus akhiran itu saat dipakai.

## Mengubah teknologi

`tech.dsl` memuat teknologi tetap, `fam.dsl` memuat keluarga. Dari folder `pembangkit`:

1. `python3 write_data.py`, lalu salin `technologies.json` ke `data/world2000/`.
2. `python3 write_rules.py` menulis bagian `tree` di `research.json`. Angka penyetelan (laju, fokus, saluran) ada di sini.
3. Dari akar repo, `python3 subset.py` menyalin hasilnya ke `data/world2000_subset/`.

Drone di `stocks.json`, `recipes.json`, `rankings.json`, `war.json`, dan `countries.json` ditulis tangan di `world2000`; `subset.py` menyalinnya.

## Menguji

- `uji/mk.sh WORK <folder>` membangun salinan tanpa paket NuGet, `uji/t.sh <folder>` menjalankan semua tes. Ini pengganti saja. Bila paket asli bisa dipasang, pakai `dotnet test` dan linter repo.
- `uji/lab/build.sh <nama>` membangun penjalan keseimbangan, dengan salinan repo di `~/work/<nama>`. Argumennya: folder data, seed, jumlah tahun, awalan berkas hasil. Hasilnya `.csv` (tiap negara tiap tahun), `.log` (kecepatan), `.tech` (kemajuan pohon), `.eff` (fokus dan pengali), dan bacaan layar `.board.*.json`.
- `uji/fokus` membandingkan fokus militer dengan fokus rata. `uji/drone` mengukur pengaruh drone.
- `uji/unity.sh` mengompilasi skrip Unity terhadap DLL acuan. DLL dan berkas tiruannya tidak disertakan.

Yang perlu dilihat pada uji 2500: tidak ada dekade tanpa penemuan, tidak ada cabang yang tidak pernah menjadi fokus, tidak ada rancangan di atas 90%, hasil ekonomi dan penduduk dunia tidak di bawah `main`, dan pohon tidak habis sebelum 2500. Setahun butuh 3 sampai 4 detik, jadi satu seed sampai 2500 sekitar setengah jam.

## Bentrok saat digabung

Branch ini berdiri di atas `fde9a05`. `main` sudah maju ke `7132b30` (tuas ekonomi). Dari gabungan percobaan, berkas yang bentrok: dengan `main` `01-decisions.md` dan `ClimateStep.cs`; dengan `lanjut/gabung` ditambah `GrowthStep.cs`; dengan `lanjut/aset` `01-decisions.md`, `09-research-tech.md`, `docs/handoff/README.md`, dan `Tech.meta`; dengan `lanjut/ekonomi` `01-decisions.md`, `docs/handoff/README.md`, dan `ClimateStep.cs`. Berkas lain di tabel ini tergabung sendiri tetapi tetap perlu diperiksa.

| Dengan | Berkas | Yang benar |
|---|---|---|
| Tuas (sudah di `main`) | `PlayerCommandKind.cs`, `PlayerDesk.cs`, `ClimateStep.cs`, `LeverSections.cs`, `convert_world2000.py`, dokumen | Simpan keduanya. Jenis perintah baru selalu di akhir enum, karena simpanan menyimpan nomornya |
| Realtime (`lanjut/gabung`) | `ModelSet.cs`, `Simulation.cs`, `TechWindow.cs`, `TechDetail.cs` | `TechDesk` memegang keadaan dunia (`_month`, `_world`), jadi harus ikut aturan `Forkable` dan disambung ulang di `Simulation.Rewire`. `Fork` untuk ramalan berbagi `_world` lewat `Watch()`; salinan dunia penuh harus memakai `TechWorld.Clone()`. `TechState.Clone` menyalin semua, `_start` sengaja dipakai bersama. Perintah pemain di layar harus lewat `context.Order(...)`, bukan `context.Sim.Player`. Jalankan `WorldForkTests` |
| Ekonomi (`lanjut/ekonomi`) | `growth.json`, umur, kematian | Pohon menurunkan `mortalitas` lewat saluran `mati`, paling banyak 18%, mulai dari nol di tahun 2000. Batasnya boleh disetel |
| Aset (`lanjut/aset`) | `map_assets.json`, `Tech.meta`, `TechIcons.cs` | Simpan sumber syarat `tech`. Untuk `unity/Assets/Scripts/UI/Tech.meta` simpan satu guid saja. Pasang logo seperti di bawah |

## Logo

Kelas `TechLogos` ada di `lanjut/aset`. Setelah branch itu masuk, tambahkan satu baris di akhir masing-masing fungsi `Show` di `unity/Assets/Scripts/UI/Tech/TechIcons.cs`:

```csharp
TechLogos.Show(target, node.TechId);
TechLogos.Show(target, branch.BranchId);
```

Baris pertama untuk fungsi yang menerima `TechNode`, baris kedua untuk yang menerima `TechBranch` (ubah dulu badan `=>` menjadi blok). Sebelum itu simpul memakai ikon cabang atau lajur.

## Yang sudah dicoba dan tidak dipakai

- Fokus yang hanya membagi waktu riset hampir tidak terasa, karena cabang utama tertahan syarat di cabang lain. Karena itu `TechPlanner` meminjamkan waktunya ke cabang yang menahan.
- Awal keluarga prosedural yang diacak bebas meninggalkan dekade kosong setelah 2120. Sekarang awalnya disebar per cabang.
- Kabut menurut tahun saja menutup hampir seluruh layar setelah 2100. Sekarang delapan langkah berikutnya di tiap cabang selalu terlihat.
- Kerugian rancangan yang menumpuk di beberapa saluran menekan modal usaha dunia. Sekarang disebar bergiliran.

## Masalah yang diketahui

- Simpanan lama terbuka, tetapi dunianya dihitung ulang dengan aturan baru, jadi tidak sama. Pilihan arah rancangan lama diabaikan.
- Setelan terakhir belum pernah berjalan melewati 2106.
- Penduduk dunia yang turun dan krisis utang di akhir abad ke-21 juga ada di `main`; itu urusan `lanjut/ekonomi`.
