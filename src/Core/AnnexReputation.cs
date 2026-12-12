namespace GS.Core
{
    public sealed class AnnexReputation
    {
        public AnnexReputation(string reputationId, string moneyId, double reputation, double cost)
        {
            ReputationStockId = reputationId;
            MoneyStockId = moneyId;
            PerProvince = reputation;
            CostPerProvince = cost;
        }

        public static AnnexReputation None { get; } = new AnnexReputation(string.Empty, string.Empty, 0.0, 0.0);

        public string ReputationStockId { get; }

        public string MoneyStockId { get; }

        public double PerProvince { get; }

        public double CostPerProvince { get; }
    }
}
