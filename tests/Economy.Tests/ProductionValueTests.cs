using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class ProductionValueTests
    {
        [Test]
        public void ValueAddedIsOutputWorthMinusInputWorthTimesRate()
        {
            Assert.That(ProductionValue.Added(FinanceFixture.Farm, 10.0, FinanceFixture.Money), Is.EqualTo(40.0));
        }

        [Test]
        public void ValueAddedNeverGoesNegative()
        {
            Assert.That(ProductionValue.Added(FinanceFixture.Farm, 0.0, FinanceFixture.Money), Is.EqualTo(0.0));
        }

        [Test]
        public void AffordabilityIsCappedAtOneAndFreeWhenThereIsNoCost()
        {
            Assert.That(Affordability.Factor(5.0, 20.0), Is.EqualTo(0.25).Within(1e-9));
            Assert.That(Affordability.Factor(50.0, 20.0), Is.EqualTo(1.0));
            Assert.That(Affordability.Factor(0.0, 0.0), Is.EqualTo(1.0));
        }
    }
}
