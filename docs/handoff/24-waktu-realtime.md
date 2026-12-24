# Waktu berjalan terus (realtime)

Keputusan: D-168. Status 24 Des 2026: **SELESAI di kode, siap digabung.** C# di `src/` berubah, jadi DLL perlu dibangun ulang. **Belum dijalankan:** Unity dan ponsel.

## 1. Cara kerjanya

Seperti memutar video: beberapa detik berikutnya sudah diunduh sebelum ditonton. Di sini, minggu berikutnya sudah dihitung sebelum tanggalnya tampil.

1. **Dunia yang tampil** dibaca layar dan tidak dihitung lagi.
2. **Penghitung minggu** menyalin dunia terakhir, menjalankan beberapa minggu di salinan itu, lalu menaruhnya di antrean. Ia selalu menjaga beberapa langkah di depan.
3. **Penghitung ganti tahun** mulai lebih awal, karena satu minggu itu jauh lebih berat dari minggu biasa. Ia berjalan sendiri sampai tahun baru sementara penghitung minggu tetap mengisi antrean.
4. **Tanggal** maju sedikit setiap gambar. Saat tanggal melewati sebuah langkah, dunia langkah itu yang tampil. Bila antrean menipis, tanggalnya melambat, dan gambar tidak pernah menunggu.
5. **Perintah pemain** dijalankan pada minggu yang tampil. Semua langkah di depan dibuang dan dihitung ulang dengan perintah itu.

Setiap langkah menyimpan dua salinan: `Truth` untuk penghitung dan `Shown` untuk layar. Beberapa pembacaan layar mengisi singgahan di dalam dunia, jadi layar dan penghitung tidak boleh memakai dunia yang sama.

## 2. Berkas

| Bagian | Isi |
|---|---|
| `src/Core/ForkMap.cs`, `Forkable.cs` | Menyalin satu dunia utuh. Tiap kelas yang menyimpan keadaan menyebut isinya di `Rewire`. Bagian yang dipakai bersama tetap satu di salinannya |
| `src/Core/SlotTable.cs` | Kamus yang menjaga urutan isi persis seperti `Dictionary` .NET, juga setelah disalin dan dihapus sebagian. Dipakai di tempat yang urutannya ikut menentukan jumlah angka terakhir |
| `src/Sim/Simulation.Fork()` | Salinan dunia yang sedang berjalan |
| `src/Sim/RealtimeClock.cs`, `StepLine*.cs`, `WorldRunner.cs`, `StepCosts.cs`, `WorldStep.cs` | Jam, antrean, penghitung, taksiran waktu hitung |
| `src/Sim/PlayerNews.cs` | Kabar yang membuat waktu menjeda sendiri. Langkah berakhir tepat di minggu kabarnya |
| `src/Sim/HistoryBook.cs`, `HistoryCohort.cs`, `SeriesBlock.cs` | Riwayat grafik dalam blok padat yang dipakai bersama antar salinan |
| `unity/.../Sim/GameSession.Clock.cs` | Jalan, jeda, kecepatan, perintah, dan jeda sementara saat menu atau kabar terbuka |
| `unity/.../Sim/PolicyForecasts.cs` | Ramalan tuas di utas lain. Selama belum ada, sel menampilkan "…" |
| `unity/.../UI/HudController.Pace.cs`, `Hud/HudSpeedBar.cs`, `Hud/RefreshPace.cs` | Tombol jeda dan kecepatan. Panel digambar ulang paling sering sekali per `windowSeconds`, dan tidak pernah saat jari menekan layar |
| `unity/.../Map/War/WarReplay.cs` | Animasi perang mengikuti kecepatan waktu |
| `Resources/UI/ui_clock.json` | Semua angka penyetelan |

## 3. Aturan untuk perubahan berikutnya

- **Kelas baru yang menyimpan keadaan dunia harus `Forkable`** dan menyebut isinya di `Rewire`. `WorldForkTests` gagal dan menyebut nama kelasnya bila lupa. Kelas yang isinya tidak pernah berubah setelah dibuat didaftarkan di `NeverWrittenAfterBirth`.
- Fungsi yang menunjuk ke dunia (`Action`, `Func`) harus disambung ulang setelah disalin, seperti `SecessionStep.Connect` dan `Simulation.WatchCollapses`.
- **Di Unity, `Sim` hanya untuk dibaca.** Setiap perintah lewat `GameSession.Order(world => ...)`. Isinya dijalankan dua kali, di `Shown` dan `Truth`, jadi hanya boleh bergantung pada `world` dan pilihan pemain.
- Jangan menyimpan `Sim` di variabel. Ia berganti tiap langkah. Pakai `Stamp` untuk tahu dunianya berubah dan `Campaign` untuk tahu permainannya berganti.
- `StateChanged` datang tiap langkah, beberapa kali per detik. Pendengar yang menggambar ulang banyak hal harus memeriksa `LatestYear` atau memakai `RefreshPace`.
- Sebab jeda sementara memakai `Hold(sebab)` dan `Release(sebab)`. Waktu jalan lagi setelah semua sebab dilepas, dan hanya bila sebelumnya memang berjalan.

## 4. Dua kesalahan lama yang ikut diperbaiki

- Menyimpan lagi setelah memuat dulu menghilangkan semua perintah sebelumnya, karena perintah yang diputar ulang tidak dicatat lagi.
- Memuat cepat di tengah permainan dulu memulai dari negara yang sudah berubah, sehingga dunianya salah.

## 5. Hasil pemeriksaan

**Hasil simulasinya sama persis dengan `main` di `93ff0489`.** Yang dibandingkan adalah sidik jari seluruh keadaan dunia, 192 negara:

| Permainan | Lama | Hasil |
|---|---|---|
| Benih 1, Indonesia | 45 tahun | sama di semua titik |
| Benih 3, tanpa pemain | 80 tahun | sama di semua titik |
| Benih 2, Amerika | 12 tahun | sama di semua titik |
| Benih 1, disalin tiap 4 minggu dibanding tanpa disalin | 45 tahun | sama di semua titik |
| Realtime dengan perintah, jeda, dan kecepatan acak, dibanding diputar ulang per giliran | sekitar 1 tahun | sama persis, juga di tes proyek |

**Kelancaran**, runtime Mono dengan pembersih memori Boehm, 4 inti cloud, dunia tahun 2001, tanpa penggambaran Unity:

| Kecepatan dipilih | Tercapai | Bingkai p99 | Bingkai terpanjang |
|---|---|---|---|
| 1 minggu per detik | 0,99 | 18 ms | 32 ms |
| 4 | 4,00 | 35 ms | 41 ms |
| 8 | 7,91 | 37 ms | 46 ms |
| Maks (26) | 14,91 | 45 ms | 81 ms, saat mesinnya juga menjalankan tes |

Bingkai panjang itu berasal dari pembersihan memori. Di Unity pembersihannya bertahap (`gcIncremental`), jadi angkanya perlu diukur lagi di ponsel. Perintah menahan layar paling lama 7 ms.

**Makin lama permainannya**, dunianya makin besar dan pembersihan memori makin lama:

| Tahun | Mesin | Tercapai pada pilihan 4, 8, dan Maks | Bingkai p99 | Bingkai terpanjang |
|---|---|---|---|---|
| 2060 | Mono, sendirian | 3,92, lalu 7,60; Maks tidak diukur | 46 ms | 60 ms |
| 2490 | .NET 8, sambil menjalankan tes lain | 3,67, lalu 6,54, lalu 10,37 | 152 ms | 368 ms |

Angka 2490 terlalu buruk untuk dijadikan patokan: mesinnya berbagi dengan tiga proses tes, dan pembersihan memori .NET bekerja lain dari Unity. **Akhir permainan di mesin yang mirip Unity belum diukur**, jadi ini yang pertama perlu dicek di ponsel. Memori saat semua langkah di depan terisi: 169 MB di awal, 265 MB di 2060, dan 330 MB di 2490. Bila tersendat, turunkan `yearsAhead` ke 1 dulu.

**Tes proyek** dengan NUnit asli di cloud, di atas `fde9a05`: 878 lulus, 0 gagal. StyleCop, Sonar, Roslynator, dan CSharpier: tidak ada teguran baru. Tes baru: `WorldForkTests`, `CollapseForkTests`, `RealtimeClockTests`, `SaveReplayTests`, `SlotTableTests`, `PairedSeriesTests`, `TieredColumnsTests`. `CapitalScalingTests` dan `AllocationRuleTests` kini membaca negara dari simulasinya, karena simulasi tidak lagi mengubah negara di isi data.

**Skrip Unity** tidak punya galat baru saat diperiksa kompilator dengan tiruan UI. `GameSession`, `PolicyForecasts`, `InsightBook`, `RefreshPace`, dan `WarReplay` yang asli juga dijalankan dengan tiruan Unity: jalan, jeda, menu, kejadian, perintah, ramalan tuas, simpan, muat, dan animasi perang.

## 6. Pemeriksaan di PC dan ponsel

1. `dotnet build GrandStrategy.sln -c Release`, lalu `tools/sync/sync_sim_dlls.ps1`, lalu `tools/lint/lint.ps1`.
2. Mulai permainan baru dan tekan **Jalan**. Coba semua kecepatan, juga saat ganti tahun. Peta harus tetap bisa digeser dan animasi tetap jalan.
3. Beri perintah saat waktu berjalan. Hasilnya harus langsung terlihat di layar.
4. Buka tabel tuas saat waktu berjalan. Angka dampaknya muncul sebentar kemudian, dan gulirannya tidak meloncat.
5. Tunggu sebuah kejadian. Waktu harus menjeda, dan berjalan lagi setelah pilihan diambil.
6. Ponsel: bingkai terpanjang, suhu, dan memori setelah beberapa puluh tahun. Bila berat, turunkan `stepsPerSecond` atau naikkan `windowSeconds` dan `mapSeconds`.

## 7. Yang masih tersisa

- **Memuat simpanan** masih memutar ulang semua minggu sejak tahun 2000 di utas utama, jadi layar berhenti selama itu. Sampai tahun berikutnya selesai, angka tahunan di layar juga masih dari sebelum memuat.
- Angka kecepatan dan ambang di `ui_clock.json` belum disetel di ponsel.
