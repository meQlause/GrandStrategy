using System;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class ActorLoaderTests
    {
        [Test]
        public void FixtureActorsLoadWithLeversOptionsTraitsAndAgendas()
        {
            ActorRules rules = ContentLoader.Load(new ContentFixture().Write()).World.Politics.Actors;
            Assert.That(rules.Policy.Levers, Has.Count.EqualTo(4));
            Assert.That(rules.Policy.Levers[0].Terms.IsDelayed, Is.True);
            Assert.That(rules.Policy.Levers[1].Terms.IsDelayed, Is.False);
            Assert.That(rules.Policy.Options[0].Relief!.DebtCut, Is.EqualTo(0.9));
            Assert.That(rules.Leaders.Traits[1].DelayScale, Is.EqualTo(0.5));
            Assert.That(rules.Leaders.Traits[0].Modifiers[0].Source, Is.EqualTo("leader-ekonom"));
            Assert.That(rules.Leaders.Agendas[0].Direction, Is.EqualTo(-1.0));
            Assert.That(rules.Scoring.Risks[ActorKeys.DebtToOutput], Is.EqualTo(-0.2));
            Assert.That(rules.Scoring.Forecast.HorizonYears, Is.EqualTo(3));
            Assert.That(rules.Scoring.Weights.Capital.Scarcity, Is.EqualTo(2.0));
        }

        [Test]
        public void ForecastAssetsAndLeaderBiasLoadFromData()
        {
            ActorRules rules = ContentLoader.Load(new ContentFixture().Write()).World.Politics.Actors;
            AssetValue asset = rules.Scoring.Forecast.Assets[0];
            Assert.That(asset.StockId, Is.EqualTo("pangan"));
            Assert.That(asset.Weight, Is.EqualTo(0.5));
            Assert.That(rules.Leaders.Traits[0].Bias[SocietyKeys.Stability], Is.EqualTo(2.0));
        }

        [Test]
        public void ShippedAssetsAreValuedAndEveryAgendaMetricIsKnown()
        {
            ActorRules rules = ContentLoader.Load(DataDirectory.Find()).World.Politics.Actors;
            Assert.That(rules.Scoring.Forecast.Assets, Is.Not.Empty);
            Assert.That(rules.Leaders.Traits.Any(trait => trait.Bias.Count > 0), Is.True);
        }

        [Test]
        public void ShippedActorsHaveFourCrisisOptionsAndTheHorizonCoversTheDelay()
        {
            ActorRules rules = ContentLoader.Load(DataDirectory.Find()).World.Politics.Actors;
            Assert.That(rules.Policy.Options, Has.Count.GreaterThanOrEqualTo(5));
            PowerEnds delay = rules.Policy.DelayMonths;
            double longest = Math.Max(delay.Democratic, delay.Authoritarian);
            Assert.That(rules.Scoring.Forecast.HorizonYears * 12, Is.GreaterThan(longest));
        }

        [Test]
        public void ShippedBureaucracyAndAnnexationRulesLoadFromData()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            BureaucracyRules bureaucracy = content.World.Politics.Actors.Bureaucracy;
            Assert.That(bureaucracy.IsActive, Is.True);
            Assert.That(bureaucracy.Levels, Has.Count.EqualTo(5));
            Assert.That(content.World.Economy.Finance.Rules.Bureaucracy.IsActive, Is.True);
            Assert.That(content.World.Politics.War.Annexation.IsActive, Is.True);
        }

        [TestCase("\"horizonYears\":3", "\"horizonYears\":1", "horizon")]
        [TestCase("\"coarseHorizonYears\":3", "\"coarseHorizonYears\":9", "coarse")]
        [TestCase("\"bucketWeeks\":4", "\"bucketWeeks\":5", "buckets")]
        [TestCase("\"target\":\"tax:income\"", "\"target\":\"tax:ghost\"", "tax:ghost")]
        [TestCase("\"utang_terhadap_output\":-0.2", "\"ghost_metric\":-0.2", "ghost_metric")]
        [TestCase("\"target\":\"farm\",\"multiplier\":1.05", "\"target\":\"ghost\",\"multiplier\":1.05", "ghost")]
        [TestCase("\"min\":3,\"max\":5", "\"min\":6,\"max\":5", "termYears")]
        [TestCase("\"metric\":\"utang_terhadap_output\"", "\"metric\":\"ghost\"", "ghost")]
        [TestCase("\"floor\":0.3", "\"floor\":1", "floor")]
        [TestCase("\"cap\":5,", "\"cap\":1,", "political capital")]
        [TestCase("\"stock\":\"pangan\",\"weight\":0.5", "\"stock\":\"ghost\",\"weight\":0.5", "ghost")]
        [TestCase("\"bias\":{\"stabilitas\":2}", "\"bias\":{\"ghost\":2}", "ghost")]
        [TestCase("\"weight\":0.5,\"half\":1", "\"weight\":0.5,\"half\":0", "half")]
        public void InvalidActorsNameTheProblem(string old, string replacement, string expected)
        {
            string directory = new ContentFixture().Edit("actors.json", old, replacement).Write();
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            Assert.That(error!.Message, Does.Contain(expected));
        }
    }
}
