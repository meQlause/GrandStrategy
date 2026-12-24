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
    public sealed class PowerScoresTests
    {
        [Test]
        public void WithoutRankingTheScoreIsTheShareOfTheLargestPopulation()
        {
            ModelSet models = CreateModels();
            string stockId = models.Content.World.Population.PopulationStockId;
            double largest = models.Countries.Max(item => item.Ledger.Get(stockId));
            var scores = new PowerScores(models);
            foreach (Country country in models.Countries)
            {
                double expected = country.Ledger.Get(stockId) / largest;
                Assert.That(scores.Of(country.CountryId), Is.EqualTo(expected).Within(1e-12));
            }
        }

        [Test]
        public void StrongestOtherSkipsTheCountryItself()
        {
            ModelSet models = CreateModels();
            var scores = new PowerScores(models);
            List<string> ranked = models
                .Countries.Select(item => item.CountryId)
                .OrderByDescending(scores.Of)
                .ToList();
            Assert.That(scores.StrongestOther(ranked[0]), Is.EqualTo(scores.Of(ranked[1])));
            Assert.That(scores.StrongestOther(ranked[1]), Is.EqualTo(scores.Of(ranked[0])));
        }

        [Test]
        public void UnknownCountryScoresNothing()
        {
            Assert.That(new PowerScores(CreateModels()).Of("tidak_ada"), Is.EqualTo(0.0));
        }

        private static ModelSet CreateModels()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
