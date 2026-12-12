using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class ActorLeversTests
    {
        private static readonly Dictionary<string, double> Health = new Dictionary<string, double>
        {
            { "health", 0.5 },
        };

        [Test]
        public void ReliefCutsTheDebtAndRecordsTheWrittenOffAmount()
        {
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), Health, 1000.0);
            Country country = FinanceFixture.Country();
            model.Relieve("one", new DebtRelief(0.5, 0.0));
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            FinanceReading reading = model.Read("one");
            Assert.That(reading.WrittenOff, Is.EqualTo(500.0).Within(1e-9));
            Assert.That(reading.Debt, Is.LessThan(1000.0));
        }

        [Test]
        public void AReliefTrustPenaltyKeepsTrustBelowAnUnpenalisedTwin()
        {
            FinanceModel twin = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), Health, 100.0);
            FinanceModel penalised = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), Health, 100.0);
            penalised.Relieve("one", new DebtRelief(0.0001, 0.5));
            Country first = FinanceFixture.Country();
            Country second = FinanceFixture.Country();
            for (int month = 0; month < 12; month++)
            {
                FinanceFixture.Month(twin, first);
                FinanceFixture.Month(penalised, second);
            }

            twin.CloseYear(first);
            penalised.CloseYear(second);
            Assert.That(penalised.Read("one").Trust, Is.LessThan(twin.Read("one").Trust - 0.1));
        }

        [Test]
        public void AForkRunsOnItsOwnWithoutTouchingTheOriginal()
        {
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), Health, 1000.0);
            FinanceModel fork = model.Fork("one");
            Country country = FinanceFixture.Country();
            for (int month = 0; month < 12; month++)
            {
                FinanceFixture.Month(fork, country);
            }

            fork.CloseYear(country);
            fork.Relieve("one", new DebtRelief(0.9, 0.0));
            Assert.That(fork.Read("one").Output, Is.GreaterThan(0.0));
            Assert.That(model.Read("one").Output, Is.EqualTo(0.0));
            Assert.That(model.Read("one").Debt, Is.EqualTo(1000.0));
        }

        [Test]
        public void AdoptingANewPolicyChangesWhatTheStateCollects()
        {
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), Health, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            double before = model.Read("one").Revenue;
            FiscalPolicy richer = model
                .Policy("one")
                .With(new Dictionary<string, int> { { FiscalPolicy.IncomeTax, 1 } });
            model.Adopt("one", richer);
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            Assert.That(before, Is.EqualTo(0.0));
            Assert.That(model.Read("one").Revenue, Is.GreaterThan(0.0));
        }

        [Test]
        public void LeakageLetsLessOfTheSpendingReachTheStock()
        {
            double clean = Stocked(0.0);
            double leaky = Stocked(0.5);
            Assert.That(clean, Is.GreaterThan(0.0));
            Assert.That(leaky, Is.EqualTo(clean * 0.5).Within(1e-9));
        }

        private static double Stocked(double leakage)
        {
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.2, 0.0), Health, 0.0);
            Country country = FinanceFixture.Country();
            country.Modifiers.Put(new Modifier("leader-korup", FinanceKeys.Leakage, 1.0, leakage));
            FinanceFixture.Month(model, country);
            return country.Ledger.Get("kesehatan");
        }
    }
}
