using GS.Core;

namespace GS.Sim
{
    public sealed class DiplomacyRecord
    {
        public DiplomacyRecord(int year, string actorId, string targetId, string kind)
        {
            Year = year;
            ActorId = actorId;
            TargetId = targetId;
            Kind = kind;
        }

        public int Year { get; }

        public string ActorId { get; }

        public string TargetId { get; }

        public string Kind { get; }

        public string Detail { get; internal set; } = string.Empty;

        internal static DiplomacyRecord ForDissolution(int year, OrganizationDissolvedEventArgs args)
        {
            Organization organization = args.Organization;
            string actorId = args.TriggerId ?? string.Empty;
            var record = new DiplomacyRecord(year, actorId, organization.OrganizationId, "organisasi_bubar");
            record.Detail = organization.Name;
            return record;
        }
    }
}
