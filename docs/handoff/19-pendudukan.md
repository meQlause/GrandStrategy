# Pendudukan setelah kalah total

Keputusan: D-164. Status 24 Des 2026: **SELESAI, siap dipasang di PC setelah `perbatasan-tahun-2000`.** Cabang `pendudukan-negara-kalah`, di atas `perbatasan-tahun-2000`. C# di `src/` berubah, jadi DLL perlu dibangun ulang. **Belum dijalankan:** tes lewat NUnit asli, linter, Unity, ponsel.

## 1. Aturannya

| Hal | Isi | Kunci di `tools/world2000/war_tuning.json` |
|---|---|---|
| Kapan mulai | Semua provinsi sebuah negara direbut. Perang ditutup, wilayahnya kembali ke pemilik, dan pendudukan dimulai | |
| Lama | Paling lama 3 tahun kalender | `years` |
| Setoran | 15% pendapatan negara yang diduduki, tiap bulan, lewat anggaran kedua negara | `incomeShare` |
| Biaya penduduk | 2% output negara yang diduduki per tahun, naik sampai dua kali lipat seiring perlawanan | `garrisonCost` |
| Perlawanan | Tumbuh tiap bulan. Lebih cepat bila identitas berbeda dan bila pasukan penduduk kurang dari 1% jumlah warga. Pada 100% pendudukan bubar dan pengaruh penduduk hilang | `resistancePerYear`, `troopsPerPerson`, `garrisonHold` |
| Larangan | Negara yang diduduki tidak bisa menyatakan perang dan tidak bisa diserang | |
| Setelahnya | Merdeka lagi. Gencatan senjata 10 tahun sejak kalah | `truceYears` |
| Jadi bagian pemenang | Kalah total ketiga kali dari lawan yang sama, atau kedua pihak berasal dari negara yang sama | `defeatsToAnnex` |

Aturan ini sama untuk pemain dan negara komputer yang kalah. Pemain yang menang memilih **tahan** (bawaan), **tinggalkan**, atau **caplok**, kapan saja selama pendudukan. Mencaplok tetap kena penalti D-144. Pilihannya ikut tersimpan dan terulang saat memuat simpanan.

Uang setoran dan biaya garnisun masuk ke baris bea di anggaran, karena belum ada baris khusus.

`data/proto3` tidak punya bagian `settlement`, jadi di sana kemenangan total tetap berarti pencaplokan.

## 2. Alur kode

- `Victory.Claim`: memutuskan caplok atau duduki. `Victory.Annex`: pemain mencaplok negara yang diduduki.
- `PostwarBook` di `WarBook`: daftar pendudukan, ikut disalin ke ramalan negara komputer. `PostwarStep.Monthly`: setoran, biaya, perlawanan, dan akhir pendudukan.
- `OccupationCandidates`: pilihan `AnnexOccupied` dan `LeaveOccupied`, muncul di `PlayerChoices.WarOptions` dan dijalankan `TakeWarMove`.
- Dibaca dari luar: `Simulation.ReadOccupations()` (siapa, sampai kapan, perlawanan, setoran, dan biaya per tahun) dan `CountryWar.OccupierId`. Kejadian baru: `WarEventKind.OccupationStarted` dan `OccupationEnded`.

Selama pendudukan, pemilik dan pengendali provinsi di `TerritoryMap` tetap negara yang kalah, supaya ekonomi, diplomasi, dan keputusannya terus berjalan. Jadi peta harus membaca `ReadOccupations()`, bukan pengendali provinsi.

## 3. Yang dibutuhkan Unity

Sudah ditulis di cabang ini, lolos kompilasi dengan tiruan UI, **belum dibuka di Unity**:

- `WarRows.cs`: bagian "Pendudukan" di jendela perang, dengan tombol Tinggalkan dan Caplok.
- `HudNoticeSources.cs`: pemberitahuan "Diduduki" dan "Menduduki".
- `MapModeColors.cs`: di mode peta Perang, negara yang diduduki tampil di tengah antara damai dan perang.

Untuk arsiran di peta, `WarPaint` dari cabang `animasi-perang` (handoff 18) sudah mengarsir provinsi yang pengendalinya bukan pemiliknya. Setelah kedua cabang digabung, cukup ubah `src/Sim/FrontReader.cs` dan panggil dengan `FrontReader.Moved(_models.War)` di `SimulationWarReads.cs` dan di `FrontReaderTests.cs`:

```csharp
public static IReadOnlyList<GroundReading> Moved(WarStep war)
{
    TerritoryMap map = war.Map;
    PostwarBook postwar = war.Book.Postwar;
    var occupied = postwar.All.SelectMany(item =>
        map.HeldBy(item.OccupiedId)
            .Select(id => new GroundReading(id, map.Home(id), item.OccupiedId, item.OccupierId))
    );
    return map
        .Moved.Where(id => !postwar.IsOccupied(map.Controller(id)))
        .Select(id => new GroundReading(id, map.Home(id), map.Owner(id), map.Controller(id)))
        .Concat(occupied)
        .ToList();
}
```

Hasilnya: negara yang kalah diarsir warna penduduk sampai pendudukan berakhir, dan `WarMomentFinder` tetap mengenali kemenangan totalnya. Uji gabung pada 24 Des 2026: perubahan kode `animasi-perang` masuk tanpa bentrok, dan empat tes `FrontReaderTests` lulus dengan kode di atas (satu tes baru untuk pendudukan). Dokumen bentrok di baris terakhir `01-decisions.md` dan indeks README; simpan semua barisnya.

Yang masih baik ditambah di Unity: warna atau ikon pendudukan di legenda mode Perang, dan suara untuk `OccupationStarted` dan `OccupationEnded`.

## 4. Pemeriksaan

- Tes proyek lewat pengganti NUnit di cloud: 763 lulus, 0 gagal. Tes baru: `PostwarStepTests` dan tambahan di `VictoryTests`.
- Dimainkan sebagai Indonesia: menduduki Malaysia lalu Malaysia merdeka lagi setelah masanya habis, dan mencaplok Brunei di tengah pendudukan. Memuat ulang simpanan memberi hasil yang sama.
- Seed yang sama dijalankan dua kali: hasilnya sama persis.
- Peta 16 negara, 30 tahun: 1 sampai 5 perang per percobaan, tidak ada negara yang hilang.
- Waktu hitung per minggu pada 6 tahun pertama: naik sekitar 12% dibanding `ekonomi-dolar`, diukur di cloud.

Simulasi 192 negara, seed 1, 2, 3 selama 50 tahun:

| Hal | `perbatasan-tahun-2000` | Cabang ini |
|---|---|---|
| Perang yang dimulai | 45 sampai 48 | 39 sampai 42 |
| Pendudukan | tidak ada | 37 sampai 39 |
| Di antaranya berakhir lebih awal | tidak ada | 1 sampai 5 |
| Negara dicaplok sampai hilang | 0 | 0 |
| Output dunia 2025 | $71,5 sampai $72,9 triliun | $71,3 sampai $73,0 triliun |
| Output dunia 2050 | $160 sampai $166 triliun | $161 sampai $167 triliun |
| Dagang per output dunia 2025 | 15,3 sampai 16,0% | 15,4 sampai 15,9% |
| Krisis utang 2025 | 43 sampai 48 negara | 43 sampai 49 negara |
| Indonesia 2025 | $420 sampai $450 miliar | $420 sampai $450 miliar |

## 5. Pemasangan

1. Urutannya: `ekonomi-dolar`, `perbatasan-tahun-2000`, cabang ini, lalu `animasi-perang` dengan sambungan di bagian 3.
2. Bila `war.json` konflik, jalankan `python tools/world2000/convert_world2000.py`.
3. Jalankan tes, linter, lalu `tools/sync/sync_sim_dlls.ps1`. Unity tidak bisa dikompilasi sebelum DLL baru tersalin.
4. Simpanan lama memutar ulang perintah, jadi berakhir di dunia yang berbeda.

## 6. Hasil uji di Unity 6000.6.7f1 (2026-12-24, PC, build Windows)

- Sambungan arsiran di bagian 3 sudah dipasang. Negara yang diduduki terarsir warna penduduk.
- Indonesia menyatakan perang ke Brunei, menang total dalam 44 minggu, dan pendudukan mulai. Daftar "Pendudukan" di tab Damai, tombol Tinggalkan (dua ketukan) dan pemberitahuan "Menduduki" jalan. Tombol Caplok tampil tetapi tidak ditekan.
- Pemberitahuan "Diduduki" dicek dengan pendudukan yang dipasang paksa lewat uji, bukan dari kalah sungguhan.
- Teks kartu "Menduduki" dipendekkan karena terpotong di susunan ponsel.
- Belum ada: suara untuk mulai dan akhir pendudukan, dan keterangan pendudukan di legenda mode Perang.
