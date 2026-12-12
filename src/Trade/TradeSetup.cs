using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    public sealed class TradeSetup
    {
        public TradeSetup(TradeRules rules, PopulationRules population, IReadOnlyList<Recipe> recipes, MoneyBook money)
        {
            Rules = rules;
            Population = population;
            Recipes = recipes;
            Money = money;
        }

        public TradeRules Rules { get; }

        public PopulationRules Population { get; }

        public IReadOnlyList<Recipe> Recipes { get; }

        public MoneyBook Money { get; }

        public IdentityRules Identity { get; private set; } = IdentityRules.None;

        public TradeSetup WithIdentity(IdentityRules identity)
        {
            return new TradeSetup(Rules, Population, Recipes, Money) { Identity = identity };
        }
    }
}
