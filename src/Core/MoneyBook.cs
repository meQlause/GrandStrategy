using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class MoneyBook
    {
        public MoneyBook(string fundsId, IReadOnlyDictionary<string, double> prices, InflationRules? inflation = null)
        {
            FundsStockId = fundsId;
            Prices = prices;
            Inflation = inflation ?? InflationRules.Neutral;
        }

        public string FundsStockId { get; }

        public IReadOnlyDictionary<string, double> Prices { get; }

        public InflationRules Inflation { get; }

        public MoneyBook Repriced(IReadOnlyDictionary<string, double> prices)
        {
            return new MoneyBook(FundsStockId, prices, Inflation);
        }

        public double Worth(IEnumerable<KeyValuePair<string, double>> amounts)
        {
            double total = 0.0;
            foreach (KeyValuePair<string, double> amount in amounts ?? throw new ArgumentNullException(nameof(amounts)))
            {
                total += amount.Value * (Prices.TryGetValue(amount.Key, out double price) ? price : 0.0);
            }

            return total;
        }
    }
}
