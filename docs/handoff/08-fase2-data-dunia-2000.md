## Verifikasi Fase 2 (Data Dunia 2000 & Skala 192 Negara) — 2026-12-09

- **Integrasi Data Dunia Nyata 2000 (tersimpan di dalam repo `D:\game\GrandStrategy`):**
  - Konverter `tools/world2000/convert_world2000.py` memetakan `sources/world2000/normalized/countries_2000.json` (192 negara, World Bank + CIA Factbook 2000) menjadi dua skenario siap-muat di dalam folder proyek (tanpa mengubah `data/` 3-negara regresi):
    - `data/world2000_subset/` (16 negara beragam: USA, CHN, IND, IDN, RUS, DEU, JPN, BRA, NGA, SAU, ZAF, GBR, FRA, KOR, AUS, TUR)
    - `data/world2000/` (seluruh 192 negara tahun 2000)
  - `GS.Console` mendukung flag opsional `--data <dir>` (`RunOptions`, `RunCommand`).
  - Hasil kalibrasi 16 negara (2000→2025) disimpan di `out/world2000_calibration/` (`yearly.csv`, `kronik.txt`) dan ringkasan lewat `tools/world2000/summarize_calibration.py`; seluruh file sementara di luar folder proyek sudah dihapus.
- **Optimasi Performa Skala 192 Negara (Target ≤ 40 ms/minggu):**
  - Profiling 192 negara menunjukkan inti simulasi tanpa AI hanya **12,79 ms/minggu**, sedangkan 84% beban ada di `CountryForecaster` (`CloseYear`).
  - Optimasi deterministik tanpa perubahan perilaku di `CountryForecaster.cs` (skip `WarParties`/`Rivals` & `SetTech` saat damai) dan `ModelSet.cs` (hindari alokasi `HashSet` ganda), dipadukan dengan profil skala data-driven di `data/world2000/actors.json` (`horizonYears: 3`, `maxCandidates: 18`, `turnBudget: 8`, `activeTrade: 2`, `activeCoastal: 2`, `coarseShare: 0.5`).
  - **Hasil Release 192 negara (`World2000ScaleTests`):** turun dari **75,36 ms/minggu** → **34,03 ms/minggu** (**≤ 40 ms/minggu tercapai**; `51w=674ms`, `CloseY1=963ms`, `Y2=1902ms`).
- **Kalibrasi Kualitatif 2000→2025 (`data/world2000_subset`, 16 negara, 22,86 ms/minggu):**
  - 13/16 negara bertahan utuh dengan negara kepulauan (JPN, GBR, IDN, KOR) terpisah secara geografis; 3 besar ekonomi 2025: **CHN (`286.270`, `adidaya`) > USA (`139.458`) > IND (`133.110`, `kekuatan_besar`)**, diikuti JPN (`40.210`), IDN (`39.365`), BRA (`26.564`), DEU (`26.237`).
  - Tren penuaan demografi searah kenyataan: DEU `16%→31%`, USA `12%→28%`, GBR `16%→25%`, KOR `7%→25%`, JPN `17%→24%`, CHN `7%→22%`, sementara negara berkembang tetap muda (IDN `5%→17%`, NGA `3%→17%`, BRA `5%→13%`).
- **Gerbang kode & tes:** CSharpier **828 file OK**, `test_check_rules` **OK**, `check_rules` **802 file OK**, Debug & Release `-warnaserror` **0 warning / 0 error**, `World2000ScaleTests` + `B7UiFoundationTests` **4/4 lulus**.
- **Antrean berikutnya:** **Fase 3 — Proyek Unity Android & Peta 2.5D Tahun 2000** (atau uji visual Unity/Android terlebih dahulu).

