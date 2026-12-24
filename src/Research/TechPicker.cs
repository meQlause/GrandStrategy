using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    internal sealed class TechPicker
    {
        private const int Window = 8;

        private readonly TechTree _tree;
        private readonly TechPace _pace;

        public TechPicker(TechTree tree, TechPace pace)
        {
            _tree = tree;
            _pace = pace;
        }

        public int Wanted(ResearchState holder, int branch, TechWorld world)
        {
            TechState state = holder.Tech!;
            int best = -1;
            var unknown = _tree.InBranch(branch).Where(item => !state.Knows(item) && !IsClosed(item, world));
            foreach (int index in unknown.Take(Window))
            {
                best = best < 0 || Score(holder, index) < Score(holder, best) ? index : best;
            }

            return best;
        }

        public int Next(ResearchState holder, int branch, TechWorld world, TechWishes wishes)
        {
            TechState state = holder.Tech!;
            int best = -1;
            int seen = 0;
            double lowest = double.PositiveInfinity;
            foreach (int index in _tree.InBranch(branch))
            {
                if (seen >= Window && wishes.IsEmpty)
                {
                    break;
                }

                if (!IsOpen(state, index, world))
                {
                    continue;
                }

                seen++;
                double score = Score(holder, index) - wishes.Pull(index);
                if (score < lowest)
                {
                    lowest = score;
                    best = index;
                }
            }

            return best;
        }

        public bool IsOpen(TechState state, int index, TechWorld world)
        {
            if (state.Knows(index) || IsClosed(index, world))
            {
                return false;
            }

            IReadOnlyList<IReadOnlyList<int>> needs = _tree.Nodes[index].Needs;
            for (int group = 0; group < needs.Count; group++)
            {
                if (!HasAny(state, needs[group], world))
                {
                    return false;
                }
            }

            return true;
        }

        public HashSet<int> Chain(TechState state, int goal)
        {
            var chain = new HashSet<int>();
            var open = new Stack<int>();
            open.Push(goal);
            while (open.Count > 0)
            {
                int index = open.Pop();
                if (state.Knows(index) || !chain.Add(index))
                {
                    continue;
                }

                foreach (IReadOnlyList<int> group in _tree.Nodes[index].Needs.Where(item => !item.Any(state.Knows)))
                {
                    open.Push(group.Min());
                }
            }

            return chain;
        }

        private bool HasAny(TechState state, IReadOnlyList<int> group, TechWorld world)
        {
            for (int item = 0; item < group.Count; item++)
            {
                if (state.Knows(group[item]) || IsClosed(group[item], world))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsClosed(int index, TechWorld world) =>
            _tree.Nodes[index].Definition.IsDeadEnd && world.Holders(index) > 0;

        private double Score(ResearchState holder, int index)
        {
            TechNode node = _tree.Nodes[index];
            double wander = holder.StreamFor(node.TechId, TechKeys.WanderDraw).NextRange(-_pace.Wander, _pace.Wander);
            return node.Year + wander;
        }
    }
}
