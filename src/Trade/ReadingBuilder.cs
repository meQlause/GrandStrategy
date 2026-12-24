using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    internal sealed class ReadingBuilder : Forkable
    {
        private MarketContext _context;
        private Dictionary<string, double> _prices;
        private Dictionary<string, double> _premiums = new Dictionary<string, double>();

        public ReadingBuilder(MarketContext context, Dictionary<string, double> prices)
        {
            _context = context;
            _prices = prices;
        }

        public Dictionary<string, double> Premiums(Participant who)
        {
            _premiums.Clear();
            foreach (string stockId in _context.Rules.Tradable)
            {
                PriceParts parts = Parts(who, stockId);
                _premiums[stockId] = parts.Tariff * parts.Scarcity;
            }

            return _premiums;
        }

        public TradeReading Read(Participant who, TradeBooks books)
        {
            var stocks = new Dictionary<string, StockView>();
            double paid = 0.0;
            double origin = 0.0;
            foreach (string stockId in _context.Rules.Tradable)
            {
                PriceParts parts = Parts(who, stockId);
                double weight = _context.Demand.Weight(stockId);
                paid += weight * parts.Domestic;
                origin += weight * _context.Money.Prices[stockId];
                stocks[stockId] = View(who, stockId, books);
            }

            return new TradeReading(books, stocks, origin > 0.0 ? paid / origin : 1.0, Relations(who));
        }

        protected override void Rewire(ForkMap map)
        {
            _context = map.Fork(_context);
            _prices = map.Copy(_prices);
            _premiums = map.Copy(_premiums);
        }

        private Dictionary<string, RelationReading> Relations(Participant who)
        {
            RelationBook book = _context.Links.Relations;
            var others = book.Ids.Where(id => id != who.CountryId);
            return others.ToDictionary(id => id, id => book.Read(who.CountryId, id));
        }

        private StockView View(Participant who, string stockId, TradeBooks books)
        {
            double imported = books.ImportOf(stockId);
            return new StockView(imported, books.ExportOf(stockId), Reserve(who, stockId), Parts(who, stockId));
        }

        private ReserveView Reserve(Participant who, string stockId)
        {
            double demand = _context.Demand.Monthly(who, stockId);
            double months = ReserveLevel.Months(_context.Rules.Reserve, _context.ReserveSetting(who, stockId));
            return new ReserveView(demand > 0.0 ? who.Ledger.Get(stockId) / demand : 0.0, months);
        }

        private PriceParts Parts(Participant who, string stockId)
        {
            double demand = _context.Demand.Monthly(who, stockId);
            double cover = demand > 0.0 ? who.Ledger.Get(stockId) / demand : double.MaxValue;
            double scarcity = PriceMove.Scarcity(_context.Rules.Prices.Local, cover);
            double tariff = 1.0 + _context.Tariff(who, stockId);
            return new PriceParts(_prices[stockId], tariff, scarcity, who.Level);
        }
    }
}
