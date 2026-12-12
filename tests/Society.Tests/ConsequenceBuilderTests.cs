using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class ConsequenceBuilderTests
    {
        [Test]
        public void NoPenaltyAtOrAboveThreshold()
        {
            Modifier modifier = Build(0.5, 0.9).Single(item => item.TargetRecipeId == "farm");
            Assert.That(modifier.Multiplier, Is.EqualTo(1.0));
        }

        [Test]
        public void PenaltyGrowsGraduallyBelowThreshold()
        {
            double mild = Build(0.4, 0.9).Single(item => item.TargetRecipeId == "farm").Multiplier;
            double harsh = Build(0.2, 0.9).Single(item => item.TargetRecipeId == "farm").Multiplier;
            Assert.That(mild, Is.EqualTo(0.9).Within(1e-9));
            Assert.That(harsh, Is.LessThan(mild));
        }

        [Test]
        public void PenaltyIsCappedAtTheFloor()
        {
            Modifier modifier = Build(0.0, 0.9).Single(item => item.TargetRecipeId == "farm");
            Assert.That(modifier.Multiplier, Is.EqualTo(0.6).Within(1e-9));
        }

        [Test]
        public void EliteDissatisfactionHitsOnlyInvestment()
        {
            Modifier modifier = Build(0.9, 0.1).Single(item => item.TargetRecipeId == "invest");
            Assert.That(modifier.Multiplier, Is.EqualTo(0.2).Within(1e-9));
            Assert.That(Build(0.9, 0.1).Single(item => item.TargetRecipeId == "farm").Multiplier, Is.EqualTo(1.0));
        }

        [Test]
        public void EmigrationRateRisesWithWorkerDissatisfaction()
        {
            ConsequenceRules rules = TestRules.Rules().Consequences;
            double content = ConsequenceBuilder.EmigrationRate(rules, Metrics(0.9, 0.9, 0.9));
            double unhappy = ConsequenceBuilder.EmigrationRate(rules, Metrics(0.9, 0.2, 0.9));
            Assert.That(content, Is.EqualTo(0.0));
            Assert.That(unhappy, Is.EqualTo(0.05).Within(1e-9));
        }

        [Test]
        public void CapitalFlightGrowsOnlyWhenTheEliteIsDissatisfied()
        {
            var rule = new EmigrationRule("elite", new GradedBand(0.5, 0.1), 0.2);
            Assert.That(ConsequenceBuilder.Rate(rule, Metrics(0.9, 0.9, 0.9)), Is.EqualTo(0.0));
            Assert.That(ConsequenceBuilder.Rate(rule, Metrics(0.9, 0.9, 0.1)), Is.EqualTo(0.2).Within(1e-9));
        }

        private static Dictionary<string, double> Metrics(double stability, double workers, double elite)
        {
            return new Dictionary<string, double>
            {
                { SocietyKeys.Stability, stability },
                { "workers", workers },
                { "elite", elite },
            };
        }

        private static List<Modifier> Build(double stability, double elite)
        {
            return ConsequenceBuilder.Build(TestRules.Rules().Consequences, Metrics(stability, 0.9, elite));
        }
    }
}
