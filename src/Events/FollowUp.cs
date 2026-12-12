namespace GS.Events
{
    public sealed class FollowUp
    {
        public FollowUp(string eventId, long delay)
        {
            EventId = eventId;
            Delay = delay;
        }

        public string EventId { get; }

        public long Delay { get; }
    }
}
