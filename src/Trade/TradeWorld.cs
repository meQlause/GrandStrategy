using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    public sealed class TradeWorld
    {
        private readonly TradeSetup _setup;
        private readonly Dictionary<string, double> _prices;
        private readonly Dictionary<string, TradeBooks> _month;
        private readonly Dictionary<string, TradeBooks> _year;
        private readonly Dictionary<string, TradeBooks> _last;
        private readonly MarketContext _context;
        private readonly StockMarket _market;
        private readonly ExchangeMarket _exchange;
        private readonly ReadingBuilder _reading;
        private readonly bool _trackHistory;
        private readonly PartnerBook _partners;
        private bool _isNewYear = true;

        public TradeWorld(TradeSetup setup, IReadOnlyList<Country> countries, DiplomacyBook? diplomacy = null)
        {
            _setup = setup ?? throw new ArgumentNullException(nameof(setup));
            IReadOnlyList<Country> members = countries ?? throw new ArgumentNullException(nameof(countries));
            var links = new LinkMap(members, _setup.Rules.Relations);
            var demand = new DemandBasis(_setup.Population, _setup.Recipes, members);
            _prices = _setup.Rules.Tradable.ToDictionary(id => id, id => _setup.Money.Prices[id]);
            _month = members.ToDictionary(item => item.CountryId, item => new TradeBooks());
            _year = members.ToDictionary(item => item.CountryId, item => new TradeBooks());
            _last = members.ToDictionary(item => item.CountryId, item => new TradeBooks());
            _context = new MarketContext(_setup, links, demand, _month) { Diplomacy = diplomacy };
            _market = new StockMarket(_context);
            _exchange = new ExchangeMarket(_context);
            _reading = new ReadingBuilder(_context, _prices);
            _trackHistory = true;
            _partners = new PartnerBook();
        }

        private TradeWorld(TradeWorld source)
        {
            _setup = source._setup;
            _prices = new Dictionary<string, double>(source._prices);
            _month = source._month.ToDictionary(item => item.Key, item => new TradeBooks());
            _year = source._year.ToDictionary(item => item.Key, item => new TradeBooks());
            _last = source._last.ToDictionary(item => item.Key, item => item.Value.Copy());
            LinkMap links = source._context.Links.Fork();
            DiplomacyBook? diplomacy = source._context.Diplomacy?.Clone();
            _context = new MarketContext(_setup, links, source._context.Demand, _month) { Diplomacy = diplomacy };
            _market = new StockMarket(_context);
            _exchange = source._exchange.Fork(_context);
            _reading = new ReadingBuilder(_context, _prices);
            _trackHistory = true;
            _partners = source._partners.Clone();
        }

        private TradeWorld(TradeWorld source, IReadOnlyList<string> activeIds)
        {
            _setup = source._setup;
            _prices = new Dictionary<string, double>(source._prices);
            _month = activeIds.ToDictionary(id => id, id => new TradeBooks());
            _year = activeIds.ToDictionary(id => id, id => new TradeBooks());
            _last = activeIds.ToDictionary(id => id, id => new TradeBooks());
            LinkMap links = source._context.Links.ForkForForecast(activeIds);
            DiplomacyBook? diplomacy = source._context.Diplomacy?.ForkForForecast(new HashSet<string>(activeIds));
            _context = new MarketContext(_setup, links, source._context.Demand, _month) { Diplomacy = diplomacy };
            _market = new StockMarket(_context);
            _exchange = source._exchange.Fork(_context);
            _reading = new ReadingBuilder(_context, _prices);
            _trackHistory = false;
            _partners = new PartnerBook();
        }

        public IReadOnlyDictionary<string, double> WorldPrices => _prices;

        public RelationBook Relations => _context.Links.Relations;

        public DiplomacyBook? Diplomacy => _context.Diplomacy;

        public void SetDiplomacy(DiplomacyBook? diplomacy) => _context.Diplomacy = diplomacy;

        public IReadOnlyList<string> TopPartners(string countryId, int count) => _partners.Top(countryId, count);

        public IReadOnlyList<(string Country, double Share)> PartnerShares(string countryId, int count) =>
            _partners.Shares(countryId, count);

        public double ContagionExposure(string countryId, Func<string, bool> isInCrisis)
        {
            Func<string, bool> check = isInCrisis ?? throw new ArgumentNullException(nameof(isInCrisis));
            return _partners.Exposure(countryId, check);
        }

        public double LinkCost(string from, string target) => _context.Links.Distance(from, target, _setup.Rules.Links);

        public TradeWorld Fork() => new TradeWorld(this);

        public TradeWorld ForkForForecast(IReadOnlyList<string> activeIds) => new TradeWorld(this, activeIds);

        public void Register(Country country, TerritoryMap map)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            TerritoryMap checkedMap = map ?? throw new ArgumentNullException(nameof(map));
            string id = checkedCountry.CountryId;
            if (!_month.ContainsKey(id))
            {
                _month[id] = new TradeBooks();
                _year[id] = new TradeBooks();
                _last[id] = new TradeBooks();
            }

            _context.Register(id);
            _context.Demand.Register(checkedCountry, _setup.Recipes);
            _context.Links.Register(checkedCountry, checkedMap);
        }

        public double Customs(string countryId) => _month[countryId].Customs;

        public void Settle(IReadOnlyList<Participant> all)
        {
            IReadOnlyList<Participant> members = all ?? throw new ArgumentNullException(nameof(all));
            foreach (TradeBooks books in _month.Values)
            {
                books.Clear();
            }

            _context.Flows.Clear();
            _market.BeginSettlement();

            WorldPriceRule rule = _setup.Rules.Prices.World;
            foreach (string stockId in _setup.Rules.Tradable)
            {
                double pressure = _market.Clear(stockId, _prices[stockId], members);
                _prices[stockId] = PriceMove.World(rule, _prices[stockId], _setup.Money.Prices[stockId], pressure);
            }

            _exchange.Settle(members, _trackHistory && _isNewYear);
            _isNewYear = false;
            new RelationUpdate(_context).Apply(members);
            if (_trackHistory)
            {
                foreach (KeyValuePair<string, TradeBooks> item in _month)
                {
                    _year[item.Key].Add(item.Value);
                }

                _partners.Absorb(_context.Flows);
            }
        }

        public void Trim(Participant who)
        {
            Participant checkedWho = who ?? throw new ArgumentNullException(nameof(who));
            foreach (KeyValuePair<string, double> hold in _setup.Rules.Reserve.Storage)
            {
                double cap = hold.Value * _context.Demand.Monthly(checkedWho, hold.Key);
                checkedWho.Ledger.Remove(hold.Key, Math.Max(0.0, checkedWho.Ledger.Get(hold.Key) - cap));
            }
        }

        public MarketQuote Quote(Participant who) => new MarketQuote(_prices, _reading.Premiums(who));

        public void CloseYear()
        {
            if (!_trackHistory)
            {
                return;
            }

            _isNewYear = true;
            Relations.CloseYear();
            _partners.CloseYear();
            foreach (KeyValuePair<string, TradeBooks> item in _year)
            {
                _last[item.Key] = item.Value.Copy();
                item.Value.Clear();
            }
        }

        public void Respond(Participant who, Country country) => SupplyResponse.Apply(_context, who, country);

        public double Duty(string countryId) => _month[countryId].Duty;

        public double Turnover(string countryId) => _last[countryId].Turnover;

        public TradeReading Read(Participant who)
        {
            Participant checkedWho = who ?? throw new ArgumentNullException(nameof(who));
            return _reading.Read(checkedWho, _last[checkedWho.CountryId]);
        }
    }
}
