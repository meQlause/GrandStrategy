using System.Collections.Generic;
using GS.Core;
using Coverage = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal static class BasketPricing
    {
        public static double Cost(MoneyBook money, IEnumerable<Need> needs, double population, Coverage? coverage)
        {
            var amounts = new List<KeyValuePair<string, double>>();
            foreach (Need need in needs)
            {
                double covered = coverage == null ? 1.0 : coverage[need.StockId];
                double quantity = need.PerCapita * population * covered;
                amounts.Add(new KeyValuePair<string, double>(need.StockId, quantity));
            }

            return money.Worth(amounts);
        }
    }
}
