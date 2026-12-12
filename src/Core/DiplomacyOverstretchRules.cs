using System;

namespace GS.Core
{
    public sealed class DiplomacyOverstretchRules
    {
        public DiplomacyOverstretchRules(int freeAllies, double capitalPerExtraAlly, double duesPerExtraAlly)
        {
            FreeAllies = freeAllies;
            CapitalPerExtraAlly = capitalPerExtraAlly;
            DuesPerExtraAlly = duesPerExtraAlly;
        }

        public static DiplomacyOverstretchRules None { get; } = new DiplomacyOverstretchRules(0, 0.0, 0.0);

        public bool IsActive => CapitalPerExtraAlly > 0.0 || DuesPerExtraAlly > 0.0;

        public int FreeAllies { get; }

        public double CapitalPerExtraAlly { get; }

        public double DuesPerExtraAlly { get; }

        public int ExcessCount(int totalCommitments) => Math.Max(0, totalCommitments - FreeAllies);

        public double CapitalPenalty(int totalCommitments) => ExcessCount(totalCommitments) * CapitalPerExtraAlly;

        public double DuesRate(int totalCommitments) => ExcessCount(totalCommitments) * DuesPerExtraAlly;
    }
}
