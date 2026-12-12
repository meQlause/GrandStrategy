using System.Collections.Generic;
using GS.Core;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class PriceMoveTests
    {
        private static readonly double[] Months = { 1.0, 3.0, 6.0 };
        private static readonly WorldPriceRule Rule = new WorldPriceRule(0.8, 0.5, 0.4, 3.0);

        [Test]
        public void ShortageRaisesAndSurplusLowersTheWorldPrice()
        {
            Assert.That(PriceMove.World(Rule, 1.0, 1.0, 0.5), Is.GreaterThan(1.0));
            Assert.That(PriceMove.World(Rule, 1.0, 1.0, -0.5), Is.LessThan(1.0));
        }

        [Test]
        public void ThePriceMovesOnlyPartOfTheWayEachMonth()
        {
            double target = 1.0 * System.Math.Exp(0.8 * 0.5);
            double next = PriceMove.World(Rule, 1.0, 1.0, 0.5);
            Assert.That(next, Is.EqualTo(1.0 + (0.5 * (target - 1.0))).Within(1e-9));
        }

        [Test]
        public void ThePriceStaysWithinTheFloorAndCeiling()
        {
            Assert.That(PriceMove.World(new WorldPriceRule(50.0, 1.0, 0.4, 3.0), 1.0, 1.0, 1.0), Is.EqualTo(3.0));
            Assert.That(PriceMove.World(new WorldPriceRule(50.0, 1.0, 0.4, 3.0), 1.0, 1.0, -1.0), Is.EqualTo(0.4));
        }

        [Test]
        public void LocalScarcityOnlyBitesBelowTheReferenceCoverAndIsCapped()
        {
            var rule = new ScarcityRule(0.3, 1.0, 3.0);
            Assert.That(PriceMove.Scarcity(rule, 1.0), Is.EqualTo(1.0));
            Assert.That(PriceMove.Scarcity(rule, 0.15), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(PriceMove.Scarcity(rule, 0.0), Is.EqualTo(3.0));
        }

        [Test]
        public void ReserveLevelsMapToMonthsOfDemand()
        {
            var rules = new ReserveRules(Months, 0.5, 1.0, new Dictionary<string, double>());
            Assert.That(ReserveLevel.Months(rules, 0.0), Is.EqualTo(1.0));
            Assert.That(ReserveLevel.Months(rules, 0.5), Is.EqualTo(3.0));
            Assert.That(ReserveLevel.Months(rules, 1.0), Is.EqualTo(6.0));
        }
    }
}
