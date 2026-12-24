using System;
using System.Collections.Generic;
using Limits = System.ValueTuple<double, string?>;

namespace GS.Core
{
    public static class RecipeRunner
    {
        public static RecipeRun Run(Recipe recipe, StockLedger ledger, double capacity, Allocation allocation)
        {
            return RunScaled(recipe, ledger, allocation, new RecipeScale(capacity, null, 1.0));
        }

        public static RecipeRun RunScaled(Recipe recipe, StockLedger ledger, Allocation allocation, RecipeScale scale)
        {
            RecipeFlows flows = (recipe ?? throw new ArgumentNullException(nameof(recipe))).Flows;
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            Allocation pools = allocation ?? throw new ArgumentNullException(nameof(allocation));
            double capacity = Math.Max(0.0, scale.Capacity);
            (double rate, string? limiting) = LimitInputs(flows, stocks, capacity);
            (double needRate, string? needLimit) = LimitNeeds(flows, stocks, pools, scale);
            if (needRate < rate)
            {
                rate = needRate;
                limiting = needLimit;
            }

            Apply(flows, stocks, pools, new RecipeScale(rate, scale.StockId, scale.Factor));
            return new RecipeRun(recipe.RecipeId, rate, limiting, capacity);
        }

        private static Limits LimitInputs(RecipeFlows flows, StockLedger stocks, double rate)
        {
            string? limiting = null;
            for (int index = 0; index < flows.InputList.Count; index++)
            {
                KeyValuePair<string, double> input = flows.InputList[index];
                double limit = stocks.Get(input.Key) / input.Value;
                if (limit < rate)
                {
                    rate = limit;
                    limiting = input.Key;
                }
            }

            return (rate, limiting);
        }

        private static Limits LimitNeeds(RecipeFlows flows, StockLedger stocks, Allocation pools, RecipeScale scale)
        {
            double rate = Math.Max(0.0, scale.Capacity);
            string? limiting = null;
            for (int index = 0; index < flows.RequirementList.Count; index++)
            {
                KeyValuePair<string, double> need = flows.RequirementList[index];
                double unit = need.Key == scale.StockId ? need.Value * scale.Factor : need.Value;
                double limit = unit > 0.0 ? pools.Available(stocks, need.Key) / unit : rate;
                if (limit < rate)
                {
                    rate = limit;
                    limiting = need.Key;
                }
            }

            return (rate, limiting);
        }

        private static void Apply(RecipeFlows flows, StockLedger ledger, Allocation allocation, RecipeScale scale)
        {
            double rate = scale.Capacity;
            for (int index = 0; index < flows.InputList.Count; index++)
            {
                KeyValuePair<string, double> input = flows.InputList[index];
                ledger.Remove(input.Key, rate * input.Value);
            }

            for (int index = 0; index < flows.OutputList.Count; index++)
            {
                KeyValuePair<string, double> output = flows.OutputList[index];
                allocation.Defer(output.Key, rate * output.Value);
            }

            for (int index = 0; index < flows.RequirementList.Count; index++)
            {
                KeyValuePair<string, double> need = flows.RequirementList[index];
                double unit = need.Key == scale.StockId ? need.Value * scale.Factor : need.Value;
                allocation.Claim(need.Key, rate * unit);
            }
        }
    }
}
