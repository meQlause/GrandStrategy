using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DroneStrikeTests
    {
        private const string Attacker = "ind";
        private const string Defender = "chn";
        private const string Troops = "pasukan";

        [Test]
        public void DronesKillTroopsAndAreUsedUp()
        {
            WarField field = Field(200.0, 0.0);
            double troops = Stock(field, Defender, Troops);
            Fly(field);
            Assert.That(Stock(field, Defender, Troops), Is.LessThan(troops));
            Assert.That(Stock(field, Attacker, "drone"), Is.LessThan(200.0));
        }

        [Test]
        public void NoDronesMeansNoLosses()
        {
            WarField field = Field(0.0, 0.0);
            double troops = Stock(field, Defender, Troops);
            Fly(field);
            Assert.That(Stock(field, Defender, Troops), Is.EqualTo(troops));
        }

        [Test]
        public void AirDefenseSavesTroopsButCostsAirDefense()
        {
            WarField open = Field(200.0, 0.0);
            WarField shut = Field(200.0, 4000.0);
            Fly(open);
            Fly(shut);
            Assert.That(Stock(shut, Defender, Troops), Is.GreaterThan(Stock(open, Defender, Troops)));
            Assert.That(Stock(shut, Attacker, "drone"), Is.LessThan(Stock(open, Attacker, "drone")));
            Assert.That(Stock(shut, Defender, "pertahanan_udara"), Is.LessThan(4000.0));
        }

        [Test]
        public void JammersStopMoreDronesAndSturdierDronesPassMore()
        {
            WarField plain = Field(200.0, 0.0);
            WarField jammed = Field(200.0, 0.0);
            WarField sturdy = Field(200.0, 0.0);
            Boost(jammed, Defender, TechTargets.DroneScreen);
            Boost(sturdy, Attacker, TechTargets.DroneSurvival);
            Fly(plain);
            Fly(jammed);
            Fly(sturdy);
            Assert.That(Stock(jammed, Defender, Troops), Is.GreaterThan(Stock(plain, Defender, Troops)));
            Assert.That(Stock(sturdy, Defender, Troops), Is.LessThan(Stock(plain, Defender, Troops)));
        }

        [Test]
        public void NoCountryBuildsDronesBeforeItKnowsHow()
        {
            Simulation sim = DollarFixture.Run(DollarFixture.Content(), 8);
            foreach (Country country in sim.Countries)
            {
                bool knows = sim.Tech!.Knows(country.CountryId, "drone_pengintai");
                Assert.That(knows || country.Ledger.Get("drone") <= 0.0, Is.True, country.CountryId);
            }

            Assert.That(sim.Countries.Any(country => country.Ledger.Get("drone") > 0.0), Is.True);
        }

        private static void Fly(WarField field) => DroneStrike.Run(field, field.Book.Fronts[0], 4.0);

        private static void Boost(WarField field, string countryId, string target) =>
            field.Countries[countryId].Modifiers.Put("test", target, 3.0, 0.0);

        private static double Stock(WarField field, string countryId, string stock) =>
            field.Countries[countryId].Ledger.Get(stock);

        private static void Set(WarField field, string countryId, string stock, double amount)
        {
            StockLedger ledger = field.Countries[countryId].Ledger;
            ledger.Remove(stock, ledger.Get(stock));
            ledger.Add(stock, amount);
        }

        private static WarField Field(double drones, double defense)
        {
            ContentSet content = DollarFixture.Content();
            ModelSet models = DollarFixture.Models(content);
            var field = new WarField(content.World.Politics.War, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = content.World.Population.PopulationStockId,
                Book = new WarBook(),
                Focus = content.ProvinceFocus,
                FocusReader = models.Focus == null ? null : models.Focus.Read,
            };
            field.Book.Open(Attacker, Defender, 2000);
            Set(field, Attacker, "drone", drones);
            Set(field, Attacker, "amunisi", 10000.0);
            Set(field, Attacker, "energi", 10000.0);
            Set(field, Defender, "drone", 0.0);
            Set(field, Defender, "pertahanan_udara", defense);
            return field;
        }
    }
}
