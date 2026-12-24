using System.Linq;
using GS.Land;
using NUnit.Framework;

namespace GS.Tests.Land
{
    [TestFixture]
    public sealed class LandPlanTests
    {
        [Test]
        public void TheSameSeedGivesTheSameOrder()
        {
            Assert.That(LandFixture.Codes(7), Is.EqualTo(LandFixture.Codes(7)));
        }

        [Test]
        public void AnotherSeedMovesNewTownsButKeepsTheRealCityFirst()
        {
            LandPlan first = LandFixture.Plan(1);
            LandPlan second = LandFixture.Plan(2);
            Assert.That(first.Encode(), Is.Not.EqualTo(second.Encode()));
            Assert.That(first.CostAt(LandFixture.CityCell), Is.EqualTo(0.0));
            Assert.That(second.CostAt(LandFixture.CityCell), Is.EqualTo(0.0));
        }

        [Test]
        public void ProtectedLandIsNeverReachedByGrowth()
        {
            LandPlan plan = LandFixture.Plan(1);
            LandOrder order = plan.OrderFor(2);
            double last = order.LimitOf(LandFixture.Right, 1.0);
            for (int cell = 0; cell < plan.Survey.CellCount; cell++)
            {
                if (plan.Survey.HarshAt(cell) == byte.MaxValue)
                {
                    Assert.That(plan.CostAt(cell), Is.GreaterThan(last));
                }
            }
        }

        [Test]
        public void NewTownsKeepTheirDistanceFromTheRealCity()
        {
            LandPlan plan = LandFixture.Plan(1);
            TownSite[] born = plan.Sites.Where(site => !site.IsReal).ToArray();
            Assert.That(born, Is.Not.Empty);
            foreach (TownSite site in born)
            {
                int cols = (site.Cell % LandFixture.Width) - (LandFixture.CityCell % LandFixture.Width);
                int rows = (site.Cell / LandFixture.Width) - (LandFixture.CityCell / LandFixture.Width);
                Assert.That((cols * cols) + (rows * rows), Is.GreaterThan(9));
            }
        }

        [Test]
        public void ALimitCoversTheShareItWasAskedFor()
        {
            LandPlan plan = LandFixture.Plan(1);
            LandOrder order = plan.OrderFor(2);
            foreach (double share in new[] { 0.1, 0.25, 0.5, 0.9 })
            {
                double covered = LandFixture.CountBelow(plan, order.LimitOf(LandFixture.Left, share));
                Assert.That(covered / order.OpenCells(LandFixture.Left), Is.EqualTo(share).Within(0.03));
            }
        }
    }
}
