using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class TerritoryHoldsTests
    {
        [Test]
        public void CountryHoldsUntilItsLastProvinceIsTaken()
        {
            TerritoryMap map = Map();
            Assert.That(map.Holds("one"), Is.True);
            map.Occupy("a1", "two");
            Assert.That(map.Holds("one"), Is.False);
            Assert.That(map.Holds("two"), Is.True);
            map.Restore("a1");
            Assert.That(map.Holds("one"), Is.True);
            Assert.That(map.Holds("two"), Is.True);
        }

        [Test]
        public void HoldsFollowsAnnexAndClonesIndependently()
        {
            TerritoryMap map = Map();
            TerritoryMap copy = map.Clone();
            copy.Annex("b1", "one");
            Assert.That(copy.Holds("two"), Is.False);
            Assert.That(map.Holds("two"), Is.True);
            Assert.That(map.Holds("one"), Is.True);
        }

        [Test]
        public void UnknownCountryHoldsNothing()
        {
            Assert.That(Map().Holds("ghost"), Is.False);
        }

        private static Country Seat(string id, string provinceId, string neighbourId)
        {
            var traits = new ProvinceTraits("plain", 1.0, 1.0);
            var neighbours = new List<string> { neighbourId };
            var provinces = new List<Province> { new Province(provinceId, neighbours, traits) };
            return new Country(id, new StockLedger(), new Dictionary<string, double>(), provinces);
        }

        private static TerritoryMap Map()
        {
            return new TerritoryMap(new List<Country> { Seat("one", "a1", "b1"), Seat("two", "b1", "a1") });
        }
    }
}
