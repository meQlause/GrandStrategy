using System.Collections.Generic;
using GS.Actors;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;
using Terms = System.Collections.Generic.IReadOnlyList<GS.Actors.ScoreTerm>;

namespace GS.Sim
{
    public sealed class AdvisorSuggestion
    {
        public AdvisorSuggestion(AdvisorDomain domain, string actionLabel, double cost, int horizonYears)
        {
            Domain = domain;
            ActionLabel = actionLabel;
            Cost = cost;
            HorizonYears = horizonYears;
        }

        public AdvisorDomain Domain { get; }

        public string ActionLabel { get; }

        public double Cost { get; }

        public int HorizonYears { get; }

        public double ScoreGain { get; private set; }

        public Terms Motives { get; private set; } = new List<ScoreTerm>();

        public Steps PolicyChanges { get; private set; } = new Dictionary<string, int>();

        internal AdvisorSuggestion WithDetails(double scoreGain, Terms motives, Steps changes)
        {
            return new AdvisorSuggestion(Domain, ActionLabel, Cost, HorizonYears)
            {
                ScoreGain = scoreGain,
                Motives = motives,
                PolicyChanges = changes,
            };
        }
    }
}
