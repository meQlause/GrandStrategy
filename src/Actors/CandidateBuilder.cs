using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Filter = GS.Actors.CandidateFilter;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Actors
{
    public static class CandidateBuilder
    {
        public static IReadOnlyList<Candidate> Build(PolicyRules rules, Steps current, bool isInCrisis, Stance stance)
        {
            return Build(rules, current, stance, new CandidateFilter(isInCrisis, null));
        }

        public static IReadOnlyList<Candidate> Build(PolicyRules rules, Steps current, Stance stance, Filter filter)
        {
            PolicyRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            Stance checkedStance = stance ?? throw new ArgumentNullException(nameof(stance));
            Steps levers = current ?? throw new ArgumentNullException(nameof(current));
            Filter checkedFilter = filter ?? throw new ArgumentNullException(nameof(filter));
            double costScale = checkedRules.CostScale.PowerAt(checkedStance.Direction);
            double delay = checkedRules.DelayMonths.PowerAt(checkedStance.Direction) * checkedStance.DelayScale;
            var all = new List<Candidate> { Candidate.Keep };
            var matching = checkedRules.Levers.Where(item => KeepLever(item.Target, checkedFilter.Partners));
            foreach (PolicyLever lever in matching)
            {
                bool isClosed = lever.Terms.IsEmergency && !checkedFilter.HasEmergency;
                var moves = Moves(lever, levers, costScale, (int)Math.Round(delay));
                all.AddRange(isClosed ? moves.Where(item => item.Label.Direction < 0.0) : moves);
            }

            if (checkedFilter.IsInCrisis)
            {
                all.AddRange(checkedRules.Options.Select(option => Option(option, checkedRules, levers, costScale)));
            }

            return all;
        }

        private static bool KeepLever(string target, ISet<string>? partners)
        {
            if (target == FiscalPolicy.CorporateTax)
            {
                return false;
            }

            return partners == null
                || !target.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal)
                || partners.Contains(target.Substring(TradeKeys.Sanction.Length));
        }

        private static IEnumerable<Candidate> Moves(PolicyLever lever, Steps current, double costScale, int delay)
        {
            if (!current.TryGetValue(lever.Target, out int now))
            {
                yield break;
            }

            int months = lever.Terms.IsDelayed ? delay : 0;
            double cost = lever.Terms.Cost * costScale;
            IReadOnlyList<string> names = lever.Range.Names;
            foreach (KeyValuePair<double, int> move in lever.Range.Moves(now))
            {
                var changes = new Dictionary<string, int> { { lever.Target, move.Value } };
                var step = new LeverMove(lever.LeverId, lever.Terms.Role, names[now], names[move.Value]);
                var label = new CandidateLabel(CandidateKind.Step, lever.LeverId, move.Key, new[] { step });
                yield return new Candidate(label, new PolicyEdit(changes, null), cost, months);
            }
        }

        private static Candidate Option(CrisisOption option, PolicyRules rules, Steps current, double costScale)
        {
            var changes = new Dictionary<string, int>();
            if (option.BudgetFactor < 1.0)
            {
                foreach (PolicyLever lever in rules.Levers.Where(item => IsBudget(item, current)))
                {
                    double value = lever.Range.Levels[current[lever.Target]] * option.BudgetFactor;
                    changes[lever.Target] = lever.Range.Floor(value);
                }
            }

            var edit = new PolicyEdit(changes, option.Relief);
            var label = new CandidateLabel(CandidateKind.Crisis, option.OptionId, 0.0, new List<LeverMove>());
            return new Candidate(label, edit, option.Cost * costScale, 0);
        }

        private static bool IsBudget(PolicyLever lever, Steps current)
        {
            return lever.Target.StartsWith(FiscalPolicy.BudgetPrefix, StringComparison.Ordinal)
                && current.ContainsKey(lever.Target);
        }
    }
}
