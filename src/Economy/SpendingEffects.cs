using System;
using System.Collections.Generic;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal static class SpendingEffects
    {
        public static void Fund(Country country, SpendingCategory category, double spent, double factor = 1.0)
        {
            if (category.StockId != null)
            {
                double yield = country.Modifiers.Resolve(category.CategoryId, category.PerMoney);
                country.Ledger.Add(category.StockId, spent * yield * factor);
            }
        }

        public static double Deliver(Country country, FinanceState state, FinanceRules rules, double annual)
        {
            CapitalDiminishingRules diminishing = rules.CapitalDiminishing;
            double capitalFactor = StepCapital(country, diminishing, annual);
            double kept = 1.0 - Math.Min(1.0, country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0));
            foreach (SpendingCategory category in rules.Spending.Categories)
            {
                double spent = state.Month.Spending[category.CategoryId] * kept;
                double factor = diminishing.IsActive && category.StockId == diminishing.StockId ? capitalFactor : 1.0;
                Fund(country, category, spent, factor);
                Modify(country, category, annual);
            }

            return kept;
        }

        public static double StepCapital(Country country, CapitalDiminishingRules rules, double annualOutput)
        {
            if (!rules.IsActive || annualOutput <= 0.0)
            {
                return 1.0;
            }

            double capital = country.Ledger.Get(rules.StockId);
            double ratio = capital / annualOutput;
            double rate = rules.MonthlyUpkeepRate(ratio);
            if (rate > 0.0)
            {
                country.Ledger.Remove(rules.StockId, capital * rate);
            }

            return rules.ReturnFactor(ratio);
        }

        public static void Modify(Country country, SpendingCategory category, double annualOutput)
        {
            ModifierCurve? curve = category.Curve;
            if (curve == null || category.StockId == null || annualOutput <= 0.0)
            {
                return;
            }

            double multiplier = curve.Multiplier(country.Ledger.Get(category.StockId) / annualOutput);
            foreach (string target in curve.Targets)
            {
                country.Modifiers.Put(category.CategoryId, target, multiplier, 0.0);
            }
        }

        public static double Transfers(IEnumerable<SpendingCategory> categories, Amounts plan)
        {
            double total = 0.0;
            foreach (SpendingCategory category in categories)
            {
                total += category.IsTransfer ? plan[category.CategoryId] : 0.0;
            }

            return total;
        }

        public static void ApplyAi(FinanceState state, AiRules aiRules, double positiveOutput)
        {
            if (!aiRules.IsActive)
            {
                return;
            }

            int program = state.Policy.Steps.TryGetValue(AiKeys.ProgramLever, out int foundProgram) ? foundProgram : 0;
            int ubi = state.Policy.Steps.TryGetValue(AiKeys.UbiLever, out int foundUbi) ? foundUbi : 0;
            state.Month.AiProgram = positiveOutput * aiRules.ProgramGdpShare(program);
            state.Month.Ubi = positiveOutput * aiRules.UbiGdpShare(ubi);
        }

        public static void ApplyAging(Country country, FinanceState state, AgeRules age, double positiveOutput)
        {
            if (!age.IsActive)
            {
                return;
            }

            double welfare = BudgetShare(state, FinanceKeys.WelfareCategory);
            double health = BudgetShare(state, FinanceKeys.HealthCategory);
            state.Month.AgingBurden = positiveOutput * country.Age.AgingCostFactor(age, welfare, health);
        }

        public static void StepPrices(FinanceState state)
        {
            FlowBooks books = state.Month;
            double rawDeficit = books.Output > 0.0 ? books.Deficit / books.Output : 0.0;
            double deficitRatio = Math.Clamp(Math.Max(0.0, rawDeficit - 0.12), 0.0, 2.0);
            double demand = books.Basket > 0.0 ? Math.Max(0.0, (books.Consumed / books.Basket) - 6.0) : 0.0;
            state.Prices.Step(deficitRatio, demand, state.PriceHeat, state.PriceHold);
        }

        public static double Withdraw(Country country, FinanceState state, HouseholdRules household, double tax)
        {
            SavingsRules savings = household.Savings;
            double gap = Math.Max(0.0, (state.Month.Basket * tax) - state.Month.Disposable);
            double limit = country.Ledger.Get(savings.StockId) * savings.DrawShare;
            return country.Ledger.Remove(savings.StockId, Math.Min(gap, limit));
        }

        private static double BudgetShare(FinanceState state, string key)
        {
            return state.Policy.Budget.TryGetValue(key, out double share) ? share : 0.0;
        }
    }
}
