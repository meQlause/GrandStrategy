using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class MobilizationTests
    {
        [Test]
        public void RaisingTheLevelDrawsWorkersIntoTroops()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.People, 1000.0);
            var pool = new RecruitPool(WarFixture.People, 1.0);
            double moved = MobilizationRule.Adjust(ledger, pool, WarFixture.Rules(), 1);
            Assert.That(moved, Is.EqualTo(50.0).Within(1e-9));
            Assert.That(ledger.Get(WarFixture.People), Is.EqualTo(950.0).Within(1e-9));
            Assert.That(ledger.Get(WarFixture.Troops), Is.EqualTo(50.0).Within(1e-9));
        }

        [Test]
        public void LoweringTheLevelReleasesTroopsBackToWork()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.People, 800.0);
            ledger.Add(WarFixture.Troops, 200.0);
            var pool = new RecruitPool(WarFixture.People, 1.0);
            double moved = MobilizationRule.Adjust(ledger, pool, WarFixture.Rules(), 0);
            Assert.That(moved, Is.EqualTo(-95.0).Within(1e-9));
            Assert.That(ledger.Get(WarFixture.Troops), Is.EqualTo(105.0).Within(1e-9));
            Assert.That(ledger.Get(WarFixture.People), Is.EqualTo(895.0).Within(1e-9));
        }

        [Test]
        public void ExhaustionGrowsWithLossesTimeAndOccupation()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.People, 1000.0);
            ExhaustionRules rules = WarFixture.Rules().Terms.Exhaustion;
            double added = ExhaustionRule.Accrue(ledger, rules, WarFixture.People, new WarStrain(10.0, 0.5, 2.0));
            Assert.That(added, Is.EqualTo(32.0).Within(1e-9));
            Assert.That(ledger.Get("tired"), Is.EqualTo(32.0).Within(1e-9));
        }

        [Test]
        public void SecurityFallsAsExhaustionRises()
        {
            ExhaustionRules rules = WarFixture.Rules().Terms.Exhaustion;
            Assert.That(rules.Security(0.0, 1000.0), Is.EqualTo(1.0));
            Assert.That(rules.Security(100.0, 1000.0), Is.EqualTo(0.5).Within(1e-9));
        }
    }
}
