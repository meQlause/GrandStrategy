namespace GS.Core
{
    public sealed class PurchaseRules
    {
        public PurchaseRules(string stockId, double share)
        {
            StockId = stockId;
            Share = share;
        }

        public static PurchaseRules None { get; } = new PurchaseRules(string.Empty, 0.0);

        public string StockId { get; }

        public double Share { get; }

        public bool IsActive => Share > 0.0;
    }
}
