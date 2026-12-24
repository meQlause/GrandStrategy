using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CityStageTests
    {
        private static CityStageRules Rules => DollarFixture.Content().ProvinceLand.Stage;

        [Test]
        public void MoreKnowledgeNeverLowersTheStage()
        {
            CityStageRules rules = Rules;
            double last = -1.0;
            for (double knowledge = 0.0; knowledge < 2e6; knowledge = (knowledge * 1.3) + 100.0)
            {
                double stage = CityStage.Target(knowledge, 0, 1.0, rules);
                Assert.That(stage, Is.GreaterThanOrEqualTo(last));
                last = stage;
            }

            Assert.That(last, Is.EqualTo(rules.Knots[rules.Knots.Count - 1].Stage));
        }

        [Test]
        public void APoorProvinceStaysBehindARichOne()
        {
            CityStageRules rules = Rules;
            double poor = CityStage.Target(2e5, 0, 0.3, rules);
            double rich = CityStage.Target(2e5, 0, 0.95, rules);
            Assert.That(poor, Is.LessThan(rich * 0.5));
            Assert.That(CityStage.Target(1e6, 5, 0.0, rules), Is.EqualTo(rules.BuiltBase));
        }

        [Test]
        public void TheTopTechnologyAddsToTheStage()
        {
            CityStageRules rules = Rules;
            double before = CityStage.Target(3e5, rules.BonusTier - 1, 1.0, rules);
            double after = CityStage.Target(3e5, rules.BonusTier, 1.0, rules);
            Assert.That(after - before, Is.EqualTo(rules.BonusStage).Within(1e-9));
        }

        [Test]
        public void ACityChangesAtMostOnePaceEachYear()
        {
            CityStageRules rules = Rules;
            Assert.That(CityStage.Near(1.0, 5.0, rules) - 1.0, Is.EqualTo(rules.PaceUp).Within(1e-9));
            Assert.That(1.0 - CityStage.Near(1.0, 0.0, rules), Is.EqualTo(rules.PaceDown).Within(1e-9));
            Assert.That(CityStage.Near(1.0, 1.001, rules), Is.EqualTo(1.001).Within(1e-9));
        }

        [Test]
        public void ARichProvinceKeepsAModernCityWithoutNewKnowledge()
        {
            CityStageRules rules = Rules;
            Assert.That(CityStage.Target(0.0, 0, 0.95, rules), Is.GreaterThan(1.0));
            Assert.That(CityStage.Target(0.0, 0, 0.1, rules), Is.LessThan(0.5));
        }
    }
}
