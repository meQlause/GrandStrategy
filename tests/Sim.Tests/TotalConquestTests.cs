using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class TotalConquestTests
    {
        [Test]
        public void AirSupportDamagesTheOpposingFrontWithoutTakingTerritory()
        {
            WarField field = Field();
            Front front = field.Book.Fronts[0];
            TheaterRule rule = field.Rules.Combat.Field.Theaters[0];
            StockLedger winner = field.Countries[front.SideA].Ledger;
            StockLedger loser = field.Countries[front.SideB].Ledger;
            winner.Add(rule.StockId, loser.Get(rule.StockId) + 100.0);
            loser.Remove(rule.StockId, loser.Get(rule.StockId));
            double before = winner.Get(rule.StockId);
            var targets = new[] { "cyrenex_c1_1" };

            double support = TheaterPressure.Resolve(field, front, (targets, targets), 1.0);

            Assert.That(support, Is.Positive);
            Assert.That(winner.Get(rule.StockId), Is.LessThan(before));
            Assert.That(field.Damage.Read(targets[0], "produksi"), Is.Positive);
            Assert.That(field.Map.Controller(targets[0]), Is.EqualTo("cyrenex"));
        }

        [Test]
        public void AirSupportCannotOperateWithoutItsMilitarySupplies()
        {
            WarField field = Field();
            Front front = field.Book.Fronts[0];
            WarStocks stocks = field.Rules.Stocks;
            foreach (Country side in field.Countries.Values)
            {
                side.Ledger.Remove(stocks.FuelId, side.Ledger.Get(stocks.FuelId));
            }

            var targets = new[] { "cyrenex_c1_1" };
            double support = TheaterPressure.Resolve(field, front, (targets, targets), 1.0);

            Assert.That(support, Is.Zero);
            Assert.That(field.Damage.Read(targets[0], "produksi"), Is.Zero);
        }

        [Test]
        public void ConquestRequiresTheLastProvinceToBeCapturedAndTransfersItAsConquest()
        {
            WarField field = Field();
            Front front = field.Book.Fronts[0];
            Country winner = field.Countries["bumira"];
            Country loser = field.Countries["cyrenex"];
            string target = "cyrenex_c1_1";
            double threshold = field.Rules.Combat.Battle.CaptureAt;
            front.Balance = threshold - 1.0;
            FrontFight.Run(field, front, 1.0);
            Assert.That(field.Book.Fronts, Has.Count.EqualTo(1));
            Assert.That(field.Map.Owner(target), Is.EqualTo("cyrenex"));
            double winnerPeople = winner.Ledger.Get("pekerja");
            double loserPeople = loser.Ledger.Get("pekerja");
            front.Balance = threshold - 0.001;
            FrontFight.Run(field, front, 1.0);
            Assert.That(field.Book.Fronts, Is.Empty);
            Assert.That(field.Map.OwnedBy("cyrenex"), Is.Empty);
            Assert.That(winner.Ledger.Get("pekerja"), Is.GreaterThan(winnerPeople));
            Assert.That(loser.Ledger.Get("pekerja"), Is.LessThan(loserPeople));
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Conquest), Is.True);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.Peace), Is.False);
        }

        [Test]
        public void AcceptedStatusQuoPeaceStillRestoresOccupiedControl()
        {
            ModelSet models = Models();
            models.War.Book.Open("bumira", "cyrenex", 2000);
            models.War.Map.Occupy("cyrenex_c1_1", "bumira");
            var move = new WarMove(WarMoveKind.Accept, "cyrenex", PeaceTerms.StatusQuo);
            models.War.Apply(move, "bumira", new List<ScoreTerm>());
            Assert.That(models.War.Book.Fronts, Is.Empty);
            Assert.That(models.War.Map.Owner("cyrenex_c1_1"), Is.EqualTo("cyrenex"));
            Assert.That(models.War.Map.Controller("cyrenex_c1_1"), Is.EqualTo("cyrenex"));
        }

        [Test]
        public void ConquestClearsActiveSanctionsAgainstExtinctTarget()
        {
            WarField field = Field();
            Front front = field.Book.Fronts[0];
            string sanction = TradeKeys.Sanction + "cyrenex";
            FiscalPolicy bumiraPolicy = field
                .Finance.Policy("bumira")
                .With(new Dictionary<string, int> { { sanction, 1 } });
            field.Finance.Adopt("bumira", bumiraPolicy);
            front.Balance = field.Rules.Combat.Battle.CaptureAt - 0.001;
            FrontFight.Run(field, front, 1.0);
            Assert.That(field.Map.Holds("cyrenex"), Is.False);
            Assert.That(field.Finance.Policy("bumira").Steps[sanction], Is.EqualTo(0));
        }

        private static WarField Field()
        {
            ModelSet models = Models();
            ContentSet content = models.Content;
            WorldRules world = content.World;
            TerritoryMap map = models.War.Map;
            foreach (string province in map.OwnedBy("cyrenex").Where(id => id != "cyrenex_c1_1"))
            {
                map.Occupy(province, "bumira");
            }

            var field = new WarField(world.Politics.War, map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = world.Population.PopulationStockId,
                Book = new WarBook(),
            };
            field.Book.Open("bumira", "cyrenex", 2000);
            return field;
        }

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
