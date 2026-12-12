using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class LeaderDrawTests
    {
        private const int DrawsPerLeader = 5;
        private static readonly int[] Counts = { 1, 2 };

        [Test]
        public void TheSameSeedGivesTheSameLeader()
        {
            Leader first = Draw(new SeededRandom(7));
            Leader second = Draw(new SeededRandom(7));
            Assert.That(Ids(first), Is.EqualTo(Ids(second)));
            Assert.That(first.Agenda.GoalId, Is.EqualTo(second.Agenda.GoalId));
            Assert.That(first.TermEnd, Is.EqualTo(second.TermEnd));
        }

        [Test]
        public void EveryLeaderConsumesTheSameNumberOfDraws()
        {
            for (long seed = 0; seed < 20; seed++)
            {
                var used = new SeededRandom(seed);
                var counted = new SeededRandom(seed);
                Draw(used);
                for (int index = 0; index < DrawsPerLeader; index++)
                {
                    counted.NextBits();
                }

                Assert.That(used.NextBits(), Is.EqualTo(counted.NextBits()));
            }
        }

        [Test]
        public void LeadersHaveOneOrTwoDistinctTraitsAndATermInsideTheRange()
        {
            var counts = new HashSet<int>();
            for (long seed = 0; seed < 60; seed++)
            {
                Leader leader = Draw(new SeededRandom(seed));
                counts.Add(leader.Traits.Count);
                Assert.That(Ids(leader).Distinct().Count(), Is.EqualTo(leader.Traits.Count));
                Assert.That(leader.TermEnd, Is.InRange(2004, 2008));
            }

            Assert.That(counts, Is.EquivalentTo(Counts));
        }

        [Test]
        public void TheAgendaIsMetOnlyWhenTheMetricMovedFarEnoughInItsDirection()
        {
            Leader leader = ActorFixture.NewLeader(0.5);
            Assert.That(leader.IsAgendaMet(ActorFixture.Debt(0.39)), Is.True);
            Assert.That(leader.IsAgendaMet(ActorFixture.Debt(0.45)), Is.False);
            Assert.That(leader.IsAgendaMet(ActorFixture.Debt(0.7)), Is.False);
        }

        [Test]
        public void TheDelayScaleMultipliesAcrossTraits()
        {
            Leader leader = ActorFixture.NewLeader(0.5, ActorFixture.Trait("a", 0.5), ActorFixture.Trait("b", 0.5));
            Assert.That(leader.DelayScale, Is.EqualTo(0.25));
        }

        private static IEnumerable<string> Ids(Leader leader)
        {
            return leader.Traits.Select(trait => trait.TraitId);
        }

        private static Leader Draw(SeededRandom random)
        {
            var traits = new List<LeaderTrait>
            {
                ActorFixture.Trait("a", 1.0),
                ActorFixture.Trait("b", 1.0),
                ActorFixture.Trait("c", 1.0),
            };
            var agendas = new List<AgendaGoal> { ActorFixture.Agenda(), new AgendaGoal("lain", "x", 1.0, 0.1) };
            var rules = new LeaderRules(traits, agendas, new YearSpan(4, 8), 1.0);
            return LeaderDraw.Next(rules, random, ActorFixture.Start(0.5));
        }
    }
}
