using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal sealed class SpendStep
    {
        private readonly FinanceRules _rules;
        private readonly AgeRules _age;
        private readonly IReadOnlyList<Recipe> _monthly;

        public SpendStep(FinanceRules rules, AgeRules age, IReadOnlyList<Recipe> monthly)
        {
            _rules = rules;
            _age = age;
            _monthly = monthly;
        }

        public double Run(Country country, FinanceState state)
        {
            FlowBooks books = state.Month;
            books.Interest = state.Debt * state.Rate / TickScheduler.MonthsPerYear;
            int step = state.Policy.Steps.TryGetValue(GovernanceKeys.Bureaucracy, out int found) ? found : 0;
            double positiveOutput = Math.Max(0.0, books.Output);
            books.Bureaucracy = positiveOutput * _rules.Bureaucracy.MaintenanceShare(step);
            SpendingEffects.ApplyAging(country, state, _age, positiveOutput);
            SpendingEffects.ApplyAi(state, _rules.AiRules, positiveOutput);
            ProgramStep.Commit(country, books, positiveOutput);
            double overhead = books.Interest + books.Bureaucracy + books.AiProgram + books.AgingBurden;
            double programs = books.Programs + state.LastSupport;
            double limit = state.IsInCrisis ? state.LastRevenue - overhead - programs : double.PositiveInfinity;
            books.Spending = BudgetRule.Allocate(books.Output, state.Policy.Budget, _rules.Spending, limit);
            double annual = TickScheduler.MonthsPerYear * books.Output;
            double kept = SpendingEffects.Deliver(country, state, _rules, annual);
            double aid = ProgramStep.Deliver(_rules, country, positiveOutput, kept);
            OrderBook.Fill(country.Ledger, state, _rules);
            OrderBook.Industry(state, country, _monthly);
            return (kept * (SpendingEffects.Transfers(_rules.Spending.Categories, books.Spending) + books.Ubi)) + aid;
        }
    }
}
