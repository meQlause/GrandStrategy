using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    internal sealed class TechPlanner
    {
        private readonly TechTree _tree;
        private readonly TechFocusRules _focus;
        private readonly TechPicker _picker;

        public TechPlanner(TechTree tree, TechRules rules, TechPicker picker)
        {
            _tree = tree;
            _focus = rules.Focus;
            _picker = picker;
        }

        public void Refresh(ResearchState holder, TechWorld world, double year)
        {
            TechState state = holder.Tech!;
            state.PlanYear = (int)year;
            for (int branch = 0; branch < _tree.Branches.Count; branch++)
            {
                state.SetShare(branch, _focus.Weights[(int)state.FocusOf(branch)]);
            }

            var pulled = new HashSet<int>();
            foreach (int branch in Active(year).Where(item => state.FocusOf(item) == TechFocus.Main))
            {
                pulled.UnionWith(Lend(holder, branch, world));
            }

            var wishes = new TechWishes(state.Goal >= 0 ? _picker.Chain(state, state.Goal) : null, pulled);
            for (int branch = 0; branch < _tree.Branches.Count; branch++)
            {
                bool isActive = _tree.Branches[branch].OpensAt <= year;
                state.SetTarget(branch, isActive ? _picker.Next(holder, branch, world, wishes) : -1);
            }
        }

        private IEnumerable<int> Active(double year) =>
            Enumerable.Range(0, _tree.Branches.Count).Where(branch => _tree.Branches[branch].OpensAt <= year);

        private IReadOnlyCollection<int> Lend(ResearchState holder, int branch, TechWorld world)
        {
            TechState state = holder.Tech!;
            int wanted = _picker.Wanted(holder, branch, world);
            if (wanted < 0 || _picker.IsOpen(state, wanted, world))
            {
                return new HashSet<int>();
            }

            HashSet<int> chain = _picker.Chain(state, wanted);
            List<int> helpers = chain
                .Where(index => _tree.Nodes[index].Branch != branch && _picker.IsOpen(state, index, world))
                .Select(index => _tree.Nodes[index].Branch)
                .Distinct()
                .ToList();
            double spare = state.Share(branch) - _focus.Weights[(int)TechFocus.Normal];
            foreach (int helper in helpers)
            {
                state.SetShare(helper, state.Share(helper) + (spare / helpers.Count));
            }

            state.SetShare(branch, state.Share(branch) - (helpers.Count > 0 ? spare : 0.0));
            return chain;
        }
    }
}
