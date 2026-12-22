using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Rankings = System.Collections.Generic.IReadOnlyDictionary<string, GS.Sim.PowerRanking>;

namespace GS.Sim
{
    internal static class RankingCause
    {
        public const string Topic = "peringkat";
        private const string Detail = "kategori terbobot";

        public static CauseReport Build(RankingRules? rules, Rankings latest, string id)
        {
            if (rules == null || !latest.TryGetValue(id, out PowerRanking? ranking) || ranking == null)
            {
                return new CauseReport(id, Topic, 0.0, Array.Empty<CauseFactor>());
            }

            double total = rules.Weights.Values.Sum();
            List<CauseFactor> factors = rules
                .Weights.Where(item => ranking.Categories.ContainsKey(item.Key) && total > 0.0)
                .Select(item => Factor(item.Key, ranking.Categories[item.Key], item.Value / total))
                .OrderByDescending(item => item.Impact)
                .ToList();
            return new CauseReport(id, Topic, ranking.Score, factors);
        }

        private static CauseFactor Factor(string category, double level, double share) =>
            new CauseFactor(category, level, level * share, Detail);
    }
}
