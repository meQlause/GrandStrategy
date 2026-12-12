using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Actors
{
    public static class OrganizationCandidates
    {
        public static IReadOnlyList<Candidate> Build(DiplomacyContext context, Ids activeIds, double costScale)
        {
            DiplomacyContext checkedContext = context ?? throw new ArgumentNullException(nameof(context));
            Ids active = activeIds ?? throw new ArgumentNullException(nameof(activeIds));
            OrganizationBook book = checkedContext.Book.Organizations;
            if (!book.Rules.IsActive || book.IsOnCooldown(checkedContext.SelfId, checkedContext.Year))
            {
                return new List<Candidate> { Candidate.Keep };
            }

            return new Builder(checkedContext, active, costScale).Run();
        }

        private sealed class Builder
        {
            private readonly DiplomacyContext _context;
            private readonly OrganizationBook _book;
            private readonly OrganizationRules _rules;
            private readonly HashSet<string> _active;
            private readonly IReadOnlyList<Organization> _mine;
            private readonly double _costScale;
            private readonly List<Candidate> _all = new List<Candidate> { Candidate.Keep };

            public Builder(DiplomacyContext context, Ids activeIds, double costScale)
            {
                _context = context;
                _book = context.Book.Organizations;
                _rules = _book.Rules;
                _active = new HashSet<string>(activeIds, StringComparer.Ordinal);
                _mine = _book.ForCountry(context.SelfId);
                _costScale = costScale;
            }

            public List<Candidate> Run()
            {
                AddLeaves();
                if (_mine.Count < _rules.MaxPerCountry)
                {
                    AddJoins();
                    AddCreates();
                }

                return _all;
            }

            private void AddLeaves()
            {
                foreach (Organization org in _mine.OrderBy(item => item.OrganizationId, StringComparer.Ordinal))
                {
                    OrganizationTypeRule? type = _rules.TypeOf(org.TypeId);
                    if (type != null)
                    {
                        AddMove(DiplomacyMoveKind.LeaveOrganization, org.OrganizationId, org.TypeId, type.LeaveCost);
                    }
                }
            }

            private void AddJoins()
            {
                foreach (Organization org in _book.All.OrderBy(item => item.OrganizationId, StringComparer.Ordinal))
                {
                    if (CanJoin(org, out OrganizationTypeRule? type))
                    {
                        AddMove(DiplomacyMoveKind.JoinOrganization, org.OrganizationId, org.TypeId, type!.JoinCost);
                    }
                }
            }

            private void AddCreates()
            {
                if (_book.All.Count >= _rules.MaxTotal)
                {
                    return;
                }

                IEnumerable<string> partners = _active
                    .Where(id => id != _context.SelfId)
                    .OrderBy(id => id, StringComparer.Ordinal);
                foreach (string partnerId in partners)
                {
                    if (_book.ForCountry(partnerId).Count < _rules.MaxPerCountry && !IsPartnerCooling(partnerId))
                    {
                        AddCreateTypes(partnerId);
                    }
                }
            }

            private void AddCreateTypes(string partnerId)
            {
                double relation = _context.RelationTo(partnerId);
                foreach (OrganizationTypeRule type in _rules.Types)
                {
                    bool allowed = type.MaxMembers >= 2 && relation >= type.MinRelation;
                    if (allowed && !SharesType(type.TypeId, partnerId))
                    {
                        AddMove(DiplomacyMoveKind.CreateOrganization, partnerId, type.TypeId, type.CreateCost);
                    }
                }
            }

            private bool CanJoin(Organization org, out OrganizationTypeRule? type)
            {
                type = _rules.TypeOf(org.TypeId);
                bool hasSpace = type != null && org.Members.Count > 0 && org.Members.Count < type.MaxMembers;
                if (!hasSpace || org.Contains(_context.SelfId) || !org.Members.All(_active.Contains))
                {
                    return false;
                }

                double mean = org.Members.Average(_context.RelationTo);
                return mean >= type!.MinRelation;
            }

            private bool IsPartnerCooling(string partnerId) => _book.IsOnCooldown(partnerId, _context.Year);

            private bool SharesType(string typeId, string partnerId)
            {
                return _mine.Any(org => org.TypeId == typeId && org.Contains(partnerId));
            }

            private void AddMove(DiplomacyMoveKind kind, string targetId, string typeId, double baseCost)
            {
                var move = new DiplomacyMove(kind, targetId, typeId);
                string subject = kind + ":" + targetId + ":" + typeId;
                var label = new CandidateLabel(CandidateKind.Organization, subject, 0.0, new List<LeverMove>());
                var edit = new PolicyEdit(new Dictionary<string, int>(), null).WithDiplomacy(move);
                _all.Add(new Candidate(label, edit, baseCost * _costScale, 0));
            }
        }
    }
}
