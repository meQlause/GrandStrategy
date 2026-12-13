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
    public sealed class DiplomacyIntegrationTests
    {
        [Test]
        public void ProposeAndBreakBilateralPactsUpdateSnapshotsAndRelations()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 7);
            sim.SetPlayerCountry("ardenia");
            var snapshots = new List<YearSnapshotEventArgs>();
            sim.YearCompleted += (sender, args) => snapshots.Add(args);
            var tradeMove = new DiplomacyMove(DiplomacyMoveKind.ProposeTradePact, "bumira");

            Assert.That(sim.ProposeDiplomacy("ardenia", tradeMove), Is.True);
            sim.Run(1);
            CountrySnapshot afterPact = CountryOf(snapshots[snapshots.Count - 1], "ardenia");
            Assert.That(afterPact.Diplomacy.TradePactCount, Is.GreaterThanOrEqualTo(1));
            Assert.That(afterPact.Diplomacy.TradePartners, Does.Contain("bumira"));

            double relationBeforeBreak = afterPact.Trade.Relations["bumira"].Value;
            var breakTrade = new DiplomacyMove(DiplomacyMoveKind.BreakTradePact, "bumira");
            Assert.That(sim.ProposeDiplomacy("ardenia", breakTrade), Is.True);
            sim.Run(1);
            CountrySnapshot afterBreak = CountryOf(snapshots[snapshots.Count - 1], "ardenia");
            Assert.That(afterBreak.Diplomacy.TradePartners, Does.Not.Contain("bumira"));
            Assert.That(afterBreak.Trade.Relations["bumira"].Value, Is.LessThan(relationBeforeBreak));
        }

        [Test]
        public void AiOfferToPlayerStaysPendingUntilAcceptedOrRejected()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var offerSource = new OfferTargetSource("ardenia");
            var sim = new Simulation(content, 11, id => id == "cyrenex" ? offerSource : new SilentSource());
            sim.SetPlayerCountry("ardenia");
            var snapshots = new List<YearSnapshotEventArgs>();
            sim.YearCompleted += (sender, args) => snapshots.Add(args);

            sim.Run(3);
            IReadOnlyList<PactOffer> pending = sim.PendingDiplomacyOffers("ardenia");
            Assert.That(pending, Is.Not.Empty);
            CountrySnapshot mid = CountryOf(snapshots[snapshots.Count - 1], "ardenia");
            Assert.That(mid.Diplomacy.PendingOfferCount, Is.EqualTo(pending.Count));

            PactOffer first = pending[0];
            Assert.That(sim.RespondDiplomacyOffer(first.OfferId, true), Is.True);
            Assert.That(sim.PendingDiplomacyOffers("ardenia"), Has.Count.EqualTo(pending.Count - 1));
            sim.Run(1);
            CountrySnapshot accepted = CountryOf(snapshots[snapshots.Count - 1], "ardenia");
            bool hasLink =
                accepted.Diplomacy.TradePartners.Contains("cyrenex") || accepted.Diplomacy.Allies.Contains("cyrenex");
            Assert.That(hasLink, Is.True);

            var rejectSim = new Simulation(content, 11, id => id == "cyrenex" ? offerSource : new SilentSource());
            rejectSim.SetPlayerCountry("ardenia");
            rejectSim.Run(3);
            PactOffer toReject = rejectSim.PendingDiplomacyOffers("ardenia")[0];
            Assert.That(rejectSim.RespondDiplomacyOffer(toReject.OfferId, false), Is.True);
            bool stillThere = rejectSim.PendingDiplomacyOffers("ardenia").Any(item => item.OfferId == toReject.OfferId);
            Assert.That(stillThere, Is.False);
        }

        [Test]
        public void DefendingAllyReinforcesCombatSharesLossesAndBetrayalPenalizes()
        {
            double noAllyBalance = RunBattleWithAlly(false, out _, out _);
            double withAllyBalance = RunBattleWithAlly(true, out double allyTroopsLeft, out double allyRelation);

            Assert.That(withAllyBalance, Is.LessThan(noAllyBalance));
            Assert.That(allyTroopsLeft, Is.LessThan(24.0));
            Assert.That(allyRelation, Is.GreaterThan(0.0));

            ModelSet betrayalModels = CreateModels();
            betrayalModels.Diplomacy.Book.AddAlliance("ardenia", "cyrenex");
            betrayalModels.ById["ardenia"].Ledger.Add("reputasi", 20.0);
            double relBefore = betrayalModels.Trade.Relations.Get("cyrenex", "ardenia");
            var declare = new WarMove(WarMoveKind.Declare, "cyrenex", PeaceTerms.StatusQuo);
            betrayalModels.War.Apply(declare, "ardenia", new List<ScoreTerm>());

            Assert.That(betrayalModels.Diplomacy.Book.HasAlliance("ardenia", "cyrenex"), Is.False);
            Assert.That(betrayalModels.Trade.Relations.Get("cyrenex", "ardenia"), Is.LessThan(relBefore));
            Assert.That(betrayalModels.ById["ardenia"].Ledger.Get("reputasi"), Is.LessThan(20.0));
        }

        [Test]
        public void BalancingReducesChallengerRelationAndAllianceSecurityReflectsThreat()
        {
            ModelSet models = CreateModels();
            var rankings = new Dictionary<string, PowerRanking>
            {
                { "ardenia", new PowerRanking(1, 0.85, "adidaya", new Dictionary<string, double>()) },
                { "bumira", new PowerRanking(2, 0.72, "kekuatan_besar", new Dictionary<string, double>()) },
                { "cyrenex", new PowerRanking(3, 0.35, "negara_kecil", new Dictionary<string, double>()) },
            };
            double before = models.Trade.Relations.Get("bumira", "ardenia");
            var records = models.Diplomacy.FinishYear(2001, rankings, models.Trade.Relations);

            Assert.That(models.Trade.Relations.Get("bumira", "ardenia"), Is.LessThan(before));
            Assert.That(records.Any(item => item.Kind == "balancing" && item.TargetId == "ardenia"), Is.True);

            IReadOnlyList<AssetValue> assets = models.Content.World.Politics.Actors.Scoring.Forecast.Assets;
            double unallied = ReadSecurity(models, "cyrenex", assets);
            models.Diplomacy.Book.AddAlliance("cyrenex", "bumira");
            double allied = ReadSecurity(models, "cyrenex", assets);
            Assert.That(allied, Is.GreaterThan(unallied));
        }

        private static double ReadSecurity(ModelSet models, string id, IReadOnlyList<AssetValue> assets)
        {
            var inputs = new MetricInputs(models, id, false);
            return OutlookReader.Metrics(models.ById[id], inputs, assets)[ActorKeys.AllianceSecurity];
        }

        private static double RunBattleWithAlly(bool withAlly, out double allyTroopsLeft, out double allyRelation)
        {
            ModelSet models = CreateModels();
            if (withAlly)
            {
                models.Diplomacy.Book.AddAlliance("cyrenex", "ardenia");
            }

            models.War.Book.Open("bumira", "cyrenex", 2000);
            double beforeTroops = models.ById["ardenia"].Ledger.Get("pasukan");
            Assert.That(beforeTroops, Is.EqualTo(24.0));
            models.War.Tick(TickScheduler.Resolve(0), 4.0);
            allyTroopsLeft = models.ById["ardenia"].Ledger.Get("pasukan");
            allyRelation = models.Trade.Relations.Get("cyrenex", "ardenia");
            return models.War.Book.Fronts[0].Balance;
        }

        private static CountrySnapshot CountryOf(YearSnapshotEventArgs snapshot, string id) =>
            snapshot.Countries.Single(item => item.CountryId == id);

        private static ModelSet CreateModels()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        private sealed class OfferTargetSource : IDecisionSource
        {
            private readonly string _targetId;

            public OfferTargetSource(string targetId)
            {
                _targetId = targetId;
            }

            public Verdict Decide(DecisionContext context)
            {
                foreach (Candidate item in context.Candidates)
                {
                    if (IsOffer(item.Edit.Diplomacy))
                    {
                        return new Verdict(item, new List<ScoreTerm>());
                    }
                }

                return new Verdict(Candidate.Keep, new List<ScoreTerm>());
            }

            private bool IsOffer(DiplomacyMove? move) =>
                move != null
                && move.TargetId == _targetId
                && (move.Kind == DiplomacyMoveKind.ProposeTradePact || move.Kind == DiplomacyMoveKind.ProposeAlliance);
        }
    }
}
