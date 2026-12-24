using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;
using Bundle = System.ValueTuple<GS.Sim.ModelSet, GS.Sim.ActorStep, GS.Sim.HistoryBook>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class SecessionTests
    {
        [Test]
        public void ConqueredCountryRevivesWhenAnnexedSeparatismCrossesThreshold()
        {
            ModelSet models = BuildModels(out _);
            Country parent = models.ById["bumira"];
            List<string> cyrenexProvinces = models.War.Map.OwnedBy("cyrenex").ToList();
            foreach (string id in cyrenexProvinces)
            {
                models.War.Map.Annex(id, "bumira");
            }

            Assert.That(models.IsLive("cyrenex"), Is.False);
            models.Focus!.Life.SeedSeparatism(cyrenexProvinces, 0.90);
            parent.Modifiers.Put(new Modifier("test_unrest", SocietyKeys.Stability, 0.2, 0.0));
            models.Society.ResetStability("bumira", 0.40);
            IReadOnlyList<string> events = new SecessionStep(models, 1, FailOnSpawn).Step(2016);

            Assert.That(events, Has.Some.Contains("cyrenex merdeka kembali dari bumira"));
            Assert.That(models.IsLive("cyrenex"), Is.True);
            Assert.That(models.War.Map.OwnedBy("cyrenex").Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(models.Trade.Relations.Get("cyrenex", "bumira"), Is.LessThan(0.0));
            Assert.That(models.Focus.Life.Separatism(cyrenexProvinces[0]), Is.EqualTo(0.0));
        }

        [Test]
        public void RevivalLeavesSameHomeNeighborsBelowNeighborThresholdWithParent()
        {
            ModelSet models = BuildModels(out _);
            Country parent = models.ById["bumira"];
            List<string> provinces = models.War.Map.OwnedBy("cyrenex").ToList();
            foreach (string id in provinces)
            {
                models.War.Map.Annex(id, "bumira");
            }

            models.Focus!.Life.SeedSeparatism(provinces, 0.10);
            string triggerId = provinces[0];
            models.Focus.Life.SeedSeparatism(new[] { triggerId }, 0.90);
            models.Society.ResetStability(parent.CountryId, 0.40);
            IReadOnlyList<string> events = new SecessionStep(models, 1, FailOnSpawn).Step(2016);

            Assert.That(events, Has.Some.Contains("cyrenex merdeka kembali"));
            Assert.That(models.War.Map.Owner(triggerId), Is.EqualTo("cyrenex"));
            bool neighborsStayed = provinces
                .Where(id => id != triggerId)
                .All(id => models.War.Map.Owner(id) == "bumira");
            Assert.That(neighborsStayed, Is.True);
        }

        [Test]
        public void SecessionStepSpawnsUniqueCountryAndLeavesParentAtLeastOneProvince()
        {
            ModelSet models = BuildModels(out ContentSet content);
            var actors = new ActorStep(models, new SeededRandom(3), 3, _ => new SilentSource());
            HistoryRules kept = content.World.Politics.Actors.Scoring.Forecast.Scale.History;
            var history = new HistoryBook(kept, content, models.Countries);
            List<string> provinces = models.War.Map.OwnedBy("ardenia").ToList();
            models.Focus!.Life.SeedSeparatism(provinces, 0.95);
            models.Society.ResetStability("ardenia", 0.25);

            Country? spawned = null;
            var bundle = (models, actors, history);
            Action<Country, string, SecessionRules> onSpawn = (child, from, _) =>
                spawned = Register(bundle, child, from);
            var step = new SecessionStep(models, 3, onSpawn);
            IReadOnlyList<string> events = step.Step(2015);

            Assert.That(spawned, Is.Not.Null);
            string expected = "negara baru " + spawned!.CountryId + " memisahkan diri dari ardenia";
            Assert.That(events, Has.Some.Contains(expected));
            Assert.That(models.War.Map.OwnedBy("ardenia").Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(models.IsLive("ardenia"), Is.True);
            Assert.That(models.IsLive(spawned.CountryId), Is.True);
            double relation = models.Trade.Relations.Get(spawned.CountryId, "ardenia");
            Assert.That(relation, Is.LessThan(0.0));

            actors.Run(2016);
            history.Record(0);
            Assert.That(models.Countries.Count, Is.EqualTo(4));
        }

        [Test]
        public void EndToEndSimulationWithSecessionRunsSmoothlyAndIsDeterministic()
        {
            string runA = RunSecessionCampaign(11);
            string runB = RunSecessionCampaign(11);
            Assert.That(runA, Is.EqualTo(runB));
            Assert.That(runA, Does.Contain("negara baru"));
        }

        private static void FailOnSpawn(Country country, string parentId, SecessionRules rules)
        {
            throw new InvalidOperationException("unexpected spawn for " + country.CountryId + " from " + parentId);
        }

        private static Country Register(Bundle bundle, Country created, string parentId)
        {
            SocialProfile profile = bundle.Item1.Society.ProfileOf(parentId);
            var childProfile = new SocialProfile(profile.Direction, 0.55, profile.Shares);
            bundle.Item1.Society.Register(created.CountryId, childProfile);
            FiscalPolicy policy = bundle.Item1.Finance.Policy(parentId).WithDebt(0.0);
            bundle.Item1.Finance.Register(created.CountryId, policy);
            bundle.Item1.Register(created);
            bundle.Item2.Register(created);
            bundle.Item3.Register(created);
            return created;
        }

        private static string RunSecessionCampaign(long seed)
        {
            string dir = WriteLowThresholdData();
            try
            {
                return RunFromDirectory(dir, seed);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        private static string RunFromDirectory(string directory, long seed)
        {
            ContentSet content = ContentLoader.Load(directory);
            var simulation = new Simulation(content, seed);
            var events = new List<string>();
            int maxCountries = 0;
            simulation.YearCompleted += (sender, snapshot) =>
            {
                events.AddRange(snapshot.SecessionEvents);
                maxCountries = snapshot.Countries.Count > maxCountries ? snapshot.Countries.Count : maxCountries;
            };
            simulation.Run(25);
            Assert.That(maxCountries, Is.GreaterThan(3));
            return string.Join("|", events);
        }

        private static string WriteLowThresholdData()
        {
            string source = DataDirectory.Find();
            string target = Path.Combine(Path.GetTempPath(), "gs-secession-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(target);
            foreach (string file in Directory.GetFiles(source, "*.json"))
            {
                File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
            }

            string focusPath = Path.Combine(target, "province-focus.json");
            string text = File.ReadAllText(focusPath);
            text = Swap(text, "\"rate\": 0.12,", "\"rate\": 0.8,");
            text = Swap(text, "\"threshold\": 0.4,", "\"threshold\": 0.95,");
            text = Swap(text, "\"threshold\": 0.85,", "\"threshold\": 0.05,");
            text = Swap(text, "\"maxParentStability\": 0.45,", "\"maxParentStability\": 0.95,");
            text = Swap(text, "\"neighborThreshold\": 0.55,", "\"neighborThreshold\": 0.04,");
            File.WriteAllText(focusPath, text);
            return target;
        }

        private static string Swap(string text, string oldText, string newText)
        {
            return text.Replace(oldText, newText, StringComparison.Ordinal);
        }

        private static ModelSet BuildModels(out ContentSet content)
        {
            content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
