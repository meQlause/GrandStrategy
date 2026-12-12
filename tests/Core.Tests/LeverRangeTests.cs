using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class LeverRangeTests
    {
        private static readonly double[] Values = { 0.0, 0.1, 0.3, 0.5 };
        private static readonly string[] Names = { "nol", "kecil", "sedang", "besar" };
        private static readonly int[] Higher = { 1 };
        private static readonly int[] Down = { 2 };

        [Test]
        public void ALeverMovesOneLevelUpOrDown()
        {
            var range = new LeverRange(Values, Names);
            var moves = range.Moves(1).ToDictionary(move => move.Key, move => move.Value);
            Assert.That(moves[1.0], Is.EqualTo(2));
            Assert.That(moves[-1.0], Is.EqualTo(0));
        }

        [Test]
        public void TheEndsOfTheTableOfferOnlyOneDirection()
        {
            var range = new LeverRange(Values, Names);
            Assert.That(range.Moves(0).Select(move => move.Value), Is.EqualTo(Higher));
            Assert.That(range.Moves(3).Select(move => move.Value), Is.EqualTo(Down));
        }

        [Test]
        public void TheValueAndNameFollowTheStoredIndex()
        {
            var range = new LeverRange(Values, Names);
            Assert.That(range.StepOf("kecil"), Is.EqualTo(1));
            Assert.That(range.Levels[range.StepOf("besar")], Is.EqualTo(0.5));
            Assert.That(range.Floor(0.29), Is.EqualTo(1));
            Assert.That(range.Floor(0.3), Is.EqualTo(2));
            Assert.That(range.Floor(-1.0), Is.EqualTo(0));
        }
    }
}
