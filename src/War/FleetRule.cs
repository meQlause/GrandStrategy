using System;
using GS.Core;

namespace GS.War
{
    public static class FleetRule
    {
        public static double Readiness(StockLedger ledger, WarRules rules)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            NavalRules naval = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Field.Naval;
            string fleetId = naval.Fleet.StockId;
            if (string.IsNullOrEmpty(fleetId))
            {
                return 0.0;
            }

            double fleet = stocks.Get(fleetId);
            if (fleet <= 0.0)
            {
                return 0.0;
            }

            double fuelNeed = fleet * naval.Fleet.FuelPerFleet;
            double fuelRatio = fuelNeed > 0.0 ? Math.Min(1.0, stocks.Get(rules.Stocks.FuelId) / fuelNeed) : 1.0;
            return fleet * fuelRatio;
        }

        public static double Advantage(double attacker, double defender)
        {
            return attacker > defender ? 1.0 - (defender / attacker) : 0.0;
        }

        public static bool CanInvade(double attacker, double defender, AmphibiousRules rules)
        {
            AmphibiousRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            return attacker > 0.0 && Advantage(attacker, defender) >= checkedRules.MinSuperiority;
        }

        public static void ConsumeAmphibious(StockLedger ledger, WarRules rules, double weeks)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            NavalRules naval = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Field.Naval;
            string fleetId = naval.Fleet.StockId;
            if (string.IsNullOrEmpty(fleetId) || weeks <= 0.0)
            {
                return;
            }

            double fleet = stocks.Get(fleetId);
            if (fleet <= 0.0)
            {
                return;
            }

            double wear = fleet * (1.0 - Math.Pow(1.0 - naval.Amphibious.Costs.FleetWear, weeks));
            double fuel = fleet * naval.Amphibious.Costs.FuelCost * weeks;
            stocks.Remove(fleetId, wear);
            stocks.Remove(rules.Stocks.FuelId, fuel);
        }
    }
}
