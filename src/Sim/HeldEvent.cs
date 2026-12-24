using GS.Events;

namespace GS.Sim
{
    internal sealed class HeldEvent
    {
        public HeldEvent(EventInstance instance, EventRecord record, long deadline)
        {
            Instance = instance;
            Record = record;
            Deadline = deadline;
        }

        public EventInstance Instance { get; }

        public EventRecord Record { get; }

        public long Deadline { get; }
    }
}
