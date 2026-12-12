namespace GS.Core
{
    public sealed class NuclearThreatRule
    {
        public NuclearThreatRule(double capitalCost, double reputationPenalty, double relationPenalty)
        {
            CapitalCost = capitalCost;
            ReputationPenalty = reputationPenalty;
            RelationPenalty = relationPenalty;
        }

        public static NuclearThreatRule None { get; } = new NuclearThreatRule(0.0, 0.0, 0.0);

        public double CapitalCost { get; }

        public double ReputationPenalty { get; }

        public double RelationPenalty { get; }
    }
}
