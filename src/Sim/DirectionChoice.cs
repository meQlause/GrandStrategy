using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class DirectionChoice
    {
        internal DirectionChoice(string branchId, int tier, IReadOnlyList<string> directions)
        {
            BranchId = branchId;
            Tier = tier;
            Directions = directions;
        }

        public string BranchId { get; }

        public int Tier { get; }

        public IReadOnlyList<string> Directions { get; }

        public string Chosen { get; internal set; } = string.Empty;
    }
}
