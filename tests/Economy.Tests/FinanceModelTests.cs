using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class FinanceModelTests
    {
        private static readonly Dictionary<string, double> NoBudget = new Dictionary<string, double>();

        [Test]
        public void IncomeTaxMovesMoneyToTheStateAndShrinksWhatHouseholdsCanBuy()
        {
            Country country = FinanceFixture.Country();
            FinanceModel taxed = FinanceFixture.Model(FinanceFixture.Taxes(0.5, 0.0), NoBudget, 0.0);
            FinanceModel free = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), NoBudget, 0.0);
            Assert.That(FinanceFixture.Month(taxed, country), Is.EqualTo(0.32).Within(1e-9));
            Assert.That(FinanceFixture.Month(free, FinanceFixture.Country()), Is.EqualTo(0.64).Within(1e-9));
            taxed.CloseYear(country);
            Assert.That(taxed.Read("one").Revenue, Is.EqualTo(19.2).Within(1e-9));
        }

        [Test]
        public void ASurplusKeptAsReserveLowersNetDebtBelowZeroWhileGrossDebtStaysZero()
        {
            Country country = FinanceFixture.Country();
            FinanceModel surplus = FinanceFixture.Model(FinanceFixture.Taxes(0.5, 0.0), NoBudget, 0.0);
            FinanceFixture.Month(surplus, country);
            surplus.CloseYear(country);
            FinanceReading reading = surplus.Read("one");
            Assert.That(reading.DebtToOutput, Is.EqualTo(0.0));
            Assert.That(reading.NetDebtToOutput, Is.LessThan(0.0));
        }

        [Test]
        public void CorporateTaxTakesFromTheFundsFirmsKeepForInvestment()
        {
            Country taxedCountry = FinanceFixture.Country();
            Country freeCountry = FinanceFixture.Country();
            FinanceFixture.Month(FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.5), NoBudget, 0.0), taxedCountry);
            FinanceFixture.Month(FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), NoBudget, 0.0), freeCountry);
            Assert.That(freeCountry.Ledger.Get("uang"), Is.EqualTo(1.6).Within(1e-9));
            Assert.That(taxedCountry.Ledger.Get("uang"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void WelfareSpendingRaisesWhatHouseholdsCanBuy()
        {
            var budget = new Dictionary<string, double> { { "welfare", 0.25 } };
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), budget, 0.0);
            Assert.That(FinanceFixture.Month(model, FinanceFixture.Country()), Is.EqualTo(48.4 / 60.0).Within(1e-9));
        }

        [Test]
        public void DeficitIsFinancedByDebtAndShowsInTheReading()
        {
            var budget = new Dictionary<string, double> { { "welfare", 0.5 } };
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            FinanceReading reading = model.Read("one");
            Assert.That(reading.Deficit, Is.EqualTo(20.0 - 3.84).Within(1e-9));
            Assert.That(reading.Debt, Is.EqualTo(reading.Deficit).Within(1e-9));
            Assert.That(reading.DebtToOutput, Is.EqualTo(reading.Debt / 40.0).Within(1e-9));
        }

        [Test]
        public void InterestOnExistingDebtIsAMonthlySpendingLine()
        {
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), NoBudget, 1200.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            Assert.That(model.Read("one").Interest, Is.EqualTo(3.0).Within(1e-9));
        }

        [Test]
        public void HealthSpendingLowersMortalityAcrossTheMonths()
        {
            var budget = new Dictionary<string, double> { { "health", 0.5 } };
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), budget, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            FinanceFixture.Month(model, country);
            Assert.That(country.Modifiers.Resolve(FinanceKeys.Mortality, 0.01), Is.LessThan(0.01));
        }
    }
}
