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
    public sealed class ProvinceFocusTests
    {
        [Test]
        public void FocusFollowsTerrainAndAnOwnedProvinceCanBeOverridden()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1, _ => new SilentSource());
            Province mountain = content.Countries[0].Provinces.First(item => item.Terrain == "gunung");
            string id = mountain.ProvinceId;
            double before = simulation.ReadProvinceCapacity(id, "pembangkit");

            Assert.That(simulation.ReadProvinceFocus(id), Is.EqualTo("energi_tambang"));
            Assert.That(simulation.SetProvinceFocus("bumira", id, "pangan"), Is.False);
            Assert.That(simulation.SetProvinceFocus("ardenia", id, "unknown"), Is.False);
            Assert.That(simulation.SetProvinceFocus("ardenia", id, "pangan"), Is.True);
            Assert.That(simulation.ReadProvinceFocus(id), Is.EqualTo("pangan"));
            Assert.That(simulation.ReadProvinceCapacity(id, "pembangkit"), Is.LessThan(before));
        }

        [Test]
        public void OccupiedCapacityIsCountedOnceAndDamageFollowsTheProvinceInForecasts()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = Build(content);
            Country home = content.Countries[0];
            Country holder = content.Countries[1];
            string id = home.Provinces[0].ProvinceId;
            const string recipe = "pembangkit";
            double local = models.Focus!.Contribution(id, recipe);
            double original = models.Focus.Capacity(home, recipe);
            models.War.Map.Occupy(id, holder.CountryId);

            Assert.That(models.Focus.Capacity(home, recipe), Is.EqualTo(original - local).Within(1e-8));
            OccupationRates rates = models.War.Rules.Terms.Occupation.Rates;
            Assert.That(models.Focus.Contribution(id, recipe), Is.EqualTo(local * rates.Levy * rates.Efficiency));

            ModelSet branch = models.Fork(holder.CountryId, new[] { home.CountryId, holder.CountryId });
            branch.War.Damage.Inflict(id, "infrastruktur", 0.5);
            Assert.That(branch.Focus!.Contribution(id, recipe), Is.LessThan(models.Focus.Contribution(id, recipe)));
            Assert.That(models.War.Damage.Read(id, "infrastruktur"), Is.Zero);
        }

        private static ModelSet Build(ContentSet content)
        {
            WorldRules rules = content.World;
            var economy = new FinanceModel(rules.Economy.Finance, content.Recipes, rules.Population);
            var society = new SocietyModel(rules.Politics.Society, rules.Population.PopulationStockId);
            return new ModelSet(content, society, economy, new TierRunner(content));
        }
    }
}
