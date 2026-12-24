using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class PayStressTests
    {
        [Test]
        public void MissingMoneyIsComparedWithPromisesAndRevenue()
        {
            var stress = new PayStress(100.0, 40.0, 10.0, 50.0);
            Assert.That(stress.ShortPay, Is.EqualTo(0.6).Within(1e-9));
            Assert.That(stress.BrokenShare, Is.EqualTo(1.2).Within(1e-9));
            Assert.That(stress.UnpaidShare, Is.EqualTo(0.2).Within(1e-9));
        }

        [Test]
        public void PaidPromisesLeaveNoStress()
        {
            var stress = new PayStress(100.0, 130.0, 0.0, 50.0);
            Assert.That(stress.ShortPay, Is.Zero);
            Assert.That(stress.BrokenShare, Is.Zero);
            Assert.That(stress.UnpaidShare, Is.Zero);
        }

        [Test]
        public void AStateWithoutRevenueOwesEverything()
        {
            var stress = new PayStress(100.0, 0.0, 5.0, 0.0);
            Assert.That(stress.BrokenShare, Is.EqualTo(1.0));
            Assert.That(stress.UnpaidShare, Is.EqualTo(1.0));
        }

        [Test]
        public void OnlyADebtCrisisBreaksPromises()
        {
            var budget = new Dictionary<string, double> { { "welfare", 0.5 } };
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            Assert.That(model.Stress("one").BrokenShare, Is.Zero);
            for (int month = 0; month < 240 && !model.IsInCrisis("one"); month++)
            {
                FinanceFixture.Month(model, country);
            }

            FinanceFixture.Month(model, country);
            Assert.That(model.IsInCrisis("one"), Is.True);
            Assert.That(model.Stress("one").BrokenShare, Is.GreaterThan(1.0));
        }
    }
}
