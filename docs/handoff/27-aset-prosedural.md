# Aset dan logo prosedural

Permintaan pengguna 24 Des 2026: "logo2 tiap research tree itu ya.. semua assets yang coresponding seperti tank etc etc juga procedural", "drone juga ada kan", "oke nice perbanyak jenisnya". Semua bentuk dihitung dari rumus, sampai 2500, dan tidak ada gambar tempelan.

## Alur

1. `src/Shapes` membaca bentuk di `Resources/Map/Shapes/*.json`. Satu bentuk adalah daftar bagian (kotak, sayap, lambung, roda, tabung, dan lain-lain) dengan rumus. Hasilnya titik, segitiga, warna per bahan, dan bayangan sudut. Modul ini murni C#, tidak bergantung pada modul lain, dan aman dijalankan di latar.
2. `src/Shapes/Forge` membaca `Resources/Map/forge.json` dan menjawab dua hal: seberapa maju suatu negara untuk satu jenis aset, dan seperti apa gayanya.
3. `Map/Forge` di Unity membentuk model di latar, mengunggahnya sedikit demi sedikit tiap bingkai, dan menyimpan paling banyak 180 model. Selama belum jadi, peta menampilkan model lama atau token.
4. `AtlasForgeLit.shader` mewarnai model: warna bahan, warna negara, loreng, bayangan sudut, dan cahaya.
5. `UI/Tech/TechLogos.cs` menggambar logo teknologi dari bentuk 3D yang sama dengan yang tampil di peta.

## Dari mana zaman dan gaya

- Zaman suatu jenis aset (0 sampai 6) mengikuti teknologi yang dimiliki negara, menurut `ladders` di `forge.json`. Tahun tidak pernah dipakai. Selama pohon riset besar belum ada di main, zaman diambil dari tingkat kecerdasan buatan negara (`fallback`).
- Gaya negara dihitung dari stoknya: berat (peralatan per pasukan), massal (pasukan per pekerja), cerdas (komputasi per pasukan), dan ringan (pesawat dibanding peralatan). Sifat ini mengubah bentuk, misalnya jumlah laras, sayap, atau pelindung.
- Warna loreng mengikuti zona iklim negara (`zones`). Pembagian negara ke sepuluh zona ditulis tangan di data, karena simulasi belum punya iklim per negara.

## Yang tampil di peta

- Pangkalan darat: truk dan kendaraan pengintai saat damai, tank, artileri, dan pertahanan udara saat perang.
- Pangkalan udara: pesawat tempur, helikopter, pesawat angkut, pesawat radar, dan pembom sesuai jumlah pesawat negara. Drone muncul lewat tingkat kecerdasan buatan.
- Laut: kapal perang berpatroli dari pelabuhan, dari korvet sampai kapal induk, sesuai besar armada (`ships.patrols`).
- Kota: drone kiriman dan taksi terbang muncul pada tahap kota yang maju (`stageFrom` di `city_form.json`).
- Pembangkit, pabrik, tambang, ladang, pelabuhan, bandara, kendaraan, kereta, dan kapal sipil.
- Gedung kota tetap dibuat oleh kode kota prosedural ([25](25-kota-prosedural.md)).

Teknologi yang tidak punya benda di peta, seperti hukum, vaksin, atau siber, hanya punya logo.

## Menambah jenis baru

1. Tulis bentuknya di salah satu berkas `Resources/Map/Shapes`. `gen` berjalan dari 0 sampai 6.
2. Daftarkan di `units` atau `civil` pada `forge.json` dengan panjang dan `ladder`.
3. Tempatkan di `map_assets.json` atau `war_stage.json`. Samakan juga `data/world2000/map_assets.json`.
4. Untuk logo, tambahkan barisnya di `Resources/Map/TechLooks`.

## Beban

- Batas segitiga per model: 2600 dekat, 900 sedang, 300 jauh. Bagian terkecil dibuang lebih dulu. Rata-rata hasilnya sekitar 520 pada jarak sedang dan 230 pada jarak jauh. Beberapa bentuk tetap di atas batas karena sisa bagiannya besar; yang tertinggi tank sekitar 2070, 900 segitiga dari jauh.
- Satu model dibentuk rata-rata 2,5 milidetik di komputer cloud. Di ponsel hanya satu pekerja latar yang berjalan, dan pengunggahan dibatasi 2 milidetik per bingkai.

## Sudah diperiksa

- 18 tes `Shapes.Tests` lulus dengan NUnit asli. CSharpier, analyzer, dan pemeriksa aturan bersih untuk modul baru.
- Semua skrip Unity terkompilasi terhadap modul UnityEngine 2021.3 ditambah pengganti untuk URP dan UI.
- `AtlasForgeLit.shader` diterjemahkan ke OpenGL dan benar-benar menggambar model dengan loreng dan warna negara, memakai pengganti untuk pustaka URP.
- Semua model peta dibentuk pada tujuh zaman dan tiga jarak tanpa gagal. Semua teknologi di `daftar-teknologi.csv` punya logo.

## Belum diperiksa

Unity 6, ponsel, memori, dan waktu GPU. Gambar contoh untuk pengguna dibuat di Blender dari model yang sama, jadi cahayanya sedikit berbeda dari permainan.

## Yang perlu dilihat pertama di Unity

1. Ukuran kapal patroli dibanding kapal niaga (`scale` di `ships.patrols`).
2. Loreng dan warna negara dari jarak dekat dan jauh.
3. Kelancaran saat kamera pertama kali mendekati pangkalan. Bila tersendat, kecilkan `budgets` di `forge.json`.
