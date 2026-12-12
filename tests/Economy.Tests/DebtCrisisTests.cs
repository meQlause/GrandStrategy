using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class DebtCrisisTests
    {
        private const int MonthsToCrisis = 60;

        [Test]
        public void CrushingDebtDropsTrustIntoCrisisAndRaisesTheInterestRate()
        {
            FinanceReading reading = RunUntilCrisis(out FinanceModel _, out Country _);
            Assert.That(reading.IsInCrisis, Is.True);
            Assert.That(reading.Trust, Is.LessThan(0.4));
            Assert.That(reading.InterestRate, Is.GreaterThan(0.03));
        }

        [Test]
        public void InCrisisBorrowingStopsAndSpendingIsCutToWhatRevenueAllows()
        {
            FinanceReading before = RunUntilCrisis(out FinanceModel model, out Country country);
            for (int month = 0; month < 12; month++)
            {
                FinanceFixture.Month(model, country);
            }

            model.CloseYear(country);
            FinanceReading after = model.Read("one");
            Assert.That(after.Debt, Is.EqualTo(before.Debt).Within(1e-9));
            Assert.That(after.Spending["welfare"], Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void BeforeTheCrisisTheSameDeficitDoesGrowTheDebt()
        {
            var budget = new Dictionary<string, double> { { "welfare", 0.5 } };
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            Assert.That(model.Read("one").Debt, Is.GreaterThan(30.0));
        }

        [Test]
        public void PenaltyClampsAtMaxPenaltyAndRecoversQuicklyWhenDebtIsLow()
        {
            var trust = new TrustFormula(1.0, 0.4, 0.5, 0.1);
            var lender = new LenderRules(trust, new InterestCurve(0.03, 0.08), new CrisisBand(0.4, 0.55), 0.04)
                .WithPenaltyLimits(0.75, 0.08, 0.3)
                .WithCrisisStabilityPenalty(0.08);
            TaxRates taxes = FinanceFixture.Taxes(0.2, 0.0);
            FinanceModel model = FinanceFixture.ModelWithLender(taxes, NoBudget(), 100.0, lender);
            Country country = FinanceFixture.Country();
            for (int count = 0; count < 3; count++)
            {
                model.Relieve("one", new DebtRelief(0.9, 0.6));
            }

            FinanceFixture.Month(model, country);
            Assert.That(country.Modifiers.Resolve(SocietyKeys.Stability, 1.0), Is.LessThan(1.0));
            int months = 0;
            while (model.Read("one").IsInCrisis && months < 120)
            {
                FinanceFixture.Month(model, country);
                model.CloseYear(country);
                months++;
            }

            Assert.That(model.Read("one").IsInCrisis, Is.False);
            Assert.That(months, Is.LessThan(48));
        }

        private static Dictionary<string, double> NoBudget() => new Dictionary<string, double>();

        private static FinanceReading RunUntilCrisis(out FinanceModel model, out Country country)
        {
            var budget = new Dictionary<string, double> { { "welfare", 0.5 } };
            model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 100000.0);
            country = FinanceFixture.Country();
            for (int month = 0; month < MonthsToCrisis; month++)
            {
                FinanceFixture.Month(model, country);
            }

            model.CloseYear(country);
            return model.Read("one");
        }
    }
}
