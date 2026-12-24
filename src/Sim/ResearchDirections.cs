using System.Collections.Generic;
using System.Linq;
using GS.Research;

namespace GS.Sim
{
    internal sealed partial class ResearchStep
    {
        public IReadOnlyList<DirectionChoice> Directions(string countryId)
        {
            var found = new List<DirectionChoice>();
            if (Tech != null || !_states.TryGetValue(countryId, out ResearchState? state))
            {
                return found;
            }

            foreach (ResearchBranch branch in _catalog.Branches.Where(item => item.Directions.Count > 1))
            {
                int tier = branch.Tier(state);
                if (tier > 0)
                {
                    var names = branch.Directions.Select(item => item.Name).ToList();
                    var choice = new DirectionChoice(branch.BranchId, tier, names)
                    {
                        Chosen = state.Choices(branch.BranchId).GetValueOrDefault(tier) ?? string.Empty,
                    };
                    found.Add(choice);
                }
            }

            return found;
        }

        public bool ChooseDirection(string countryId, string branchId, int tier, string direction)
        {
            ResearchBranch? branch = _catalog.Branch(branchId);
            bool picked =
                branch != null
                && Tech == null
                && _states.TryGetValue(countryId, out ResearchState? state)
                && ResearchVariantChooser.Choose(branch, state, tier, direction);
            if (picked)
            {
                SetPower(countryId, _catalog.Power(_states[countryId]));
            }

            return picked;
        }
    }
}
