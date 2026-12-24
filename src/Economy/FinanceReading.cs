using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Economy
{
    public sealed class FinanceReading
    {
        private static readonly IReadOnlyDictionary<string, double> NoParts = new Dictionary<string, double>();

        internal FinanceReading(FinanceState state, double scale)
        {
            FlowBooks year = state.Year;
            Revenue = year.Revenue * scale;
            Output = year.Output * scale;
            ConstantOutput = year.ConstantOutput * scale;
            Interest = year.Interest * scale;
            Bureaucracy = year.Bureaucracy * scale;
            AgingBurden = year.AgingBurden * scale;
            Deficit = year.Deficit * scale;
            Unpaid = year.Unpaid * scale;
            WrittenOff = year.WrittenOff * scale;
            Fund = state.Fund;
            PriceLevel = state.Prices.Level;
            Inflation = state.Prices.Inflation;
            CostOfLiving = year.Disposable > 0.0 ? Math.Min(1.0, year.PrimaryCost / year.Disposable) : 1.0;
            LivingStandard = year.Basket > 0.0 ? year.Consumed / year.Basket : 0.0;
            Spending = state.IsForecast ? NoParts : Scaled(year.Spending, scale);
            OutputParts = state.IsForecast ? NoParts : Scaled(year.OutputParts, scale);
            Debt = state.Debt;
            NetDebt = state.Debt - state.Reserve;
            DebtToOutput = Output > 0.0 ? state.Debt / Output : 0.0;
            NetDebtToOutput = Output > 0.0 ? (state.Debt - state.Reserve) / Output : 0.0;
            Trust = state.Trust;
            InterestRate = state.Rate;
            IsInCrisis = state.IsInCrisis;
            DebtTerm = state.DebtTerm;
            StabilityTerm = state.StabilityTerm;
            Contagion = state.Contagion;
            CivilQuality = state.CivilQuality;
            ReadPrograms(state, scale);
        }

        public double Revenue { get; }

        public double Output { get; }

        public double ConstantOutput { get; }

        public double Deflator => ConstantOutput > 0.0 && Output > 0.0 ? Output / ConstantOutput : 1.0;

        public double Interest { get; }

        public double Bureaucracy { get; }

        public double AgingBurden { get; }

        public double Programs { get; private set; }

        public double PriceSupport { get; private set; }

        public double Dividend { get; private set; }

        public double Slack { get; private set; }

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

        public IReadOnlyDictionary<string, double> OutputParts { get; }

        private static Dictionary<string, double> Scaled(Dictionary<string, double> values, double scale) =>
            values.ToDictionary(item => item.Key, item => item.Value * scale);

        private void ReadPrograms(FinanceState state, double scale)
        {
            Programs = state.Year.Programs * scale;
            PriceSupport = state.Year.PriceSupport * scale;
            Dividend = state.Year.Dividend * scale;
            Slack = state.Slack;
        }
    }
}
