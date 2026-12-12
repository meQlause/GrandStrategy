using System;

namespace GS.Core
{
    public sealed class OrganizationDissolvedEventArgs : EventArgs
    {
        public OrganizationDissolvedEventArgs(Organization organization, string? triggerId)
        {
            Organization = organization;
            TriggerId = triggerId;
        }

        public Organization Organization { get; }

        public string? TriggerId { get; }
    }
}
