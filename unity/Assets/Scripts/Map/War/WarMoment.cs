namespace GS.Unity.Map
{
    public enum WarMomentKind
    {
        Declared,
        Captured,
        Conquered,
        Ended,
    }

    public sealed class WarMoment
    {
        internal WarMoment(WarMomentKind kind, string frontKey, string actorId, string otherId)
        {
            Kind = kind;
            FrontKey = frontKey;
            ActorId = actorId;
            OtherId = otherId;
        }

        public WarMomentKind Kind { get; }
        public string FrontKey { get; }
        public string ActorId { get; }
        public string OtherId { get; }
        public string ProvinceId { get; internal set; } = string.Empty;

        public bool Involves(string countryId) => ActorId == countryId || OtherId == countryId;
    }
}
