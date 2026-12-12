namespace GS.Core
{
    public sealed class SpendingCategory
    {
        public SpendingCategory(string id, string? stockId, double perMoney, ModifierCurve? curve)
        {
            CategoryId = id;
            StockId = stockId;
            PerMoney = perMoney;
            Curve = curve;
        }

        public string CategoryId { get; }

        public string? StockId { get; }

        public double PerMoney { get; }

        public ModifierCurve? Curve { get; }

        public bool IsTransfer => StockId == null;
    }
}
