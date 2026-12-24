using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Actors
{
    public sealed class WarContext
    {
        public WarContext(WarRules rules, TerritoryMap map, WarBook book, string selfId)
        {
            Rules = rules;
            Map = map;
            Book = book;
            SelfId = selfId;
        }

        public WarRules Rules { get; }

        public TerritoryMap Map { get; }

        public WarBook Book { get; }

        public string SelfId { get; }

        public bool HasNuclearTech { get; private set; }

        public double NuclearWarheads { get; private set; }

        public IReadOnlyCollection<string> AidTargets { get; private set; } = Array.Empty<string>();

        public IReadOnlyCollection<string> ProxyTargets { get; private set; } = Array.Empty<string>();

        public IdentityProfile SelfIdentity { get; private set; } = IdentityProfile.Empty;

        public int Year { get; private set; }

        public Func<string, double> Deterrence { get; private set; } = _ => 1.0;

        public WarContext WithNuclear(bool hasTech, double warheads)
        {
            WarContext copy = Copy();
            copy.HasNuclearTech = hasTech;
            copy.NuclearWarheads = warheads;
            return copy;
        }

        public WarContext WithAid(IReadOnlyCollection<string> targets)
        {
            WarContext copy = Copy();
            copy.AidTargets = targets ?? Array.Empty<string>();
            return copy;
        }

        public WarContext WithProxy(IReadOnlyCollection<string> targets)
        {
            WarContext copy = Copy();
            copy.ProxyTargets = targets ?? Array.Empty<string>();
            return copy;
        }

        public WarContext WithIdentity(IdentityProfile? selfIdentity)
        {
            WarContext copy = Copy();
            copy.SelfIdentity = selfIdentity ?? IdentityProfile.Empty;
            return copy;
        }

        public WarContext WithYear(int year)
        {
            WarContext copy = Copy();
            copy.Year = year;
            return copy;
        }

        public WarContext WithDeterrence(Func<string, double> deterrence)
        {
            WarContext copy = Copy();
            copy.Deterrence = deterrence ?? throw new ArgumentNullException(nameof(deterrence));
            return copy;
        }

        private WarContext Copy()
        {
            return new WarContext(Rules, Map, Book, SelfId)
            {
                HasNuclearTech = HasNuclearTech,
                NuclearWarheads = NuclearWarheads,
                AidTargets = AidTargets,
                ProxyTargets = ProxyTargets,
                SelfIdentity = SelfIdentity,
                Year = Year,
                Deterrence = Deterrence,
            };
        }
    }
}
