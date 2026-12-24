using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class ProgramLoaderTests
    {
        private const string Programs =
            "{\"programs\":{\"habit\":{\"gainRate\":0.04,\"fadeRate\":0.02,\"weight\":1},"
            + "\"demand\":{\"heat\":0.6,\"lift\":2,\"targets\":[\"farm\"],\"trendRate\":0.02,"
            + "\"idleHalf\":0.05,\"gapHalf\":0.04},"
            + "\"projects\":{\"stock\":\"pangan\",\"yield\":0.4,\"investmentRecipe\":\"farm\",\"elasticity\":0.7},"
            + "\"wages\":{\"grp\":1},\"packages\":[{\"target\":\"sector:farm\",\"levels\":[{},"
            + "{\"belanja:usaha\":{\"add\":0.01},\"farm\":{\"times\":1.05}}]}]},";

        private const string Lever =
            "\"levers\":[{\"id\":\"subsidi_farm\",\"target\":\"sector:farm\",\"cost\":0.5,\"levels\":[0,1],"
            + "\"names\":[\"mati\",\"hidup\"],\"start\":\"hidup\"},";

        [Test]
        public void WithoutTheSectionProgramsAreOff()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            Assert.That(content.World.Economy.Finance.Rules.Programs.IsActive, Is.False);
        }

        [Test]
        public void ACountryWithoutAnEntryStartsAtTheNamedStart()
        {
            ContentSet content = ContentLoader.Load(Fixture().Write());
            Assert.That(content.World.Economy.Finance.Rules.Programs.Packages.Count, Is.EqualTo(1));
            FiscalPolicy policy = content.World.Economy.Finance.Policies["one"];
            Assert.That(policy.Steps["sector:farm"], Is.EqualTo(1));
            Assert.That(policy.StartSteps["sector:farm"], Is.EqualTo(1));
        }

        [TestCase("\"farm\":{\"times\":1.05}", "\"hantu\":{\"times\":1.05}")]
        [TestCase("\"farm\":{\"times\":1.05}", "\"farm\":{\"times\":0}")]
        [TestCase("\"levels\":[{},", "\"levels\":[{},{},")]
        [TestCase("\"stock\":\"pangan\",\"yield\"", "\"stock\":\"hantu\",\"yield\"")]
        [TestCase("\"target\":\"sector:farm\"", "\"target\":\"sector:hantu\"")]
        public void AProgramThatFitsNothingIsRejected(string old, string replacement)
        {
            string directory = Fixture().Edit("finance.json", old, replacement).Write();
            Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
        }

        [TestCase("world2000")]
        [TestCase("world2000_subset")]
        public void ShippedLeversEachHaveOnePackageAndEveryCountryAStart(string scenario)
        {
            string directory = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", scenario));
            ContentSet content = ContentLoader.Load(directory);
            var packages = content.World.Economy.Finance.Rules.Programs.Packages;
            Assert.That(packages.Count, Is.EqualTo(13));
            foreach (Country country in content.Countries)
            {
                FiscalPolicy policy = content.World.Economy.Finance.Policies[country.CountryId];
                Assert.That(packages.All(item => policy.Steps.ContainsKey(item.Target)), Is.True);
                Assert.That(policy.Steps.ContainsKey(TradeKeys.Ban + "pangan"), Is.True);
                Assert.That(policy.Steps.ContainsKey(TradeKeys.Ban + "energi"), Is.True);
            }
        }

        private static ContentFixture Fixture() =>
            new ContentFixture()
                .Edit("finance.json", "{\"fundsStock\"", Programs + "\"fundsStock\"")
                .Edit("actors.json", "\"levers\":[", Lever);
    }
}
