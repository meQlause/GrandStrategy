namespace GS.Core
{
    public sealed class AnnexStability
    {
        public AnnexStability(double perProvince, double maxPenalty, double decayPerYear)
        {
            PerProvince = perProvince;
            MaxPenalty = maxPenalty;
            DecayPerYear = decayPerYear;
        }

        public static AnnexStability None { get; } = new AnnexStability(0.0, 0.0, 0.0);

        public double PerProvince { get; }

        public double MaxPenalty { get; }

        public double DecayPerYear { get; }
    }
}
