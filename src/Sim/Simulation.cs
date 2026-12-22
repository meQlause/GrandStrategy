using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Trade;
using Offers = System.Collections.Generic.IReadOnlyList<GS.Core.PactOffer>;
using Profile = GS.Sim.ProvinceProfileReading;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;

namespace GS.Sim
{
    public sealed class Simulation
    {
        private readonly ContentSet _content;
        private readonly List<CountryRun> _runs;
        private readonly ModelSet _models;
        private readonly ActorStep _actors;
        private readonly MarketStep _market;
        private readonly MigrationStep _migration;
        private readonly MigrationReader _flows = new MigrationReader();
        private readonly HistoryBook _history;
        private readonly ScoringRules _scoring;
        private readonly EventDesk? _events;
        private readonly HarvestWeather _weather;
        private readonly RankingBook _rankings;
        private readonly SecessionStep _secession;
        private readonly PlayerDesk _player;
        private long _week;
        private bool _hasPublishedStart;

        public Simulation(ContentSet content, long seed, Sources? sources = null, EventCatalog? catalog = null)
        {
            _content = content ?? throw new ArgumentNullException(nameof(content));
            Seed = seed;
            WorldRules world = _content.World;
            var random = new SeededRandom(seed);
            _models = ModelSet.Build(_content, seed);
            _market = new MarketStep(_models, new List<Participant>());
            _migration = new MigrationStep(world.Population, _content.Identity);
            _scoring = world.Politics.Actors.Scoring;
            var engine = new ForecastDecider(_scoring, world.Politics.Actors.Policy.Packages);
            _actors = new ActorStep(_models, random, seed, id => sources?.Invoke(id) ?? engine);
            _weather = new HarvestWeather(world.Weather, random);
            _runs = _models.Countries.Select(NewRun).ToList();
            _history = new HistoryBook(_scoring.Forecast.Scale.History, _content);
            _events = catalog == null ? null : new EventDesk(_models, _actors.Decisions, catalog, seed);
            _rankings = new RankingBook(_content.Rankings);
            _secession = new SecessionStep(_models, seed, RegisterCountry, _actors.ResetForRevival);
            _player = new PlayerDesk(_models, _actors, () => _week, _rankings);
        }

        public event EventHandler<YearSnapshotEventArgs>? YearCompleted;

        public IReadOnlyList<StockDefinition> Stocks => _content.Stocks;
        public PopulationRules Population => _content.World.Population;
        public double ProvinceChronicleShare => _content.ProvinceFocus?.Life.ChronicleShare ?? 1.0;
        public SocietyRules SocietyRules => _content.World.Politics.Society.Rules;
        public FinanceRules FinanceRules => _models.Finance.Rules;
        public TradeRules TradeRules => _content.World.Economy.Trade;
        public RelationBook Relations => _models.Trade.Relations;
        public HistoryRules HistoryRules => _scoring.Forecast.Scale.History;
        public Ranges LeverRanges => _player.LeverRanges();
        public IReadOnlyList<Country> Countries => _models.Countries;
        public IReadOnlyList<DominanceEra> DominanceEras => _rankings.Eras();
        public IReadOnlyList<LegacyScore> LegacyScores => _rankings.Legacy();
        public IReadOnlyDictionary<string, PowerRanking> LatestRankings => _rankings.Latest;
        public ClimateReading Climate => _models.Climate.Read();
        public ClimateRules ClimateRules => _content.Climate;
        public AiRules AiRules => _content.AiRules;
        public PlayerDesk Player => _player;
        public long Seed { get; }
        public long CurrentWeek => _week;
        public string? PlayerCountryId => _player.PlayerCountryId;
        private ProvinceEconomy? Focus => _models.Focus;

        public CauseReport Explain(string id, string topic) =>
            RankingBook.IsTopic(topic) ? _rankings.Explain(id) : CausalExplainer.Explain(_models, _actors, id, topic);

        public double ReadProvinceDamage(string id, string stockId) => _models.War.Damage.Read(id, stockId);

        public string? ReadProvinceFocus(string provinceId) => Focus?.Read(provinceId);

        public double ReadProvinceCapacity(string id, string recipe) => Focus?.Contribution(id, recipe) ?? 0.0;

        public string ReadProvinceIntegration(string id) => Focus?.Life.Integration.ReadPolicy(id) ?? string.Empty;

        public Profile? ReadProvinceProfile(string id) => Focus?.Life.Integration.ReadProfile(id);

        public IEnumerable<StatSample> History(string countryId, string stockId) => _history.Read(countryId, stockId);

        public Offers PendingDiplomacyOffers(string id) => _models.Diplomacy.PendingOffers(id);

        public void SetPlayerCountry(string? countryId) => _player.SetPlayer(countryId);

        public bool SetProvinceFocus(string id, string prov, string focus) => _player.SetFocus(id, prov, focus);

        public bool SetProvinceIntegration(string id, string prov, string pol) => _player.SetIntegration(id, prov, pol);

        public bool ProposeDiplomacy(string id, DiplomacyMove move) => _player.ProposeDiplomacy(id, move);

        public bool RespondDiplomacyOffer(string id, bool accept) => _player.RespondDiplomacy(id, accept);

        public bool ChooseResearchDirection(string id, string branch, int tier, string dir) =>
            _player.ChooseResearch(id, branch, tier, dir);

        public void Run(int years) => RunWeeks((long)years * TickScheduler.WeeksPerYear);

        public void RunWeeks(long weeks)
        {
            if (!_hasPublishedStart)
            {
                Publish(TickScheduler.StartYear, Array.Empty<string>(), _models.LiveCountries());
                _hasPublishedStart = true;
            }

            for (long endWeek = _week + weeks; _week < endWeek; _week++)
            {
                TickInfo info = TickScheduler.Resolve(_week);
                if (info.Fires(TickTier.Monthly))
                {
                    SettleMonth();
                }

                _events?.Week(_week, info.Year, _models.Research);
                CountryRun.StepAll(_runs, _models, info);
                _models.War.Tick(info, 1.0);
                _history.Record(_week);
                _player.Hud.Record(info);
                TickInfo next = TickScheduler.Resolve(_week + 1);
                if (next.Fires(TickTier.Yearly))
                {
                    CloseYear(next.Year);
                }
            }
        }

        internal IReadOnlyList<PlayerCommand> RecordedCommands() => _player.RecordedCommands();

        internal IEnumerable<string> ActiveCountryIds() => _models.LiveCountries().Select(item => item.CountryId);

        private void CloseYear(int year)
        {
            CountryRun.StepAll(_runs, _models, null);
            List<Country> live = _models.LiveCountries();
            _flows.Flows = MigrationNodes.Run(live, _models, _migration);
            _models.Focus?.ReviewYear(year, _models.LiveCountries, _models.Research);
            _models.Focus?.AdvanceLife(live);
            var secessions = _secession.Step(year);
            live = secessions.Count > 0 ? _models.LiveCountries() : live;
            live.ForEach(_market.Trim);
            _market.CloseYear();
            _models.War.CloseYear();
            _models.Climate.CloseYear(live, _models);
            _models.Depletion.CloseYear(live);
            _models.Diplomacy.CloseYear(year, _models, _rankings.Latest);
            _actors.Run(year);
            Publish(year, secessions, live);
        }

        private void SettleMonth()
        {
            List<Country> live = _models.LiveCountries();
            _market.Settle(live);
            _models.Depletion.AdvanceMonth(live);
            _models.Focus?.AdvanceMonth(live);
            if (_models.Research != null)
            {
                _models.Research.UpdateBrainDrain(live, _models);
                _models.Research.Month(live, _models.Finance, _content.AiRules);
                _models.War.SetTech(_models.Research.Powers());
            }
        }

        private CountryRun NewRun(Country country) =>
            new CountryRun(country, _models, _actors.Desk(country.CountryId), _weather);

        private void RegisterCountry(Country created, string parentId, SecessionRules rules)
        {
            _models.RegisterChild(created, parentId, rules);
            _actors.Register(created);
            _history.Register(created);
            _events?.Register(created.CountryId);
            _runs.Add(NewRun(created));
        }

        private void Publish(int year, IReadOnlyList<string> secessions, List<Country> live)
        {
            var events = _events?.Drain() ?? new List<EventRecord>();
            Readers readers = new Readers(_models, _actors, _market, _flows).WithEvents(events, secessions);
            _rankings.Update(year, live, readers);
            readers.DiplomacyEvents = _models.Diplomacy.FinishYear(year, _rankings.Latest, _models.Trade.Relations);
            YearCompleted?.Invoke(this, SnapshotBuilder.Build(year, _content, readers, live));
        }
    }
}
