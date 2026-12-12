using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProvinceDamageTests
    {
        [Test]
        public void TheSimulationReportsNoDamageBeforeFightingStarts()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            string province = content.Countries[0].Provinces[0].ProvinceId;
            var simulation = new GS.Sim.Simulation(content, 1);

            Assert.That(simulation.ReadProvinceDamage(province, "produksi"), Is.Zero);
        }

        [Test]
        public void TheaterDamageAccumulatesWithoutChangingControl()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var map = new TerritoryMap(content.Countries);
            var damage = new GS.War.ProvinceDamage(content.World.Politics.War.Combat.Field.Damage);
            string province = map.HeldBy("cyrenex").First();

            damage.Inflict(province, "produksi", 0.5);
            damage.Inflict(province, "produksi", 0.5);

            Assert.That(damage.Read(province, "produksi"), Is.EqualTo(0.75));
            Assert.That(damage.Read(province, "infrastruktur"), Is.Zero);
            Assert.That(map.Controller(province), Is.EqualTo("cyrenex"));
        }

        [Test]
        public void ReconstructionSpendsMaterialsOnlyWhenTheControllerCanFundTheRecipe()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var map = new TerritoryMap(content.Countries);
            var damage = new GS.War.ProvinceDamage(content.World.Politics.War.Combat.Field.Damage);
            var countries = content.Countries.ToDictionary(country => country.CountryId);
            string province = map.HeldBy("cyrenex").First();
            damage.Capture(province);
            map.Annex(province, "bumira");
            Country controller = countries["bumira"];
            StockLedger ledger = controller.Ledger;
            string material = "barang_industri";
            ledger.Remove(material, ledger.Get(material));
            double original = damage.Read(province, "produksi");

            damage.Month(map, countries);
            Assert.That(original, Is.Positive);
            Assert.That(damage.Read(province, "produksi"), Is.EqualTo(original));
            Assert.That(controller.Modifiers.Resolve("pabrik", 1.0), Is.LessThan(1.0));
            Assert.That(controller.Modifiers.Resolve(MilitaryKeys.SupplyAccess, 1.0), Is.LessThan(1.0));
            Assert.That(controller.Modifiers.Resolve(SocietyKeys.LivingStandard, 1.0), Is.LessThan(1.0));

            ledger.Add(material, 1000.0);
            ledger.Add("uang", 10000.0);
            ledger.Add("pekerja", 1000.0);
            damage.Month(map, countries);
            Assert.That(damage.Read(province, "produksi"), Is.LessThan(original));
            Assert.That(ledger.Get(material), Is.LessThan(1000.0));
        }

        [Test]
        public void ForecastDamageUsesAnIndependentCopy()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var damage = new GS.War.ProvinceDamage(content.World.Politics.War.Combat.Field.Damage);
            string province = content.Countries[0].Provinces[0].ProvinceId;
            damage.Capture(province);
            double original = damage.Read(province, "produksi");

            GS.War.ProvinceDamage forecast = damage.Fork();
            forecast.Capture(province);

            Assert.That(damage.Read(province, "produksi"), Is.EqualTo(original));
            Assert.That(forecast.Read(province, "produksi"), Is.GreaterThan(original));
        }
    }
}
