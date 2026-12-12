using System.Collections.Generic;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class SatisfactionRuleTests
    {
        [Test]
        public void FulfilmentIsTheWeightedAverageOfLevels()
        {
            var levels = new Dictionary<string, double> { { "food", 1.0 }, { "jobs", 0.0 } };
            var weights = new Dictionary<string, double> { { "food", 3 }, { "jobs", 1 } };
            Assert.That(SatisfactionRule.Fulfilment(weights, levels), Is.EqualTo(0.75).Within(1e-9));
        }

        [Test]
        public void MeetingExpectationGivesTheNeutralMix()
        {
            double value = SatisfactionRule.Satisfaction(0.8, 0.8, TestRules.Tuning);
            Assert.That(value, Is.EqualTo((0.5 * 0.8) + (0.5 * 0.5)).Within(1e-9));
        }

        [Test]
        public void HigherExpectationLowersSatisfactionForTheSameFulfilment()
        {
            double modest = SatisfactionRule.Satisfaction(0.8, 0.5, TestRules.Tuning);
            double spoiled = SatisfactionRule.Satisfaction(0.8, 0.9, TestRules.Tuning);
            Assert.That(spoiled, Is.LessThan(modest));
        }

        [Test]
        public void FulfilmentIgnoresTheLivingStandardNeed()
        {
            var levels = new Dictionary<string, double> { { "food", 0.5 }, { SocietyKeys.LivingStandard, 9.0 } };
            var weights = new Dictionary<string, double> { { "food", 1 }, { SocietyKeys.LivingStandard, 3 } };
            Assert.That(SatisfactionRule.Fulfilment(weights, levels), Is.EqualTo(0.5).Within(1e-9));
            Assert.That(SatisfactionRule.StandardShare(weights), Is.EqualTo(0.75).Within(1e-9));
        }

        [Test]
        public void LivingStandardAtExpectationIsNeutralAndAboveItKeepsRising()
        {
            double even = SatisfactionRule.Standard(2.0, 2.0, TestRules.Tuning);
            double better = SatisfactionRule.Standard(4.0, 2.0, TestRules.Tuning);
            double best = SatisfactionRule.Standard(8.0, 2.0, TestRules.Tuning);
            Assert.That(better, Is.GreaterThan(even));
            Assert.That(best, Is.GreaterThan(better));
            Assert.That(best, Is.LessThan(1.0));
        }

        [Test]
        public void LivingStandardBelowExpectationLowersSatisfaction()
        {
            double even = SatisfactionRule.Standard(2.0, 2.0, TestRules.Tuning);
            double worse = SatisfactionRule.Standard(1.0, 2.0, TestRules.Tuning);
            Assert.That(worse, Is.LessThan(even));
        }

        [Test]
        public void AHigherExpectationLowersTheSameLivingStandard()
        {
            double modest = SatisfactionRule.Standard(3.0, 1.5, TestRules.Tuning);
            double spoiled = SatisfactionRule.Standard(3.0, 6.0, TestRules.Tuning);
            Assert.That(spoiled, Is.LessThan(modest));
        }

        [Test]
        public void ShortSubsistenceFloorsTheLivingStandardPart()
        {
            GroupDefinition group = StandardGroup();
            var fed = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.LivingStandard, 4.0 } };
            var hungry = new Dictionary<string, double> { { "food", 0.2 }, { SocietyKeys.LivingStandard, 4.0 } };
            double full = SatisfactionRule.StandardPart(group, fed, group.InitialAspiration, TestRules.Tuning);
            double hungryPart = SatisfactionRule.StandardPart(group, hungry, group.InitialAspiration, TestRules.Tuning);
            Assert.That(hungryPart, Is.EqualTo(full * 0.2).Within(1e-9));
        }

        [Test]
        public void OverallSatisfactionRisesWithLivingStandardEvenWhenSubsistenceIsMet()
        {
            GroupDefinition group = StandardGroup();
            var modest = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.LivingStandard, 2.0 } };
            var rich = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.LivingStandard, 5.0 } };
            double low = SatisfactionRule.Overall(group, modest, group.InitialAspiration, TestRules.Tuning);
            double high = SatisfactionRule.Overall(group, rich, group.InitialAspiration, TestRules.Tuning);
            Assert.That(high, Is.GreaterThan(low + 0.05));
        }

        [Test]
        public void StandardExpectationDriftsTowardTheLevelAtItsOwnRate()
        {
            GroupDefinition group = StandardGroup();
            var levels = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.LivingStandard, 6.0 } };
            Aspiration next = SatisfactionRule.Adapt(group, levels, new Aspiration(0.6, 2.0), TestRules.Tuning);
            Assert.That(next.Standard, Is.EqualTo(2.0 + (0.05 * 4.0)).Within(1e-9));
        }

        [Test]
        public void SatisfactionStaysWithinZeroAndOne()
        {
            Assert.That(SatisfactionRule.Satisfaction(1.0, 0.0, TestRules.Tuning), Is.EqualTo(1.0));
            Assert.That(SatisfactionRule.Satisfaction(0.0, 1.0, TestRules.Tuning), Is.EqualTo(0.0));
        }

        [Test]
        public void ExpectationDriftsTowardFulfilmentAtTheGivenRate()
        {
            Assert.That(SatisfactionRule.Drift(0.5, 1.0, 0.1), Is.EqualTo(0.55).Within(1e-9));
            Assert.That(SatisfactionRule.Drift(0.9, 0.5, 0.0), Is.EqualTo(0.9));
        }

        [Test]
        public void LongProsperityMakesTheSameConditionsSatisfyLess()
        {
            double expectation = 0.5;
            double before = SatisfactionRule.Satisfaction(0.8, expectation, TestRules.Tuning);
            for (int year = 0; year < 100; year++)
            {
                expectation = SatisfactionRule.Drift(expectation, 0.95, 0.1);
            }

            double after = SatisfactionRule.Satisfaction(0.8, expectation, TestRules.Tuning);
            Assert.That(after, Is.LessThan(before));
        }

        private static GroupDefinition StandardGroup()
        {
            var needs = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.LivingStandard, 1.0 } };
            return new GroupDefinition("grp", needs, new PowerEnds(1.0, 1.0), new Aspiration(0.6, 2.0));
        }
    }
}
