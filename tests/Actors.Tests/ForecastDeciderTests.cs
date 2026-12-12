using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class ForecastDeciderTests
    {
        [Test]
        public void PicksTheBestCandidateAboveTheMargin()
        {
            Verdict verdict = Decide(0.001, new[] { Calm(), Lift(0.55), Lift(0.6) });
            Assert.That(verdict.Chosen.Label.Subject, Is.EqualTo("naik 2"));
            Assert.That(verdict.Reasons.Select(term => term.Name), Does.Contain(SocietyKeys.Stability));
        }

        [Test]
        public void KeepsEverythingWhenNoCandidateBeatsTheMargin()
        {
            Verdict verdict = Decide(0.5, new[] { Calm(), Lift(0.55), Lift(0.6) });
            Assert.That(verdict.Chosen, Is.SameAs(Candidate.Keep));
        }

        [Test]
        public void AnExpensiveCandidateLosesToACheapOneWithTheSameEffect()
        {
            var forecaster = new FixedForecaster(new[] { Calm(), Lift(0.6), Lift(0.6) });
            var moves = new List<Candidate>
            {
                Candidate.Keep,
                ActorFixture.Move("mahal", 5.0),
                ActorFixture.Move("murah", 0.5),
            };
            var context = ActorFixture.Context(moves, forecaster);
            var decider = new ForecastDecider(ActorFixture.Scoring(0.001), ActorFixture.Packages);
            Assert.That(decider.Decide(context).Chosen.Label.Subject, Is.EqualTo("murah"));
        }

        [Test]
        public void MustChoosePicksBestOptionEvenWhenAllScoreBelowZero()
        {
            var moves = new List<Candidate>
            {
                Candidate.Keep,
                ActorFixture.Move("rugi_besar", 0.0),
                ActorFixture.Move("rugi_kecil", 0.0),
            };
            var forecaster = new FixedForecaster(new[] { Calm(), Lift(0.3), Lift(0.45) });
            DecisionContext context = ActorFixture.Context(moves, forecaster).WithMustChoose();
            Verdict verdict = new ForecastDecider(ActorFixture.Scoring(0.001), ActorFixture.Packages).Decide(context);
            Assert.That(verdict.Chosen.Label.Subject, Is.EqualTo("rugi_kecil"));
        }

        private static Outlook Calm()
        {
            return ActorFixture.Outlook(0.5, 0.5, 0.5, 0.2);
        }

        private static Outlook Lift(double stability)
        {
            return ActorFixture.Outlook(0.5, 0.5, stability, 0.2);
        }

        private static Verdict Decide(double margin, Outlook[] outlooks)
        {
            var moves = new List<Candidate>
            {
                Candidate.Keep,
                ActorFixture.Move("naik 1", 0.0),
                ActorFixture.Move("naik 2", 0.0),
            };
            var forecaster = new FixedForecaster(outlooks);
            var context = ActorFixture.Context(moves, forecaster);
            return new ForecastDecider(ActorFixture.Scoring(margin), ActorFixture.Packages).Decide(context);
        }

        private sealed class FixedForecaster : IForecaster
        {
            private readonly Outlook[] _outlooks;

            public FixedForecaster(Outlook[] outlooks)
            {
                _outlooks = outlooks;
            }

            public IReadOnlyList<Outlook> Forecast(IReadOnlyList<Candidate> candidates)
            {
                return _outlooks.Take(candidates.Count).ToList();
            }
        }
    }
}
