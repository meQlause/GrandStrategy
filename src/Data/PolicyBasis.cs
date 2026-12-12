using GS.Core;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal sealed class PolicyBasis
    {
        public PolicyBasis(SpendingPlan plan, Ranges ranges)
        {
            Plan = plan;
            Ranges = ranges;
        }

        public SpendingPlan Plan { get; }

        public Ranges Ranges { get; }
    }
}
