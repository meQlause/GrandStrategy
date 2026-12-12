using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class ComfortMarketTests
    {
        private static readonly Dictionary<string, double> Prices = new Dictionary<string, double>
        {
            { "goods", 2.0 },
            { "fuel", 0.5 },
        };

        private static readonly MoneyBook Money = new MoneyBook("uang", Prices);

        private static readonly Dictionary<string, double> Mix = new Dictionary<string, double>
        {
            { "goods", 0.5 },
            { "fuel", 0.5 },
        };

        [Test]
        public void BudgetBuysGoodsAtPricesAndReturnsTheValue()
        {
            StockLedger ledger = Stocked(100.0, 100.0);
            double value = ComfortMarket.Buy(ledger, Money, Mix, 20.0);
            Assert.That(value, Is.EqualTo(20.0).Within(1e-9));
            Assert.That(ledger.Get("goods"), Is.EqualTo(95.0).Within(1e-9));
            Assert.That(ledger.Get("fuel"), Is.EqualTo(80.0).Within(1e-9));
        }

        [Test]
        public void ScarceGoodsShiftSpendingToWhatIsAvailable()
        {
            StockLedger ledger = Stocked(1.0, 100.0);
            double value = ComfortMarket.Buy(ledger, Money, Mix, 20.0);
            Assert.That(value, Is.EqualTo(20.0).Within(1e-9));
            Assert.That(ledger.Get("goods"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void NothingInStockMeansNothingBought()
        {
            Assert.That(ComfortMarket.Buy(Stocked(0.0, 0.0), Money, Mix, 20.0), Is.EqualTo(0.0));
        }

        private static StockLedger Stocked(double goods, double fuel)
        {
            var ledger = new StockLedger();
            ledger.Add("goods", goods);
            ledger.Add("fuel", fuel);
            return ledger;
        }
    }
}
