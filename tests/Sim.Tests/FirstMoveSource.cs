using System.Collections.Generic;
using GS.Actors;

namespace GS.Tests.Sim
{
    internal sealed class FirstMoveSource : IDecisionSource
    {
        public Verdict Decide(DecisionContext context)
        {
            return new Verdict(context.Candidates[1], new List<ScoreTerm>());
        }
    }
}
