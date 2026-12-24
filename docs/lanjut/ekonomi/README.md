# Lanjutan perbaikan ekonomi jangka panjang

Isi pekerjaan, penyebab, dan hasil ujinya ada di [handoff 30](../../handoff/30-penduduk-dan-ekonomi-panjang.md). Folder ini hanya untuk alat uji dan catatan kerja. Hapus folder ini setelah pekerjaannya selesai dan masuk `main`.

## Yang tersisa

1. Jalankan tiga benih sampai 2500 dengan data di cabang ini, lalu isi tabel di handoff 30.
2. Bila krisis utang terus naik setelah 2200, cari dulu siapa yang masuk krisis dan kenapa. Dugaan yang tersisa: negara yang sudah krisis keluar sangat lambat, karena anggarannya hanya seimbang dan utangnya hanya menyusut lewat pertumbuhan sekitar 1% setahun.
3. Ulangi pemeriksaan pemakaian tuas di handoff 22 bagian 6 untuk tahun 2500.
4. Telusuri penurunan mendadak di benih 2 tahun 2118 dan 2142.
5. Jalankan tes Sim bagian 4 dan 5 bersama tuas, lalu NUnit asli, linter, dan CSharpier.
6. Bandingkan waktu hitung per minggu dengan `main`.

## Alat uji di `alat/`

Dibuat untuk Linux dengan `dotnet-sdk-8.0` dari paket sistem, tanpa NuGet. Skrip mengharapkan folder kerja `~/work/eco`, jadi salin ke sana dan ubah jalurnya bila perlu. Berkas `.cs.txt` diganti namanya menjadi `.cs`, dan `Lab.cs` masuk ke `lab/`.

| Berkas | Guna |
|---|---|
| `build.sh <repo> <keluaran>` | Mengompilasi modul simulasi dan `Lab` langsung dengan `csc` |
| `runk.sh <keluaran> <benih> <tahun> <paralel> <nama data>` | Menjalankan `d/<nama data>` (salinan `data/world2000`) dan menulis CSV ke `out/` |
| `show.py <csv> <langkah tahun> "<kolom>"` | Tabel ringkas dunia |
| `an.py <csv.c> <tahun,tahun>` | Membandingkan negara krisis dan tidak krisis |
| `calib.py <nama hasil>` | Pertumbuhan per orang dibanding data asli |
| `tests.sh <repo> <keluaran>` | Tes proyek lewat pengganti NUnit (`shim_*.cs`). Folder keluaran harus berada di dalam pohon yang memuat `data/` dan `src/` |
| `fixeol.py` | Mengembalikan akhir baris setelah konverter, dijalankan dari akar repo |

Pilihan lewat variabel lingkungan: `KEEP=1` membuat negara komputer diam (cepat, untuk mencari penyebab), `KEEP=0` memakai keputusan asli, `T` awalan nama hasil, `EV` jarak tahun untuk rincian per negara, `DUMP=chn:2030` mencetak pengubah satu negara tiap tahun.

Contoh: `KEEP=0 T=w EV=25 DOTNET_PROCESSOR_COUNT=2 ./runk.sh bf 1 500 1 z1`. Tiga dunia sekaligus di mesin 4 inti butuh sekitar 20 menit untuk 180 tahun.

## Keluaran `Lab`

- `<nama>.csv`: dunia per tahun. `const` adalah output nyata dalam satuan simulasi, `usd` dalam dolar, `crisis` jumlah negara krisis utang.
- `<nama>.c.csv`: rincian tiap negara. `<nama>.dec.csv`: keputusan negara. `<nama>.lev.csv`: posisi tuas tiap negara.
