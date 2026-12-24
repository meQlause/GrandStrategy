using System.Collections.Generic;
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
    public sealed class VictoryTests
    {
        private const string Winner = "bumira";
        private const string Loser = "cyrenex";
        private const string Money = "uang";

        [Test]
        public void AComputerWinnerTakesReparationsAndLeaves()
        {
            WarField field = Field(3, null);
            var land = field.Map.OwnedBy(Loser).ToList();
            field.Countries[Loser].Ledger.Add(Money, 100.0);
            double before = field.Countries[Loser].Ledger.Get(Money);
            Defeat(field);
            Assert.That(field.Map.HeldBy(Loser), Is.EquivalentTo(land));
            Assert.That(field.Countries[Loser].Ledger.Get(Money), Is.EqualTo(before * 0.9).Within(1e-9));
            Assert.That(field.Book.Fronts, Is.Empty);
            Assert.That(field.Book.HasTruce(Winner, Loser, field.Year + 9), Is.True);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Conquest), Is.False);
        }

        [Test]
        public void ThePlayerStillAnnexesAfterTheFirstTotalVictory()
        {
            WarField field = Field(3, Winner);
            Defeat(field);
            Assert.That(field.Map.OwnedBy(Loser), Is.Empty);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Conquest), Is.True);
        }

        [Test]
        public void RepeatedTotalDefeatsEndInAnnexation()
        {
            WarField field = Field(2, null);
            Defeat(field);
            Assert.That(field.Map.Holds(Loser), Is.True);
            Defeat(field);
            Assert.That(field.Map.OwnedBy(Loser), Is.Empty);
        }

        [Test]
        public void ABeatenCountryCountsAsInfluenceUntilTheTruceEnds()
        {
            WarField field = Field(3, null);
            double before = Sphere.Share(field, Winner);
            Defeat(field);
            double expected = 0.5 * field.Countries[Loser].Scale / field.Countries[Winner].Scale;
            Assert.That(Sphere.Share(field, Winner) - before, Is.EqualTo(expected).Within(1e-6));
            field.Year += 10;
            Assert.That(Sphere.Share(field, Winner), Is.EqualTo(before).Within(1e-9));
        }

        private static void Defeat(WarField field)
        {
            Front front = field.Book.Open(Winner, Loser, field.Year);
            foreach (string id in field.Map.OwnedBy(Loser).ToList())
            {
                field.Map.Occupy(id, Winner);
            }

            Victory.Claim(field, front, Winner, Loser);
        }

        private static WarField Field(int defeats, string? player)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            var reparations = new ReparationRules(0.1, new List<string> { Money });
            WarRules rules = world.Politics.War.WithSettlement(new SettlementRules(10, defeats, 0.5, reparations));
            var diplomacy = new DiplomacyStep(DiplomacyRules.None, 1);
            diplomacy.SetPlayerCountry(player);
            return new WarField(rules, models.War.Map, models.Trade.Relations, finance)
            {
                Fallback = finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                Diplomacy = diplomacy,
                PopulationId = world.Population.PopulationStockId,
                Year = 2000,
            };
        }
    }
}
