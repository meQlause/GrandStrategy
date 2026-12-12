using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class CapitalPriceTests
    {
        private readonly CapitalPrice _price = new CapitalPrice(0.01, 4.0);

        [Test]
        public void AFullPotChargesTheBasePricePerUnit()
        {
            Assert.That(_price.Price(2.0, 1.0), Is.EqualTo(0.02).Within(1e-9));
        }

        [Test]
        public void AnEmptyPotChargesTheScarcityMultiple()
        {
            Assert.That(_price.Price(2.0, 0.0), Is.EqualTo(0.02 * 5.0).Within(1e-9));
        }

        [Test]
        public void ThePriceRisesAsThePotDrains()
        {
            Assert.That(_price.Price(1.0, 0.25), Is.GreaterThan(_price.Price(1.0, 0.75)));
        }

        [Test]
        public void ZeroScarcityIgnoresHowFullThePotIs()
        {
            var flat = new CapitalPrice(0.01, 0.0);
            Assert.That(flat.Price(1.0, 0.1), Is.EqualTo(flat.Price(1.0, 1.0)));
        }
    }
}
