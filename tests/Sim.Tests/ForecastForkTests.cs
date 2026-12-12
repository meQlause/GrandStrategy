using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ForecastForkTests
    {
        [Test]
        public void SelectiveResearchAndProvinceForksMatchFullForecastDeterministically()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.Research = new ResearchStep(content.Research!, models.Countries.Select(item => item.CountryId), 9);
            models.War.SetResearch(models.Research);
            models.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.35);
            models.War.Damage.Inflict("cyrenex_c1_1", "produksi", 0.45);
            var active = new[] { "ardenia", "bumira" };
            ResearchStep fullResearch = models.Research.Fork();
            ResearchStep slimResearch = models.Research.Fork(active);
            var ardenia = new[] { models.ById["ardenia"] };
            fullResearch.Month(ardenia, models.Finance);
            slimResearch.Month(ardenia, models.Finance);
            Assert.That(slimResearch.Knowledge("ardenia"), Is.EqualTo(fullResearch.Knowledge("ardenia")).Within(1e-12));
            Assert.That(slimResearch.Powers()["ardenia"], Is.EqualTo(fullResearch.Powers()["ardenia"]).Within(1e-12));
            Assert.That(slimResearch.Powers()["cyrenex"], Is.EqualTo(fullResearch.Powers()["cyrenex"]).Within(1e-12));
            ModelSet first = models.Fork("ardenia", active);
            ModelSet second = models.Fork("ardenia", active);
            double firstCap = first.Focus!.Capacity(models.ById["ardenia"], "pabrik");
            double secondCap = second.Focus!.Capacity(models.ById["ardenia"], "pabrik");
            Assert.That(firstCap, Is.EqualTo(secondCap).Within(1e-12));
            Assert.That(first.War.Damage.Read("ardenia_a1_1", "produksi"), Is.EqualTo(0.35).Within(1e-12));
            Assert.That(first.War.Damage.Read("cyrenex_c1_1", "produksi"), Is.EqualTo(0.0));
        }

        [Test]
        public void FullSimulationWithSelectiveForksRemainsDeterministicAcrossSeeds()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var first = new Simulation(content, 3);
            var second = new Simulation(content, 3);
            first.Run(8);
            second.Run(8);
            foreach (Country country in first.Countries)
            {
                Country match = second.Countries.Single(item => item.CountryId == country.CountryId);
                Assert.That(country.Ledger.Get("uang"), Is.EqualTo(match.Ledger.Get("uang")).Within(1e-12));
                Assert.That(country.Ledger.Get("pekerja"), Is.EqualTo(match.Ledger.Get("pekerja")).Within(1e-12));
            }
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
