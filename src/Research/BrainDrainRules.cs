namespace GS.Research
{
    public sealed class BrainDrainRules
    {
        public BrainDrainRules(double rate, double maxLossShare, double budgetWeight, double stabilityWeight)
        {
            Rate = rate;
            MaxLossShare = maxLossShare;
            BudgetWeight = budgetWeight;
            StabilityWeight = stabilityWeight;
        }

        public static BrainDrainRules None { get; } = new BrainDrainRules(0.0, 0.0, 0.0, 0.0);

        public double Rate { get; }

        public double MaxLossShare { get; }

        public double BudgetWeight { get; }

        public double StabilityWeight { get; }

        public double DirectionWeight { get; private set; }

        public double Decay { get; private set; } = 0.05;

        public bool IsActive => Rate > 0.0 && MaxLossShare > 0.0;

        public BrainDrainRules WithDrift(double directionWeight, double decay)
        {
            return new BrainDrainRules(Rate, MaxLossShare, BudgetWeight, StabilityWeight)
            {
                DirectionWeight = directionWeight,
                Decay = decay,
            };
        }
    }
}
