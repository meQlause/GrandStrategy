using System;

namespace GS.Core
{
    public sealed class EthicsTrigger
    {
        public EthicsTrigger(string branchId, int minTier)
        {
            if (string.IsNullOrWhiteSpace(branchId))
            {
                throw new ArgumentException("branchId is required", nameof(branchId));
            }

            if (minTier < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(minTier));
            }

            BranchId = branchId;
            MinTier = minTier;
        }

        public string BranchId { get; }

        public int MinTier { get; }
    }
}
