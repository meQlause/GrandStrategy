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
    public sealed class B6Part3ConflictDepthTests
    {
        [Test]
        public void ProxySupplyTransfersMilitaryStocksAndShiftsRelations()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            models.War.SetYear(2010);
            models.War.Book.Open("bumira", "ardenia", 2010);
            Country donor = models.ById["cyrenex"];
            Country recipient = models.ById["ardenia"];
            double beforeAmmo = recipient.Ledger.Get("amunisi");
            double beforeFuel = recipient.Ledger.Get("bahan_bakar");
            double beforeEnemyRel = models.Trade.Relations.Get("bumira", "cyrenex");
            var move = new WarMove(WarMoveKind.ProxySupply, "ardenia", PeaceTerms.StatusQuo);
            models.War.Apply(move, "cyrenex", new List<ScoreTerm>());
            Assert.That(recipient.Ledger.Get("amunisi"), Is.GreaterThan(beforeAmmo));
            Assert.That(recipient.Ledger.Get("bahan_bakar"), Is.GreaterThan(beforeFuel));
            Assert.That(models.Trade.Relations.Get("bumira", "cyrenex"), Is.LessThan(beforeEnemyRel));
            Assert.That(donor.Ledger.Get("amunisi"), Is.LessThan(300.0));
        }

        [Test]
        public void CivilWarSpawnsRebelFactionAndOpensFrontAfterExtremeYears()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            Assert.That(world.Politics.War.CivilWar.IsActive, Is.True);
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            Country bumira = models.ById["bumira"];
            var registered = new List<string>();
            void Register(Country created, string parentId, SecessionRules sec)
            {
                models.RegisterChild(created, parentId, sec);
                registered.Add(created.CountryId);
            }

            var civilWar = new CivilWarStep(models, Register);
            society.ResetStability("bumira", 0.05);
            bumira.Modifiers.Put(new Modifier("test", SocietyKeys.Stability, 0.05, 0.0));
            for (int year = 2001; year <= 2012; year++)
            {
                society.Step(bumira);
                civilWar.Step(year);
            }

            Assert.That(registered.Count, Is.EqualTo(1));
            string rebelId = registered[0];
            Assert.That(models.War.Book.FrontOf("bumira")?.Involves(rebelId), Is.True);
            Assert.That(models.War.Map.OwnedBy(rebelId).Count(), Is.GreaterThanOrEqualTo(1));
        }
    }
}
