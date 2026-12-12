namespace GS.Events
{
    public sealed class EventHeader
    {
        public EventHeader(string id, string family, EventScope scope)
        {
            EventId = id;
            Family = family;
            Scope = scope;
        }

        public string EventId { get; }

        public string Family { get; }

        public EventScope Scope { get; }
    }
}
