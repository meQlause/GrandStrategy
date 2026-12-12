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
    public sealed class AirDefenseTests
    {
        [Test]
        public void AirTheaterUsesAircraftStockInsteadOfGroundEquipment()
        {
            WarField baseline = Field(0.0, 0.0, true);
            double baseSupport = Resolve(baseline);

            WarField boosted = Field(0.0, 0.0, true);
            Front boostedFront = boosted.Book.Fronts[0];
            boosted.Countries[boostedFront.SideA].Ledger.Add(boosted.Rules.Stocks.EquipmentId, 5000.0);
            boosted.Countries[boostedFront.SideB].Ledger.Add(boosted.Rules.Stocks.EquipmentId, 5000.0);
            double boostedSupport = Resolve(boosted);

            Assert.That(boosted.Rules.Combat.Field.Theaters[0].StockId, Is.EqualTo("pesawat"));
            Assert.That(boostedSupport, Is.EqualTo(baseSupport).Within(1e-9));
        }

        [Test]
        public void SuppliedAirDefenseReducesAirSupportAndProvinceBombingDamage()
        {
            WarField undefended = Field(200.0, 0.0, true);
            double openSupport = Resolve(undefended);
            double openDamage = undefended.Damage.Read("cyrenex_c1_1", "produksi");

            WarField defended = Field(200.0, 120.0, true);
            double guardedSupport = Resolve(defended);
            double guardedDamage = defended.Damage.Read("cyrenex_c1_1", "produksi");

            Assert.That(openSupport, Is.Positive);
            Assert.That(guardedSupport, Is.GreaterThan(0.0).And.LessThan(openSupport));
            Assert.That(guardedDamage, Is.GreaterThan(0.0).And.LessThan(openDamage));
        }

        [Test]
        public void AirDefenseRequiresAmmoToInterceptAndCausesStockWearAndAttackerAttrition()
        {
            WarField unguarded = Field(200.0, 0.0, true);
            double openSupport = Resolve(unguarded);
            double openLeft = unguarded.Countries["bumira"].Ledger.Get("pesawat");

            WarField dryDefense = Field(200.0, 120.0, false);
            double drySupport = Resolve(dryDefense);
            Assert.That(drySupport, Is.EqualTo(openSupport).Within(1e-9));
            Assert.That(dryDefense.Countries["cyrenex"].Ledger.Get("pertahanan_udara"), Is.EqualTo(120.0));
            Assert.That(dryDefense.Countries["bumira"].Ledger.Get("pesawat"), Is.EqualTo(openLeft).Within(1e-9));

            WarField activeDefense = Field(200.0, 120.0, true);
            double activeSupport = Resolve(activeDefense);
            Assert.That(activeSupport, Is.LessThan(openSupport));
            Assert.That(activeDefense.Countries["cyrenex"].Ledger.Get("pertahanan_udara"), Is.LessThan(120.0));
            Assert.That(activeDefense.Countries["bumira"].Ledger.Get("pesawat"), Is.LessThan(openLeft));
        }

        [Test]
        public void TheaterRuleWithoutDefenseStockBehavesIdenticallyToUndefended()
        {
            WarField shipped = Field(200.0, 0.0, true);
            double shippedSupport = Resolve(shipped);

            WarField plain = FieldWithoutDefense(200.0, 120.0);
            double plainSupport = Resolve(plain);
            Assert.That(plainSupport, Is.EqualTo(shippedSupport).Within(1e-9));
        }

        private static double Resolve(WarField field)
        {
            var targets = new[] { "cyrenex_c1_1" };
            return TheaterPressure.Resolve(field, field.Book.Fronts[0], (targets, targets), 1.0);
        }

        private static WarField Field(double attackerAir, double defenderDefense, bool defenderHasAmmo)
        {
            WarField field = BuildField(ContentLoader.Load(DataDirectory.Find()));
            SetupSides(field, attackerAir, defenderDefense, defenderHasAmmo);
            return field;
        }

        private static WarField FieldWithoutDefense(double attackerAir, double defenderDefense)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            TheaterRule shipped = content.World.Politics.War.Combat.Field.Theaters[0];
            var plainRule = new TheaterRule(shipped.StockId, shipped.Cost, shipped.Support, shipped.Damage);
            CombatRules oldCombat = content.World.Politics.War.Combat;
            var fieldRules = new BattlefieldRules(oldCombat.Field.Damage, new[] { plainRule }, oldCombat.Field.Naval);
            var combat = new CombatRules(oldCombat.Supply, oldCombat.Force, oldCombat.Battle, fieldRules);
            WarRules oldWar = content.World.Politics.War;
            var warRules = new WarRules(oldWar.Stocks, combat, oldWar.Tables, oldWar.Terms);
            WarField field = BuildField(content, warRules);
            SetupSides(field, attackerAir, defenderDefense, true);
            return field;
        }

        private static void SetupSides(WarField field, double attackerAir, double defenderDefense, bool defenderAmmo)
        {
            StockLedger attacker = field.Countries["bumira"].Ledger;
            StockLedger defender = field.Countries["cyrenex"].Ledger;
            attacker.Remove("pesawat", attacker.Get("pesawat"));
            defender.Remove("pesawat", defender.Get("pesawat"));
            defender.Remove("pertahanan_udara", defender.Get("pertahanan_udara"));
            attacker.Add("pesawat", attackerAir > 0.0 ? attackerAir : 100.0);
            attacker.Add(field.Rules.Stocks.AmmoId, 1000.0);
            attacker.Add(field.Rules.Stocks.FuelId, 1000.0);
            defender.Add("pertahanan_udara", defenderDefense);
            if (!defenderAmmo)
            {
                defender.Remove(field.Rules.Stocks.AmmoId, defender.Get(field.Rules.Stocks.AmmoId));
            }
        }

        private static WarField BuildField(ContentSet content, WarRules? customRules = null)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            WarRules war = customRules ?? world.Politics.War;
            var field = new WarField(war, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = world.Population.PopulationStockId,
                Book = new WarBook(),
            };
            field.Book.Open("bumira", "cyrenex", 2000);
            return field;
        }
    }
}
