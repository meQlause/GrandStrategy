using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Candidates = System.Collections.Generic.IReadOnlyList<GS.Actors.Candidate>;
using Governments = System.Collections.Generic.Dictionary<string, GS.Actors.Government>;

namespace GS.Sim
{
    internal sealed class DiplomacyDesk : Forkable
    {
        private readonly long _seed;
        private ModelSet _models;
        private Governments _governments;
        private DecisionDesk _decisions;

        public DiplomacyDesk(ModelSet models, Governments governments, DecisionDesk decisions, long seed)
        {
            _models = models;
            _governments = governments;
            _decisions = decisions;
            _seed = seed;
        }

        public void Decide(Country country, ForecastPlan plan)
        {
            DiplomacyStep diplomacy = _models.Diplomacy;
            if (!diplomacy.Rules.IsActive)
            {
                return;
            }

            diplomacy.SetYear(plan.Key.Year);
            Government government = _governments[country.CountryId];
            Candidates built = DiplomacyMoveOps.BuildOptions(_models, country, plan, Scale(country.CountryId));
            Candidates options = CapitalGate.Within(built, government.Capital);
            if (options.Count < 2)
            {
                return;
            }

            Verdict? verdict = _decisions.Decide(country, options, plan);
            if (verdict != null)
            {
                Adopt(country, government, verdict, plan.Key.Year);
            }
        }

        public void Resolve(int year)
        {
            DiplomacyStep diplomacy = _models.Diplomacy;
            if (!diplomacy.Rules.IsActive)
            {
                return;
            }

            diplomacy.SetYear(year);
            foreach (PactOffer offer in diplomacy.Book.Offers.ToList())
            {
                if (!_models.IsLive(offer.TargetId) || !_models.IsLive(offer.ProposerId))
                {
                    diplomacy.Book.RemoveOffer(offer.OfferId);
                    continue;
                }

                if (offer.TargetId != diplomacy.PlayerCountryId)
                {
                    EvaluateOffer(offer, year);
                }
            }
        }

        public void EvaluateOffer(PactOffer offer, int year)
        {
            DiplomacyStep diplomacy = _models.Diplomacy;
            diplomacy.SetYear(year);
            int index = FindCountryIndex(offer.TargetId);
            if (index < 0)
            {
                diplomacy.Book.RemoveOffer(offer.OfferId);
                return;
            }

            Country target = _models.Countries[index];
            var options = new List<Candidate> { Candidate.Keep, AcceptCandidate(offer) };
            ForecastPlan plan = ForecastPlans.For(_models, target, new StreamKey(_seed, year, index));
            Verdict? verdict = _decisions.Decide(target, options, plan);
            bool accept = verdict != null && verdict.Chosen.Label.Kind != CandidateKind.Keep;
            diplomacy.RespondOffer(offer, accept, year);
        }

        public bool ProposeDirect(string countryId, DiplomacyMove move, int year)
        {
            DiplomacyMove checkedMove = move ?? throw new ArgumentNullException(nameof(move));
            DiplomacyStep diplomacy = _models.Diplomacy;
            bool isAllowed =
                diplomacy.Rules.IsActive
                && _models.IsLive(countryId)
                && DiplomacyMoveOps.HasLiveCountryTarget(_models, countryId, checkedMove);
            if (!isAllowed)
            {
                return false;
            }

            double cost = DiplomacyMoveOps.MoveCost(diplomacy, checkedMove, Scale(countryId));
            Government government = _governments[countryId];
            if (cost < 0.0 || !government.TrySpend(cost, CapitalReasons.Diplomacy))
            {
                return false;
            }

            diplomacy.SetYear(year);
            if (!diplomacy.ApplyLive(checkedMove, countryId, _models))
            {
                government.Grant(cost, CapitalReasons.Refund);
                return false;
            }

            ResolveDirectOffer(countryId, checkedMove, year);
            return true;
        }

        public bool RespondOffer(string offerId, bool accept, int year)
        {
            PactOffer? offer = _models.Diplomacy.Book.Offers.FirstOrDefault(item => item.OfferId == offerId);
            return offer != null
                && _models.IsLive(offer.TargetId)
                && _models.IsLive(offer.ProposerId)
                && _models.Diplomacy.RespondOffer(offer, accept, year);
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _governments = map.CopyEach(_governments, map.Fork);
            _decisions = map.Fork(_decisions);
        }

        private static Candidate AcceptCandidate(PactOffer offer)
        {
            DiplomacyMoveKind kind =
                offer.Kind == PactKind.Alliance
                    ? DiplomacyMoveKind.ProposeAlliance
                    : DiplomacyMoveKind.ProposeTradePact;
            var move = new DiplomacyMove(kind, offer.ProposerId);
            string text = "terima:" + offer.OfferId;
            var moves = new List<LeverMove>();
            var label = new CandidateLabel(CandidateKind.Diplomacy, text, 0.0, moves);
            var edit = new PolicyEdit(new Dictionary<string, int>(), null).WithDiplomacy(move);
            return new Candidate(label, edit, 0.0, 0);
        }

        private static bool IsMatch(PactOffer item, string proposerId, string targetId, PactKind kind) =>
            item.ProposerId == proposerId && item.TargetId == targetId && item.Kind == kind;

        private void Adopt(Country country, Government government, Verdict verdict, int year)
        {
            Candidate chosen = verdict.Chosen;
            DiplomacyMove? move = chosen.Edit.Diplomacy;
            if (move == null || !government.TrySpend(chosen.Cost, CapitalReasons.Diplomacy))
            {
                return;
            }

            _models.Diplomacy.SetYear(year);
            _models.Diplomacy.ApplyLive(move, country.CountryId, _models);
        }

        private void ResolveDirectOffer(string countryId, DiplomacyMove move, int year)
        {
            bool isOffer =
                move.Kind == DiplomacyMoveKind.ProposeAlliance || move.Kind == DiplomacyMoveKind.ProposeTradePact;
            if (!isOffer || move.TargetId == _models.Diplomacy.PlayerCountryId)
            {
                return;
            }

            PactKind pactKind = move.Kind == DiplomacyMoveKind.ProposeAlliance ? PactKind.Alliance : PactKind.TradePact;
            PactOffer? offer = FindOffer(countryId, move.TargetId, pactKind);
            if (offer != null)
            {
                EvaluateOffer(offer, year);
            }
        }

        private PactOffer? FindOffer(string proposerId, string targetId, PactKind kind)
        {
            return _models.Diplomacy.Book.Offers.FirstOrDefault(item => IsMatch(item, proposerId, targetId, kind));
        }

        private double Scale(string countryId) =>
            _models.Content.World.Politics.Actors.Policy.CostScale.PowerAt(_models.Society.Read(countryId).Direction);

        private int FindCountryIndex(string countryId) =>
            _models.Countries.ToList().FindIndex(item => item.CountryId == countryId);
    }
}
