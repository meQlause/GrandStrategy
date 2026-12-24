using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    internal sealed class ExchangeMarket
    {
        private readonly MarketContext _context;
        private readonly Dictionary<(string First, string Second), double> _ties =
            new Dictionary<(string First, string Second), double>();

        public ExchangeMarket(MarketContext context)
        {
            _context = context;
        }

        private ExchangeRules Rules => _context.Rules.Exchange;

        public ExchangeMarket Fork(MarketContext context)
        {
            var fork = new ExchangeMarket(context);
            foreach (KeyValuePair<(string First, string Second), double> tie in _ties)
            {
                if (context.Books.ContainsKey(tie.Key.First) && context.Books.ContainsKey(tie.Key.Second))
                {
                    fork._ties[tie.Key] = tie.Value;
                }
            }

            return fork;
        }

        public void Settle(IReadOnlyList<Participant> all, bool isRenewed)
        {
            if (!Rules.IsActive)
            {
                return;
            }

            if (isRenewed || _ties.Count == 0)
            {
                Renew(all);
            }

            var seats = all.ToDictionary(item => item.CountryId);
            foreach (KeyValuePair<(string First, string Second), double> tie in _ties)
            {
                bool isPresent = seats.TryGetValue(tie.Key.First, out Participant? first);
                if (seats.TryGetValue(tie.Key.Second, out Participant? second) && isPresent)
                {
                    Swap(first!, second, tie.Value);
                }
            }
        }

        private void Renew(IReadOnlyList<Participant> all)
        {
            _ties.Clear();
            var chosen = new Dictionary<(string First, string Second), double>();
            var pull = new Dictionary<string, double>();
            foreach (Participant who in all)
            {
                foreach ((Participant Other, double Weight) item in Nearest(who, all))
                {
                    bool ordered = string.CompareOrdinal(who.CountryId, item.Other.CountryId) <= 0;
                    string low = ordered ? who.CountryId : item.Other.CountryId;
                    string high = ordered ? item.Other.CountryId : who.CountryId;
                    if (chosen.TryAdd((low, high), Volume(who) * item.Weight))
                    {
                        pull[low] = pull.GetValueOrDefault(low) + (Volume(who) * item.Weight);
                        pull[high] = pull.GetValueOrDefault(high) + (Volume(who) * item.Weight);
                    }
                }
            }

            var sizes = all.ToDictionary(item => item.CountryId, Volume);
            foreach (KeyValuePair<(string First, string Second), double> tie in chosen)
            {
                double fromFirst = sizes[tie.Key.First] * tie.Value / pull[tie.Key.First];
                double fromSecond = sizes[tie.Key.Second] * tie.Value / pull[tie.Key.Second];
                _ties[tie.Key] = Math.Sqrt(fromFirst * fromSecond);
            }
        }

        private IEnumerable<(Participant Other, double Weight)> Nearest(Participant who, IReadOnlyList<Participant> all)
        {
            return all.Where(item => item.CountryId != who.CountryId && !_context.IsCut(who, item))
                .Select(item => (Other: item, Weight: Volume(item) * Closeness(who, item)))
                .Where(item => item.Weight > 0.0 && Volume(who) > 0.0)
                .OrderByDescending(item => item.Weight)
                .ThenBy(item => item.Other.CountryId, StringComparer.Ordinal)
                .Take(Rules.Partners);
        }

        private double Volume(Participant who) => Math.Max(0.0, who.Output * Rules.Share(who.CountryId));

        private double Closeness(Participant first, Participant second) =>
            1.0 / (1.0 + _context.LinkCost(first, second));

        private void Swap(Participant first, Participant second, double usual)
        {
            string firstStock = Rules.Offer(first.CountryId);
            string secondStock = Rules.Offer(second.CountryId);
            bool isShut = _context.IsBanned(first, firstStock) || _context.IsBanned(second, secondStock);
            if (_context.IsCut(first, second) || isShut)
            {
                return;
            }

            double tariff = _context.TariffBetween(first, second, secondStock);
            double other = _context.TariffBetween(second, first, firstStock);
            double open = Math.Max(0.0, 1.0 - (Rules.TariffDrag * (tariff + other)));
            double value = usual * open * Math.Min(first.TradeAccess, second.TradeAccess);
            if (firstStock != secondStock)
            {
                value = Math.Min(value, Math.Min(Spare(first, firstStock), Spare(second, secondStock)));
            }

            Send(first, second, firstStock, (value, other));
            Send(second, first, secondStock, (value, tariff));
        }

        private double Spare(Participant who, string stockId) =>
            who.Ledger.Get(stockId) * _context.Rules.Reserve.Fill * _context.Money.Prices[stockId];

        private void Send(Participant seller, Participant buyer, string stockId, (double Value, double Tariff) deal)
        {
            if (deal.Value <= 0.0)
            {
                return;
            }

            double amount = deal.Value / _context.Money.Prices[stockId];
            double moved = Math.Min(amount, seller.Ledger.Get(stockId));
            seller.Ledger.Remove(stockId, moved);
            buyer.Ledger.Add(stockId, moved);
            double duty = deal.Value * deal.Tariff;
            _context.Books[buyer.CountryId].Buy(stockId, deal.Value, duty);
            _context.Books[buyer.CountryId].Levy(duty);
            _context.Books[seller.CountryId].Sell(stockId, deal.Value, stockId == Rules.StockId ? 0.0 : moved);
            _context.Flows.Record(buyer.CountryId, seller.CountryId, stockId, deal.Value);
        }
    }
}
