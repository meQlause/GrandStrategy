using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class SplitStreamTests
    {
        [Test]
        public void TheSameSeedAndKeysGiveTheSameStream()
        {
            ulong first = SeededRandom.Split(1, 2010, 0).NextBits();
            Assert.That(SeededRandom.Split(1, 2010, 0).NextBits(), Is.EqualTo(first));
        }

        [Test]
        public void ADifferentSeedYearOrIndexGivesADifferentStream()
        {
            ulong baseline = SeededRandom.Split(1, 2010, 0).NextBits();
            Assert.That(SeededRandom.Split(2, 2010, 0).NextBits(), Is.Not.EqualTo(baseline));
            Assert.That(SeededRandom.Split(1, 2011, 0).NextBits(), Is.Not.EqualTo(baseline));
            Assert.That(SeededRandom.Split(1, 2010, 1).NextBits(), Is.Not.EqualTo(baseline));
        }

        [Test]
        public void SplittingNeverAdvancesTheMainStream()
        {
            var main = new SeededRandom(5);
            var untouched = new SeededRandom(5);
            SeededRandom.Split(5, 2010, 0).NextBits();
            Assert.That(main.NextBits(), Is.EqualTo(untouched.NextBits()));
        }
    }
}
