namespace GS.Core
{
    public sealed class PricedStock
    {
        public PricedStock(string stockId)
        {
            StockId = stockId;
            SubsidyKey = ProgramKeys.Subsidy + stockId;
            CapKey = ProgramKeys.Cap + stockId;
        }

        public string StockId { get; }

        public string SubsidyKey { get; }

        public string CapKey { get; }
    }
}
