using System.Collections.Generic;
using System.Linq;

namespace GS.Society
{
    public sealed class SocietyReading
    {
        internal SocietyReading(SocietyState state)
        {
            Stability = state.Stability;
            Band = state.Band;
            Direction = state.Direction;
            Corruption = state.Corruption;
            ExtremeYears = state.ExtremeYears;
            IsExtreme = state.IsExtreme;
            Emigrants = state.Emigrants;
            Flights = new Dictionary<string, double>(state.Flights);
            Unemployment = state.Unemployment;
            Levels = new Dictionary<string, double>(state.Levels);
            Satisfaction = new Dictionary<string, double>(state.Satisfaction);
            Trace = state.Trace.ToList();
            Power = new Dictionary<string, double>(state.Power);
        }

        public double Stability { get; }

        public string Band { get; }

        public double Direction { get; }

        public double Corruption { get; }

        public int ExtremeYears { get; }

        public bool IsExtreme { get; }

        public double Emigrants { get; }

        public IReadOnlyDictionary<string, double> Flights { get; }

        public double Unemployment { get; }

        public IReadOnlyDictionary<string, double> Levels { get; }

        public IReadOnlyDictionary<string, double> Satisfaction { get; }

        public IReadOnlyList<Contribution> Trace { get; }

        public IReadOnlyDictionary<string, double> Power { get; }
    }
}
