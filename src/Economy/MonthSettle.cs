using GS.Core;

namespace GS.Economy
{
    internal static class MonthSettle
    {
        public static void Run(Country country, FinanceState state, FinanceRules rules, double stability)
        {
            FlowBooks books = state.Month;
            double cap = rules.Spending.ReserveMonths * books.Revenue;
            var before = new TreasuryPosition(state.Debt, state.Reserve, 0.0, 0.0);
            TreasuryPosition after = DebtRule.Settle(before, books.Deficit, cap, !state.IsInCrisis);
            state.Debt = after.Debt;
            state.Reserve = after.Reserve;
            state.Fund += after.Overflow;
            books.Unpaid = after.Unpaid;
            state.LastRevenue = books.Revenue;
            LenderStep.Update(country, state, rules.Lender, stability);
            state.Year.Add(books);
            state.MonthsBooked++;
            double scale = TickScheduler.MonthsPerYear / (double)state.MonthsBooked;
            state.Now = new FinanceReading(state, scale);
        }
    }
}
