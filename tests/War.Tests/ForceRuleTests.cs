using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class ForceRuleTests
    {
        [Test]
        public void NoTroopsMeansNoStrength()
        {
            WarRules rules = WarFixture.Rules();
            Assert.That(ForceRule.Strength(Army(0.0, 50.0), rules, rules.Tables.QualityAt(0), 1.0), Is.EqualTo(0.0));
        }

        [Test]
        public void FullEquipmentBeatsABareForce()
        {
            WarRules rules = WarFixture.Rules();
            double armed = ForceRule.Strength(Army(100.0, 50.0), rules, rules.Tables.QualityAt(1), 1.0);
            double bare = ForceRule.Strength(Army(100.0, 0.0), rules, rules.Tables.QualityAt(1), 1.0);
            Assert.That(armed, Is.EqualTo(180.0).Within(1e-9));
            Assert.That(bare, Is.EqualTo(45.0).Within(1e-9));
        }

        [Test]
        public void FineQualityWinsPerTroopButMassWinsWhenTroopsAreManyAndGearIsShort()
        {
            WarRules rules = WarFixture.Rules();
            double fine = ForceRule.Strength(Army(100.0, 50.0), rules, rules.Tables.QualityAt(1), 1.0);
            double mass = ForceRule.Strength(Army(100.0, 50.0), rules, rules.Tables.QualityAt(0), 1.0);
            Assert.That(fine, Is.GreaterThan(mass));
            double massLarge = ForceRule.Strength(Army(400.0, 200.0), rules, rules.Tables.QualityAt(0), 1.0);
            Assert.That(massLarge, Is.GreaterThan(fine));
        }

        [Test]
        public void WearConsumesMoreEquipmentForMassQuality()
        {
            WarRules rules = WarFixture.Rules();
            StockLedger mass = Army(100.0, 50.0);
            StockLedger fine = Army(100.0, 50.0);
            ForceRule.Wear(mass, rules, rules.Tables.QualityAt(0), 2.0);
            ForceRule.Wear(fine, rules, rules.Tables.QualityAt(1), 2.0);
            Assert.That(mass.Get(WarFixture.Equipment), Is.EqualTo(47.0).Within(1e-9));
            Assert.That(fine.Get(WarFixture.Equipment), Is.EqualTo(48.6).Within(1e-9));
        }

        [Test]
        public void AStarvedForceIsWeakerThanASuppliedOne()
        {
            WarRules rules = WarFixture.Rules();
            double supplied = ForceRule.Strength(Army(100.0, 50.0), rules, rules.Tables.QualityAt(0), 1.0);
            double lean = Supply.Factor(0.0, rules);
            double starved = ForceRule.Strength(Army(100.0, 50.0), rules, rules.Tables.QualityAt(0), lean);
            Assert.That(starved, Is.EqualTo(supplied * 0.2).Within(1e-9));
        }

        private static StockLedger Army(double troops, double gear)
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.Troops, troops);
            ledger.Add(WarFixture.Equipment, gear);
            return ledger;
        }
    }
}
