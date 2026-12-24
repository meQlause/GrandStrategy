using System.IO;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class DollarLoaderTests
    {
        private const string Dollars = "{\"gdpBillionUsd2000\":{\"one\":5}}";

        private const string Growth =
            "{\"frontier\":{\"incomePerCapita\":36330,\"yearlyGrowth\":0.014},"
            + "\"catchUp\":{\"rate\":0.006,\"fadeYears\":30},"
            + "\"policy\":{\"gain\":0.1,\"reference\":0.5,"
            + "\"drivers\":[{\"id\":\"modal\",\"weight\":1,\"half\":1}]},"
            + "\"shocks\":{\"war\":0.02,\"crisis\":0.01,\"min\":-0.06,\"max\":0.1},\"spills\":[],"
            + "\"start\":{\"income\":{\"one\":1000},\"momentum\":{\"one\":0}}}";

        [Test]
        public void WithoutTheFilesBothRulesAreOff()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            Assert.That(content.Dollars.IsActive, Is.False);
            Assert.That(content.Growth.IsActive, Is.False);
        }

        [Test]
        public void TheFilesSwitchTheRulesOn()
        {
            var fixture = new ContentFixture().With("dollars.json", Dollars).With("growth.json", Growth);
            ContentSet content = ContentLoader.Load(fixture.Write());
            Assert.That(content.Dollars.StartGdp["one"], Is.EqualTo(5e9));
            Assert.That(content.Growth.IsActive, Is.True);
        }

        [TestCase("{\"gdpBillionUsd2000\":{}}")]
        [TestCase("{\"gdpBillionUsd2000\":{\"one\":0}}")]
        public void AMissingOrZeroCountryIsRejected(string dollars)
        {
            string directory = new ContentFixture().With("dollars.json", dollars).Write();
            Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
        }

        [TestCase("\"income\":{\"one\":1000},", "\"income\":{},")]
        [TestCase("\"incomePerCapita\":36330", "\"incomePerCapita\":0")]
        public void GrowthWithAMissingCountryOrZeroFrontierIsRejected(string old, string replacement)
        {
            string text = Growth.Replace(old, replacement, System.StringComparison.Ordinal);
            string directory = new ContentFixture().With("growth.json", text).Write();
            Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
        }
    }
}
