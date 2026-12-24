using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class InternationalAidTests
    {
        [Test]
        public void SendAidTransfersStocksImprovesRelationsReputationAndRepairsRecipient()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            WarField field = FieldFrom(models);
            field.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            field.Damage.Inflict("ardenia_a1_1", "infrastruktur", 0.5);
            double damageBefore = field.Damage.Read("ardenia_a1_1", "produksi");
            Country donor = field.Countries["cyrenex"];
            Country recipient = field.Countries["ardenia"];
            double donorMoney = donor.Ledger.Get("uang");
            double donorGoods = donor.Ledger.Get("barang_industri");
            double donorRep = donor.Ledger.Get("reputasi");
            double relForward = field.Relations.Get("cyrenex", "ardenia");
            double relBackward = field.Relations.Get("ardenia", "cyrenex");
            var move = new WarMove(WarMoveKind.SendAid, "ardenia", PeaceTerms.StatusQuo);

            WarResolution.Apply(field, move, "cyrenex", Array.Empty<ScoreTerm>());

            AidRules aid = field.Rules.Aid;
            Assert.That(donor.Ledger.Get("uang"), Is.EqualTo(donorMoney - aid.Package.Money).Within(1e-9));
            Assert.That(donor.Ledger.Get("barang_industri"), Is.EqualTo(donorGoods - aid.Package.Goods).Within(1e-9));
            Assert.That(donor.Ledger.Get("reputasi"), Is.EqualTo(donorRep + aid.Impact.ReputationGain).Within(1e-9));
            Assert.That(field.Relations.Get("cyrenex", "ardenia"), Is.GreaterThan(relForward));
            Assert.That(field.Relations.Get("ardenia", "cyrenex"), Is.GreaterThan(relBackward));
            Assert.That(field.Damage.Read("ardenia_a1_1", "produksi"), Is.LessThan(damageBefore));
            Assert.That(recipient.Modifiers.Resolve(MilitaryKeys.Reconstruction, 1.0), Is.GreaterThan(1.0));
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.AidSent), Is.True);
        }

        [Test]
        public void AidCandidateIsEmittedOnlyWhenEligibleAndForecastsCleanly()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            var source = new AidPicker();
            RunWarDesk(models, source, "cyrenex");
            Assert.That(source.Offered.Any(item => IsAidTo(item, "ardenia")), Is.True);
            Assert.That(models.Trade.Relations.Get("cyrenex", "ardenia"), Is.GreaterThan(0.0));

            ModelSet hostile = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            hostile.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            hostile.War.Book.Open("cyrenex", "ardenia", 2000);
            var blocked = new AidPicker();
            RunWarDesk(hostile, blocked, "cyrenex");
            Assert.That(blocked.Offered.Any(item => IsAidTo(item, "ardenia")), Is.False);

            ModelSet broke = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            broke.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            StockLedger donorLedger = broke.ById["cyrenex"].Ledger;
            donorLedger.Remove("uang", donorLedger.Get("uang"));
            var unfunded = new AidPicker();
            RunWarDesk(broke, unfunded, "cyrenex");
            Assert.That(unfunded.Offered.Any(item => IsAidTo(item, "ardenia")), Is.False);
        }

        [Test]
        public void AidToAggressorRemainsLegalButScoresBelowKeepAndDefender()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.War.Book.Open("bumira", "ardenia", 2000);
            models.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            models.War.Damage.Inflict("bumira_b1_1", "produksi", 0.5);
            var scorer = new ScoreSource(content.World.Politics.Actors.Scoring);
            RunWarDesk(models, scorer, "cyrenex");

            Candidate aidAggressor = scorer.Offered.Single(item => IsAidTo(item, "bumira"));
            Candidate aidDefender = scorer.Offered.Single(item => IsAidTo(item, "ardenia"));
            Scored aggressorScore = scorer.Scores[aidAggressor];
            Scored defenderScore = scorer.Scores[aidDefender];
            Assert.That(aggressorScore.Total, Is.LessThan(0.0));
            Assert.That(defenderScore.Total, Is.GreaterThan(0.0));
            Assert.That(aggressorScore.Total, Is.LessThan(defenderScore.Total));
            bool hasDefense = defenderScore.Terms.Any(item => item.Name == ActorKeys.DefenseAid && item.Value > 0.0);
            Assert.That(hasDefense, Is.True);
        }

        [Test]
        public void AidToAggressorCanStillExecuteAndPenalizesVictimRelation()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            WarField field = FieldFrom(models);
            field.Book.Open("bumira", "ardenia", 2000);
            field.Damage.Inflict("bumira_b1_1", "produksi", 0.5);
            double victimBefore = field.Relations.Get("ardenia", "cyrenex");
            var move = new WarMove(WarMoveKind.SendAid, "bumira", PeaceTerms.StatusQuo);

            WarResolution.Apply(field, move, "cyrenex", Array.Empty<ScoreTerm>());

            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.AidSent), Is.True);
            Assert.That(field.Relations.Get("ardenia", "cyrenex"), Is.LessThan(victimBefore));
            Assert.That(field.DefenseAidOf("cyrenex"), Is.LessThan(0.0));
        }

        private static bool IsAidTo(Candidate candidate, string targetId)
        {
            return candidate.Edit.War?.Kind == WarMoveKind.SendAid && candidate.Edit.War.TargetId == targetId;
        }

        private static void RunWarDesk(ModelSet models, IDecisionSource source, string donorId)
        {
            ActorRules rules = models.Content.World.Politics.Actors;
            var random = new SeededRandom(1);
            var leaders = new LeaderStep(rules.Leaders, random);
            var start = new TermStart(2000, 1, new Dictionary<string, double>());
            var governments = new Dictionary<string, Government>();
            var sources = new Dictionary<string, IDecisionSource>();
            foreach (Country item in models.Countries)
            {
                governments[item.CountryId] = new Government(rules.Capital, leaders.Install(item, start));
                sources[item.CountryId] = source;
            }

            var decisions = new DecisionDesk(models, governments, sources);
            var desk = new WarDesk(models, governments, decisions, 1);
            desk.Decide(models.ById[donorId], new StreamKey(1, 2000, 0));
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        private static WarField FieldFrom(ModelSet models)
        {
            return new WarField(models.War.Rules, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = models.ById,
                PopulationId = models.Content.World.Population.PopulationStockId,
            };
        }

        private sealed class AidPicker : IDecisionSource
        {
            public List<Candidate> Offered { get; } = new List<Candidate>();

            public Verdict Decide(DecisionContext context)
            {
                Offered.AddRange(context.Candidates);
                context.Forecaster.Forecast(context.Candidates);
                Candidate? aid = context.Candidates.FirstOrDefault(item => item.Edit.War?.Kind == WarMoveKind.SendAid);
                return new Verdict(aid ?? Candidate.Keep, new List<ScoreTerm>());
            }
        }

        private sealed class ScoreSource : IDecisionSource
        {
            private readonly ScoringRules _rules;

            public ScoreSource(ScoringRules rules)
            {
                _rules = rules;
            }

            public List<Candidate> Offered { get; } = new List<Candidate>();

            public Dictionary<Candidate, Scored> Scores { get; } = new Dictionary<Candidate, Scored>();

            public Verdict Decide(DecisionContext context)
            {
                Offered.AddRange(context.Candidates);
                IReadOnlyList<Outlook> outlooks = context.Forecaster.Forecast(context.Candidates);
                var scorer = new CandidateScorer(_rules, context);
                for (int index = 0; index < context.Candidates.Count; index++)
                {
                    Candidate option = context.Candidates[index];
                    Scores[option] = scorer.Score(option, outlooks[0], outlooks[index]);
                }

                return new Verdict(Candidate.Keep, new List<ScoreTerm>());
            }
        }
    }
}
