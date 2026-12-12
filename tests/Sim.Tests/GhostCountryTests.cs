using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Events;
using GS.Sim;
using GS.Society;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class GhostCountryTests
    {
        private static readonly string[] Survivors = { "ardenia", "bumira" };

        [Test]
        public void ACountryThatLostEveryProvinceStopsRotatingLeadersWhileOthersKeepGoing()
        {
            ModelSet models = Models();
            foreach (string province in models.War.Map.OwnedBy("cyrenex"))
            {
                models.War.Map.Occupy(province, "bumira");
            }

            var actors = new ActorStep(models, new SeededRandom(1), 1, id => new SilentSource());
            for (int year = TickScheduler.StartYear; year < TickScheduler.StartYear + 120; year++)
            {
                actors.Run(year);
            }

            Assert.That(actors.Read("cyrenex").LeaderNumber, Is.EqualTo(1));
            Assert.That(actors.Read("bumira").LeaderNumber, Is.GreaterThan(1));
        }

        [Test]
        public void ModelSetReportsLivenessFromControlledProvinces()
        {
            ModelSet models = Models();
            Assert.That(models.IsLive("cyrenex"), Is.True);
            foreach (string province in models.War.Map.OwnedBy("cyrenex"))
            {
                models.War.Map.Occupy(province, "bumira");
            }

            Assert.That(models.IsLive("cyrenex"), Is.False);
            Assert.That(models.IsLive("bumira"), Is.True);
        }

        [Test]
        public void EliminatedCountryStopsMobilizingAndLeavesTheEventScopes()
        {
            ModelSet models = Models();
            Country country = models.ById["cyrenex"];
            foreach (Province province in country.Provinces)
            {
                models.War.Map.Annex(province.ProvinceId, "bumira");
            }

            string troops = models.War.Rules.Stocks.TroopsId;
            double before = country.Ledger.Get(troops);
            models.War.Tick(TickScheduler.Resolve(0), 1.0);

            Assert.That(country.Ledger.Get(troops), Is.EqualTo(before));
            Assert.That(new EventReach(models).Ids(EventScope.Country), Does.Not.Contain(country.CountryId));
        }

        [Test]
        public void AnnualReportOmitsCountriesWithoutTerritory()
        {
            ModelSet models = Models();
            foreach (string province in models.War.Map.OwnedBy("cyrenex"))
            {
                models.War.Map.Occupy(province, "bumira");
            }

            var actors = new ActorStep(models, new SeededRandom(1), 1, id => new SilentSource());
            var market = new MarketStep(models, new List<Participant>());
            var readers = new Readers(models, actors, market, new MigrationReader());
            var live = models.Content.Countries.Where(country => models.IsLive(country.CountryId)).ToList();
            var snapshot = SnapshotBuilder.Build(TickScheduler.StartYear, models.Content, readers, live);

            var countries = snapshot.Countries.Select(country => country.CountryId);
            Assert.That(countries, Is.EquivalentTo(Survivors));
        }

        private static ModelSet Models()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
