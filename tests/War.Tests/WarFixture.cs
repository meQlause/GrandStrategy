using System.Collections.Generic;
using GS.Core;

namespace GS.Tests.War
{
    internal static class WarFixture
    {
        public const string Troops = "troops";
        public const string Equipment = "gear";
        public const string Ammo = "ammo";
        public const string Fuel = "fuel";
        public const string People = "people";
        public const string Mineral = "ore";

        public static WarRules Rules()
        {
            var stocks = new WarStocks(Troops, Equipment, Ammo, Fuel);
            var supply = new SupplyRules(0.1, 0.05, 0.2, 0.4);
            var terrain = new Dictionary<string, double> { { "hill", 0.5 }, { "plain", 0.0 } };
            var force = new ForceRules(0.5, 0.25, 0.01);
            var combat = new CombatRules(supply, force, new BattleRules(0.01, 0.1, 1.0, terrain));
            var tables = new MilitaryTables(Qualities(), Mobilizations(), 0.5, new List<string>());
            var rates = new OccupationRates(0.5, 0.8, 0.1);
            var levy = new List<string> { Mineral };
            var occupation = new OccupationRules(rates, levy, new List<string> { People, Mineral });
            var exhaustion = new ExhaustionRules("tired", new ExhaustionRates(2.0, 0.001, 0.01), 0.1);
            var terms = new WarTerms(occupation, exhaustion, new WarCosts(1.0, 3, 1.0), new WarRelations(-0.5, -0.01));
            return new WarRules(stocks, combat, tables, terms);
        }

        public static IReadOnlyList<Country> Countries()
        {
            return new List<Country> { Country("alpha", "plain", "hill"), Country("beta", "plain", "plain") };
        }

        public static Dictionary<string, Country> Index(IReadOnlyList<Country> countries)
        {
            var index = new Dictionary<string, Country>();
            foreach (Country country in countries)
            {
                index[country.CountryId] = country;
            }

            return index;
        }

        private static List<QualityLevel> Qualities()
        {
            var mass = new QualityLevel("mass", 2.0, 0.6, 1.5);
            return new List<QualityLevel> { mass, new QualityLevel("fine", 0.6, 1.8, 0.7) };
        }

        private static List<MobilizationLevel> Mobilizations()
        {
            return new List<MobilizationLevel>
            {
                new MobilizationLevel("low", 0.01, 0.1),
                new MobilizationLevel("high", 0.1, 1.0),
            };
        }

        private static Country Country(string id, string firstTerrain, string secondTerrain)
        {
            string other = id == "alpha" ? "beta" : "alpha";
            var first = new ProvinceTraits(firstTerrain, 0.4, 0.6);
            var provinces = new List<Province>
            {
                new Province(id + "1", new List<string> { id + "2", other + "1" }, first),
                new Province(id + "2", new List<string> { id + "1" }, new ProvinceTraits(secondTerrain, 0.6, 0.4)),
            };
            var ledger = new StockLedger();
            ledger.Add(People, 1000.0);
            ledger.Add(Mineral, 500.0);
            var capacities = new Dictionary<string, double> { { "mine", 100.0 } };
            return new Country(id, ledger, capacities, provinces);
        }
    }
}
