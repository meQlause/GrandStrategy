namespace GS.Core
{
    public sealed class ContagionRules
    {
        public ContagionRules(double tradeWeight, double demandShock, double maxPenalty, string demandTarget)
        {
            TradeWeight = tradeWeight;
            DemandShock = demandShock;
            MaxPenalty = maxPenalty;
            DemandTarget = demandTarget;
        }

        public static ContagionRules None { get; } = new ContagionRules(0.0, 0.0, 0.0, string.Empty);

        public double TradeWeight { get; }

        public double DemandShock { get; }

        public double MaxPenalty { get; }

        public string DemandTarget { get; }

        public bool IsActive => TradeWeight > 0.0 || DemandShock > 0.0;
    }
}
