using System.IO;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class PopulationLoaderTests
    {
        private const string Ages =
            "\"ageStructure\":{\"youthYears\":15,\"workingYears\":50,\"elderlyDeathMultiplier\":6,"
            + "\"referenceWorking\":0.62,\"minFertilityScale\":0.3";

        private const string Seniors = ",\"seniors\":{\"years\":25,\"startShare\":0.5,\"startPerYoung\":-0.8}";
        private const string Homes = ",\"homes\":{\"yearlyLoss\":0.003,\"elasticity\":1,\"maxFactor\":2}";

        [Test]
        public void WithoutTheNewKeysDeathsIgnoreAges()
        {
            AgeRules rules = Load(Ages + "}");
            Assert.That(rules.IsActive, Is.True);
            Assert.That(rules.HasDeathsByAge, Is.False);
            Assert.That(rules.Seniors.IsActive, Is.False);
            Assert.That(rules.Homes.IsActive, Is.False);
        }

        [Test]
        public void TheNewKeysReachTheRules()
        {
            AgeRules rules = Load(Ages + ",\"youngerDeathMultiplier\":0.4" + Seniors + Homes + "}");
            Assert.That(rules.HasDeathsByAge, Is.True);
            Assert.That(rules.Seniors.StartShare(0.25), Is.EqualTo(0.3).Within(1e-12));
            Assert.That(rules.Homes.MaxFactor, Is.EqualTo(2.0));
        }

        [Test]
        public void SeniorYearsMustFitInTheWorkingYears()
        {
            string bad = Seniors.Replace("25", "50", System.StringComparison.Ordinal);
            Assert.Throws<InvalidDataException>(() => Load(Ages + bad + "}"));
        }

        private static AgeRules Load(string ages)
        {
            var fixture = new ContentFixture().Edit("world.json", "\"needs\":[", ages + ",\"needs\":[");
            return ContentLoader.Load(fixture.Write()).World.Population.Age;
        }
    }
}
