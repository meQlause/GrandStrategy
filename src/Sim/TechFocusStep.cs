using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Research;
using Appetite = System.ValueTuple<
    GS.Research.TechFocusRules,
    System.Collections.Generic.IReadOnlyDictionary<string, double>
>;
using NeedTable = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal static class TechFocusStep
    {
        public static void Review(IReadOnlyList<Country> live, ModelSet models, int year)
        {
            TechDesk? desk = models.Research?.Tech;
            if (desk == null)
            {
                return;
            }

            int cycle = Math.Max(1, desk.Engine.Focus.ReviewYears);
            Dictionary<string, NeedTable> needs = live.ToDictionary(
                item => item.CountryId,
                item => TechNeeds.Read(item, models)
            );
            NeedTable usual = Usual(needs.Values);
            foreach (string id in live.Select(item => item.CountryId).Where(id => id != desk.PlayerId))
            {
                long stagger = Math.Abs(StableKey.Hash(id) % cycle);
                if ((year + stagger) % cycle == 0)
                {
                    Choose(models.Research!.State(id), desk, Gaps(needs[id], usual));
                }
            }
        }

        private static Dictionary<string, double> Usual(IReadOnlyCollection<NeedTable> all) =>
            all.SelectMany(item => item)
                .GroupBy(item => item.Key, item => item.Value)
                .ToDictionary(group => group.Key, group => group.Average());

        private static Dictionary<string, double> Gaps(NeedTable own, NeedTable usual) =>
            own.ToDictionary(item => item.Key, item => item.Value - usual[item.Key]);

        private static void Choose(ResearchState holder, TechDesk desk, NeedTable needs)
        {
            TechFocusRules rules = desk.Engine.Focus;
            IReadOnlyList<TechBranch> branches = desk.Engine.Tree.Branches;
            var ranked = Enumerable
                .Range(0, branches.Count)
                .Where(index => branches[index].OpensAt <= desk.Year)
                .OrderByDescending(index => Score(holder, (rules, needs), branches[index].BranchId, index))
                .ToList();
            for (int rank = 0; rank < ranked.Count; rank++)
            {
                TechFocus last = rank >= ranked.Count - rules.Picks ? TechFocus.Low : TechFocus.Normal;
                holder.Tech!.SetFocus(ranked[rank], rank < rules.Picks ? TechFocus.Main : last);
            }
        }

        private static double Score(ResearchState holder, Appetite appetite, string branchId, int index)
        {
            (TechFocusRules rules, NeedTable needs) = appetite;
            double taste = holder.StreamFor(branchId, 0).NextDouble() * rules.Taste;
            double habit = holder.Tech!.FocusOf(index) == TechFocus.Main ? rules.Habit : 0.0;
            double need = rules.Needs.TryGetValue(branchId, out NeedTable? weights)
                ? weights.Sum(item => item.Value * needs.GetValueOrDefault(item.Key))
                : 0.0;
            return taste + habit + need;
        }
    }
}
