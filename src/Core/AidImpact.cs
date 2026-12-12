namespace GS.Core
{
    public sealed class AidImpact
    {
        public AidImpact(double relationGain, string reputationStockId, double reputationGain, double boost)
        {
            RelationGain = relationGain;
            ReputationStockId = reputationStockId;
            ReputationGain = reputationGain;
            Boost = boost;
        }

        public static AidImpact None { get; } = new AidImpact(0.0, string.Empty, 0.0, 0.0);

        public double RelationGain { get; }

        public string ReputationStockId { get; }

        public double ReputationGain { get; }

        public double Boost { get; }

        public double DefenderBonus { get; private set; }

        public double DefenderRelationGain { get; private set; }

        public double DefenderReputationGain { get; private set; }

        public double AggressorPenalty { get; private set; }

        public double AggressorRelationPenalty { get; private set; }

        public double AggressorReputationPenalty { get; private set; }

        public AidImpact WithDefender(double bonus, double relationGain, double reputationGain)
        {
            return new AidImpact(RelationGain, ReputationStockId, ReputationGain, Boost)
            {
                DefenderBonus = bonus,
                DefenderRelationGain = relationGain,
                DefenderReputationGain = reputationGain,
                AggressorPenalty = AggressorPenalty,
                AggressorRelationPenalty = AggressorRelationPenalty,
                AggressorReputationPenalty = AggressorReputationPenalty,
            };
        }

        public AidImpact WithAggressor(double penalty, double relationPenalty, double reputationPenalty)
        {
            return new AidImpact(RelationGain, ReputationStockId, ReputationGain, Boost)
            {
                DefenderBonus = DefenderBonus,
                DefenderRelationGain = DefenderRelationGain,
                DefenderReputationGain = DefenderReputationGain,
                AggressorPenalty = penalty,
                AggressorRelationPenalty = relationPenalty,
                AggressorReputationPenalty = reputationPenalty,
            };
        }
    }
}
