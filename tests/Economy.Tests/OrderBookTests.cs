using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class OrderBookTests
    {
        [Test]
        public void GovernmentGoodsSpendingEntersTheMonthsOrders()
        {
            FinanceRules rules = Rules(0.5);
            FinanceState state = State(rules);
            var ledger = new StockLedger();
            ledger.Add("pangan", 5.0);
            OrderBook.Fill(ledger, state, rules);

            Assert.That(state.Orders["pangan"], Is.EqualTo(1.0).Within(1e-9));
            Assert.That(ledger.Get("pangan"), Is.EqualTo(4.0).Within(1e-9));
        }

        [Test]
        public void WithoutPurchaseRulesNothingIsOrdered()
        {
            FinanceRules rules = Rules(0.0);
            FinanceState state = State(rules);
            OrderBook.Fill(new StockLedger(), state, rules);
            Assert.That(state.Orders, Is.Empty);
        }

        private static FinanceRules Rules(double share)
        {
            SpendingPlan plan = FinanceFixture.Plan().WithPurchases(new PurchaseRules("pangan", share));
            var trust = new TrustFormula(1.0, 0.4, 0.5, 0.1);
            var lender = new LenderRules(trust, new InterestCurve(0.03, 0.08), new CrisisBand(0.4, 0.55), 0.05);
            var savings = new SavingsRules("uang", 0.0, 0.0);
            var household = new HouseholdRules(0.5, savings, 0.0, new Dictionary<string, double>());
            var shares = new IncomeShares(0.6, 0.1, 0.0);
            var income = new IncomeRules(shares, household, new CollectionRules("uang", 1.0, 0.1, 0.0));
            return new FinanceRules(FinanceFixture.Money, income, plan, lender);
        }

        private static FinanceState State(FinanceRules rules)
        {
            var budget = new Dictionary<string, double> { { "health", 0.05 } };
            FiscalPolicy policy = FinanceFixture.Policy(FinanceFixture.Taxes(0.1, 0.1), budget, 0.0);
            var state = new FinanceState(policy, FlowBooks.Empty(rules.Spending), rules.Money);
            state.Month = FlowBooks.Empty(rules.Spending);
            state.Month.Spending["health"] = 12.0;
            return state;
        }
    }
}
