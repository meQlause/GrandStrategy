using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class MissileStrike
    {
        public static void Run(WarField field, Front front, double weeks)
        {
            if (!field.Rules.Combat.Field.Missiles.IsActive || weeks <= 0.0)
            {
                return;
            }

            Strike(field, front.SideA, front.SideB, weeks);
            Strike(field, front.SideB, front.SideA, weeks);
        }

        private static void Strike(WarField field, string attackerId, string defenderId, double weeks)
        {
            if (!field.Map.Holds(attackerId) || !field.Map.Holds(defenderId))
            {
                return;
            }

            MissileRules missiles = field.Rules.Combat.Field.Missiles;
            double fired = Fire(field.Countries[attackerId].Ledger, field.Rules, missiles, weeks);
            if (fired <= 0.0)
            {
                return;
            }

            double speed = field.AxisOf(attackerId, missiles.BranchId, ResearchKeys.SpeedAxis);
            Country defender = field.Countries[defenderId];
            var salvo = new StrikeSalvo(fired, speed, weeks);
            double surviving = StrikeMath.Defend(field, defender, missiles.Defense, salvo);
            double reach = field.AxisOf(attackerId, missiles.BranchId, ResearchKeys.ReachAxis);
            string? target = MissileTargets.Select(field, attackerId, defenderId, reach);
            double power = field.AxisOf(attackerId, missiles.BranchId, ResearchKeys.PowerAxis);
            double boost = TechScale.Read(field.Countries[attackerId], TechTargets.Missile);
            StrikeMath.Inflict(field.Damage, missiles.Damage, target, surviving * (1.0 + power) * boost);
        }

        private static double Fire(StockLedger attacker, WarRules rules, MissileRules missiles, double weeks)
        {
            double stock = attacker.Get(missiles.StockId);
            double ready = stock * Supply.Ratio(attacker, rules, stock * weeks);
            if (ready <= 0.0)
            {
                return 0.0;
            }

            double fired = ready * StrikeMath.PeriodFraction(missiles.FireRate, weeks);
            attacker.Remove(missiles.StockId, fired);
            return fired;
        }
    }
}
