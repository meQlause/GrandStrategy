using System.Linq;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class PowerRuleTests
    {
        private static readonly GS.Core.GroupDefinition[] Groups = { TestRules.Workers, TestRules.Elite };

        [Test]
        public void WeightsSumToOne()
        {
            var weights = PowerRule.Weights(Groups, TestRules.Profile(0.3));
            Assert.That(weights.Values.Sum(), Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void DemocraticEndFollowsHeadcount()
        {
            var weights = PowerRule.Weights(Groups, TestRules.Profile(0.0));
            Assert.That(weights["workers"], Is.EqualTo(0.8 / 0.9).Within(1e-9));
            Assert.That(weights["workers"], Is.GreaterThan(weights["elite"]));
        }

        [Test]
        public void AuthoritarianEndShiftsPowerToTheElite()
        {
            var democratic = PowerRule.Weights(Groups, TestRules.Profile(0.0));
            var authoritarian = PowerRule.Weights(Groups, TestRules.Profile(1.0));
            Assert.That(authoritarian["elite"], Is.GreaterThan(democratic["elite"]));
            Assert.That(authoritarian["workers"], Is.LessThan(democratic["workers"]));
            Assert.That(authoritarian["elite"], Is.GreaterThan(authoritarian["workers"]));
        }

        [Test]
        public void InterpolationIsLinearBetweenTheEnds()
        {
            Assert.That(TestRules.Workers.Power.PowerAt(0.5), Is.EqualTo(0.55).Within(1e-9));
        }
    }
}
