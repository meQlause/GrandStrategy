using System;
using GS.Core;

namespace GS.War
{
    public static class ExhaustionRule
    {
        public static double Accrue(StockLedger ledger, ExhaustionRules rules, string populationId, WarStrain strain)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            ExhaustionRates rates = (rules ?? throw new ArgumentNullException(nameof(rules))).Rates;
            WarStrain load = strain ?? throw new ArgumentNullException(nameof(strain));
            double people = stocks.Get(populationId);
            double upkeep = people * load.Weeks * (rates.PerWeek + (rates.PerOccupied * load.OccupiedShare));
            double added = Math.Max(0.0, (load.Losses * rates.PerLoss) + upkeep);
            stocks.Add(rules.StockId, added);
            return added;
        }
    }
}
