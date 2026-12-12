using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Events;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ClimateTests
    {
        [Test]
        public void ProductionEmissionsRaiseCo2TemperatureAndSeaLevelOverTime()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1);
            ClimateReading start = simulation.Climate;
            Assert.That(start.Co2, Is.EqualTo(content.Climate.Atmosphere.InitialCo2));
            Assert.That(start.TemperatureDelta, Is.EqualTo(0.0));
            Assert.That(start.SeaLevelMeters, Is.EqualTo(0.0));

            simulation.Run(40);
            ClimateReading later = simulation.Climate;
            Assert.That(later.AnnualEmissions, Is.GreaterThan(0.0));
            Assert.That(later.Co2, Is.GreaterThan(start.Co2));
            Assert.That(later.TemperatureDelta, Is.GreaterThan(0.0));
            Assert.That(later.SeaLevelMeters, Is.GreaterThan(0.0));
        }

        [Test]
        public void TropicalCountrySuffersHeavierFarmPenaltyThanColdCountry()
        {
            ModelSet models = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            WarmWorld(models, 4000.0, 15);
            double tropicalFarm = models.ById["bumira"].Modifiers.Resolve(ClimateKeys.FarmRecipe, 100.0);
            double temperateFarm = models.ById["ardenia"].Modifiers.Resolve(ClimateKeys.FarmRecipe, 100.0);
            double coolerFarm = models.ById["cyrenex"].Modifiers.Resolve(ClimateKeys.FarmRecipe, 100.0);
            Assert.That(tropicalFarm, Is.LessThan(temperateFarm));
            Assert.That(temperateFarm, Is.LessThan(coolerFarm));
        }

        [Test]
        public void ReactorTechAndCarbonTaxCutEmissionsAndCarbonTaxRaisesRevenue()
        {
            double baselineCo2 = RunCo2(taxStep: 0, reactorBoost: false);
            double taxedCo2 = RunCo2(taxStep: 2, reactorBoost: false);
            double techCo2 = RunCo2(taxStep: 0, reactorBoost: true);
            Assert.That(taxedCo2, Is.LessThan(baselineCo2));
            Assert.That(techCo2, Is.LessThan(baselineCo2));

            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet zero = CreateModels(content);
            ModelSet high = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            high.Finance.Adopt("ardenia", WithTax(high.Finance, "ardenia", 2));
            double zeroRevenue = MonthRevenue(zero, "ardenia");
            double highRevenue = MonthRevenue(high, "ardenia");
            Assert.That(highRevenue, Is.GreaterThan(zeroRevenue));
        }

        [Test]
        public void HeatwaveAndCoastalFloodTriggersRespondToRealClimateMetrics()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = CreateModels(content);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            EventTrigger heat = catalog.Get("gelombang_panas").Trigger;
            EventTrigger flood = catalog.Get("banjir_pesisir").Trigger;
            Assert.That(heat.Holds(state, "bumira"), Is.False);
            Assert.That(flood.Holds(state, "bumira"), Is.False);
            WarmWorld(models, 400000.0, 40);
            Assert.That(state.Read("bumira", EventKeys.GlobalTemperature), Is.GreaterThan(1.2));
            Assert.That(state.Read("bumira", EventKeys.SeaLevel), Is.GreaterThan(0.12));
            Assert.That(heat.Holds(state, "bumira"), Is.True);
            Assert.That(flood.Holds(state, "bumira"), Is.True);
        }

        [Test]
        public void ClimateChainIsDeterministicByteForByteAcrossIdenticalSeeds()
        {
            List<string> first = Trace(7, 30);
            List<string> second = Trace(7, 30);
            Assert.That(second, Is.EqualTo(first));
        }

        private static void WarmWorld(ModelSet models, double powerRate, int years)
        {
            foreach (Country country in models.Countries)
            {
                country.Record(new RecipeRun("pembangkit", powerRate, null));
            }

            for (int year = 0; year < years; year++)
            {
                models.Climate.CloseYear(models.Countries, models);
            }
        }

        private static double RunCo2(int taxStep, bool reactorBoost)
        {
            ModelSet models = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            SeedProduction(models, taxStep, reactorBoost);
            for (int year = 0; year < 10; year++)
            {
                models.Climate.CloseYear(models.Countries, models);
            }

            return models.Climate.Co2;
        }

        private static void SeedProduction(ModelSet models, int taxStep, bool reactorBoost)
        {
            foreach (Country country in models.Countries)
            {
                if (taxStep > 0)
                {
                    models.Finance.Adopt(country.CountryId, WithTax(models.Finance, country.CountryId, taxStep));
                }

                if (reactorBoost)
                {
                    country.Ledger.Add("pendidikan", 50000.0);
                    country.Ledger.Add("uang", 50000.0);
                }

                country.Record(new RecipeRun("pembangkit", 500.0, null));
                country.Record(new RecipeRun("pabrik", 1500.0, null));
            }

            if (reactorBoost)
            {
                BoostResearch(models);
            }
        }

        private static void BoostResearch(ModelSet models)
        {
            for (int month = 0; month < 24; month++)
            {
                models.Research!.Month(models.Countries, models.Finance);
            }
        }

        private static double MonthRevenue(ModelSet models, string countryId)
        {
            Country country = models.ById[countryId];
            country.Record(new RecipeRun("pembangkit", 300.0, null));
            country.Record(new RecipeRun("pabrik", 800.0, null));
            models.Finance.BeginMonth(country);
            var coverage = new Dictionary<string, double> { { "pangan", 1.0 }, { "energi", 1.0 } };
            coverage["barang_industri"] = 1.0;
            models.Finance.EndMonth(country, coverage, 0.6);
            models.Finance.CloseYear(country);
            return models.Finance.Read(countryId).Revenue;
        }

        private static List<string> Trace(long seed, int years)
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            var simulation = new Simulation(content, seed, null, EventLoader.Load(directory, content));
            var lines = new List<string>();
            simulation.YearCompleted += (sender, snapshot) => lines.Add(FormatClimate(snapshot));
            simulation.Run(years);
            return lines;
        }

        private static string FormatClimate(YearSnapshotEventArgs snapshot)
        {
            ClimateReading now = snapshot.Climate;
            FormattableString text = $"{snapshot.Year}:{now.Co2:R}:{now.TemperatureDelta:R}:{now.SeaLevelMeters:R}";
            return FormattableString.Invariant(text);
        }

        private static FiscalPolicy WithTax(FinanceModel finance, string countryId, int step)
        {
            return finance.Policy(countryId).With(new Dictionary<string, int> { { ClimateKeys.CarbonTax, step } });
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            models.Research = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            return models;
        }
    }
}
