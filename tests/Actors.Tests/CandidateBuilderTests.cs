using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Actors;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class CandidateBuilderTests
    {
        private static readonly Stance Democratic = new Stance(0.0, 1.0);
        private static readonly Stance Authoritarian = new Stance(1.0, 1.0);
        private static readonly Stance Reformist = new Stance(0.0, 0.5);

        [Test]
        public void KeepIsAlwaysTheFirstCandidate()
        {
            var all = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Democratic);
            Assert.That(all[0], Is.SameAs(Candidate.Keep));
        }

        [Test]
        public void EachLeverGivesAStepUpAndDownInsideItsRange()
        {
            var all = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Democratic);
            Assert.That(all.Select(item => Name(item)), Does.Contain("pajak_penghasilan/1"));
            Candidate down = all.Single(item => Name(item) == "pajak_penghasilan/-1");
            Assert.That(down.Edit.Changes[ActorFixture.Tax], Is.EqualTo(0));
        }

        [Test]
        public void ALeverAtItsBoundOffersOnlyTheOtherDirection()
        {
            var current = ActorFixture.Current();
            current[ActorFixture.Welfare] = 0;
            var all = CandidateBuilder.Build(ActorFixture.Policy(), current, false, Democratic);
            Assert.That(all.Select(item => Name(item)), Does.Not.Contain("anggaran_welfare/-1"));
            Assert.That(all.Select(item => Name(item)), Does.Contain("anggaran_welfare/1"));
        }

        [Test]
        public void CrisisOptionsAppearOnlyDuringACrisis()
        {
            var calm = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Democratic);
            var crisis = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), true, Democratic);
            Assert.That(calm.Select(item => Name(item)), Does.Not.Contain("gagal_bayar/0"));
            Assert.That(crisis.Select(item => Name(item)), Does.Contain("gagal_bayar/0").And.Contain("penghematan/0"));
        }

        [Test]
        public void AusterityDropsEveryBudgetLeverToTheLevelAtOrBelowTheScaledValueAndNothingElse()
        {
            var crisis = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), true, Democratic);
            IReadOnlyDictionary<string, int> changes = crisis
                .Single(item => Name(item) == "penghematan/0")
                .Edit.Changes;
            Assert.That(changes.Keys, Is.EquivalentTo(new[] { ActorFixture.Welfare }));
            Assert.That(changes[ActorFixture.Welfare], Is.EqualTo(0));
        }

        [Test]
        public void DefaultCarriesDebtReliefAndNoBudgetChange()
        {
            var crisis = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), true, Democratic);
            PolicyEdit edit = crisis.Single(item => Name(item) == "gagal_bayar/0").Edit;
            Assert.That(edit.Relief!.DebtCut, Is.EqualTo(0.9));
            Assert.That(edit.Changes, Is.Empty);
        }

        [Test]
        public void DelayAndCostFollowTheStateDirectionAndOnlyDelayedLeversWait()
        {
            var open = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Democratic);
            var closed = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Authoritarian);
            Assert.That(Delay(open, "pajak_penghasilan/1"), Is.EqualTo(24));
            Assert.That(Delay(closed, "pajak_penghasilan/1"), Is.EqualTo(4));
            Assert.That(Delay(open, "anggaran_welfare/1"), Is.EqualTo(0));
            Assert.That(Cost(open, "pajak_penghasilan/1"), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(Cost(closed, "pajak_penghasilan/1"), Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void AFasterLeaderShortensTheTransition()
        {
            var fast = CandidateBuilder.Build(ActorFixture.Policy(), ActorFixture.Current(), false, Reformist);
            Assert.That(Delay(fast, "pajak_penghasilan/1"), Is.EqualTo(12));
        }

        private static string Name(Candidate item)
        {
            return item.Label.Subject + "/" + item.Label.Direction.ToString("0", CultureInfo.InvariantCulture);
        }

        private static int Delay(IEnumerable<Candidate> all, string name)
        {
            return all.Single(item => Name(item) == name).DelayMonths;
        }

        private static double Cost(IEnumerable<Candidate> all, string name)
        {
            return all.Single(item => Name(item) == name).Cost;
        }
    }
}
