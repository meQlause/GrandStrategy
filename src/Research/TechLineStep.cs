using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechLineStep
    {
        public TechLineStep(string branchId, int tier, IReadOnlyList<string> styles)
        {
            BranchId = branchId;
            Tier = tier;
            Styles = styles;
        }

        public string BranchId { get; }

        public int Tier { get; }

        public IReadOnlyList<string> Styles { get; }
    }
}
