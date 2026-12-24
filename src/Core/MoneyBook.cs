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

        public double PriceOf(string stockId) => Prices.TryGetValue(stockId, out double price) ? price : 0.0;

        public double Worth(IReadOnlyList<KeyValuePair<string, double>> amounts)
        {
            var list = amounts ?? throw new ArgumentNullException(nameof(amounts));
            double total = 0.0;
            for (int index = 0; index < list.Count; index++)
            {
                total += list[index].Value * PriceOf(list[index].Key);
            }

            return total;
        }
    }
}
