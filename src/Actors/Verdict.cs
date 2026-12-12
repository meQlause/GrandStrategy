using System.Collections.Generic;

namespace GS.Actors
{
    public sealed class Verdict
    {
        public Verdict(Candidate chosen, IReadOnlyList<ScoreTerm> reasons, IReadOnlyList<ScoreTerm>? motives = null)
        {
            Chosen = chosen;
            Reasons = reasons;
            Motives = motives ?? new List<ScoreTerm>();
        }

        public Candidate Chosen { get; }

        public IReadOnlyList<ScoreTerm> Reasons { get; }

        public IReadOnlyList<ScoreTerm> Motives { get; }
    }
}
