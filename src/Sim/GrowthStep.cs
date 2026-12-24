using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed class GrowthStep
    {
        private readonly GrowthRules _rules;
        private readonly Dictionary<string, double> _levels = new Dictionary<string, double>();
        private readonly Dictionary<string, double[]> _starts = new Dictionary<string, double[]>();
        private readonly Dictionary<string, GrowthReading> _readings = new Dictionary<string, GrowthReading>();
        private int _years;

        public GrowthStep(GrowthRules rules)
        {
            _rules = rules;
        }

        public double Level(string provinceId) => _levels.GetValueOrDefault(provinceId, 1.0);

        public GrowthReading Read(string countryId) => _readings.GetValueOrDefault(countryId, GrowthReading.Empty);

        public void CloseYear(IReadOnlyList<Country> live, ModelSet models)
        {
            if (!_rules.IsActive)
            {
                return;
            }

            foreach (Country country in live)
            {
                Advance(country, models);
            }

            _years++;
            live.ToList().ForEach(country => Teach(country, models));
        }

        public void Begin(IReadOnlyList<Country> live, ModelSet models)
        {
            if (_rules.IsActive)
            {
                live.ToList().ForEach(country => Teach(country, models));
            }
        }

        public double Wealth(string countryId, ModelSet models)
        {
            List<string> provinces = models.War.Map.OwnedBy(countryId).ToList();
            bool isKnown = _rules.IsActive && provinces.Count > 0;
            return isKnown ? Math.Clamp(Math.Exp(-provinces.Average(item => Gap(item, models))), 0.0, 1.0) : 0.5;
        }

        private void Teach(Country country, ModelSet models)
        {
            List<string> provinces = models.War.Map.OwnedBy(country.CountryId).ToList();
            double gap = provinces.Count > 0 ? provinces.Average(item => Gap(item, models)) : 0.0;
            foreach (GrowthSpill spill in _rules.Spills)
            {
                country.Modifiers.Put(GrowthKeys.Source, spill.TargetId, spill.Factor(gap), 0.0);
            }
        }

        private void Advance(Country country, ModelSet models)
        {
            string id = country.CountryId;
            List<string> provinces = models.War.Map.OwnedBy(id).ToList();
            if (provinces.Count == 0)
            {
                return;
            }

            List<CauseFactor> policy = Policy(country, models);
            double gap = provinces.Average(item => Gap(item, models));
            double momentum = provinces.Average(item => Momentum(item, models));
            double before = models.Dollars.Rate(id);
            foreach (string provinceId in provinces)
            {
                double pull = (_rules.Pace.CatchUp * Gap(provinceId, models)) + Momentum(provinceId, models);
                double rate = Bound(_rules.Pace.FrontierGrowth + pull + policy.Sum(item => item.Impact));
                _levels[provinceId] = Level(provinceId) * (1.0 + rate);
            }

            double after = models.Dollars.Rate(id);
            models.Finance.Reprice(id, before > 0.0 && after > 0.0 ? before / after : 1.0);
            GrowthPace pace = _rules.Pace;
            var factors = new List<CauseFactor>
            {
                new CauseFactor("teknologi dunia", 0.0, pace.FrontierGrowth, "laju negara terdepan"),
                new CauseFactor("mengejar negara maju", gap, pace.CatchUp * gap, "jarak pendapatan"),
                new CauseFactor("momentum sejak 2000", 0.0, momentum, "tren awal yang memudar"),
            };
            factors.AddRange(policy);
            _readings[id] = new GrowthReading(Bound(factors.Sum(item => item.Impact)), factors);
        }

        private double Bound(double rate) => Math.Clamp(rate, _rules.Shocks.Min, _rules.Shocks.Max);

        private double Fade() => Math.Exp(-_years / _rules.Pace.FadeYears);

        private double Momentum(string provinceId, ModelSet models) =>
            _rules.Momentum.GetValueOrDefault(models.War.Map.Home(provinceId)) * Fade();

        private double Gap(string provinceId, ModelSet models)
        {
            double start = _rules.Income.GetValueOrDefault(models.War.Map.Home(provinceId));
            double frontier = _rules.Pace.FrontierIncome * Math.Pow(1.0 + _rules.Pace.FrontierGrowth, _years);
            return start > 0.0 ? Math.Log(frontier / (start * Level(provinceId))) : 0.0;
        }

        private List<CauseFactor> Policy(Country country, ModelSet models)
        {
            IReadOnlyList<GrowthDriver> drivers = _rules.Policy.Drivers;
            double[] scores = drivers
                .Select(item => item.Score(GrowthDrivers.Read(models, country, item.DriverId)))
                .ToArray();
            if (!_starts.TryGetValue(country.CountryId, out double[]? start))
            {
                start = scores;
                _starts[country.CountryId] = scores;
            }

            var factors = new List<CauseFactor>();
            for (int index = 0; index < drivers.Count; index++)
            {
                double usual = (start[index] * Fade()) + (_rules.Policy.Reference * (1.0 - Fade()));
                double impact = _rules.Policy.Gain * drivers[index].Weight * (scores[index] - usual);
                string label = drivers[index].DriverId;
                factors.Add(new CauseFactor(label, scores[index], impact, "dibanding kebiasaan awal"));
            }

            AddShocks(factors, country.CountryId, models);
            return factors;
        }

        private void AddShocks(List<CauseFactor> factors, string countryId, ModelSet models)
        {
            if (models.War.Book.IsAtWar(countryId))
            {
                factors.Add(new CauseFactor("perang", 1.0, -_rules.Shocks.War, "produksi dan modal terganggu"));
            }

            if (models.Finance.IsInCrisis(countryId))
            {
                factors.Add(new CauseFactor("krisis utang", 1.0, -_rules.Shocks.Crisis, "investasi tertahan"));
            }
        }
    }
}
