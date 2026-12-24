using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class CollapseText
    {
        public static string Title(CollapseReading reading)
        {
            switch (reading.Stage)
            {
                case CollapseStage.UnpaidArmy:
                    return "Gaji tentara menunggak";
                case CollapseStage.RestlessRegions:
                    return "Daerah bergolak";
                case CollapseStage.Breaking:
                    return $"Pecah dalam {reading.MonthsLeft} bulan";
                case CollapseStage.InternalWar:
                    return "Perang di dalam negeri";
                default:
                    return "Negara runtuh";
            }
        }

        public static string Line(CollapseReading reading)
        {
            switch (reading.Stage)
            {
                case CollapseStage.UnpaidArmy:
                    return Percent(reading.Stress.ShortPay) + " gaji tidak terbayar, tentara mulai kabur.";
                case CollapseStage.RestlessRegions:
                    return Restless(reading);
                case CollapseStage.Breaking:
                    return "Selamat bila satu saja dari tiga syarat di bawah tidak terpenuhi.";
                case CollapseStage.InternalWar:
                    return War(reading);
                default:
                    return "Pemerintahan jatuh.";
            }
        }

        public static string WayOut(CollapseReading reading)
        {
            switch (reading.Stage)
            {
                case CollapseStage.UnpaidArmy:
                    return "Jalan keluar: naikkan pajak, hemat belanja, atau ambil pinjaman bersyarat.";
                case CollapseStage.RestlessRegions:
                    return "Jalan keluar: ringankan utang, atau mobilisasi supaya daerah tertahan.";
                case CollapseStage.Breaking:
                    return "Jalan keluar: ambil salah satu pilihan krisis sekarang.";
                case CollapseStage.InternalWar:
                    return reading.IsCapitalFight
                        ? "Jalan keluar: bayar tentara atau mobilisasi."
                        : "Jalan keluar: bayar tentara, mobilisasi, atau tawarkan damai.";
                default:
                    return string.Empty;
            }
        }

        public static string Ending(CollapseReading reading, string country) =>
            reading.IsCapitalFight
                ? $"Tahun {reading.FallenYear}: pemerintah {country} jatuh. "
                    + "Tentara yang tak digaji kalah oleh pemberontakan di ibu kota."
                : $"Tahun {reading.FallenYear}: {country} runtuh. Utang membuat tentara tak terbayar, "
                    + "daerah memberontak, dan provinsi terakhir jatuh.";

        private static string Restless(CollapseReading reading) =>
            reading.AtRisk.Count > 0
                ? "Ingin lepas: " + Names(reading.AtRisk) + "."
                : "Tunggakan menumpuk dan pasukan terus berkurang.";

        private static string War(CollapseReading reading)
        {
            string place = reading.IsCapitalFight ? "Pemberontak di ibu kota" : "Pemberontak";
            return $"{place} punya {ChartFormat.Value(ChartUnit.Number, reading.RebelTroops)} pasukan.";
        }

        private static string Names(IEnumerable<string> provinces) =>
            string.Join(", ", provinces.Take(3).Select(ProvinceNames.Label));

        private static string Percent(double share) => ChartFormat.Value(ChartUnit.Percent, share);
    }
}
