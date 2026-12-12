using System.Linq;
using Links = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.RelationReading>;
using Stocks = System.Collections.Generic.IReadOnlyDictionary<string, GS.Trade.StockView>;

namespace GS.Trade
{
    public sealed class TradeReading
    {
        internal TradeReading(TradeBooks books, Stocks stocks, double index, Links links)
        {
            Relations = links;
            Stocks = stocks;
            PriceIndex = index;
            Customs = books.Customs;
            Imports = stocks.Values.Sum(view => view.Imports);
            Exports = stocks.Values.Sum(view => view.Exports);
        }

        public Stocks Stocks { get; }

        public Links Relations { get; }

        public double PriceIndex { get; }

        public double Customs { get; }

        public double Imports { get; }

        public double Exports { get; }

        public double Balance => Exports - Imports;
    }
}
