using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal static class CandidateScreen
    {
        public static IReadOnlyList<Candidate> Apply(IReadOnlyList<Candidate> all, ForecastPlan plan, int limit)
        {
            var open = all.Where(candidate => IsActive(candidate, plan.Partners)).ToList();
            if (open.Count - 1 <= limit)
            {
                return open;
            }

            var picked = new List<Candidate> { open[0] };
            int start = ((plan.Key.Year + plan.Key.Index) * limit) % (open.Count - 1);
            for (int step = 0; step < limit; step++)
            {
                picked.Add(open[1 + ((start + step) % (open.Count - 1))]);
            }

            return picked;
        }

        private static bool IsActive(Candidate candidate, ISet<string> partners)
        {
            return candidate.Edit.Changes.Keys.All(key => !IsSanction(key) || partners.Contains(Target(key)));
        }

        private static bool IsSanction(string key)
        {
            return key.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal);
        }

        private static string Target(string key)
        {
            return key.Substring(TradeKeys.Sanction.Length);
        }
    }
}
