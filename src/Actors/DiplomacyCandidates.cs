using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Actors
{
    public static class DiplomacyCandidates
    {
        public static IReadOnlyList<Candidate> Build(DiplomacyContext context, Ids activeIds, double costScale)
        {
            DiplomacyContext checkedContext = context ?? throw new ArgumentNullException(nameof(context));
            Ids active = activeIds ?? throw new ArgumentNullException(nameof(activeIds));
            if (!checkedContext.Book.Rules.IsActive)
            {
                return new List<Candidate> { Candidate.Keep };
            }

            return new Builder(checkedContext, costScale).Run(active);
        }

        private sealed class Builder
        {
            private readonly DiplomacyContext _context;
            private readonly BilateralRules _rules;
            private readonly double _costScale;
            private readonly int _allies;
            private readonly int _pacts;
            private readonly List<Candidate> _all = new List<Candidate> { Candidate.Keep };

            public Builder(DiplomacyContext context, double costScale)
            {
                _context = context;
                _rules = context.Book.Rules;
                _costScale = costScale;
                _allies = context.Book.AlliesOf(context.SelfId).Count;
                _pacts = context.Book.TradePartnersOf(context.SelfId).Count;
            }

            public List<Candidate> Run(IReadOnlyList<string> activeIds)
            {
                var targets = activeIds
                    .Where(id => id != _context.SelfId)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(id => id, StringComparer.Ordinal);
                foreach (string targetId in targets)
                {
                    AddForTarget(targetId);
                }

                return _all;
            }

            private static Candidate Make(DiplomacyMoveKind kind, string targetId, double cost)
            {
                var move = new DiplomacyMove(kind, targetId);
                string subject = kind + ":" + targetId;
                var label = new CandidateLabel(CandidateKind.Diplomacy, subject, 0.0, new List<LeverMove>());
                var edit = new PolicyEdit(new Dictionary<string, int>(), null).WithDiplomacy(move);
                return new Candidate(label, edit, cost, 0);
            }

            private void AddForTarget(string targetId)
            {
                if (_context.Book.IsOnCooldown(_context.SelfId, targetId, _context.Year))
                {
                    return;
                }

                double relation = _context.RelationTo(targetId);
                AddAlliance(targetId, relation);
                AddTradePact(targetId, relation);
            }

            private void AddAlliance(string targetId, double relation)
            {
                if (_context.Book.HasAlliance(_context.SelfId, targetId))
                {
                    _all.Add(Make(DiplomacyMoveKind.BreakAlliance, targetId, _rules.BreakAllianceCost * _costScale));
                    return;
                }

                bool underCap =
                    _allies < _rules.MaxAlliances && _context.Book.AlliesOf(targetId).Count < _rules.MaxAlliances;
                if (underCap && relation >= _rules.AllianceMinRelation)
                {
                    double cost = _rules.ProposeAllianceCost * _costScale;
                    _all.Add(Make(DiplomacyMoveKind.ProposeAlliance, targetId, cost));
                }
            }

            private void AddTradePact(string targetId, double relation)
            {
                if (_context.Book.HasTradePact(_context.SelfId, targetId))
                {
                    _all.Add(Make(DiplomacyMoveKind.BreakTradePact, targetId, _rules.BreakTradePactCost * _costScale));
                    return;
                }

                bool underCap =
                    _pacts < _rules.MaxTradePacts
                    && _context.Book.TradePartnersOf(targetId).Count < _rules.MaxTradePacts;
                if (underCap && relation >= _rules.TradePactMinRelation)
                {
                    double cost = _rules.ProposeTradePactCost * _costScale;
                    _all.Add(Make(DiplomacyMoveKind.ProposeTradePact, targetId, cost));
                }
            }
        }
    }
}
