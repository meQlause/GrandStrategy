namespace GS.Events
{
    public sealed class StockLevel
    {
        public StockLevel(string stockId, double half)
        {
            StockId = stockId;
            Half = half;
        }

        public string StockId { get; }

        public double Half { get; }

        public double Share(double stock, double annualOutput)
        {
            if (annualOutput <= 0.0)
            {
                return 1.0;
            }

            double ratio = stock / annualOutput;
            return ratio / (ratio + Half);
        }
    }
}
