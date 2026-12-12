using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CandidateScreenTests
    {
        [Test]
        public void ASanctionAgainstACountryOutsideThePlanIsDropped()
        {
            var all = new List<Candidate> { Candidate.Keep };
            all.AddRange(new[] { Step("tax:income"), Step("sanction:near"), Step("sanction:far") });
            IReadOnlyList<Candidate> kept = CandidateScreen.Apply(all, Plan(2000), 10);
            Assert.That(kept.Select(item => item.Label.Subject), Does.Not.Contain("sanction:far"));
            Assert.That(kept, Has.Count.EqualTo(3));
        }

        [Test]
        public void TheCapKeepsKeepFirstAndRotatesTheWindowEachTurn()
        {
            var all = new List<Candidate> { Candidate.Keep };
            all.AddRange(Enumerable.Range(0, 6).Select(index => Step("tax:level" + index)));
            IReadOnlyList<Candidate> first = CandidateScreen.Apply(all, Plan(2000), 2);
            IReadOnlyList<Candidate> second = CandidateScreen.Apply(all, Plan(2001), 2);
            Assert.That(first[0], Is.SameAs(Candidate.Keep));
            Assert.That(first, Has.Count.EqualTo(3));
            Assert.That(Subjects(first), Is.Not.EqualTo(Subjects(second)));
        }

        private static List<string> Subjects(IReadOnlyList<Candidate> list)
        {
            return list.Skip(1).Select(item => item.Label.Subject).ToList();
        }

        private static Candidate Step(string target)
        {
            var changes = new Dictionary<string, int> { { target, 1 } };
            var label = new CandidateLabel(CandidateKind.Step, target, 1.0, new List<LeverMove>());
            return new Candidate(label, new PolicyEdit(changes, null), 1.0, 0);
        }

        private static ForecastPlan Plan(int year)
        {
            return new ForecastPlan(new StreamKey(1, year, 0), 4, new HashSet<string> { "near" });
        }
    }
}
