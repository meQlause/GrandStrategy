using System.Collections.Generic;
using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class SeaRoutesTests
    {
        private const string Fleet = "armada";
        private static readonly string[] AlphaPorts = { "alpha_port" };
        private static readonly string[] BetaPorts = { "beta_port" };
        private static readonly string[] Zones = { "sea_a" };

        [Test]
        public void RoutesRequireActivePortsInASharedSeaZone()
        {
            var map = new TerritoryMap(Countries());
            NavalRules naval = Naval(0.25, 0.2);
            IReadOnlyList<SeaRoute> routes = SeaRoutes.Between(map, naval, "alpha", "beta");

            Assert.That(routes, Has.Count.EqualTo(1));
            Assert.That(routes[0].ZoneId, Is.EqualTo("sea_a"));
            Assert.That(routes[0].OriginPorts, Is.EqualTo(AlphaPorts));
            Assert.That(routes[0].TargetPorts, Is.EqualTo(BetaPorts));

            map.Occupy("beta_port", "alpha");
            Assert.That(SeaRoutes.Between(map, naval, "alpha", "beta"), Is.Empty);
        }

        [Test]
        public void FleetReadinessUsesArmadaAndFuelAndIgnoresEquipment()
        {
            WarRules rules = Rules(0.25, 0.2);
            var ledger = new StockLedger();
            ledger.Add(Fleet, 20.0);
            ledger.Add(WarFixture.Fuel, 10.0);
            double baseline = FleetRule.Readiness(ledger, rules);

            ledger.Add(WarFixture.Equipment, 5000.0);
            Assert.That(FleetRule.Readiness(ledger, rules), Is.EqualTo(baseline).Within(1e-9));

            ledger.Remove(WarFixture.Fuel, 7.5);
            Assert.That(FleetRule.Readiness(ledger, rules), Is.EqualTo(10.0).Within(1e-9));

            ledger.Remove(Fleet, 20.0);
            Assert.That(FleetRule.Readiness(ledger, rules), Is.Zero);
        }

        [Test]
        public void AmphibiousSuperiorityAndCostEnforceRules()
        {
            WarRules rules = Rules(0.25, 0.25);
            AmphibiousRules amphibious = rules.Combat.Field.Naval.Amphibious;
            Assert.That(FleetRule.CanInvade(100.0, 80.0, amphibious), Is.False);
            Assert.That(FleetRule.CanInvade(100.0, 70.0, amphibious), Is.True);
            Assert.That(FleetRule.CanInvade(0.0, 0.0, amphibious), Is.False);

            var ledger = new StockLedger();
            ledger.Add(Fleet, 50.0);
            ledger.Add(WarFixture.Fuel, 20.0);
            FleetRule.ConsumeAmphibious(ledger, rules, 1.0);
            Assert.That(ledger.Get(Fleet), Is.LessThan(50.0));
            Assert.That(ledger.Get(WarFixture.Fuel), Is.EqualTo(10.0).Within(1e-9));
        }

        private static WarRules Rules(double fuelPerFleet, double minSuperiority)
        {
            WarRules baseRules = WarFixture.Rules();
            BattlefieldRules oldField = baseRules.Combat.Field;
            NavalRules naval = Naval(fuelPerFleet, minSuperiority);
            var field = new BattlefieldRules(oldField.Damage, oldField.Theaters, naval);
            CombatRules oldCombat = baseRules.Combat;
            var combat = new CombatRules(oldCombat.Supply, oldCombat.Force, oldCombat.Battle, field);
            return new WarRules(baseRules.Stocks, combat, baseRules.Tables, baseRules.Terms);
        }

        private static NavalRules Naval(double fuelPerFleet, double minSuperiority)
        {
            var blockade = new BlockadeRules(0.4, new Dictionary<string, double>());
            var amphibious = new AmphibiousRules(minSuperiority, 0.35, 0.4, new AmphibiousCosts(0.05, 0.2));
            return new NavalRules(Zones, blockade, new FleetRules(Fleet, fuelPerFleet), amphibious);
        }

        private static List<Country> Countries()
        {
            var alphaPorts = new[] { Place("alpha_port", 1.0, "sea_a") };
            var betaPorts = new[] { Place("beta_port", 0.5, "sea_a"), Place("beta_inland", 0.5, null) };
            var caps = new Dictionary<string, double>();
            var alpha = new Country("alpha", new StockLedger(), caps, alphaPorts);
            var beta = new Country("beta", new StockLedger(), caps, betaPorts);
            return new List<Country> { alpha, beta };
        }

        private static Province Place(string id, double share, string? zone)
        {
            return new Province(id, new List<string>(), new ProvinceTraits("plain", share, share, zone));
        }
    }
}
