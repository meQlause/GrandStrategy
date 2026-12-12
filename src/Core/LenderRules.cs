namespace GS.Core
{
    public sealed class LenderRules
    {
        public LenderRules(TrustFormula trust, InterestCurve interest, CrisisBand crisis, double penaltyDecay)
        {
            Trust = trust;
            Interest = interest;
            Crisis = crisis;
            PenaltyDecay = penaltyDecay;
            CleanDecay = penaltyDecay;
        }

        public TrustFormula Trust { get; }

        public InterestCurve Interest { get; }

        public CrisisBand Crisis { get; }

        public double PenaltyDecay { get; }

        public double MaxPenalty { get; private set; } = 0.75;

        public double CleanDecay { get; private set; }

        public double CleanDebtRatio { get; private set; } = 0.3;

        public double CrisisStabilityPenalty { get; private set; }

        public ContagionRules Contagion { get; private set; } = ContagionRules.None;

        public LenderRules WithPenaltyLimits(double maxPenalty, double cleanDecay, double cleanDebtRatio)
        {
            return new LenderRules(Trust, Interest, Crisis, PenaltyDecay)
            {
                MaxPenalty = maxPenalty,
                CleanDecay = cleanDecay,
                CleanDebtRatio = cleanDebtRatio,
                CrisisStabilityPenalty = CrisisStabilityPenalty,
                Contagion = Contagion,
            };
        }

        public LenderRules WithCrisisStabilityPenalty(double penalty)
        {
            return new LenderRules(Trust, Interest, Crisis, PenaltyDecay)
            {
                MaxPenalty = MaxPenalty,
                CleanDecay = CleanDecay,
                CleanDebtRatio = CleanDebtRatio,
                CrisisStabilityPenalty = penalty,
                Contagion = Contagion,
            };
        }

        public LenderRules WithContagion(ContagionRules contagion)
        {
            return new LenderRules(Trust, Interest, Crisis, PenaltyDecay)
            {
                MaxPenalty = MaxPenalty,
                CleanDecay = CleanDecay,
                CleanDebtRatio = CleanDebtRatio,
                CrisisStabilityPenalty = CrisisStabilityPenalty,
                Contagion = contagion ?? ContagionRules.None,
            };
        }
    }
}
