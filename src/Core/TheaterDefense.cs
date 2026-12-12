namespace GS.Core
{
    public sealed class TheaterDefense
    {
        public TheaterDefense(string stockId, double cost, double intercept, double attrition)
        {
            StockId = stockId;
            Cost = cost;
            Intercept = intercept;
            Attrition = attrition;
        }

        public static TheaterDefense None { get; } = new TheaterDefense(string.Empty, 0.0, 0.0, 0.0);

        public string StockId { get; }

        public double Cost { get; }

        public double Intercept { get; }

        public double Attrition { get; }

        public bool IsActive => !string.IsNullOrEmpty(StockId);
    }
}
