using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Economy
{
    public sealed class FinanceModel
    {
        private readonly FinanceRules _rules;
        private readonly PopulationRules _population;
        private readonly Need[] _primaryNeeds;
        private readonly List<Recipe> _monthly;
        private readonly Dictionary<string, FinanceState> _states;

        public FinanceModel(FinanceSetup setup, IReadOnlyList<Recipe> recipes, PopulationRules population)
        {
            FinanceSetup checkedSetup = setup ?? throw new ArgumentNullException(nameof(setup));
            _rules = checkedSetup.Rules;
            _population = population ?? throw new ArgumentNullException(nameof(population));
            _primaryNeeds = _population.Needs.Where(need => need.IsPrimary).ToArray();
            _monthly = recipes.Where(recipe => recipe.Tier == TickTier.Monthly).ToList();
            _states = checkedSetup.Policies.ToDictionary(item => item.Key, item => NewState(item.Value));
        }

        private FinanceModel(FinanceModel source, string countryId)
        {
            _rules = source._rules;
            _population = source._population;
            _primaryNeeds = source._primaryNeeds;
            _monthly = source._monthly;
            _states = new Dictionary<string, FinanceState> { { countryId, source._states[countryId].Clone() } };
        }

        public FinanceRules Rules => _rules;

        private HouseholdRules Household => _rules.Income.Household;

        public FinanceModel Fork(string countryId) => new FinanceModel(this, countryId);

        public void Register(string countryId, FiscalPolicy policy)
        {
            FiscalPolicy checkedPolicy = policy ?? throw new ArgumentNullException(nameof(policy));
            if (!_states.ContainsKey(countryId))
            {
                _states[countryId] = NewState(checkedPolicy);
            }
        }

        public bool Knows(string countryId) => _states.ContainsKey(countryId);

        public FiscalPolicy Policy(string countryId) => _states[countryId].Policy;

        public void Adopt(string countryId, FiscalPolicy policy) =>
            _states[countryId].Policy = policy ?? throw new ArgumentNullException(nameof(policy));

        public void ResetForRevival(string countryId)
        {
            if (_states.TryGetValue(countryId, out FinanceState? old))
            {
                _states[countryId] = NewState(old.Policy.WithDebt(0.0));
            }
        }

        public void Relieve(string countryId, DebtRelief relief) =>
            _states[countryId]
                .Relieve(relief ?? throw new ArgumentNullException(nameof(relief)), _rules.Lender.MaxPenalty);

        public double Level(string countryId) => _states[countryId].Prices.Level;

        public double AfterTax(string countryId) => _states[countryId].AfterTax;

        public bool IsInCrisis(string countryId) =>
            _states.TryGetValue(countryId, out FinanceState? found) && found.IsInCrisis;

        public void SetContagion(string countryId, double exposure) => _states[countryId].Contagion = exposure;

        public void SetCivilQuality(string countryId, double quality) => _states[countryId].CivilQuality = quality;

        public void Credit(string countryId, double customs) => _states[countryId].Customs += customs;

        public void SetMarket(string countryId, MarketQuote quote) =>
            _states[countryId].Prices.Apply(quote ?? throw new ArgumentNullException(nameof(quote)));

        public FinanceReading Read(string countryId) => _states[countryId].Last!;

        public HouseholdPlan BeginMonth(Country country)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            FinanceState state = _states[checkedCountry.CountryId];
            state.Month = new FlowBooks();
            state.Month.Customs = state.Customs;
            state.Customs = 0.0;
            state.Population = checkedCountry.Ledger.Get(_population.PopulationStockId);
            IncomeStep.Collect(_rules.Income, checkedCountry, state, _rules.Bureaucracy);
            (double output, double due) = ProductionValue.Sum(checkedCountry, _monthly, state, _rules);
            state.Month.Output = output;
            double net = IncomeStep.Earn(_rules, checkedCountry, state, due);
            double transfer = Spend(checkedCountry, state);
            state.Plan = PlanHouseholds(checkedCountry, state, net + transfer);
            return state.Plan;
        }

        public double EndMonth(Country country, IReadOnlyDictionary<string, double> coverage, double stability)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            FinanceState state = _states[checkedCountry.CountryId];
            FlowBooks books = state.Month;
            double rate = state.Policy.Taxes.Consumption * state.ConsumptionFactor;
            double budget = state.Plan!.ComfortMoney / (1.0 + rate);
            double services = budget * Household.ServicesShare;
            MoneyBook market = state.Prices.Consumer;
            double goods = ComfortMarket.Buy(checkedCountry.Ledger, market, Household.Comfort, budget - services);
            books.Consumed = BasketCost(state, coverage) + services + goods;
            books.Consumption = TaxRule.Flat(books.Consumed, rate);
            double saved = Math.Max(0.0, books.Disposable - (books.Consumed * (1.0 + rate)));
            double lent = saved * Household.Savings.FundingShare;
            checkedCountry.Ledger.Add(Household.Savings.StockId, saved - lent);
            checkedCountry.Ledger.Add(_rules.Money.FundsStockId, lent);
            SpendingEffects.StepPrices(state);
            Settle(checkedCountry, state, stability);
            return books.Basket > 0.0 ? books.Consumed / books.Basket : 0.0;
        }

        public void CloseYear(Country country)
        {
            FinanceState state = _states[(country ?? throw new ArgumentNullException(nameof(country))).CountryId];
            state.Last = new FinanceReading(state);
            state.Year = FlowBooks.Empty(_rules.Spending);
            state.Prices.CloseYear();
        }

        private FinanceState NewState(FiscalPolicy policy)
        {
            var state = new FinanceState(policy, FlowBooks.Empty(_rules.Spending), _rules.Money);
            state.Rate = _rules.Lender.Interest.Rate(state.Trust);
            state.Last = new FinanceReading(state);
            return state;
        }

        private double Spend(Country country, FinanceState state)
        {
            FlowBooks books = state.Month;
            books.Interest = state.Debt * state.Rate / TickScheduler.MonthsPerYear;
            int step = state.Policy.Steps.TryGetValue(GovernanceKeys.Bureaucracy, out int found) ? found : 0;
            double positiveOutput = Math.Max(0.0, books.Output);
            books.Bureaucracy = positiveOutput * _rules.Bureaucracy.MaintenanceShare(step);
            SpendingEffects.ApplyAging(country, state, _population.Age, positiveOutput);
            SpendingEffects.ApplyAi(state, _rules.AiRules, positiveOutput);
            double overhead = books.Interest + books.Bureaucracy + books.AiProgram + books.AgingBurden;
            double limit = state.IsInCrisis ? state.LastRevenue - overhead : double.PositiveInfinity;
            books.Spending = BudgetRule.Allocate(books.Output, state.Policy.Budget, _rules.Spending, limit);
            double annual = TickScheduler.MonthsPerYear * books.Output;
            CapitalDiminishingRules diminishing = _rules.CapitalDiminishing;
            double capitalFactor = SpendingEffects.StepCapital(country, diminishing, annual);
            double kept = 1.0 - Math.Min(1.0, country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0));
            foreach (SpendingCategory category in _rules.Spending.Categories)
            {
                double spent = books.Spending[category.CategoryId] * kept;
                double factor = diminishing.IsActive && category.StockId == diminishing.StockId ? capitalFactor : 1.0;
                SpendingEffects.Fund(country, category, spent, factor);
                SpendingEffects.Modify(country, category, annual);
            }

            return kept * (SpendingEffects.Transfers(_rules.Spending.Categories, books.Spending) + books.Ubi);
        }

        private HouseholdPlan PlanHouseholds(Country country, FinanceState state, double disposable)
        {
            FlowBooks books = state.Month;
            double tax = 1.0 + (state.Policy.Taxes.Consumption * state.ConsumptionFactor);
            books.Basket = BasketCost(state, null);
            books.Disposable = disposable;
            double income = disposable + SpendingEffects.Withdraw(country, state, Household, tax);
            books.Disposable = Math.Max(0.0, income);
            books.PrimaryCost = BasketPricing.Cost(state.Prices.Consumer, _primaryNeeds, state.Population, null) * tax;
            return HouseholdBudget.Plan(income, books.Basket * tax, books.PrimaryCost, Household.Propensity);
        }

        private void Settle(Country country, FinanceState state, double stability)
        {
            FlowBooks books = state.Month;
            double cap = _rules.Spending.ReserveMonths * books.Revenue;
            var before = new TreasuryPosition(state.Debt, state.Reserve, 0.0, 0.0);
            TreasuryPosition after = DebtRule.Settle(before, books.Deficit, cap, !state.IsInCrisis);
            state.Debt = after.Debt;
            state.Reserve = after.Reserve;
            state.Fund += after.Overflow;
            books.Unpaid = after.Unpaid;
            state.LastRevenue = books.Revenue;
            LenderStep.Update(country, state, _rules.Lender, stability);
            state.Year.Add(books);
        }

        private double BasketCost(FinanceState state, IReadOnlyDictionary<string, double>? coverage) =>
            BasketPricing.Cost(state.Prices.Consumer, _population.Needs, state.Population, coverage);
    }
}
