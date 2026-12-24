using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal sealed class ClimateStep : Forkable
    {
        private readonly ClimateRules _rules;
        private Dictionary<string, double> _riskCache;
        private bool _hasActive;

        public ClimateStep(ClimateRules rules)
        {
            _rules = rules ?? ClimateRules.None;
            _riskCache = new Dictionary<string, double>();
            Co2 = _rules.Atmosphere.InitialCo2;
        }

        private ClimateStep(ClimateStep source)
        {
            _rules = source._rules;
            _riskCache = source._riskCache;
            Co2 = source.Co2;
            TemperatureDelta = source.TemperatureDelta;
            SeaLevelMeters = source.SeaLevelMeters;
            AnnualEmissions = source.AnnualEmissions;
            _hasActive = source._hasActive;
        }

        public double Co2 { get; private set; }

        public double TemperatureDelta { get; private set; }

        public double SeaLevelMeters { get; private set; }

        public double AnnualEmissions { get; private set; }

        public ClimateStep Fork() => new ClimateStep(this);

        public ClimateReading Read() => new ClimateReading(Co2, TemperatureDelta, SeaLevelMeters, AnnualEmissions);

        public void CloseYear(IReadOnlyList<Country> live, ModelSet models)
        {
            if (!_rules.IsActive)
            {
                return;
            }

            double total = 0.0;
            for (int index = 0; index < live.Count; index++)
            {
                total += CountryEmissions(live[index], models);
            }

            AdvanceAtmosphere(total);
            _riskCache.Clear();
            TerritoryMap map = models.War.Map;
            for (int index = 0; index < live.Count; index++)
            {
                _riskCache[live[index].CountryId] = ClimateImpact.Vulnerability(live[index], map);
                ApplyCountry(live[index], models, true);
            }
        }

        public void ForecastYear(Country country, ModelSet models)
        {
            if (_rules.IsActive && (TemperatureDelta > 0.0 || SeaLevelMeters > 0.0))
            {
                ApplyCountry(country, models, false);
            }
        }

        public double Exposure(Country country, ModelSet models)
        {
            TerritoryMap map = models.War.Map;
            double risk =
                !map.HasMoved && _riskCache.TryGetValue(country.CountryId, out double cached)
                    ? cached
                    : ClimateImpact.Vulnerability(country, map);
            return ClimateImpact.Exposure(_rules, TemperatureDelta, risk);
        }

        internal double CountryEmissions(Country country, ModelSet models)
        {
            int techTier = models.Research?.Tier(country.CountryId, _rules.CleanTechBranch) ?? 0;
            int taxStep = models.Finance.Policy(country.CountryId).Steps.GetValueOrDefault(ClimateKeys.CarbonTax);
            double cut = _rules.CleanCut(techTier, taxStep);
            double gross = 0.0;
            foreach (KeyValuePair<string, double> item in _rules.Emissions)
            {
                if (country.LastRuns.TryGetValue(item.Key, out RecipeRun? run))
                {
                    gross += run.Rate * item.Value;
                }
            }

            return country.Modifiers.Resolve(ProgramKeys.Emission, gross * (1.0 - cut));
        }

        protected override void Rewire(ForkMap map)
        {
            _riskCache = map.Copy(_riskCache);
        }

        private void AdvanceAtmosphere(double emissions)
        {
            AnnualEmissions = emissions;
            Co2 = _rules.Atmosphere.NextCo2(Co2, emissions);
            TemperatureDelta = _rules.Atmosphere.TargetTemperature(Co2);
            SeaLevelMeters = _rules.Coastal.NextSeaLevel(SeaLevelMeters, TemperatureDelta);
        }

        private void ApplyCountry(Country country, ModelSet models, bool applyDamage)
        {
            if (TemperatureDelta <= 0.0 && SeaLevelMeters <= 0.0)
            {
                if (_hasActive)
                {
                    country.Modifiers.RemoveSource(ClimateKeys.ClimateSource);
                }

                return;
            }

            _hasActive = true;
            ClimateImpact.Apply(_rules, Read(), country, models);
            if (applyDamage)
            {
                ClimateImpact.ApplyDamage(_rules, SeaLevelMeters, country.CountryId, models);
            }
        }
    }
}
