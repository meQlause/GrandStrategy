using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class RelationBookTests
    {
        private static readonly string[] Ids = { "alpha", "beta", "gamma" };

        [Test]
        public void StartsAtTheInitialValueOfEachOrderedPair()
        {
            var pairs = new Dictionary<string, RelationStart> { { "alpha>beta", new RelationStart(0.4, 0.0) } };
            RelationBook book = Book(new RelationStarts(pairs, new RelationStart(0.1, 0.1)));
            Assert.That(book.Get("alpha", "beta"), Is.EqualTo(0.4));
            Assert.That(book.Get("beta", "alpha"), Is.EqualTo(0.1));
        }

        [Test]
        public void SettleDriftsEachPairTowardItsBaselineAtTheDataRate()
        {
            var pairs = new Dictionary<string, RelationStart> { { "alpha>beta", new RelationStart(-0.8, 0.0) } };
            RelationBook book = Book(new RelationStarts(pairs, new RelationStart(0.0, 0.0)));
            book.Settle();
            Assert.That(book.Get("alpha", "beta"), Is.EqualTo(-0.72).Within(1e-9));
        }

        [Test]
        public void NudgeClampsWithinMinusOneAndOne()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            book.Nudge("alpha", "beta", new RelationCause(RelationKinds.Sanction, "beta", -5.0));
            Assert.That(book.Get("alpha", "beta"), Is.EqualTo(-1.0));
        }

        [Test]
        public void ReadNamesTheBandAndTheBiggestCauseOfLastYearsChange()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            book.Nudge("alpha", "beta", new RelationCause(RelationKinds.Ban, "beta", -0.1));
            book.Nudge("alpha", "beta", new RelationCause(RelationKinds.Sanction, "beta", -0.5));
            book.CloseYear();
            RelationReading reading = book.Read("alpha", "beta");
            Assert.That(reading.Band, Is.EqualTo("bermusuhan"));
            Assert.That(reading.Cause!.Kind, Is.EqualTo(RelationKinds.Sanction));
            Assert.That(reading.Cause.ActorId, Is.EqualTo("beta"));
            Assert.That(reading.Before, Is.EqualTo(0.0));
        }

        [Test]
        public void CloneIsIndependentOfTheOriginal()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            RelationBook copy = book.Clone();
            copy.Nudge("alpha", "beta", new RelationCause(RelationKinds.Trade, "beta", 0.3));
            Assert.That(book.Get("alpha", "beta"), Is.EqualTo(0.0));
        }

        [Test]
        public void HurtingANeutralPartnerLowersTheReciprocityScore()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            double before = book.Reciprocity("alpha");
            book.Nudge("beta", "alpha", new RelationCause(RelationKinds.Sanction, "alpha", -0.5));
            Assert.That(book.Reciprocity("alpha"), Is.LessThan(before));
        }

        [Test]
        public void MutualHostilityDoesNotRaiseTheReciprocityScore()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            book.Nudge("alpha", "beta", new RelationCause(RelationKinds.Sanction, "beta", -0.6));
            double before = book.Reciprocity("alpha");
            book.Nudge("beta", "alpha", new RelationCause(RelationKinds.Sanction, "alpha", -0.5));
            Assert.That(book.Reciprocity("alpha"), Is.LessThan(before));
            Assert.That(book.Reciprocity("alpha"), Is.LessThan(0.0));
        }

        [Test]
        public void MutualHostilityCannotProduceAPositiveReciprocityScore()
        {
            RelationBook book = Book(RelationStarts.Neutral);
            book.Nudge("alpha", "beta", new RelationCause(RelationKinds.Sanction, "beta", -0.8));
            book.Nudge("beta", "alpha", new RelationCause(RelationKinds.Sanction, "alpha", -0.8));
            Assert.That(book.Reciprocity("alpha"), Is.LessThan(0.0));
        }

        [Test]
        public void AFriendlyPairLosesReciprocityWhenTheActorHurtsIt()
        {
            var pairs = new Dictionary<string, RelationStart> { { "alpha>beta", new RelationStart(0.5, 0.5) } };
            RelationBook book = Book(new RelationStarts(pairs, new RelationStart(0.2, 0.2)));
            double before = book.Reciprocity("alpha");
            book.Nudge("beta", "alpha", new RelationCause(RelationKinds.Sanction, "alpha", -0.6));
            Assert.That(book.Reciprocity("alpha"), Is.LessThan(before));
        }

        [Test]
        public void ExtraCostFallsWithFriendshipAndRisesWithHostility()
        {
            RelationRules rules = Rules();
            Assert.That(rules.Extra(1.0), Is.EqualTo(-0.1).Within(1e-9));
            Assert.That(rules.Extra(-1.0), Is.EqualTo(0.1).Within(1e-9));
        }

        private static RelationRules Rules()
        {
            var impacts = new RelationImpacts(-0.1, -0.02, -0.03, 0.01);
            var bands = new List<StabilityBand>
            {
                new StabilityBand("bermusuhan", -1.0),
                new StabilityBand("tegang", -0.4),
                new StabilityBand("netral", -0.1),
            };
            return new RelationRules(impacts, new RelationTuning(0.1, 0.1, 0.3, 0.3), bands, RelationStarts.Neutral);
        }

        private static RelationBook Book(RelationStarts starts)
        {
            RelationRules neutral = Rules();
            var rules = new RelationRules(neutral.Impacts, neutral.Tuning, neutral.Bands, starts);
            return new RelationBook(rules, Ids);
        }
    }
}
