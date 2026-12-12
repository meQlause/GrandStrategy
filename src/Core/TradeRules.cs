using System.Collections.Generic;

namespace GS.Core
{
    public sealed class TradeRules
    {
        public TradeRules(IReadOnlyList<string> tradable, LinkCosts links, ReserveRules reserve, PriceRules prices)
        {
            Tradable = tradable;
            Links = links;
            Reserve = reserve;
            Prices = prices;
        }

        public static TradeRules Closed { get; } = NewClosed();

        public RelationRules Relations { get; private set; } = RelationRules.None;

        public IReadOnlyList<string> Tradable { get; }

        public LinkCosts Links { get; }

        public ReserveRules Reserve { get; }

        public PriceRules Prices { get; }

        public TradeRules WithRelations(RelationRules relations)
        {
            return new TradeRules(Tradable, Links, Reserve, Prices) { Relations = relations };
        }

        private static TradeRules NewClosed()
        {
            var reserve = new ReserveRules(new List<double> { 1.0 }, 0.0, 0.0, new Dictionary<string, double>());
            var prices = new PriceRules(new WorldPriceRule(0.0, 0.0, 1.0, 1.0), new ScarcityRule(0.0, 1.0, 1.0), 1.0);
            return new TradeRules(new List<string>(), new LinkCosts(0.0, 0.0), reserve, prices);
        }
    }
}
