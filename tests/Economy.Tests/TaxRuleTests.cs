using System.Collections.Generic;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class TaxRuleTests
    {
        [Test]
        public void FlatTaxIsRateTimesBasisAndNeverNegative()
        {
            Assert.That(TaxRule.Flat(200.0, 0.25), Is.EqualTo(50.0).Within(1e-9));
            Assert.That(TaxRule.Flat(-5.0, 0.25), Is.EqualTo(0.0));
        }

        [Test]
        public void CorporateTaxAppliesTheRatePerRecipeAndSkipsUnlistedOnes()
        {
            var added = new Dictionary<string, double> { { "mine", 100.0 }, { "farm", 50.0 } };
            var rates = new Dictionary<string, double> { { "mine", 0.4 } };
            Assert.That(TaxRule.Corporate(added, rates, 1000.0), Is.EqualTo(40.0).Within(1e-9));
        }

        [Test]
        public void CorporateTaxCannotExceedProfit()
        {
            var added = new Dictionary<string, double> { { "mine", 100.0 } };
            var rates = new Dictionary<string, double> { { "mine", 0.9 } };
            Assert.That(TaxRule.Corporate(added, rates, 30.0), Is.EqualTo(30.0).Within(1e-9));
        }
    }
}
