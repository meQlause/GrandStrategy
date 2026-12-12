using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class CapitalGateTests
    {
        [Test]
        public void ACrisisOptionDearerThanThePoolIsKeptAndCappedAtThePool()
        {
            IReadOnlyList<Candidate> kept = CapitalGate.Within(Candidates(), 1.5);
            Candidate crisis = kept.Single(item => item.Label.Kind == CandidateKind.Crisis);
            Assert.That(crisis.Cost, Is.EqualTo(1.5));
        }

        [Test]
        public void AnOrdinaryStepDearerThanThePoolIsDropped()
        {
            IReadOnlyList<Candidate> kept = CapitalGate.Within(Candidates(), 1.5);
            Assert.That(kept.Select(item => item.Label.Kind), Does.Not.Contain(CandidateKind.Step));
            Assert.That(kept, Has.Count.EqualTo(2));
        }

        private static List<Candidate> Candidates()
        {
            var edit = new PolicyEdit(new Dictionary<string, int>(), null);
            return new List<Candidate>
            {
                Candidate.Keep,
                new Candidate(new CandidateLabel(CandidateKind.Step, "tax", 1.0, new List<LeverMove>()), edit, 2.0, 0),
                new Candidate(new CandidateLabel(CandidateKind.Crisis, "x", 0.0, new List<LeverMove>()), edit, 5.0, 0),
            };
        }
    }
}
