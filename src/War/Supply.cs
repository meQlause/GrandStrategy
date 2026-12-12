using System;
using GS.Core;

namespace GS.War
{
    public static class Supply
    {
        public static double Ratio(StockLedger ledger, WarRules rules, double troopWeeks)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            SupplyRules supply = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Supply;
            double ammo = Cover(stocks.Get(rules.Stocks.AmmoId), troopWeeks * supply.AmmoPerStrength);
            double fuel = Cover(stocks.Get(rules.Stocks.FuelId), troopWeeks * supply.FuelPerStrength);
            return Math.Min(ammo, fuel);
        }

        public static double Factor(double ratio, WarRules rules)
        {
            double floor = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Supply.Floor;
            return floor + ((1.0 - floor) * Math.Min(1.0, Math.Max(0.0, ratio)));
        }

        public static void Consume(StockLedger ledger, WarRules rules, double troopWeeks)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            SupplyRules supply = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Supply;
            stocks.Remove(rules.Stocks.AmmoId, troopWeeks * supply.AmmoPerStrength);
            stocks.Remove(rules.Stocks.FuelId, troopWeeks * supply.FuelPerStrength);
        }

        private static double Cover(double stock, double need)
        {
            return need > 0.0 ? Math.Min(1.0, stock / need) : 1.0;
        }
    }
}
