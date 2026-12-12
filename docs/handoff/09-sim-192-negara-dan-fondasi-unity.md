## Lanjutan: Verifikasi Simulasi 192 Negara (2000→2100) & Fondasi Unity 6 2.5D — bagian 1 (2026-12-09)

## Verifikasi Simulasi 192 Negara (2000→2100) & Fondasi Unity 6 2.5D — 2026-12-09

- **Simulasi Penuh 192 Negara (2000 → 2100, Seed 1):**
  - Bug skala 192 negara di `src/War/OccupationModifiers.cs` (`KeyNotFoundException` saat negara pemegang provinsi aneksasi menjalankan `CountryForecaster` dalam keadaan damai) diperbaiki.
  - Selesai penuh 100 tahun (`exit=0`, `272,74 s`, `52,45 ms/minggu`, `14.066` baris CSV, `13.458` baris kronik) di `out/world2000_2100/` (`yearly.csv`, `kronik.txt`, `run.log`), dianalisis lewat `tools/world2000/report_2100.py`.
  - **Ringkasan hasil:** 192 → 128 negara (2050) → 120 negara (2100); 9 kemerdekaan kembali, 79 aliansi, 25 pasokan proksi, 667 krisis; AGI pertama oleh CHN (2035), Superintelijen pertama oleh CHN (2080) disusul IND (2100); Top 5 kekuatan 2050 = `IND, CHN, USA, IDN, PAK`; Top 5 tahun 2100 = `IND, CHN, USA, BGD, IDN`.
  - **Temuan kalibrasi iklim 192 negara:** suhu puncak mencapai `+8,97 °C` (muka laut `+2,62 m`) karena `data/proto3/climate.json` masih memakai skala emisi 3 negara; perlu penskalaan faktor emisi global untuk `data/world2000/climate.json` pada iterasi kalibrasi berikutnya.
- **Fondasi Proyek Unity 6 (`6000.3.27f2`) 2.5D Android (`unity/`):**
  - Aset peta 2.5D dibangkitkan dari Blender `world_z0.png` + DEM `world_z0_fields.npz` + Natural Earth admin-0 2000 via `tools/unity/build_map_textures.py` (**192/192 negara ter-rasterisasi** ke `world_z0_id.png`, `world_z0_height.png`, `world_z0_albedo.png`, `world_id_table.json`).
  - Sinkronisasi 10 DLL inti `netstandard2.1` (`GS.*.dll`) ke `unity/Assets/Plugins/GS/` & skenario ke `unity/Assets/StreamingAssets/` via `tools/unity/sync_sim_dlls.ps1`.
  - Skrip inti Unity (`unity/Assets/Scripts/`): `AtlasMap25D.shader`, `WorldMap25D` (mesh elevasi 2.5D `240×120`, 5 mode peta, picking ID O(1)), `MapCamera25D` (sentuh Android: geser 1 jari, cubit 2 jari, kamera miring `78°→42°` menurut zoom, ketuk & tekan-lama), `GameSession` (jembatan langsung ke `GS.Sim.Simulation` + `SaveService` + `Explain`), `HudController` & `UiFactory` (HUD lanskap esensial + bilah bawah 5 layar D-95 + tombol otomatisasi domain + saran penasihat + tooltip "Mengapa?"), `GameBootstrap` (auto-init tanpa setup manual), dan `MapAssetImporter`.
  - **Verifikasi kompilasi:** Unity 6 batchmode (`-batchmode -nographics -quit`) keluar dengan **`ExitCode=0`** (0 error C#, 0 error shader); `.csharpierignore` ditambahkan untuk cache Unity (`CSharpier 836 file OK`, `check_rules 802 file OK`).
- **Kalibrasi Iklim 192 Negara & Kontrol Kebijakan Android (lanjutan 2026-12-09):**
  - `tools/world2000/convert_world2000.py` kini menskalakan `climate.json["emissions"]` otomatis menurut rasio kapasitas `pembangkit` terhadap baseline 3 negara (`1250 / 14057 ≈ 0,089`) lalu disinkronkan ke `unity/Assets/StreamingAssets/`. Verifikasi 192 negara 2000→2025 (`out/world2000_climate_check/yearly.csv`): CO₂ `370,0 → 484,5 ppm`, suhu **`+1,27 °C`**, muka laut **`+0,13 m`**.
  - `unity/Assets/Scripts/Sim/AndroidDataUnpacker.cs` membongkar `StreamingAssets` ke `Application.persistentDataPath` via `UnityWebRequest` pada build Android APK (dan langsung membaca folder lokal di Editor).
  - `unity/Assets/Scripts/UI/PolicyPanelController.cs` menambahkan kontrol kebijakan touch-first (stepper `[-]`/`[+]` tanpa slider D-124, pratinjau biaya modal politik & jeda `PreviewPolicy`, serta 1 tombol `[Terapkan]` per layar memanggil `ApplyPolicy` D-95) di seluruh 5 layar UI.
  - Verifikasi akhir: `CSharpier` **838 file OK**, `check_rules` **802 file OK**, Unity 6 batchmode **`ExitCode=0`** (0 error).
