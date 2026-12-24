using System.Collections.Generic;
using GS.Core;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class SupplyResponseTests
    {
        [TestCase(1000.0, 0.5)]
        [TestCase(0.0, 1.5)]
        public void ProductionFollowsStockAgainstOrders(double held, double expected)
        {
            Assert.That(Respond(held, new Dictionary<string, double> { { "pangan", 10.0 } }), Is.EqualTo(expected));
        }

        [Test]
        public void TheFirstMonthDoesNotReact()
        {
            Assert.That(Respond(1000.0, new Dictionary<string, double>()), Is.EqualTo(1.0));
        }

        private static double Respond(double held, Dictionary<string, double> orders)
        {
            var recipes = new Dictionary<string, string> { { "pangan", "panen" } };
            var response = new ResponseRules(recipes, (1.0, 1.0), 0.5, 1.5);
            TradeWorld world = TradeFixture.Supplied(response, ExchangeRules.None);
            Participant who = TradeFixture.Seat("alpha", held, 0.0);
            who.SetOrders(new TradeFlow(orders, 100.0));
            var none = new Dictionary<string, double>();
            var country = new Country("alpha", new StockLedger(), none, new List<Province>());
            world.Respond(who, country);
            return country.Modifiers.Resolve("panen", 1.0);
        }
    }
}
