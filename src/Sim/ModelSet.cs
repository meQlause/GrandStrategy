using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Society;
using GS.Trade;

namespace GS.Sim
{
    internal sealed partial class ModelSet : Forkable
    {
        private List<Country> _countries;
        private Dictionary<string, Country> _byId;

        public ModelSet(ContentSet content, SocietyModel society, FinanceModel finance, TierRunner runner)
        {
            Content = content;
            _countries = content.Countries.Select(country => new ForkMap().Fork(country)).ToList();
            _byId = _countries.ToDictionary(item => item.CountryId);
            Society = society;
            Finance = finance;
            Runner = runner;
            WorldRules world = content.World;
            Diplomacy = new DiplomacyStep(content.Diplomacy, 0);
            var baseSetup = new TradeSetup(world.Economy.Trade, world.Population, content.Recipes, finance.Rules.Money);
            TradeSetup setup = baseSetup.WithIdentity(content.Identity);
            Trade = new TradeWorld(setup, _countries, Diplomacy.Book);
            var map = new TerritoryMap(_countries);
            War = new WarStep(world.Politics.War, map, Trade.Relations, finance);
            War.Bind(_byId, world.Population.PopulationStockId);
            War.SetDiplomacy(Diplomacy);
            Climate = new ClimateStep(content.Climate);
            Growth = new GrowthStep(content.Growth);
            Land = new ProvinceLandStep(content.ProvinceLand);
            Dollars = new DollarDesk(this, content.Dollars);
            Depletion = new DepletionStep(finance.Rules.Depletion, _countries);
            Arrears = new ArrearsBook(content.Collapse);
            SyncInitialDiplomacy();
            if (content.ProvinceFocus != null)
            {
                Focus = new ProvinceEconomy(content.ProvinceFocus, War, _byId);
                ConnectFocus(Focus);
            }
        }

        private ModelSet(ModelSet source, string countryId, IReadOnlyList<string> activeIds)
        {
            Content = source.Content;
            _countries = source._countries;
            _byId = source._byId;
            Society = source.Society.Fork(countryId);
            Finance = source.Finance.Fork(countryId);
            Runner = source.Runner;
            Trade = source.Trade.ForkForForecast(activeIds);
            DiplomacyBook book =
                Trade.Diplomacy ?? source.Diplomacy.Book.ForkForForecast(new HashSet<string>(activeIds));
            Diplomacy = source.Diplomacy.ForkForForecast(book);
            War = source.War.Fork(Trade.Relations, Finance, activeIds);
            War.SetDiplomacy(Diplomacy);
            Climate = source.Climate.Fork();
            Growth = source.Growth;
            Land = source.Land;
            Dollars = source.Dollars;
            Depletion = source.Depletion.Fork(activeIds);
            Arrears = source.Arrears.Fork(countryId);
            Research = source.Research?.Fork(new[] { countryId });
            War.SetResearch(Research);
            Focus = source.Focus?.Fork(War, activeIds);
            if (Focus != null)
            {
                ConnectFocus(Focus);
            }
        }

        public ContentSet Content { get; }

        public ParallelOptions Threads { get; private set; } = SpareThreads();

        public IReadOnlyList<Country> Countries => _countries;

        public IReadOnlyDictionary<string, Country> ById => _byId;

        public SocietyModel Society { get; private set; }

        public FinanceModel Finance { get; private set; }

        public TierRunner Runner { get; private set; }

        public TradeWorld Trade { get; private set; }

        public DiplomacyStep Diplomacy { get; private set; }

        public WarStep War { get; private set; }

        public ClimateStep Climate { get; private set; }

        public DepletionStep Depletion { get; private set; }

        public ArrearsBook Arrears { get; private set; }

        public GrowthStep Growth { get; private set; }

        public ProvinceLandStep Land { get; private set; }

        public DollarDesk Dollars { get; private set; }

        public ProvinceEconomy? Focus { get; private set; }

        public ResearchStep? Research { get; internal set; }

        public static ModelSet Build(ContentSet content, long seed)
        {
            WorldRules world = content.World;
            string popId = world.Population.PopulationStockId;
            var society = new SocietyModel(world.Politics.Society, popId, content.Identity);
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            models.SeedDiplomacy(seed);
            var ids = models.Countries.Select(item => item.CountryId);
            models.Research = content.Research == null ? null : new ResearchStep(content.Research, ids, seed);
            models.War.SetResearch(models.Research);
            models.Growth.Begin(models.Countries, models);
            models.Land.CloseYear(models.Countries, models);
            return models;
        }

        public void Register(Country country)
        {
            if (_byId.ContainsKey(country.CountryId))
            {
                return;
            }

            _countries.Add(country);
            _byId[country.CountryId] = country;
            Runner.Register(country);
            Trade.Register(country, War.Map);
            Depletion.Register(country);
        }

        public void RegisterChild(Country created, string parentId, SecessionRules rules)
        {
            SocialProfile profile = Society.ProfileOf(parentId);
            var child = new SocialProfile(profile.Direction, rules.InitialStability, profile.Shares);
            Society.Register(created.CountryId, child);
            Finance.Register(created.CountryId, Finance.Policy(parentId).WithDebt(0.0));
            Research?.Register(created.CountryId, parentId, rules.ResearchInherit);
            Register(created);
        }

        public ModelSet Fork(string countryId, IReadOnlyList<string> activeIds)
        {
            return new ModelSet(this, countryId, activeIds);
        }

        public void SeedDiplomacy(long seed)
        {
            Diplomacy = new DiplomacyStep(Content.Diplomacy, seed);
            Trade.SetDiplomacy(Diplomacy.Book);
            War.SetDiplomacy(Diplomacy);
            SyncInitialDiplomacy();
        }

        public bool IsLive(string countryId)
        {
            return ById.TryGetValue(countryId, out Country? country)
                && (country.Provinces.Count == 0 || War.Map.Holds(countryId));
        }

        public List<Country> LiveCountries()
        {
            return _countries.Where(item => IsLive(item.CountryId)).ToList();
        }

        private void ConnectFocus(ProvinceEconomy focus)
        {
            War.SetProvinceFocus(focus.Rules, focus.Read, focus.Life.SeedSeparatism);
            War.SetProvinceLife(focus.Life);
        }

        private void SyncInitialDiplomacy()
        {
            if (!Diplomacy.Rules.Organizations.IsActive || Diplomacy.Book.Organizations.All.Count == 0)
            {
                return;
            }

            foreach (Country country in _countries)
            {
                DiplomacyWorldOps.SyncCountryModifiers(Diplomacy.Book, country);
            }
        }
    }
}
