# Tuas ekonomi baru

Keputusan: D-167 (mewujudkan D-60 dan D-62). Status 24 Des 2026: **kode, data, dan tes selesai di atas `fde9a05`, belum dibuka di Unity.** C# di `src/` dan data berubah, jadi DLL perlu dibangun ulang dan data disalin ulang ke Unity. **Belum dijalankan:** Unity, tes lewat NUnit asli, linter penuh, CSharpier, ponsel.

## 1. Tuasnya

| Sasaran | Tingkat | Yang membaik | Yang memburuk |
|---|---|---|---|
| `ban:pangan`, `ban:energi` | tidak, ya | Barang tertahan di dalam negeri saat langka | Uang ekspor hilang, hubungan dengan pembeli turun |
| `subsidy:pangan`, `subsidy:energi` | tidak, sebagian, besar | Harga yang dibayar warga turun, standar hidup naik | Selisih harga dibayar anggaran. Saat dicabut, warga merasa lebih miskin untuk sementara |
| `sector:pertanian`, `sector:industri`, `sector:cip` | tidak, sedang, besar | Hasil sektor naik | Dibayar anggaran |
| `sector:energi_bersih` | tidak, sedang, besar | Emisi turun | Dibayar anggaran, pembangkit butuh lebih banyak pekerja |
| `stimulus:proyek` | tidak, sedang, besar | Infrastruktur, dan produksi bila ekonomi lesu | Utang, dan kenaikan harga bila ekonomi penuh |
| `stimulus:pajak` | tidak, sedang, besar | Uang warga, dan produksi bila ekonomi lesu | Utang dan kenaikan harga |
| `stimulus:kredit` | tidak, sedang, besar | Modal usaha, dan produksi bila ekonomi lesu | Tabungan tergerus, harga naik, efisiensi pabrik turun pelan |
| `ownership:state` | swasta, campuran, negara | Laba masuk anggaran, kerja lebih aman | Efisiensi dan investasi turun, kebocoran naik, elite marah |
| `price:control` | tidak, kebutuhan pokok, luas | Harga pangan dan energi turun, kenaikan harga ditahan | Ditanggung penjual, produksi turun makin lama, elite marah |
| `labor:minimum_wage` | tidak ada, rendah, sedang, tinggi | Pekerja lebih puas | Laba dan investasi turun, tingkat tinggi menambah pengangguran |
| `labor:law` | longgar, sedang, ketat | Ketat: upah dan rasa aman kerja naik. Longgar: laba, investasi, dan produksi naik | Ketat: investasi dan produksi turun, elite marah. Longgar: pekerja kurang puas |

`price:control` hanya bisa dinaikkan saat krisis utang, perang, inflasi tinggi, atau di negara yang sangat otoriter (`policy.emergency` di `actors.json`). Menurunkannya selalu boleh.

Belum dibuat dari D-60 dan D-62: penyelamatan bank dan pembekuan upah.

## 2. Alur kode

- **Angka** ada di `tools/world2000/economy_levers.json`: daftar tuas, paket efek tiap tingkat, syarat darurat, dan tingkat awal tiap negara dengan sumbernya. Sunting di sana, lalu jalankan `convert_world2000.py`. Hasilnya masuk ke `actors.json` dan bagian `programs` di `finance.json`.
- **Paket** dibaca `ProgramLoader` menjadi `ProgramRules`. `ProgramPackage.Between(awal, sekarang)` memberi selisih terhadap tingkat awal, jadi negara yang tuasnya diam tidak berubah.
- **Pemasangan:** `ProgramShift.Apply` menaruh selisih itu ke `Country.Modifiers` tiap bulan. Efek dengan `years` bergerak pelan. `ProgramKeys` memuat nama sasaran yang bukan resep.
- **Uang:** `PriceSupport` dan `PriceSupportStep` (subsidi dan batas harga), `ProgramStep` (bagian upah, setoran BUMN, belanja program, kredit), `DemandStep` (kelesuan, dorongan, dan panas harga), `SpendStep` (dipindah dari `FinanceModel`).
- **Kelesuan** adalah pengangguran di atas kebiasaan negara itu dan output di bawah trennya, jadi pengangguran yang sudah lama ada tidak dihitung sebagai resesi.
- **Darurat:** `EmergencyGate` dipakai keputusan negara komputer, penasihat, dan `PlayerDesk`.
- **Dibaca dari luar:** `FinanceReading.Programs`, `PriceSupport`, `Dividend`, dan `Slack`; `Player.IsLeverOpen(negara, sasaran)`; `CausalExplainer` topik `defisit` menyebut subsidi harga dan program negara.
- `data/proto3` tidak punya bagian `programs`, jadi semua ini mati di sana.

## 3. Tingkat awal tahun 2000

- `subsidy:energi`: dari harga bensin dan solar November 2000 (GTZ, Fuel Prices and Vehicle Taxation 2001). Indonesia mulai di `besar`.
- `ownership:state`: dari porsi swasta di PDB (EBRD Transition Report 2001, tabel 2.1). Kuba, Korea Utara, Tiongkok, dan Vietnam adalah perkiraan tanpa sumber.
- Tuas lain mulai di `tidak`, dan dua tuas kerja mulai di `sedang` untuk semua negara, karena belum ada datanya.

## 4. Unity

- `LeverGroups`, `LeverSections`, `LeverNames`: semua tuas ada di jendela Semua tuas. Upah minimum dan hukum perburuhan ada di Negara, Kesejahteraan & Kerja. Ikon memakai yang sudah ada.
- `LeverDraft.IsLocked`: tingkat yang tertutup tidak bisa dipilih, tampil redup, dan kolom biayanya berbunyi "terkunci".
- Tab Subsidi & Stimulus dan dua larangan ekspor di tab Dagang sudah ada dari [handoff 23](23-nilai-simulasi-di-layar.md) dan tampil sendiri begitu datanya memuat tuas ini.
- Lolos kompilasi dengan tiruan UI, **belum dibuka di Unity**.
- Jendela Semua tuas meramal tiap tuas saat dibuka, jadi tuas baru membuatnya lebih lama terbuka. Ini belum diukur.

## 5. Contoh: Indonesia

Dihitung dari dunia seed 1 di tahun 2008, lima tahun setelah satu tuas digeser, dibanding tuas diam. Defisit dalam persen PDB per tahun.

| Tuas digeser | Output | Standar hidup | Defisit | Lainnya |
|---|---|---|---|---|
| Subsidi pangan, tidak ke sebagian | -0,7% | +7,0% | +2,5% |  |
| Subsidi BBM dan listrik, besar ke tidak | +0,6% | -8,9% | -3,7% | Stabilitas turun 1,8 poin |
| Subsidi pertanian besar | +0,3% | +1,9% | +1,1% |  |
| Subsidi industri besar | +0,9% | +2,3% | +1,5% |  |
| Subsidi cip besar | +0,1% | +1,0% | +0,8% |  |
| Subsidi energi bersih besar | -1,4% | +1,6% | +2,9% | Emisi -18% |
| Proyek stimulus besar | +0,5% | -0,3% | +2,8% | Harga +7,2% |
| Potongan pajak besar | +0,1% | +2,3% | +2,6% | Harga +5,1% |
| Kredit murah besar | -0,5% | +0,7% | -0,2% | Harga +5,2%, Modal +4,1% |
| Kepemilikan, swasta ke negara | -3,2% | -6,2% | -3,1% | Kepuasan elite -6,5 poin |
| Kontrol harga kebutuhan pokok | -4,9% | +2,8% | +0,9% | Kepuasan elite -5,6 poin |
| Upah minimum tinggi | -1,7% | -1,3% | +0,1% | Kepuasan elite -3,8 poin, Pengangguran +1,2 poin |
| Hukum perburuhan longgar | +0,7% | +0,4% | tetap | Kepuasan elite +3,8 poin |
| Hukum perburuhan ketat | -1,1% | -0,8% | tetap | Kepuasan elite -3,8 poin |

Larangan ekspor pangan dan energi tidak mengubah apa pun dalam contoh ini. Di Nigeria, larangan ekspor energi menurunkan output 4,2% dan standar hidup 6,1%.

Stimulus bekerja lain di ekonomi yang lesu. Di Nigeria pada tahun yang sama, dengan 11% pekerja menganggur, proyek stimulus besar menaikkan output 2,9% dan harga naik 3,3%. Di Indonesia, yang tidak lesu, output naik 0,5% dan harga naik 7,2%.

## 6. Keseimbangan dunia

Dua dunia, 192 negara, negara komputer semua, dibanding `93ff0489` dengan seed yang sama:

| | Seed 1 lama | Seed 1 baru | Seed 2 lama | Seed 2 baru |
|---|---|---|---|---|
| Output dunia 2025, triliun dolar | 71,6 | 71,4 | 72,1 | 72,6 |
| Output Indonesia 2025, miliar dolar | 424 | 427 | 424 | 425 |
| Output dunia 2100, triliun dolar | 471 | 422 | 503 | 516 |
| Output dunia 2500, triliun dolar | 74.768 | 83.754 | 71.415 | 65.765 |
| Negara dalam krisis utang 2025 | 44 | 52 | 46 | 45 |
| Negara dalam krisis utang 2100 | 107 | 121 | 116 | 83 |
| Negara dalam krisis utang 2500 | 128 | 69 | 115 | 115 |
| Krisis utang baru, 2000 sampai 2500 | 3.378 | 3.163 | 3.170 | 3.243 |
| Stabilitas tengah 2500 | 50% | 52% | 51% | 50% |
| Negara hidup di 2500 | 191 | 188 | 187 | 191 |

Selisihnya searah kedua sisi dan seukuran beda antarseed.

**Seberapa banyak negara memakai tiap tuas di 2500** (seed 1 dan seed 2):

| Tuas | Bagian negara |
|---|---|
| Subsidi pangan | 63% dan 66%, besar 27% dan 28% |
| Kepemilikan negara, campuran atau negara | 61% dan 68%, negara 23% dan 34% |
| Subsidi energi bersih | 46% di keduanya |
| Hukum perburuhan | longgar 34% di keduanya, ketat 25% dan 30% |
| Upah minimum di bawah sedang | 27% dan 35%, tinggi 9% dan 8% |
| Larangan ekspor pangan, energi | 28% dan 5%, 6% dan 7% |
| Subsidi energi | 21% dan 22% |
| Subsidi pertanian, kontrol harga | 11% sampai 20% |
| Subsidi industri, subsidi cip, dan tiap stimulus | 2% sampai 6% |

Angka pertama tidak lolos: hukum kerja ketat dipilih sampai 81% negara dan subsidi energi bersih sekitar 90%, karena biayanya terlalu ringan bagi penilaian negara komputer. Biaya keduanya lalu dinaikkan. Untuk menala tuas lain, ingat bahwa menambah pekerja per barang saja justru membuat tuas itu lebih menarik bagi negara komputer: harga barang naik, sehingga anggaran dalam uang ikut naik.

**Krisis utang:** negara yang menaikkan subsidi atau stimulus di atas tingkat awalnya masuk krisis baru sekitar 9 sampai 10% per tahun, negara lain sekitar 6%. Ini hubungan, bukan bukti sebab akibat, karena negara yang sudah tertekan juga lebih sering memakai subsidi. Jumlah krisis dunia tidak naik.

## 7. Pemeriksaan

- Kode baru dengan data lama memberi hasil yang sama persis dengan kode `ef76f573`: 192 negara 4 tahun, dan `proto3` 40 tahun.
- Seed yang sama dijalankan dua kali: hasilnya sama persis.
- Simpanan dari data lama tetap bisa dimuat. Karena simpanan memutar ulang semua minggu dengan aturan sekarang, dunianya berakhir sedikit berbeda.
- Tes proyek lewat pengganti NUnit di cloud: 882 lulus, 0 gagal. Tes baru: `ProgramRulesTests`, `PriceSupportTests`, `ProgramLoaderTests`, `ProgramLeversTests`.
- Waktu hitung enam tahun pertama, 192 negara: naik sekitar 5 sampai 10% dibanding `ef76f573`, diukur di cloud.

## 8. Yang perlu diketahui

- **Negara komputer jarang memakai stimulus dan subsidi industri.** Nilai yang mereka kejar lebih menimbang utang dan kepercayaan daripada pengangguran. Pemain tetap bisa memakainya.
- **Penghematan di krisis utang** memotong pos anggaran, tetapi tidak memotong subsidi dan stimulus. Negara komputer menurunkannya sendiri lewat keputusan biasa.
- **Subsidi dan stimulus dibayar lebih dulu daripada pos anggaran** saat krisis utang, jadi gaji tentara bisa ikut menunggak karenanya. Itu mempercepat tahap keruntuhan di [handoff 21](21-keruntuhan.md).
- Tuas kerja ditala dengan susunan umur penduduk sekarang. Bila umur dan kelahiran diubah, ulangi pemeriksaan di bagian 6.
- Setelah dipasang: bangun `src/Sim`, jalankan `tools/sync/sync_sim_dlls.ps1`, lalu coba tiap tuas sekali di Unity dan jalankan linter.
