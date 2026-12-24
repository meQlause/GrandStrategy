using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal sealed class TierRunner : Forkable
    {
        private readonly CapacityScaling _scaling;
        private readonly PopulationRules _population;
        private readonly HashSet<string> _scaledIds;
        private readonly HashSet<string> _aiTargets;
        private readonly string _workerStockId;
        private readonly IReadOnlyDictionary<string, string> _workerKeys;
        private readonly Dictionary<TickTier, Recipe[]> _byTier;
        private readonly Dictionary<string, double> _decay;
        private Dictionary<string, double> _baseline;

        public TierRunner(ContentSet content)
        {
            _scaling = content.World.Economy.Scaling;
            _population = content.World.Population;
            _scaledIds = content
                .Recipes.Where(r => r.Flows.Requirements.ContainsKey(_scaling.StockId))
                .Where(r => !_scaling.Natural.Contains(r.RecipeId))
                .Select(r => r.RecipeId)
                .ToHashSet();
            _aiTargets = content.AiRules.IsActive
                ? new HashSet<string>(content.AiRules.Tuning.EconomyTargets)
                : new HashSet<string>();
            _workerKeys = content.World.Economy.Finance.Rules.Programs.WorkerKeys;
            _workerStockId = _workerKeys.Count > 0 ? _population.PopulationStockId : content.AiRules.Stocks.WorkerStock;
            List<Recipe> ordered = content.Recipes.OrderBy(recipe => recipe.Priority).ToList();
            _byTier = ordered.GroupBy(recipe => recipe.Tier).ToDictionary(group => group.Key, group => group.ToArray());
            _decay = content
                .Stocks.Where(stock => stock.DecayRate > 0.0)
                .ToDictionary(s => s.StockId, s => s.DecayRate);
            _baseline = content.Countries.ToDictionary(c => c.CountryId, c => c.Ledger.Get(_scaling.StockId));
        }

        public void Register(Country country)
        {
            _baseline[country.CountryId] = country.Ledger.Get(_scaling.StockId);
        }

        public void Run(TickTier tier, Country country, PopulationStep population, ProvinceEconomy? focus)
        {
            Allocation allocation = population.Pool;
            allocation.Clear();
            if (_population.Age.IsActive)
            {
                allocation.ScalePool(_population.PopulationStockId, country.Age.LaborScale(_population.Age));
            }

            HoldBack(country, allocation);
            if (_byTier.TryGetValue(tier, out Recipe[]? recipes))
            {
                foreach (Recipe recipe in recipes)
                {
                    RunRecipe(recipe, country, allocation, focus);
                }
            }

            allocation.Settle(country.Ledger);
            country.RecordUse(allocation);
            if (tier == TickTier.Monthly)
            {
                population.Apply(country);
            }

            if (tier == TickTier.Yearly)
            {
                StockDecay.Apply(country.Ledger, _decay);
            }
        }

        protected override void Rewire(ForkMap map)
        {
            _baseline = map.Copy(_baseline);
        }

        private void HoldBack(Country country, Allocation allocation)
        {
            if (_workerKeys.Count > 0)
            {
                double idle = country.Modifiers.Shift(ProgramKeys.Unemployment);
                allocation.Withhold(_population.PopulationStockId, idle);
            }
        }

        private void RunRecipe(Recipe recipe, Country country, Allocation allocation, ProvinceEconomy? focus)
        {
            string id = recipe.RecipeId;
            bool hasCapacity = country.Capacities.TryGetValue(id, out double capacity);
            if (focus?.Applies(country, id) == true)
            {
                capacity = focus.Capacity(country, id);
                hasCapacity = true;
            }

            if (hasCapacity)
            {
                double scaled = ScaledCapacity(recipe, country, capacity);
                double rate = country.Modifiers.Resolve(id, scaled);
                RecipeRun run = RunScaled(recipe, country, allocation, rate);
                country.Record(run.WithBaseline(scaled));
            }
        }

        private RecipeRun RunScaled(Recipe recipe, Country country, Allocation allocation, double rate)
        {
            bool isAutomated = _aiTargets.Contains(recipe.RecipeId);
            string? key = _workerKeys.GetValueOrDefault(recipe.RecipeId);
            if (!isAutomated && key == null)
            {
                return RecipeRunner.Run(recipe, country.Ledger, rate, allocation);
            }

            double automated = isAutomated ? country.Modifiers.Resolve(AiKeys.WorkerScale, 1.0) : 1.0;
            double workerScale = key != null ? country.Modifiers.Resolve(key, automated) : automated;
            var scale = new RecipeScale(rate, _workerStockId, workerScale);
            return RecipeRunner.RunScaled(recipe, country.Ledger, allocation, scale);
        }

        private double ScaledCapacity(Recipe recipe, Country country, double capacity)
        {
            if (!_scaledIds.Contains(recipe.RecipeId))
            {
                return capacity;
            }

            double capital = country.Ledger.Get(_scaling.StockId);
            return _scaling.Scale(capacity, capital, _baseline[country.CountryId]);
        }
    }
}
