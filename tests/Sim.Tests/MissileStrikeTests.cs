using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Research;
using GS.Sim;
using GS.Society;
using NUnit.Framework;
using Axes = System.ValueTuple<double, double, double>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class MissileStrikeTests
    {
        [Test]
        public void HigherPowerAxisCausesMoreProvinceDamage()
        {
            WarField low = FieldWithAxes((0.5, 0.0, 0.0), 0.0, true);
            WarField high = FieldWithAxes((4.0, 0.0, 0.0), 0.0, true);
            MissileStrike.Run(low, low.Book.Fronts[0], 1.0);
            MissileStrike.Run(high, high.Book.Fronts[0], 1.0);
            Assert.That(DamageSum(high, "ardenia_a3_1"), Is.GreaterThan(DamageSum(low, "ardenia_a3_1")));
            Assert.That(high.Damage.Read("ardenia_a3_1", "produksi"), Is.GreaterThan(0.0));
            Assert.That(high.Damage.Read("ardenia_a3_1", "infrastruktur"), Is.GreaterThan(0.0));
            Assert.That(high.Damage.Read("ardenia_a3_1", "perumahan"), Is.GreaterThan(0.0));
        }

        [Test]
        public void HigherSpeedAxisReducesAirDefenseInterception()
        {
            WarField slow = FieldWithAxes((2.0, 0.2, 0.0), 120.0, true);
            WarField fast = FieldWithAxes((2.0, 8.0, 0.0), 120.0, true);
            MissileStrike.Run(slow, slow.Book.Fronts[0], 1.0);
            MissileStrike.Run(fast, fast.Book.Fronts[0], 1.0);
            Assert.That(DamageSum(fast, "ardenia_a3_1"), Is.GreaterThan(DamageSum(slow, "ardenia_a3_1")));
        }

        [Test]
        public void HigherReachAxisTargetsInteriorHighValueProvinces()
        {
            WarField shortRange = FieldWithAxes((2.0, 1.0, 0.0), 0.0, true);
            WarField longRange = FieldWithAxes((2.0, 1.0, 4.0), 0.0, true);
            MissileStrike.Run(shortRange, shortRange.Book.Fronts[0], 1.0);
            MissileStrike.Run(longRange, longRange.Book.Fronts[0], 1.0);
            Assert.That(DamageSum(shortRange, "ardenia_a3_1"), Is.GreaterThan(0.0));
            Assert.That(DamageSum(shortRange, "ardenia_a1_1"), Is.EqualTo(0.0));
            Assert.That(DamageSum(longRange, "ardenia_a1_1"), Is.GreaterThan(0.0));
            Assert.That(DamageSum(longRange, "ardenia_a3_1"), Is.EqualTo(0.0));
        }

        [Test]
        public void MissilesAndDefenseConsumeStocksAndUnsuppliedDefenseDoesNotIntercept()
        {
            WarField open = FieldWithAxes((2.0, 1.0, 0.0), 0.0, true);
            WarField dry = FieldWithAxes((2.0, 1.0, 0.0), 120.0, false);
            WarField active = FieldWithAxes((2.0, 1.0, 0.0), 120.0, true);
            MissileStrike.Run(open, open.Book.Fronts[0], 1.0);
            MissileStrike.Run(dry, dry.Book.Fronts[0], 1.0);
            MissileStrike.Run(active, active.Book.Fronts[0], 1.0);
            Assert.That(open.Countries["bumira"].Ledger.Get("rudal"), Is.LessThan(100.0));
            Assert.That(DamageSum(dry, "ardenia_a3_1"), Is.EqualTo(DamageSum(open, "ardenia_a3_1")).Within(1e-9));
            Assert.That(dry.Countries["ardenia"].Ledger.Get("pertahanan_udara"), Is.EqualTo(120.0));
            Assert.That(DamageSum(active, "ardenia_a3_1"), Is.LessThan(DamageSum(open, "ardenia_a3_1")));
            Assert.That(active.Countries["ardenia"].Ledger.Get("pertahanan_udara"), Is.LessThan(120.0));
        }

        [Test]
        public void FrontFightTriggersMissileStrikesAcrossActiveFronts()
        {
            WarField field = FieldWithAxes((2.0, 1.0, 0.0), 0.0, true);
            double before = field.Countries["bumira"].Ledger.Get("rudal");
            FrontFight.Run(field, field.Book.Fronts[0], 1.0);
            Assert.That(field.Countries["bumira"].Ledger.Get("rudal"), Is.LessThan(before));
            Assert.That(DamageSum(field, "ardenia_a3_1"), Is.GreaterThan(0.0));
        }

        private static double DamageSum(WarField field, string provinceId)
        {
            return field.Damage.Read(provinceId, "produksi")
                + field.Damage.Read(provinceId, "infrastruktur")
                + field.Damage.Read(provinceId, "perumahan");
        }

        private static WarField FieldWithAxes(Axes axes, double defense, bool ammo)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            var field = new WarField(world.Politics.War, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = world.Population.PopulationStockId,
                Book = new WarBook(),
                Focus = content.ProvinceFocus,
                FocusReader = models.Focus == null ? null : models.Focus.Read,
                Research = ResearchWithAxes(content, axes),
            };
            field.Book.Open("bumira", "ardenia", 2000);
            SetupLedgers(field, defense, ammo);
            return field;
        }

        private static void SetupLedgers(WarField field, double defense, bool defenderAmmo)
        {
            StockLedger attacker = field.Countries["bumira"].Ledger;
            StockLedger defender = field.Countries["ardenia"].Ledger;
            attacker.Remove("rudal", attacker.Get("rudal"));
            defender.Remove("rudal", defender.Get("rudal"));
            defender.Remove("pertahanan_udara", defender.Get("pertahanan_udara"));
            attacker.Add("rudal", 100.0);
            attacker.Add(field.Rules.Stocks.AmmoId, 1000.0);
            attacker.Add(field.Rules.Stocks.FuelId, 1000.0);
            defender.Add("pertahanan_udara", defense);
            if (!defenderAmmo)
            {
                defender.Remove(field.Rules.Stocks.AmmoId, defender.Get(field.Rules.Stocks.AmmoId));
            }
        }

        private static ResearchStep ResearchWithAxes(ContentSet content, Axes axes)
        {
            var gains = new Dictionary<string, GainRange>
            {
                [ResearchKeys.PowerAxis] = new GainRange(axes.Item1, axes.Item1),
                [ResearchKeys.SpeedAxis] = new GainRange(axes.Item2, axes.Item2),
                [ResearchKeys.ReachAxis] = new GainRange(axes.Item3, axes.Item3),
            };
            var tier = new TierDefinition(1.0, "test", gains);
            var branch = new ResearchBranch("rudal", new[] { tier }, new List<DirectionDefinition>());
            var tuning = content.Research!.Tuning;
            var links = new ResearchLinks("pendidikan", "uang", 2, Array.Empty<MilitaryEffect>());
            var catalog = new ResearchCatalog(tuning, new[] { branch }, links);
            var step = new ResearchStep(catalog, content.Countries.Select(item => item.CountryId), 1);
            step.State("bumira").AddKnowledge("rudal", 5.0);
            branch.Unlock(step.State("bumira"));
            return step;
        }
    }
}
