using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class NavalBlockadeTests
    {
        [Test]
        public void SharedZoneBlocksPortTradeOnlyWhileItsRivalHasSupplyAndWarContinues()
        {
            ModelSet models = Models();
            const string port = "cyrenex_c1_1";
            Assert.That(models.Focus!.Override("cyrenex", port, "pangan"), Is.True);
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.Zero);
            Front front = models.War.Book.Open("bumira", "cyrenex", TickScheduler.StartYear);
            StockLedger target = models.ById["cyrenex"].Ledger;
            string fuel = models.War.Rules.Stocks.FuelId;
            target.Remove(fuel, target.Get(fuel));
            double limited = models.War.Blockade("cyrenex", models.Focus);

            Assert.That(limited, Is.Positive);
            Assert.That(models.Focus.Override("cyrenex", port, "dagang_pelabuhan"), Is.True);
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.GreaterThan(limited));

            StockLedger rival = models.ById["bumira"].Ledger;
            rival.Remove(fuel, rival.Get(fuel));
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.Zero);
            rival.Add(fuel, 1.0);
            models.War.Book.Close(front);
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.Zero);
        }

        [Test]
        public void BlockadeReducesImportAndExportVolumeAtTheTarget()
        {
            double open = TradeVolume(false);
            double blocked = TradeVolume(true);

            Assert.That(blocked, Is.LessThan(open));
        }

        [Test]
        public void AnOversizedFleetStockCannotExceedTheBlockadeCap()
        {
            ModelSet models = Models();
            models.War.Book.Open("bumira", "cyrenex", TickScheduler.StartYear);
            WarRules rules = models.War.Rules;
            string fleetId = rules.Combat.Field.Naval.Fleet.StockId;
            models.ById["bumira"].Ledger.Add(fleetId, 1000000.0);
            StockLedger target = models.ById["cyrenex"].Ledger;
            target.Remove(rules.Stocks.FuelId, target.Get(rules.Stocks.FuelId));
            double pressure = models.War.Blockade("cyrenex", models.Focus);

            Assert.That(pressure, Is.GreaterThan(0.0).And.LessThanOrEqualTo(rules.Combat.Field.Naval.MaxAccessLoss));
        }

        [Test]
        public void BlockadeUsesDedicatedFleetAndActiveSeaZoneRoutesInsteadOfLandEquipment()
        {
            ModelSet models = Models();
            models.War.Book.Open("bumira", "cyrenex", TickScheduler.StartYear);
            WarRules rules = models.War.Rules;
            StockLedger attacker = models.ById["bumira"].Ledger;
            StockLedger defender = models.ById["cyrenex"].Ledger;
            defender.Remove(rules.Stocks.FuelId, defender.Get(rules.Stocks.FuelId));
            double baseline = models.War.Blockade("cyrenex", models.Focus);

            attacker.Add(rules.Stocks.EquipmentId, 5000.0);
            defender.Add(rules.Stocks.EquipmentId, 5000.0);
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.EqualTo(baseline).Within(1e-9));

            string fleetId = rules.Combat.Field.Naval.Fleet.StockId;
            double fleet = attacker.Get(fleetId);
            attacker.Remove(fleetId, fleet);
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.Zero);

            attacker.Add(fleetId, fleet);
            models.War.Map.Occupy("cyrenex_c1_1", "ardenia");
            models.War.Map.Occupy("cyrenex_c2_1", "ardenia");
            Assert.That(models.War.Blockade("cyrenex", models.Focus), Is.Zero);
        }

        private static double TradeVolume(bool isBlocked)
        {
            ModelSet models = Models();
            Country target = models.ById["cyrenex"];
            if (isBlocked)
            {
                models.War.Book.Open("bumira", "cyrenex", TickScheduler.StartYear);
                target.Ledger.Remove(models.War.Rules.Stocks.FuelId, target.Ledger.Get(models.War.Rules.Stocks.FuelId));
            }

            var market = new MarketStep(models, new List<Participant>());
            market.Settle(models.Content.Countries);
            market.CloseYear();
            var reading = market.Read(target);
            return reading.Imports + reading.Exports;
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
