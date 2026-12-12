using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Tests.Sim
{
    internal static class MinimalFinance
    {
        private static readonly double[] Zero = { 0.0 };
        private static readonly string[] Label = { "nol" };

        public static FinanceSetup Setup(string countryId)
        {
            var money = new MoneyBook("uang", new Dictionary<string, double>());
            var spending = new SpendingPlan(new List<SpendingCategory>(), 6.0, 0.02);
            var trust = new TrustFormula(1.0, 0.4, 0.5, 0.1);
            var lender = new LenderRules(trust, new InterestCurve(0.03, 0.08), new CrisisBand(0.4, 0.55), 0.05);
            var savings = new SavingsRules("uang", 0.0, 0.0);
            var household = new HouseholdRules(0.7, savings, 0.0, new Dictionary<string, double>());
            var shares = new IncomeShares(0.6, 0.1, 0.5);
            var income = new IncomeRules(shares, household, new CollectionRules("uang", 1.0, 0.1, 0.0));
            var rules = new FinanceRules(money, income, spending, lender);
            var none = new LeverRange(Zero, Label);
            var ranges = new Dictionary<string, LeverRange>
            {
                { FiscalPolicy.IncomeTax, none },
                { FiscalPolicy.ConsumptionTax, none },
            };
            var levels = new PolicyLevels(ranges, ranges.Keys.ToDictionary(key => key, key => 0));
            var policy = new FiscalPolicy(levels, new Dictionary<string, double>(), 0.0, 0.0);
            return new FinanceSetup(rules, new Dictionary<string, FiscalPolicy> { { countryId, policy } });
        }
    }
}
