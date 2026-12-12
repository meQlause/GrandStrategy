namespace GS.Core
{
    public sealed class NuclearDelivery
    {
        public NuclearDelivery(string stockId, string branchId, int minTier, double reachScale)
        {
            StockId = stockId;
            BranchId = branchId;
            MinTier = minTier;
            ReachScale = reachScale;
        }

        public static NuclearDelivery None { get; } = new NuclearDelivery(string.Empty, string.Empty, 0, 0.0);

        public string StockId { get; }

        public string BranchId { get; }

        public int MinTier { get; }

        public double ReachScale { get; }

        public MissileDefense Defense { get; private set; } = MissileDefense.None;

        public NuclearDelivery WithDefense(MissileDefense defense)
        {
            return new NuclearDelivery(StockId, BranchId, MinTier, ReachScale)
            {
                Defense = defense ?? MissileDefense.None,
            };
        }
    }
}
