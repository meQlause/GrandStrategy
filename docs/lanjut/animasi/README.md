# Lanjutan: animasi krisis dan perang dalam negeri

Status 2026-12-24. Folder ini hanya untuk serah terima; hapus setelah animasinya masuk `main`. Penjelasan kode ada di [handoff 26](../../handoff/26-animasi-krisis.md), keputusannya D-169.

![Keadaan terakhir](gambar/keadaan-24-des.jpg)

## Isi branch
1. `fix(map)` LandClock, `feat(sim)` bacaan krisis, dan `fix(map)` warna negara pecahan: selesai, berdiri sendiri, lolos kompilasi tanpa commit sesudahnya.
2. `feat(map)`: versi pertama, 23 adegan. Tampilannya ditolak karena tampak tertempel.
3. `docs`: D-169 dan handoff 26. Bagian alur kode nomor 5 masih menjelaskan versi pertama.
4. `wip(map)`: versi baru di atas jalan, taman, dan rumah kota yang asli. Belum selesai.

## Lima catatan atas klip pertama
| Catatan | Keadaan sekarang |
|---|---|
| Massa, barikade, tenda, dan pertempuran berdiri di lingkaran cokelat sebesar kota | Lingkaran besar dihapus. Massa memakai titik di jalan dan taman (`CrisisTownPlanner`), barikade dan polisi di perlintasan jalan (`cordon`), kerusakan di rumah asli (`houses`), tenda di tepi kota. Di bawah tenda masih ada bekas tanah tipis. Sisa: kerusuhan memilih kota kecil, bukan kota besar di dekatnya, karena `Wetness` di `CrisisPaths` menjauhi pantai sejauh `square`. Kecilkan jarak itu, karena lingkarannya sudah tidak ada |
| Gunung api seperti kerucut di tanah datar | `CrisisPeakPart` membuat bentuk yang mengikuti tanah di titik tinggi provinsi. Tepi bawahnya masih bulat dan tegas, dan lavanya terlalu kaku. Data peta tidak punya letak gunung api asli |
| Kapal blokade berimpit dalam satu garis | Selesai: busur dengan jarak |
| Orang terlalu besar dibanding rumah | Tingginya kira-kira sepertiga lebih kecil (`headPoints`, `headMin`, `headMax`). Lihat lagi di ponsel |
| Resesi tidak ada di klip | Adegannya sudah diperbarui (toko tutup, bangunan mangkrak, antrean), tetapi klipnya belum dibuat. Toko tutup masih terbaca sebagai petak gelap |

Belum digambar ulang di versi baru: mogok, gagal panen, gelombang panas, banjir pesisir, banjir bandang, pemadaman, insiden perbatasan, daerah bergolak, wilayah pemberontak, dan pengungsi. Adegan dari jarak sedang dan jauh juga belum dilihat lagi.

Batas proyek yang masih dilanggar: `CrisisPaths.cs` 228 baris, `CrisisPlaces.cs` pas di batas, dan `CrisisTownPlanner.Queue` terlalu rumit.

## Yang berubah karena waktu realtime (D-168)
- `EventDesk.cs` bentrok: jadikan `internal sealed partial class EventDesk : Forkable`, `_troubles` tanpa `readonly`, dan tambahkan `_troubles = map.Fork(_troubles);` di `Rewire`.
- `TroubleBook` ikut `Forkable`: pasang [troublebook-fork.patch](troublebook-fork.patch) setelah realtime ada.
- Tambahkan `"TroubleReading"` ke `NeverWrittenAfterBirth` di `WorldForkTests`. Dengan tiga perubahan ini ketiga tes `WorldForkTests` lolos di gabungan tuas dan realtime.
- `GameSession.IsBusy` hilang. Di `CrisisPace` pakai `IsPaused` dan `(float)session.Date` sebagai minggu yang tampil.
- `StateChanged` menyala beberapa kali per detik, dan `WeekPassed` selalu mendahuluinya di langkah yang sama. Adegan tidak dibangun ulang karena dikenali dari kuncinya, tetapi `CrisisBook.Read` terpanggil dua kali: lewati bila `session.Stamp` belum berubah. Untuk permainan baru atau dimuat, pakai `session.Campaign`, bukan minggu yang mundur.
- Kecepatan: tumbuh 5 detik dan pudar 4 detik terlalu lambat untuk 8 minggu per detik dan Maks. Percepat menurut `Speed.weeks`, dan beri waktu tampil minimum supaya adegan tidak berkedip.

Semua ini belum ditulis di branch, kecuali patch `TroubleBook`.

## Hasil uji
Untuk versi pertama saja (sebelum `wip`):
- Dunia simulasi identik dengan `main` fde9a05 (8 tahun, seed 1).
- 868 tes lolos dengan tiruan NUnit.
- Membaca krisis 0,11 ms per minggu; lima adegan berat 0,6 ms per gambar di komputer cloud.

Untuk `wip`: kompilasi tanpa galat terhadap tiruan UnityEngine, dan sepuluh adegan di gambar dilihat. Beban belum diukur ulang. Unity 6, ponsel, analyzer, dan hook lint tidak dijalankan.

## Menggambar klip tanpa Unity
`alat/preview` adalah tiruan UnityEngine: skrip asli di `Map/` dan `Sim/` dijalankan di .NET 8, shader asli diterjemahkan dari HLSL ke GLSL, lalu digambar Mesa lewat EGL.

1. Perlu .NET SDK 8, glslang-tools, spirv-cross, Mesa EGL, ImageMagick, ffmpeg, rsync, Python, dan Blender (`bpy`). `Newtonsoft.Json.dll` diambil dari folder SDK, jadi tidak ada paket yang diunduh.
2. Salin `alat/` ke luar repo, karena `Directory.Build.props` repo ikut berlaku di dalamnya. Alamat `/root/work` (tempat alat) dan `/home/user/grandstrategy` (repo) tertulis langsung; ganti dengan `sed`. `sync.sh` ditaruh di `build/`, `clip.sh` di `/tmp`.
3. `sync.sh` menyalin `src` ke `build/tree` tanpa paket NuGet; lalu `dotnet build -c Release` untuk `src/Sim` dan `src/Land` di sana.
4. `python preview/models.py 0 1` di Blender mengubah FBX menjadi `.bin` (sekitar 300 MB).
5. `preview/gen.sh` membuat `crisis_models.json`, `crisis_stage.json`, dan shader. Dua JSON itu dibuat dari `gen/models.py` dan `gen/stage.py`: ubah skripnya, atau tinggalkan skripnya dan ubah JSON langsung.
6. `preview/b.sh game`, lalu `preview/b.sh host`. JSON dan dll harus dari saat yang sama.
7. `preview/run.sh 1600 900 p adegan-klip.txt` menulis gambar ke `/tmp/out`. Satu baris satu adegan: `nama | scene=... | city=... | country=... | frames=48`. `city` harus ada di `world_cities.json`. Paling banyak dua proses sekaligus, karena memorinya besar.
8. `clip.sh keluaran "nama|tulisan"...` menyusun klip 12 gambar per detik.

`host` masih memakai `GameSession` lama (`AdvanceWeeks`, `CrisisPace.Tick`), jadi sesuaikan setelah realtime. `rules/` memeriksa batas ukuran, `mk.sh` dan `t.sh` menjalankan tes dengan tiruan NUnit, `fp.sh` membandingkan sidik jari dunia.
