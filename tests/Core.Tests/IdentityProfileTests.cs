using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class IdentityProfileTests
    {
        [Test]
        public void FromCountsNormalizesSharesAndComputesDiversity()
        {
            var ethnic = new Shares { { "arden", 3.0 }, { "bumir", 1.0 } };
            var religion = new Shares { { "cahaya", 2.0 }, { "tradisi", 2.0 } };
            var ancestry = new Shares { { "ardenia", 9.0 }, { "bumira", 1.0 } };
            var profile = IdentityProfile.FromCounts(ethnic, religion, ancestry, 1000.0);

            Assert.That(profile.Ethnicity["arden"], Is.EqualTo(0.75).Within(1e-9));
            Assert.That(profile.Ethnicity["bumir"], Is.EqualTo(0.25).Within(1e-9));
            Assert.That(profile.Religion["cahaya"], Is.EqualTo(0.5).Within(1e-9));
            Assert.That(profile.Ancestry["ardenia"], Is.EqualTo(0.9).Within(1e-9));
            Assert.That(profile.Diversity, Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void FromProvincesWeightsByPopulationShareAndSetsHomeAncestry()
        {
            var one = new ProvinceTraits("dataran", 0.25, 0.5, null).WithIdentity(Profile("arden", "cahaya"));
            var two = new ProvinceTraits("kota", 0.75, 0.5, null).WithIdentity(Profile("bumir", "cahaya"));
            var empty = new List<string>();
            var provinces = new[] { new Province("p1", empty, one), new Province("p2", empty, two) };

            var profile = IdentityProfile.FromProvinces(provinces, "alpha");
            Assert.That(profile.Ethnicity["arden"], Is.EqualTo(0.25).Within(1e-9));
            Assert.That(profile.Ethnicity["bumir"], Is.EqualTo(0.75).Within(1e-9));
            Assert.That(profile.Religion["cahaya"], Is.EqualTo(1.0).Within(1e-9));
            Assert.That(profile.Ancestry["alpha"], Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void RelatednessMismatchAndReligiousShareReflectCompositionAndDiaspora()
        {
            var ethnic = new Shares { { "arden", 1.0 } };
            var religion = new Shares { { "sekuler", 0.4 }, { "cahaya", 0.6 } };
            var ancestry = new Shares { { "alpha", 0.85 }, { "beta", 0.15 } };
            var alpha = new IdentityProfile(ethnic, religion, ancestry);
            var beta = Profile("bumir", "tradisi");

            Assert.That(alpha.Affinity(beta), Is.EqualTo(0.0).Within(1e-9));
            Assert.That(alpha.Mismatch(beta), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(alpha.Relatedness(beta, "alpha", "beta"), Is.EqualTo(0.15).Within(1e-9));
            Assert.That(alpha.ReligiousShare("sekuler"), Is.EqualTo(0.6).Within(1e-9));
            Assert.That(IdentityProfile.Empty.Mismatch(alpha), Is.EqualTo(0.0));
        }

        [Test]
        public void ConstructorMakesDefensiveCopiesThatIgnoreExternalMutations()
        {
            var ethnic = new Shares { { "arden", 1.0 } };
            var religion = new Shares { { "cahaya", 1.0 } };
            var ancestry = new Shares { { "alpha", 1.0 } };
            var profile = new IdentityProfile(ethnic, religion, ancestry);

            ethnic["arden"] = 0.2;
            religion["tradisi"] = 0.8;
            ancestry["beta"] = 0.5;

            Assert.That(profile.Ethnicity["arden"], Is.EqualTo(1.0));
            Assert.That(profile.Religion.ContainsKey("tradisi"), Is.False);
            Assert.That(profile.Ancestry.ContainsKey("beta"), Is.False);
        }

        private static IdentityProfile Profile(string ethnic, string religion)
        {
            return new IdentityProfile(new Shares { { ethnic, 1.0 } }, new Shares { { religion, 1.0 } }, null);
        }
    }
}
