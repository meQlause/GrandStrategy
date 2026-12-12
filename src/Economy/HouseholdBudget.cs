using System;

namespace GS.Economy
{
    internal static class HouseholdBudget
    {
        public static HouseholdPlan Plan(double disposable, double basket, double primary, double propensity)
        {
            double income = Math.Max(0.0, disposable);
            double spending = Math.Min(income, Math.Max(propensity * income, basket));
            double share = income > 0.0 ? Math.Min(1.0, primary / income) : 1.0;
            return new HouseholdPlan(Affordability.Factor(spending, basket), Math.Max(0.0, spending - basket), share);
        }
    }
}
