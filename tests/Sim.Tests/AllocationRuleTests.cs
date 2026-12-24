using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class AllocationRuleTests
    {
        [Test]
        public void ScarceWorkersGoToTheLowerPriorityNumberFirst()
        {
            var simulation = new Simulation(Content(Build(10)), 1);
            simulation.Run(1);
            Country country = simulation.Countries[0];
            Assert.That(country.LastRuns["food"].Rate, Is.EqualTo(10).Within(1e-9));
            Assert.That(country.LastRuns["ore"].Rate, Is.EqualTo(0).Within(1e-9));
            Assert.That(country.LastRuns["ore"].LimitingStockId, Is.EqualTo("pekerja"));
            Assert.That(country.IdleShare("pekerja"), Is.EqualTo(0).Within(1e-9));
        }

        [Test]
        public void SurplusWorkersAreReportedAsUnemployment()
        {
            Country country = Build(40);
            var simulation = new Simulation(Content(country), 1);
            CountrySnapshot? last = null;
            simulation.YearCompleted += (sender, snapshot) => last = snapshot.Countries[0];
            simulation.Run(1);
            Assert.That(last!.Society.Unemployment, Is.EqualTo(0.375).Within(1e-9));
            Assert.That(last.PerCapita["food"], Is.GreaterThan(0));
        }

        private static Country Build(double workers)
        {
            var ledger = new StockLedger();
            ledger.Add("pekerja", workers);
            ledger.Add("food", 100);
            var capacities = new Dictionary<string, double> { { "ore", 15 }, { "food", 10 } };
            return new Country("one", ledger, capacities, new List<Province>());
        }

        private static ContentSet Content(Country country)
        {
            var stocks = new List<StockDefinition>
            {
                new StockDefinition("pekerja", "W", 0),
                new StockDefinition("food", "F", 0),
                new StockDefinition("ore", "O", 0),
            };
            var needs = new Dictionary<string, double> { { "pekerja", 1 } };
            var none = new Dictionary<string, double>();
            var oreOut = new Dictionary<string, double> { { "ore", 1 } };
            var foodOut = new Dictionary<string, double> { { "food", 1 } };
            var recipes = new List<Recipe>
            {
                new Recipe("ore", TickTier.Monthly, new RecipeFlows(none, oreOut, needs), 5),
                new Recipe("food", TickTier.Monthly, new RecipeFlows(none, foodOut, needs), 0),
            };
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var rates = new DemographyRates(0, 0, 0, curve);
            var rules = new PopulationRules("pekerja", "food", rates, new List<Need> { new Need("food", 0.001, true) });
            var weather = new WeatherSetting("food", 1, 1);
            var scaling = new CapacityScaling("modal", 0.5);
            var economy = new EconomyRules(scaling, MinimalFinance.Setup("one"), TradeRules.Closed);
            var world = new WorldRules(weather, rules, economy, MinimalActors.Politics("one"));
            return new ContentSet(stocks, recipes, new List<Country> { country }, world);
        }
    }
}
