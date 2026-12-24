using System.Collections.Generic;
using GS.Core;
using GS.Trade;

namespace GS.Tests.Trading
{
    internal static class TradeFixture
    {
        public const string Food = "pangan";

        private static readonly Dictionary<string, double> Hold = new Dictionary<string, double>();

        public static TradeWorld World(double cheapBelow = 1.0, RelationRules? relations = null) =>
            Open(Rules(cheapBelow, relations ?? RelationRules.None));

        public static TradeWorld Supplied(ResponseRules response, ExchangeRules exchange) =>
            Open(Rules(1.0, RelationRules.None).WithSupply(response, exchange));

        public static RelationRules Relations(double cost)
        {
            var impacts = new RelationImpacts(-0.1, -0.02, -0.03, 0.01);
            var bands = new List<StabilityBand>
            {
                new StabilityBand("bermusuhan", -1.0),
                new StabilityBand("netral", -0.3),
            };
            return new RelationRules(impacts, new RelationTuning(0.0, cost, 0.3, 0.3), bands, RelationStarts.Neutral);
        }

        public static Participant Seat(string id, double food, double funds, Dictionary<string, double>? stance = null)
        {
            return Build(id, new[] { food, funds }, stance ?? new Dictionary<string, double>(), 1.0);
        }

        public static Participant Dear(string id, double food, double level)
        {
            return Build(id, new[] { food, 0.0 }, new Dictionary<string, double>(), level);
        }

        private static TradeRules Rules(double cheapBelow, RelationRules relations)
        {
            var reserve = new ReserveRules(new List<double> { 1.0, 3.0, 6.0 }, 0.5, cheapBelow, Hold);
            var local = new ScarcityRule(0.3, 1.0, 3.0);
            var prices = new PriceRules(new WorldPriceRule(0.8, 0.5, 0.4, 3.0), local, 0.25);
            var rules = new TradeRules(new List<string> { Food }, new LinkCosts(0.05, 0.25), reserve, prices);
            return rules.WithRelations(relations);
        }

        private static TradeWorld Open(TradeRules rules)
        {
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var needs = new List<Need> { new Need(Food, 0.1, true) };
            var people = new PopulationRules("pekerja", Food, new DemographyRates(0, 0, 0, curve), needs);
            var money = new MoneyBook("uang", new Dictionary<string, double> { { Food, 1.0 } });
            var countries = new List<Country>
            {
                Country("alpha", "p1", "p2"),
                Country("beta", "p2", "p1"),
                Country("gamma", "p3", "p3"),
            };
            return new TradeWorld(new TradeSetup(rules, people, new List<Recipe>(), money), countries);
        }

        private static Participant Build(string id, double[] amounts, Dictionary<string, double> stance, double level)
        {
            var ledger = new StockLedger();
            ledger.Add("pekerja", 100.0);
            ledger.Add(Food, amounts[0]);
            ledger.Add("uang", amounts[1]);
            return new Participant(id, ledger, stance, level);
        }

        private static Country Country(string id, string province, string neighbour)
        {
            var provinces = new List<Province>
            {
                new Province(province, new List<string> { neighbour }, new ProvinceTraits("dataran", 1.0, 1.0)),
            };
            return new Country(id, new StockLedger(), new Dictionary<string, double>(), provinces);
        }
    }
}
