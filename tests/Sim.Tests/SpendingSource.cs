using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;

namespace GS.Tests.Sim
{
    internal sealed class SpendingSource : IDecisionSource
    {
        public Verdict Decide(DecisionContext context)
        {
            Candidate raise = context.Candidates.FirstOrDefault(IsBudgetRaise) ?? Candidate.Keep;
            return new Verdict(raise, new List<ScoreTerm>());
        }

        private static bool IsBudgetRaise(Candidate candidate)
        {
            return candidate.Label.Direction > 0.0
                && candidate.Label.Subject.StartsWith("anggaran", StringComparison.Ordinal);
        }
    }
}
