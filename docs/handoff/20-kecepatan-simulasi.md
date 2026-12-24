# Kecepatan simulasi saat maju waktu

Status 24 Des 2026: **kode ada di `main`, belum dipasang di PC.** C# di `src/` berubah, jadi DLL perlu dibangun ulang. **Belum dijalankan:** Unity, tes lewat NUnit asli, linter penuh, CSharpier, ponsel.

**Bagian 3 dan bagian Unity di bagian 2 sudah diganti** oleh [24-waktu-realtime](24-waktu-realtime.md): `AdvanceInBackground`, `IsBusy`, dan `HudRaycaster` tidak ada lagi.

Tujuannya: maju satu minggu atau satu bulan tidak lagi menghentikan layar, dengan hasil simulasi yang sama persis.

## 1. Penyebabnya

- Sekitar 85% waktu hitung dipakai ramalan: tiap negara komputer mencoba beberapa pilihan kebijakan dengan menjalankan simulasi kecil ke depan.
- Sepanjang tahun 2000 peringkat kekuatan belum ada. Penggantinya, bagian penduduk terhadap negara terbesar, dihitung ulang dari semua negara untuk setiap pembacaan. Itu yang membuat tahun pertama paling berat.
- Sisanya sebagian besar pembuatan objek sementara (salinan kamus, LINQ, enumerator), yang membuat pembersihan memori di runtime Unity sering jalan.
- Semua itu berjalan di utas utama Unity, jadi layar berhenti selama hitungan berlangsung.

## 2. Yang berubah

| Bagian | Isi |
|---|---|
| `src/Sim/PowerScores.cs` (baru) | Penduduk terbanyak dihitung sekali per pembacaan, bukan sekali per negara. Menggantikan `FallbackScore` dan `ScoreOf` |
| `src/Society` | Pembacaan dan salinan memakai kamus yang sama, karena isinya tidak pernah diubah setelah dibuat |
| `src/Economy/FinanceState.cs`, `FinanceReading.cs` | Salinan untuk ramalan ditandai `IsForecast`. Rincian belanja dan rincian output kosong di sana, karena ramalan tidak membacanya |
| `src/Core/ModifierSet.cs` | `Put(sumber, target, pengali, tambahan)` hanya membuat objek bila nilainya berubah |
| `src/Core/RecipeFlows.cs` | `InputList`, `OutputList`, dan `RequirementList` untuk jalur yang sering dipanggil |
| `src/Trade`, `src/Research`, `src/Sim` | LINQ dan salinan di jalur panas diganti perulangan biasa. Urutan penjumlahannya tidak berubah |
| `unity/.../Sim/GameSession.cs` | `AdvanceInBackground(minggu)` menjalankan tiap minggu di utas lain. `AdvanceWeeks` yang lama tetap ada untuk mode tangkapan layar dan alat editor |
| `unity/.../UI/HudController.Turns.cs`, `Hud/HudRaycaster.cs` (baru) | Tombol giliran memakai jalur latar. Selama menghitung, panel tidak menerima ketukan |

Aturan main dan angka data tidak berubah.

## 3. Aturan utas

Selama `GameSession.IsBusy` bernilai benar, **jangan membaca atau mengubah `GameSession.Sim`** dari utas utama. Yang aman dibaca: `Week`, `YearText()`, `WeekOfYear()`, `LatestYear`, dan `ReadCountry()`.

- `WeekPassed` dan `StateChanged` selalu datang di utas utama saat simulasi sedang diam, jadi pendengarnya boleh membaca `Sim`.
- `LatestYear` baru berganti sesaat sebelum `StateChanged`, seperti sebelumnya.
- `HudRaycaster` menahan ketukan ke semua panel, termasuk supaya ketukan tidak tembus ke peta di belakangnya. Peta tetap bisa digeser dan diperbesar. Memilih negara diabaikan sampai hitungan selesai.
- Tombol keluar (Escape) dan navigasi papan ketik ditahan. `SoundWatcher` melewati pembacaan suasana. `LiveMapMarkers` memakai `Week`.
- Bila menambah skrip dengan `Update` yang membaca `Sim`, periksa `IsBusy` dulu.
- Tanggal di bawah layar ikut berjalan per minggu, dengan tanda "..." selama menghitung.

## 4. Hasil ukur di cloud

Diukur dengan runtime Mono dan pembersih memori Boehm, sejenis dengan yang dipakai versi Windows di Unity, tetapi bukan runtime Unity sendiri. Data 192 negara, seed 1, dua tahun pertama, 4 inti cloud, cara yang sama sebelum dan sesudah.

| Lama hitungan | Sebelum | Sesudah |
|---|---|---|
| Satu minggu biasa, rata-rata dan terlama | 0,20 dan 0,77 detik | 0,09 dan 0,31 detik |
| Minggu yang memuat ganti bulan | 0,32 dan 1,07 detik | 0,18 dan 0,46 detik |
| Empat minggu (`+1 bulan`) | 0,91 dan 3,15 detik | 0,42 dan 1,25 detik |
| Minggu ganti tahun, rata-rata dan terlama | 3,0 dan 3,6 detik | 2,4 dan 2,9 detik |
| Satu tahun | 14,9 detik | 8,0 detik |

Angka terlama selalu dari awal tahun 2000, dan mendekati angka di PC (1 detik per minggu, 1,5 sampai 4 detik per bulan).

Layar berhenti: sebelumnya selama hitungan itu. Sesudahnya, `GameSession` yang asli dijalankan dua tahun dengan utas utama tiruan yang bangun tiap 8 milidetik, dan jeda terpanjangnya 22 milidetik. Itu belum memuat penggambaran dan penyegaran panel oleh Unity.

## 5. Pemeriksaan

- 192 negara, 50 tahun, seed 1, 2, 3 (dengan pemain) dan 4 (tanpa pemain): sidik jari seluruh keadaan dan semua laporan tahunan sama persis dengan kode lama, 251 titik per seed. Dua data kecil juga sama di 8 tahun pertama.
- Maju lewat latar dibanding maju langsung, 3 tahun, seed 1 dan 2: keadaan akhir, tanggal, dan laporan tahun sama persis.
- Tes proyek lewat pengganti NUnit di cloud: 809 lulus, 0 gagal. Tes baru: `PowerScoresTests`, `BackgroundStepTests`, dan tambahan di `ModifierSetTests`, `FiscalPolicyTests`, `DemographyTests`.
- Analyzer bawaan SDK 8 tanpa peringatan baru. Batas panjang berkas dan metode dicek dengan alat pengganti, karena `check_rules.py` butuh paket yang tidak dipasang di sana.
- Skrip Unity lolos kompilasi dengan pustaka acuan Unity 2021 dan tiruan UI, belum di Unity 6000.

## 6. Pemasangan dan pemeriksaan di PC

1. `git pull` di `main`, lalu `powershell -File tools/lint/lint.ps1`. CSharpier mungkin minta format ulang di beberapa berkas; cukup jalankan `dotnet csharpier format .`.
2. `dotnet build src/Sim -c Release`, lalu `tools/sync/sync_sim_dlls.ps1`. Skrip Unity bisa dikompilasi dengan DLL lama, tetapi percepatan hitungannya hanya ada di DLL baru.
3. Bangun versi Windows. Mulai permainan baru dengan data 192 negara, seed 1, Indonesia.
4. Ukur dua hal, untuk 8 kali `+1 minggu` dan 4 kali `+1 bulan` di tahun 2000, lalu lagi setelah tahun 2001:
   - **Lama menunggu:** dari ketukan sampai tanda "..." hilang.
   - **Bingkai terpanjang:** `Time.unscaledDeltaTime` terbesar selama itu. Dulu sama dengan lama menunggu. Bingkai terakhir memuat penyegaran semua panel, jadi catat terpisah.
5. Tekan `+1 tahun` dan coba: geser dan perbesar peta, ketuk panel, tekan Escape, ketuk tombol giliran berulang. Tidak boleh ada galat di log, dan panel harus normal lagi sesudahnya.
6. Ulangi dengan jendela Ekonomi dan tabel tuas terbuka, dan saat ada perang.
7. Ponsel Android: lama menunggu, bingkai terpanjang, dan suhu.

## 7. Yang masih lambat

- **Ganti tahun.** Semua negara memutuskan kebijakan berurutan, dan keputusan satu negara dibaca negara berikutnya. Membaginya ke beberapa inti atau menyebarnya ke minggu lain akan mengubah hasil simulasi, jadi tidak dilakukan.
- **Tabel tuas yang terbuka** meramal satu tahun untuk tiap pilihan saat panel disegarkan (`LeverEffects`). Ini tetap di utas utama dan belum disentuh.
- **Memuat simpanan** memutar ulang semua minggu sejak awal di utas utama. Jadi lebih cepat karena hitungannya lebih ringan, tetapi layar tetap berhenti.
- **Mulai permainan baru** juga masih di utas utama.
