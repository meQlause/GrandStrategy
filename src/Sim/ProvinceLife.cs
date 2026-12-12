using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;
using PolicyLookup = System.Func<string, GS.Data.IntegrationPolicyRule?>;
using Profiles = System.Collections.Generic.Dictionary<string, GS.Core.IdentityProfile>;
using Readings = System.Collections.Generic.Dictionary<string, GS.Sim.ProvinceLifeReading>;
using Shares = System.Collections.Generic.Dictionary<string, double>;
using Stats = System.ValueTuple<double, double>;

namespace GS.Sim
{
    internal sealed class ProvinceLife
    {
        private const string Source = "ketimpangan";
        private readonly ProvinceLifeRules _rules;
        private readonly Shares _initial;
        private readonly Shares _people;
        private readonly Shares _pressure = new Shares();
        private readonly Shares _campus = new Shares();
        private readonly Shares _tourism = new Shares();
        private readonly HashSet<string> _alarmed = new HashSet<string>();
        private readonly ProvinceIntegrationBook _integration;
        private readonly Readings _readings = new Readings();
        private readonly Dictionary<string, List<string>> _notes = new Dictionary<string, List<string>>();
        private readonly Profiles _identities;

        public ProvinceLife(ProvinceLifeRules rules, Countries homes)
        {
            _rules = rules;
            var all = homes.Values.SelectMany(item => item.Provinces).ToList();
            _initial = all.ToDictionary(item => item.ProvinceId, item => item.PopulationShare);
            _identities = all.ToDictionary(item => item.ProvinceId, item => item.Traits.Identity);
            _people = new Shares(_initial);
            _integration = new ProvinceIntegrationBook(rules, homes);
            foreach (Country country in homes.Values)
            {
                var ids = country.Provinces.Select(item => item.ProvinceId);
                (double edu, double integ, double youth) = ProvinceProfileEffects.Averages(_integration, ids, _people);
                _readings[country.CountryId] = new ProvinceLifeReading
                {
                    AverageEducation = edu,
                    AverageIntegration = integ,
                    AverageYouth = youth,
                };
            }
        }

        private ProvinceLife(ProvinceLife source, IEnumerable<string> activeProvinces)
        {
            var keys = activeProvinces.ToList();
            _rules = source._rules;
            _initial = source._initial;
            _people = new Shares();
            _identities = source._identities;
            ProvinceMood.CopySubset(source._people, _people, keys);
            ProvinceMood.CopySubset(source._pressure, _pressure, keys);
            _integration = source._integration.Fork(keys);
        }

        public ProvinceIntegrationBook Integration => _integration;

        public ProvinceLife Fork(IEnumerable<string> activeProvinces) => new ProvinceLife(this, activeProvinces);

        public double Share(string id) => _people.TryGetValue(id, out double share) ? share : _initial[id];

        public double Separatism(string provinceId) => _pressure.GetValueOrDefault(provinceId);

        public void SeedSeparatism(IEnumerable<string> ids, double initial) =>
            ProvinceMood.Seed(_pressure, ids, initial);

        public void OnAnnexed(IEnumerable<string> provinceIds, string toId, int year, double initialSeparatism)
        {
            List<string> list = provinceIds.ToList();
            _integration.OnAnnexed(list, toId, year);
            SeedSeparatism(list, initialSeparatism);
        }

        public void ClearSeparatism(IEnumerable<string> provinceIds)
        {
            foreach (string id in provinceIds)
            {
                _pressure[id] = 0.0;
                _alarmed.Remove(id);
            }
        }

        public ProvinceLifeReading Reading(string id) => _readings.GetValueOrDefault(id) ?? new ProvinceLifeReading();

        public void Note(string countryId, string text)
        {
            List<string> list = _notes.GetValueOrDefault(countryId) ?? new List<string>();
            list.Add(text);
            _notes[countryId] = list;
        }

        public void Monthly(IReadOnlyList<ProvinceSample> samples, Country country, bool atWar)
        {
            double population = country.Ledger.Get(_rules.PopulationId) / TickScheduler.MonthsPerYear;
            foreach (ProvinceSample item in samples)
            {
                item.IsAtWar = atWar;
                item.Education = _integration.ProfileOf(item.ProvinceId)?.Education ?? 0.5;
                double people = _people[item.ProvinceId] * population * item.Health;
                double campus = ProvinceMonthlyStep.Campus(country, item, people, _rules);
                double tourism = ProvinceMonthlyStep.Tourism(country, item, people, _rules);
                ProvinceMonthlyStep.Accumulate(_campus, country.CountryId, campus);
                ProvinceMonthlyStep.Accumulate(_tourism, country.CountryId, tourism);
                ProvinceMonthlyStep.Garrison(country, item, _rules, _integration.PolicyOf(item.ProvinceId));
            }
        }

        public void Yearly(IReadOnlyList<ProvinceSample> samples, Countries countries)
        {
            var open = samples.Where(item => !item.IsOccupied);
            foreach (IGrouping<string, ProvinceSample> group in open.GroupBy(item => item.CountryId))
            {
                Govern(countries[group.Key], group.ToList());
            }

            _campus.Clear();
            _tourism.Clear();
            _notes.Clear();
        }

        internal double Mismatch(string provinceId, IdentityProfile identity)
        {
            IdentityProfile local = _identities.GetValueOrDefault(provinceId, IdentityProfile.Empty);
            return local.Mismatch(identity);
        }

        private static void UpdateStability(Country country, double factor)
        {
            country.Modifiers.RemoveSource(Source);
            if (factor < 1.0)
            {
                country.Modifiers.Put(new Modifier(Source, SocietyKeys.Stability, factor, 0.0));
            }
        }

        private void Govern(Country country, IReadOnlyList<ProvinceSample> open)
        {
            var inflows = new Shares();
            double moved = ProvinceFlow.Migrate(open, _people, _rules, inflows);
            PrepareSamples(open, country, inflows);
            Shares satisfaction = ProvinceMood.Satisfy(open, _people, _initial, _rules);
            HashSet<string>? annexed = ProvinceMood.Annexed(open);
            PolicyLookup policyOf = id => annexed?.Contains(id) == true ? _integration.PolicyOf(id) : null;
            ProvinceMood.Press(satisfaction, _pressure, _rules, policyOf);
            _integration.UpdateYearly(open, country);
            double spread = ProvinceMood.Spread(satisfaction, _people);
            double pressure = ProvinceMood.Pressure(satisfaction, _pressure, _people);
            UpdateStability(country, ProvinceMood.Factor(spread, pressure, open.Count, _rules));
            RecordReading(country, moved, (spread, pressure), satisfaction.Keys);
        }

        private void PrepareSamples(IReadOnlyList<ProvinceSample> open, Country country, Shares inflows)
        {
            double all = open.Sum(item => _people[item.ProvinceId]);
            double output = open.Sum(item => item.Output);
            double average = all > 0.0 ? output / all : 0.0;
            double population = country.Ledger.Get(_rules.PopulationId);
            foreach (ProvinceSample item in open)
            {
                item.Population = population;
                item.LocalShare = _people[item.ProvinceId];
                item.InitialShare = _initial.GetValueOrDefault(item.ProvinceId);
                item.AverageOutput = average;
                item.InflowShare = inflows.GetValueOrDefault(item.ProvinceId);
                item.CulturalMismatch = Mismatch(item.ProvinceId, country.Identity);
            }
        }

        private void RecordReading(Country country, double moved, Stats stats, IEnumerable<string> ids)
        {
            string id = country.CountryId;
            var keys = ids.ToList();
            (double edu, double integ, double youth) = ProvinceProfileEffects.Averages(_integration, keys, _people);
            var ranked = keys.OrderByDescending(key => _pressure.GetValueOrDefault(key)).ThenBy(key => key);
            string worst = ranked.FirstOrDefault() ?? string.Empty;
            _readings[id] = new ProvinceLifeReading
            {
                Moved = moved * country.Ledger.Get(_rules.PopulationId),
                Inequality = stats.Item1,
                Pressure = stats.Item2,
                PressureProvince = worst,
                Campus = _campus.GetValueOrDefault(id),
                Tourism = _tourism.GetValueOrDefault(id),
                AverageEducation = edu,
                AverageIntegration = integ,
                AverageYouth = youth,
                Alarms = ProvinceMonthlyStep.Alarms(keys, _pressure, _alarmed, _rules),
                FocusChanges = _notes.GetValueOrDefault(id) ?? new List<string>(),
            };
        }
    }
}
