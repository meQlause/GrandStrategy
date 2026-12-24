using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Affinity = System.ValueTuple<GS.Core.IdentityProfile, GS.Core.IdentityProfile, double>;
using Pair = System.ValueTuple<string, string>;

namespace GS.Trade
{
    internal sealed class MarketContext : Forkable
    {
        private const double Active = 0.5;

        private readonly IdentityRules _identity;
        private readonly Dictionary<string, string> _tariffKeys;
        private readonly Dictionary<string, string> _banKeys;
        private readonly Dictionary<string, string> _reserveKeys;
        private Dictionary<string, string> _sanctionKeys;
        private Dictionary<Pair, Affinity> _affinities = new Dictionary<Pair, Affinity>();

        public MarketContext(TradeSetup setup, LinkMap links, DemandBasis demand, Dictionary<string, TradeBooks> books)
        {
            _identity = setup.Identity;
            Rules = setup.Rules;
            Money = setup.Money;
            Links = links;
            Demand = demand;
            Books = books;
            _tariffKeys = Rules.Tradable.ToDictionary(id => id, id => TradeKeys.Tariff + id);
            _banKeys = Rules.Tradable.ToDictionary(id => id, id => TradeKeys.Ban + id);
            _reserveKeys = Rules.Tradable.ToDictionary(id => id, id => TradeKeys.Reserve + id);
            _sanctionKeys = books.Keys.ToDictionary(id => id, id => TradeKeys.Sanction + id);
        }

        public TradeRules Rules { get; }

        public MoneyBook Money { get; }

        public LinkMap Links { get; private set; }

        public DemandBasis Demand { get; private set; }

        public Dictionary<string, TradeBooks> Books { get; private set; }

        public PairFlows Flows { get; private set; } = new PairFlows();

        public DiplomacyBook? Diplomacy { get; internal set; }

        public void Register(string countryId)
        {
            _sanctionKeys[countryId] = TradeKeys.Sanction + countryId;
        }

        public double Tariff(Participant who, string stockId)
        {
            return who.Lever(_tariffKeys[stockId]);
        }

        public bool IsBanned(Participant who, string stockId)
        {
            return who.Lever(_banKeys[stockId]) > Active;
        }

        public bool IsSanctioning(Participant who, Participant other)
        {
            return who.Lever(_sanctionKeys[other.CountryId]) > Active;
        }

        public bool HasTradePact(Participant first, Participant second)
        {
            return Diplomacy != null && Diplomacy.HasTradePact(first.CountryId, second.CountryId);
        }

        public double LinkCost(Participant buyer, Participant seller)
        {
            double baseCost = Links.Cost(buyer.CountryId, seller.CountryId, Rules.Links);
            double discount = TradeDiscounts(buyer, seller).Link;
            double pact = discount > 0.0 ? baseCost * (1.0 - discount) : baseCost;
            double weight = _identity.Get(IdentityKeys.Trade);
            double modifier = weight > 0.0 ? Affinity(buyer, seller) * weight : 0.0;
            return Math.Max(0.0, pact * (1.0 - modifier));
        }

        public double TariffBetween(Participant buyer, Participant seller, string stockId)
        {
            double rate = Tariff(buyer, stockId);
            double discount = TradeDiscounts(buyer, seller).Tariff;
            return discount > 0.0 ? rate * (1.0 - discount) : rate;
        }

        public bool IsHighTariff(Participant buyer, Participant seller, string stockId)
        {
            return TariffBetween(buyer, seller, stockId) >= Rules.Relations.Tuning.HighTariff;
        }

        public bool IsCut(Participant first, Participant second)
        {
            return (first.HasSanctions && first.Lever(_sanctionKeys[second.CountryId]) > Active)
                || (second.HasSanctions && second.Lever(_sanctionKeys[first.CountryId]) > Active);
        }

        public double ReserveSetting(Participant who, string stockId)
        {
            return who.Lever(_reserveKeys[stockId]);
        }

        public double Target(Participant who, string stockId, double demand)
        {
            return ReserveLevel.Months(Rules.Reserve, ReserveSetting(who, stockId)) * demand;
        }

        public bool IsCheap(string stockId, double price)
        {
            return price <= Money.Prices[stockId] * Rules.Reserve.CheapBelow;
        }

        protected override void Rewire(ForkMap map)
        {
            _sanctionKeys = map.Copy(_sanctionKeys);
            _affinities = map.Copy(_affinities);
            Links = map.Fork(Links);
            Demand = map.Fork(Demand);
            Books = map.CopyEach(Books, map.Fork);
            Flows = map.Fork(Flows);
            Diplomacy = map.Fork(Diplomacy);
        }

        private (double Link, double Tariff) TradeDiscounts(Participant first, Participant second)
        {
            if (Diplomacy == null)
            {
                return (0.0, 0.0);
            }

            bool hasPact = Diplomacy.HasTradePact(first.CountryId, second.CountryId);
            double pactLink = hasPact ? Diplomacy.Rules.TradePactLinkDiscount : 0.0;
            double pactTariff = hasPact ? Diplomacy.Rules.TradePactTariffDiscount : 0.0;
            var org = Diplomacy.Organizations.BestTradeDiscounts(first.CountryId, second.CountryId);
            double link = Math.Clamp(Math.Max(pactLink, org.LinkDiscount), 0.0, 1.0);
            double tariff = Math.Clamp(Math.Max(pactTariff, org.TariffDiscount), 0.0, 1.0);
            return (link, tariff);
        }

        private double Affinity(Participant first, Participant second)
        {
            bool ordered = string.CompareOrdinal(first.CountryId, second.CountryId) <= 0;
            Participant low = ordered ? first : second;
            Participant high = ordered ? second : first;
            var key = (low.CountryId, high.CountryId);
            if (_affinities.TryGetValue(key, out Affinity cached))
            {
                bool same = ReferenceEquals(cached.Item1, low.Identity) && ReferenceEquals(cached.Item2, high.Identity);
                if (same)
                {
                    return cached.Item3;
                }
            }

            double value = low.Identity.Relatedness(high.Identity, low.CountryId, high.CountryId);
            _affinities[key] = (low.Identity, high.Identity, value);
            return value;
        }
    }
}
