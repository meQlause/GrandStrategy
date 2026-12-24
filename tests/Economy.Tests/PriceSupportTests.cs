using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class PriceSupportTests
    {
        private static readonly IReadOnlyList<PricedStock> Stocks = new[] { new PricedStock("pangan") };

        [Test]
        public void WithoutLeversPricesStayAndNobodyPays()
        {
            PriceSupport support = PriceSupport.None.Next(Stocks, new ModifierSet());
            Assert.That(support.IsNeutral, Is.True);
            Assert.That(support.Factor("pangan"), Is.EqualTo(1.0));
            Assert.That(support.StateShare("pangan"), Is.EqualTo(0.0));
            Assert.That(support.SellerShare("pangan"), Is.EqualTo(0.0));
        }

        [Test]
        public void ASubsidyIsPaidByTheStateAndACapByTheSeller()
        {
            const double Market = 10.0;
            PriceSupport support = PriceSupport.None.Next(Stocks, Levers(0.8, 0.9));
            double paid = Market * support.Factor("pangan");
            Assert.That(paid, Is.EqualTo(7.2).Within(1e-9));
            Assert.That(paid * support.StateShare("pangan"), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(paid * support.SellerShare("pangan"), Is.EqualTo(0.8).Within(1e-9));
        }

        [Test]
        public void SwappingASubsidyForACapOfTheSameSizeMovesTheBill()
        {
            PriceSupport subsidy = PriceSupport.None.Next(Stocks, Levers(0.8, 1.0));
            PriceSupport cap = subsidy.Next(Stocks, Levers(1.0, 0.8));
            Assert.That(cap.Factor("pangan"), Is.EqualTo(subsidy.Factor("pangan")).Within(1e-12));
            Assert.That(cap.StateShare("pangan"), Is.EqualTo(0.0));
            Assert.That(cap.SellerShare("pangan"), Is.GreaterThan(0.0));
        }

        [Test]
        public void UnchangedLeversKeepTheSameObject()
        {
            PriceSupport support = PriceSupport.None.Next(Stocks, Levers(0.8, 1.0));
            Assert.That(support.Next(Stocks, Levers(0.8, 1.0)), Is.SameAs(support));
        }

        private static ModifierSet Levers(double subsidy, double cap)
        {
            var modifiers = new ModifierSet();
            modifiers.Put("tuas:subsidi", Stocks[0].SubsidyKey, subsidy, 0.0);
            modifiers.Put("tuas:kontrol", Stocks[0].CapKey, cap, 0.0);
            return modifiers;
        }
    }
}
