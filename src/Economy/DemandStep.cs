using System;
using System.Linq;
using GS.Core;

namespace GS.Economy
{
    internal static class DemandStep
    {
        public static void Run(Country country, FinanceState state, ProgramRules programs, string populationId)
        {
            if (!programs.IsActive)
            {
                return;
            }

            DemandRules demand = programs.Demand;
            double made = state.Month.ConstantOutput;
            double idle = country.IdleShare(populationId);
            bool isNew = state.Trend <= 0.0;
            state.Trend = isNew ? made : state.Trend + (demand.TrendRate * (made - state.Trend));
            state.IdleTrend = isNew ? idle : state.IdleTrend + (demand.TrendRate * (idle - state.IdleTrend));
            double gap = state.Trend > 0.0 ? 1.0 - (made / state.Trend) : 0.0;
            state.Slack = demand.Slack(idle - state.IdleTrend, gap);
            double push = Math.Max(0.0, country.Modifiers.Shift(ProgramKeys.Demand));
            state.PriceHeat = demand.Heat * push * (1.0 - state.Slack);
            state.PriceHold = Math.Max(0.0, country.Modifiers.Shift(ProgramKeys.Hold));
            Lift(country, programs, 1.0 + (demand.Lift * push * state.Slack));
        }

        private static void Lift(Country country, ProgramRules programs, double lift)
        {
            foreach (string target in programs.Demand.Targets.Where(IsMoved))
            {
                country.Modifiers.Put(ProgramKeys.DemandSource, target, lift, 0.0);
                country.Modifiers.Put(ProgramKeys.DemandSource, programs.WorkerKeys[target], 1.0 / lift, 0.0);
            }

            bool IsMoved(string target) => lift > 1.0 || country.Modifiers.Holds(ProgramKeys.DemandSource, target);
        }
    }
}
