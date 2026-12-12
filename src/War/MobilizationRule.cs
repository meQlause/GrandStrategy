using System;
using GS.Core;

namespace GS.War
{
    public static class MobilizationRule
    {
        public static double Adjust(StockLedger ledger, RecruitPool pool, WarRules rules, int step)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            RecruitPool source = pool ?? throw new ArgumentNullException(nameof(pool));
            WarRules war = rules ?? throw new ArgumentNullException(nameof(rules));
            string troopsId = war.Stocks.TroopsId;
            double troops = stocks.Get(troopsId);
            double people = stocks.Get(source.PopulationId) * source.HealthyShare;
            double target = (people + troops) * war.Tables.MobilizationAt(step).TroopShare;
            double move = (target - troops) * war.Tables.RecruitRate;
            if (move >= 0.0)
            {
                double taken = stocks.Remove(source.PopulationId, move);
                stocks.Add(troopsId, taken);
                return taken;
            }

            double released = stocks.Remove(troopsId, -move);
            stocks.Add(source.PopulationId, released);
            return -released;
        }
    }
}
