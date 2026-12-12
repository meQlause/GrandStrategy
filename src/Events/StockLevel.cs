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
            double ratio = annualOutput > 0.0 ? stock / annualOutput : 0.0;
            return ratio / (ratio + Half);
        }
    }
}
