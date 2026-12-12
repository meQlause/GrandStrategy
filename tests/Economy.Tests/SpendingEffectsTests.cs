using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class SpendingEffectsTests
    {
        [Test]
        public void SpendingBuildsTheCategoryStock()
        {
            Country country = FinanceFixture.Country();
            SpendingEffects.Fund(country, FinanceFixture.Plan().Categories[1], 40.0);
            Assert.That(country.Ledger.Get("kesehatan"), Is.EqualTo(20.0).Within(1e-9));
        }

        [Test]
        public void TransferCategoryBuildsNoStock()
        {
            Country country = FinanceFixture.Country();
            SpendingEffects.Fund(country, FinanceFixture.Plan().Categories[0], 40.0);
            Assert.That(country.Ledger.Get("kesehatan"), Is.EqualTo(0.0));
        }

        [Test]
        public void HealthStockLowersMortalityThroughAModifier()
        {
            Country country = FinanceFixture.Country();
            SpendingCategory health = FinanceFixture.Plan().Categories[1];
            country.Ledger.Add("kesehatan", 100.0);
            SpendingEffects.Modify(country, health, 100.0);
            double death = country.Modifiers.Resolve(FinanceKeys.Mortality, 0.01);
            Assert.That(death, Is.EqualTo(0.0075).Within(1e-9));
        }

        [Test]
        public void NoStockMeansNoModifier()
        {
            Country country = FinanceFixture.Country();
            SpendingEffects.Modify(country, FinanceFixture.Plan().Categories[1], 100.0);
            Assert.That(country.Modifiers.Resolve(FinanceKeys.Mortality, 0.01), Is.EqualTo(0.01).Within(1e-9));
        }

        [Test]
        public void TransfersSumOnlyTheTransferCategories()
        {
            var plan = new Dictionary<string, double> { { "welfare", 7.0 }, { "health", 3.0 } };
            Assert.That(SpendingEffects.Transfers(FinanceFixture.Plan().Categories, plan), Is.EqualTo(7.0));
        }
    }
}
