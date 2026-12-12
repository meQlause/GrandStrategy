using System;

namespace GS.Core
{
    public static class BalancingMath
    {
        public static double RivalryPenalty(BalancingRules rules, double superpowerScore, double challengerScore)
        {
            BalancingRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive)
            {
                return 0.0;
            }

            if (superpowerScore < checkedRules.SuperpowerMinScore || challengerScore < checkedRules.ChallengerMinScore)
            {
                return 0.0;
            }

            double gap = Math.Max(0.0, superpowerScore - challengerScore);
            if (gap >= checkedRules.GapThreshold)
            {
                return 0.0;
            }

            double closeness = (checkedRules.GapThreshold - gap) / checkedRules.GapThreshold;
            return -checkedRules.RivalryPenalty * closeness;
        }

        public static double ThreatScore(BalancingRules rules, double leaderScore, double selfScore)
        {
            BalancingRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive || leaderScore < checkedRules.SuperpowerMinScore || selfScore >= leaderScore)
            {
                return 0.0;
            }

            double gap = leaderScore - selfScore;
            return Math.Clamp(gap * checkedRules.ThreatWeight, 0.0, 1.0);
        }

        public static double AllianceSecurityGain(BalancingRules rules, double threatScore, double partnerScore)
        {
            BalancingRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive || threatScore <= 0.0 || partnerScore <= 0.0)
            {
                return 0.0;
            }

            return threatScore * Math.Clamp(partnerScore, 0.0, 1.0) * checkedRules.AllianceBalanceWeight;
        }
    }
}
