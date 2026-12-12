using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class TradeLoaderTests
    {
        [Test]
        public void ContentWithoutATradeFileIsClosedToTrade()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            Assert.That(content.World.Economy.Trade.Tradable, Is.Empty);
        }

        [Test]
        public void ShippedTradeRulesAndEachCountrysPostureLoad()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            TradeRules trade = content.World.Economy.Trade;
            Assert.That(trade.Tradable, Does.Contain("pangan"));
            FiscalPolicy ardenia = content.World.Economy.Finance.Policies["ardenia"];
            Assert.That(ardenia.Trade, Does.ContainKey("tariff:pangan"));
            Assert.That(ardenia.Trade, Does.ContainKey("sanction:bumira"));
            Assert.That(ardenia.Trade, Does.Not.ContainKey("sanction:ardenia"));
        }

        [Test]
        public void ShippedTradeLeversMoveAmongDiscreteLevels()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var levers = content.World.Politics.Actors.Policy.Levers;
            PolicyLever tariff = levers.First(lever => lever.Target == "tariff:pangan");
            Assert.That(tariff.Range.Levels, Has.Count.EqualTo(5));
        }
    }
}
