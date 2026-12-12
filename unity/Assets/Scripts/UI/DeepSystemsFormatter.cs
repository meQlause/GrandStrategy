using System.Collections.Generic;
using System.Text;
using GS.Core;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    public static class DeepSystemsFormatter
    {
        public static string FormatScreen(int screenIndex, CountrySnapshot snap, GameSession session)
        {
            if (snap == null)
            {
                return "Belum ada snapshot tahunan untuk negara ini.";
            }

            switch (screenIndex)
            {
                case 0:
                    return FormatNation(snap);
                case 1:
                    return FormatEconomy(snap);
                case 2:
                    return FormatMilitary(snap);
                case 3:
                    return FormatResearch(snap);
                default:
                    return FormatWorld(snap, session);
            }
        }

        private static string FormatNation(CountrySnapshot snap)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Peringkat: #{snap.Ranking.Rank} ({snap.Ranking.Tier}, skor {snap.Ranking.Score:F3})");
            sb.AppendLine($"Stabilitas: {snap.Society.Stability:P1} | Arah Negara: {snap.Society.Direction:F2}");
            sb.AppendLine(
                $"Pekerja: {Stock(snap, "pekerja"):N0} | Lansia: {snap.ElderlyShare:P1} | Pengangguran: {snap.Society.Unemployment:P1}"
            );
            sb.AppendLine(
                $"Korupsi: {snap.Corruption:P1} | Keragaman: {snap.Diversity:P1} | Separatisme: {snap.Province.Pressure:P1}"
            );
            sb.AppendLine(
                $"Standar Hidup: {snap.Finance.LivingStandard:P1} | Modal Politik: {snap.Actors.Capital:F2} | Agenda: {snap.Actors.AgendaId}"
            );
            return sb.ToString();
        }

        private static string FormatEconomy(CountrySnapshot snap)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Output Tahunan: {snap.Finance.Output:N0} | Pendapatan: {snap.Finance.Revenue:N0}");
            sb.AppendLine(
                $"Defisit: {snap.Finance.Deficit:N0} | Inflasi: {snap.Inflation:P1} | Indeks Harga: {snap.Finance.PriceLevel:F2}"
            );
            sb.AppendLine(
                $"Utang: {snap.Finance.Debt:N0} ({snap.Finance.DebtToOutput:P0} PDB) | Kepercayaan: {snap.Finance.Trust:P1}"
            );
            sb.AppendLine($"Kualitas Sipil: {snap.Finance.CivilQuality:P1} | Cadangan SDA: {snap.ResourceReserve:P1}");
            sb.AppendLine($"Neraca Dagang: {snap.Trade.Balance:N0} | Penularan Krisis: {snap.Finance.Contagion:P1}");
            return sb.ToString();
        }

        private static string FormatMilitary(CountrySnapshot snap)
        {
            var sb = new StringBuilder();
            string warTxt = snap.War.AtWar ? $"PERANG vs {snap.War.OpponentId.ToUpperInvariant()}" : "Damai";
            sb.AppendLine($"Status: {warTxt} | Provinsi: {snap.War.Held} | Blokade: {snap.War.Blockade:P0}");
            sb.AppendLine($"Kekuatan Front: {snap.War.Strength:F1} | Suplai Front: {snap.War.Supply:P0}");
            sb.AppendLine(
                $"Pasukan: {Stock(snap, "pasukan"):F1} | Peralatan: {Stock(snap, "peralatan"):F1} | Amunisi: {Stock(snap, "amunisi"):F0}"
            );
            sb.AppendLine(
                $"Armada: {Stock(snap, "armada"):F1} | Pesawat: {Stock(snap, "pesawat"):F1} | Hanud: {Stock(snap, "pertahanan_udara"):F1}"
            );
            sb.AppendLine($"Rudal: {Stock(snap, "rudal"):F1} | Hulu Ledak Nuklir: {Stock(snap, "hulu_ledak"):F1}");
            return sb.ToString();
        }

        private static string FormatResearch(CountrySnapshot snap)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Level AI: Tier {snap.AiState.AiLevel} | Otomasi Kerja: {snap.AiState.AutomationLevel:P1}");
            sb.AppendLine(
                $"Program AI: {EmptyAs(snap.AiState.ProgramLevel, "-")} | UBI Sosial: {EmptyAs(snap.AiState.UbiLevel, "-")}"
            );
            sb.AppendLine($"Stok Cip: {Stock(snap, "cip"):F1} | Komputasi: {Stock(snap, "komputasi"):F1}");
            sb.AppendLine(
                $"Pendidikan: {Stock(snap, "pendidikan"):N0} | Brain Drain Peneliti: {snap.ResearcherBrainDrain:+0.0;-0.0;0.0}"
            );
            sb.AppendLine($"Kualitas Sipil: {snap.Finance.CivilQuality:P1}");
            return sb.ToString();
        }

        private static string FormatWorld(CountrySnapshot snap, GameSession session)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Aliansi: {snap.Diplomacy.AllianceCount} | Pakta Dagang: {snap.Diplomacy.TradePactCount}");
            string orgs =
                snap.Diplomacy.OrganizationNames.Count > 0
                    ? string.Join(", ", snap.Diplomacy.OrganizationNames)
                    : "(belum ada)";
            sb.AppendLine($"Organisasi: {orgs}");
            if (session.LatestYear != null)
            {
                ClimateReading cl = session.LatestYear.Climate;
                sb.AppendLine(
                    $"Iklim Global: CO2 {cl.Co2:F0} ppm | Suhu +{cl.TemperatureDelta:F2}C | Muka Laut +{cl.SeaLevelMeters:F2}m"
                );
            }

            sb.AppendLine($"Peringkat Dunia: #{snap.Ranking.Rank} ({snap.Ranking.Tier})");
            return sb.ToString();
        }

        private static double Stock(CountrySnapshot snap, string id) =>
            snap.Stocks.TryGetValue(id, out double val) ? val : 0.0;

        private static string EmptyAs(string text, string fallback) => string.IsNullOrEmpty(text) ? fallback : text;
    }
}
