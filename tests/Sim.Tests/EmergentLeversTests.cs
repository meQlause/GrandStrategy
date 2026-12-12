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
    public sealed class EmergentLeversTests
    {
        [Test]
        public void MilitaryQualityAffectsForecastMetricAndSwitchesBothWays()
        {
            ModelSet rich = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            rich.Finance.Adopt("ardenia", WithStep(rich.Finance, "ardenia", MilitaryKeys.Quality, 0));
            IReadOnlyList<Outlook> outlooks = ForecastLever(rich, "ardenia", MilitaryKeys.Quality);
            double keepPower = outlooks[0].Metrics[ActorKeys.Military];
            double finePower = outlooks[1].Metrics[ActorKeys.Military];
            Assert.That(finePower, Is.GreaterThan(keepPower));
            Verdict toFine = DecideLever(rich, "ardenia", MilitaryKeys.Quality);
            Assert.That(toFine.Chosen.Edit.Changes[MilitaryKeys.Quality], Is.EqualTo(1));

            ContentSet scarce = ContentLoader.Load(DataDirectory.Find());
            Country bumira = scarce.Countries.Single(item => item.CountryId == "bumira");
            bumira.Ledger.Remove("peralatan", bumira.Ledger.Get("peralatan"));
            bumira.Ledger.Add("pasukan", 400.0);
            ModelSet mass = CreateModels(scarce);
            mass.Finance.Adopt("bumira", WithStep(mass.Finance, "bumira", MilitaryKeys.Quality, 1));
            mass.Finance.Adopt("bumira", WithStep(mass.Finance, "bumira", MilitaryKeys.Mobilization, 4));
            Verdict toMass = DecideLever(mass, "bumira", MilitaryKeys.Quality);
            Assert.That(toMass.Chosen.Edit.Changes[MilitaryKeys.Quality], Is.EqualTo(0));
        }

        [Test]
        public void SanctionsRejectFriendlyTargetsWinAgainstEnemiesAndLiftInPeace()
        {
            ModelSet friendly = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            IReadOnlyList<Outlook> peaceOutlooks = ForecastLever(friendly, "ardenia", TradeKeys.Sanction + "cyrenex");
            Assert.That(peaceOutlooks[1].Metrics[ActorKeys.SanctionLeverage], Is.EqualTo(0.0));
            Verdict keepFriendly = DecideLever(friendly, "ardenia", TradeKeys.Sanction + "cyrenex");
            Assert.That(keepFriendly.Chosen.Label.Kind, Is.EqualTo(CandidateKind.Keep));

            string target = TradeKeys.Sanction + "bumira";
            ModelSet wartime = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            wartime.War.Book.Open("bumira", "cyrenex", 2000);
            wartime.Trade.Relations.Nudge("cyrenex", "bumira", new RelationCause(RelationKinds.War, "bumira", -0.4));
            Verdict sanctionEnemy = DecideLever(wartime, "cyrenex", target);
            Assert.That(sanctionEnemy.Chosen.Edit.Changes[target], Is.EqualTo(1));

            ModelSet postwar = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            postwar.Finance.Adopt("cyrenex", WithStep(postwar.Finance, "cyrenex", target, 1));
            var hit = new RelationCause(RelationKinds.Sanction, "cyrenex", -0.9);
            postwar.Trade.Relations.Nudge("bumira", "cyrenex", hit);
            Verdict liftSanction = DecideLever(postwar, "cyrenex", target);
            Assert.That(liftSanction.Chosen.Edit.Changes[target], Is.EqualTo(0));
        }

        [Test]
        public void ExportBanCanBeChosenDuringDomesticScarcity()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country ardenia = content.Countries.Single(item => item.CountryId == "ardenia");
            Country bumira = content.Countries.Single(item => item.CountryId == "bumira");
            ardenia.Ledger.Add("barang_industri", 400.0);
            ardenia.Ledger.Add("uang", 20000.0);
            ardenia.Ledger.Add("tabungan", 200000.0);
            ardenia.Modifiers.Put(new Modifier("test", "pabrik", 0.35, 0.0));
            bumira.Ledger.Remove("barang_industri", bumira.Ledger.Get("barang_industri"));
            bumira.Modifiers.Put(new Modifier("test", "pabrik", 0.0, 0.0));
            bumira.Ledger.Add("uang", 50000.0);
            ModelSet models = CreateModels(content);
            string target = TradeKeys.Ban + "barang_industri";
            string reserve = TradeKeys.Reserve + "barang_industri";
            models.Finance.Relieve("ardenia", new DebtRelief(1.0, 0.0));
            models.Finance.Adopt("ardenia", WithStep(models.Finance, "ardenia", FiscalPolicy.IncomeTax, 4));
            models.Finance.Adopt("ardenia", WithStep(models.Finance, "ardenia", FiscalPolicy.ConsumptionTax, 4));
            models.Finance.Adopt("ardenia", WithStep(models.Finance, "ardenia", reserve, 0));
            models.Finance.Adopt("ardenia", WithStep(models.Finance, "ardenia", target, 0));
            Verdict verdict = DecideLever(models, "ardenia", target);
            Assert.That(verdict.Chosen.Edit.Changes[target], Is.EqualTo(1));
        }

        private static IReadOnlyList<Outlook> ForecastLever(ModelSet models, string countryId, string target)
        {
            Country country = models.ById[countryId];
            IReadOnlyList<Candidate> candidates = LeverCandidates(models, countryId, target);
            Government government = InstallGovernment(models.Content.World.Politics.Actors, country);
            var partners = new HashSet<string>(models.Countries.Select(item => item.CountryId));
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, partners);
            return new CountryForecaster(models, country, government.Queue, plan).Forecast(candidates);
        }

        private static Verdict DecideLever(ModelSet models, string countryId, string target)
        {
            Country country = models.ById[countryId];
            IReadOnlyList<Candidate> candidates = LeverCandidates(models, countryId, target);
            Government government = InstallGovernment(models.Content.World.Politics.Actors, country);
            var partners = new HashSet<string>(models.Countries.Select(item => item.CountryId));
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, partners);
            var forecaster = new CountryForecaster(models, country, government.Queue, plan);
            ActorRules rules = models.Content.World.Politics.Actors;
            var standing = new Standing(models.Society.Read(countryId).Power, government.Leader, 2000, 1.0);
            var context = new DecisionContext(candidates, standing, forecaster, government.Capital);
            return new ForecastDecider(rules.Scoring, rules.Policy.Packages).Decide(context);
        }

        private static List<Candidate> LeverCandidates(ModelSet models, string countryId, string target)
        {
            ActorRules rules = models.Content.World.Politics.Actors;
            IReadOnlyDictionary<string, int> steps = models.Finance.Policy(countryId).Steps;
            var stance = new Stance(models.Society.Read(countryId).Direction, 1.0);
            return CandidateBuilder
                .Build(rules.Policy, steps, false, stance)
                .Where(item => item.Label.Kind == CandidateKind.Keep || item.Edit.Changes.ContainsKey(target))
                .ToList();
        }

        private static FiscalPolicy WithStep(FinanceModel finance, string countryId, string target, int step)
        {
            return finance.Policy(countryId).With(new Dictionary<string, int> { { target, step } });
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
