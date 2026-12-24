using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    public static class TechTreeBuilder
    {
        private const int Reach = 2;

        public static TechTree Build(TechContent content, long seed)
        {
            TechContent source = content ?? throw new ArgumentNullException(nameof(content));
            List<TechDefinition> drawn = new TechFutureDraw(source, seed).Draw();
            var years = new TechYears(drawn.ToDictionary(item => item.TechId));
            List<TechDefinition> ordered = drawn
                .Select(item => item.Moved(years.YearOf(item.TechId)))
                .OrderBy(item => item.Year)
                .ThenBy(item => item.TechId, StringComparer.Ordinal)
                .ToList();
            var nodes = ordered.Select((item, index) => NodeOf(source, item, index)).ToList();
            var tree = new TechTree(source.Branches, nodes);
            nodes.ForEach(node => node.Needs = NeedsOf(tree, node));
            for (int branch = 0; branch < source.Branches.Count; branch++)
            {
                Price(tree, tree.InBranch(branch), source.Rules.Pace);
            }

            return tree;
        }

        private static TechNode NodeOf(TechContent content, TechDefinition item, int index)
        {
            int branch = 0;
            while (content.Branches[branch].BranchId != item.Place.BranchId)
            {
                branch++;
            }

            return new TechNode(index, item, branch, content.Branches[branch].LaneIndex(item.Place.LaneId));
        }

        private static List<IReadOnlyList<int>> NeedsOf(TechTree tree, TechNode node) =>
            node.Definition.Needs.Select(group => (IReadOnlyList<int>)group.Select(tree.IndexOf).ToList()).ToList();

        private static void Price(TechTree tree, IReadOnlyList<int> members, TechPace pace)
        {
            for (int index = 0; index < members.Count; index++)
            {
                int low = Math.Max(0, index - Reach);
                int high = Math.Min(members.Count - 1, index + Reach);
                double span = tree.Nodes[members[high]].Year - tree.Nodes[members[low]].Year;
                double gap = high > low ? span / (high - low) : pace.MaxCost;
                tree.Nodes[members[index]].Cost = Math.Clamp(gap, pace.MinCost, pace.MaxCost);
            }
        }
    }
}
