using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class Organization : Forkable
    {
        private List<string> _members = new List<string>();

        public Organization(string organizationId, string name, string typeId, int foundedYear)
        {
            OrganizationId = organizationId ?? throw new ArgumentNullException(nameof(organizationId));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            TypeId = typeId ?? throw new ArgumentNullException(nameof(typeId));
            FoundedYear = foundedYear;
        }

        public string OrganizationId { get; }

        public string Name { get; }

        public string TypeId { get; }

        public int FoundedYear { get; }

        public IReadOnlyList<string> Members => _members;

        public bool Contains(string countryId) => _members.Contains(countryId);

        public bool AddMember(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId) || _members.Contains(countryId))
            {
                return false;
            }

            _members.Add(countryId);
            _members.Sort(StringComparer.Ordinal);
            return true;
        }

        public bool RemoveMember(string countryId) => _members.Remove(countryId);

        public Organization Clone()
        {
            var copy = new Organization(OrganizationId, Name, TypeId, FoundedYear);
            copy._members.AddRange(_members);
            return copy;
        }

        protected internal override void Rewire(ForkMap map)
        {
            _members = map.Copy(_members, list => list.ToList());
        }
    }
}
