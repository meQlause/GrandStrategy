using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    internal sealed class TechLines
    {
        private readonly ResearchCatalog _catalog;
        private readonly IReadOnlyDictionary<string, IReadOnlyList<TechLineStep>> _steps;

        public TechLines(ResearchCatalog catalog, TechRules rules)
        {
            _catalog = catalog;
            _steps = rules.Lines;
        }

        public void Raise(ResearchState state, TechNode node, int direction)
        {
            if (node.Definition.IsDeadEnd || !_steps.TryGetValue(node.TechId, out IReadOnlyList<TechLineStep>? steps))
            {
                return;
            }

            foreach (TechLineStep step in steps)
            {
                Raise(state, step, direction);
            }
        }

        private void Raise(ResearchState state, TechLineStep step, int direction)
        {
            ResearchBranch branch = _catalog.Branch(step.BranchId)!;
            int before = branch.Tier(state);
            if (step.Tier <= before)
            {
                return;
            }

            string usual = branch.Directions[0].Name;
            string style = step.Styles.Count > 0 ? step.Styles[direction % step.Styles.Count] : usual;
            foreach (int tier in Enumerable.Range(before + 1, step.Tier - before))
            {
                state.Choose(step.BranchId, tier, style);
            }

            state.AddKnowledge(step.BranchId, branch.Tiers[step.Tier - 1].Threshold - state.Knowledge(step.BranchId));
            branch.Unlock(state);
        }
    }
}
