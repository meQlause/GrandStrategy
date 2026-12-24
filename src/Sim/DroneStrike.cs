using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class DroneStrike
    {
        public static void Run(WarField field, Front front, double weeks)
        {
            if (field.Rules.Combat.Field.Drones.IsActive && weeks > 0.0)
            {
                Strike(field, (front.SideA, front.SideB), weeks);
                Strike(field, (front.SideB, front.SideA), weeks);
            }
        }

        private static void Strike(WarField field, (string Attacker, string Defender) sides, double weeks)
        {
            if (!field.Map.Holds(sides.Attacker) || !field.Map.Holds(sides.Defender))
            {
                return;
            }

            DroneRules rules = field.Rules.Combat.Field.Drones;
            Country attacker = field.Countries[sides.Attacker];
            Country defender = field.Countries[sides.Defender];
            double stock = attacker.Ledger.Get(rules.StockId);
            double ready = stock * Supply.Ratio(attacker.Ledger, field.Rules, stock * weeks);
            double launched = ready * StrikeMath.PeriodFraction(rules.Rates.Launch, weeks);
            if (launched <= 0.0)
            {
                return;
            }

            double slippery = launched * TechScale.Read(attacker, TechTargets.DroneSurvival);
            double passed = slippery / (slippery + (Screen(field, defender, rules.Screen) * weeks));
            double lost = launched * (1.0 - passed + (passed * rules.Rates.Wear));
            attacker.Ledger.Remove(rules.StockId, lost);
            defender.Ledger.Remove(
                rules.Screen.StockId,
                defender.Ledger.Get(rules.Screen.StockId) * StrikeMath.PeriodFraction(rules.Screen.Cost, weeks)
            );
            double hits = launched * passed * TechScale.Read(attacker, TechTargets.DroneStrike);
            Hurt(field, defender, hits, weeks);
            string? target = MissileTargets.Select(field, sides.Attacker, sides.Defender, 0.0);
            StrikeMath.Inflict(field.Damage, rules.Damage, target, hits);
        }

        private static double Screen(WarField field, Country defender, DroneScreen screen)
        {
            double troops = defender.Ledger.Get(field.Rules.Stocks.TroopsId) * screen.PerTroop;
            double skill = TechScale.Read(defender, TechTargets.Intercept);
            double air = defender.Ledger.Get(screen.StockId) * screen.Intercept * skill;
            return (troops + air) * TechScale.Read(defender, TechTargets.DroneScreen);
        }

        private static void Hurt(WarField field, Country defender, double hits, double weeks)
        {
            DroneRates rates = field.Rules.Combat.Field.Drones.Rates;
            WarStocks stocks = field.Rules.Stocks;
            double troops = defender.Ledger.Get(stocks.TroopsId);
            if (troops <= 0.0)
            {
                return;
            }

            double weekly = hits / weeks;
            double weight = weekly / (weekly + (troops * rates.HalfPerTroop));
            double fallen = troops * StrikeMath.PeriodFraction(rates.Kill * weight, weeks);
            double kept = TechScale.Read(defender, TechTargets.Losses);
            defender.Ledger.Remove(stocks.TroopsId, fallen * kept);
            double gear = defender.Ledger.Get(stocks.EquipmentId);
            defender.Ledger.Remove(stocks.EquipmentId, gear * StrikeMath.PeriodFraction(rates.Wreck * weight, weeks));
        }
    }
}
