using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Data;
using GS.Research;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class ResearchLoaderTests
    {
        private static readonly string[] WarheadAxes = { "daya", "kecepatan", "jangkauan" };
        private static readonly string[] CoreBranches = { "rudal", "reaktor", "kereta_api", "pertanian", "kedokteran" };
        private static readonly HashSet<string> StockIds = new HashSet<string> { "pendidikan", "uang" };

        [Test]
        public void ShippedResearchDataLoads()
        {
            ResearchCatalog catalog = Shipped();
            Assert.That(catalog.Tuning.Levels, Has.Count.EqualTo(5));
            ResearchBranch warhead = catalog.Branches.Single(branch => branch.BranchId == "nuklir_hulu_ledak");
            Assert.That(warhead.Tiers, Has.Count.EqualTo(4));
            Assert.That(warhead.Tiers[0].Gains.Keys, Is.EquivalentTo(WarheadAxes));
        }

        [Test]
        public void EveryTechnologyUsesTheSameSchema()
        {
            string[] ids = Shipped().Branches.Select(branch => branch.BranchId).ToArray();
            Assert.That(ids, Is.SupersetOf(CoreBranches));
        }

        [Test]
        public void LaterRailTiersAreNamedAndEveryDirectionHasATradeOff()
        {
            ResearchCatalog catalog = Shipped();
            ResearchBranch rail = catalog.Branches.Single(branch => branch.BranchId == "kereta_api");
            Assert.That(rail.Tiers.Select(tier => tier.Name), Does.Contain("maglev").And.Contain("vactrain"));
            foreach (ResearchBranch branch in catalog.Branches)
            {
                foreach (DirectionDefinition direction in branch.Directions.Skip(1))
                {
                    bool gives = direction.Weights.Values.Any(weight => weight > 1.0);
                    bool costs = direction.Weights.Values.Any(weight => weight < 1.0);
                    Assert.That(gives && costs, Is.True, branch.BranchId + direction.Name);
                }
            }
        }

        [Test]
        public void AnInvertedGainIntervalIsRejected()
        {
            string json = File.ReadAllText(Path.Combine(DataDirectory.Find(), "research.json"));
            string broken = json.Replace("\"min\": 0.8", "\"min\": 9.8", System.StringComparison.Ordinal);
            var error = Assert.Throws<InvalidDataException>(() => LoadText(broken));
            Assert.That(error!.Message, Does.Contain("min <= max"));
        }

        [Test]
        public void ATierMissingAnAxisIsRejected()
        {
            JObject root = JObject.Parse(File.ReadAllText(Path.Combine(DataDirectory.Find(), "research.json")));
            var gains = (JObject)root["branches"]![2]!["tiers"]![0]!["gains"]!;
            gains.Remove(gains.Properties().First().Name);
            var error = Assert.Throws<InvalidDataException>(() => LoadText(root.ToString()));
            Assert.That(error!.Message, Does.Contain("every axis"));
        }

        [Test]
        public void AnUnknownFundingStockIsRejected()
        {
            JObject root = JObject.Parse(File.ReadAllText(Path.Combine(DataDirectory.Find(), "research.json")));
            root["moneyStock"] = "tidak_ada";
            var error = Assert.Throws<InvalidDataException>(() => LoadText(root.ToString()));
            Assert.That(error!.Message, Does.Contain("tidak_ada"));
        }

        private static ResearchCatalog Shipped()
        {
            return ResearchLoader.Load(DataDirectory.Find(), StockIds)!;
        }

        private static void LoadText(string json)
        {
            string directory = Path.Combine(Path.GetTempPath(), "gs_research_" + Path.GetRandomFileName());
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "research.json"), json);
            try
            {
                ResearchLoader.Load(directory, StockIds);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
