using System;
using System.Collections.Generic;
using System.Linq;
using PairMap = System.Collections.Generic.Dictionary<(string Holder, string Target), double>;
using PairSet = System.Collections.Generic.HashSet<(string Holder, string Target)>;

namespace GS.Core
{
    internal static class RelationPairOps
    {
        public static void InitAll(IReadOnlyList<string> ids, RelationRules rules, PairMap values, PairMap baselines)
        {
            for (int first = 0; first < ids.Count; first++)
            {
                string holder = ids[first];
                for (int second = 0; second < ids.Count; second++)
                {
                    if (first != second)
                    {
                        string target = ids[second];
                        RelationStart start = rules.Start(holder, target);
                        values[(holder, target)] = start.Initial;
                        baselines[(holder, target)] = start.Baseline;
                    }
                }
            }
        }

        public static void SeedDirty(PairMap values, PairMap baselines, PairSet dirty)
        {
            var pairs = values.Where(item => Math.Abs(item.Value - baselines[item.Key]) > 1e-12).Select(i => i.Key);
            dirty.UnionWith(pairs);
        }

        public static void CopyAll(IReadOnlyList<string> ids, RelationBook source, PairMap values)
        {
            for (int first = 0; first < ids.Count; first++)
            {
                string holder = ids[first];
                for (int second = 0; second < ids.Count; second++)
                {
                    if (first != second)
                    {
                        values[(holder, ids[second])] = source.Get(holder, ids[second]);
                    }
                }
            }
        }

        public static double AverageOthers(RelationBook book, string id, bool hostility)
        {
            IReadOnlyList<string> ids = book.Ids;
            double total = 0.0;
            int count = 0;
            for (int index = 0; index < ids.Count; index++)
            {
                string other = ids[index];
                if (other != id)
                {
                    total += hostility ? Math.Max(0.0, -book.Mean(id, other)) : Reciprocity(book, id, other);
                    count++;
                }
            }

            return count == 0 ? 0.0 : total / count;
        }

        private static double Reciprocity(RelationBook book, string first, string second)
        {
            double outward = book.Get(first, second);
            double inward = book.Get(second, first);
            double mutual = Math.Min(outward, inward);
            double sharedGrudge = Math.Max(0.0, -outward) * Math.Max(0.0, -inward);
            return mutual - (book.Rules.Tuning.Grudge * sharedGrudge);
        }
    }
}
