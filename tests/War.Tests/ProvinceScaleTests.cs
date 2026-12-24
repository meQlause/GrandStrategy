using System;
using System.Collections.Generic;
using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class ProvinceScaleTests
    {
        private static readonly string[] BothCoasts = { "sea_a", "sea_b" };
        private static readonly string[] SecondCoast = { "sea_b" };

        [Test]
        public void ASmallForeignProvinceTakesOnlyItsOwnWeightFromALargeOwner()
        {
            Country large = Build("large", 900.0, 1000.0, null);
            Country small = Build("small", 100.0, 50.0, null);
            Country third = Build("third", 100.0, 0.0, null);
            var countries = new List<Country> { large, small, third };
            var map = new TerritoryMap(countries);
            map.Annex("small_land", "large");
            map.Occupy("small_land", "third");
            OccupationRules terms = WarFixture.Rules().Terms.Occupation;
            Annexation.Transfer(map, WarFixture.Index(countries), "small_land", terms);
            Assert.That(third.Ledger.Get(WarFixture.People), Is.EqualTo(100.0).Within(1e-9));
            Assert.That(large.Ledger.Get(WarFixture.People), Is.EqualTo(900.0).Within(1e-9));
        }

        [Test]
        public void AProvinceWithTwoCoastsReachesPortsOnBothSeas()
        {
            Country first = Build("first", 1.0, 0.0, BothCoasts);
            Country second = Build("second", 1.0, 0.0, SecondCoast);
            var map = new TerritoryMap(new List<Country> { first, second });
            var fleet = new FleetRules("armada", 0.25);
            var amphibious = new AmphibiousRules(0.2, 0.35, 0.4, new AmphibiousCosts(0.05, 0.2));
            var blockade = new BlockadeRules(0.4, new Dictionary<string, double>());
            var naval = new NavalRules(BothCoasts, blockade, fleet, amphibious);
            IReadOnlyList<SeaRoute> routes = SeaRoutes.Between(map, naval, "first", "second");
            Assert.That(routes, Has.Count.EqualTo(1));
            Assert.That(routes[0].ZoneId, Is.EqualTo("sea_b"));
            Assert.That(map.CoastalIn("sea_a"), Has.Count.EqualTo(1));
            Assert.That(map.CoastalIn("sea_b"), Has.Count.EqualTo(2));
        }

        private static Country Build(string id, double capacity, double people, string[]? zones)
        {
            var plain = new ProvinceTraits("plain", 1.0, 1.0);
            ProvinceTraits traits = plain.WithSeaZones(zones ?? Array.Empty<string>());
            var ledger = new StockLedger();
            ledger.Add(WarFixture.People, people);
            var capacities = new Dictionary<string, double> { { "mine", capacity } };
            var land = new Province(id + "_land", new List<string>(), traits);
            return new Country(id, ledger, capacities, new[] { land });
        }
    }
}
