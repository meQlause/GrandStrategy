using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class IdentityLoaderTests
    {
        [Test]
        public void LoadsRepositoryIdentityJsonAndProvinceIdentities()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());

            Assert.That(content.Identity.IsActive, Is.True);
            Assert.That(content.Identity.Get(IdentityKeys.Stability), Is.GreaterThan(0.0));
            Assert.That(content.Identity.Get(IdentityKeys.Friction), Is.GreaterThan(0.0));
            Assert.That(content.Identity.Get(IdentityKeys.Ethics), Is.GreaterThan(0.0));
            Assert.That(content.Identity.Get(IdentityKeys.KinWarCostDiscount), Is.GreaterThan(0.0));
            Assert.That(content.Identity.SecularReligionId, Is.EqualTo("sekuler"));
            Assert.That(content.Identity.EthicsTriggers, Is.Not.Empty);
            var provinces = content.Countries.SelectMany(item => item.Provinces);
            Assert.That(provinces.All(item => !item.Traits.Identity.IsEmpty), Is.True);
        }

        [Test]
        public void FallsBackToIdentityRulesNoneWhenIdentityFileIsAbsent()
        {
            var fixture = new ContentFixture();
            string directory = fixture.Write();
            try
            {
                ContentSet content = ContentLoader.Load(directory);
                Assert.That(content.Identity, Is.SameAs(IdentityRules.None));
                Assert.That(content.Identity.IsActive, Is.False);
                Assert.That(content.Countries[0].Identity.IsEmpty, Is.True);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [TestCase("{\"effects\":{\"stabilitySensitivity\":1.2}}")]
        [TestCase("{\"effects\":{\"stabilitySensitivity\":-0.1}}")]
        [TestCase("{\"effects\":{\"unknownKey\":0.2}}")]
        [TestCase("{\"neutralAffinity\":1.5,\"effects\":{}}")]
        [TestCase("{\"kinThreshold\":-0.1,\"effects\":{}}")]
        [TestCase("{\"ethicsTriggers\":[{\"branch\":\"ai\",\"minTier\":0}],\"effects\":{}}")]
        public void RejectsInvalidIdentityConfiguration(string json)
        {
            string directory = new ContentFixture().With("identity.json", json).Write();
            try
            {
                Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [Test]
        public void RejectsInvalidProvinceIdentityShares()
        {
            string bad =
                "\"provinces\":[{\"id\":\"p1\",\"identity\":{\"ethnicity\":{\"arden\":0.7,\"bumir\":0.5}},"
                + "\"neighbours\":[\"p2\"]},{\"id\":\"p2\",\"neighbours\":[\"p1\"]}]";
            string old =
                "\"provinces\":[{\"id\":\"p1\",\"neighbours\":[\"p2\"]},{\"id\":\"p2\",\"neighbours\":[\"p1\"]}]";
            string directory = new ContentFixture().Edit("countries.json", old, bad).Write();
            try
            {
                Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
