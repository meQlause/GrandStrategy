namespace GS.Core
{
    public sealed class AidPackage
    {
        public AidPackage(string moneyStockId, string goodsStockId, double money, double goods)
        {
            MoneyStockId = moneyStockId;
            GoodsStockId = goodsStockId;
            Money = money;
            Goods = goods;
        }

        public static AidPackage None { get; } = new AidPackage(string.Empty, string.Empty, 0.0, 0.0);

        public string MoneyStockId { get; }

        public string GoodsStockId { get; }

        public double Money { get; }

        public double Goods { get; }
    }
}
