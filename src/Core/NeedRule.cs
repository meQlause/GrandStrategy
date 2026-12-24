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
            var coverage = new Scaled();
            Fill(coverage, ledger, needs, (population, 1.0));
            return coverage;
        }

        public static void Fill(
            Scaled coverage,
            StockLedger ledger,
            IReadOnlyList<Need> needs,
            (double People, double Scale) demand
        )
        {
            Scaled target = coverage ?? throw new ArgumentNullException(nameof(coverage));
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            IReadOnlyList<Need> wants = needs ?? throw new ArgumentNullException(nameof(needs));
            target.Clear();
            for (int index = 0; index < wants.Count; index++)
            {
                Need need = wants[index];
                double wanted = Math.Max(0.0, demand.People) * need.PerCapita;
                double taken = stocks.Remove(need.StockId, wanted);
                target[need.StockId] = (wanted > 0.0 ? taken / wanted : 1.0) * demand.Scale;
            }
        }
    }
}
