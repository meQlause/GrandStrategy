using GS.Data;
using GS.Economy;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ArrearsRuleTests
    {
        private static readonly CollapseRules Rules = ContentLoader.Load(DataDirectory.Find()).Collapse!;

        [Test]
        public void AFrugalStateInCrisisStaysFarFromCollapse()
        {
            Assert.That(After(0.0, new PayStress(0.6, 0.1, 0.0, 1.0), 240), Is.LessThan(Rules.UnpaidArmy));
        }

        [Test]
        public void PromisesFarAboveRevenueLeadToTheEdge()
        {
            var lavish = new PayStress(2.6, 0.1, 0.0, 1.0);
            Assert.That(After(0.0, lavish, 24), Is.LessThan(Rules.RestlessRegions));
            Assert.That(After(0.0, lavish, 120), Is.GreaterThan(Rules.Breaking));
        }

        [Test]
        public void TheWorstCaseStillTakesYears()
        {
            var ruined = new PayStress(10.0, 0.0, 10.0, 1.0);
            Assert.That(After(0.0, ruined, 12), Is.LessThan(Rules.RestlessRegions));
        }

        [Test]
        public void PayingAgainHealsFasterThanDebtHurts()
        {
            Assert.That(After(1.0, PayStress.None, 12), Is.LessThan(Rules.RestlessRegions));
        }

        [TestCase(0.0, false, CollapseStage.Calm, CollapseStage.Calm)]
        [TestCase(0.36, false, CollapseStage.Calm, CollapseStage.UnpaidArmy)]
        [TestCase(0.32, false, CollapseStage.UnpaidArmy, CollapseStage.UnpaidArmy)]
        [TestCase(0.95, false, CollapseStage.UnpaidArmy, CollapseStage.RestlessRegions)]
        [TestCase(0.95, true, CollapseStage.RestlessRegions, CollapseStage.Breaking)]
        [TestCase(0.95, false, CollapseStage.Breaking, CollapseStage.RestlessRegions)]
        public void StagesFollowArrearsAndTheOtherConditions(
            double arrears,
            bool canBreak,
            CollapseStage before,
            CollapseStage after
        )
        {
            Assert.That(StageRule.Next(before, arrears, canBreak, Rules), Is.EqualTo(after));
        }

        private static double After(double arrears, PayStress stress, int months)
        {
            double level = arrears;
            for (int month = 0; month < months; month++)
            {
                level = ArrearsRule.Next(level, stress, Rules.Arrears);
            }

            return level;
        }
    }
}
