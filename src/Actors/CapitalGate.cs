using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Actors
{
    public static class CapitalGate
    {
        public static IReadOnlyList<Candidate> Within(IEnumerable<Candidate> all, double capital)
        {
            IEnumerable<Candidate> candidates = all ?? throw new ArgumentNullException(nameof(all));
            return candidates
                .Where(item => item.Cost <= capital || item.Label.Kind == CandidateKind.Crisis)
                .Select(item => Capped(item, capital))
                .ToList();
        }

        private static Candidate Capped(Candidate candidate, double capital)
        {
            bool isCrisis = candidate.Label.Kind == CandidateKind.Crisis;
            double cost = isCrisis ? Math.Min(candidate.Cost, capital) : candidate.Cost;
            return new Candidate(candidate.Label, candidate.Edit, cost, candidate.DelayMonths);
        }
    }
}
