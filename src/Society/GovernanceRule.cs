using System;
using GS.Core;
using CorruptRules = GS.Core.CorruptionRules;

namespace GS.Society
{
    internal static class GovernanceRule
    {
        public static void StepDirection(SocietyState state, DirectionDriftRules rules, SocietyContext context)
        {
            if (!rules.IsActive)
            {
                return;
            }

            double target = 1.0 - Math.Clamp(context.CivilLiberty, 0.0, 1.0);
            double liberty = (target - state.Direction) * rules.LibertyRate;
            double auto = Math.Clamp(context.Automation, 0.0, 1.0);
            double military = Math.Clamp(context.MilitaryPowerShare, 0.0, 1.0);
            double automation = rules.AutomationRate * auto * military;
            double instability = rules.InstabilityRate * Math.Max(0.0, rules.StabilityThreshold - state.Stability);
            state.Direction = Math.Clamp(state.Direction + liberty + automation + instability, 0.0, 1.0);
        }

        public static void StepCorruption(Country country, SocietyState state, CorruptRules rules, SocietyContext input)
        {
            if (!rules.IsActive)
            {
                return;
            }

            double authoritarian = Math.Clamp(state.Direction, 0.0, 1.0);
            double bureaucracy = Math.Clamp(input.Bureaucracy, 0.0, 1.0);
            double stability = Math.Clamp(state.Stability, 0.0, 1.0);
            double riseFactor =
                (authoritarian * (1.0 + (rules.BureaucracyWeight * bureaucracy)))
                + (rules.InstabilityWeight * (1.0 - stability));
            double rise = rules.RiseRate * riseFactor;
            double recoveryFactor = stability / (1.0 + authoritarian);
            double decay = (rules.DecayRate * recoveryFactor) + (input.IsReformist ? rules.ReformistDecay : 0.0);
            double corruption = state.Corruption;
            state.Corruption = Math.Clamp(corruption + (rise * (1.0 - corruption)) - (decay * corruption), 0.0, 1.0);
            ApplyLeakage(country, state.Corruption, rules.MaxLeakage);
        }

        private static void ApplyLeakage(Country country, double corruption, double maxLeakage)
        {
            double leakage = Math.Clamp(corruption * maxLeakage, 0.0, maxLeakage);
            if (leakage > 0.0)
            {
                country.Modifiers.Put(new Modifier(SocietyKeys.CorruptionSource, FinanceKeys.Leakage, 1.0, leakage));
            }
            else
            {
                country.Modifiers.RemoveSource(SocietyKeys.CorruptionSource);
            }
        }
    }
}
