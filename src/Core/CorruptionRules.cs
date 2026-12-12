namespace GS.Core
{
    public sealed class CorruptionRules
    {
        public CorruptionRules(double riseRate, double decayRate, double bureaucracyWeight, double maxLeakage)
        {
            RiseRate = riseRate;
            DecayRate = decayRate;
            BureaucracyWeight = bureaucracyWeight;
            MaxLeakage = maxLeakage;
        }

        public static CorruptionRules None { get; } = new CorruptionRules(0.0, 0.0, 0.0, 0.0);

        public bool IsActive => MaxLeakage > 0.0 && (RiseRate > 0.0 || DecayRate > 0.0);

        public double RiseRate { get; }

        public double DecayRate { get; }

        public double BureaucracyWeight { get; }

        public double MaxLeakage { get; }

        public double InstabilityWeight { get; private set; }

        public double ReformistDecay { get; private set; }

        public double InitialScale { get; private set; }

        public CorruptionRules WithFactors(double instabilityWeight, double reformistDecay, double initialScale)
        {
            return new CorruptionRules(RiseRate, DecayRate, BureaucracyWeight, MaxLeakage)
            {
                InstabilityWeight = instabilityWeight,
                ReformistDecay = reformistDecay,
                InitialScale = initialScale,
            };
        }
    }
}
