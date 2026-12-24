# Animasi krisis dan perang dalam negeri

Dibuat dari `main` fde9a05 pada 2026-12-24 (D-169). Kode dijalankan dan digambar tanpa Unity; **belum pernah dibuka di Unity 6 atau di ponsel**.

## Yang terlihat
| Keadaan simulasi | Adegan |
|---|---|
| Tentara tidak dibayar (`UnpaidArmy`) | tenda tentara di ibu kota, tentara pergi lewat jalan |
| Daerah bergolak, di ambang pecah | massa berbendera, polisi, lalu barikade, api, dan rumah rusak di provinsi yang terancam |
| Perang dalam negeri | bendera pemberontak di provinsi yang lepas; garis depan memakai animasi perang yang sudah ada, satu per kelompok |
| Pertempuran ibu kota (negara satu provinsi) | dua barisan saling tembak, garisnya bergeser mengikuti `CapitalTilt` |
| `gelombang_protes`, `pemogokan_buruh`, `disrupsi_otomasi` | massa datang lewat jalan kota, polisi dengan lampu biru dan merah, gerbang pabrik ditutup, cerobong berhenti |
| `wabah_penyakit` | tenda darurat, ambulans, jalan dan bandara sepi, warna memudar |
| `gagal_panen`, `gelombang_panas` | tanah menguning dan retak, posko pangan; kebakaran dan tanah hangus |
| `banjir_pesisir`, `bencana_alam` | air naik dari pantai, badai, perahu; gempa, banjir bandang, letusan gunung, dan longsor menurut label kejadian; reruntuhan diganti rangka bangunan dan derek saat pulih |
| `krisis_energi` | kota gelap, blok yang menyala bergantian |
| `resesi`, `gelembung_utang`, krisis utang | bangunan mangkrak, derek diam, jalan sepi |
| `insiden_perbatasan`, `konvoi_diblokade` | dua pasukan berhadapan di perbatasan; kapal perang menahan kapal barang |
| Pengungsi | rombongan berjalan ke perbatasan ke arah negara tujuan terbanyak, atau naik perahu |

`lonjakan_inflasi` sengaja tidak punya adegan.

## Alur kode
1. `src/Sim/SimulationTroubles.cs`: `ReadTroubles`, `ReadUnrest`, `ReadDebtCrises`, `ReadRefugees`, `PickProvinces`. Hanya membaca. `TroubleBook` mencatat kejadian yang sedang berjalan sampai efeknya habis.
2. `CrisisBook` membaca simulasi hanya saat `WeekPassed` dan `StateChanged`, lalu membuat satu `CrisisCase` per provinsi.
3. `CrisisDirector` memilih adegan yang hidup: yang terlihat, negara pemain dulu, lalu yang terdekat. Tempatnya dihitung satu per bingkai supaya layar tidak tersendat.
4. `CrisisScene` berisi `CrisisPart` dari `crisis_stage.json` (berdiri, berjalan, asap, warna tanah, badai, baku tembak, kapal, rombongan). Menambah adegan berarti menambah data.
5. `CrisisPaths` mencari jalan kota prosedural lewat `CityStreetFinder`; kota dikosongkan di tempat massa lewat `PropRegistry.Squares`; lalu lintas, cerobong, dan derek berhenti lewat `PropRegistry.Hushed`.
6. `AtlasCrisisLib.hlsl` mewarnai tanah dan kota (kering, gelap, pucat, hangus, banjir, tanah lapang). `AtlasCrisisLit.shader` menggambar model kecil dari `crisis_models.json`.

## Kalau simulasi hanya tahu negaranya
Sebagian besar kejadian tersimpan per negara. `PickProvinces` memilih provinsinya dari data yang ada: penduduk, hasil sawah, hasil pabrik, laut, atau keinginan memisahkan diri. Jumlahnya mengikuti parahnya dan hasilnya selalu sama. Ini hanya untuk gambar; efek simulasinya tetap per negara.

## Untuk jam realtime
- `CrisisPace` memperlambat gerak saat waktu berhenti (`pace.idle` di JSON). Isi 0 kalau semua gerak harus berhenti saat dijeda.
- `TroubleBook` menyimpan daftar, jadi salinan dunia harus menyalin daftarnya. Isi `TroubleReading` tidak pernah berubah, cukup salin daftarnya.

## Diperbaiki sekalian
- Kota dekat kosong sebelum minggu pertama lewat, karena `LandClock` baru membaca keadaan provinsi pada kejadian berikutnya.
- Negara pecahan tidak ada di `world_id_table.json`, jadi warnanya abu-abu dan arsir wilayahnya hitam. Sekarang warnanya dihitung dari kodenya dan disimpan di slot palet kosong.

## Yang belum dicek
- Unity 6, ponsel, kecepatan gambar, memori, dan panas.
- Sesudah kira-kira 2009 krisis jarang terjadi di simulasi, jadi adegannya juga jarang. Awal 2000 sebaliknya sangat ramai. Itu perilaku data kejadian, bukan animasi.
