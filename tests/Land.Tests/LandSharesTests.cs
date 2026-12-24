using GS.Land;
using NUnit.Framework;

namespace GS.Tests.Land
{
    [TestFixture]
    public sealed class LandSharesTests
    {
        private const double OpenCells = 1000.0;

        [Test]
        public void ZonesAlwaysNestAndStayInsideTheProvince()
        {
            for (int step = 0; step <= 100; step++)
            {
                LandShares shares = SharesAt((step % 11) / 10.0, step * step);
                Assert.That(shares.Core, Is.LessThanOrEqualTo(shares.Urban));
                Assert.That(shares.Urban, Is.LessThanOrEqualTo(shares.Suburb));
                Assert.That(shares.Suburb, Is.LessThanOrEqualTo(shares.Clear));
                Assert.That(shares.Clear, Is.InRange(0.0, 1.0));
            }
        }

        [Test]
        public void MorePeopleOrMoreWealthNeverShrinksTheCity()
        {
            Assert.That(SharesAt(0.6, 4000.0).Urban, Is.GreaterThan(SharesAt(0.6, 1000.0).Urban));
            Assert.That(SharesAt(0.9, 1000.0).Urban, Is.GreaterThanOrEqualTo(SharesAt(0.5, 1000.0).Urban));
        }

        [Test]
        public void ARichEmptyProvinceKeepsMostOfItsNature()
        {
            LandShares empty = SharesAt(1.0, 50.0);
            LandShares crowded = SharesAt(1.0, 15000.0);
            Assert.That(empty.Urban, Is.LessThan(0.05));
            Assert.That(empty.Clear, Is.LessThan(0.5));
            Assert.That(crowded.Urban, Is.GreaterThan(0.3));
        }

        [Test]
        public void HalfwayThroughTheYearIsHalfwayBetweenBothYears()
        {
            var before = new LandNeed(0.2, 100.0, 0.0);
            LandNeed middle = before.Toward(new LandNeed(0.4, 300.0, 0.5), 0.5);
            Assert.That(middle.Development, Is.EqualTo(0.3).Within(1e-12));
            Assert.That(middle.Footprint, Is.EqualTo(200.0).Within(1e-9));
            Assert.That(middle.Ruin, Is.EqualTo(0.25).Within(1e-12));
        }

        [Test]
        public void RealBuiltLandDecidesHowPeopleSpreadInsideACountry()
        {
            LandOrder order = LandFixture.Plan(1).OrderFor(2);
            double[] weights = RealWeights.From(order, LandFixture.Seats(), LandFixture.Shares());
            Assert.That(weights[0], Is.GreaterThan(1.0));
            Assert.That(weights[1], Is.LessThan(1.0));
        }

        private static LandShares SharesAt(double development, double footprint) =>
            LandShares.From(new LandNeed(development, footprint, 0.0), OpenCells, LandFixture.Shares());
    }
}
