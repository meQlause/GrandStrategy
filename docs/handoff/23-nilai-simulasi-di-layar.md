# 23. Semua nilai simulasi tampil di layar

Status: selesai di kode, belum dibuka di Unity (2026-12-24). Gaya tetap D-160 "Baja & perunggu". Permintaan pengguna: "oke adakan semua" untuk daftar nilai yang belum tampil, lalu "UI cocok" untuk gambarnya.

## Letak tiap nilai

| Nilai | Layar |
|---|---|
| Kelas kemajuan, pendapatan, pendidikan, kesehatan, kota, usia muda, integrasi, keinginan merdeka, kerusakan, output, bagian produksi negara | Kartu provinsi (jendela samping) |
| Ukuran, pengaruh, dan kepuasan tiap kelompok; daftar provinsi | Negara, Ikhtisar |
| Biaya hidup, tingkat harga, inflasi, ketimpangan, keragaman, perpindahan penduduk | Negara, Kesejahteraan & kerja |
| Suku bunga, bunga setahun, tunggakan, sisa kekayaan alam | Ekonomi, Utang & cadangan |
| Saldo, biaya hidup, inflasi, pengangguran di samping tuas baru | Ekonomi, Subsidi & stimulus. Tab ini hanya muncul bila tuas `subsidy:pangan` ada di data |
| Setoran, biaya, dan perlawanan pendudukan | Militer, Damai |
| Reputasi dan sumbangannya ke pengaruh | Dunia, Diplomasi |
| Skor warisan, masa dominasi, urutan dunia | Dunia, Peringkat, lalu "Skor warisan"; juga terbuka sendiri di tahun 2500 |
| Tahap keruntuhan, tiga syarat pecah, dan jalan keluarnya | Ekonomi, Utang & cadangan; Militer, Front & perang. Hilang sendiri bila keadaan tenang |
| Permainan selesai | Jendela warisan dengan sebab runtuhnya |
| Kemajuan rata-rata negara | Mode peta "Kemajuan", kartu negara |

## Cara kerja

- `Simulation.ReadProvinceCard`, `ReadNationCard`, dan `ReadFocusOptions` hanya membaca. Tidak ada mekanik baru.
- `InsightBook` (di `GameSession.Insight`) menyimpan kartu per minggu. Selama `IsBusy`, ia mengembalikan kartu terakhir dan tidak menyentuh simulasi.
- Bagian layar baru memakai `IInsightView`: dibuat sekali, lalu hanya angkanya yang diganti. `SectionColumn` memisahkan tiap bagian supaya yang lama saja yang dibangun ulang.
- Angka penyetelan ada di `Resources/UI/ui_insight.json`.

## Perbaikan yang ikut

- Tombol fokus provinsi dulu mengirim nama resep, padahal simulasi menunggu nama fokus, jadi semua tombol ditolak. Sekarang memakai tujuh fokus yang benar.
- Penduduk dulu tampil dalam satuan simulasi (7,7 rb), sekarang jumlah orang (230 jt).

## Kelas kemajuan (D-165)

Kelas yang tampil dihitung dari pendapatan dolar per orang (bobot 0,7), pendidikan (0,15), dan kesehatan (0,15), sama dengan rancangan peta provinsi. Bobot D-146 membuat provinsi Jepang sekelas dengan Nigeria, karena pendapatan di sana berupa indeks, bukan dolar. Pengguna memilih pendapatan dolar pada 2026-12-24; bobot dan rentangnya masih [USULAN]. Ini hanya tampilan: simulasi tetap memakai D-146. Untuk kembali, isi `usesDollarIncome` dengan `false`.

## Bukti dan yang belum diuji

- Membaca semua kartu tiap minggu tidak mengubah simulasi: sidik seluruh isi simulasi sama persis setelah 6 tahun, 192 negara, dengan dan tanpa membaca.
- Satu kartu negara beserta provinsinya butuh sekitar 0,02 sampai 0,04 ms di komputer uji.
- Tes baru: `CardReadingTests`. Dijalankan dengan pengganti NUnit kecil, bukan NUnit asli.
- Belum: Unity, HP asli, dan lint penuh.
