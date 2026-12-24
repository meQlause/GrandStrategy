using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed partial class EventDesk : Forkable
    {
        private const int HoldWeeks = 12;

        private readonly long _seed;
        private readonly int _horizonYears;
        private ModelSet _models;
        private EventEngine _engine;
        private EventReach _reach;
        private EventState _state;
        private DecisionDesk _decisions;
        private EventEffects _effects;
        private TroubleBook _troubles;
        private Dictionary<string, int> _indexById;
        private List<HeldEvent> _held = new List<HeldEvent>();
        private List<EventRecord> _records = new List<EventRecord>();

        public EventDesk(ModelSet models, DecisionDesk decisions, EventCatalog catalog, long seed)
        {
            _models = models;
            _decisions = decisions;
            _seed = seed;
            _horizonYears = catalog.Tuning.HorizonYears;
            _indexById = models
                .Countries.Select((item, index) => (item.CountryId, index))
                .ToDictionary(pair => pair.CountryId, pair => pair.index);
            _engine = new EventEngine(catalog, seed);
            _reach = new EventReach(models);
            _state = new EventState(models, _reach, catalog.Tuning);
            _effects = new EventEffects(models, _engine, _reach);
            _troubles = new TroubleBook(catalog.Tuning);
            RequireReadable(catalog);
        }

        public Func<string, bool> IsHeld { get; set; } = _ => false;

        public IReadOnlyList<PendingChoice> Pending(long week) =>
            _held.Select(held => new PendingChoice(held, week)).ToList();

        public bool Choose(string instanceId, string choiceId, long week)
        {
            HeldEvent? held = _held.FirstOrDefault(item => item.Instance.InstanceId == instanceId);
            EventChoice? choice = held?.Instance.Definition.Choices.FirstOrDefault(item => item.ChoiceId == choiceId);
            if (held == null || choice == null || !_models.IsLive(held.Record.CountryId))
            {
                return false;
            }

            _held.Remove(held);
            Settle(held.Instance, held.Record, choice, week);
            return true;
        }

        public void Register(string countryId)
        {
            _reach.Register(countryId);
            if (!_indexById.ContainsKey(countryId))
            {
                _indexById[countryId] = _indexById.Count;
            }
        }

        public IReadOnlyList<EventRecord> Drain()
        {
            IReadOnlyList<EventRecord> drained = _records;
            _records = new List<EventRecord>();
            return drained;
        }

        public void Week(long week, int year, ResearchStep? research)
        {
            _state.Begin(research);
            _engine.Expire(week);
            _troubles.Expire(week);
            CloseOverdue(week, year);
            foreach (EventInstance instance in _engine.Spawn(_state, week))
            {
                Handle(instance, week, year);
            }

            _effects.Refresh(week);
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _engine = map.Fork(_engine);
            _reach = map.Fork(_reach);
            _state = map.Fork(_state);
            _decisions = map.Fork(_decisions);
            _effects = map.Fork(_effects);
            _troubles = map.Fork(_troubles);
            _indexById = map.Copy(_indexById);
            _held = map.Copy(_held, list => list.ConvertAll(item => map.Fork(item)));
            _records = map.Copy(_records, list => list.ConvertAll(item => map.Fork(item)));
        }

        private static Candidate Option(EventInstance instance, EventChoice choice)
        {
            var label = new CandidateLabel(CandidateKind.Event, choice.ChoiceId, 0.0, new List<LeverMove>());
            var edit = new PolicyEdit(new Dictionary<string, int>(), null, null, EventEngine.Preview(instance, choice));
            return new Candidate(label, edit, 0.0, 0);
        }

        private void RequireReadable(EventCatalog catalog)
        {
            var metrics = catalog.Definitions.SelectMany(item => item.Trigger.Conditions).Select(item => item.Metric);
            string? missing = metrics.FirstOrDefault(name => !_state.Supports(name));
            if (missing != null)
            {
                throw new InvalidDataException("events metric '" + missing + "' has no source in the simulation");
            }
        }

        private void Handle(EventInstance instance, long week, int year)
        {
            string chooser = _reach.Chooser(instance.ScopeId);
            if (!_models.IsLive(chooser))
            {
                _engine.Dismiss(instance.InstanceId);
                return;
            }

            Country country = _models.ById[chooser];
            var record = new EventRecord(chooser, instance.ScopeId, instance.Definition.EventId, instance.Draw.Label);
            Note(instance, record);
            if (IsHeld(chooser) && instance.Definition.Choices.Count > 0)
            {
                _held.Add(new HeldEvent(instance, record, week + HoldWeeks));
                return;
            }

            Settle(instance, record, Pick(instance, country, year), week);
        }

        private void CloseOverdue(long week, int year)
        {
            foreach (HeldEvent held in _held.Where(item => item.Deadline <= week).ToList())
            {
                _held.Remove(held);
                Country country = _models.ById[held.Record.CountryId];
                EventChoice? picked = _models.IsLive(country.CountryId) ? Pick(held.Instance, country, year) : null;
                Settle(held.Instance, held.Record, picked, week);
            }
        }

        private void Settle(EventInstance instance, EventRecord record, EventChoice? picked, long week)
        {
            if (picked == null)
            {
                _engine.Dismiss(instance.InstanceId);
            }
            else
            {
                record.ChoiceName = picked.Name;
                EventResolution result = _engine.Choose(instance.InstanceId, picked.ChoiceId, week);
                _effects.Settle(result, _models.ById[record.CountryId], picked);
            }

            _troubles.Settle(instance.InstanceId, picked, week);
            _records.Add(record);
        }

        private EventChoice? Pick(EventInstance instance, Country country, int year)
        {
            if (instance.Definition.Choices.Count == 0)
            {
                return null;
            }

            var options = new List<Candidate> { Candidate.Keep };
            options.AddRange(instance.Definition.Choices.Select(choice => Option(instance, choice)));
            var key = new StreamKey(_seed, year, _indexById[country.CountryId]);
            ForecastPlan basis = ForecastPlans.For(_models, country, key);
            var plan = new ForecastPlan(key, _horizonYears, basis.Partners);
            Verdict? verdict = _decisions.DecideForced(country, options, plan);
            string? chosen = verdict?.Chosen.Label.Subject;
            return instance.Definition.Choices.FirstOrDefault(choice => choice.ChoiceId == chosen);
        }
    }
}
