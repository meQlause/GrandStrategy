# Animasi perang dan invasi

Cabang `animasi-perang`, dibuat dari `main` 171c0d2 pada 2026-12-24. Gaya yang dipilih pengguna: "Gabungan" (D-162). Kode ditulis dan dicek tanpa Unity; **belum pernah dibuka di Unity atau di ponsel**.

## Yang terlihat
- **Jauh (jarak kamera di atas sekitar 12):** garis depan dua warna dengan gigi ke arah lawan, wilayah rebutan diarsir warna penyerang, panah serangan mengikuti rute, denyut di garis depan.
- **Dekat:** regu tank, infanteri, artileri, dan konvoi truk; jet, helikopter, kapal, pendaratan laut, dan rudal sesuai stok simulasi; ledakan, asap, tanah hangus, bangkai kendaraan.
- **Provinsi direbut:** gelombang warna, bendera, suara, dan kartu kabar singkat kalau perangnya melibatkan pemain.
- **Maju waktu:** minggu yang dilewati diputar ulang (sekitar 2 detik per minggu, 8 detik per tahun). Putaran berhenti sebentar pada kejadian perang pemain. Simulasi tidak menunggu animasi.

## Alur kode
1. `src/Sim/SimulationWarReads.cs`: `ReadFronts()` dan `ReadMovedGround()`, hanya membaca. Provinsi tujuan diambil dari `FrontLine.Target`, jadi perbaikan data tetangga provinsi langsung terpakai.
2. `GameSession.WeekPassed` lalu `WarReplay` merekam satu `WarFrame` per minggu; `WarMomentFinder` mencari kejadian di antara dua frame.
3. `ProvinceLayout` membagi piksel negara di `world_z0_id` menjadi provinsi. Tiap provinsi diberi wilayah di dekat negara tetangganya menurut data. Batasnya perkiraan, karena belum ada peta provinsi.
4. `FrontFieldBuilder` menghitung kedalaman 0 sampai 1 di provinsi tujuan; garis depan adalah garis setinggi kemajuan perang. Kalau tidak ada sentuhan darat, serangan menjadi pendaratan laut.
5. `WarPaint` dan `WarUniforms` mengirim data ke `AtlasWarLib.hlsl`; `FrontRibbon`, `WarArrows`, `FxPool`, `WarBanners`, dan `WarUnits` menggambar sisanya.
6. Semua angka ada di `unity/Assets/Resources/Map/war_stage.json`.

## Titik sentuh ke file lama
| File | Perubahan |
|---|---|
| `unity/Assets/Scripts/Sim/GameSession.cs` | event `WeekPassed`; `AdvanceWeeks` memanggil `RunWeeks(1)` berulang (hasil simulasi sama) |
| `unity/Assets/Scripts/GameBootstrap.cs` | satu baris `WarStageSetup.Attach(...)` setelah HUD siap |
| `unity/Assets/Scripts/Map/LivingWorld3D.cs` | properti internal `Units` |
| `unity/Assets/Scripts/Map/LiveMapMarkers.cs` | `HideWarBeacons()`; penanda merah lama disembunyikan |
| `unity/Assets/Scripts/Map/Props/UnitModel.cs` | semua bagian model digabung lewat `UnitMeshMerger`; dulu hanya bagian pertama, jadi menara dan rotor hilang |
| `unity/Assets/Resources/Map/unit_style.json` | `yawOffset` 180 menjadi 270 untuk 22 model unit selain `mbt_gen3` |
| `unity/Assets/Resources/Map/AtlasTerrainHD.shader` | tiga baris: include, `WarField`, `WarGround` |
| `unity/Assets/Resources/Map/AtlasUnitLit.shader` | varian `_UNIT_FREE` supaya pesawat dan kapal tidak ditempelkan ke tanah |
| `docs/design/01-decisions.md`, `docs/design/08-war.md`, `docs/handoff/README.md` | D-162, satu kalimat, satu baris indeks |

Uji gabung dengan `ekonomi-dolar` dan `perbatasan-tahun-2000` pada 2026-12-24: yang bentrok hanya baris terakhir `01-decisions.md` dan indeks README; simpan semua barisnya. Nomor D-161 serta handoff 16 dan 17 sudah dipakai cabang itu. Model unit bisa bentrok kalau antrean model peta mengubah `UnitModel.cs` atau `unit_style.json`. Tidak ada data atau aturan perang yang diubah.

## Yang sudah dicek
- Semua skrip Unity lolos kompilasi C# 9 terhadap DLL referensi UnityEngine 2021.3 dengan tiruan UGUI, bukan terhadap Unity 6000.6.
- Shader baru dan dua shader yang diubah lolos kompilasi glslang dengan tiruan `Core.hlsl`.
- Panggung perang dijalankan di luar Unity dengan simulasi `world2000` dan mesin tiruan: Korea Selatan ke Korea Utara, Indonesia ke Malaysia, Tiongkok ke Taiwan, Rusia ke Ukraina, dan Haiti ke Guyana. Gambarnya dirender dengan shader asli; unit hanya berupa balok.
- Dijalankan 14 tahun simulasi dengan data `main` dan dengan data cabang `perbatasan-tahun-2000`, termasuk simpan dan muat ulang, tanpa galat.
- `tests/Sim.Tests/FrontReaderTests.cs`: tiga tes lolos dengan pengganti NUnit.

## Yang belum dicek
- Unity 6000.6, ponsel, kecepatan, memori, dan suara.
- `lint.ps1`, CSharpier, dan seluruh tes proyek.
- Arah hadap 22 model dan hasil penggabungan bagian model; bandingkan satu per satu di Unity. Kalau ada yang terbalik, ubah `yawOffset` model itu.

## Langkah di PC
1. Gabungkan `ekonomi-dolar` dan cabang perbatasan lebih dulu, baru cabang ini.
2. `dotnet build src/Sim -c Release`, lalu `tools/sync/sync_sim_dlls.ps1`. Tanpa ini `ReadFronts` tidak ditemukan.
3. Buka Unity, tunggu impor, cek konsol, lalu jalankan `tools/lint/lint.ps1` di latar belakang.
4. Mulai kampanye, nyatakan perang ke tetangga, maju satu bulan lalu satu tahun, dan lihat dari dekat serta jauh.
5. Di ponsel, cek jeda saat perang dimulai dan saat provinsi jatuh: dua tekstur 2048×1024 diunggah ulang pada saat itu. Turunkan `particlesMobile` dan `liveFrontsMobile` kalau berat.

## Catatan
- Data tetangga di `main` banyak yang salah, jadi sebagian perang memakai panah laut jauh. Dengan data cabang perbatasan, hampir semua tetangga sudah tersambung lewat darat.
- Di simulasi, perang yang lewat laut sering macet karena armada atau amunisi habis; garis depannya diam dan panahnya memudar. Itu perilaku simulasi, bukan animasi.
- Hanya 15 front yang digambar penuh sekaligus; perang pemain didahulukan. Wilayah yang sudah direbut tetap diarsir.
- Suara `sfx_perang_wilayah_direbut` bisa terdengar dua kali kalau pekerjaan musik juga memutarnya untuk kejadian yang sama; pilih salah satu.

## Hasil uji di Unity 6000.6.7f1 (2026-12-24, PC, build Windows)

- Digabung di atas `ekonomi-dolar`, model peta, dan musik. Cabang perbatasan belum ikut karena panduannya masih menyatakan belum selesai.
- Arah hadap: 31 model unit dicek satu per satu, semuanya maju ke +X. Menara, laras, rotor, dan antena sudah tampil. Menara tidak berputar sendiri dan rotor tidak berputar, karena semua bagian digabung jadi satu mesh.
- Perang darat (Papua) dan laut (Semenanjung Malaysia) tampil: garis depan, arsiran, panah, pasukan, kapal, ledakan.
- Kecepatan: saat animasi berjalan rata-rata 16,9 ms per bingkai, terburuk 50 ms. Membaca keadaan perang 0,02 ms.
- Jeda saat maju waktu berasal dari hitungan simulasi di utas utama: sekitar 1 detik untuk 1 minggu dan 1,5 sampai 4 detik untuk 1 bulan di PC ini. Itu terjadi juga tanpa animasi, dan di ponsel kemungkinan lebih lama. Sudah ditangani di [handoff 20](20-kecepatan-simulasi.md), tinggal diukur lagi di PC.
- Bunyi perang memakai sakelar efek suara. `sfx_perang_wilayah_direbut` hanya diputar oleh animasi, dan dengung front hanya diputar oleh animasi.
- Belum dicek: ponsel, memori, pendaratan dari dekat, rudal dan nuklir.
