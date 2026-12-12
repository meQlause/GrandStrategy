namespace GS.Core
{
    public sealed class MissileDefense
    {
        public MissileDefense(string stockId, double cost, double intercept, double speedScale)
        {
            StockId = stockId;
            Cost = cost;
            Intercept = intercept;
            SpeedScale = speedScale;
        }

        public static MissileDefense None { get; } = new MissileDefense(string.Empty, 0.0, 0.0, 0.0);

        public string StockId { get; }

        public double Cost { get; }

        public double Intercept { get; }

        public double SpeedScale { get; }

        public bool IsActive => !string.IsNullOrEmpty(StockId);
    }
}
