using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    internal sealed class StockMarket : Forkable
    {
        private const double Tiny = 1e-9;
        private static readonly Comparison<Buyer> LargestWantFirst = CompareBuyers;

        private MarketContext _context;
        private Dictionary<(string From, string To), double> _distances =
            new Dictionary<(string From, string To), double>();

        private List<Quote> _quotes = new List<Quote>();
        private List<Buyer> _buyers = new List<Buyer>();

        public StockMarket(MarketContext context)
        {
            _context = context;
        }

        public void BeginSettlement()
        {
            _distances.Clear();
        }

        public double Clear(string stockId, double price, IReadOnlyList<Participant> all)
        {
            List<Quote> quotes = Quotes(stockId, price, all);
            if (quotes.Count > 0)
            {
                foreach (Buyer buyer in Buyers(stockId, price, all))
                {
                    Fill(buyer, quotes, stockId);
                }
            }

            double held = 0.0;
            double basis = 0.0;
            for (int index = 0; index < all.Count; index++)
            {
                Participant who = all[index];
                held += who.Ledger.Get(stockId);
                basis += _context.Demand.Monthly(who, stockId);
            }

            double reference = _context.Rules.Reserve.Months[_context.Rules.Reserve.Months.Count / 2];
            if (basis <= 0.0)
            {
                return 0.0;
            }

            return held > 0.0 ? Math.Log(reference * basis / held) : 1.0;
        }

        protected override void Rewire(ForkMap map)
        {
            _context = map.Fork(_context);
            _distances = map.Copy(_distances);
            _quotes = new List<Quote>();
            _buyers = new List<Buyer>();
        }

        private static int CompareBuyers(Buyer left, Buyer right)
        {
            int byWant = right.Want.CompareTo(left.Want);
            return byWant != 0 ? byWant : string.CompareOrdinal(left.Who.CountryId, right.Who.CountryId);
        }

        private static bool IsOpen(Participant who, Quote quote)
        {
            return quote.Remaining > Tiny && quote.Seller.CountryId != who.CountryId;
        }

        private List<Quote> Quotes(string stockId, double price, IReadOnlyList<Participant> all)
        {
            _quotes.Clear();
            for (int index = 0; index < all.Count; index++)
            {
                Participant who = all[index];
                double demand = _context.Demand.Monthly(who, stockId);
                double spare = who.Ledger.Get(stockId) - _context.Target(who, stockId, demand);
                if (spare > Tiny && !_context.IsBanned(who, stockId))
                {
                    double capacity = _context.Rules.Reserve.Fill * spare * who.TradeAccess;
                    _quotes.Add(new Quote(who, capacity, price * who.Level));
                }
            }

            return _quotes;
        }

        private List<Buyer> Buyers(string stockId, double price, IReadOnlyList<Participant> all)
        {
            _buyers.Clear();
            for (int index = 0; index < all.Count; index++)
            {
                Participant who = all[index];
                double want = Want(who, stockId, price);
                if (want > Tiny)
                {
                    _buyers.Add(new Buyer(who, want));
                }
            }

            _buyers.Sort(LargestWantFirst);
            return _buyers;
        }

        private double Want(Participant who, string stockId, double price)
        {
            double demand = _context.Demand.Monthly(who, stockId);
            double have = who.Ledger.Get(stockId);
            double urgent = Math.Max(0.0, demand - have);
            double gap = Math.Max(0.0, _context.Target(who, stockId, demand) - Math.Max(have, demand));
            double extra = _context.IsCheap(stockId, price) ? _context.Rules.Reserve.Fill * gap : 0.0;
            double funds = who.Ledger.Get(_context.Money.FundsStockId);
            double affordable = funds / (price * (1.0 + _context.Tariff(who, stockId)));
            return Math.Min(urgent + extra, affordable) * who.TradeAccess;
        }

        private void Fill(Buyer buyer, List<Quote> quotes, string stockId)
        {
            while (buyer.Want > Tiny)
            {
                Quote? best = Cheapest(buyer.Who, quotes, stockId);
                if (best == null || Deal(buyer, best, stockId) <= Tiny)
                {
                    return;
                }
            }
        }

        private Quote? Cheapest(Participant who, List<Quote> quotes, string stockId)
        {
            Quote? best = null;
            double bestCost = double.MaxValue;
            for (int index = 0; index < quotes.Count; index++)
            {
                Quote quote = quotes[index];
                if (!IsOpen(who, quote) || _context.IsCut(who, quote.Seller))
                {
                    continue;
                }

                double cif = quote.Ask * (1.0 + Distance(who, quote));
                double cost = cif * (1.0 + _context.TariffBetween(who, quote.Seller, stockId));
                bool isBetter = best == null || cost < bestCost - Tiny;
                if (isBetter || (Math.Abs(cost - bestCost) <= Tiny && quote.Remaining > best!.Remaining))
                {
                    best = quote;
                    bestCost = cost;
                }
            }

            return best;
        }

        private double Distance(Participant who, Quote quote)
        {
            var route = (From: who.CountryId, To: quote.Seller.CountryId);
            if (_distances.TryGetValue(route, out double cost))
            {
                return cost;
            }

            cost = _context.LinkCost(who, quote.Seller);
            _distances.Add(route, cost);
            return cost;
        }

        private double Deal(Buyer buyer, Quote quote, string stockId)
        {
            Participant buying = buyer.Who;
            double cif = quote.Ask * (1.0 + Distance(buying, quote));
            double tariff = _context.TariffBetween(buying, quote.Seller, stockId);
            double landed = cif * (1.0 + tariff);
            string funds = _context.Money.FundsStockId;
            double amount = Math.Min(Math.Min(buyer.Want, quote.Remaining), buying.Ledger.Get(funds) / landed);
            if (amount <= Tiny)
            {
                return 0.0;
            }

            buying.Ledger.Remove(funds, amount * landed);
            quote.Seller.Ledger.Remove(stockId, amount);
            quote.Seller.Ledger.Add(funds, amount * quote.Ask);
            buying.Ledger.Add(stockId, amount);
            _context.Books[buying.CountryId].Buy(stockId, amount * cif, amount * cif * tariff);
            _context.Flows.Record(buying.CountryId, quote.Seller.CountryId, stockId, amount * cif);
            _context.Books[quote.Seller.CountryId].Sell(stockId, amount * quote.Ask, amount);
            buyer.Want -= amount;
            quote.Remaining -= amount;
            return amount;
        }
    }
}
