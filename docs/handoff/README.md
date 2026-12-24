# Serah-terima — GrandStrategy

Catatan serah-terima dipecah per fase/periode. Dokumen ini hanya ringkasan status dan indeks. Aturan kerja agen ada di [AGENTS](../../AGENTS.md) dan [CLAUDE](../../CLAUDE.md); keputusan ada di [01-decisions](../design/01-decisions.md).

## Status saat ini (per log terakhir, 2026-12-11)
- Simulasi: prototipe konsol C# (3 negara fiktif, `data/proto3`) lengkap sampai irisan 5c, B3–B7 dan skala 192 negara. Data dunia nyata 2000 ada di `data/world2000` (192 negara) dan `data/world2000_subset` (16 negara).
- Unity 6 (`unity/`): peta 2.5D, waktu berjalan terus dengan jeda dan kecepatan (D-168), HUD touch-first, build APK Android sudah berjalan (APK v1–v19). Migrasi URP (D-149/D-153) dan peta HD offline (irisan 2a–2c, D-153/D-154) sudah selesai.
- Sisa yang tercatat: pita sian samar di tepi bingkai laut pada zoom jauh; pengiriman L2/L3 lewat Play Asset Delivery (butuh AAB) belum dikerjakan.
- Model peta sipil bertekstur (114 model, 3 LOD) ada di `unity/Assets/Models/CivilKit` sejak 2026-12-23, belum dipasang di game; lihat [14](14-model-sipil-bertekstur.md).
- Lint penuh: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/lint/lint.ps1` (3–5 menit; jalankan di background).

## Clone baru: langkah sebelum membuka Unity
DLL `GS.*.dll` di `unity/Assets/Plugins/GS/` dan JSON skenario di `unity/Assets/StreamingAssets/data_world2000*` tidak di-track git (file `.meta` tetap). Jalankan `dotnet build GrandStrategy.sln -c Release`, lalu `powershell -NoProfile -ExecutionPolicy Bypass -File tools/sync/sync_sim_dlls.ps1` (lihat [tools/README.md](../../tools/README.md)). Data mentah geo (`art/source`, GHSL pdf) diunduh ulang sesuai `art/source/README.md` dan `sources/geo/*/*.source.json`; aset hasil render yang tidak di-track dibangkitkan ulang oleh skrip di `tools/blender` dan `tools/svg`.

## Indeks
1. [Konteks dan status kode](01-konteks-dan-status.md)
2. [Irisan S dan irisan 6](02-irisan-s-dan-6.md)
3. [Urutan berikutnya](03-urutan-berikutnya.md)
4. [Irisan 5 (5c, 5b2, keputusan sesi)](04-irisan-5.md)
5. [Verifikasi B3 dan B4](05-b3-b4.md)
6. [Aset/render dan pertanyaan terbuka](06-aset-render-dan-pertanyaan.md)
7. [Verifikasi B5-3, B6, B7](07-b5-b7.md)
8. [Fase 2: data dunia 2000 dan skala 192 negara](08-fase2-data-dunia-2000.md)
9. [Simulasi 192 negara dan fondasi Unity](09-sim-192-negara-dan-fondasi-unity.md)
10. [APK v1–v7](10-apk-v1-v7.md)
11. [APK v8–v15](11-apk-v8-v15.md)
12. [APK v16–v17](12-apk-v16-v17.md)
13. [Irisan 2 peta HD (2a, 2b, 2c)](13-irisan-2-peta-hd.md)
14. [Model peta sipil bertekstur (CivilKit)](14-model-sipil-bertekstur.md)
15. [Musik dan efek suara](15-musik-dan-efek-suara.md)
16. [Ekonomi dolar](16-ekonomi-dolar.md)
17. [Perbatasan dan laut tahun 2000](17-perbatasan-2000.md)
18. [Animasi perang dan invasi](18-animasi-perang.md)
19. [Pendudukan setelah kalah total](19-pendudukan.md)
20. [Kecepatan simulasi saat maju waktu](20-kecepatan-simulasi.md)
21. [Keruntuhan negara karena bangkrut](21-keruntuhan.md)
22. [Tuas ekonomi baru](22-tuas-ekonomi.md)
23. [Semua nilai simulasi tampil di layar](23-nilai-simulasi-di-layar.md)
24. [Waktu berjalan terus (realtime)](24-waktu-realtime.md)
25. [Kota prosedural per provinsi](25-kota-prosedural.md)
