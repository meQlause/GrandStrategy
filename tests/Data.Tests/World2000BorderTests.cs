using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class World2000BorderTests
    {
        private Dictionary<string, Country> _countries = null!;
        private Dictionary<string, Province> _provinces = null!;

        [OneTimeSetUp]
        public void LoadWorld2000()
        {
            string dir = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000"));
            _countries = ContentLoader.Load(dir).Countries.ToDictionary(country => country.CountryId);
            _provinces = _countries.Values.SelectMany(item => item.Provinces).ToDictionary(item => item.ProvinceId);
        }

        [Test]
        public void EveryBorderRunsBothWays()
        {
            bool isMutual = _provinces.Values.All(IsMutual);
            Assert.That(isMutual, Is.True);
        }

        [TestCase("idn", "mys", true)]
        [TestCase("rus", "pol", true)]
        [TestCase("sdn", "uga", true)]
        [TestCase("afg", "alb", false)]
        [TestCase("tha", "tgo", false)]
        [TestCase("mar", "mrt", false)]
        public void LandNeighboursFollowTheMapOf2000(string first, string second, bool expected)
        {
            bool touches = _countries[first].Provinces.Any(item => item.NeighbourIds.Any(id => Owner(id) == second));
            Assert.That(touches, Is.EqualTo(expected));
        }

        [TestCase("dnk", "swe", true)]
        [TestCase("idn", "sgp", true)]
        [TestCase("usa", "cub", true)]
        [TestCase("ben", "lva", false)]
        [TestCase("kwt", "syc", false)]
        public void SeasAreSharedOnlyByNearbyCoasts(string first, string second, bool expected)
        {
            Assert.That(Seas(first).Intersect(Seas(second)).Any(), Is.EqualTo(expected));
        }

        [TestCase("mng")]
        [TestCase("che")]
        [TestCase("npl")]
        [TestCase("kaz")]
        public void LandlockedCountriesHaveNoSea(string id)
        {
            Assert.That(Seas(id), Is.Empty);
        }

        private static string Owner(string provinceId) => provinceId.Split('_')[0];

        private bool IsMutual(Province item) =>
            item.NeighbourIds.All(other => _provinces[other].NeighbourIds.Contains(item.ProvinceId));

        private IEnumerable<string> Seas(string id) =>
            _countries[id].Provinces.SelectMany(item => item.Traits.SeaZones).Distinct();
    }
}
