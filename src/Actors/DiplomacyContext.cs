using System;
using System.Collections.Generic;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;

namespace GS.Actors
{
    public sealed class DiplomacyContext
    {
        private readonly Dictionary<string, double> _affinities = new Dictionary<string, double>();
        private IdentityProfile? _selfIdentity;
        private Countries? _countries;
        private IdentityRules _identityRules = IdentityRules.None;

        public DiplomacyContext(DiplomacyBook book, RelationBook relations, string selfId, int year)
        {
            Book = book ?? throw new ArgumentNullException(nameof(book));
            Relations = relations ?? throw new ArgumentNullException(nameof(relations));
            SelfId = selfId ?? throw new ArgumentNullException(nameof(selfId));
            Year = year;
        }

        public DiplomacyBook Book { get; }

        public RelationBook Relations { get; }

        public string SelfId { get; }

        public int Year { get; }

        public void WithIdentity(IdentityProfile self, Countries countries, IdentityRules rules)
        {
            _selfIdentity = self;
            _countries = countries;
            _identityRules = rules;
        }

        public double RelationTo(string targetId)
        {
            double relation = Relations.Mean(SelfId, targetId);
            if (_selfIdentity == null || _countries == null || _selfIdentity.IsEmpty)
            {
                return relation;
            }

            if (!_countries.TryGetValue(targetId, out Country? target) || target.Identity.IsEmpty)
            {
                return relation;
            }

            return RelationRules.Clamp(relation + IdentityDelta(target));
        }

        private double IdentityDelta(Country target)
        {
            double weight = _identityRules.Get(IdentityKeys.Bilateral);
            double friction = _identityRules.Get(IdentityKeys.Friction);
            if (weight <= 0.0 && friction <= 0.0)
            {
                return 0.0;
            }

            double gap = Affinity(target) - _identityRules.NeutralAffinity;
            return gap >= 0.0 ? gap * weight : gap * friction;
        }

        private double Affinity(Country target)
        {
            if (!_affinities.TryGetValue(target.CountryId, out double affinity))
            {
                affinity = _selfIdentity!.Relatedness(target.Identity, SelfId, target.CountryId);
                _affinities[target.CountryId] = affinity;
            }

            return affinity;
        }
    }
}
