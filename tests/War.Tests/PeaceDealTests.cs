using System.Collections.Generic;
using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class PeaceDealTests
    {
        [Test]
        public void WithoutOccupiedGroundThereAreNoGains()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            Assert.That(map.Gains("alpha", "beta"), Is.Empty);
        }

        [Test]
        public void HoldingEnemyGroundCountsAsGains()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            map.Occupy("beta1", "alpha");
            Assert.That(map.Gains("alpha", "beta"), Has.Member("beta1"));
            Assert.That(map.Gains("beta", "alpha"), Is.Empty);
        }

        [Test]
        public void TheWarScoreIsGroundWonMinusGroundLost()
        {
            var map = new TerritoryMap(WarFixture.Countries());
            map.Occupy("beta1", "alpha");
            map.Occupy("alpha2", "beta");
            Assert.That(map.Score("alpha", "beta"), Is.EqualTo(0.2).Within(1e-9));
            Assert.That(map.Score("beta", "alpha"), Is.EqualTo(-0.2).Within(1e-9));
        }

        [Test]
        public void StatusQuoReturnsControlToOwners()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            OccupationRules rules = WarFixture.Rules().Terms.Occupation;
            var deal = new PeaceSettlement("alpha", "beta", PeaceTerms.StatusQuo, rules);
            IReadOnlyList<ProvinceChange> changes = PeaceDeal.Settle(map, WarFixture.Index(countries), deal);
            Assert.That(changes, Is.Empty);
            Assert.That(map.Controller("beta1"), Is.EqualTo("beta"));
        }

        [Test]
        public void KeepOccupiedTransfersOwnership()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            OccupationRules rules = WarFixture.Rules().Terms.Occupation;
            var deal = new PeaceSettlement("alpha", "beta", PeaceTerms.KeepOccupied, rules);
            IReadOnlyList<ProvinceChange> changes = PeaceDeal.Settle(map, WarFixture.Index(countries), deal);
            Assert.That(changes, Has.Count.EqualTo(1));
            Assert.That(changes[0].ToId, Is.EqualTo("alpha"));
            Assert.That(map.Owner("beta1"), Is.EqualTo("alpha"));
        }
    }
}
