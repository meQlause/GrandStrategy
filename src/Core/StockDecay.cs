using System;
using System.Collections.Generic;

namespace GS.Core
{
    public static class StockDecay
    {
        public static void Apply(StockLedger ledger, IReadOnlyDictionary<string, double> rates)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            foreach (KeyValuePair<string, double> rate in rates ?? throw new ArgumentNullException(nameof(rates)))
            {
                stocks.Remove(rate.Key, stocks.Get(rate.Key) * rate.Value);
            }
        }
    }
}
