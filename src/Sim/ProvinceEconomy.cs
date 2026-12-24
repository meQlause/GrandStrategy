using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using FocusMap = System.Collections.Generic.Dictionary<string, GS.Data.ProvinceFocusPackage>;
using Technology = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal sealed class ProvinceEconomy
    {
        private readonly ProvinceFocusRules _rules;
        private readonly WarStep _war;
        private readonly IReadOnlyDictionary<string, Country> _homes;
        private readonly ProvinceLife _life;
        private readonly FocusMap _choices = new FocusMap();
        private readonly Dictionary<string, string> _overrides = new Dictionary<string, string>();
        private readonly List<ProvinceSample> _sampleBuffer = new List<ProvinceSample>();

        public ProvinceEconomy(ProvinceFocusRules rules, WarStep war, IReadOnlyDictionary<string, Country> homes)
        {
            _rules = rules;
            _war = war;
            _homes = homes;
            _life = new ProvinceLife(rules.Life, homes);
            foreach (Country country in homes.Values)
            {
                Review(country, null);
            }
        }

        private ProvinceEconomy(ProvinceEconomy source, WarStep war, IReadOnlyList<string> activeIds)
        {
            _rules = source._rules;
            _war = war;
            _homes = source._homes;
            HashSet<string> provinces = war.Map.ProvincesOf(activeIds);
            _life = source._life.Fork(provinces);
            foreach (string id in provinces)
            {
                if (source._choices.TryGetValue(id, out ProvinceFocusPackage? focus))
                {
                    _choices[id] = focus;
                }

                if (source._overrides.TryGetValue(id, out string? owner))
                {
                    _overrides[id] = owner;
                }
            }
        }

        public ProvinceLife Life => _life;

        public ProvinceFocusRules Rules => _rules;

        public ProvinceEconomy Fork(WarStep war, IReadOnlyList<string> activeIds) =>
            new ProvinceEconomy(this, war, activeIds);

        public string? Read(string provinceId) => _choices.GetValueOrDefault(provinceId)?.FocusId;

        public bool Override(string countryId, string provinceId, string focusId)
        {
            TerritoryMap map = _war.Map;
            if (!_choices.ContainsKey(provinceId) || map.Owner(provinceId) != countryId || map.IsOccupied(provinceId))
            {
                return false;
            }

            ProvinceFocusPackage? focus = _rules.Packages.FirstOrDefault(item => item.FocusId == focusId);
            if (focus == null)
            {
                return false;
            }

            Shift(countryId, provinceId, focus);
            _overrides[provinceId] = countryId;
            return true;
        }

        public bool IsReviewYear(int year) => (year - TickScheduler.StartYear) % _rules.ReviewYears == 0;

        public void ReviewYear(int year, Func<IReadOnlyList<Country>> live, ResearchStep? research)
        {
            if (IsReviewYear(year))
            {
                foreach (Country country in live())
                {
                    Review(country, research?.Tiers(country.CountryId));
                }
            }
        }

        public void AdvanceMonth(IReadOnlyList<Country> live)
        {
            for (int index = 0; index < live.Count; index++)
            {
                _sampleBuffer.Clear();
                FillSamples(live[index], false);
                _life.Monthly(_sampleBuffer, live[index], _war.Book.IsAtWar(live[index].CountryId));
            }
        }

        public void AdvanceLife(IReadOnlyList<Country> live)
        {
            _sampleBuffer.Clear();
            for (int index = 0; index < live.Count; index++)
            {
                FillSamples(live[index], true);
            }

            _life.Yearly(_sampleBuffer, live.ToDictionary(item => item.CountryId));
        }

        public void Review(Country country, Technology? technology)
        {
            ProvinceFocusPackage[] choices = _rules
                .Packages.Where(item => FocusChoice.Eligible(item, country, technology))
                .ToArray();
            TerritoryMap map = _war.Map;
            var open = map.HeldBy(country.CountryId).Where(id => _overrides.GetValueOrDefault(id) != map.Owner(id));
            foreach (string id in open.Where(id => !map.IsOccupied(id)))
            {
                Province province = map.Province(id);
                var ranked = choices.OrderByDescending(item => FocusChoice.Score(item.Affinity, province));
                Shift(country.CountryId, id, ranked.First());
                _overrides.Remove(id);
            }
        }

        public bool Applies(Country country, string recipeId) =>
            _rules.RecipeIds.Contains(recipeId) && (country.Provinces.Count != 0 || _war.Map.Holds(country.CountryId));

        public double Capacity(Country country, string recipeId)
        {
            double total = 0.0;
            foreach (string id in _war.Map.HeldBy(country.CountryId))
            {
                total += Contribution(id, recipeId);
            }

            return total;
        }

        public double Contribution(string provinceId, string recipeId)
        {
            bool hasFocus = _choices.TryGetValue(provinceId, out ProvinceFocusPackage? focus);
            if (!hasFocus || !_rules.Recipes.TryGetValue(recipeId, out double people))
            {
                return 0.0;
            }

            TerritoryMap map = _war.Map;
            double baseline = _homes[map.Home(provinceId)].Capacities.GetValueOrDefault(recipeId);
            Province province = map.Province(provinceId);
            double local = (_life.Share(provinceId) * people) + (province.ResourceShare * (1.0 - people));
            double health = _war.Damage.ProductionFactor(provinceId, recipeId, focus.Vulnerability);
            OccupationRules terms = _war.Rules.Terms.Occupation;
            double possession = ProvinceProfileEffects.PossessionShare(map, terms, _life.Integration, provinceId);
            ProvinceProfileValues? profile = _life.Integration.ProfileOf(provinceId);
            double profileFactor =
                profile == null
                    ? 1.0
                    : ProvinceProfileEffects.EconomyFactor(profile, recipeId, focus.FocusId, _rules.Life.Profile);
            double value = baseline * local * focus.Production.GetValueOrDefault(recipeId, 1.0) * health;
            return value * possession * profileFactor * _life.Integration.PolicyOf(provinceId).OutputFactor;
        }

        private void Shift(string countryId, string provinceId, ProvinceFocusPackage next)
        {
            string? previous = Read(provinceId);
            _choices[provinceId] = next;
            if (previous != null && previous != next.FocusId)
            {
                _life.Note(countryId, provinceId + ": " + previous + " → " + next.FocusId);
            }
        }

        private void FillSamples(Country country, bool includeOutput)
        {
            foreach (string id in _war.Map.HeldBy(country.CountryId))
            {
                var sample = new ProvinceSample
                {
                    ProvinceId = id,
                    CountryId = country.CountryId,
                    FocusId = Read(id) ?? string.Empty,
                    Health = _war.Damage.Health(id),
                    Output = includeOutput ? _rules.RecipeIds.Sum(recipe => Contribution(id, recipe)) : 0.0,
                    IsOccupied = _war.Map.IsOccupied(id),
                    IsAnnexed = _life.Integration.IsForeignAnnexed(id, _war.Map, country.CountryId),
                    Income = _life.Integration.ProfileOf(id)?.Income ?? 0.5,
                    CulturalMismatch = _life.Mismatch(id, country.Identity),
                };
                _sampleBuffer.Add(sample);
            }
        }
    }
}
