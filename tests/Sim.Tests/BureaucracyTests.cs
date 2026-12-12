using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class BureaucracyTests
    {
        [Test]
        public void ShippedLevelsHaveProgressiveMaintenanceAndDiminishingReturns()
        {
            BureaucracyRules rules = ContentLoader.Load(DataDirectory.Find()).World.Politics.Actors.Bureaucracy;
            IReadOnlyList<BureaucracyLevel> levels = rules.Levels;
            Assert.That(levels, Has.Count.EqualTo(5));
            for (int index = 1; index < levels.Count - 1; index++)
            {
                double prevCost = levels[index].MaintenanceShare - levels[index - 1].MaintenanceShare;
                double nextCost = levels[index + 1].MaintenanceShare - levels[index].MaintenanceShare;
                Assert.That(nextCost, Is.GreaterThan(prevCost));
                double prevRate = levels[index].CapitalRateBonus - levels[index - 1].CapitalRateBonus;
                double nextRate = levels[index + 1].CapitalRateBonus - levels[index].CapitalRateBonus;
                Assert.That(nextRate, Is.LessThan(prevRate));
                double prevTax = levels[index].TaxEfficiency - levels[index - 1].TaxEfficiency;
                double nextTax = levels[index + 1].TaxEfficiency - levels[index].TaxEfficiency;
                Assert.That(nextTax, Is.LessThan(prevTax));
            }
        }

        [Test]
        public void BureaucracyCrowdsOutResearchAndMainSectorProduction()
        {
            double lowKnowledge = ResearchKnowledgeAt(0);
            double highKnowledge = ResearchKnowledgeAt(4);
            Assert.That(highKnowledge, Is.LessThan(lowKnowledge));

            double lowOutput = AnnualOutputAt(0);
            double highOutput = AnnualOutputAt(4);
            Assert.That(highOutput, Is.LessThan(lowOutput));
        }

        [Test]
        public void ForecastMeasuresCapacityAndMovesAwayFromBothExtremes()
        {
            Verdict fromZero = DecideBureaucracy("ardenia", 0);
            Verdict fromMax = DecideBureaucracy("ardenia", 4);
            Assert.That(fromZero.Chosen.Edit.Changes[GovernanceKeys.Bureaucracy], Is.EqualTo(1));
            Assert.That(fromMax.Chosen.Edit.Changes[GovernanceKeys.Bureaucracy], Is.EqualTo(3));
        }

        [Test]
        public void ForecastCapacityMetricIncreasesWithBureaucracyStep()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            Country ardenia = models.ById["ardenia"];
            var candidates = BureaucracyCandidates(content.World.Politics.Actors, 2);
            Government government = InstallGovernment(content.World.Politics.Actors, ardenia);
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, new HashSet<string> { "ardenia" });
            var forecaster = new CountryForecaster(models, ardenia, government.Queue, plan);

            IReadOnlyList<Outlook> outlooks = forecaster.Forecast(candidates);
            double keep = outlooks[0].Metrics[GovernanceKeys.CapacityMetric];
            double higher = outlooks.Max(item => item.Metrics[GovernanceKeys.CapacityMetric]);
            double lower = outlooks.Min(item => item.Metrics[GovernanceKeys.CapacityMetric]);
            Assert.That(higher, Is.GreaterThan(keep));
            Assert.That(lower, Is.LessThan(keep));
        }

        private static double ResearchKnowledgeAt(int bureaucracyStep)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            foreach (Country country in content.Countries)
            {
                country.Ledger.Add("pendidikan", 5000.0);
            }

            var finance = new FinanceModel(content.World.Economy.Finance, content.Recipes, content.World.Population);
            finance.Adopt("ardenia", WithBureaucracy(finance, "ardenia", bureaucracyStep));
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            for (int month = 0; month < 12; month++)
            {
                step.Month(content.Countries, finance);
            }

            return step.Knowledge("ardenia");
        }

        private static double AnnualOutputAt(int bureaucracyStep)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.Finance.Adopt("ardenia", WithBureaucracy(models.Finance, "ardenia", bureaucracyStep));
            Country ardenia = models.ById["ardenia"];
            ardenia.Ledger.Add("pekerja", 10000.0);
            var weather = new HarvestWeather(content.World.Weather, new SeededRandom(1));
            var run = new CountryRun(ardenia, models, new PolicyDesk(), weather);
            for (int week = 0; week < TickScheduler.WeeksPerYear; week++)
            {
                run.Advance(TickScheduler.Resolve(week));
            }

            run.CloseYear();
            return models.Finance.Read("ardenia").Output;
        }

        private static Verdict DecideBureaucracy(string countryId, int startStep)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.Finance.Adopt(countryId, WithBureaucracy(models.Finance, countryId, startStep));
            Country country = models.ById[countryId];
            var candidates = BureaucracyCandidates(content.World.Politics.Actors, startStep);
            Government government = InstallGovernment(content.World.Politics.Actors, country);
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, new HashSet<string> { countryId });
            var forecaster = new CountryForecaster(models, country, government.Queue, plan);
            ActorRules rules = content.World.Politics.Actors;
            var standing = new Standing(models.Society.Read(countryId).Power, government.Leader, 2000, 1.0);
            var context = new DecisionContext(candidates, standing, forecaster, government.Capital);
            return new ForecastDecider(rules.Scoring, rules.Policy.Packages).Decide(context);
        }

        private static IReadOnlyList<Candidate> BureaucracyCandidates(ActorRules rules, int step)
        {
            var steps = new Dictionary<string, int> { { GovernanceKeys.Bureaucracy, step } };
            var stance = new Stance(0.5, 1.0);
            return CandidateBuilder.Build(rules.Policy, steps, false, stance);
        }

        private static FiscalPolicy WithBureaucracy(FinanceModel finance, string countryId, int step)
        {
            var changes = new Dictionary<string, int> { { GovernanceKeys.Bureaucracy, step } };
            return finance.Policy(countryId).With(changes);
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

        private static Government InstallGovernment(ActorRules rules, Country country)
        {
            var leaders = new LeaderStep(rules.Leaders, new SeededRandom(1));
            var start = new TermStart(2000, 1, new Dictionary<string, double>());
            return new Government(rules.Capital, leaders.Install(country, start));
        }
    }
}
