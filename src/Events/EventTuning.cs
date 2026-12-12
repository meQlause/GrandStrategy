using Durations = System.Collections.Generic.IReadOnlyDictionary<string, GS.Events.DurationClass>;
using Levels = System.Collections.Generic.IReadOnlyDictionary<string, GS.Events.StockLevel>;

namespace GS.Events
{
    public sealed class EventTuning
    {
        public EventTuning(Durations durations, int maxPending, Levels? levels = null, int horizonYears = 1)
        {
            Durations = durations;
            MaxPending = maxPending;
            Levels = levels ?? new System.Collections.Generic.Dictionary<string, StockLevel>();
            HorizonYears = horizonYears;
        }

        public Durations Durations { get; }

        public int MaxPending { get; }

        public Levels Levels { get; }

        public int HorizonYears { get; }
    }
}
