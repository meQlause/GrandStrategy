using System.Collections.Generic;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class BudgetRuleTests
    {
        [Test]
        public void PlanSplitsOutputByTheSliders()
        {
            var sliders = new Dictionary<string, double> { { "welfare", 0.1 }, { "health", 0.05 } };
            var plan = BudgetRule.Plan(1000.0, sliders, FinanceFixture.Plan());
            Assert.That(plan["welfare"], Is.EqualTo(100.0).Within(1e-9));
            Assert.That(plan["health"], Is.EqualTo(50.0).Within(1e-9));
        }

        [Test]
        public void MissingSliderMeansZeroSpending()
        {
            var plan = BudgetRule.Plan(1000.0, new Dictionary<string, double>(), FinanceFixture.Plan());
            Assert.That(plan["welfare"], Is.EqualTo(0.0));
        }

        [Test]
        public void CapScalesEveryCategoryTheSameAmount()
        {
            var plan = new Dictionary<string, double> { { "welfare", 60.0 }, { "health", 40.0 } };
            var capped = BudgetRule.Cap(plan, 50.0);
            Assert.That(capped["welfare"], Is.EqualTo(30.0).Within(1e-9));
            Assert.That(capped["health"], Is.EqualTo(20.0).Within(1e-9));
        }

        [Test]
        public void CapDoesNothingUnderTheLimitAndZeroesWhenLimitIsNegative()
        {
            var plan = new Dictionary<string, double> { { "welfare", 60.0 } };
            Assert.That(BudgetRule.Cap(plan, 100.0)["welfare"], Is.EqualTo(60.0));
            Assert.That(BudgetRule.Cap(plan, -5.0)["welfare"], Is.EqualTo(0.0));
        }
    }
}
