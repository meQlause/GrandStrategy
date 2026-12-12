using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Ids = System.Collections.Generic.IReadOnlyList<string>;
using ReserveMap = System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, double>>;

namespace GS.Sim
{
    internal sealed class DepletionStep
    {
        private readonly DepletionRules _rules;
        private readonly ReserveMap _initial;
        private readonly ReserveMap _remaining;

        public DepletionStep(DepletionRules rules, IReadOnlyList<Country> countries)
        {
            _rules = rules ?? DepletionRules.None;
            _initial = new ReserveMap();
            _remaining = new ReserveMap();
            foreach (Country country in countries)
            {
                SeedCountry(country);
            }
        }

        private DepletionStep(DepletionStep source, Ids activeIds)
        {
            _rules = source._rules;
            _initial = CopySubset(source._initial, activeIds);
            _remaining = CopySubset(source._remaining, activeIds);
        }

        public DepletionStep Fork(Ids activeIds) => new DepletionStep(this, activeIds);

        public void Register(Country country)
        {
            if (!_initial.ContainsKey(country.CountryId))
            {
                SeedCountry(country);
            }
        }

        public void TransferShare(string fromId, string toId, double share)
        {
            if (!_rules.IsActive || share <= 0.0)
            {
                return;
            }

            if (!_remaining.TryGetValue(fromId, out Dictionary<string, double>? source))
            {
                return;
            }

            if (!_remaining.TryGetValue(toId, out Dictionary<string, double>? target))
            {
                target = new Dictionary<string, double>();
                _remaining[toId] = target;
                _initial[toId] = new Dictionary<string, double>();
            }

            double clamped = Math.Min(0.9, share);
            foreach (string id in _rules.Entries.Select(entry => entry.RecipeId))
            {
                double moved = source.GetValueOrDefault(id) * clamped;
                source[id] = Math.Max(0.0, source.GetValueOrDefault(id) - moved);
                target[id] = target.GetValueOrDefault(id) + moved;
                double initMoved = _initial[fromId].GetValueOrDefault(id) * clamped;
                _initial[toId][id] = _initial[toId].GetValueOrDefault(id) + initMoved;
            }
        }

        public void AdvanceMonth(IReadOnlyList<Country> countries)
        {
            if (!_rules.IsActive)
            {
                return;
            }

            foreach (Country country in countries)
            {
                AdvanceCountry(country);
            }
        }

        public void CloseYear(IReadOnlyList<Country> countries)
        {
            if (!_rules.IsActive || _rules.DiscoveryRate <= 0.0)
            {
                return;
            }

            foreach (Country country in countries)
            {
                Discover(country.CountryId);
            }
        }

        public double ReadRatio(string countryId)
        {
            if (!_rules.IsActive || !_remaining.TryGetValue(countryId, out Dictionary<string, double>? left))
            {
                return 1.0;
            }

            double sum = 0.0;
            int count = 0;
            foreach (string id in _rules.Entries.Select(entry => entry.RecipeId))
            {
                double start = _initial[countryId].GetValueOrDefault(id);
                if (start > 0.0)
                {
                    sum += Math.Clamp(left.GetValueOrDefault(id) / start, 0.0, 1.0);
                    count++;
                }
            }

            return count > 0 ? sum / count : 1.0;
        }

        private static ReserveMap CopySubset(ReserveMap source, Ids activeIds)
        {
            var copy = new ReserveMap();
            foreach (string id in activeIds)
            {
                if (source.TryGetValue(id, out Dictionary<string, double>? map))
                {
                    copy[id] = new Dictionary<string, double>(map);
                }
            }

            return copy;
        }

        private void SeedCountry(Country country)
        {
            var initial = new Dictionary<string, double>();
            var left = new Dictionary<string, double>();
            foreach (DepletionEntry entry in _rules.Entries)
            {
                double capacity = country.Capacities.GetValueOrDefault(entry.RecipeId);
                double amount = Math.Max(0.0, capacity * entry.InitialPerCapacity);
                initial[entry.RecipeId] = amount;
                left[entry.RecipeId] = amount;
            }

            _initial[country.CountryId] = initial;
            _remaining[country.CountryId] = left;
        }

        private void AdvanceCountry(Country country)
        {
            string id = country.CountryId;
            if (!_remaining.TryGetValue(id, out Dictionary<string, double>? left))
            {
                SeedCountry(country);
                left = _remaining[id];
            }

            country.Modifiers.RemoveSource(FinanceKeys.DepletionSource);
            foreach (DepletionEntry entry in _rules.Entries)
            {
                double start = _initial[id].GetValueOrDefault(entry.RecipeId);
                if (start <= 0.0)
                {
                    continue;
                }

                double drawn = country.LastRuns.TryGetValue(entry.RecipeId, out RecipeRun? run) ? run.Rate : 0.0;
                double next = Math.Max(0.0, left.GetValueOrDefault(entry.RecipeId) - drawn);
                left[entry.RecipeId] = next;
                double ratio = Math.Clamp(next / start, 0.0, 1.0);
                double factor = entry.MinFactor + ((1.0 - entry.MinFactor) * Math.Pow(ratio, entry.Power));
                country.Modifiers.Put(new Modifier(FinanceKeys.DepletionSource, entry.RecipeId, factor, 0.0));
            }
        }

        private void Discover(string countryId)
        {
            if (!_remaining.TryGetValue(countryId, out Dictionary<string, double>? left))
            {
                return;
            }

            foreach (string id in _rules.Entries.Select(entry => entry.RecipeId))
            {
                double start = _initial[countryId].GetValueOrDefault(id);
                double current = left.GetValueOrDefault(id);
                left[id] = Math.Min(start, current + (start * _rules.DiscoveryRate));
            }
        }
    }
}
