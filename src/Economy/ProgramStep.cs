using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal static class ProgramStep
    {
        private const double MaxWageShare = 0.9;

        public static void Open(FinanceRules rules, Country country, FinanceState state)
        {
            ProgramRules programs = rules.Programs;
            if (programs.IsActive)
            {
                state.Prices.Support = state.Prices.Support.Next(programs.Priced, country.Modifiers);
            }
        }

        public static double WageShare(FinanceRules rules, Country country)
        {
            double usual = rules.Income.WageShare;
            if (!rules.Programs.IsActive)
            {
                return usual;
            }

            double share = Math.Min(MaxWageShare, country.Modifiers.Resolve(ProgramKeys.WageShare, usual));
            WageRules wages = rules.Programs.Wages;
            foreach (KeyValuePair<string, double> group in wages.Exposure)
            {
                double gain = 1.0 + (group.Value * ((share / usual) - 1.0));
                country.Modifiers.Put(ProgramKeys.WageSource, wages.Keys[group.Key], gain, 0.0);
            }

            return share;
        }

        public static double PayDividend(FinanceRules rules, Country country, FinanceState state, double after)
        {
            if (!rules.Programs.IsActive)
            {
                return after;
            }

            FlowBooks books = state.Month;
            double usual = ((1.0 - rules.Income.WageShare) * books.Output) - books.Corporate;
            double profit = Math.Max(0.0, after);
            books.Dividend = profit * country.Modifiers.Shift(ProgramKeys.Dividend);
            double kept = profit - books.Dividend;
            ProjectRules project = rules.Programs.Project;
            double pull = usual > 0.0 ? Math.Pow(Math.Max(0.0, kept / usual), project.Elasticity) : 1.0;
            country.Modifiers.Put(ProgramKeys.ProfitSource, project.InvestmentRecipe, pull, 0.0);
            return kept;
        }

        public static void Commit(Country country, FlowBooks books, double output)
        {
            ModifierSet modifiers = country.Modifiers;
            books.Projects = output * modifiers.Shift(ProgramKeys.Projects);
            double aid = modifiers.Shift(ProgramKeys.FirmAid) + modifiers.Shift(ProgramKeys.HouseholdAid);
            books.Programs = books.Projects + (output * aid);
        }

        public static double Deliver(FinanceRules rules, Country country, double output, double kept)
        {
            ProgramRules programs = rules.Programs;
            if (!programs.IsActive)
            {
                return 0.0;
            }

            ModifierSet modifiers = country.Modifiers;
            double firms = (kept * modifiers.Shift(ProgramKeys.FirmAid)) + modifiers.Shift(ProgramKeys.Credit);
            Move(country.Ledger, rules.Money.FundsStockId, output * firms);
            double works = output * kept * modifiers.Shift(ProgramKeys.Projects);
            Move(country.Ledger, programs.Project.StockId, works * programs.Project.Yield);
            string savings = rules.Income.Household.Savings.StockId;
            double eroded = modifiers.Shift(ProgramKeys.Erosion) / TickScheduler.MonthsPerYear;
            Move(country.Ledger, savings, -country.Ledger.Get(savings) * Math.Max(0.0, eroded));
            return output * kept * modifiers.Shift(ProgramKeys.HouseholdAid);
        }

        private static void Move(StockLedger ledger, string stockId, double amount)
        {
            if (amount > 0.0)
            {
                ledger.Add(stockId, amount);
            }
            else if (amount < 0.0)
            {
                ledger.Remove(stockId, -amount);
            }
        }
    }
}
