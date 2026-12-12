using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed class EventDesk
    {
        private readonly ModelSet _models;
        private readonly EventEngine _engine;
        private readonly EventReach _reach;
        private readonly EventState _state;
        private readonly DecisionDesk _decisions;
        private readonly EventEffects _effects;
        private readonly long _seed;
        private readonly int _horizonYears;
        private readonly Dictionary<string, int> _indexById;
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
            RequireReadable(catalog);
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
            foreach (EventInstance instance in _engine.Spawn(_state, week))
            {
                Handle(instance, week, year);
            }

            _effects.Refresh(week);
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
            EventChoice? picked = Pick(instance, country, year);
            if (picked == null)
            {
                _engine.Dismiss(instance.InstanceId);
            }
            else
            {
                record.ChoiceName = picked.Name;
                EventResolution result = _engine.Choose(instance.InstanceId, picked.ChoiceId, week);
                _effects.Settle(result, country, picked);
            }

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
