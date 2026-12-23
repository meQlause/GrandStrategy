## Model peta sipil bertekstur (2026-12-23)

114 model sipil dari `tools/blender/unitkit` (D-155, D-157) sudah dibuat dan ada di `unity/Assets/Models/CivilKit/`. Game BELUM memakainya: model lama di `Resources/Models/PropKit` dan `Resources/Models/CityKit` tidak diubah.

- **Isi:** 19 kendaraan, 5 hub, 13 energi, 6 industri, 25 jaringan, 14 pedesaan, 21 kota, 11 hutan. Per model: 3 LOD FBX dan 4 peta per LOD (`_mask`, `_normal`, `_ao`, `_matid`), format yang sama dengan `Resources/Models/Units`. Total 1.710 file, 189 MB di repo.
- **Data:** `civil_kit.json` berisi id, model lama yang digantikan (`replaces`), `length` (satuan peta, seperti `UnitModelConfig.length`), `yawOffset`, ukuran asli meter, segitiga per LOD, nama bagian (`parts`), dan 7 warna material urut `matid`. Setelan umum (`roughness`, `metallic`, `wear`, `dirt`, `macroVar`, `accent`) di akar file. Semua angka ini titik awal (USULAN), belum dicoba di Unity.
- **Di luar `Resources`:** supaya APK tidak membesar sebelum modelnya dipakai. Perkiraan tekstur di Android sekitar 110 MB sebelum kompresi APK (ASTC 6x6, 512/256/128, `matid` R8).
- **Bake di CPU:** mode baru `uk_batch.py -- <kategori> make-cpu` untuk mesin tanpa CUDA; sampel AO di `bake_cpu` (`unit_style.json`). Dibanding setelan penuh pada `veh_truck` LOD0, beda AO rata-rata 1 dari 255. Mode ini tidak membuat gambar pratinjau.
- **Kemas ulang:** `python uk_civil_pack.py <folder results> <folder CivilKit>` (butuh `bpy` dan Pillow). `ao` dan `matid` disimpan grayscale, nilai piksel tidak berubah.
- **Sudah dicek di Blender:** semua FBX diimpor ulang (jumlah segitiga, UV, nama bagian, titik nol), batas segitiga `budgets` lolos, ukuran tekstur benar, dan semua model dirender. Material URP, performa, dan arah hadap di Unity BELUM dicek.

### Perbaikan 2026-12-23 (malam)
- **Bentuk baru:** `energy_dam` (`uk_dam_model.py`: waduk, pelimpah, rumah pembangkit, sungai), pohon berdaun lebar dan pinus (`tree`, `clump`, `conifer` di `uk_sample_green.py`), dan balok bubungan yang kini sepanjang puncak atap (`RIDGES` di `uk_city_model.py`).
- **Peta aus** tidak lagi mengenai daun (`uk_bake.py`), jadi tajuk tidak bergaris pucat.
- **44 model di-bake ulang** karena memuat bagian itu: `energy_dam`, semua hutan dan kebun palem (11), semua kota (21), dan 11 model pedesaan. Nama file dan bagian (`parts`) sama; `length`, ukuran, segitiga, dan warnanya diperbarui di `civil_kit.json`. 70 model lain tidak disentuh.
- **Kemas sebagian:** `uk_civil_pack.py <results> <CivilKit> <nama...>` hanya mengganti model itu dan mempertahankan `yawOffset` serta setelan umum yang sudah ada di JSON.

### Langkah pemasangan di Unity
1. Sebelum membuka Unity: perluas `UnitAssetImporter` ke folder CivilKit (tekstur linear, `matid` point tanpa mip, normal/tangent dari file), dan pindahkan folder ke `Assets/Resources/Models/CivilKit` dengan `git mv`. Commit file `.meta` yang dibuat Unity.
2. Pemuat baru membaca `civil_kit.json`. Pakai `AtlasUnitLit` dengan palet per model (`UnitEraPalette` dari `colors`), `_Team` = `accent`, `teamTint` 0. Jangan pakai warna negara.
3. Muat SEMUA `MeshFilter` per FBX. `UnitModel.LoadMesh` hanya mengambil yang pertama, sedangkan kereta, pesawat, pelabuhan, derek, dan turbin punya beberapa bagian.
4. LOD menurut piksel layar seperti `UnitDrawer.LodIndex`. `Statics` dibangun sekali, jadi situs dan jaringan perlu memilih LOD saat menggambar. Di bawah LOD2 tetap gambar LOD2 atau sembunyikan, jangan token militer.
5. Muat model saat dibutuhkan, bukan semuanya di awal.
6. Ganti per kelompok dengan model lama sebagai cadangan: kendaraan, lalu hub, energi, dan industri, lalu jaringan, lalu pedesaan. Kota dan hutan terakhir.

### Yang tidak bisa ditukar 1:1
- **Kota (21) dan hutan (11):** model lama adalah satu petak penuh (kota sampai 365 ribu segitiga), model baru hanya satu blok bangunan atau satu rumpun pohon. Perlu disebar berulang. `length` kota sengaja 0.
- **Desa:** model lama sekitar 40 rumah, model baru 8 rumah.
- **`energy_wind_farm`, `energy_wind_offshore`:** model baru satu turbin, model lama 12.
- **`part_wind_rotor`:** putar di titik node `wind_rotor`, bukan titik nol FBX.
- **`energy_dam`:** waduk, bukit, dan sungai sudah menyatu dengan model dan berdiri di atas tanah; sisi waduk sama dengan model lama. `ind_open_pit` juga berdiri di atas tanah, model lama masuk ke tanah.
- **`airport_regional`:** landasan ada di sisi yang berlawanan dari model lama.
- **Kereta:** `length` dihitung dari tinggi supaya pas dengan rel, jadi lebih pendek dari kereta lama; ulangi bagian `wagon` untuk memanjangkan.
- **18 potongan jaringan baru** (`_curve`, `_junction`, `_bridge`) belum punya pasangan di `map_assets.json`.
- **Kosmetik:** garis rangka tipis di `energy_solar` tidak rata, dan atap `rural_village_south` serta kota `south` berubah warna antara LOD0 dan LOD1. Tepi pucat tipis yang masih ada di bawah tajuk pohon kemungkinan dari rim shader; bila mengganggu, kecilkan `rim` untuk hutan.

### Dugaan masalah pada unit militer yang sudah terpasang (perlu dicek di Unity)
- FBX `mbt_gen3` menghadap +X (Blender), sedangkan `ifv`, `spg`, `uav_male`, dan `frigate` menghadap +Y, padahal semua `yawOffset` di `unit_style.json` 180. Kemungkinan selain tank bergerak menyamping (nilai yang cocok menurut hitungan: 270).
- Karena hanya `MeshFilter` pertama yang dimuat, `spg` kemungkinan tampil tanpa turret dan laras, dan `infantry_squad` hanya satu prajurit.
