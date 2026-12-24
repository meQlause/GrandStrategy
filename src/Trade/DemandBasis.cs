using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    internal sealed class DemandBasis : Forkable
    {
        private readonly Dictionary<string, double> _perCapita = new Dictionary<string, double>();
        private readonly string _populationId;
        private Dictionary<(string, string), double> _industry = new Dictionary<(string, string), double>();

        public DemandBasis(PopulationRules population, IReadOnlyList<Recipe> recipes, IReadOnlyList<Country> countries)
        {
            _populationId = population.PopulationStockId;
            foreach (Need need in population.Needs)
            {
                _perCapita[need.StockId] = need.PerCapita;
            }

            foreach (Country country in countries)
            {
                Register(country, recipes);
            }
        }

        public void Register(Country country, IReadOnlyList<Recipe> recipes)
        {
            foreach (KeyValuePair<string, double> use in Industry(country, recipes))
            {
                _industry[(country.CountryId, use.Key)] = use.Value;
            }
        }

        public double Monthly(Participant who, string stockId)
        {
            double people = who.Ledger.Get(_populationId);
            double household = _perCapita.TryGetValue(stockId, out double rate) ? rate * people : 0.0;
            if (who.Orders.Count > 0)
            {
                return household + (who.Orders.TryGetValue(stockId, out double wanted) ? wanted : 0.0);
            }

            return household + (_industry.TryGetValue((who.CountryId, stockId), out double use) ? use : 0.0);
        }

        public double Weight(string stockId)
        {
            return _perCapita.TryGetValue(stockId, out double rate) ? rate : 0.0;
        }

        protected override void Rewire(ForkMap map)
        {
            _industry = map.Copy(_industry);
        }

        private static double PerMonth(TickTier tier)
        {
            switch (tier)
            {
                case TickTier.Monthly:
                    return 1.0;
                case TickTier.Yearly:
                    return 1.0 / TickScheduler.MonthsPerYear;
                default:
                    return (double)TickScheduler.WeeksPerYear / TickScheduler.MonthsPerYear;
            }
        }

        private static Dictionary<string, double> Industry(Country country, IReadOnlyList<Recipe> recipes)
        {
            var use = new Dictionary<string, double>();
            foreach (Recipe recipe in recipes)
            {
                if (!country.Capacities.TryGetValue(recipe.RecipeId, out double capacity))
                {
                    continue;
                }

                foreach (KeyValuePair<string, double> input in recipe.Flows.Inputs)
                {
                    double monthly = capacity * input.Value * PerMonth(recipe.Tier);
                    use[input.Key] = (use.TryGetValue(input.Key, out double total) ? total : 0.0) + monthly;
                }
            }

            return use;
        }
    }
}
