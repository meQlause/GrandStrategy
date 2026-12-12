namespace GS.Core
{
    public sealed class BalancingRules
    {
        public BalancingRules(double superpowerMin, double challengerMin, double gapThreshold, double rivalryPenalty)
        {
            SuperpowerMinScore = superpowerMin;
            ChallengerMinScore = challengerMin;
            GapThreshold = gapThreshold;
            RivalryPenalty = rivalryPenalty;
        }

        public static BalancingRules None { get; } = new BalancingRules(0.0, 0.0, 0.0, 0.0);

        public bool IsActive => GapThreshold > 0.0;

        public double SuperpowerMinScore { get; }

        public double ChallengerMinScore { get; }

        public double GapThreshold { get; }

        public double RivalryPenalty { get; }

        public double ThreatWeight { get; private set; }

        public double AllianceBalanceWeight { get; private set; }

        public BalancingRules WithWeights(double threatWeight, double allianceBalanceWeight)
        {
            return new BalancingRules(SuperpowerMinScore, ChallengerMinScore, GapThreshold, RivalryPenalty)
            {
                ThreatWeight = threatWeight,
                AllianceBalanceWeight = allianceBalanceWeight,
            };
        }
    }
}
