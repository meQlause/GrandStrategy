# Kota prosedural per provinsi

Permintaan pengguna 24 Des 2026: provinsi yang maju harus tampak sebagai kota dan bukan hutan, asetnya dibuat dari hitungan dan bukan tempelan, sampai kota futuristik pada 2500. Ukuran kota "Sedang" dipilih pengguna.

## Alur

1. `src/Land` menghitung urutan tumbuh setiap sel daratan, sekali saat permainan dimulai.
2. `ProvinceLandStep` menghitung setiap tahun: tingkat, luas kota, kerusakan, dan tahap kota (0 sampai 6). Langkah ini hanya membaca simulasi dan tidak mengubah stok apa pun.
3. `Map/Land` menerjemahkan luas itu menjadi batas kota dan batas hutan di peta. Lukisan tanah berubah di semua jarak kamera.
4. `Map/City` membuat jalan, lahan, gedung, bangunan raksasa, tanggul, kota terapung, rel, maglev, hutan, dan desa. Kode ini murni C#, tidak memakai objek Unity, dan aman dijalankan di latar.
5. `Map/CityView` memilih potongan yang terlihat, membuatnya di latar, dan mengunggah paling banyak satu potongan per bingkai.

Dari dekat, kota buatan menggantikan model kota lama serta jalan dan rel lurus lama. Dari jauh, model kota lama tetap dipakai.

## Dari mana tahap kota

- Tingkat provinsi memakai rumus yang sama dengan kelas provinsi di layar: pendapatan dolar, pendidikan, dan kesehatan, dengan bobot di `province-land.json`. Kota bergerak menuju tingkat itu sedikit demi sedikit, jadi peta bisa tertinggal beberapa tahun dari kartu provinsi.
- Tahap berasal dari ilmu negara pemilik, dengan tambahan pada kecerdasan buatan tingkat 5, dikali tingkat provinsi. Provinsi kaya selalu punya tahap dasar kota modern.
- Riset kereta, energi, dan pertanian mencapai puncak sekitar 2025 pada semua negara maju, jadi tidak dipakai sebagai penentu tahap.
- Provinsi yang diduduki tidak naik tahap. Provinsi yang rusak kehilangan gedung.

## Data

- `province-land.json`: tingkat, luas, laju, dan titik tahap.
- `Resources/Map/land_growth.json`: pertumbuhan di peta.
- `Resources/Map/city_form.json`: jalan, lahan, kepadatan, semua bentuk gedung, warna per gaya, lalu lintas, dan batas beban ponsel.

Bentuk gedung baru cukup ditambahkan di `shapes`. Satu bentuk adalah daftar bagian: `prism`, `hip`, `shell`, `ring`, `arch`, atau `tree`.

## Sudah diperiksa

- 21 tes baru lulus lewat pengganti NUnit. Stok simulasi sama persis dengan dan tanpa fitur ini.
- Seluruh skrip peta terkompilasi terhadap modul UnityEngine. Shader baru dan yang diubah lolos pemeriksaan sintaks.
- Kota yang sama selalu keluar dari benih yang sama.
- Pada komputer cloud, satu potongan kota paling lama sekitar 35 ms di latar.

## Belum diperiksa

Unity, ponsel, waktu GPU, NUnit asli, lint penuh, dan CSharpier.

## Yang perlu dilihat pertama di Unity

1. Perpindahan antara model lama dan kota buatan saat kamera mendekat (`view.zoomMax`).
2. Beban di ponsel. Bila berat, kecilkan `view.fullDistanceMobile`, `view.liteDistanceMobile`, atau `view.maxTrianglesMobile`.
3. Letak bandara dan pabrik di tepi kota (`view.reachScale` dan tingkat pertama `levels` di `map_assets.json`).
