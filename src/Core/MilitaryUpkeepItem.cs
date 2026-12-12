namespace GS.Core
{
    public sealed class MilitaryUpkeepItem
    {
        public MilitaryUpkeepItem(string stockId, UpkeepRates rates)
        {
            StockId = stockId;
            Rates = rates;
        }

        public string StockId { get; }

        public UpkeepRates Rates { get; }
    }
}
