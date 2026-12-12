using System;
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
    public sealed class AnnexationPenaltyTests
    {
        [Test]
        public void KeepOccupiedPeaceAppliesReputationRelationStabilityCostAndSeparatism()
        {
            ModelSet models = Models();
            AnnexationRules rules = models.War.Rules.Annexation;
            Country bumira = SeedAnnexer(models, rules);
            double repBefore = bumira.Ledger.Get(rules.Reputation.ReputationStockId);
            double cyrenexBefore = models.Trade.Relations.Get("cyrenex", "bumira");
            double ardeniaBefore = models.Trade.Relations.Get("ardenia", "bumira");
            OccupyAndKeep(models, "ardenia", "ardenia_a3_1", "ardenia_a3_2");
            Assert.That(bumira.Ledger.Get(rules.Reputation.ReputationStockId), Is.LessThan(repBefore));
            Assert.That(models.Trade.Relations.Get("cyrenex", "bumira"), Is.LessThan(cyrenexBefore));
            Assert.That(models.Trade.Relations.Get("ardenia", "bumira"), Is.LessThan(ardeniaBefore));
            double expectedStability = 1.0 - (2 * rules.Stability.PerProvince);
            double actualStability = bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            Assert.That(actualStability, Is.EqualTo(expectedStability).Within(1e-9));
            Assert.That(models.Focus!.Life.Separatism("ardenia_a3_1"), Is.GreaterThanOrEqualTo(0.35));
            double moneyBefore = bumira.Ledger.Get(rules.Reputation.MoneyStockId);
            models.War.Tick(TickScheduler.Resolve(0), 1.0);
            double expectedMonthly = 2 * rules.Reputation.CostPerProvince / TickScheduler.MonthsPerYear;
            double spent = moneyBefore - bumira.Ledger.Get(rules.Reputation.MoneyStockId);
            Assert.That(spent, Is.GreaterThanOrEqualTo(expectedMonthly - 1e-6));
        }

        [Test]
        public void AnnexationBurdenDecaysYearlyAndClearsStabilityModifier()
        {
            ModelSet models = Models();
            Country bumira = models.ById["bumira"];
            OccupyAndKeep(models, "ardenia", "ardenia_a3_1");
            double initial = bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            Assert.That(initial, Is.LessThan(1.0));
            models.War.CloseYear();
            double afterOne = bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            Assert.That(afterOne, Is.GreaterThan(initial).And.LessThan(1.0));
            for (int year = 0; year < 4; year++)
            {
                models.War.CloseYear();
            }

            Assert.That(bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0), Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void TotalConquestTriggersAnnexationPenaltyAndSeedsSeparatism()
        {
            ModelSet models = Models();
            Country bumira = SeedAnnexer(models, models.War.Rules.Annexation);
            string repId = models.War.Rules.Annexation.Reputation.ReputationStockId;
            double repBefore = bumira.Ledger.Get(repId);
            double ardeniaBefore = models.Trade.Relations.Get("ardenia", "bumira");
            WarField field = ConquestField(models);
            Front front = field.Book.Fronts[0];
            front.Balance = field.Rules.Combat.Battle.CaptureAt - 0.001;
            FrontFight.Run(field, front, 1.0);
            Assert.That(field.Map.OwnedBy("cyrenex"), Is.Empty);
            Assert.That(bumira.Ledger.Get(repId), Is.LessThan(repBefore));
            Assert.That(field.Relations.Get("ardenia", "bumira"), Is.LessThan(ardeniaBefore));
            Assert.That(bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0), Is.LessThan(1.0));
            Assert.That(models.Focus!.Life.Separatism("cyrenex_c1_1"), Is.GreaterThanOrEqualTo(0.35));
        }

        [Test]
        public void ForecastReflectsAnnexationPenaltyWhenEvaluatingKeepOccupiedPeace()
        {
            Assert.That(ScoreKeepOccupied(true), Is.LessThan(ScoreKeepOccupied(false)));
        }

        private static Country SeedAnnexer(ModelSet models, AnnexationRules rules)
        {
            Country bumira = models.ById["bumira"];
            bumira.Ledger.Add(rules.Reputation.ReputationStockId, 100.0);
            bumira.Ledger.Add(rules.Reputation.MoneyStockId, 5000.0);
            return bumira;
        }

        private static void OccupyAndKeep(ModelSet models, string loser, params string[] provinces)
        {
            models.War.Book.Open("bumira", loser, 2000);
            foreach (string id in provinces)
            {
                models.War.Map.Occupy(id, "bumira");
            }

            var move = new WarMove(WarMoveKind.Accept, loser, PeaceTerms.KeepOccupied);
            models.War.Apply(move, "bumira", Array.Empty<ScoreTerm>());
        }

        private static double ScoreKeepOccupied(bool enablePenalty)
        {
            ContentSet content = LoadContent(enablePenalty);
            ModelSet models = Models(content);
            Country bumira = SeedAnnexer(models, content.World.Politics.War.Annexation);
            bumira.Ledger.Remove("pasukan", bumira.Ledger.Get("pasukan"));
            models.War.Book.Open("bumira", "ardenia", 2000);
            models.War.Map.Occupy("ardenia_a3_1", "bumira");
            models.War.Map.Occupy("ardenia_a3_2", "bumira");
            models.War.Map.Occupy("ardenia_a2_1", "bumira");
            return EvaluateKeepOccupied(content, models, bumira);
        }

        private static double EvaluateKeepOccupied(ContentSet content, ModelSet models, Country bumira)
        {
            ActorRules rules = content.World.Politics.Actors;
            var war = new WarContext(models.War.Rules, models.War.Map, models.War.Book, "bumira");
            var candidates = WarCandidates.Build(war, models.Finance.Policy("bumira").Steps, 1.0);
            Candidate keepOccupied = candidates.Single(IsKeepOccupied);
            var partners = new HashSet<string> { "bumira", "ardenia", "cyrenex" };
            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 4, partners);
            var forecaster = new CountryForecaster(models, bumira, new PolicyDesk(), plan);
            IReadOnlyList<Outlook> outlooks = forecaster.Forecast(new[] { Candidate.Keep, keepOccupied });
            var leaders = new LeaderStep(rules.Leaders, new SeededRandom(1));
            Leader leader = leaders.Install(bumira, new TermStart(2000, 1, new Dictionary<string, double>()));
            var standing = new Standing(models.Society.Read("bumira").Power, leader, 2000, 1.0);
            var context = new DecisionContext(new[] { Candidate.Keep, keepOccupied }, standing, forecaster, 5.0);
            return new CandidateScorer(rules.Scoring, context).Score(keepOccupied, outlooks[0], outlooks[1]).Total;
        }

        private static bool IsKeepOccupied(Candidate item) =>
            item.Edit.War?.Kind == WarMoveKind.Propose && item.Edit.War.Terms == PeaceTerms.KeepOccupied;

        private static ContentSet LoadContent(bool enablePenalty)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            if (enablePenalty)
            {
                return content;
            }

            WorldRules world = content.World;
            WarRules war = world.Politics.War.WithAnnexation(AnnexationRules.None);
            var politics = new PoliticsSetup(world.Politics.Society, world.Politics.Actors, war);
            return content.WithWorld(new WorldRules(world.Weather, world.Population, world.Economy, politics));
        }

        private static WarField ConquestField(ModelSet models)
        {
            TerritoryMap map = models.War.Map;
            foreach (string province in map.OwnedBy("cyrenex").Where(id => id != "cyrenex_c1_1"))
            {
                map.Occupy(province, "bumira");
            }

            var field = new WarField(models.War.Rules, map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = models.ById,
                PopulationId = models.Content.World.Population.PopulationStockId,
                Book = new WarBook(),
                SeparatismSeeder = models.Focus!.Life.SeedSeparatism,
            };
            field.Book.Open("bumira", "cyrenex", 2000);
            return field;
        }

        private static ModelSet Models() => Models(ContentLoader.Load(DataDirectory.Find()));

        private static ModelSet Models(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
