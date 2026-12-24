using System;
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
    public sealed class FrontReaderTests
    {
        [Test]
        public void LandFrontNamesTheProvinceEachSideIsTryingToTake()
        {
            ModelSet models = Models();
            string own = models.War.Map.HeldBy("ardenia").First(id => Touches(models.War.Map, id, "bumira"));
            string goal = models
                .War.Map.Province(own)
                .NeighbourIds.First(id => id.StartsWith("bumira", StringComparison.Ordinal));
            Front front = models.War.Book.Open("ardenia", "bumira", TickScheduler.StartYear);
            front.Balance = models.War.Rules.Combat.Battle.CaptureAt * 0.5;

            FrontReading reading = FrontReader.Read(models.War).Single();

            Assert.That(reading.IsSea, Is.False);
            Assert.That(reading.Progress, Is.EqualTo(0.5).Within(1e-9));
            Assert.That(reading.SideA.GoalId, Is.EqualTo(goal));
            Assert.That(reading.SideB.CanPush, Is.True);
            Assert.That(reading.SideA.Held, Is.EquivalentTo(models.War.Map.HeldBy("ardenia")));
        }

        [Test]
        public void SeaFrontWithoutFleetSuperiorityHasNoGoal()
        {
            ModelSet models = Models();
            models.War.Map.Occupy("ardenia_a3_1", "cyrenex");
            models.War.Book.Open("ardenia", "bumira", TickScheduler.StartYear);
            string fleetId = models.War.Rules.Combat.Field.Naval.Fleet.StockId;
            foreach (string id in new[] { "ardenia", "bumira" })
            {
                StockLedger ledger = models.ById[id].Ledger;
                ledger.Remove(fleetId, ledger.Get(fleetId));
            }

            FrontReading reading = FrontReader.Read(models.War).Single();

            Assert.That(reading.IsSea, Is.True);
            Assert.That(reading.SideA.CanPush, Is.False);
            Assert.That(reading.SideB.CanPush, Is.False);
        }

        [Test]
        public void MovedGroundReportsHomeOwnerAndController()
        {
            ModelSet models = Models();
            models.War.Map.Occupy("ardenia_a3_1", "cyrenex");

            GroundReading ground = FrontReader.Moved(models.War).Single();

            Assert.That(ground.ProvinceId, Is.EqualTo("ardenia_a3_1"));
            Assert.That(ground.HomeId, Is.EqualTo("ardenia"));
            Assert.That(ground.OwnerId, Is.EqualTo("ardenia"));
            Assert.That(ground.ControllerId, Is.EqualTo("cyrenex"));
            Assert.That(ground.IsOccupied, Is.True);
        }

        [Test]
        public void OccupiedCountryShowsAsControlledByTheOccupier()
        {
            ModelSet models = Models();
            models.War.Book.Postwar.Open(new PostwarOccupation("ardenia", "bumira", 2000, 2003));

            var ground = FrontReader.Moved(models.War);

            Assert.That(ground.Select(item => item.ProvinceId), Is.EquivalentTo(models.War.Map.HeldBy("bumira")));
            Assert.That(ground.All(item => item.OwnerId == "bumira" && item.ControllerId == "ardenia"), Is.True);
        }

        private static bool Touches(TerritoryMap map, string provinceId, string enemyId) =>
            map.Province(provinceId).NeighbourIds.Any(next => map.Controller(next) == enemyId);

        private static ModelSet Models()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
