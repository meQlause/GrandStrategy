using System;
using System.Collections.Generic;

namespace GS.Economy
{
    public sealed class FinanceReading
    {
        internal FinanceReading(FinanceState state)
        {
            FlowBooks year = state.Year;
            Revenue = year.Revenue;
            Output = year.Output;
            Interest = year.Interest;
            Bureaucracy = year.Bureaucracy;
            AgingBurden = year.AgingBurden;
            Deficit = year.Deficit;
            Unpaid = year.Unpaid;
            WrittenOff = year.WrittenOff;
            Fund = state.Fund;
            PriceLevel = state.Prices.Level;
            Inflation = state.Prices.Inflation;
            CostOfLiving = year.Disposable > 0.0 ? Math.Min(1.0, year.PrimaryCost / year.Disposable) : 1.0;
            LivingStandard = year.Basket > 0.0 ? year.Consumed / year.Basket : 0.0;
            Spending = new Dictionary<string, double>(year.Spending);
            Debt = state.Debt;
            NetDebt = state.Debt - state.Reserve;
            DebtToOutput = year.Output > 0.0 ? state.Debt / year.Output : 0.0;
            NetDebtToOutput = year.Output > 0.0 ? (state.Debt - state.Reserve) / year.Output : 0.0;
            Trust = state.Trust;
            InterestRate = state.Rate;
            IsInCrisis = state.IsInCrisis;
            DebtTerm = state.DebtTerm;
            StabilityTerm = state.StabilityTerm;
            Contagion = state.Contagion;
            CivilQuality = state.CivilQuality;
        }

        public double Revenue { get; }

        public double Output { get; }

        public double Interest { get; }

        public double Bureaucracy { get; }

        public double AgingBurden { get; }

        public double Deficit { get; }

        public double Unpaid { get; }

        public double WrittenOff { get; }

        public double Fund { get; }

        public double PriceLevel { get; }

        public double Inflation { get; }

        public double CostOfLiving { get; }

        public double LivingStandard { get; }

        public double Debt { get; }

        public double NetDebt { get; }

        public double DebtToOutput { get; }

        public double NetDebtToOutput { get; }

        public double Trust { get; }

        public double InterestRate { get; }

        public bool IsInCrisis { get; }

        public double DebtTerm { get; }

        public double StabilityTerm { get; }

        public double Contagion { get; }

        public double CivilQuality { get; }

        public IReadOnlyDictionary<string, double> Spending { get; }
    }
}
