using System;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class SeededRandomTests
    {
        [Test]
        public void SameSeedGivesSameSequence()
        {
            var first = new SeededRandom(42);
            var second = new SeededRandom(42);
            for (int index = 0; index < 100; index++)
            {
                Assert.That(first.NextBits(), Is.EqualTo(second.NextBits()));
            }
        }

        [Test]
        public void DifferentSeedsDiffer()
        {
            Assert.That(new SeededRandom(1).NextBits(), Is.Not.EqualTo(new SeededRandom(2).NextBits()));
        }

        [Test]
        public void KnownReferenceValueForSeedZero()
        {
            Assert.That(new SeededRandom(0).NextBits(), Is.EqualTo(0xE220A8397B1DCDAFUL));
        }

        [Test]
        public void DoublesStayInUnitRangeAndAreRoughlyUniform()
        {
            var random = new SeededRandom(7);
            const int Samples = 100000;
            double sum = 0;
            var buckets = new int[10];
            for (int index = 0; index < Samples; index++)
            {
                double value = random.NextDouble();
                Assert.That(value, Is.GreaterThanOrEqualTo(0.0).And.LessThan(1.0));
                sum += value;
                buckets[(int)(value * buckets.Length)]++;
            }

            Assert.That(sum / Samples, Is.EqualTo(0.5).Within(0.01));
            foreach (int count in buckets)
            {
                Assert.That(count, Is.EqualTo(Samples / buckets.Length).Within(500));
            }
        }

        [Test]
        public void RangeStaysInsideBoundsAndRejectsInverted()
        {
            var random = new SeededRandom(3);
            for (int index = 0; index < 1000; index++)
            {
                Assert.That(random.NextRange(0.8, 1.2), Is.InRange(0.8, 1.2));
            }

            Assert.Throws<ArgumentException>(() => random.NextRange(2, 1));
        }
    }
}
