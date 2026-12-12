using System;
using GS.Core;

namespace GS.Economy
{
    internal static class LenderStep
    {
        public static void Update(Country country, FinanceState state, LenderRules lender, double stability)
        {
            TrustFormula formula = lender.Trust;
            double annual = TickScheduler.MonthsPerYear * state.Month.Output;
            double ratio = annual > 0.0 ? state.Debt / annual : 0.0;
            state.DebtTerm = formula.DebtTerm(ratio);
            state.StabilityTerm = formula.StabilityTerm(stability);
            double inflationTerm = TrustFormula.InflationTerm(state.Prices.Inflation, state.Prices.TrustWeight);
            double rawTarget = formula.Target(ratio, stability, inflationTerm);
            double contagionPenalty = ContagionPenalty(state.Contagion, lender.Contagion);
            double target = Math.Max(0.0, rawTarget - state.TrustPenalty - contagionPenalty);
            state.Trust = formula.Smooth(state.Trust, target);
            bool isClean = state.Debt <= 0.0 || (annual > 0.0 && ratio < lender.CleanDebtRatio);
            double decay = isClean ? lender.CleanDecay : lender.PenaltyDecay;
            state.TrustPenalty *= 1.0 - decay;
            state.LoanStabilityPenalty *= 1.0 - lender.PenaltyDecay;
            state.Rate = lender.Interest.Rate(state.Trust);
            state.IsInCrisis = lender.Crisis.Next(state.Trust, state.IsInCrisis);
            ApplyCrisisPenalty(country, state, lender);
            ApplyContagionShock(country, state.Contagion, lender.Contagion);
            ApplyLoanPenalty(country, state);
        }

        private static double ContagionPenalty(double exposure, ContagionRules contagion)
        {
            return contagion.IsActive && exposure > 0.0
                ? Math.Min(contagion.MaxPenalty, exposure * contagion.TradeWeight)
                : 0.0;
        }

        private static void ApplyContagionShock(Country country, double exposure, ContagionRules contagion)
        {
            country.Modifiers.RemoveSource(FinanceKeys.ContagionSource);
            if (!contagion.IsActive || exposure <= 0.0 || string.IsNullOrEmpty(contagion.DemandTarget))
            {
                return;
            }

            double factor = Math.Max(0.1, 1.0 - (exposure * contagion.DemandShock));
            country.Modifiers.Put(new Modifier(FinanceKeys.ContagionSource, contagion.DemandTarget, factor, 0.0));
        }

        private static void ApplyLoanPenalty(Country country, FinanceState state)
        {
            country.Modifiers.RemoveSource(FinanceKeys.ConditionalLoanSource);
            if (state.LoanStabilityPenalty <= 0.001)
            {
                state.LoanStabilityPenalty = 0.0;
                return;
            }

            double factor = Math.Max(0.5, 1.0 - state.LoanStabilityPenalty);
            country.Modifiers.Put(new Modifier(FinanceKeys.ConditionalLoanSource, SocietyKeys.Stability, factor, 0.0));
        }

        private static void ApplyCrisisPenalty(Country country, FinanceState state, LenderRules lender)
        {
            country.Modifiers.RemoveSource(FinanceKeys.DebtCrisisSource);
            if (state.IsInCrisis && lender.CrisisStabilityPenalty > 0.0)
            {
                double factor = Math.Max(0.0, 1.0 - lender.CrisisStabilityPenalty);
                country.Modifiers.Put(new Modifier(FinanceKeys.DebtCrisisSource, SocietyKeys.Stability, factor, 0.0));
            }
        }
    }
}
