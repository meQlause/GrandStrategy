using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Entries = System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<string, double>>;

namespace GS.Economy
{
    internal static class OrderBook
    {
        public static void Fill(StockLedger ledger, FinanceState state, FinanceRules rules)
        {
            PurchaseRules purchases = rules.Spending.Purchases;
            state.Orders.Clear();
            if (!purchases.IsActive)
            {
                return;
            }

            double funded = state.Month.Projects;
            foreach (SpendingCategory category in rules.Spending.Categories)
            {
                funded += category.IsTransfer ? 0.0 : state.Month.Spending[category.CategoryId];
            }

            double price = state.Prices.Consumer.Prices[purchases.StockId];
            double wanted = price > 0.0 ? Math.Max(0.0, funded) * purchases.Share / price : 0.0;
            ledger.Remove(purchases.StockId, wanted);
            state.Orders[purchases.StockId] = wanted;
        }

        public static void Industry(FinanceState state, Country country, IReadOnlyList<Recipe> recipes)
        {
            if (state.Orders.Count == 0)
            {
                return;
            }

            for (int index = 0; index < recipes.Count; index++)
            {
                Recipe recipe = recipes[index];
                bool hasRun = country.LastRuns.TryGetValue(recipe.RecipeId, out RecipeRun? run);
                double rate = hasRun ? Wanted(recipe, run) : 0.0;
                Entries inputs = recipe.Flows.InputList;
                for (int entry = 0; entry < inputs.Count; entry++)
                {
                    KeyValuePair<string, double> input = inputs[entry];
                    state.Orders[input.Key] = state.Orders.GetValueOrDefault(input.Key) + (rate * input.Value);
                }
            }
        }

        public static void Comfort(FinanceState state, FinanceRules rules, Amounts mix, double budget)
        {
            if (!rules.Spending.Purchases.IsActive)
            {
                return;
            }

            double weight = mix.Values.Sum();
            foreach (KeyValuePair<string, double> item in mix)
            {
                double wanted = Math.Max(0.0, budget) * item.Value / weight / state.Prices.Consumer.Prices[item.Key];
                state.Orders[item.Key] = state.Orders.GetValueOrDefault(item.Key) + wanted;
            }
        }

        private static double Wanted(Recipe recipe, RecipeRun run)
        {
            string limit = run.LimitingStockId ?? string.Empty;
            return recipe.Flows.Inputs.ContainsKey(limit) ? run.Requested : run.Rate;
        }
    }
}
