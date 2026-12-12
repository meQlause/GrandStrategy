using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class PackageBuilderTests
    {
        private static readonly PackageRules Rules = new PackageRules(0.5, 1);

        [Test]
        public void PairsJoinARevenueMoveAndASpendingMoveInTheSameDirection()
        {
            var singles = new List<Ranked>
            {
                Single("pajak", "revenue", 1.0, 0.2),
                Single("belanja", "spending", 1.0, 0.1),
                Single("pajak", "revenue", -1.0, 0.0),
                Single("belanja", "spending", -1.0, 0.0),
            };
            IReadOnlyList<Candidate> pairs = PackageBuilder.Pairs(singles, new PackageRules(0.5, 3));
            Assert.That(pairs.Count, Is.EqualTo(2));
            Assert.That(pairs.All(pair => pair.Label.Kind == CandidateKind.Package), Is.True);
            Assert.That(pairs.All(pair => pair.Label.Moves.Count == 2), Is.True);
        }

        [Test]
        public void OnlyTheBestRankedMovesPerSideArePairedWhenTheWidthIsSmall()
        {
            var singles = new List<Ranked>
            {
                Single("pajak_a", "revenue", 1.0, 0.5),
                Single("pajak_b", "revenue", 1.0, 0.1),
                Single("belanja_a", "spending", 1.0, 0.3),
                Single("belanja_b", "spending", 1.0, 0.2),
            };
            IReadOnlyList<Candidate> pairs = PackageBuilder.Pairs(singles, Rules);
            Assert.That(pairs.Count, Is.EqualTo(1));
            Assert.That(pairs[0].Label.Subject, Is.EqualTo("pajak_a + belanja_a"));
        }

        [Test]
        public void ThePackageCostIsTheDiscountedSumAndTheDelayTheLongest()
        {
            var singles = new List<Ranked>
            {
                Priced(Single("pajak", "revenue", 1.0, 0.0), 1.0, 12),
                Priced(Single("belanja", "spending", 1.0, 0.0), 0.5, 3),
            };
            Candidate pair = PackageBuilder.Pairs(singles, Rules)[0];
            Assert.That(pair.Cost, Is.EqualTo(0.75).Within(1e-9));
            Assert.That(pair.DelayMonths, Is.EqualTo(12));
        }

        [Test]
        public void ExtensionsNeverRepeatALeverAlreadyInThePackage()
        {
            var singles = new List<Ranked>
            {
                Single("pajak", "revenue", 1.0, 0.9),
                Single("belanja", "spending", 1.0, 0.5),
                Single("tarif", "revenue", 1.0, 0.1),
            };
            Candidate best = singles[0].Candidate;
            IReadOnlyList<Candidate> more = PackageBuilder.Extensions(best, singles, new PackageRules(0.9, 5));
            Assert.That(more.Count, Is.EqualTo(2));
            var moves = more.SelectMany(item => item.Label.Moves);
            Assert.That(moves.Count(move => move.LeverId == "pajak"), Is.EqualTo(2));
        }

        [Test]
        public void CrisisOptionsAreNotConvertedIntoPolicyPackages()
        {
            var label = new CandidateLabel(CandidateKind.Crisis, "relief", 0.0, new List<LeverMove>());
            var crisis = new Candidate(label, new PolicyEdit(new Dictionary<string, int>(), null), 1.0, 0);
            Assert.That(PackageBuilder.Extensions(crisis, new List<Ranked>(), Rules), Is.Empty);
        }

        [Test]
        public void MovesWithoutARoleAreNeverPaired()
        {
            var singles = new List<Ranked> { Single("a", string.Empty, 1.0, 1.0), Single("b", string.Empty, 1.0, 1.0) };
            Assert.That(PackageBuilder.Pairs(singles, Rules), Is.Empty);
        }

        private static Ranked Single(string id, string role, double direction, double score)
        {
            var move = new LeverMove(id, role, "a", "b");
            var label = new CandidateLabel(CandidateKind.Step, id, direction, new[] { move });
            var changes = new Dictionary<string, int> { { "target:" + id, (int)direction } };
            return new Ranked(new Candidate(label, new PolicyEdit(changes, null), 1.0, 0), score);
        }

        private static Ranked Priced(Ranked source, double cost, int delay)
        {
            Candidate item = source.Candidate;
            return new Ranked(new Candidate(item.Label, item.Edit, cost, delay), source.Score);
        }
    }
}
