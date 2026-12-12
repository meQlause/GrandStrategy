using System.Collections.Generic;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class TradeWorldTests
    {
        [Test]
        public void ASurplusCountrySellsToADeficitCountryAndMoneyFlowsTheOtherWay()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeWorld world = TradeFixture.World();
            world.Settle(new[] { seller, buyer });
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(10.0).Within(1e-9));
            Assert.That(seller.Ledger.Get("pangan"), Is.EqualTo(990.0).Within(1e-9));
            Assert.That(seller.Ledger.Get("uang"), Is.EqualTo(10.0).Within(1e-9));
            Assert.That(buyer.Ledger.Get("uang"), Is.EqualTo(100.0 - (10.0 * 1.05)).Within(1e-9));
        }

        [Test]
        public void TariffRevenueGoesToTheImporterAndRaisesThePaidPrice()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, Stance("tariff:pangan", 0.2));
            TradeWorld world = TradeFixture.World();
            world.Settle(new[] { seller, buyer });
            Assert.That(world.Customs("beta"), Is.EqualTo(10.0 * 1.05 * 0.2).Within(1e-9));
            Assert.That(world.Customs("alpha"), Is.EqualTo(0.0));
            Assert.That(buyer.Ledger.Get("uang"), Is.EqualTo(100.0 - (10.0 * 1.05 * 1.2)).Within(1e-9));
        }

        [Test]
        public void TheCheaperLandedSupplierWinsAndABorderBeatsTheSea()
        {
            Participant near = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant far = TradeFixture.Seat("gamma", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World().Settle(new[] { near, far, buyer });
            Assert.That(near.Ledger.Get("pangan"), Is.EqualTo(990.0).Within(1e-9));
            Assert.That(far.Ledger.Get("pangan"), Is.EqualTo(1000.0));
        }

        [Test]
        public void ADearSupplierOnTheBorderLosesToACheapOneAcrossTheSea()
        {
            Participant dear = TradeFixture.Dear("alpha", 1000.0, 2.0);
            Participant far = TradeFixture.Seat("gamma", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World().Settle(new[] { dear, far, buyer });
            Assert.That(far.Ledger.Get("pangan"), Is.EqualTo(990.0).Within(1e-9));
            Assert.That(dear.Ledger.Get("pangan"), Is.EqualTo(1000.0));
        }

        [Test]
        public void ASanctionReroutesImportsAndATotalEmbargoStopsThem()
        {
            Dictionary<string, double> cut = Stance("sanction:alpha", 1.0);
            Participant near = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant far = TradeFixture.Seat("gamma", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, cut);
            TradeFixture.World().Settle(new[] { near, far, buyer });
            Assert.That(near.Ledger.Get("pangan"), Is.EqualTo(1000.0));
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(10.0).Within(1e-9));
            var both = new Dictionary<string, double> { { "sanction:alpha", 1.0 }, { "sanction:gamma", 1.0 } };
            Participant isolated = TradeFixture.Seat("beta", 0.0, 100.0, both);
            TradeFixture.World().Settle(new[] { TradeFixture.Seat("alpha", 1000.0, 0.0), isolated });
            Assert.That(isolated.Ledger.Get("pangan"), Is.EqualTo(0.0));
            Assert.That(isolated.Ledger.Get("uang"), Is.EqualTo(100.0));
        }

        [Test]
        public void ASanctionByTheSellerAlsoCutsTheLink()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0, Stance("sanction:beta", 1.0));
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World().Settle(new[] { seller, buyer });
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(0.0));
        }

        [Test]
        public void AnExportBanRemovesTheSellersOffer()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0, Stance("ban:pangan", 1.0));
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World().Settle(new[] { seller, buyer });
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(0.0));
        }

        [Test]
        public void ImportsAreCappedByTheFundsOfTheImporter()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 5.0);
            TradeFixture.World().Settle(new[] { seller, buyer });
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(5.0 / 1.05).Within(1e-9));
            Assert.That(buyer.Ledger.Get("uang"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void ReservesAreBoughtTowardTheTargetOnlyWhenThePriceIsCheap()
        {
            Dictionary<string, double> high = Stance("reserve:pangan", 1.0);
            Participant cheap = TradeFixture.Seat("beta", 15.0, 1000.0, high);
            TradeFixture.World().Settle(new[] { TradeFixture.Seat("alpha", 1000.0, 0.0), cheap });
            Assert.That(cheap.Ledger.Get("pangan"), Is.EqualTo(15.0 + (0.5 * 45.0)).Within(1e-9));
            Participant dear = TradeFixture.Seat("beta", 15.0, 1000.0, high);
            TradeFixture.World(0.5).Settle(new[] { TradeFixture.Seat("alpha", 1000.0, 0.0), dear });
            Assert.That(dear.Ledger.Get("pangan"), Is.EqualTo(15.0));
        }

        [Test]
        public void OnlyStockAboveTheReserveTargetIsOfferedForExport()
        {
            Participant holder = TradeFixture.Seat("alpha", 50.0, 0.0, Stance("reserve:pangan", 1.0));
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World().Settle(new[] { holder, buyer });
            Assert.That(holder.Ledger.Get("pangan"), Is.EqualTo(50.0));
            Assert.That(buyer.Ledger.Get("pangan"), Is.EqualTo(0.0));
        }

        [Test]
        public void AWorldWideShortageLiftsThePriceAndASurplusLowersIt()
        {
            TradeWorld scarce = TradeFixture.World();
            scarce.Settle(new[] { TradeFixture.Seat("alpha", 1.0, 0.0), TradeFixture.Seat("beta", 1.0, 0.0) });
            TradeWorld plenty = TradeFixture.World();
            plenty.Settle(new[] { TradeFixture.Seat("alpha", 9000.0, 0.0), TradeFixture.Seat("beta", 9000.0, 0.0) });
            Assert.That(scarce.WorldPrices["pangan"], Is.GreaterThan(1.0));
            Assert.That(plenty.WorldPrices["pangan"], Is.LessThan(1.0));
        }

        [Test]
        public void AForkSettlesWithoutTouchingTheOriginalWorld()
        {
            TradeWorld world = TradeFixture.World();
            TradeWorld fork = world.Fork();
            fork.Settle(new[] { TradeFixture.Seat("alpha", 9000.0, 0.0), TradeFixture.Seat("beta", 9000.0, 0.0) });
            Assert.That(fork.WorldPrices["pangan"], Is.Not.EqualTo(1.0));
            Assert.That(world.WorldPrices["pangan"], Is.EqualTo(1.0));
        }

        [Test]
        public void TheYearReadingReportsImportsExportsBalanceAndDomesticPrice()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, Stance("tariff:pangan", 0.5));
            TradeWorld world = TradeFixture.World();
            world.Settle(new[] { seller, buyer });
            world.CloseYear();
            TradeReading sold = world.Read(seller);
            TradeReading bought = world.Read(buyer);
            Assert.That(sold.Exports, Is.EqualTo(10.0).Within(1e-9));
            Assert.That(bought.Imports, Is.EqualTo(10.5).Within(1e-9));
            Assert.That(bought.Balance, Is.EqualTo(-10.5).Within(1e-9));
            Assert.That(bought.Stocks["pangan"].Parts.Tariff, Is.EqualTo(1.5));
            double expected = world.WorldPrices["pangan"] * 1.5;
            Assert.That(bought.Stocks["pangan"].Parts.Domestic, Is.EqualTo(expected).Within(1e-6));
        }

        private static Dictionary<string, double> Stance(string key, double value)
        {
            return new Dictionary<string, double> { { key, value } };
        }
    }
}
