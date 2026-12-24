using System;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Recipes = System.Collections.Generic.IReadOnlyList<GS.Core.Recipe>;
using Rules = GS.Core.FinanceRules;

namespace GS.Economy
{
    internal static class ProductionValue
    {
        public static double Added(Recipe recipe, double rate, MoneyBook money)
        {
            RecipeFlows flows = recipe.Flows;
            return Math.Max(0.0, rate * (money.Worth(flows.OutputList) - money.Worth(flows.InputList)));
        }

        public static (double Output, double Due) Sum(Country country, Recipes recipes, FinanceState state, Rules rules)
        {
            Amounts rates = state.Policy.Taxes.Corporate;
            ClimateRules climate = rules.Climate;
            double carbonRate = CarbonRate(state, climate);
            double output = 0.0;
            double due = 0.0;
            for (int index = 0; index < recipes.Count; index++)
            {
                Recipe recipe = recipes[index];
                string id = recipe.RecipeId;
                if (!country.LastRuns.TryGetValue(id, out RecipeRun? run))
                {
                    continue;
                }

                double added = Booked(recipe, run, state, rules);
                output += added;
                if (rates.TryGetValue(id, out double rate))
                {
                    due += added * rate;
                }

                if (carbonRate > 0.0 && climate.Emissions.ContainsKey(id))
                {
                    due += added * carbonRate;
                }
            }

            return (output, due);
        }

        public static double Constant(Country country, Recipes recipes, FinanceState state, Rules rules)
        {
            double total = 0.0;
            for (int index = 0; index < recipes.Count; index++)
            {
                Recipe recipe = recipes[index];
                if (country.LastRuns.TryGetValue(recipe.RecipeId, out RecipeRun? run))
                {
                    double quality = QualityFactor(recipe.RecipeId, state.CivilQuality, rules.CivilQuality);
                    total += Added(recipe, run.Rate, rules.Money) * quality;
                }
            }

            return total;
        }

        private static double Booked(Recipe recipe, RecipeRun run, FinanceState state, Rules rules)
        {
            MoneyBook money = state.Prices.Producer;
            double quality = QualityFactor(recipe.RecipeId, state.CivilQuality, rules.CivilQuality);
            if (!state.IsForecast)
            {
                OutputBreakdown.Record(state.Month, run, Added(recipe, 1.0, money), quality);
            }

            return Added(recipe, run.Rate, money) * quality;
        }

        private static double QualityFactor(string recipeId, double quality, CivilQualityRules rules)
        {
            if (!rules.IsActive || recipeId != rules.TargetRecipe)
            {
                return 1.0;
            }

            return Math.Max(0.5, 1.0 + ((quality - 0.5) * rules.ValueBonus));
        }

        private static double CarbonRate(FinanceState state, ClimateRules climate)
        {
            if (!climate.IsActive || !climate.CarbonTax.IsActive)
            {
                return 0.0;
            }

            int step = state.Policy.Steps.TryGetValue(ClimateKeys.CarbonTax, out int found) ? found : 0;
            return climate.CarbonTax.RevenueRate(step);
        }
    }
}
