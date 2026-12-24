# Musik dan efek suara: panduan pasang di Unity

Status: berkas suara ada di `unity/Assets/Resources/Audio` sejak 2026-12-24 atas persetujuan pengguna, belum dipasang di game. Nama kait dicek terhadap `main` ee26550.

## Isi

- `Musik/` 10 lagu latar, semua loop utuh (OGG, 48 kHz, stereo).
- `Momen/` 8 musik pendek, sekali putar.
- `Efek/` 67 efek dalam 8 folder. Berkas yang namanya berakhir `_loop` diputar berulang.
- `audio_map.json` daftar lengkap: berkas, kapan dipakai, kait, volume, berulang atau tidak.

## Pasang

1. Buka Unity supaya berkas `.meta` dibuat, lalu ikutkan `.meta` itu di commit pemasangan. Folder ini ada di Resources, jadi ikut masuk APK walau belum dipasang.
2. Atur impor:

| Folder | Load Type | Format | Lain |
|---|---|---|---|
| Musik | Streaming | Vorbis, quality 60 | Load In Background nyala, Preload mati |
| Momen dan efek di atas 3 detik | Compressed In Memory | Vorbis, quality 60 | |
| Efek pendek (WAV) | Decompress On Load | ADPCM | |
| `Efek/Antarmuka` | Decompress On Load | PCM | paling cepat bunyi |

3. Kait yang sudah ada: `EraThemeAndAudio.PlayClick` ke `sfx_ui_klik`, `PlaySeal` ke `sfx_ui_terapkan`. `SoundEnabled` tetap berlaku untuk semuanya.
4. Kait lain ada di kolom `kait` di `audio_map.json`. Nama enum (`WarEventKind`, `ActorEventKind`, `DiplomacyMoveKind`), `event:` dan `video:` diambil dari repo. Nama lain seperti `suasana:perang` adalah usulan, sesuaikan dengan kode.

## Aturan pemakaian (usulan)

- **Pindah lagu:** silang pudar 2 sampai 3 detik, dan tahan suasana minimal 20 detik supaya lagu tidak bolak-balik.
- **Damai:** selang-seling `mus_damai_1` dan `mus_damai_2`. Dengan musik lain, beri hening 30 sampai 60 detik setiap beberapa putaran.
- **Musik momen:** turunkan musik latar ke seperempat selama musik momen berbunyi.
- **Artileri dan ledakan:** pilih acak dari tiga, tinggi nada diacak 0,95 sampai 1,05.
- **Batas bunyi bersamaan:** 4 untuk efek perang yang sama, 1 untuk suasana peta. Minggu yang dilompati cepat jangan membunyikan semua kejadian, cukup yang terpenting.
- **Pengaturan:** pisahkan volume musik dan efek.

## Angka

- Musik -16,5 sampai -20 LUFS, puncak di bawah -1 dBTP. Perang paling keras, duka paling pelan.
- Total sekitar 43 MB di repo. Di APK lebih kecil setelah dikompres Unity.

## Asal dan lisensi

- Lagu ditulis khusus untuk game ini dan dirender dengan skrip Python.
- Rekaman alat musik dan sebagian bunyi logam, kaca, dan drum: **VSCO 2 Community Edition**, Versilian Studios, https://github.com/sgossner/VSCO-2-CE, lisensi **CC0 1.0** (boleh komersial, tanpa wajib kredit).
- Bunyi lain (ledakan, mesin, alam, tombol) dibuat dari sintesis.
- Suara massa protes dari pengucap teks espeak-ng dengan kata-kata tanpa arti. Programnya GPL, keluaran suaranya tidak ikut lisensi itu.
- Berkas WAV membawa label asal (Content Credentials, C2PA) di akhir berkas, yang mencatat bahwa Claude menyediakannya. Isi suaranya tidak berubah, dan pembaca WAV melewatinya.

## Yang belum dicek

- Belum pernah diputar di Unity atau ponsel.
- Mutu dicek dengan pengukuran dan model pengenal bunyi, bukan didengar manusia. Yang paling lemah menurut model: massa protes, barisan pasukan, dan pabrik.

## Status pemasangan (2026-12-24)

Sudah dipasang dan diuji lewat log di build Windows: 85 klip termuat, lagu berganti menurut menu, damai, ekonomi, tegang, dan perang, lalu kembali ke lagu menu. Belum didengar manusia dan belum dicoba di ponsel.

- Kode: `unity/Assets/Scripts/Audio`. Aturan impor: `Scripts/Editor/AudioImportRules.cs`. Angka aturan: `Resources/Audio/audio_rules.json`.
- Menu jeda punya sakelar terpisah untuk musik dan efek suara, dan pilihannya disimpan.
- Simulasi mendapat dua bacaan baru tanpa mengubah hasil: `ReadWarNow` dan `PendingWarEvents`.
- Kejadian tahunan (pemimpin baru, agenda, diplomasi) baru berbunyi saat tahun ditutup, karena simulasi baru melaporkannya di situ.
- Belum terpasang karena game belum punya kejadiannya atau menunggu animasi perang: `unit:*`, `peta:ledakan`, `peta:rudal_kena`, `peta:zoom_industri`, `peta:zoom_pelabuhan`, `ekonomi:*`, `pemberitahuan:info`, `layar:game_over`.
