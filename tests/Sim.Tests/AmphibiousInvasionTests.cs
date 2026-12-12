using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class AmphibiousInvasionTests
    {
        [Test]
        public void MaritimeNeighboursWithoutALandBorderAppearInActivePartnersAndWarCandidates()
        {
            WarField field = MaritimeField(out ModelSet models);
            Assert.That(FrontLine.Border(field.Map, "ardenia", "bumira"), Is.Empty);
            Assert.That(ActivePartners.For(models, "ardenia"), Does.Contain("bumira"));

            var context = new WarContext(field.Rules, field.Map, new WarBook(), "ardenia");
            IReadOnlyList<Candidate> built = WarCandidates.Build(context, new Dictionary<string, int>(), 1.0);
            var targets = built
                .Where(item => item.Edit.War?.Kind == WarMoveKind.Declare)
                .Select(item => item.Edit.War!.TargetId)
                .ToList();
            Assert.That(targets, Does.Contain("bumira"));
        }

        [Test]
        public void AmphibiousInvasionStallsWhenAttackerLacksNavalSuperiority()
        {
            WarField field = MaritimeField(out _);
            Front front = field.Book.Open("ardenia", "bumira", TickScheduler.StartYear);
            Country attacker = field.Countries["ardenia"];
            Country defender = field.Countries["bumira"];
            SetArmy(attacker, field.Rules, 500.0, 20.0);
            SetArmy(defender, field.Rules, 10.0, 20.0);

            for (int week = 0; week < 20; week++)
            {
                FrontFight.Run(field, front, 1.0);
            }

            Assert.That(field.Map.Controller("bumira_b4_1"), Is.EqualTo("bumira"));
            Assert.That(front.Balance, Is.Zero);
        }

        [Test]
        public void AmphibiousInvasionCapturesCoastalProvinceWhenSuperiorAtSeaAndConsumesFleet()
        {
            WarField field = MaritimeField(out _);
            Front front = field.Book.Open("ardenia", "bumira", TickScheduler.StartYear);
            Country attacker = field.Countries["ardenia"];
            Country defender = field.Countries["bumira"];
            SetArmy(attacker, field.Rules, 400.0, 120.0);
            SetArmy(defender, field.Rules, 10.0, 10.0);
            string fleetId = field.Rules.Combat.Field.Naval.Fleet.StockId;
            double fleetBefore = attacker.Ledger.Get(fleetId);
            double fuelBefore = attacker.Ledger.Get(field.Rules.Stocks.FuelId);

            for (int week = 0; week < 52 && field.Map.Controller("bumira_b4_1") == "bumira"; week++)
            {
                FrontFight.Run(field, front, 1.0);
            }

            Assert.That(field.Map.Controller("bumira_b4_1"), Is.EqualTo("ardenia"));
            Assert.That(attacker.Ledger.Get(fleetId), Is.LessThan(fleetBefore));
            Assert.That(attacker.Ledger.Get(field.Rules.Stocks.FuelId), Is.LessThan(fuelBefore));
            Assert.That(FrontLine.Border(field.Map, "ardenia", "bumira"), Is.Not.Empty);
        }

        private static WarField MaritimeField(out ModelSet models)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            models = new ModelSet(content, society, finance, new TierRunner(content));
            models.War.Map.Occupy("ardenia_a3_1", "cyrenex");
            return new WarField(world.Politics.War, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = models.ById,
                PopulationId = world.Population.PopulationStockId,
                Book = new WarBook(),
            };
        }

        private static void SetArmy(Country country, WarRules rules, double troops, double fleet)
        {
            StockLedger ledger = country.Ledger;
            WarStocks stocks = rules.Stocks;
            ledger.Remove(stocks.TroopsId, ledger.Get(stocks.TroopsId));
            ledger.Add(stocks.TroopsId, troops);
            ledger.Add(stocks.EquipmentId, troops);
            ledger.Add(stocks.AmmoId, 2000.0);
            ledger.Add(stocks.FuelId, 2000.0);
            string fleetId = rules.Combat.Field.Naval.Fleet.StockId;
            ledger.Remove(fleetId, ledger.Get(fleetId));
            ledger.Add(fleetId, fleet);
        }
    }
}
