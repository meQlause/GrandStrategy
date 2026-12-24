using System;
using System.Collections.Generic;
using GS.Core;
using GS.War;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal static class StrikeMath
    {
        public static double Defend(WarField field, Country target, MissileDefense defense, StrikeSalvo salvo)
        {
            if (!defense.IsActive)
            {
                return salvo.Count;
            }

            StockLedger defender = target.Ledger;
            double stock = defender.Get(defense.StockId);
            double ready = stock * Supply.Ratio(defender, field.Rules, stock * salvo.Weeks);
            if (ready <= 0.0)
            {
                return salvo.Count;
            }

            double speedFactor = 1.0 + (salvo.Speed * defense.SpeedScale);
            double skill = TechScale.Read(target, TechTargets.Intercept);
            double effectiveDefense = ready * defense.Intercept * skill / speedFactor;
            if (effectiveDefense <= 0.0)
            {
                return salvo.Count;
            }

            double screen = effectiveDefense / (effectiveDefense + salvo.Count);
            defender.Remove(defense.StockId, ready * PeriodFraction(defense.Cost, salvo.Weeks));
            return salvo.Count * (1.0 - screen);
        }

        public static void Inflict(ProvinceDamage damage, Amounts impacts, string? target, double pressure)
        {
            if (target == null || pressure <= 0.0)
            {
                return;
            }

            foreach (KeyValuePair<string, double> impact in impacts)
            {
                damage.Inflict(target, impact.Key, PeriodFraction(impact.Value, pressure));
            }
        }

        public static double PeriodFraction(double fraction, double periods)
        {
            return 1.0 - Math.Pow(1.0 - fraction, periods);
        }
    }
}
