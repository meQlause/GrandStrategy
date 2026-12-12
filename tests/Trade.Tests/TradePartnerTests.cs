using System.Collections.Generic;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class TradePartnerTests
    {
        [Test]
        public void TheLargestTradePartnersOfTheClosedYearRankFirst()
        {
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeWorld world = TradeFixture.World();
            world.Settle(new List<Participant> { seller, buyer });
            Assert.That(world.TopPartners("beta", 3), Is.Empty);
            world.CloseYear();
            Assert.That(world.TopPartners("beta", 3), Is.EqualTo(new List<string> { "alpha" }));
            Assert.That(world.TopPartners("alpha", 1), Is.EqualTo(new List<string> { "beta" }));
            Assert.That(world.TopPartners("gamma", 1), Is.Empty);
        }
    }
}
