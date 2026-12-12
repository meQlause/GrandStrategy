namespace GS.Core
{
    public sealed class FlightRule
    {
        public FlightRule(string stockId, EmigrationRule rule)
        {
            StockId = stockId;
            Rule = rule;
        }

        public string StockId { get; }

        public EmigrationRule Rule { get; }
    }
}
