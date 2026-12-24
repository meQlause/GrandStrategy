using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed class HeldEvent : Forkable
    {
        public HeldEvent(EventInstance instance, EventRecord record, long deadline)
        {
            Instance = instance;
            Record = record;
            Deadline = deadline;
        }

        public EventInstance Instance { get; }

        public EventRecord Record { get; private set; }

        public long Deadline { get; }

        protected override void Rewire(ForkMap map)
        {
            Record = map.Fork(Record);
        }
    }
}
