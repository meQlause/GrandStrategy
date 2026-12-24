using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    internal sealed class ExchangeMarket : Forkable
    {
        private static readonly Comparison<(Participant Other, double Weight)> HeaviestFirst = CompareWeights;

        private MarketContext _context;
        private Dictionary<(string First, string Second), double> _ties =
            new Dictionary<(string First, string Second), double>();

        private Dictionary<string, Participant> _seats = new Dictionary<string, Participant>();

        public ExchangeMarket(MarketContext context)
        {
            _context = context;
        }

        private ExchangeRules Rules => _context.Rules.Exchange;

        public ExchangeMarket Fork(MarketContext context)
        {
            var fork = new ExchangeMarket(context);
            var kept = _ties.Where(tie => IsSeated(context, tie.Key));
            foreach (KeyValuePair<(string First, string Second), double> tie in kept)
            {
                fork._ties[tie.Key] = tie.Value;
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

            _seats.Clear();
            for (int index = 0; index < all.Count; index++)
            {
                _seats.Add(all[index].CountryId, all[index]);
            }

            foreach (KeyValuePair<(string First, string Second), double> tie in _ties)
            {
                bool isPresent = _seats.TryGetValue(tie.Key.First, out Participant? first);
                if (_seats.TryGetValue(tie.Key.Second, out Participant? second) && isPresent)
                {
                    Swap(first, second, tie.Value);
                }
            }
        }

        protected override void Rewire(ForkMap map)
        {
            _context = map.Fork(_context);
            _ties = map.Copy(_ties);
            _seats = new Dictionary<string, Participant>();
        }

        private static int CompareWeights(
            (Participant Other, double Weight) left,
            (Participant Other, double Weight) right
        )
        {
            int byWeight = right.Weight.CompareTo(left.Weight);
            return byWeight != 0 ? byWeight : string.CompareOrdinal(left.Other.CountryId, right.Other.CountryId);
        }

        private static bool IsSeated(MarketContext context, (string First, string Second) tie) =>
            context.Books.ContainsKey(tie.First) && context.Books.ContainsKey(tie.Second);

        private static (string First, string Second) Ordered(string one, string two) =>
            string.CompareOrdinal(one, two) <= 0 ? (one, two) : (two, one);

        private void Renew(IReadOnlyList<Participant> all)
        {
            _ties.Clear();
            var chosen = new Dictionary<(string First, string Second), double>();
            var pull = new Dictionary<string, double>();
            foreach (Participant who in all)
            {
                foreach ((Participant Other, double Weight) item in Nearest(who, all))
                {
                    (string First, string Second) key = Ordered(who.CountryId, item.Other.CountryId);
                    double value = Volume(who) * item.Weight;
                    if (chosen.TryAdd(key, value))
                    {
                        pull[key.First] = pull.GetValueOrDefault(key.First) + value;
                        pull[key.Second] = pull.GetValueOrDefault(key.Second) + value;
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

        private List<(Participant Other, double Weight)> Nearest(Participant who, IReadOnlyList<Participant> all)
        {
            var near = new List<(Participant Other, double Weight)>();
            for (int index = 0; index < all.Count && Volume(who) > 0.0; index++)
            {
                Participant item = all[index];
                if (item.CountryId == who.CountryId || _context.IsCut(who, item))
                {
                    continue;
                }

                double weight = Volume(item) * Closeness(who, item);
                if (weight > 0.0)
                {
                    near.Add((item, weight));
                }
            }

            near.Sort(HeaviestFirst);
            near.RemoveRange(Math.Min(near.Count, Rules.Partners), Math.Max(0, near.Count - Rules.Partners));
            return near;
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
