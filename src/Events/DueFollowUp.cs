namespace GS.Events
{
    internal sealed class DueFollowUp
    {
        public DueFollowUp(long tick, string eventId, string scopeId)
        {
            Tick = tick;
            EventId = eventId;
            ScopeId = scopeId;
        }

        public long Tick { get; }

        public string EventId { get; }

        public string ScopeId { get; }
    }
}
