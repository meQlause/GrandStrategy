using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class CollectionRuleTests
    {
        [Test]
        public void SchoolingShrinksTheInformalShare()
        {
            double poor = CollectionRule.Informal(0.6, 0.1, 1.0);
            double educated = CollectionRule.Informal(0.6, 4.0, 1.0);
            Assert.That(educated, Is.LessThan(poor));
            Assert.That(CollectionRule.Informal(0.6, 0.0, 1.0), Is.EqualTo(0.6).Within(1e-9));
        }

        [Test]
        public void DirectTaxLosesTheWholeInformalShareButConsumptionTaxOnlyAFraction()
        {
            Assert.That(CollectionRule.Direct(0.5), Is.EqualTo(0.5).Within(1e-9));
            Assert.That(CollectionRule.Indirect(0.5, 0.1), Is.EqualTo(0.95).Within(1e-9));
        }

        [Test]
        public void AvoidanceGrowsWithTheRateSoRevenuePeaksBeforeTheTopRate()
        {
            double[] rates = { 0.05, 0.1, 0.16, 0.24, 0.34 };
            double[] revenue = System.Array.ConvertAll(rates, rate => rate * CollectionRule.Compliance(rate, 2.5));
            Assert.That(revenue[4], Is.LessThan(revenue[3]));
            Assert.That(revenue[3], Is.LessThan(revenue[2] * 1.01));
            Assert.That(revenue[2], Is.GreaterThan(revenue[1]));
            Assert.That(CollectionRule.Compliance(0.34, 0.0), Is.EqualTo(1.0));
            Assert.That(CollectionRule.Compliance(0.9, 5.0), Is.EqualTo(0.0));
        }

        [Test]
        public void ANoInformalEconomyCollectsEverything()
        {
            Assert.That(CollectionRule.Direct(0.0), Is.EqualTo(1.0));
            Assert.That(CollectionRule.Indirect(0.0, 0.3), Is.EqualTo(1.0));
        }
    }
}
