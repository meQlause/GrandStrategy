using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal sealed class FinanceState : Forkable
    {
        public FinanceState(FiscalPolicy policy, FlowBooks year, MoneyBook money)
        {
            Prices = new PriceState(money);
            Policy = policy;
            Debt = policy.InitialDebt;
            Year = year;
            Month = year;
        }

        public FiscalPolicy Policy { get; set; }

        public double Debt { get; set; }

        public double Reserve { get; set; }

        public double Trust { get; set; } = 1.0;

        public double TrustPenalty { get; set; }

        public double Rate { get; set; }

        public bool IsInCrisis { get; set; }

        public double LastRevenue { get; set; }

        public double Pending { get; set; }

        public double Customs { get; set; }

        public double IncomeFactor { get; set; } = 1.0;

        public double ConsumptionFactor { get; set; } = 1.0;

        public double AfterTax { get; set; } = 1.0;

        public PriceState Prices { get; private set; }

        public double Fund { get; set; }

        public double StartOutput { get; set; }

        public double Population { get; set; }

        public double DebtTerm { get; set; }

        public double StabilityTerm { get; set; }

        public double Contagion { get; set; }

        public double CivilQuality { get; set; } = 0.5;

        public double LoanStabilityPenalty { get; set; }

        public double PriceLoss { get; set; }

        public double LastSupport { get; set; }

        public double Habit { get; set; }

        public double Trend { get; set; }

        public double IdleTrend { get; set; }

        public double Slack { get; set; }

        public double PriceHeat { get; set; }

        public double PriceHold { get; set; }

        public HouseholdPlan? Plan { get; set; }

        public Dictionary<string, double> Orders { get; set; } = new Dictionary<string, double>();

        public FlowBooks Month { get; set; }

        public FlowBooks Year { get; set; }

        public int MonthsBooked { get; set; }

        public bool IsForecast { get; private set; }

        public FinanceReading? Last { get; set; }

        public FinanceReading? Now { get; set; }

        public FinanceState Clone()
        {
            var copy = (FinanceState)MemberwiseClone();
            copy.Year = Year.Clone();
            copy.Month = Month.Clone();
            copy.Orders = new Dictionary<string, double>(Orders);
            copy.Prices = Prices.Clone();
            copy.IsForecast = true;
            return copy;
        }

        public void Credit(double customs, double duty)
        {
            Customs += customs;
            Pending -= duty;
        }

        public void Reprice(double factor)
        {
            Debt *= factor;
            Reserve *= factor;
        }

        public void Relieve(DebtRelief relief, double maxPenalty)
        {
            double written = Debt * relief.DebtCut;
            Debt -= written;
            Trust = Math.Max(0.0, Math.Min(1.0, Trust - relief.TrustPenalty + relief.TrustBonus));
            TrustPenalty = Math.Max(0.0, Math.Min(maxPenalty, TrustPenalty + relief.TrustPenalty - relief.TrustBonus));
            Year.WrittenOff += written;
            Mint(relief.Mint);
            ApplyLoan(relief);
        }

        protected override void Rewire(ForkMap map)
        {
            Prices = map.Fork(Prices);
            Month = map.Fork(Month);
            Year = map.Fork(Year);
            Orders = map.Copy(Orders);
        }

        private void ApplyLoan(DebtRelief relief)
        {
            double annual = TickScheduler.MonthsPerYear * Month.Output;
            if (relief.LoanShare > 0.0 && annual > 0.0)
            {
                double amount = relief.LoanShare * annual;
                Reserve += amount;
                Debt += amount;
            }

            if (relief.StabilityPenalty > 0.0)
            {
                LoanStabilityPenalty = Math.Max(LoanStabilityPenalty, relief.StabilityPenalty);
            }
        }

        private void Mint(double share)
        {
            double annual = TickScheduler.MonthsPerYear * Month.Output;
            if (share <= 0.0 || annual <= 0.0)
            {
                return;
            }

            Reserve += share * annual;
            Prices.Inflate(share);
        }
    }
}
