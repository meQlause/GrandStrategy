# Lanjutan: aset dan logo prosedural

Catatan untuk siapa pun yang melanjutkan. Isi teknisnya ada di [handoff 27](../../handoff/27-aset-prosedural.md), keputusannya D-170. Setelah masuk main dan semua langkah di bawah selesai, folder ini boleh dihapus.

## Keadaan

- Kodenya selesai dan ada di empat commit setelah main `fde9a05`: modul `src/Shapes`, pemasangan di peta, `TechLogos`, dan dokumen.
- 86 jenis aset, 1.106 logo (semua teknologi di `alat/daftar-teknologi.csv`, ditambah cabang dan lajur).
- Gambar tampilan yang sudah dilihat pengguna ada di `gambar/`. Setelah gambar 1 sampai 5, pengguna setuju dan meminta jenisnya diperbanyak. Untuk gambar 6 sampai 14 belum ada komentar. Gambar 7, 8, 9, dan 12 dibuat ulang setelah 17 jenis diberi bentuk khusus 2500.

## Menggabungkan ke main

- Main sudah bergerak ke `7132b30` (tuas ekonomi). Dicoba digabung: bentrok hanya di `docs/design/01-decisions.md`. Simpan semua barisnya.
- Dengan `lanjut/ekonomi`, bentrok hanya di `01-decisions.md` dan `docs/handoff/README.md`.
- Dengan versi awal animasi krisis, bentrok hanya di dua dokumen itu, dan gabungan kodenya terkompilasi. Dengan versi awal waktu realtime, bentrok hanya di `01-decisions.md`; gabungan kodenya belum dikompilasi.
- Animasi krisis memakai id unit `ifv`, `recon_light`, `apc_wheeled`, `frigate`, dan `corvette_patrol`. Jangan diganti.
- Beberapa skrip di `Map/Props` memakai akhir baris CRLF. Pertahankan.
- Sebelum membuka Unity: `dotnet build GrandStrategy.sln -c Release`, lalu `tools/sync/sync_sim_dlls.ps1`. Tanpa `GS.Shapes.dll`, skrip Unity tidak terkompilasi.

## Setelah pohon riset masuk

1. Di `UI/Tech/TechIcons.cs` milik pohon riset, tambahkan di akhir dua fungsi `Show`: `TechLogos.Show(target, node.TechId)` dan `TechLogos.Show(target, branch.BranchId)`. Nama fungsi ini dari rancangan pohon riset, jadi cocokkan dengan kode yang masuk. Logo sudah berwarna perunggu dengan latar transparan dan mengisi sekitar 58 persen bagian tengah `medali`.
2. Pastikan `MapState.Readers` punya sumber `tech` yang memberi 1 bila negara menguasai teknologi itu, misalnya `snap.Techs.Knows(key) ? 1f : 0f`. `ladders` di `forge.json` sudah memakainya. Sebelum itu ada, zaman aset mengikuti tingkat kecerdasan buatan negara.
3. Cocokkan id teknologi yang masuk dengan `alat/daftar-teknologi.csv`. Id tetap yang baru perlu baris di `Resources/Map/TechLooks/<cabang>.json`. Id yang tidak dikenal memakai logo lajur, lalu logo cabang.
4. Cocokkan juga id di `ladders` pada `forge.json`.

## Belum diperiksa

Unity 6, ponsel, memori, waktu GPU, dan seluruh tes proyek setelah digabung.

## Diketahui kurang

- Pembagian negara ke zona iklim (untuk warna loreng) ditulis tangan di `zones`, karena simulasi belum punya iklim per negara.
- Beberapa bentuk melewati batas 300 segitiga pada jarak jauh. Yang tertinggi tank sekitar 2070, 900 segitiga.
- `alat/ucomp.sh` memakai UnityEngine 2021.3 dan pengganti URP serta UI, jadi bukan bukti lolos di Unity 6.

## Alat (`alat/`)

`bash docs/lanjut/aset/alat/pasang.sh` menyiapkan semuanya di `~/work/aset`. Perlu .NET 8, Python dengan numpy dan Pillow. Yang bertanda * perlu tambahan.

| Alat | Guna |
|---|---|
| `roster.py` | bentuk semua model peta pada tujuh zaman dan tiga jarak, laporkan kegagalan dan jumlah segitiga |
| `lint.sh` | CSharpier, analyzer, dan aturan lint untuk `src/Shapes` di worktree `~/work/real` |
| `ucomp.sh` * | kompilasi semua skrip Unity terhadap modul UnityEngine (paket NuGet UnityEngine.Modules 2021.3.33, taruh di `~/work/unity/um`), setelah `src/Sim`, `src/Land`, dan `src/Shapes` dibangun di `~/work/real` |
| `sheets.py`, `go.sh`, `shot.py` * | susun dan render lembar contoh dengan Blender (`bpy`) |
| `glshot.py` * | gambar lembar yang sama dengan shader asli (glslang, spirv-cross, moderngl) |
| `mk6.py`, `pics.py` | beri label pada lembar contoh |
| `looks.py`, `logosheet.py` | lembar logo per cabang |
