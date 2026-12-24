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

        [TestCase(null)]
        [TestCase(Winner)]
        [TestCase(Loser)]
        public void ATotalVictoryStartsAnOccupationAndTheLoserKeepsItsLand(string? player)
        {
            WarField field = Field(3, player);
            var land = field.Map.OwnedBy(Loser).ToList();
            Defeat(field);
            Assert.That(field.Map.HeldBy(Loser), Is.EquivalentTo(land));
            Assert.That(field.Book.Postwar.Of(Loser)!.OccupierId, Is.EqualTo(Winner));
            Assert.That(field.Book.Fronts, Is.Empty);
            Assert.That(field.Book.HasTruce(Winner, Loser, field.Year + 9), Is.True);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Conquest), Is.False);
        }

        [Test]
        public void ThePlayerMayAnnexAnOccupiedCountry()
        {
            WarField field = Field(1, Winner);
            Defeat(field);
            Release(field, WarMoveKind.AnnexOccupied);
            Assert.That(field.Map.OwnedBy(Loser), Is.Empty);
            Assert.That(field.Book.Postwar.All, Is.Empty);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Conquest), Is.True);
        }

        [Test]
        public void ThePlayerMayLeaveEarly()
        {
            WarField field = Field(3, Winner);
            Defeat(field);
            Release(field, WarMoveKind.LeaveOccupied);
            Assert.That(field.Map.Holds(Loser), Is.True);
            Assert.That(field.Book.Postwar.All, Is.Empty);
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
            double before = Sphere.Of(field, Winner);
            Defeat(field);
            double expected = 0.5 * field.Countries[Loser].Scale / field.Countries[Winner].Scale;
            Assert.That(Sphere.Of(field, Winner) - before, Is.EqualTo(expected).Within(1e-6));
            field.Year += 10;
            Assert.That(Sphere.Of(field, Winner), Is.EqualTo(before).Within(1e-9));
        }

        private static void Release(WarField field, WarMoveKind kind) =>
            WarResolution.Apply(
                field,
                new WarMove(kind, Loser, PeaceTerms.StatusQuo),
                Winner,
                new List<GS.Actors.ScoreTerm>()
            );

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
            var occupation = new PostwarRules(3, 0.15, new GarrisonRules(0.01, 0.01, 0.8), 0.3);
            WarRules rules = world.Politics.War.WithSettlement(new SettlementRules(10, defeats, 0.5, occupation));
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
