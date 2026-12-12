using System;
using System.Collections.Generic;
using Coverage = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Scaled = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Core
{
    public static class NeedRule
    {
        public static Coverage Consume(StockLedger ledger, double population, IReadOnlyList<Need> needs)
        {
            return ConsumeScaled(ledger, population, needs, 1.0);
        }

        public static Scaled ConsumeScaled(StockLedger ledger, double people, IReadOnlyList<Need> needs, double scale)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            var coverage = new Scaled();
            foreach (Need need in needs ?? throw new ArgumentNullException(nameof(needs)))
            {
                double wanted = Math.Max(0.0, people) * need.PerCapita;
                double taken = stocks.Remove(need.StockId, wanted);
                coverage[need.StockId] = (wanted > 0.0 ? taken / wanted : 1.0) * scale;
            }

            return coverage;
        }
    }
}
