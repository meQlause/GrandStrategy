using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DollarFormatTests
    {
        private static readonly string[] Suffixes = { string.Empty, " rb", " jt", " M", " T" };

        [TestCase(165.02e9, "$165 M")]
        [TestCase(10.251e12, "$10,3 T")]
        [TestCase(-6.24e9, "\u2212$6,24 M")]
        [TestCase(999.7e6, "$1 M")]
        [TestCase(0.0, "$0")]
        public void ValuesKeepThreeFiguresAndALeadingMinus(double dollars, string expected)
        {
            Assert.That(DollarFormat.Value(dollars, Suffixes), Is.EqualTo(expected));
        }

        [TestCase(3.1e9, "+$3,1 M")]
        [TestCase(-450e6, "\u2212$450 jt")]
        [TestCase(0.0, "$0")]
        public void ChangesCarryTheirSign(double dollars, string expected)
        {
            Assert.That(DollarFormat.Delta(dollars, Suffixes), Is.EqualTo(expected));
        }
    }
}
