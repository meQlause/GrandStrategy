using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Society
{
    internal sealed class SocietyState : Forkable
    {
        public SocietyState(SocialProfile profile, IReadOnlyList<GroupDefinition> groups, string band)
        {
            Profile = profile;
            Direction = profile.Direction;
            Stability = profile.Stability;
            Band = band;
            ShownStability = profile.Stability;
            ShownBand = band;
            Expectations = groups.ToDictionary(group => group.GroupId, group => group.InitialAspiration);
            Satisfaction = groups.ToDictionary(group => group.GroupId, group => profile.Stability);
            ShownSatisfaction = Satisfaction;
            Levels = groups.SelectMany(group => group.NeedWeights.Keys).Distinct().ToDictionary(id => id, id => 0.0);
            Last = new Appraisal(new Dictionary<string, double>(), Expectations);
        }

        public SocialProfile Profile { get; }

        public double Direction { get; set; }

        public double Corruption { get; set; }

        public double Stability { get; set; }

        public string Band { get; set; }

        public double ShownStability { get; set; }

        public string ShownBand { get; set; }

        public IReadOnlyDictionary<string, double> ShownSatisfaction { get; set; }

        public IReadOnlyList<Contribution> ShownParts { get; set; } = new List<Contribution>();

        public int ExtremeYears { get; set; }

        public bool IsExtreme { get; set; }

        public double Emigrants { get; set; }

        public IReadOnlyDictionary<string, double> Flights { get; set; } = new Dictionary<string, double>();

        public double Unemployment { get; set; }

        public IReadOnlyDictionary<string, Aspiration> Expectations { get; set; }

        public IReadOnlyDictionary<string, double> Satisfaction { get; set; }

        public IReadOnlyDictionary<string, double> Levels { get; set; }

        public IReadOnlyList<Contribution> Trace { get; set; } = new List<Contribution>();

        public IReadOnlyList<Contribution> Parts { get; set; } = new List<Contribution>();

        public Appraisal Last { get; set; }

        public IReadOnlyDictionary<string, double> Power { get; set; } = new Dictionary<string, double>();

        public SocietyState Clone() => (SocietyState)MemberwiseClone();
    }
}
