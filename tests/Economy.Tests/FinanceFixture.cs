using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using Budget = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Tests.Economy
{
    internal static class FinanceFixture
    {
        public static MoneyBook Money { get; } =
            new MoneyBook("uang", new Dictionary<string, double> { { "pangan", 6.0 }, { "energi", 4.0 } });

        public static Recipe Farm { get; } = NewFarm();

        public static SpendingPlan Plan()
        {
            var curve = new ModifierCurve(new List<string> { FinanceKeys.Mortality }, -0.5, 1.0);
            var categories = new List<SpendingCategory>
            {
                new SpendingCategory("welfare", null, 0.0, null),
                new SpendingCategory("health", "kesehatan", 0.5, curve),
            };
            return new SpendingPlan(categories, 6.0, 0.02);
        }

        public static Country Country()
        {
            var ledger = new StockLedger();
            ledger.Add("pekerja", 100.0);
            var country = new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
            country.Record(new RecipeRun("farm", 10.0, null));
            return country;
        }

        public static FiscalPolicy Policy(TaxRates taxes, Budget budget, double debt)
        {
            var ranges = new Dictionary<string, LeverRange>();
            Fix(ranges, FiscalPolicy.IncomeTax, taxes.Income, 0.5);
            Fix(ranges, FiscalPolicy.ConsumptionTax, taxes.Consumption);
            foreach (KeyValuePair<string, double> item in budget)
            {
                Fix(ranges, FiscalPolicy.BudgetPrefix + item.Key, item.Value);
            }

            var levels = new PolicyLevels(ranges, ranges.Keys.ToDictionary(key => key, key => 0));
            return new FiscalPolicy(levels, taxes.Corporate, taxes.Informal, debt);
        }

        public static FinanceModel Model(TaxRates taxes, Dictionary<string, double> budget, double debt)
        {
            return Model(taxes, budget, debt, Money);
        }

        public static FinanceModel Model(TaxRates taxes, Budget budget, double debt, MoneyBook money)
        {
            var trust = new TrustFormula(1.0, 0.4, 0.5, 0.1);
            var lender = new LenderRules(trust, new InterestCurve(0.03, 0.08), new CrisisBand(0.4, 0.55), 0.05);
            return BuildModel(Policy(taxes, budget, debt), lender, money);
        }

        public static FinanceModel ModelWithLender(TaxRates taxes, Budget budget, double debt, LenderRules lender)
        {
            return BuildModel(Policy(taxes, budget, debt), lender, Money);
        }

        public static TaxRates Taxes(double income, double corporate)
        {
            var rates = new Dictionary<string, double> { { "farm", corporate } };
            return new TaxRates(income, 0.0, rates, 0.0);
        }

        public static double Month(FinanceModel model, Country country)
        {
            double factor = model.BeginMonth(country).Affordability;
            model.EndMonth(country, new Dictionary<string, double> { { "pangan", 1.0 } }, 0.5);
            return factor;
        }

        private static FinanceModel BuildModel(FiscalPolicy policy, LenderRules lender, MoneyBook money)
        {
            var savings = new SavingsRules("uang", 0.0, 0.0);
            var household = new HouseholdRules(0.5, savings, 0.0, new Dictionary<string, double>());
            var shares = new IncomeShares(0.6, 0.1, 0.0);
            var income = new IncomeRules(shares, household, new CollectionRules("uang", 1.0, 0.1, 0.0));
            var rules = new FinanceRules(money, income, Plan(), lender);
            var policies = new Dictionary<string, FiscalPolicy> { { "one", policy } };
            var needs = new List<Need> { new Need("pangan", 0.1, true) };
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var rates = new DemographyRates(0, 0, 0, curve);
            var population = new PopulationRules("pekerja", "pangan", rates, needs);
            return new FinanceModel(new FinanceSetup(rules, policies), new List<Recipe> { Farm }, population);
        }

        private static void Fix(Dictionary<string, LeverRange> ranges, string target, params double[] levels)
        {
            ranges[target] = new LeverRange(levels, levels.Select((level, index) => "l" + index).ToArray());
        }

        private static Recipe NewFarm()
        {
            var inputs = new Dictionary<string, double> { { "energi", 0.5 } };
            var outputs = new Dictionary<string, double> { { "pangan", 1.0 } };
            var flows = new RecipeFlows(inputs, outputs, new Dictionary<string, double>());
            return new Recipe("farm", TickTier.Monthly, flows, 0);
        }
    }
}
