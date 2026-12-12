using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class ActorRulesTests
    {
        private static readonly double[] Values = { 0.1, 0.3 };
        private static readonly string[] Names = { "low", "high" };

        [Test]
        public void AccrualGrowsLinearlyAboveTheFloorAndIsZeroBelowIt()
        {
            var rules = new CapitalRules(1.0, 5.0, 2.0, 0.5);
            Assert.That(rules.Accrual(0.4), Is.EqualTo(0.0));
            Assert.That(rules.Accrual(0.75), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(rules.Accrual(1.0), Is.EqualTo(2.0).Within(1e-9));
        }

        [Test]
        public void TermLengthStaysInsideTheSpanAndUsesOneDraw()
        {
            var span = new YearSpan(3, 6);
            var random = new SeededRandom(11);
            var mirror = new SeededRandom(11);
            for (int index = 0; index < 50; index++)
            {
                Assert.That(span.Pick(random), Is.InRange(3, 6));
                mirror.NextBits();
            }

            Assert.That(random.NextBits(), Is.EqualTo(mirror.NextBits()));
        }

        [Test]
        public void ALeverRangeLooksUpItsLevelsByNameAndValue()
        {
            var range = new LeverRange(Values, Names);
            Assert.That(range.StepOf("low"), Is.EqualTo(0));
            Assert.That(range.Levels[range.StepOf("low")], Is.EqualTo(0.1));
            Assert.That(range.Floor(0.0), Is.EqualTo(0));
            Assert.Throws<System.ArgumentException>(() => range.StepOf("none"));
        }
    }
}
