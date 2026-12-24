using System;
using System.IO;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class CollapseLoaderTests
    {
        [Test]
        public void WithoutTheFileNothingCollapses()
        {
            Assert.That(ContentLoader.Load(new ContentFixture().Write()).Collapse, Is.Null);
        }

        [Test]
        public void ShippedRulesLoadAndTheirStagesRise()
        {
            CollapseRules rules = Load(Shipped())!;
            Assert.That(rules.UnpaidArmy, Is.LessThan(rules.RestlessRegions));
            Assert.That(rules.RestlessRegions, Is.LessThan(rules.Breaking));
            Assert.That(rules.Revolt.WarningMonths, Is.GreaterThan(0));
            Assert.That(rules.Effects.Reach(rules.Effects.From), Is.Zero);
            Assert.That(rules.Effects.Reach(1.0), Is.EqualTo(1.0).Within(1e-9));
        }

        [TestCase("\"unpaidArmy\"", "\"unpaidArmy\": 0.95, \"old\"")]
        [TestCase("\"from\"", "\"from\": 1.0, \"old\"")]
        [TestCase("\"leak\"", "\"leak\": 1.5, \"old\"")]
        [TestCase("\"revolt\"", "\"old\"")]
        public void BrokenRulesAreRejected(string key, string replacement)
        {
            string text = Shipped().Replace(key, replacement, StringComparison.Ordinal);
            Assert.Throws<InvalidDataException>(() => Load(text));
        }

        private static CollapseRules? Load(string text) =>
            ContentLoader.Load(new ContentFixture().With("collapse.json", text).Write()).Collapse;

        private static string Shipped() => File.ReadAllText(Path.Combine(DataDirectory.Find(), "collapse.json"));
    }
}
