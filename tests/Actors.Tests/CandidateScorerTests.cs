using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class CandidateScorerTests
    {
        private static readonly Outlook Keep = ActorFixture.Outlook(0.5, 0.5, 0.5, 0.2);

        [Test]
        public void AGainForTheGroupWithThePowerCountsMore()
        {
            Outlook workersGain = ActorFixture.Outlook(0.6, 0.5, 0.5, 0.2);
            double democratic = Total(workersGain, ActorFixture.Power(0.8, 0.2));
            double authoritarian = Total(workersGain, ActorFixture.Power(0.1, 0.9));
            Assert.That(democratic, Is.GreaterThan(authoritarian));
            Assert.That(democratic, Is.EqualTo(0.8 * 0.1).Within(1e-9));
        }

        [Test]
        public void RisksCountOnlyWhenTheMetricGetsWorse()
        {
            Outlook worse = ActorFixture.Outlook(0.5, 0.5, 0.5, 0.3);
            Outlook better = ActorFixture.Outlook(0.5, 0.5, 0.5, 0.1);
            Assert.That(Total(worse, ActorFixture.Power(0.5, 0.5)), Is.LessThan(0.0));
            Assert.That(Total(better, ActorFixture.Power(0.5, 0.5)), Is.EqualTo(0.05).Within(1e-9));
        }

        [Test]
        public void ThePoliticalCapitalCostIsSubtracted()
        {
            var scorer = Scorer(ActorFixture.Power(0.5, 0.5));
            double free = scorer.Score(ActorFixture.Move("free", 0.0), Keep, Keep).Total;
            double costly = scorer.Score(ActorFixture.Move("costly", 2.0), Keep, Keep).Total;
            Assert.That(free - costly, Is.EqualTo(0.02).Within(1e-9));
        }

        [Test]
        public void TheAgendaAddsWeightInItsOwnDirection()
        {
            Outlook lessDebt = ActorFixture.Outlook(0.5, 0.5, 0.5, 0.1);
            Scored scored = Scorer(ActorFixture.Power(0.5, 0.5)).Score(ActorFixture.Move("cut", 0.0), Keep, lessDebt);
            ScoreTerm agenda = scored.Terms.Single(term => term.Name == ActorKeys.DebtToOutput && term.Value > 0.0);
            Assert.That(agenda.Value, Is.EqualTo(0.5 * -1.0 * -0.1).Within(1e-9));
        }

        [Test]
        public void AssetsAreValuedOnTheStateAtTheEndOfTheHorizon()
        {
            var satisfaction = new Dictionary<string, double> { { "workers", 0.5 }, { "elite", 0.5 } };
            var mean = new Dictionary<string, double> { { SocietyKeys.Stability, 0.5 }, { "edu", 0.5 } };
            var final = new Dictionary<string, double>(mean) { { ActorKeys.DebtToOutput, 0.2 } };
            final["edu"] = 0.8;
            var grown = new Outlook(satisfaction, mean, final);
            Scored scored = Scorer(ActorFixture.Power(0.5, 0.5)).Score(ActorFixture.Move("build", 0.0), Keep, grown);
            Assert.That(scored.Terms.Single(term => term.Name == "edu").Value, Is.EqualTo(2.0 * 0.3).Within(1e-9));
        }

        [Test]
        public void ALeaderBiasScalesTheTermItNames()
        {
            var bias = new Dictionary<string, double> { { "edu", 2.0 } };
            var trait = new LeaderTrait("teknokrat", new List<Modifier>(), 1.0, bias);
            var leader = ActorFixture.NewLeader(0.2, trait);
            var standing = new Standing(ActorFixture.Power(0.5, 0.5), leader, 2002, 1.0);
            var context = new DecisionContext(new[] { Candidate.Keep }, standing, null!, 10.0);
            var scorer = new CandidateScorer(ActorFixture.Scoring(0.001), context);
            Outlook grown = ActorFixture.WithEdu(Keep, 0.7);
            Scored scored = scorer.Score(ActorFixture.Move("build", 0.0), Keep, grown);
            double value = scored.Terms.Single(term => term.Name == "edu").Value;
            Assert.That(value, Is.EqualTo(2.0 * 2.0 * 0.2).Within(1e-9));
        }

        [Test]
        public void ADrainedPotMakesTheSameMoveCostMore()
        {
            var empty = new Standing(ActorFixture.Power(0.5, 0.5), ActorFixture.NewLeader(0.2), 2002, 0.0);
            var context = new DecisionContext(new[] { Candidate.Keep }, empty, null!, 10.0);
            var scorer = new CandidateScorer(ActorFixture.Scoring(0.001), context);
            double drained = scorer.Score(ActorFixture.Move("costly", 2.0), Keep, Keep).Total;
            double full = Scorer(ActorFixture.Power(0.5, 0.5))
                .Score(ActorFixture.Move("costly", 2.0), Keep, Keep)
                .Total;
            Assert.That(drained, Is.EqualTo(-0.01 * 2.0 * 5.0).Within(1e-9));
            Assert.That(drained, Is.LessThan(full));
        }

        [Test]
        public void TheReasonNamesTheLargestTermsWithTheirChange()
        {
            Outlook lessDebt = ActorFixture.Outlook(0.5, 0.5, 0.49, 0.1);
            Scored scored = Scorer(ActorFixture.Power(0.5, 0.5)).Score(ActorFixture.Move("cut", 0.0), Keep, lessDebt);
            string[] names = scored.Leading().Select(term => term.Name).ToArray();
            Assert.That(names, Is.EqualTo(new[] { ActorKeys.DebtToOutput, SocietyKeys.Stability }));
            Assert.That(scored.Leading()[0].Delta, Is.EqualTo(-0.1).Within(1e-9));
        }

        private static double Total(Outlook other, System.Collections.Generic.Dictionary<string, double> power)
        {
            return Scorer(power).Score(ActorFixture.Move("move", 0.0), Keep, other).Total;
        }

        private static CandidateScorer Scorer(System.Collections.Generic.Dictionary<string, double> power)
        {
            var standing = new Standing(power, ActorFixture.NewLeader(0.2), 2002, 1.0);
            var context = new DecisionContext(new[] { Candidate.Keep }, standing, null!, 10.0);
            return new CandidateScorer(ActorFixture.Scoring(0.001), context);
        }
    }
}
