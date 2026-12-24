# tools

| Folder | Isi |
|---|---|
| lint/ | lint.ps1 (format, aturan, build, tes), pemeriksa aturan koding |
| bench/ | benchmark beban simulasi (generate_fixture.py memakai data/proto3, Runner) |
| world2000/ | konverter data dunia 2000 (sources/world2000 -> data/world2000 dan data/world2000_subset), laporan |
| map/ | pipeline peta HD: build_*.py, hd_map/, hd_pack/, terrain_kit/, pack_hd_unity.py, convert_glb_to_obj.py |
| capture/ | alat tangkapan peta (make_capture_root.py, props_*.json) |
| sync/ | sync_sim_dlls.ps1 |
| svg/ | skrip aset SVG; data masukan/keluaran JSON di svg/data/ |
| blender/ | skrip Blender (peta, citykit, worldmap) |

## Sinkronisasi ke Unity (jalankan sebelum membuka Unity pada clone baru)
1. `dotnet build GrandStrategy.sln -c Release`
2. `powershell -NoProfile -ExecutionPolicy Bypass -File tools/sync/sync_sim_dlls.ps1`

Langkah ini menyalin:
- `GS.*.dll` dari `src/Sim/bin/Release/netstandard2.1` ke `unity/Assets/Plugins/GS/` (DLL tidak di-track git; file `.meta` tetap di-track).
- `GS.Land.dll` dan `GS.Shapes.dll` dari folder build masing-masing ke tempat yang sama.
- `data/world2000` ke `unity/Assets/StreamingAssets/data_world2000` dan `data/world2000_subset` ke `unity/Assets/StreamingAssets/data_world2000_subset` (nama folder StreamingAssets tidak berubah; JSON-nya tidak di-track git).
- klip `art/events_sample/*.mp4` ke `unity/Assets/StreamingAssets/events`.

## Satu sumber kebenaran data peta
- `data/world2000/map_assets.json` adalah sumber; salinan di `unity/Assets/Resources/Map/map_assets.json` harus disamakan dengan menyalinnya secara manual setiap kali sumber berubah.
- `data/world2000/country_colors.json` dibangkitkan `tools/map/build_country_colors.py`, yang juga menulis salinan Unity di `unity/Assets/Resources/Map/country_colors.json`.
