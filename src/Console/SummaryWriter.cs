using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using Snapshot = GS.Sim.YearSnapshotEventArgs;

namespace GS.Console
{
    internal static class SummaryWriter
    {
        public static void Write(Simulation simulation, int years, Snapshot finalSnapshot, TextWriter output)
        {
            output.WriteLine("simulated " + years.ToString(CultureInfo.InvariantCulture) + " years");
            foreach (Country country in simulation.Countries)
            {
                output.WriteLine(country.CountryId);
                foreach (StockDefinition stock in simulation.Stocks)
                {
                    string amount = country.Ledger.Get(stock.StockId).ToString("F1", CultureInfo.InvariantCulture);
                    output.WriteLine("  " + stock.Name + ": " + amount);
                }

                foreach (RecipeRun run in country.LastRuns.Values)
                {
                    output.WriteLine("  last " + run.RecipeId + " limited by " + (run.LimitingStockId ?? "capacity"));
                }
            }

            WriteRankings(simulation, output);
            WriteLegacy(simulation, output);
            WriteDominance(simulation, output);
            WriteClimate(simulation, output);
            WriteDiplomacy(finalSnapshot, output);
        }

        private static void WriteRankings(Simulation simulation, TextWriter output)
        {
            var ranked = simulation
                .LatestRankings.OrderBy(item => item.Value.Rank)
                .ThenBy(item => item.Key, StringComparer.Ordinal)
                .ToList();
            if (ranked.Count == 0)
            {
                return;
            }

            output.WriteLine("peringkat kekuatan akhir:");
            foreach (KeyValuePair<string, PowerRanking> item in ranked)
            {
                PowerRanking rank = item.Value;
                var parts = RankingKeys.Categories.Select(key => key + "=" + Format(rank.Categories[key]));
                string categories = string.Join(", ", parts);
                string line =
                    "  #"
                    + rank.Rank.ToString(CultureInfo.InvariantCulture)
                    + " "
                    + item.Key
                    + " ("
                    + rank.Tier
                    + ", skor="
                    + Format(rank.Score)
                    + "): "
                    + categories;
                output.WriteLine(line);
            }
        }

        private static void WriteLegacy(Simulation simulation, TextWriter output)
        {
            if (simulation.LegacyScores.Count == 0)
            {
                return;
            }

            output.WriteLine("skor warisan:");
            foreach (LegacyScore item in simulation.LegacyScores)
            {
                string line =
                    "  "
                    + item.CountryId
                    + ": puncak="
                    + item.PeakYears.ToString(CultureInfo.InvariantCulture)
                    + " tahun, skor_rata="
                    + Format(item.AverageScore);
                output.WriteLine(line);
            }
        }

        private static void WriteDominance(Simulation simulation, TextWriter output)
        {
            output.WriteLine("era dominasi:");
            if (simulation.DominanceEras.Count == 0)
            {
                output.WriteLine("  (tidak ada era dominasi memenuhi syarat)");
                return;
            }

            foreach (DominanceEra era in simulation.DominanceEras)
            {
                string span =
                    era.StartYear.ToString(CultureInfo.InvariantCulture)
                    + "-"
                    + era.EndYear.ToString(CultureInfo.InvariantCulture);
                string line =
                    "  era adidaya: "
                    + era.CountryId
                    + " ("
                    + span
                    + ", "
                    + era.Years.ToString(CultureInfo.InvariantCulture)
                    + " tahun)";
                output.WriteLine(line);
            }
        }

        private static string Format(double value) => value.ToString("F3", CultureInfo.InvariantCulture);

        private static void WriteClimate(Simulation simulation, TextWriter output)
        {
            if (!simulation.ClimateRules.IsActive)
            {
                return;
            }

            ClimateReading climate = simulation.Climate;
            output.WriteLine("iklim global akhir:");
            output.WriteLine("  co2: " + Format(climate.Co2) + " ppm");
            output.WriteLine("  suhu: +" + Format(climate.TemperatureDelta) + " C");
            output.WriteLine("  muka laut: +" + Format(climate.SeaLevelMeters) + " m");
            output.WriteLine("  emisi tahunan: " + Format(climate.AnnualEmissions) + " ppm/tahun");
        }

        private static void WriteDiplomacy(Snapshot snapshot, TextWriter output)
        {
            output.WriteLine("diplomasi akhir:");
            List<CountrySnapshot> countries = snapshot
                .Countries.OrderBy(item => item.CountryId, StringComparer.Ordinal)
                .ToList();
            foreach (CountrySnapshot country in countries)
            {
                output.WriteLine("  " + country.CountryId + ":");
                output.WriteLine("    aliansi: " + List(country.Diplomacy.Allies));
                output.WriteLine("    pakta dagang: " + List(country.Diplomacy.TradePartners));
                output.WriteLine("    organisasi: " + List(country.Diplomacy.OrganizationNames));
            }
        }

        private static string List(IReadOnlyList<string> values)
        {
            return values.Count == 0 ? "(tidak ada)" : string.Join(", ", values);
        }
    }
}
