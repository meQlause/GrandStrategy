using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class BattleRuleTests
    {
        [Test]
        public void EqualForcesOnEqualGroundDoNotMoveTheBalance()
        {
            BattleResult result = BattleRule.Resolve(new Clash(100.0, 100.0, 0.0, 0.0), Battle(), 1.0);
            Assert.That(result.BalanceShift, Is.EqualTo(0.0).Within(1e-9));
            Assert.That(result.LossesA, Is.EqualTo(result.LossesB).Within(1e-9));
        }

        [Test]
        public void TheStrongerSideGainsBalanceAndLosesLess()
        {
            BattleResult result = BattleRule.Resolve(new Clash(300.0, 100.0, 0.0, 0.0), Battle(), 1.0);
            Assert.That(result.BalanceShift, Is.EqualTo(0.05).Within(1e-9));
            Assert.That(result.LossesA, Is.LessThan(result.LossesB));
        }

        [Test]
        public void TerrainBluntsTheAttacker()
        {
            BattleResult open = BattleRule.Resolve(new Clash(200.0, 100.0, 0.0, 0.0), Battle(), 1.0);
            BattleResult hill = BattleRule.Resolve(new Clash(200.0, 100.0, 0.0, 0.5), Battle(), 1.0);
            Assert.That(hill.BalanceShift, Is.LessThan(open.BalanceShift));
        }

        [Test]
        public void AnEmptyClashChangesNothing()
        {
            BattleResult result = BattleRule.Resolve(new Clash(0.0, 0.0, 0.0, 0.0), Battle(), 1.0);
            Assert.That(result.BalanceShift, Is.EqualTo(0.0));
            Assert.That(result.LossesA, Is.EqualTo(0.0));
        }

        [Test]
        public void LongerIntervalsScaleTheEffect()
        {
            BattleResult week = BattleRule.Resolve(new Clash(300.0, 100.0, 0.0, 0.0), Battle(), 1.0);
            BattleResult month = BattleRule.Resolve(new Clash(300.0, 100.0, 0.0, 0.0), Battle(), 4.0);
            Assert.That(month.BalanceShift, Is.EqualTo(week.BalanceShift * 4.0).Within(1e-9));
        }

        private static BattleRules Battle()
        {
            return WarFixture.Rules().Combat.Battle;
        }
    }
}
