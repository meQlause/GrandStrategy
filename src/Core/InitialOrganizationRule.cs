using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class InitialOrganizationRule
    {
        public InitialOrganizationRule(string organizationId, string name, string typeId, int foundedYear)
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

        public IReadOnlyList<string> Members { get; private set; } = Array.Empty<string>();

        public InitialOrganizationRule WithMembers(IReadOnlyList<string> members)
        {
            IReadOnlyList<string> list = members ?? throw new ArgumentNullException(nameof(members));
            return new InitialOrganizationRule(OrganizationId, Name, TypeId, FoundedYear) { Members = list };
        }
    }
}
