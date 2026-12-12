## Hasil irisan 5c (D-142, 2026-12-07)

- Build Release 0 peringatan, lint OK, 479 tes lulus (473 lama + 6 baru di `tests/Sim.Tests/ProvinceLifeTests.cs`; satu asersi jumlah stok di `ContentLoaderTests` naik 17 → 18 karena stok `reputasi`).
- Lima mekanik (semua paket multiplier + agregat, angka hanya di `data/proto3/province-focus.json` bagian `life` dan `data/proto3/stocks.json`):
  1. Ketimpangan → separatisme: kepuasan lokal per provinsi (`ProvinceMood.Satisfy`: kontribusi per kapita vs rata-rata negara, dikurangi kepadatan dan kerusakan). Tekanan separatisme terakumulasi per provinsi yang tertinggal lama (`ProvinceMood.Press`), kronik "tekanan separatisme naik" saat melewati `trigger`. Ketimpangan (simpangan baku kepuasan berbobot populasi) dan tekanan menurunkan target stabilitas lewat modifier `ketimpangan` pada `SocietyKeys.Stability` (`SocietyModel.UpdateStability` kini membaca `country.Modifiers.Resolve`).
  2. Migrasi internal: `ProvinceFlow.Migrate` menggeser bagian populasi (`ProvinceLife` menyimpan bagian dinamis per provinsi, awal = `PopulationShare`) dari provinsi dengan daya tarik rendah (fokus × kesehatan) ke provinsi sehat; total per negara konstan. Kontribusi `ProvinceEconomy.Contribution` kini memakai bagian dinamis.
  3. Rekrutmen: `RecruitPool` + `RecruitShare.Healthy` memotong pool rekrutmen dengan bagian populasi sehat (`MobilizationRule.Adjust` kini menerima `RecruitPool`). Garnisun: tiap provinsi diduduki menguras `garrison.rate` dari stok pasukan pendudukan per bulan (`ProvinceLife.Monthly`).
  4. Peneliti kampus: fokus `riset_pendidikan` menambah stok `pendidikan` (basis `EducatedStock` riset) per bulan.
  5. Pariwisata: fokus `pariwisata_budaya` menambah `uang` dan stok baru `reputasi`; turun `warDrop` saat negara sedang perang (`WarBook.IsAtWar`).
- Kronik dan CSV: `ProvinceKronik` (tekanan separatisme, fokus berubah, arus internal besar) dan `ProvinceColumns` (5 kolom di akhir CSV: ketimpangan, tekanan_separatisme, arus_internal, peneliti_kampus, pendapatan_wisata). `YearCompleted` hanya menambah `CountrySnapshot.Province`.
- Urutan CloseYear: ReviewYear → AdvanceLife → ... → Publish. Efek stabilitas dari separatisme berlaku mulai tahun berikutnya (satu tahun tertunda, sengaja).
- DEVIASI / KOMPROMI (dicatat):
  - Mekanik 1 bentuk negara baru dari provinsi (D-100) TIDAK dibuat: stretch dilewati, hanya tekanan + baris kronik (sesuai instruksi). Pemisahan penuh ditunda ke irisan berikutnya.
  - Garnisun ditaruh di `ProvinceLife` (bukan `OccupationLevy`) agar `OccupationLevy` tidak berubah; rumus per provinsi tetap.
  - Rekrutmen memakai `PopulationShare` STATIS untuk bagian sehat (bagian dinamis belum dipakai di sana).
  - Migrasi hanya di antara provinsi milik negara yang sama dan tidak menyentuh provinsi yang diduduki; arus pengungsi antarnegara tetap dari mekanik D-127 (tidak diubah).
  - Kronik standar melipat detail dekade lama. Uji ulang seed 1 dengan riwayat lengkap di salinan uji memunculkan 4 peringatan separatisme, 3 catatan arus antarprovinsi, dan 5 perubahan fokus. CSV dan semua baris perang identik dengan hasil seed 1 pasca-penggabungan. Bukti: `D:\game\_arsip\GrandStrategy\irisan5c_merge_benchmarks\uji_kronik_194634\riwayat_lengkap`.
- Benchmark (folder `D:\game\_arsip\GrandStrategy\irisan5c_benchmarks`, ringkasan di `RINGKASAN.txt`): 500 tahun seed 1/3/5/11 = 28.7 / 31.0 / 24.1 / 21.0 detik (ambang 35; mesin dipakai bersama, derau besar: basis seed 5 juga 34 detik). Front aktif di seed 1, 5, 11. 50 negara setara basis; 190 negara sekitar +25% beban konstan (81/93 vs 63/73 ms per minggu).
- Sensitivitas: sistem sangat kacau. Mematikan satu efek bisa menghidupkan atau mematikan perang (lihat ablasi E di RINGKASAN). Penilaian tidak boleh dari satu seed.
- Acuan 5b2 dari repo utama pasca-penggabungan (`D:\game\_arsip\GrandStrategy\irisan5c_merge_benchmarks`): seed 1, 3, 5, dan 11 masing-masing 28,2 / 31,7 / 22,0 / 20,5 detik per 500 tahun. Empat kronik dan CSV identik dengan keluaran salinan 5c. Ada front aktif pada seed 1, 5, dan 11, dan Cyrenex berhenti tercatat sebagai negara aktif setelah setiap penaklukan.

Penggabungan 5b mencakup 51 berkas kode, data, tes, dan pemeriksa aturan. Berkas `docs/design/01-decisions.md` dan `docs/design/13-prototype-plan.md` identik dengan versi repo utama sebelum penggabungan, termasuk D-141 dan D-142.

Benchmark sebelum kalibrasi (`_bench/check_5b_162900` di salinan arsip) tidak menghasilkan perang pada empat seed. Pada seed 1, menonaktifkan dukungan udara saja masih menghasilkan dunia tanpa perang. Menonaktifkan dukungan udara dan kerusakan memunculkan kembali penaklukan Cyrenex pada 2102, dengan baris CSV terakhir Cyrenex pada 2101.

Benchmark setelah kalibrasi (`_bench/calibrate_capture` di salinan arsip): perubahan hanya pada besaran kerusakan akibat perebutan provinsi di `data/proto3/war.json`. Seed 1, 3, 5, dan 11 menuntaskan 500 tahun dalam 15,62 / 13,52 / 23,88 / 24,25 detik. Seed 1 dan 3 masing-masing menghasilkan dua perang dan dua penaklukan. Pada keempat penaklukan, negara yang kalah berhenti muncul di CSV sejak tahun penaklukan. Seed 5 dan 11 berjalan damai. Hasil ini memenuhi ambang waktu D-140 dan mencakup front aktif untuk versi 5b yang digabung.

## Tahap 5b2 — blokade dan pemicu event

- Zona laut dibaca dari `seaZone` provinsi dan divalidasi terhadap `data/proto3/war.json`. Blokade otomatis muncul pada front aktif jika kedua negara menguasai pelabuhan di zona yang sama. Kesiapan memakai stok pasukan, peralatan, amunisi, dan bahan bakar yang sudah ada sebagai pendekatan prototipe. Tekanan dibatasi oleh konfigurasi dan keunggulan kesiapan relatif. Fokus dagang/pelabuhan serta energi/tambang menaikkan keterpaparan.
- Pasar aktual dan forecast menerapkan akses dagang pada kapasitas beli dan jual. Efek nasional memakai keterpaparan pelabuhan terbesar di zona bersama. Dalam forecast, front yang pihaknya berada di luar fork tidak menghasilkan tekanan. Blokade masih memerlukan fokus provinsi agar keterpaparan positif.
- CSV tahunan mempunyai kolom `tekanan_blokade`. `konvoi_diblokade` membaca tekanan itu dari simulasi. `terobosan_riset` membaca pembukaan tingkat riset baru pada bulan berjalan, lalu menawarkan penerapan industri atau publikasi untuk reputasi. Opsi publikasi belum menambah difusi.
- Build Release 0 peringatan. Formatter, pemeriksa aturan dan self-test lulus. 484 tes lulus lewat VSTest serial, termasuk batas tekanan saat stok berlebih, dampak pada perdagangan, pemicu kedua event, dan regresi negara-hantu.
- Benchmark serial (`D:\game\_arsip\GrandStrategy\irisan5b2_blokade_203355\timing.txt`): seed 1, 3, 5, 11 menuntaskan 500 tahun dalam 47,69 / 123,44 / 84,96 / 54,04 detik, sehingga ambang D-140 belum lulus. Blokade tercatat pada seed 1, 5, dan 11. Ulangan seed 1 menghasilkan kronik dan CSV identik byte demi byte dalam 96,01 detik. Negara yang kalah tetap hilang dari CSV pada ketiga penaklukan. Kontrol binari 5c seed 3 di mesin yang sama memerlukan 124,69 detik dan menghasilkan kronik serta CSV yang identik dengan arsip 5c.
- Sisa 5b2: invasi amfibi, armada khusus dan rute laut terpisah, pertahanan udara khusus, rudal bertingkat, eskalasi nuklir, second strike, fallout dan musim dingin nuklir, serta opsi pembiayaan rekonstruksi.

## Keputusan baru sesi ini
- D-132: nuklir/semua tek bertingkat (daya/kecepatan/jangkauan).
- D-133: SDM pembatas riset.
- D-134: pohon tek besar: 18 cabang, 367 tek 2000–2100 di docs/09a+09b, 155 keluarga procedural.
- D-135: beban tidak tumbuh dengan waktu, 7 prinsip.
- D-136: siklus siang–malam otomatis, lampu mengikuti listrik.
- D-137: kerusakan = stok, perbaikan = resep, pop-up bangun cepat/bertahap/bantuan asing.
- D-138: katalog event: docs/12a–12d = 339 event tetap + 96 keluarga, skema di docs/12 §3.2a.
- D-139: permintaan/tawaran diplomatik AI BUKAN event, tapi aksi aktor dari bobot.
- D-140: ambang benchmark Release irisan 5 adalah maksimal 35 detik per simulasi 500 tahun.
- D-143: birokrasi / aparatur pemerintahan (tuas 5 tingkat bertransisi) menghasilkan laju/kapasitas modal politik + efisiensi pajak; dibatasi maintenance progresif makin mahal, hasil makin menurun, dan crowding out SDM (antre setelah 5b2).
- D-144: penalti aneksasi proporsional per provinsi (turunkan reputasi + hubungan dengan negara lain, tekan stabilitas/biaya integrasi sementara, wariskan tekanan separatisme awal; terbaca oleh forecast AI; antre setelah 5b2).
- D-35, D-41, D-42 kini DISEPAKATI.
