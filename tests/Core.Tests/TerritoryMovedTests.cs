using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class TerritoryMovedTests
    {
        [Test]
        public void OnlyChangedProvincesAreListedAndRestoreClearsThem()
        {
            TerritoryMap map = Map();
            Assert.That(map.Moved, Is.Empty);
            map.Occupy("b1", "one");
            Assert.That(map.Moved.ToList(), Is.EqualTo(new List<string> { "b1" }));
            map.Restore("b1");
            Assert.That(map.Moved, Is.Empty);
        }

        [Test]
        public void ACloneKeepsItsOwnMovedList()
        {
            TerritoryMap map = Map();
            TerritoryMap copy = map.Clone();
            copy.Annex("a1", "two");
            Assert.That(copy.Moved.ToList(), Is.EqualTo(new List<string> { "a1" }));
            Assert.That(map.Moved, Is.Empty);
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
