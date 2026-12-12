using System.Collections.Generic;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class StabilityRuleTests
    {
        [Test]
        public void TargetIsPowerWeightedSatisfaction()
        {
            var power = new Dictionary<string, double> { { "workers", 0.75 }, { "elite", 0.25 } };
            var satisfaction = new Dictionary<string, double> { { "workers", 0.4 }, { "elite", 0.8 } };
            Assert.That(StabilityRule.Target(power, satisfaction), Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void SmoothingMovesPartWayToTheTarget()
        {
            Assert.That(StabilityRule.Smooth(0.8, 0.4, 0.25), Is.EqualTo(0.7).Within(1e-9));
            Assert.That(StabilityRule.Smooth(0.8, 0.4, 0.0), Is.EqualTo(0.8));
        }

        [Test]
        public void ExtremeCounterGrowsBelowThresholdAndResetsAbove()
        {
            Assert.That(StabilityRule.NextExtremeYears(4, 0.1, 0.2), Is.EqualTo(5));
            Assert.That(StabilityRule.NextExtremeYears(4, 0.3, 0.2), Is.EqualTo(0));
        }

        [TestCase(0.0, "low")]
        [TestCase(0.49, "low")]
        [TestCase(0.5, "high")]
        [TestCase(1.0, "high")]
        public void BandIsTheHighestMinimumReached(double stability, string expected)
        {
            Assert.That(BandRule.Find(TestRules.Rules().Reporting.Bands, stability), Is.EqualTo(expected));
        }
    }
}
