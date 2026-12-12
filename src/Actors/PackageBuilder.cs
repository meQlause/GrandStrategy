using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public static class PackageBuilder
    {
        private const string Revenue = "revenue";
        private const string Spending = "spending";

        public static IReadOnlyList<Candidate> Pairs(IReadOnlyList<Ranked> singles, PackageRules rules)
        {
            IReadOnlyList<Ranked> pool = singles ?? throw new ArgumentNullException(nameof(singles));
            PackageRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            var pairs = new List<Candidate>();
            foreach (int direction in new[] { 1, -1 })
            {
                var raise = Top(pool, Revenue, direction, checkedRules.Width);
                var spend = Top(pool, Spending, direction, checkedRules.Width);
                pairs.AddRange(raise.SelectMany(first => spend.Select(second => Combine(first, second, checkedRules))));
            }

            return pairs;
        }

        public static IReadOnlyList<Candidate> Extensions(Candidate best, IReadOnlyList<Ranked> all, PackageRules rules)
        {
            Candidate chosen = best ?? throw new ArgumentNullException(nameof(best));
            PackageRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (chosen.Label.Moves.Count == 0)
            {
                return new List<Candidate>();
            }

            var used = new HashSet<string>(chosen.Label.Moves.Select(move => move.LeverId));
            var open = (all ?? throw new ArgumentNullException(nameof(all)))
                .Where(item => !used.Contains(item.Move.LeverId))
                .OrderByDescending(item => item.Score)
                .Take(checkedRules.Width);
            return open.Select(item => Combine(chosen, item.Candidate, checkedRules)).ToList();
        }

        private static IEnumerable<Candidate> Top(IEnumerable<Ranked> pool, string role, int direction, int width)
        {
            var open = pool.Where(item => item.Move.Role == role && Sign(item) == direction);
            return open.OrderByDescending(item => item.Score).Take(width).Select(item => item.Candidate);
        }

        private static int Sign(Ranked item)
        {
            return Math.Sign(item.Candidate.Label.Direction);
        }

        private static Candidate Combine(Candidate first, Candidate second, PackageRules rules)
        {
            var changes = new Dictionary<string, int>();
            foreach (KeyValuePair<string, int> item in first.Edit.Changes.Concat(second.Edit.Changes))
            {
                changes[item.Key] = item.Value;
            }

            var moves = first.Label.Moves.Concat(second.Label.Moves).ToList();
            string subject = string.Join(" + ", moves.Select(move => move.LeverId));
            var label = new CandidateLabel(CandidateKind.Package, subject, first.Label.Direction, moves);
            double cost = (first.Cost + second.Cost) * rules.Discount;
            int delay = Math.Max(first.DelayMonths, second.DelayMonths);
            return new Candidate(label, new PolicyEdit(changes, null), cost, delay);
        }
    }
}
