using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class HouseholdBudgetTests
    {
        [Test]
        public void RichHouseholdsSpendTheirPropensityAndKeepTheRestAsSavings()
        {
            HouseholdPlan plan = HouseholdBudget.Plan(100.0, 20.0, 10.0, 0.7);
            Assert.That(plan.Affordability, Is.EqualTo(1.0));
            Assert.That(plan.ComfortMoney, Is.EqualTo(50.0).Within(1e-9));
        }

        [Test]
        public void PoorHouseholdsDipIntoSavingsToCoverTheBasket()
        {
            HouseholdPlan plan = HouseholdBudget.Plan(40.0, 36.0, 30.0, 0.7);
            Assert.That(plan.Affordability, Is.EqualTo(1.0));
            Assert.That(plan.ComfortMoney, Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void IncomeBelowTheBasketBuysOnlyAShare()
        {
            HouseholdPlan plan = HouseholdBudget.Plan(18.0, 36.0, 30.0, 0.7);
            Assert.That(plan.Affordability, Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void CostOfLivingIsThePrimaryShareOfIncome()
        {
            Assert.That(HouseholdBudget.Plan(100.0, 40.0, 25.0, 0.7).CostOfLiving, Is.EqualTo(0.25).Within(1e-9));
            Assert.That(HouseholdBudget.Plan(20.0, 40.0, 25.0, 0.7).CostOfLiving, Is.EqualTo(1.0));
            Assert.That(HouseholdBudget.Plan(0.0, 40.0, 25.0, 0.7).CostOfLiving, Is.EqualTo(1.0));
        }

        [Test]
        public void MoreIncomeMeansMoreComfortMoney()
        {
            double lean = HouseholdBudget.Plan(100.0, 40.0, 25.0, 0.7).ComfortMoney;
            double fat = HouseholdBudget.Plan(130.0, 40.0, 25.0, 0.7).ComfortMoney;
            Assert.That(fat, Is.GreaterThan(lean));
        }
    }
}
