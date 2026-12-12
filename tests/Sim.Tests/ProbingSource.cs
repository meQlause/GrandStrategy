using System.Collections.Generic;
using GS.Actors;

namespace GS.Tests.Sim
{
    internal sealed class ProbingSource : IDecisionSource
    {
        public Verdict Decide(DecisionContext context)
        {
            context.Forecaster.Forecast(context.Candidates);
            return new Verdict(Candidate.Keep, new List<ScoreTerm>());
        }
    }
}
