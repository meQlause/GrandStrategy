using System;

namespace GS.Events
{
    public sealed class EventCondition
    {
        public EventCondition(string metric, bool isAbove, double threshold)
        {
            Metric = metric;
            IsAbove = isAbove;
            Threshold = threshold;
        }

        public string Metric { get; }

        public bool IsAbove { get; }

        public double Threshold { get; }

        public bool Holds(IEventState state, string scopeId)
        {
            double value = (state ?? throw new ArgumentNullException(nameof(state))).Read(scopeId, Metric);
            return IsAbove ? value >= Threshold : value <= Threshold;
        }
    }
}
