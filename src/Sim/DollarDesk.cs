using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;

namespace GS.Sim
{
    public sealed class DollarDesk : Forkable
    {
        private static readonly string[] MoneyTopics = { "output", "defisit" };

        private readonly DollarRules _rules;
        private ModelSet _models;

        internal DollarDesk(ModelSet models, DollarRules rules)
        {
            _models = models;
            _rules = rules;
        }

        public bool IsActive => _rules.IsActive;

        public double Now(string countryId, double units) =>
            IsActive ? units * Rate(countryId) / _models.Finance.ReadNow(countryId).Deflator : units;

        public double Year(CountrySnapshot snapshot, double units)
        {
            CountrySnapshot found = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            return IsActive ? units * Rate(found.CountryId) / found.Finance.Deflator : units;
        }

        public double Yearly(string countryId)
        {
            FinanceReading year = _models.Finance.Read(countryId);
            if (!IsActive)
            {
                return year.Output;
            }

            return year.Output > 0.0 ? year.Output * Rate(countryId) / year.Deflator : Start(countryId);
        }

        public GrowthReading Growth(string countryId) => _models.Growth.Read(countryId);

        public CauseReport Convert(CauseReport report)
        {
            CauseReport found = report ?? throw new ArgumentNullException(nameof(report));
            if (!IsActive || !MoneyTopics.Contains(found.Topic))
            {
                return found;
            }

            double scale = Now(found.CountryId, 1.0);
            var factors = found.Factors.Select(item => Scaled(item, scale)).ToList();
            return new CauseReport(found.CountryId, found.Topic, found.Value * scale, factors);
        }

        public double Rate(string countryId)
        {
            TerritoryMap map = _models.War.Map;
            double dollars = 0.0;
            double units = 0.0;
            foreach (string provinceId in map.OwnedBy(countryId))
            {
                string home = map.Home(provinceId);
                double share = map.Province(provinceId).ResourceShare;
                dollars += _rules.StartGdp.GetValueOrDefault(home) * share * _models.Growth.Level(provinceId);
                units += _models.Finance.StartOutput(home) * share;
            }

            return units > 0.0 ? dollars / units : 0.0;
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _models = forks.Fork(_models);
        }

        private static CauseFactor Scaled(CauseFactor item, double scale) =>
            new CauseFactor(item.Label, item.Value * scale, item.Impact * scale, item.Detail);

        private double Start(string countryId)
        {
            TerritoryMap map = _models.War.Map;
            return map.OwnedBy(countryId)
                .Sum(id => _rules.StartGdp.GetValueOrDefault(map.Home(id)) * map.Province(id).ResourceShare);
        }
    }
}
