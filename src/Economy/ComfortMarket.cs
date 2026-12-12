using System;
using System.Collections.Generic;
using System.Linq;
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
                List<KeyValuePair<string, double>> open = mix.Where(item => ledger.Get(item.Key) > 0.0).ToList();
                double weight = open.Sum(item => item.Value);
                double planned = Math.Max(0.0, remaining);
                foreach (KeyValuePair<string, double> item in open)
                {
                    double price = money.Prices[item.Key];
                    remaining -= ledger.Remove(item.Key, planned * item.Value / weight / price) * price;
                }
            }

            return Math.Max(0.0, budget - remaining);
        }
    }
}
