using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class MilitaryUpkeepTests
    {
        [Test]
        public void UpkeepDrainsMoneyAndEnergyAndUnfundedStockDecaysFaster()
        {
            WarField funded = CreateField(10000.0, 10000.0);
            WarField broke = CreateField(0.0, 0.0);
            WarMonthly.Run(funded);
            WarMonthly.Run(broke);
            Country fundedArdenia = funded.Countries["ardenia"];
            Country brokeArdenia = broke.Countries["ardenia"];
            Assert.That(fundedArdenia.Ledger.Get("uang"), Is.LessThan(10000.0));
            Assert.That(fundedArdenia.Ledger.Get("energi"), Is.LessThan(10000.0));
            Assert.That(fundedArdenia.Ledger.Get("hulu_ledak"), Is.LessThan(100.0));
            Assert.That(brokeArdenia.Ledger.Get("hulu_ledak"), Is.LessThan(fundedArdenia.Ledger.Get("hulu_ledak")));
        }

        private static WarField CreateField(double money, double energy)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            Country ardenia = models.ById["ardenia"];
            ClearAndSet(ardenia.Ledger, "uang", money);
            ClearAndSet(ardenia.Ledger, "energi", energy);
            ClearAndSet(ardenia.Ledger, "hulu_ledak", 100.0);
            var countries = new Dictionary<string, Country> { { "ardenia", ardenia } };
            return new WarField(world.Politics.War, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = countries,
                PopulationId = world.Population.PopulationStockId,
            };
        }

        private static void ClearAndSet(StockLedger ledger, string stockId, double amount)
        {
            ledger.Clear(stockId);
            if (amount > 0.0)
            {
                ledger.Add(stockId, amount);
            }
        }
    }
}
