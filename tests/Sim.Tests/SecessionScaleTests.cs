using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class SecessionScaleTests
    {
        [Test]
        public void AFreedCountryLeavesWithItsOwnWeightNotAWholeCountrysWorth()
        {
            ModelSet models = Build();
            List<string> freed = models.War.Map.OwnedBy("cyrenex").ToList();
            foreach (string id in freed)
            {
                models.War.Map.Annex(id, "bumira");
            }

            double small = models.ById["cyrenex"].Scale;
            double large = models.ById["bumira"].Scale;
            double share = SecessionNaming.PopShare(models, "bumira", freed);
            Assert.That(share, Is.EqualTo(small / (small + large)).Within(1e-6));
        }

        [Test]
        public void AProvinceOfTheSameCountryKeepsItsPopulationShare()
        {
            ModelSet models = Build();
            string first = models.War.Map.OwnedBy("bumira").First();
            double share = SecessionNaming.PopShare(models, "bumira", new List<string> { first });
            Assert.That(share, Is.EqualTo(models.Focus!.Life.Share(first)).Within(1e-6));
        }

        private static ModelSet Build()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
