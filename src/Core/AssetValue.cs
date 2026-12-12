namespace GS.Core
{
    public sealed class AssetValue
    {
        public AssetValue(string stockId, double weight, double half)
        {
            StockId = stockId;
            Weight = weight;
            Half = half;
        }

        public string StockId { get; }

        public double Weight { get; }

        public double Half { get; }

        public double Level(double stock, double annualOutput)
        {
            double ratio = annualOutput > 0.0 ? stock / annualOutput : 0.0;
            return ratio / (ratio + Half);
        }
    }
}
