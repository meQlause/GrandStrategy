using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class LenderRuleTests
    {
        private static readonly TrustFormula Formula = new TrustFormula(1.0, 0.5, 0.5, 0.2);

        [Test]
        public void TrustFallsWithDebtToOutputAndRisesWithStability()
        {
            Assert.That(Formula.Target(0.0, 0.5), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(Formula.Target(0.6, 0.5), Is.EqualTo(0.4).Within(1e-9));
            Assert.That(Formula.Target(0.6, 0.9), Is.EqualTo(0.6).Within(1e-9));
            Assert.That(Formula.Target(5.0, 0.1), Is.EqualTo(0.0));
        }

        [Test]
        public void TrustMovesTowardTheTargetAtTheSmoothingRate()
        {
            Assert.That(Formula.Smooth(1.0, 0.0), Is.EqualTo(0.8).Within(1e-9));
        }

        [Test]
        public void InterestRateRisesAsTrustFalls()
        {
            var curve = new InterestCurve(0.03, 0.1);
            Assert.That(curve.Rate(1.0), Is.EqualTo(0.03).Within(1e-9));
            Assert.That(curve.Rate(0.0), Is.EqualTo(0.13).Within(1e-9));
            Assert.That(curve.Rate(0.4), Is.GreaterThan(curve.Rate(0.8)));
        }

        [Test]
        public void CrisisStartsBelowTheThresholdAndEndsOnlyAboveTheRecoveryLevel()
        {
            var band = new CrisisBand(0.3, 0.5);
            Assert.That(band.Next(0.35, false), Is.False);
            Assert.That(band.Next(0.25, false), Is.True);
            Assert.That(band.Next(0.4, true), Is.True);
            Assert.That(band.Next(0.55, true), Is.False);
        }
    }
}
