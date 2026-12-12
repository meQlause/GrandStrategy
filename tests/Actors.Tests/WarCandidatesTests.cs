using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class WarCandidatesTests
    {
        private static readonly string[] ExpectedTargets = { "beta" };

        [Test]
        public void MaritimeNeighboursInTheSameSeaZoneAreWarCandidatesWithoutALandBorder()
        {
            var alpha = Coastal("alpha", "sea_a");
            var beta = Coastal("beta", "sea_a");
            var gamma = Coastal("gamma", "sea_b");
            var map = new TerritoryMap(new[] { alpha, beta, gamma });
            WarRules rules = Rules("sea_a", "sea_b");
            var context = new WarContext(rules, map, new WarBook(), "alpha");
            IReadOnlyList<Candidate> built = WarCandidates.Build(context, new Dictionary<string, int>(), 1.0);
            var targets = built
                .Where(item => item.Edit.War?.Kind == WarMoveKind.Declare)
                .Select(item => item.Edit.War!.TargetId)
                .ToList();

            Assert.That(targets, Is.EqualTo(ExpectedTargets));
        }

        private static Country Coastal(string id, string zone)
        {
            var province = new Province(id + "_port", new List<string>(), new ProvinceTraits("plain", 1.0, 1.0, zone));
            return new Country(id, new StockLedger(), new Dictionary<string, double>(), new[] { province });
        }

        private static WarRules Rules(params string[] zones)
        {
            var stocks = new WarStocks("troops", "gear", "ammo", "fuel");
            var blockade = new BlockadeRules(0.4, new Dictionary<string, double>());
            var fleet = new FleetRules("armada", 0.2);
            var naval = new NavalRules(zones, blockade, fleet, AmphibiousRules.None);
            var field = new BattlefieldRules(new List<DamageKind>(), new List<TheaterRule>(), naval);
            var supply = new SupplyRules(0.1, 0.1, 0.2, 0.4);
            var battle = new BattleRules(0.01, 0.1, 1.0, new Dictionary<string, double>());
            var combat = new CombatRules(supply, new ForceRules(0.5, 0.25, 0.01), battle, field);
            var qualities = new List<QualityLevel>();
            var tables = new MilitaryTables(qualities, new List<MobilizationLevel>(), 0.1, new List<string>());
            var rates = new OccupationRates(0.5, 0.8, 0.1);
            var occupation = new OccupationRules(rates, new List<string>(), new List<string>());
            var exhaustion = new ExhaustionRules("tired", new ExhaustionRates(1.0, 0.001, 0.01), 0.1);
            var costs = new WarCosts(0.5, 1, 0.5);
            var terms = new WarTerms(occupation, exhaustion, costs, new WarRelations(-0.4, -0.01));
            return new WarRules(stocks, combat, tables, terms);
        }
    }
}
