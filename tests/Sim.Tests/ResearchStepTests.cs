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
    public sealed class ResearchStepTests
    {
        [Test]
        public void MonthlyFundingIsSpentFromTheMoneyStock()
        {
            ContentSet content = Content();
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            double before = content.Countries[0].Ledger.Get("uang");
            step.Month(content.Countries);
            Assert.That(content.Countries[0].Ledger.Get("uang"), Is.LessThan(before));
        }

        [Test]
        public void WithoutEducatedPeopleNoResearchHappens()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            RunMonths(step, content.Countries, 24);
            Assert.That(step.Powers().Values.Max(), Is.LessThan(1.0 + 1e-9));
        }

        [Test]
        public void EducatedPeopleTurnResearchIntoAMilitaryGain()
        {
            ContentSet content = Content();
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 1);
            RunMonths(step, content.Countries, 24);
            Assert.That(step.Powers().Values.Max(), Is.GreaterThan(1.0));
        }

        [Test]
        public void TheSameSeedGivesTheSamePowers()
        {
            Assert.That(PowersAfter(7, 24), Is.EqualTo(PowersAfter(7, 24)));
        }

        [Test]
        public void MonthlyFundingFollowsPerCountryResearchBudgetPolicy()
        {
            ContentSet content = Content();
            var finance = new FinanceModel(content.World.Economy.Finance, content.Recipes, content.World.Population);
            finance.Adopt("ardenia", PolicyWithBudget(finance, "ardenia", 4));
            finance.Adopt("bumira", PolicyWithBudget(finance, "bumira", 0));
            double ardeniaMoneyBefore = CountryOf(content, "ardenia").Ledger.Get("uang");
            double bumiraMoneyBefore = CountryOf(content, "bumira").Ledger.Get("uang");
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), 3);
            for (int month = 0; month < 12; month++)
            {
                step.Month(content.Countries, finance);
            }

            double ardeniaSpent = ardeniaMoneyBefore - CountryOf(content, "ardenia").Ledger.Get("uang");
            double bumiraSpent = bumiraMoneyBefore - CountryOf(content, "bumira").Ledger.Get("uang");
            Assert.That(ardeniaSpent, Is.GreaterThan(bumiraSpent));
            Assert.That(step.Knowledge("ardenia"), Is.GreaterThan(step.Knowledge("bumira")));
            Assert.That(step.Progress("ardenia"), Is.GreaterThan(step.Progress("bumira")));
        }

        [Test]
        public void ForecastResearchMetricIncreasesWithBudgetAndActorCanRaiseIt()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country ardenia = CountryOf(content, "ardenia");
            ardenia.Ledger.Add("pendidikan", 500.0);
            ardenia.Ledger.Add("uang", 5000.0);
            ModelSet models = CreateModels(content);
            models.Finance.Relieve("ardenia", new DebtRelief(1.0, 0.0));
            var tax = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 3, [FiscalPolicy.ConsumptionTax] = 2 };
            models.Finance.Adopt("ardenia", models.Finance.Policy("ardenia").With(tax));
            var candidates = ResearchCandidates(content.World.Politics.Actors, models.Finance.Policy("ardenia").Steps);
            Government government = InstallGovernment(content.World.Politics.Actors, ardenia);
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, new HashSet<string> { "ardenia" });
            var forecaster = new CountryForecaster(models, ardenia, government.Queue, plan);

            IReadOnlyList<Outlook> outlooks = forecaster.Forecast(candidates);
            double keepResearch = outlooks[0].Metrics[ActorKeys.Research];
            double maxResearch = outlooks.Skip(1).Max(outlook => outlook.Metrics[ActorKeys.Research]);
            double minResearch = outlooks.Skip(1).Min(outlook => outlook.Metrics[ActorKeys.Research]);
            Assert.That(maxResearch, Is.GreaterThan(keepResearch));
            Assert.That(minResearch, Is.LessThan(keepResearch));

            ActorRules rules = content.World.Politics.Actors;
            var standing = new Standing(models.Society.Read("ardenia").Power, government.Leader, 2000, 1.0);
            var context = new DecisionContext(candidates, standing, forecaster, government.Capital);
            Verdict verdict = new ForecastDecider(rules.Scoring, rules.Policy.Packages).Decide(context);
            Assert.That(verdict.Chosen.Edit.Changes[ResearchKeys.Budget], Is.GreaterThan(2));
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

        private static List<Candidate> ResearchCandidates(ActorRules rules, IReadOnlyDictionary<string, int> steps)
        {
            var stance = new Stance(0.5, 1.0);
            return CandidateBuilder.Build(rules.Policy, steps, false, stance).Where(IsKeepOrResearch).ToList();
        }

        private static bool IsKeepOrResearch(Candidate item)
        {
            return item.Label.Kind == CandidateKind.Keep || item.Edit.Changes.ContainsKey(ResearchKeys.Budget);
        }

        private static FiscalPolicy PolicyWithBudget(FinanceModel finance, string countryId, int level)
        {
            var changes = new Dictionary<string, int> { { ResearchKeys.Budget, level } };
            return finance.Policy(countryId).With(changes);
        }

        private static Country CountryOf(ContentSet content, string countryId)
        {
            return content.Countries.Single(item => item.CountryId == countryId);
        }

        private static ContentSet Content()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            foreach (Country country in content.Countries)
            {
                country.Ledger.Add("pendidikan", 5000.0);
            }

            return content;
        }

        private static void RunMonths(ResearchStep step, IReadOnlyList<Country> countries, int months)
        {
            for (int month = 0; month < months; month++)
            {
                step.Month(countries);
            }
        }

        private static double[] PowersAfter(long seed, int months)
        {
            ContentSet content = Content();
            var step = new ResearchStep(content.Research!, content.Countries.Select(item => item.CountryId), seed);
            RunMonths(step, content.Countries, months);
            return step.Powers().OrderBy(item => item.Key).Select(item => item.Value).ToArray();
        }
    }
}
