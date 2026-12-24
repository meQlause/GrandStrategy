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

        public ResponseRules Response { get; private set; } = ResponseRules.None;

        public ExchangeRules Exchange { get; private set; } = ExchangeRules.None;

        public IReadOnlyList<string> Tradable { get; }

        public LinkCosts Links { get; }

        public ReserveRules Reserve { get; }

        public PriceRules Prices { get; }

        public TradeRules WithRelations(RelationRules relations)
        {
            TradeRules copy = Copy();
            copy.Relations = relations;
            return copy;
        }

        public TradeRules WithSupply(ResponseRules response, ExchangeRules exchange)
        {
            TradeRules copy = Copy();
            copy.Response = response;
            copy.Exchange = exchange;
            return copy;
        }

        private static TradeRules NewClosed()
        {
            var reserve = new ReserveRules(new List<double> { 1.0 }, 0.0, 0.0, new Dictionary<string, double>());
            var prices = new PriceRules(new WorldPriceRule(0.0, 0.0, 1.0, 1.0), new ScarcityRule(0.0, 1.0, 1.0), 1.0);
            return new TradeRules(new List<string>(), new LinkCosts(0.0, 0.0), reserve, prices);
        }

        private TradeRules Copy()
        {
            return new TradeRules(Tradable, Links, Reserve, Prices)
            {
                Relations = Relations,
                Response = Response,
                Exchange = Exchange,
            };
        }
    }
}
