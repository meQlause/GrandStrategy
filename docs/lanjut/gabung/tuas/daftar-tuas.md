# Daftar tuas ekonomi baru (untuk layar)

Status: sudah di `main` (D-167). Angka tiap tingkat ada di `data/world2000/actors.json`, bukan di sini. Rinciannya di `docs/handoff/22-tuas-ekonomi.md`.

| Sasaran | Nama di layar | Tingkat (urut dari 0) | Penjelasan satu baris | Layar dan tab |
|---|---|---|---|---|
| `ban:pangan` | Pangan (larangan ekspor) | sama dengan `ban:mineral` | Pangan ditahan di dalam negeri, tetapi uang ekspor dan hubungan turun. | Ekonomi, Dagang |
| `ban:energi` | Energi (larangan ekspor) | sama dengan `ban:mineral` | Energi ditahan di dalam negeri, tetapi uang ekspor dan hubungan turun. | Ekonomi, Dagang |
| `subsidy:pangan` | Subsidi pangan | tidak, sebagian, besar | Harga pangan warga turun, dibayar anggaran. Sulit dicabut. | Ekonomi, Subsidi dan stimulus |
| `subsidy:energi` | Subsidi BBM dan listrik | tidak, sebagian, besar | Harga energi warga turun, dibayar anggaran. Sulit dicabut dan membuat boros. | Ekonomi, Subsidi dan stimulus |
| `sector:pertanian` | Subsidi pertanian | tidak, sedang, besar | Produksi pangan naik, dibayar anggaran. | Ekonomi, Subsidi dan stimulus |
| `sector:industri` | Subsidi industri | tidak, sedang, besar | Produksi pabrik naik, dibayar anggaran. | Ekonomi, Subsidi dan stimulus |
| `sector:cip` | Subsidi cip | tidak, sedang, besar | Pabrik cip dan pusat data tumbuh, dibayar anggaran. | Ekonomi, Subsidi dan stimulus |
| `sector:energi_bersih` | Subsidi energi bersih | tidak, sedang, besar | Emisi turun, listrik sedikit lebih mahal, dibayar anggaran. | Ekonomi, Subsidi dan stimulus |
| `stimulus:proyek` | Proyek stimulus | tidak, sedang, besar | Menghidupkan ekonomi yang lesu. Saat ekonomi penuh, harga naik. | Ekonomi, Subsidi dan stimulus |
| `stimulus:pajak` | Potongan pajak sementara | tidak, sedang, besar | Uang warga bertambah langsung, penerimaan negara turun. | Ekonomi, Subsidi dan stimulus |
| `stimulus:kredit` | Kredit murah | tidak, sedang, besar | Modal usaha bertambah, tabungan warga tergerus dan harga naik. | Ekonomi, Subsidi dan stimulus |
| `ownership:state` | Kepemilikan negara | swasta, campuran, negara | Laba masuk kas negara dan kerja lebih aman, tetapi produksi kurang efisien dan pengusaha marah. | Ekonomi, Subsidi dan stimulus |
| `price:control` | Kontrol harga | tidak, kebutuhan pokok, luas | Harga ditahan paksa. Lama-lama produksi turun dan barang langka. Hanya bisa dinaikkan saat darurat. | Ekonomi, Subsidi dan stimulus |
| `labor:minimum_wage` | Upah minimum | tidak ada, rendah, sedang, tinggi | Pendapatan pekerja naik, laba dan lowongan turun. | Negara, Kesejahteraan dan kerja |
| `labor:law` | Hukum perburuhan | longgar, sedang, ketat | Ketat: pekerja lebih aman. Longgar: produksi lebih besar. | Negara, Kesejahteraan dan kerja |

Catatan untuk layar:

- Semua tuas dibaca dari `Simulation.LeverRanges` dan dipasang lewat jalan yang sama dengan tuas lain (`Player.PreviewPolicy`, `Player.ApplyPolicy`). Tidak ada jalan khusus.
- `price:control` punya syarat darurat. Tanya `Player.IsLeverOpen(negara, sasaran)`. Bila salah, tingkatnya hanya bisa diturunkan.
- Tiap negara mulai di keadaan tahun 2000, jadi sebagian negara mulai dengan subsidi atau kepemilikan negara yang tidak nol.
- Tingkat yang tertutup: `LeverDraft.IsLocked(sasaran, tingkat)` sudah dipakai `NotchTrack` dan `ImpactTable`, jadi layar lain tidak perlu menanganinya.
- Bacaan baru di `FinanceReading`: `Programs` (subsidi sektor dan stimulus per tahun), `PriceSupport` (subsidi pangan dan energi per tahun), `Dividend` (setoran BUMN per tahun, sudah termasuk di `Revenue`), `Slack` (kelesuan ekonomi, 0 sampai 1). `Slack` cocok ditampilkan di samping stimulus: stimulus menambah produksi hanya bila angkanya tinggi.
- `CausalExplainer` topik `defisit` sekarang menyebut "subsidi harga" dan "subsidi & stimulus".

Hubungannya dengan keruntuhan negara: subsidi dan stimulus tidak ikut terpotong oleh pilihan penghematan, dan dibayar lebih dulu daripada pos anggaran saat krisis utang (`SpendStep`).
