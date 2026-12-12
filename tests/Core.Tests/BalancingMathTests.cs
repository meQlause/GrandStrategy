using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class BalancingMathTests
    {
        [Test]
        public void NarrowingPowerGapTriggersAndSharpensRivalryRelationPenalty()
        {
            BalancingRules rules = Rules();
            double far = BalancingMath.RivalryPenalty(rules, 0.85, 0.55);
            double close = BalancingMath.RivalryPenalty(rules, 0.85, 0.75);
            double neck = BalancingMath.RivalryPenalty(rules, 0.85, 0.82);

            Assert.That(far, Is.EqualTo(0.0));
            Assert.That(close, Is.LessThan(0.0));
            Assert.That(neck, Is.LessThan(close));
            Assert.That(BalancingMath.RivalryPenalty(rules, 0.60, 0.55), Is.EqualTo(0.0));
            Assert.That(BalancingMath.RivalryPenalty(BalancingRules.None, 0.85, 0.82), Is.EqualTo(0.0));
        }

        [Test]
        public void ThreatAndAllianceBalanceScaleDeterministicallyWithPowerGap()
        {
            BalancingRules rules = Rules();
            double lowThreat = BalancingMath.ThreatScore(rules, 0.80, 0.60);
            double highThreat = BalancingMath.ThreatScore(rules, 0.85, 0.35);

            Assert.That(BalancingMath.ThreatScore(rules, 0.65, 0.30), Is.EqualTo(0.0));
            Assert.That(lowThreat, Is.GreaterThan(0.0));
            Assert.That(highThreat, Is.GreaterThan(lowThreat));

            double weakAlly = BalancingMath.AllianceSecurityGain(rules, highThreat, 0.30);
            double strongAlly = BalancingMath.AllianceSecurityGain(rules, highThreat, 0.65);

            Assert.That(weakAlly, Is.GreaterThan(0.0));
            Assert.That(strongAlly, Is.GreaterThan(weakAlly));
            Assert.That(BalancingMath.AllianceSecurityGain(BalancingRules.None, highThreat, 0.65), Is.EqualTo(0.0));
        }

        private static BalancingRules Rules()
        {
            return new BalancingRules(0.70, 0.45, 0.20, 0.03).WithWeights(1.2, 1.0);
        }
    }
}
