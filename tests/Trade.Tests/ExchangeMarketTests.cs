using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class ExchangeMarketTests
    {
        [Test]
        public void WorldExportsEqualWorldImports()
        {
            TradeReading[] readings = Trade(Seat("alpha", 100.0), Seat("beta", 100.0), Seat("gamma", 100.0));
            double imports = readings.Sum(item => item.Imports);
            Assert.That(imports, Is.GreaterThan(0.0));
            Assert.That(readings.Sum(item => item.Exports), Is.EqualTo(imports).Within(1e-9));
        }

        [TestCase("sanction:beta")]
        [TestCase("ban:pangan")]
        public void SanctionsAndBansCutTheTrade(string lever)
        {
            var stance = new Dictionary<string, double> { { lever, 1.0 } };
            TradeReading[] readings = Trade(Seat("alpha", 100.0, stance), Seat("beta", 100.0));
            Assert.That(readings.Sum(item => item.Imports), Is.EqualTo(0.0));
        }

        [Test]
        public void ABlockadeCutsTheTrade()
        {
            TradeReading[] readings = Trade(Seat("alpha", 100.0).WithTradeAccess(0.0), Seat("beta", 100.0));
            Assert.That(readings.Sum(item => item.Imports), Is.EqualTo(0.0));
        }

        [Test]
        public void ZeroVolumeStaysANumber()
        {
            TradeReading[] readings = Trade(Seat("alpha", 0.0), Seat("beta", 0.0));
            Assert.That(readings.All(item => item.Imports == 0.0 && item.Exports == 0.0), Is.True);
        }

        private static Participant Seat(string id, double output, Dictionary<string, double>? stance = null)
        {
            Participant seat = TradeFixture.Seat(id, 1000.0, 1000.0, stance);
            seat.SetOrders(new TradeFlow(new Dictionary<string, double>(), output));
            return seat;
        }

        private static TradeReading[] Trade(params Participant[] seats)
        {
            var openness = seats.ToDictionary(seat => seat.CountryId, seat => 0.2);
            var exchange = new ExchangeRules(TradeFixture.Food, 2, 1.0, openness);
            TradeWorld world = TradeFixture.Supplied(ResponseRules.None, exchange);
            world.Settle(seats);
            world.CloseYear();
            return seats.Select(world.Read).ToArray();
        }
    }
}
