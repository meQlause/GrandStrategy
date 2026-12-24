# Keruntuhan negara karena bangkrut

Keputusan: D-166. Status 24 Des 2026: **SELESAI, siap digabung.** Dibangun di atas `ef76f573`. C# di `src/` berubah, jadi DLL perlu dibangun ulang, dan `collapse.json` harus ikut tersalin ke `StreamingAssets`. **Belum dijalankan:** tes lewat NUnit asli, linter penuh, Unity, ponsel.

## 1. Aturannya

| Tahap | Kapan | Yang terjadi | Kunci di `collapse.json` |
|---|---|---|---|
| Gaji menunggak | Krisis utang, dan belanja yang dijanjikan jauh di atas pendapatan | Tentara kabur tiap bulan, semangat dan stabilitas turun | `stages.unpaidArmy`, `arrears`, `effects` |
| Daerah bergolak | Tunggakan terus menumpuk | Keinginan lepas naik di semua provinsi. Pilihan krisis bisa diambil tiap bulan, harganya paling tinggi sebesar modal politik yang tersisa | `stages.restlessRegions`, `revolt.crisisWeeks` |
| Di ambang pecah | Tunggakan sangat tinggi, stabilitas di bawah 20%, dan pasukan kurang dari yang dibutuhkan untuk menahan daerah | Hitung mundur 12 bulan. Berhenti bila satu saja dari tiga syarat itu hilang | `stages.breaking`, `revolt.maxStability`, `troopsPerPerson`, `warningMonths` |
| Perang dalam negeri | Hitung mundur habis | Sampai tiga negara baru memisahkan diri bersamaan. Pemerintah memegang satu provinsi yang paling setia. Sebagian tentara menyeberang | `revolt.maxFactions`, `minSeparatism`, `defection` |
| Runtuh | Provinsi terakhir direbut | Permainan selesai bagi pemain | |

- **Tunggakan** (`Arrears`, 0 sampai 1) hanya naik selama krisis utang. Yang menaikkannya adalah janji belanja yang tidak terbayar, bukan besar utangnya. Turun lebih cepat begitu semua terbayar.
- **Damai**: pemberontak menerima tawaran status quo selama tekanannya ke provinsi terakhir belum lewat `revolt.recogniseBelow`. Daerahnya merdeka, dan negara selamat.
- **Negara satu provinsi** (139 dari 192) tidak bisa memisahkan diri, jadi perangnya terjadi di ibu kota (`CapitalFight`). Bila kalah, pemerintahnya jatuh. Negara komputer lanjut dengan pemerintah baru, utangnya dihapus. Bagi pemain itu akhir permainan.
- **Negara komputer** memakai aturan yang sama. Ramalannya ikut menghitung tunggakan, dan sejak daerah bergolak ia memilih jalan keluar krisis tiap tahun.
- Sesudah perang dalam negeri selesai, negara itu tidak bisa pecah lagi selama `cooldownYears`.
- Tidak ada yang baru di simpanan. Simpanan memutar ulang perintah pemain dari awal, jadi tunggakannya ikut terhitung lagi.

Tanpa `collapse.json`, seluruh aturan ini mati.

## 2. Alur kode

- `FinanceModel.Stress` membaca janji, bayaran, dan tagihan bulan itu. `ArrearsBook.Month` mengubahnya menjadi tunggakan dan memasang akibatnya lewat `CollapseEffects`.
- `CollapseStep.Tick` berjalan tiap bulan setelah perang: `StageRule` menentukan tahap, `Uprising` memulai pemberontakan, `Recognition` menjawab tawaran damai, `NewOrder` memasang pemerintah baru.
- `Breakaway` adalah isi `SecessionStep` yang dipisah supaya dipakai bersama. Separatisme dan perang saudara biasa tidak menyentuh negara yang sedang bergolak.
- Dibaca dari luar: `Simulation.ReadCollapse(negara)`.
- Satu negara kini bisa punya beberapa front. `WarBook.FrontBetween`, `FrontsOf`, dan `CountFronts` baru. `FrontSide` membagi kekuatan dan pasokan ke semua front. `WarBook.Offer` menyimpan satu tawaran per lawan, bukan satu per negara.

## 3. Berkas bersama yang berubah

`WarBook`, `WarCandidates`, `FrontSide`, `Victory`, `WarResolution`, `WarStep`, `PlayerDeskWar`, `PlayerChoices`, `PlayerChoicesCrisis`, `SecessionStep`, `CivilWarStep`, `ActorStep`, `ForecastSession`, `ModelSet`, `Simulation`, `FinanceModel` (hanya `partial`), `ContentFiles`, `ContentLoader`, `ContentSet`, `convert_world2000.py`, dan di Unity `HudNoticeSources`, `CampaignPanelsController`, `AndroidDataUnpacker`. Selebihnya berkas baru.

## 4. Pemeriksaan

- Tes proyek lewat pengganti NUnit di cloud: 836 lulus, 0 gagal. Baru: `ArrearsRuleTests`, `CollapseStepTests`, `CollapseLoaderTests`, `PayStressTests`.
- Tanpa `collapse.json`, 12 tahun simulasi sama persis dengan `ef76f573`. Jadi perubahan pada banyak front tidak menggeser permainan yang ada.
- Simpan lalu muat di tengah perang dalam negeri: 40 minggu berikutnya sama persis.
- Waktu hitung per minggu: tidak ada beda yang terukur, 14 tahun pertama.
- `CollapseNotice.cs` terkompilasi dengan tiruan Unity. `CampaignPanelsController`, `HudNoticeSources`, dan `AndroidDataUnpacker` belum.

**Dunia 192 negara, negara komputer semua, dibanding `ef76f573` dengan benih yang sama:**

| | Benih 1 lama | Benih 1 baru | Benih 2 lama | Benih 2 baru | Benih 3 baru |
|---|---|---|---|---|---|
| Output dunia 2025, dibanding lama | | +0,1% | | sama | -0,1% |
| Output dunia 2100, dibanding lama | | -10% | | -2% | tidak dibandingkan |
| Negara dalam krisis utang 2025 | 49 | 46 | 47 | 46 | 41 |
| Perang dalam 50 tahun pertama | 41 | 40 | 39 | 42 | 41 |
| Negara hidup di akhir | 192 (2500) | 187 (2500) | 186 (2500) | 188 (2500) | 192 (2100) |
| Keruntuhan sebelum 2200 | | 1 | | 1 | 0 (sampai 2100) |
| Keruntuhan sampai akhir | | 13 | | 22 | |

Output Indonesia 2025 berubah kurang dari 0,2% di ketiga benih.

Sebelum 2200 keruntuhan hampir tidak terjadi. Sesudahnya sekitar satu tiap 14 sampai 25 tahun di seluruh dunia, dan hampir semuanya negara kecil satu provinsi yang berganti pemerintah. Beberapa berulang, misalnya San Marino lima kali dan Vatikan enam kali di benih 2. Yang pecah: India dan Ghana (benih 1), India, Meksiko, dan Korea Utara (benih 2). Hanya Korea Utara yang hilang karenanya, tahun 2468, lalu merdeka lagi 2483.

**Dimainkan sebagai Indonesia, benih 1, belanja penuh dan pajak nol sejak 2000:**

| Waktu | Dibiarkan | Diselamatkan di ambang pecah | Damai di tengah perang |
|---|---|---|---|
| 2004 | Krisis utang | sama | sama |
| Agu 2006 | Gaji tentara menunggak | sama | sama |
| Feb 2009 | Daerah bergolak | sama | sama |
| Jan 2016 | Di ambang pecah, sisa 12 bulan | sama. Penghematan tiap bulan mulai April | sama |
| Nov 2016 | | Hitung mundur berhenti, sebulan sebelum pecah | |
| Jan 2017 | Perang: dua provinsi lepas, pasukan 4 lawan 14 | | sama |
| Mar 2017 | | | Damai. Dua provinsi merdeka, Indonesia tinggal satu provinsi |
| Akhir | Provinsi terakhir direbut Des 2017, permainan selesai | Feb 2018 tenang lagi, tiga provinsi utuh | Setelah gagal bayar, utang habis dan stabil sampai 2031 |

Penghematan sejak daerah bergolak (2009) juga menyelamatkan negara, tanpa pernah sampai di ambang pecah. Menang perang setelah pecah tidak pernah tercapai di uji ini: jalan keluarnya di tahap itu damai.

## 5. Temuan lain

- Ekonomi dunia menyusut setelah sekitar 2075, juga di `ef76f573` tanpa perubahan ini: output dunia 2499 tinggal kira-kira seperempat dari 2025, dan lebih dari 100 negara berada dalam krisis utang. Itu sebabnya keruntuhan lebih sering di akhir permainan.
- `AndroidDataUnpacker` tidak menyalin `dollars.json` dan `growth.json`. Di ponsel, angka dolar dan pertumbuhan dari kedua berkas itu tampaknya tidak ikut. Belum diperbaiki di sini.

## 6. Menggabungkan dengan patch lain

- Patch UI `0002` bentrok di satu tempat, `CampaignPanelsController.ReportEnd`. Pakai versi UI, lalu pasang `0003`. Setelah itu `CollapseNotice.Ending` tidak dipakai lagi dan sebaiknya dihapus; `CollapseNotice.Add` tetap dipakai.
- Patch `perkembangan-provinsi` menambah baris di tempat yang sama di `ContentFiles`, `ContentLoader`, dan `ContentSet`. Simpan baris keduanya.
- D-165 dan handoff 23 dipakai patch UI, jadi di sini D-166 dan 21.
