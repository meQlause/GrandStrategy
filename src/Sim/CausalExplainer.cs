using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Economy;
using GS.Society;

namespace GS.Sim
{
    internal static class CausalExplainer
    {
        public static CauseReport Explain(ModelSet models, string countryId, string topic)
        {
            string raw = (topic ?? string.Empty).Trim();
            string key = raw.ToUpperInvariant();
            if (!models.ById.TryGetValue(countryId, out Country? country))
            {
                return new CauseReport(countryId, raw, 0.0, Array.Empty<CauseFactor>());
            }

            if (key.StartsWith("HUBUNGAN:", StringComparison.Ordinal))
            {
                return Relation(models, countryId, raw.Substring("hubungan:".Length));
            }

            if (key == "STABILITAS")
            {
                return Stability(models, country);
            }

            return key == "KEPERCAYAAN" || key == "UTANG"
                ? Trust(models, countryId)
                : ExplainEconomic(models, country, key, raw);
        }

        private static CauseReport ExplainEconomic(ModelSet models, Country country, string key, string raw)
        {
            switch (key)
            {
                case "DEFISIT":
                    return Deficit(models, country.CountryId);
                case "KUALITAS_SIPIL":
                    return CivilQuality(models, country);
                case "CADANGAN":
                    return Reserves(models, country);
                case "IKLIM":
                    return Climate(models, country.CountryId);
                case "KEPUASAN":
                    return Satisfaction(models, country.CountryId);
                default:
                    return new CauseReport(country.CountryId, raw, 0.0, Array.Empty<CauseFactor>());
            }
        }

        private static CauseReport Stability(ModelSet models, Country country)
        {
            SocietyReading society = models.Society.Read(country.CountryId);
            var factors = new List<CauseFactor>();
            foreach (Contribution item in society.Trace.OrderByDescending(entry => Math.Abs(entry.Delta)).Take(5))
            {
                string label = item.NeedId + " (" + item.GroupId + ")";
                factors.Add(new CauseFactor(label, item.Delta, item.Delta, "kelompok"));
            }

            double modFactor = country.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            if (Math.Abs(modFactor - 1.0) > 0.001)
            {
                factors.Add(new CauseFactor("modifier stabilitas", modFactor, modFactor - 1.0, "kebijakan/krisis"));
            }

            factors.Add(new CauseFactor("korupsi", society.Corruption, -society.Corruption, "pita: " + society.Band));
            return new CauseReport(country.CountryId, "stabilitas", society.Stability, factors);
        }

        private static CauseReport Satisfaction(ModelSet models, string countryId)
        {
            SocietyReading society = models.Society.Read(countryId);
            int groups = Math.Max(1, society.Satisfaction.Count);
            var factors = society
                .Satisfaction.Select(item => new CauseFactor(item.Key, item.Value, item.Value / groups, "kelompok"))
                .ToList();
            double mean = HudMetricReader.MeanSatisfaction(society.Satisfaction.Values.ToList());
            return new CauseReport(countryId, "kepuasan", mean, factors);
        }

        private static CauseReport Trust(ModelSet models, string countryId)
        {
            FinanceReading fin = models.Finance.Read(countryId);
            string mode = fin.IsInCrisis ? "krisis" : "normal";
            var factors = new List<CauseFactor>
            {
                new CauseFactor("rasio utang/output", fin.DebtToOutput, -fin.DebtTerm, "beban utang"),
                new CauseFactor("stabilitas", fin.StabilityTerm, fin.StabilityTerm, "penopang"),
                new CauseFactor("inflasi", fin.Inflation, -fin.Inflation, "tekanan harga"),
                new CauseFactor("penularan krisis", fin.Contagion, -fin.Contagion, "mitra krisis"),
                new CauseFactor("suku bunga", fin.InterestRate, -fin.InterestRate, mode),
            };
            return new CauseReport(countryId, "kepercayaan", fin.Trust, factors);
        }

        private static CauseReport Deficit(ModelSet models, string countryId)
        {
            FinanceReading fin = models.Finance.Read(countryId);
            var factors = new List<CauseFactor>
            {
                new CauseFactor("pendapatan", fin.Revenue, fin.Revenue, "pajak & bea"),
                new CauseFactor("bunga utang", fin.Interest, -fin.Interest, "bunga tahunan"),
                new CauseFactor("birokrasi", fin.Bureaucracy, -fin.Bureaucracy, "aparatur"),
                new CauseFactor("beban penuaan", fin.AgingBurden, -fin.AgingBurden, "lansia"),
            };
            foreach (KeyValuePair<string, double> spend in fin.Spending.OrderByDescending(item => item.Value).Take(3))
            {
                factors.Add(new CauseFactor("belanja " + spend.Key, spend.Value, -spend.Value, "anggaran"));
            }

            return new CauseReport(countryId, "defisit", fin.Deficit, factors);
        }

        private static CauseReport CivilQuality(ModelSet models, Country country)
        {
            string id = country.CountryId;
            FinanceReading fin = models.Finance.Read(id);
            int step = models.Finance.Policy(id).Steps.GetValueOrDefault(FinanceKeys.QualityStandard, 1);
            double people = Math.Max(1.0, country.Ledger.Get(models.Content.World.Population.PopulationStockId));
            double schooling = country.Ledger.Get("pendidikan") / people;
            double capital = country.Ledger.Get("modal") / people;
            string level = "tingkat " + step.ToString(CultureInfo.InvariantCulture);
            var factors = new List<CauseFactor>
            {
                new CauseFactor("standar mutu", step, step * 0.3, level),
                new CauseFactor("pendidikan/kapita", schooling, schooling, "kualitas SDM"),
                new CauseFactor("modal/kapita", capital, capital, "kapasitas industri"),
            };
            return new CauseReport(id, "kualitas_sipil", fin.CivilQuality, factors);
        }

        private static CauseReport Reserves(ModelSet models, Country country)
        {
            double ratio = models.Depletion.ReadRatio(country.CountryId);
            double mine = country.Modifiers.Resolve("tambang", 1.0);
            double power = country.Modifiers.Resolve("pembangkit", 1.0);
            var factors = new List<CauseFactor>
            {
                new CauseFactor("rasio cadangan", ratio, ratio - 1.0, "sisa cadangan"),
                new CauseFactor("efisiensi tambang", mine, mine - 1.0, "produksi mineral"),
                new CauseFactor("efisiensi pembangkit", power, power - 1.0, "produksi energi"),
            };
            return new CauseReport(country.CountryId, "cadangan", ratio, factors);
        }

        private static CauseReport Climate(ModelSet models, string countryId)
        {
            ClimateReading read = models.Climate.Read();
            int taxStep = models.Finance.Policy(countryId).Steps.GetValueOrDefault(ClimateKeys.CarbonTax, 0);
            var factors = new List<CauseFactor>
            {
                new CauseFactor("kenaikan suhu", read.TemperatureDelta, -read.TemperatureDelta, "derajat C"),
                new CauseFactor("konsentrasi CO2", read.Co2, -read.Co2, "karbon global"),
                new CauseFactor("kenaikan muka laut", read.SeaLevelMeters, -read.SeaLevelMeters, "meter"),
                new CauseFactor("pajak karbon", taxStep, taxStep * 0.5, "kebijakan domestik"),
            };
            return new CauseReport(countryId, "iklim", read.TemperatureDelta, factors);
        }

        private static CauseReport Relation(ModelSet models, string countryId, string targetId)
        {
            RelationReading read = models.Trade.Relations.Read(countryId, targetId);
            var factors = new List<CauseFactor>
            {
                new CauseFactor("skor sebelumnya", read.Before, read.Value - read.Before, "pita: " + read.Band),
            };
            if (read.Cause != null)
            {
                factors.Add(new CauseFactor(read.Cause.Kind, read.Cause.Amount, read.Cause.Amount, "utama"));
            }

            if (models.Diplomacy.Book.HasAlliance(countryId, targetId))
            {
                factors.Add(new CauseFactor("aliansi", 1.0, 0.2, "sekutu aktif"));
            }

            if (models.Diplomacy.Book.HasTradePact(countryId, targetId))
            {
                factors.Add(new CauseFactor("pakta dagang", 1.0, 0.1, "perjanjian aktif"));
            }

            return new CauseReport(countryId, "hubungan:" + targetId, read.Value, factors);
        }
    }
}
