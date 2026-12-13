using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Society
{
    internal sealed class SocietyState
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
            ShownSatisfaction = new Dictionary<string, double>(Satisfaction);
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

        public Dictionary<string, double> ShownSatisfaction { get; set; }

        public List<Contribution> ShownParts { get; set; } = new List<Contribution>();

        public int ExtremeYears { get; set; }

        public bool IsExtreme { get; set; }

        public double Emigrants { get; set; }

        public Dictionary<string, double> Flights { get; set; } = new Dictionary<string, double>();

        public double Unemployment { get; set; }

        public Dictionary<string, Aspiration> Expectations { get; set; }

        public Dictionary<string, double> Satisfaction { get; set; }

        public Dictionary<string, double> Levels { get; set; }

        public List<Contribution> Trace { get; set; } = new List<Contribution>();

        public List<Contribution> Parts { get; set; } = new List<Contribution>();

        public Appraisal Last { get; set; }

        public Dictionary<string, double> Power { get; set; } = new Dictionary<string, double>();

        public SocietyState Clone()
        {
            var copy = (SocietyState)MemberwiseClone();
            copy.Satisfaction = new Dictionary<string, double>(Satisfaction);
            copy.ShownSatisfaction = new Dictionary<string, double>(ShownSatisfaction);
            copy.ShownParts = new List<Contribution>(ShownParts);
            return copy;
        }
    }
}
