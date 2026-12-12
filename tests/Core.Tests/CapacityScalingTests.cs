using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class CapacityScalingTests
    {
        private readonly CapacityScaling _scaling = new CapacityScaling("modal", 0.5);

        [Test]
        public void ReferenceCapitalKeepsCapacity()
        {
            Assert.That(_scaling.Scale(100, 50, 50), Is.EqualTo(100).Within(1e-9));
        }

        [Test]
        public void CapitalGrowthRaisesCapacityBySquareRootAtHalfElasticity()
        {
            Assert.That(_scaling.Scale(100, 200, 50), Is.EqualTo(200).Within(1e-9));
        }

        [Test]
        public void CapitalLossLowersCapacityAndZeroCapitalZeroesIt()
        {
            Assert.That(_scaling.Scale(100, 12.5, 50), Is.EqualTo(50).Within(1e-9));
            Assert.That(_scaling.Scale(100, 0, 50), Is.EqualTo(0));
        }

        [Test]
        public void NoReferenceCapitalLeavesCapacityUnscaled()
        {
            Assert.That(_scaling.Scale(100, 500, 0), Is.EqualTo(100));
        }
    }
}
