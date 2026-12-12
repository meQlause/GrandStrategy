namespace GS.Core
{
    public sealed class Need
    {
        public Need(string stockId, double perCapita, bool isPrimary)
        {
            StockId = stockId;
            PerCapita = perCapita;
            IsPrimary = isPrimary;
        }

        public string StockId { get; }

        public double PerCapita { get; }

        public bool IsPrimary { get; }
    }
}
