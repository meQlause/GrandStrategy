## Model peta sipil bertekstur (2026-12-23)

114 model sipil dari `tools/blender/unitkit` (D-155, D-157) sudah dibuat dan ada di `unity/Assets/Models/CivilKit/`. Game BELUM memakainya: model lama di `Resources/Models/PropKit` dan `Resources/Models/CityKit` tidak diubah.

- **Isi:** 19 kendaraan, 5 hub, 13 energi, 6 industri, 25 jaringan, 14 pedesaan, 21 kota, 11 hutan. Per model: 3 LOD FBX dan 4 peta per LOD (`_mask`, `_normal`, `_ao`, `_matid`), format yang sama dengan `Resources/Models/Units`. Total 1.710 file, 175 MB di repo.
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

### Bentuk ulang 2026-12-24 (putaran mutu)
Semua 114 model dinilai ulang dan di-bake ulang. Nama file, nama bagian (`parts`), batas segitiga, ukuran tekstur, dan format `civil_kit.json` tidak berubah; `length`, ukuran, segitiga, dan warna diperbarui. Pakai versi ini, bukan yang dari commit sebelumnya.

- **Energi** (`uk_power_model.py`): PLTU, gas, fusi, panas bumi, surya, dan tiang listrik kini punya bentuk sendiri.
- **Industri** (`uk_works_model.py`): pabrik beratap gergaji, pabrik cip, kilang, baja, tambang terbuka, dan tambang bawah tanah.
- **Hub** (`uk_hub_*.py`): bandara berumput dengan pesawat parkir, pelabuhan peti kemas penuh, dermaga ikan dengan perahu dan mercusuar.
- **Kendaraan** (`uk_civil_*.py`): lima kereta berbeda bentuk, `plane_wide` bermesin empat, `air_drone` jadi quadcopter. Bagian `gear` pada drone sekarang kaki pendarat, bukan roda, jadi jangan dilipat. Warna lambung kapal lewat kunci `hull`.
- **Kota dan desa** (`uk_city_model.py`, `uk_region_*.py`, `uk_village_model.py`): tiap wilayah punya bangunan khas. `south` dipakai untuk Asia Selatan dan Afrika sub-Sahara sekaligus.
- **Jaringan** (`uk_network_*.py`): kabel jembatan melengkung, garis jalan dan alur sawah tetap ada sampai LOD2.
- **Lapisan gambar (`Model.skin`):** jendela, garis jalan, dan alur sawah digambar di tekstur saat bake dan tidak menambah segitiga di FBX.
- **Hemat otomatis (`fitted` di `uk_batch.py`):** kota dan desa mengurangi detail sendiri sampai lolos batas segitiga.
- **Sebab tepi pucat pada pohon:** `matid` di-bake dengan perataan piksel, jadi tepi dua material terbaca sebagai material ketiga. Sekarang satu sampel dan dibulatkan ke nilai tengah material.
- **`matid` dan pengecilan di Unity:** `UnitAssetImporter` mengecilkan tekstur ke 512/256/128, dan itu mencampur nomor material lagi. Karena itu `matid` yang akan dikecilkan disimpan dalam blok piksel seragam (`engine_max` di `unit_style.json`). Kalau batas impor diubah, ubah `engine_max` lalu bake ulang.
- **Unit militer:** jalur bake lama (`uk_bake.bake_all`) masih memakai perataan piksel untuk `matid`, jadi tepi materialnya bisa kena masalah yang sama. Belum diubah.
- **Yang masih kurang:** LOD2 kota besar menyisakan sekitar separuh bangunan LOD0 dan halaman dalam Eropa jadi atap datar hijau; satu blok kota masih kecil dibanding model lama. Tampilan di Unity BELUM dicek.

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
- **Rim shader:** bila tepi pohon tetap pucat di Unity, kecilkan `rim` untuk hutan.

### Dugaan masalah pada unit militer yang sudah terpasang (perlu dicek di Unity)
- FBX `mbt_gen3` menghadap +X (Blender), sedangkan `ifv`, `spg`, `uav_male`, dan `frigate` menghadap +Y, padahal semua `yawOffset` di `unit_style.json` 180. Kemungkinan selain tank bergerak menyamping (nilai yang cocok menurut hitungan: 270).
- Karena hanya `MeshFilter` pertama yang dimuat, `spg` kemungkinan tampil tanpa turret dan laras, dan `infantry_squad` hanya satu prajurit.

### Status pemasangan di Unity (2026-12-24)

- Kendaraan, hub, energi, industri, jaringan, dan pedesaan memakai model baru; model lama jadi cadangan.
- Kota: satu blok disebar heksagonal (7, 19, atau 37 blok menurut tingkat), digabung jadi satu mesh per LOD. Pertumbuhan tampil sebagai blok yang muncul dari tengah ke luar.
- Hutan: rumpun disebar 4x4 dalam satu petak. Rumpun hilang menurut peta tutupan lahan dan garis pantai, sama seperti petak lama.
- Ukuran penyebaran ada di `scatter` dalam `Resources/Map/citykit.json`.
- Arah hadap kendaraan baru benar (maju = +X). Model lama ternyata menghadap terbalik.
- Belum diganti: `energy_wind_farm`, `energy_wind_offshore`, `part_*`. Potongan jaringan `_curve`, `_junction`, `_bridge` belum punya pasangan di `map_assets.json`.
- Perlu keputusan: `pod_vactrain` 2,3 kali lebih panjang dari yang lama, `rural_vertical_farm` 5 kali lebih lebar, kereta lain lebih pendek (0,33 sampai 0,69), dan `airport_regional` landasannya di sisi berlawanan.
- Belum diukur di ponsel. Ukuran APK belum dicek.
