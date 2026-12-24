using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProvinceLandTests
    {
        private const string Province = "idn_p1";

        [Test]
        public void WealthRaisesTheLevelOfAProvince()
        {
            ProvinceLandRules rules = DollarFixture.Content().ProvinceLand;
            var profile = new ProvinceProfileValues { Education = 0.5, Health = 0.5 };
            double poor = ProvinceLandStep.Level(500.0, profile, rules);
            double rich = ProvinceLandStep.Level(30000.0, profile, rules);
            Assert.That(rich, Is.GreaterThan(poor));
            Assert.That(ProvinceLandStep.Level(1e9, profile, rules), Is.LessThanOrEqualTo(1.0));
        }

        [Test]
        public void CitiesGrowFasterThanTheyFade()
        {
            ProvinceLandRules rules = DollarFixture.Content().ProvinceLand;
            double gained = ProvinceLandStep.Near(1.0, 2.0, rules) - 1.0;
            double lost = 1.0 - ProvinceLandStep.Near(1.0, 0.0, rules);
            Assert.That(gained, Is.GreaterThan(lost));
            Assert.That(lost, Is.GreaterThan(0.0));
        }

        [Test]
        public void AnOccupiedProvinceDoesNotGrow()
        {
            ModelSet models = Ready();
            double before = Read(models).Footprint;
            models.War.Map.Occupy(Province, "jpn");
            Grow(models);
            Assert.That(Read(models).Footprint, Is.LessThanOrEqualTo(before));
        }

        [Test]
        public void LosingPeopleShrinksTheCitySlowly()
        {
            ModelSet models = Ready();
            double before = Read(models).Footprint;
            Country home = models.Countries.First(item => item.CountryId == "idn");
            string people = models.Focus!.Rules.Life.PopulationId;
            home.Ledger.Remove(people, home.Ledger.Get(people) * 0.5);
            models.Land.CloseYear(models.Countries, models);
            Assert.That(Read(models).Footprint, Is.InRange(before * 0.98, before * 0.9999));
        }

        [Test]
        public void ASavedGameLoadsWithTheSameLand()
        {
            Simulation sim = DollarFixture.Run(DollarFixture.Content(), 110);
            SaveState save = SaveState.FromJson(SaveService.Save(sim).ToJson());
            Simulation loaded = SaveService.Load(DollarFixture.Content(), save);
            Assert.That(Numbers(loaded), Is.EqualTo(Numbers(sim)));
            Assert.That(Numbers(sim), Is.Not.Empty);
        }

        [Test]
        public void ReadingTheLandDoesNotChangeTheSimulation()
        {
            Simulation with = DollarFixture.Run(DollarFixture.Content(), 110);
            Simulation without = DollarFixture.Run(ContentWithoutLand(), 110);
            Assert.That(without.ReadProvinceLands(), Is.Empty);
            Assert.That(Stocks(without), Is.EqualTo(Stocks(with)));
        }

        private static ContentSet ContentWithoutLand()
        {
            string source = Path.Combine(DataDirectory.Find(), "..", "world2000_subset");
            string folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            foreach (string file in Directory.GetFiles(source, "*.json"))
            {
                string name = Path.GetFileName(file);
                if (name != "province-land.json")
                {
                    File.Copy(file, Path.Combine(folder, name));
                }
            }

            ContentSet content = ContentLoader.Load(folder);
            Directory.Delete(folder, true);
            return content;
        }

        private static ModelSet Ready()
        {
            ModelSet models = DollarFixture.Models(DollarFixture.Content());
            models.Land.CloseYear(models.Countries, models);
            return models;
        }

        private static void Grow(ModelSet models)
        {
            Country home = models.Countries.First(item => item.CountryId == "idn");
            string people = models.Focus!.Rules.Life.PopulationId;
            home.Ledger.Add(people, home.Ledger.Get(people));
            models.Land.CloseYear(models.Countries, models);
        }

        private static ProvinceLandReading Read(ModelSet models) =>
            models.Land.Snapshot().First(item => item.ProvinceId == Province);

        private static List<double> Numbers(Simulation sim) =>
            sim.ReadProvinceLands().SelectMany(item => new[] { item.Development, item.Footprint, item.Ruin }).ToList();

        private static List<double> Stocks(Simulation sim) =>
            sim.Countries.SelectMany(item => sim.Stocks.Select(stock => item.Ledger.Get(stock.StockId))).ToList();
    }
}
