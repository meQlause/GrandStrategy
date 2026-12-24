using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class TechLoaderTests
    {
        private ContentSet _content = null!;
        private TechTree _tree = null!;

        private TechContent Tech => _content.Research!.Tech!;

        [OneTimeSetUp]
        public void LoadWorld2000()
        {
            _content = ContentLoader.Load(Folder("world2000"));
            _tree = TechTreeBuilder.Build(Tech, 1);
        }

        [Test]
        public void TheTreeHasAllBranchesAndTechnologies()
        {
            Assert.That(Tech.Branches.Count, Is.EqualTo(19));
            Assert.That(Tech.Branches.Count(branch => branch.OpensAt <= 2000.0), Is.EqualTo(18));
            Assert.That(Tech.Technologies.Count, Is.GreaterThanOrEqualTo(367));
            Assert.That(Tech.Families.Count, Is.GreaterThanOrEqualTo(150));
        }

        [Test]
        public void EveryOldBranchCanStillReachItsTopTier()
        {
            var steps = Tech.Rules.Lines.Values.SelectMany(items => items).ToList();
            foreach (ResearchBranch branch in _content.Research!.Branches)
            {
                int top = steps.Where(step => step.BranchId == branch.BranchId).Max(step => step.Tier);
                Assert.That(top, Is.EqualTo(branch.Tiers.Count), branch.BranchId);
            }
        }

        [Test]
        public void EveryDesignChoiceHasAPrice()
        {
            bool hasPrice = _tree.Nodes.All(node =>
                node.Design.Directions.All(item => item.Drawback != null && item.Drawback.Points < 0.0)
            );
            Assert.That(hasPrice, Is.True);
        }

        [Test]
        public void EveryDecadeUntilTheEndHasSomethingToFind()
        {
            for (long seed = 1; seed <= 5; seed++)
            {
                double[] years = TechTreeBuilder.Build(Tech, seed).Nodes.Select(node => node.Year).ToArray();
                for (int decade = 2000; decade < 2490; decade += 10)
                {
                    int found = years.Count(year => year >= decade && year < decade + 10);
                    Assert.That(found, Is.GreaterThan(0), seed + ": " + decade);
                }
            }
        }

        [Test]
        public void DronesAreGatedByResearch()
        {
            Assert.That(Tech.Rules.Channels.Count(item => item.GatedRecipe == "drone"), Is.EqualTo(1));
            Assert.That(_content.World.Politics.War.Combat.Field.Drones.IsActive, Is.True);
            Assert.That(_tree.IndexOf("drone_pengintai"), Is.GreaterThanOrEqualTo(0));
        }

        [TestCase("\"branch\": \"energi\"", "\"branch\": \"tidak_ada\"")]
        [TestCase("\"needs\": [[\"surya_fotovoltaik\"]", "\"needs\": [[\"tidak_ada\"]")]
        [TestCase("\"id\": \"tenaga_angin\"", "\"id\": \"surya_fotovoltaik\"")]
        public void ABrokenTreeIsRefused(string good, string bad)
        {
            string folder = Directory.CreateTempSubdirectory().FullName;
            foreach (string file in Directory.GetFiles(Folder("world2000_subset")))
            {
                File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));
            }

            string path = Path.Combine(folder, "technologies.json");
            string text = File.ReadAllText(path);
            Assert.That(text.Contains(good), Is.True);
            File.WriteAllText(path, text.Replace(good, bad));
            Assert.Throws<InvalidDataException>(() => ContentLoader.Load(folder));
            Directory.Delete(folder, true);
        }

        private static string Folder(string name) =>
            Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", name));
    }
}
