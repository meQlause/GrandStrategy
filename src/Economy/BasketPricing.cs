using System.Collections.Generic;
using GS.Core;
using Coverage = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal static class BasketPricing
    {
        public static double Cost(MoneyBook money, IReadOnlyList<Need> needs, double population, Coverage? coverage)
        {
            double total = 0.0;
            for (int index = 0; index < needs.Count; index++)
            {
                Need need = needs[index];
                double covered = coverage == null ? 1.0 : coverage[need.StockId];
                double quantity = need.PerCapita * population * covered;
                total += quantity * money.PriceOf(need.StockId);
            }

            return total;
        }
    }
}
