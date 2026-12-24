using System;
using System.Collections.Generic;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal static class ComfortMarket
    {
        public static double Buy(StockLedger ledger, MoneyBook money, Amounts mix, double budget)
        {
            double remaining = budget;
            for (int round = 0; round < mix.Count; round++)
            {
                double weight = OpenWeight(ledger, mix);
                double planned = Math.Max(0.0, remaining);
                foreach (KeyValuePair<string, double> item in mix)
                {
                    if (ledger.Get(item.Key) > 0.0)
                    {
                        double price = money.Prices[item.Key];
                        remaining -= ledger.Remove(item.Key, planned * item.Value / weight / price) * price;
                    }
                }
            }

            return Math.Max(0.0, budget - remaining);
        }

        private static double OpenWeight(StockLedger ledger, Amounts mix)
        {
            double weight = 0.0;
            foreach (KeyValuePair<string, double> item in mix)
            {
                weight += ledger.Get(item.Key) > 0.0 ? item.Value : 0.0;
            }

            return weight;
        }
    }
}
