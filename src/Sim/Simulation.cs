using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Trade;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;

namespace GS.Sim
{
    public sealed partial class Simulation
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
        private readonly CollapseStep _collapse;
        private readonly PlayerDesk _player;
        private readonly ChartBook _charts = new ChartBook();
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
            _collapse = new CollapseStep(_models, _secession.Breakaway);
            _secession.IsCollapsing = _collapse.IsCollapsing;
            _actors.IsCollapsing = _collapse.IsCollapsing;
            _player = new PlayerDesk(_models, _actors, () => _week, _rankings);
            _player.Choices.IsCollapsing = _collapse.IsCollapsing;
            HoldPlayerEvents();
        }

        public event EventHandler<YearSnapshotEventArgs>? YearCompleted;

        public PlayerChoices Choices => _player.Choices;

        public void SetPlayerCountry(string? countryId) => _player.SetPlayer(countryId);

        public bool SetProvinceFocus(string id, string prov, string focus) => _player.SetFocus(id, prov, focus);

        public bool SetProvinceIntegration(string id, string prov, string pol) => _player.SetIntegration(id, prov, pol);

        public bool ProposeDiplomacy(string id, DiplomacyMove move) => _player.ProposeDiplomacy(id, move);

        public bool RespondDiplomacyOffer(string id, bool accept) => _player.RespondDiplomacy(id, accept);

        public bool ChooseResearchDirection(string id, string branch, int tier, string dir) =>
            _player.ChooseResearch(id, branch, tier, dir);

        public void StopWhen(CancellationToken token) => _models.Threads.CancellationToken = token;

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
                _models.Threads.CancellationToken.ThrowIfCancellationRequested();
                TickInfo info = TickScheduler.Resolve(_week);
                if (info.Fires(TickTier.Monthly))
                {
                    SettleMonth();
                }

                _events?.Week(_week, info.Year, _models.Research);
                CountryRun.StepAll(_runs, _models, info);
                _models.War.Tick(info, 1.0);
                _collapse.Tick(info);
                _history.Record(_week);
                _charts.RecordWeek(_week, _models);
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
            var secessions = _collapse.Drain().Concat(_secession.Step(year)).ToList();
            live = secessions.Count > 0 ? _models.LiveCountries() : live;
            live.ForEach(_market.Trim);
            _market.CloseYear();
            _models.War.CloseYear();
            _models.Climate.CloseYear(live, _models);
            _models.Growth.CloseYear(live, _models);
            _models.Land.CloseYear(live, _models);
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

        private void HoldPlayerEvents()
        {
            if (_events != null)
            {
                _events.IsHeld = id => _player.PlayerCountryId == id && _player.Choices.HoldsEvents;
                _player.Choices.Events = _events;
            }
        }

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
            YearSnapshotEventArgs args = SnapshotBuilder.Build(year, _content, readers, live);
            _charts.RecordYear(args, live, _models);
            YearCompleted?.Invoke(this, args);
        }
    }
}
