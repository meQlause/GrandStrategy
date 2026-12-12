namespace GS.Core
{
    public sealed class SavingsRules
    {
        public SavingsRules(string stockId, double fundingShare, double drawShare)
        {
            DrawShare = drawShare;
            StockId = stockId;
            FundingShare = fundingShare;
        }

        public string StockId { get; }

        public double FundingShare { get; }

        public double DrawShare { get; }
    }
}
