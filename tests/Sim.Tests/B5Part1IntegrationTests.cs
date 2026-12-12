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
    public sealed class B5Part1IntegrationTests
    {
        private static readonly string[] ActiveArdenia = { "ardenia" };

        [Test]
        public void AgingLowersEffectiveLaborAndAddsStructuralAgingBurden()
        {
            ContentSet youngContent = ContentLoader.Load(DataDirectory.Find());
            ContentSet agedContent = ContentLoader.Load(DataDirectory.Find());
            Country youngArdenia = youngContent.Countries.Single(item => item.CountryId == "ardenia");
            Country agedArdenia = agedContent.Countries.Single(item => item.CountryId == "ardenia");
            youngArdenia.SetAge(new AgeStructure(0.25, 0.65, 0.1));
            agedArdenia.SetAge(new AgeStructure(0.12, 0.45, 0.43));
            double youngOutput = RunOneYear(youngContent, "ardenia").Output;
            FinanceReading agedFinance = RunOneYear(agedContent, "ardenia");
            Assert.That(agedFinance.AgingBurden, Is.GreaterThan(0.0));
            Assert.That(agedFinance.Output, Is.LessThan(youngOutput));
        }

        [Test]
        public void RealInflationEmergesAndCanTriggerInflationSpikeEvent()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = CreateModels(content);
            AiChainFixture.RunMonth(models.ById["ardenia"], models);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            EventTrigger trigger = catalog.Get("lonjakan_inflasi").Trigger;
            Assert.That(trigger.Holds(state, "ardenia"), Is.False);
            models.Finance.Relieve("ardenia", new DebtRelief(0.0, 0.0, 0.25));
            models.Finance.CloseYear(models.ById["ardenia"]);
            state.Begin(null);
            Assert.That(models.Finance.Read("ardenia").Inflation, Is.GreaterThan(0.08));
            Assert.That(trigger.Holds(state, "ardenia"), Is.True);
        }

        [Test]
        public void ShippedSimulationProducesRealAgeEvolutionAndDeterminism()
        {
            string directory = DataDirectory.Find();
            var first = new Simulation(ContentLoader.Load(directory), 17);
            var second = new Simulation(ContentLoader.Load(directory), 17);
            var firstSnapshots = new List<YearSnapshotEventArgs>();
            var secondSnapshots = new List<YearSnapshotEventArgs>();
            first.YearCompleted += (_, args) => firstSnapshots.Add(args);
            second.YearCompleted += (_, args) => secondSnapshots.Add(args);
            first.Run(12);
            second.Run(12);
            Country firstCyrenex = first.Countries.Single(item => item.CountryId == "cyrenex");
            Country secondCyrenex = second.Countries.Single(item => item.CountryId == "cyrenex");
            Assert.That(firstCyrenex.Age.Elderly, Is.EqualTo(secondCyrenex.Age.Elderly).Within(1e-12));
            Assert.That(firstCyrenex.Age.Working, Is.EqualTo(secondCyrenex.Age.Working).Within(1e-12));
            FinanceReading firstFinance = firstSnapshots[firstSnapshots.Count - 1]
                .Countries.Single(country => country.CountryId == "cyrenex")
                .Finance;
            FinanceReading secondFinance = secondSnapshots[secondSnapshots.Count - 1]
                .Countries.Single(country => country.CountryId == "cyrenex")
                .Finance;
            Assert.That(firstFinance.AgingBurden, Is.GreaterThan(0.0));
            Assert.That(firstFinance.PriceLevel, Is.EqualTo(secondFinance.PriceLevel).Within(1e-12));
            Assert.That(firstFinance.Inflation, Is.EqualTo(secondFinance.Inflation).Within(1e-12));
            Assert.That(firstFinance.PriceLevel, Is.Not.EqualTo(1.0));
        }

        [Test]
        public void ForecastForkIsolatesAgeAndPriceState()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            Country original = models.ById["ardenia"];
            AiChainFixture.RunMonth(original, models);
            double baseElderly = original.Age.Elderly;
            double baseLevel = models.Finance.Level("ardenia");
            ModelSet fork = models.Fork("ardenia", ActiveArdenia);
            Country cloned = original.Clone();
            fork.Finance.Relieve("ardenia", new DebtRelief(0.0, 0.0, 0.3));
            cloned.Age.Step(0.005, 0.015, 5.0, content.World.Population.Age);
            Assert.That(original.Age.Elderly, Is.EqualTo(baseElderly).Within(1e-12));
            Assert.That(models.Finance.Level("ardenia"), Is.EqualTo(baseLevel).Within(1e-12));
            Assert.That(fork.Finance.Level("ardenia"), Is.GreaterThan(baseLevel));
        }

        private static FinanceReading RunOneYear(ContentSet content, string countryId)
        {
            var simulation = new Simulation(content, 5);
            FinanceReading? result = null;
            simulation.YearCompleted += (_, args) =>
            {
                result = args.Countries.Single(item => item.CountryId == countryId).Finance;
            };
            simulation.Run(1);
            return result!;
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
