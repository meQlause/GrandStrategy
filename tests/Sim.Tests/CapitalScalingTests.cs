using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CapitalScalingTests
    {
        [Test]
        public void InvestmentRaisesCapacityOverTime()
        {
            Assert.That(FoodRateAfterRunning(0.5), Is.GreaterThan(30.0));
        }

        [Test]
        public void ZeroElasticityKeepsCapacityFixed()
        {
            Assert.That(FoodRateAfterRunning(0.0), Is.EqualTo(10.0).Within(1e-9));
        }

        private static double FoodRateAfterRunning(double elasticity)
        {
            var sim = new Simulation(Content(Build(), elasticity), 1);
            sim.Run(3);
            return sim.Countries[0].LastRuns["food"].Rate;
        }

        private static Country Build()
        {
            var ledger = new StockLedger();
            ledger.Add("pekerja", 1000);
            ledger.Add("modal", 1);
            var capacities = new Dictionary<string, double> { { "food", 10 }, { "build", 10 } };
            return new Country("one", ledger, capacities, new List<Province>());
        }

        private static ContentSet Content(Country country, double elasticity)
        {
            var stocks = new List<StockDefinition>
            {
                new StockDefinition("pekerja", "W", 0),
                new StockDefinition("food", "F", 0),
                new StockDefinition("modal", "M", 0),
            };
            var needs = new Dictionary<string, double> { { "pekerja", 1 }, { "modal", 0.01 } };
            var none = new Dictionary<string, double>();
            var foodOut = new Dictionary<string, double> { { "food", 1 } };
            var capitalOut = new Dictionary<string, double> { { "modal", 10 } };
            var recipes = new List<Recipe>
            {
                new Recipe("food", TickTier.Monthly, new RecipeFlows(none, foodOut, needs), 0),
                new Recipe("build", TickTier.Yearly, new RecipeFlows(none, capitalOut, none), 0),
            };
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var rates = new DemographyRates(0, 0, 0, curve);
            var rules = new PopulationRules("pekerja", "food", rates, new List<Need> { new Need("food", 0.001, true) });
            var scaling = new CapacityScaling("modal", elasticity);
            var weather = new WeatherSetting("food", 1, 1);
            var economy = new EconomyRules(scaling, MinimalFinance.Setup("one"), TradeRules.Closed);
            var world = new WorldRules(weather, rules, economy, MinimalActors.Politics("one"));
            return new ContentSet(stocks, recipes, new List<Country> { country }, world);
        }
    }
}
