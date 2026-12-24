using System;
using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class TroubleReading
    {
        internal TroubleReading(string instanceId, EventRecord record)
        {
            InstanceId = instanceId;
            EventId = record.EventId;
            CountryId = record.CountryId;
            ScopeId = record.ScopeId;
            Label = record.Label;
        }

        public string InstanceId { get; }

        public string EventId { get; }

        public string CountryId { get; }

        public string ScopeId { get; }

        public string Label { get; }

        public string ChoiceId { get; private set; } = string.Empty;

        public IReadOnlyList<string> CountryIds { get; internal set; } = new List<string>();

        public bool IsWaiting => EndWeek == long.MaxValue;

        public double Severity { get; internal set; }

        public long StartWeek { get; internal set; }

        public long SettledWeek { get; private set; } = long.MaxValue;

        public long EndWeek { get; private set; } = long.MaxValue;

        public double LeftAt(double week)
        {
            if (IsWaiting || week <= SettledWeek)
            {
                return 1.0;
            }

            double span = Math.Max(1.0, EndWeek - SettledWeek);
            return Math.Max(0.0, 1.0 - ((week - SettledWeek) / span));
        }

        internal TroubleReading Settled(string choiceId, long week, long endWeek)
        {
            var copy = (TroubleReading)MemberwiseClone();
            copy.ChoiceId = choiceId;
            copy.SettledWeek = week;
            copy.EndWeek = endWeek;
            return copy;
        }
    }
}
