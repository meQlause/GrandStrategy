using System;
using GS.Core;

namespace GS.Economy
{
    internal static class IncomeStep
    {
        internal static void Collect(IncomeRules income, Country country, FinanceState state, BureaucracyRules rules)
        {
            CollectionRules collection = income.Collection;
            double schooling =
                state.Population > 0.0 ? country.Ledger.Get(collection.SchoolingStockId) / state.Population : 0.0;
            int step = state.Policy.Steps.TryGetValue(GovernanceKeys.Bureaucracy, out int found) ? found : 0;
            double raw = CollectionRule.Informal(state.Policy.Taxes.Informal, schooling, collection.Half);
            double informal = raw * (1.0 - rules.TaxEfficiency(step));
            state.IncomeFactor = CollectionRule.Direct(informal);
            state.ConsumptionFactor = CollectionRule.Indirect(informal, collection.Exposure);
        }

        internal static double Earn(FinanceRules rules, Country country, FinanceState state, double corporateDue)
        {
            IncomeRules income = rules.Income;
            FlowBooks books = state.Month;
            double usual = (1.0 - income.WageShare) * books.Output;
            double wages = ProgramStep.WageShare(rules, country);
            double profit = ((1.0 - wages) * books.Output) - state.PriceLoss;
            books.Corporate = Math.Min(Math.Max(0.0, profit), corporateDue) * state.IncomeFactor;
            double after = ProgramStep.PayDividend(rules, country, state, profit - books.Corporate);
            double retained = Math.Max(0.0, after) * income.RetainShare;
            country.Ledger.Add(rules.Money.FundsStockId, retained);
            string funds = rules.Money.FundsStockId;
            double idle = 1.0 - Math.Pow(1.0 - income.IdlePayout, 1.0 / TickScheduler.MonthsPerYear);
            state.Pending += country.Ledger.Remove(funds, country.Ledger.Get(funds) * idle);
            double gross = (wages * books.Output) + after - retained + state.Pending;
            state.Pending = 0.0;
            double rate = state.Policy.Taxes.Income;
            double kept = state.IncomeFactor * CollectionRule.Compliance(rate, income.Collection.Avoidance);
            books.IncomeTax = TaxRule.Flat(gross, rate) * kept;
            double share = usual > 0.0 ? Math.Max(0.0, after) / usual : 1.0;
            state.AfterTax = share * (1.0 - (rate * kept));
            return gross - books.IncomeTax;
        }
    }
}
