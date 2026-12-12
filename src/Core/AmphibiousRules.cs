namespace GS.Core
{
    public sealed class AmphibiousRules
    {
        public AmphibiousRules(double minSuperiority, double attackPenalty, double shoreDefence, AmphibiousCosts costs)
        {
            MinSuperiority = minSuperiority;
            AttackPenalty = attackPenalty;
            ShoreDefence = shoreDefence;
            Costs = costs;
        }

        public static AmphibiousRules None { get; } = new AmphibiousRules(1.0, 0.0, 0.0, new AmphibiousCosts(0.0, 0.0));

        public double MinSuperiority { get; }

        public double AttackPenalty { get; }

        public double ShoreDefence { get; }

        public AmphibiousCosts Costs { get; }
    }
}
