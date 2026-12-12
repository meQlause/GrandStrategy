using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public sealed class Scored
    {
        private const int LeadingTerms = 2;

        public Scored(IReadOnlyList<ScoreTerm> terms)
        {
            Terms = terms;
            Total = terms.Sum(term => term.Value);
        }

        public IReadOnlyList<ScoreTerm> Terms { get; }

        public double Total { get; }

        public IReadOnlyList<ScoreTerm> Gains()
        {
            return Terms
                .Where(term => term.Name != ActorKeys.Capital)
                .GroupBy(term => term.Name)
                .Select(group => new ScoreTerm(group.Key, group.First().Delta, group.Sum(term => term.Value)))
                .Where(term => term.Value > 0.0)
                .OrderByDescending(term => term.Value)
                .Take(LeadingTerms)
                .ToList();
        }

        public IReadOnlyList<ScoreTerm> Leading()
        {
            return Terms
                .Where(term => term.Name != ActorKeys.Capital)
                .GroupBy(term => term.Name)
                .Select(group => new ScoreTerm(group.Key, group.First().Delta, group.Sum(term => term.Value)))
                .OrderByDescending(term => Math.Abs(term.Value))
                .Take(LeadingTerms)
                .ToList();
        }
    }
}
