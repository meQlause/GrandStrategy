using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class GradedRuleTests
    {
        [TestCase(0.8, 0.0)]
        [TestCase(0.5, 0.0)]
        [TestCase(0.3, 0.5)]
        [TestCase(0.1, 1.0)]
        [TestCase(0.0, 1.0)]
        public void SeverityGrowsLinearlyBetweenThresholdAndFloor(double value, double expected)
        {
            Assert.That(new GradedBand(0.5, 0.1).Severity(value), Is.EqualTo(expected).Within(1e-9));
        }

        [Test]
        public void ProductivityMultiplierInterpolatesToTheMinimum()
        {
            var rule = new ProductivityRule("m", new GradedBand(0.5, 0.1), new List<string>(), 0.4);
            Assert.That(rule.Multiplier(0.3), Is.EqualTo(0.7).Within(1e-9));
            Assert.That(rule.Multiplier(0.0), Is.EqualTo(0.4).Within(1e-9));
        }

        [Test]
        public void EmigrationRateScalesWithSeverity()
        {
            var rule = new EmigrationRule("m", new GradedBand(0.5, 0.1), 0.04);
            Assert.That(rule.Rate(0.3), Is.EqualTo(0.02).Within(1e-9));
        }
    }
}
