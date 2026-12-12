using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class FrontLineTests
    {
        [Test]
        public void OnlyProvincesTouchingTheEnemyFormTheBorder()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            Assert.That(FrontLine.Border(map, "alpha", "beta"), Is.EqualTo(Names("alpha1")));
            Assert.That(FrontLine.Border(map, "beta", "alpha"), Is.EqualTo(Names("beta1")));
        }

        [Test]
        public void ACapturedProvinceMovesTheBorderForward()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            map.Occupy("beta1", "alpha");
            Assert.That(FrontLine.Border(map, "alpha", "beta"), Is.EqualTo(Names("beta1")));
            Assert.That(FrontLine.Border(map, "beta", "alpha"), Is.EqualTo(Names("beta2")));
        }

        [Test]
        public void TheWeakestTerrainIsCapturedFirst()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            BattleRules battle = WarFixture.Rules().Combat.Battle;
            string? target = FrontLine.Target(map, battle, Names("alpha2", "alpha1"));
            Assert.That(target, Is.EqualTo("alpha1"));
            Assert.That(FrontLine.Defence(map, battle, Names("alpha2", "alpha1")), Is.EqualTo(0.25).Within(1e-9));
        }

        [Test]
        public void AnEmptyBorderHasNoTarget()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            BattleRules battle = WarFixture.Rules().Combat.Battle;
            Assert.That(FrontLine.Target(map, battle, Enumerable.Empty<string>()), Is.Null);
        }

        [Test]
        public void CoastalTargetUsesSharedSeaZoneWhenLandBorderIsEmpty()
        {
            var map = new TerritoryMap(Maritime("sea_a", "sea_a"));
            NavalRules naval = Naval("sea_a");
            BattleRules battle = WarFixture.Rules().Combat.Battle;
            Assert.That(FrontLine.Border(map, "alpha", "beta"), Is.Empty);
            IReadOnlyList<string> coastal = FrontLine.Coastal(map, naval, "beta", "alpha");
            Assert.That(coastal, Is.EqualTo(Names("beta1", "beta2")));
            Assert.That(FrontLine.Target(map, battle, coastal), Is.EqualTo("beta2"));
        }

        [Test]
        public void UnsharedSeaZonesHaveNoCoastalTargets()
        {
            var map = new TerritoryMap(Maritime("sea_a", "sea_b"));
            NavalRules naval = Naval("sea_a", "sea_b");
            Assert.That(FrontLine.Coastal(map, naval, "beta", "alpha"), Is.Empty);
        }

        private static List<Country> Maritime(string zoneA, string zoneB)
        {
            var alphaPorts = new[] { Port("alpha1", "plain", 1.0, zoneA) };
            var betaPorts = new[] { Port("beta1", "hill", 0.5, zoneB), Port("beta2", "plain", 0.5, zoneB) };
            var caps = new Dictionary<string, double>();
            var alpha = new Country("alpha", new StockLedger(), caps, alphaPorts);
            var beta = new Country("beta", new StockLedger(), caps, betaPorts);
            return new List<Country> { alpha, beta };
        }

        private static Province Port(string id, string terrain, double share, string zone)
        {
            return new Province(id, Names(), new ProvinceTraits(terrain, share, share, zone));
        }

        private static NavalRules Naval(params string[] zones)
        {
            var blockade = new BlockadeRules(0.4, new Dictionary<string, double>());
            return new NavalRules(zones.ToList(), blockade, new FleetRules("armada", 0.2), AmphibiousRules.None);
        }

        private static List<string> Names(params string[] ids)
        {
            return ids.ToList();
        }
    }
}
