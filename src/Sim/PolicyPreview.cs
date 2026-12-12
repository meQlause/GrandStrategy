namespace GS.Sim
{
    public sealed class PolicyPreview
    {
        public PolicyPreview(double totalCost, double availableCapital, int maxDelayMonths, int changedCount)
        {
            TotalCost = totalCost;
            AvailableCapital = availableCapital;
            MaxDelayMonths = maxDelayMonths;
            ChangedCount = changedCount;
        }

        public double TotalCost { get; }

        public double AvailableCapital { get; }

        public int MaxDelayMonths { get; }

        public int ChangedCount { get; }

        public bool CanAfford => ChangedCount > 0 && TotalCost <= AvailableCapital + 1e-9;
    }
}
