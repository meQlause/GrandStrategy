using System;

namespace GS.Events
{
    public sealed class EventCondition
    {
        public EventCondition(string metric, bool isAbove, double threshold, double? worst = null)
        {
            Metric = metric;
            IsAbove = isAbove;
            Threshold = threshold;
            Worst = worst ?? threshold;
        }

        public string Metric { get; }

        public bool IsAbove { get; }

        public double Threshold { get; }

        public double Worst { get; }

        public bool Holds(IEventState state, string scopeId) => IsMet(Value(state, scopeId));

        public double Severity(IEventState state, string scopeId)
        {
            double value = Value(state, scopeId);
            if (!IsMet(value))
            {
                return 0.0;
            }

            double span = Math.Abs(Worst - Threshold);
            return span > 0.0 ? Math.Min(1.0, Math.Abs(value - Threshold) / span) : 1.0;
        }

        private bool IsMet(double value) => IsAbove ? value >= Threshold : value <= Threshold;

        private double Value(IEventState state, string scopeId) =>
            (state ?? throw new ArgumentNullException(nameof(state))).Read(scopeId, Metric);
    }
}
