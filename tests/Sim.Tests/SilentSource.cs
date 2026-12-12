using System.Collections.Generic;
using GS.Actors;

namespace GS.Tests.Sim
{
    internal sealed class SilentSource : IDecisionSource
    {
        public Verdict Decide(DecisionContext context)
        {
            return new Verdict(Candidate.Keep, new List<ScoreTerm>());
        }
    }
}
