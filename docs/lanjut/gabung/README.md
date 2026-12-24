# Bahan untuk melanjutkan penggabungan

Keadaan 24 Desember 2026. Folder ini hanya untuk serah terima. Hapus setelah semua bagian ada di `main`.

## Keadaan

| Tempat | Isi | Pemeriksaan |
|---|---|---|
| `main` di `7132b30` | Layar nilai simulasi (D-165), keruntuhan negara (D-166), tuas ekonomi (D-167), kota prosedural (handoff 25) | 892 tes NUnit asli lulus, 0 gagal. Tidak ada teguran analyzer atau format baru. Dengan data lama, hasil simulasinya sama dengan sebelum tuas masuk (7 tahun, benih 1 dan 2) |
| Branch ini, di atas `main` | Tiga perbaikan dan bacaan untuk animasi krisis (`d975249` sampai `0661c70`), lalu waktu realtime D-168 (`54e6235` sampai `b3a6162`) | Terkompilasi, dan skrip Unity terkompilasi dengan tiruan. `RealtimeClockTests`, `SaveReplayTests`, `TroubleReadingTests` lulus |

Handoff 22 masih menulis bahwa NUnit asli, linter, dan CSharpier belum dijalankan untuk tuas. Itu sudah dijalankan di `7132b30`, kecuali `check_rules.py`; batasnya diperiksa dengan `RulesRoslyn.cs`.

**Belum dijalankan untuk branch ini:** seluruh tes, analyzer, CSharpier, dan perbandingan dunia dengan `main`. `WorldForkTests` terakhir gagal di satu nama, `TroubleReading`. Nama itu sudah didaftarkan, tetapi tesnya belum diulang.

**Belum pernah dijalankan siapa pun:** Unity 6, shader di Unity, dan ponsel.

## Langkah berikutnya

1. Di branch ini jalankan `WorldForkTests`, `CollapseForkTests`, `RealtimeClockTests`, `SaveReplayTests`, lalu seluruh tes, analyzer, dan format.
2. Bandingkan sidik jari dunia dengan `main` (`fp.sh`, sekitar 8 tahun, benih 1 dan 2). Untuk tuas ditambah realtime saja sidiknya sudah pernah sama selama 40 tahun, tetapi belum diukur bersama `TroubleBook` dari animasi. Bila beda, lihat `yearly.csv` dan kronik dulu untuk tahu apakah hasil simulasinya ikut berubah.
3. Bila lulus, majukan `main` ke branch ini tanpa folder `docs/lanjut/`.
4. Gabungkan aset, lalu ekonomi, riset, krisis, dan animasi, satu per satu saat masing-masing siap. Periksa lagi setelah tiap bagian.

## Yang bentrok

- `docs/design/01-decisions.md` dan `docs/handoff/README.md` hampir selalu bentrok. Simpan baris dari kedua sisi.
- **Keadaan dunia baru di `src/`** (riset, ekonomi, krisis): kelasnya harus `Forkable` dan disebut di `Rewire`, atau didaftarkan di `NeverWrittenAfterBirth` di `WorldForkTests` bila tidak pernah berubah. `WorldForkTests` menyebut nama yang terlewat.
- **Perintah pemain baru di Unity** harus lewat `context.Order(world => ...)` atau `Session.Order(world => ...)`.
- **`StateChanged`** sekarang datang beberapa kali per detik. Pendengar yang berat harus memeriksa tahunnya dulu.
- **Berkas data baru** harus ada di `AndroidDataUnpacker.cs` dan punya `.meta` di dua folder `StreamingAssets/data_*`. `assets.py` memeriksanya.
- Beberapa berkas memakai akhir baris CRLF, misalnya `AtlasTerrainHD.shader` dan `MoverAnimator.cs`. Untuk patch, pakai `git am -3 --keep-cr --whitespace=nowarn`.
- **`lanjut/ekonomi`** memuat salinan tiga commit tuas yang sudah ada di `main`. Jangan merge seluruhnya, ambil hanya commit sesudah `957b0d5`. Dengan cara itu bentroknya hanya di `01-decisions.md`.
- **`lanjut/animasi`** memuat salinan tiga commit yang sudah ada di branch ini. Ambil hanya commit sesudah `9a98270`. Bentroknya juga hanya di `01-decisions.md`. Kode gabungan keduanya belum dikompilasi.

## Nomor

| Bagian | Keputusan | Handoff |
|---|---|---|
| Layar nilai simulasi | D-165 | 23 |
| Keruntuhan negara | D-166 | 21 |
| Tuas ekonomi | D-167 | 22 |
| Kota prosedural | tidak ada | 25 |
| Waktu realtime | D-168 | 24 |
| Animasi krisis | D-169 | 26 |
| Aset prosedural | D-170 | 27 |
| Krisis sampai 2500 | D-171 | 28 |
| Pohon riset | D-172 | 29 |
| Ekonomi jangka panjang | D-173 | 30 |

## Masalah lama

Ini sudah ada sebelum semua pekerjaan di atas (`ef76f57`), jadi `tools/lint/lint.ps1` gagal di `main`: 10 berkas belum diformat CSharpier (`alat/format-lama.txt`), 12 teguran analyzer (`alat/teguran-lama.txt`), dan sekitar 18 nama terlalu pendek atau berkas terlalu panjang. Rapikan setelah semua bagian masuk, supaya tidak bentrok.

## Alat

`alat/siapkan.sh <folder repo>` menaruh semuanya di `~/work` dan mengisi folder repo ke dalam skrip. Skripnya dibuat untuk Linux dengan `dotnet-sdk-8.0` versi 8.0.134 dari apt; ganti jalurnya di `mk.sh` dan `unity.sh` bila versinya lain. Berkas C# diberi akhiran `.txt` supaya tidak ikut diperiksa formatter repo.

| Skrip | Guna |
|---|---|
| `mk.sh <ref> <folder>` | Salinan bangun tanpa paket NuGet |
| `t.sh <folder>` | Semua tes dengan pengganti NUnit, 4 proses, sekitar 7 menit |
| `nunit.sh <folder>` | Tes dengan NUnit asli dalam Release. Bangun dulu. Ganti versi di `global.json` ke 8.0.100 hanya di pohon uji, jangan di-commit |
| `lint.sh` | CSharpier dan analyzer, dibanding teguran lama. Butuh worktree kedua di `~/work/real2`, dan berkas yang dirapikan disalin kembali ke repo |
| `fp.sh <folder>`, lalu `dotnet fp/bin/Release/net8.0/fp.dll <data> <benih> <tahun> -` | Sidik jari seluruh isi dunia tiap tahun |
| `unity.sh`, `editor.sh` `<folder bangun> <unity/Assets/Scripts> <folder proyek>` | Kompilasi skrip Unity dengan tiruan. Butuh paket NuGet `UnityEngine.Modules` 2021.3.33 dibuka di `~/work/unity/um` |
| `assets.py [ref]` | Meta, guid ganda, daftar unpacker, baris panjang |
| `~/work/rules` (`dotnet run -- <repo>`) | Batas yang sama dengan `check_rules.py`, tanpa tree_sitter |

## Isi lain

- `realtime/realtime.md`: rancangan dan bukti waktu realtime. Yang dibangun ada di `docs/handoff/24-waktu-realtime.md`.
- `tuas/daftar-tuas.md`: daftar tuas ekonomi untuk layar.
