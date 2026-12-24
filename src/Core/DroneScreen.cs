namespace GS.Core
{
    public sealed class DroneScreen
    {
        public DroneScreen(string stockId, double intercept, double perTroop, double cost)
        {
            StockId = stockId;
            Intercept = intercept;
            PerTroop = perTroop;
            Cost = cost;
        }

        public string StockId { get; }

        public double Intercept { get; }

        public double PerTroop { get; }

        public double Cost { get; }
    }
}
