using System;
using Flights = System.Collections.Generic.IReadOnlyList<GS.Core.FlightRule>;
using Productivity = System.Collections.Generic.IReadOnlyList<GS.Core.ProductivityRule>;

namespace GS.Core
{
    public sealed class ConsequenceRules
    {
        public ConsequenceRules(Productivity productivity, EmigrationRule rule, Flights flights, ExtremeRule extreme)
        {
            Productivity = productivity;
            Emigration = rule;
            Flights = flights;
            ExtremeThreshold = (extreme ?? throw new ArgumentNullException(nameof(extreme))).Threshold;
            ExtremeYears = extreme.Years;
        }

        public Productivity Productivity { get; }

        public EmigrationRule Emigration { get; }

        public Flights Flights { get; }

        public double ExtremeThreshold { get; }

        public int ExtremeYears { get; }
    }
}
