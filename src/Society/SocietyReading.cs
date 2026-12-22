using System.Collections.Generic;
using System.Linq;

namespace GS.Society
{
    public sealed class SocietyReading
    {
        internal SocietyReading(SocietyState state, bool isNow)
        {
            Stability = isNow ? state.ShownStability : state.Stability;
            Band = isNow ? state.ShownBand : state.Band;
            Direction = state.Direction;
            Corruption = state.Corruption;
            ExtremeYears = state.ExtremeYears;
            IsExtreme = state.IsExtreme;
            Emigrants = state.Emigrants;
            Flights = new Dictionary<string, double>(state.Flights);
            Unemployment = state.Unemployment;
            Levels = new Dictionary<string, double>(state.Levels);
            Satisfaction = new Dictionary<string, double>(isNow ? state.ShownSatisfaction : state.Satisfaction);
            Trace = state.Trace.ToList();
            Parts = (isNow ? state.ShownParts : state.Parts).ToList();
            Power = new Dictionary<string, double>(state.Power);
            Shares = new Dictionary<string, double>(state.Profile.Shares);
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

        public IReadOnlyList<Contribution> Parts { get; }

        public IReadOnlyDictionary<string, double> Power { get; }

        public IReadOnlyDictionary<string, double> Shares { get; }
    }
}
