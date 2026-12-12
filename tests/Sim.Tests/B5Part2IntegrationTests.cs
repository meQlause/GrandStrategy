using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using GS.Actors;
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
    public sealed class B5Part2IntegrationTests
    {
        [Test]
        public void CapitalDiminishingReducesYieldAndAppliesUpkeepAtHighRatio()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            CapitalDiminishingRules rules = content.World.Economy.Finance.Rules.CapitalDiminishing;
            Assert.That(rules.IsActive, Is.True);
            Assert.That(rules.ReturnFactor(4.0), Is.LessThan(rules.ReturnFactor(0.2)));
            Assert.That(rules.MonthlyUpkeepRate(0.2), Is.EqualTo(0.0));
            Assert.That(rules.MonthlyUpkeepRate(4.0), Is.GreaterThan(0.0));
            double lowGain = MeasureCapitalDelta(content, 100.0);
            double highGain = MeasureCapitalDelta(content, 200000.0);
            Assert.That(highGain, Is.LessThan(lowGain));
        }

        [Test]
        public void AllianceAndOrganizationOverstretchAddsCapitalPenaltyAndDues()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var diplomacy = new DiplomacyStep(content.Diplomacy, 1);
            Country ardenia = content.Countries.Single(item => item.CountryId == "ardenia");
            string moneyId = content.World.Economy.Finance.Rules.Money.FundsStockId;
            double beforeMoney = ardenia.Ledger.Get(moneyId);
            diplomacy.Book.AddAlliance("ardenia", "bumira");
            diplomacy.Book.AddAlliance("ardenia", "cyrenex");
            double atFreePenalty = diplomacy.SovereigntyPenalty("ardenia");
            diplomacy.Book.Organizations.Create("ardenia", "bumira", "aliansi_militer", 2005);
            double overPenalty = diplomacy.SovereigntyPenalty("ardenia");
            diplomacy.ApplyMonthly(ardenia, moneyId);
            Assert.That(overPenalty, Is.GreaterThan(atFreePenalty));
            Assert.That(ardenia.Ledger.Get(moneyId), Is.LessThan(beforeMoney));
        }

        [Test]
        public void RevivalResetsDebtCrisisQueueAndGrantsTruce()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            var actors = new ActorStep(models, new SeededRandom(2), 2, _ => new SilentSource());
            PrepareRevivalScenario(models, actors);
            Assert.That(models.Finance.Read("cyrenex").Debt, Is.GreaterThan(0.0));
            Assert.That(models.Finance.Read("cyrenex").IsInCrisis, Is.True);
            var step = new SecessionStep(models, 1, (_, _, _) => { }, actors.ResetForRevival);
            IReadOnlyList<string> events = step.Step(2015);
            Assert.That(events, Has.Some.Contains("cyrenex merdeka kembali dari bumira"));
            Assert.That(models.Finance.Read("cyrenex").Debt, Is.EqualTo(0.0));
            Assert.That(models.Finance.Read("cyrenex").IsInCrisis, Is.False);
            Assert.That(actors.Desk("cyrenex").Count, Is.EqualTo(0));
            Assert.That(models.War.Book.HasTruce("cyrenex", "bumira", 2016), Is.True);
            models.War.SetYear(2016);
            var declare = new WarMove(WarMoveKind.Declare, "cyrenex", PeaceTerms.StatusQuo);
            models.War.Apply(declare, "bumira", Array.Empty<ScoreTerm>());
            Assert.That(models.War.Book.IsAtWar("cyrenex"), Is.False);
        }

        [Test]
        public void DiseaseOutbreakLeaveOptionUsesSafeStockRatioForSmallCountry()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            EventCatalog catalog = EventLoader.Load(DataDirectory.Find(), content);
            EventDefinition outbreak = catalog.Get("wabah_penyakit");
            EventChoice leave = outbreak.Choices.Single(item => item.ChoiceId == "biarkan");
            Assert.That(leave.Outcome.StockChanges.ContainsKey("pekerja"), Is.False);
            Assert.That(leave.Outcome.StockRatios["pekerja"], Is.EqualTo(-0.04));
            var ledger = new StockLedger();
            ledger.Add("pekerja", 50.0);
            var small = new Country("mini", ledger, new Dictionary<string, double>(), new List<Province>());
            var modifiers = new List<Modifier>();
            var grant = new ChoiceGrant(leave.Outcome.StockChanges, modifiers);
            grant.WithStockRatios(leave.Outcome.StockRatios).ApplyTo(small);
            Assert.That(small.Ledger.Get("pekerja"), Is.EqualTo(48.0).Within(1e-9));
        }

        [Test]
        public void CivilianRecipesHaveLowerPriorityNumberThanMilitaryRecipes()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            string[] civilian = { "pertanian", "tambang", "pembangkit", "pabrik_cip", "pusat_data", "pabrik" };
            string[] military =
            {
                "amunisi",
                "bahan_bakar",
                "armada",
                "pesawat",
                "pertahanan_udara",
                "rudal",
                "hulu_ledak",
            };
            int maxCivilian = content
                .Recipes.Where(item => civilian.Contains(item.RecipeId))
                .Max(item => item.Priority);
            int minMilitary = content
                .Recipes.Where(item => military.Contains(item.RecipeId))
                .Min(item => item.Priority);
            Assert.That(maxCivilian, Is.LessThan(minMilitary));
        }

        [Test]
        public void FullSimulationIsByteForByteDeterministic()
        {
            byte[] first = CaptureRunBytes(19, 15);
            byte[] second = CaptureRunBytes(19, 15);
            Assert.That(first, Is.EqualTo(second));
            Assert.That(first.Length, Is.GreaterThan(100));
        }

        private static Dictionary<string, double> FullCoverage(PopulationRules population) =>
            population.Needs.ToDictionary(need => need.StockId, _ => 1.0);

        private static double MeasureCapitalDelta(ContentSet content, double initialCapital)
        {
            var finance = new FinanceModel(content.World.Economy.Finance, content.Recipes, content.World.Population);
            Country source = content.Countries.Single(item => item.CountryId == "ardenia");
            Country copy = source.Clone();
            copy.Ledger.Clear("modal");
            copy.Ledger.Add("modal", initialCapital);
            copy.Record(new RecipeRun("pertanian", 2000.0, null));
            finance.BeginMonth(copy);
            finance.EndMonth(copy, FullCoverage(content.World.Population), 0.6);
            return copy.Ledger.Get("modal") - initialCapital;
        }

        private static void PrepareRevivalScenario(ModelSet models, ActorStep actors)
        {
            Country cyrenex = models.ById["cyrenex"];
            cyrenex.Record(new RecipeRun("pertanian", 500.0, null));
            models.Finance.Relieve("cyrenex", new DebtRelief(0.0, 0.9, 0.0));
            models.Finance.BeginMonth(cyrenex);
            models.Finance.EndMonth(cyrenex, FullCoverage(models.Content.World.Population), 0.3);
            models.Finance.CloseYear(cyrenex);
            List<string> cyrenexProvinces = models.War.Map.OwnedBy("cyrenex").ToList();
            foreach (string id in cyrenexProvinces)
            {
                models.War.Map.Annex(id, "bumira");
            }

            cyrenex.Ledger.Add("modal", 5000.0);
            actors.Desk("cyrenex").Add(new PolicyEdit(new Dictionary<string, int>(), null), 3);
            models.Focus!.Life.SeedSeparatism(cyrenexProvinces, 0.90);
            models.Society.ResetStability("bumira", 0.40);
        }

        private static byte[] CaptureRunBytes(long seed, int years)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            EventCatalog catalog = EventLoader.Load(DataDirectory.Find(), content);
            var simulation = new Simulation(content, seed, null, catalog);
            var builder = new StringBuilder();
            simulation.YearCompleted += (_, snapshot) => AppendSnapshot(builder, snapshot);
            simulation.Run(years);
            return Encoding.UTF8.GetBytes(builder.ToString());
        }

        private static void AppendSnapshot(StringBuilder builder, YearSnapshotEventArgs snapshot)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            builder.Append(snapshot.Year.ToString(culture)).Append('|');
            foreach (CountrySnapshot country in snapshot.Countries)
            {
                builder
                    .Append(country.CountryId)
                    .Append(':')
                    .Append(country.Society.Direction.ToString("R", culture))
                    .Append(':')
                    .Append(country.Corruption.ToString("R", culture))
                    .Append(':')
                    .Append(country.ElderlyShare.ToString("R", culture))
                    .Append(':')
                    .Append(country.Inflation.ToString("R", culture))
                    .Append(':')
                    .Append(country.Finance.Debt.ToString("R", culture))
                    .Append(';');
            }

            builder.AppendLine(string.Join(",", snapshot.SecessionEvents));
        }
    }
}
