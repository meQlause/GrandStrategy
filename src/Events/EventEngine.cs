using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Events
{
    public sealed class EventEngine : Forkable
    {
        private readonly EventCatalog _catalog;
        private readonly long _seed;
        private EffectLedger _ledger = new EffectLedger();
        private CooldownBook _cooldowns = new CooldownBook();
        private EventResolver _resolver;
        private List<EventInstance> _pending = new List<EventInstance>();
        private List<DueFollowUp> _due = new List<DueFollowUp>();

        public EventEngine(EventCatalog catalog, long seed)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _seed = seed;
            _resolver = new EventResolver(catalog.Tuning, _ledger);
        }

        public IReadOnlyList<EventInstance> Pending => _pending;

        public static ChoiceGrant Preview(EventInstance instance, EventChoice choice)
        {
            _ = instance ?? throw new ArgumentNullException(nameof(instance));
            _ = choice ?? throw new ArgumentNullException(nameof(choice));
            return EventResolver.Preview(instance, choice);
        }

        public IReadOnlyList<EventInstance> Spawn(IEventState state, long tick)
        {
            _ = state ?? throw new ArgumentNullException(nameof(state));
            var raised = new List<EventInstance>();
            foreach (DueFollowUp due in TakeDue(tick))
            {
                EventDefinition definition = _catalog.Get(due.EventId);
                if (!HasPending(definition, due.ScopeId))
                {
                    raised.Add(Open(definition, due.ScopeId, tick));
                }
            }

            raised.AddRange(SpawnTriggered(state, tick));
            return raised;
        }

        public EventResolution Choose(string instanceId, string choiceId, long tick)
        {
            EventInstance instance =
                _pending.FirstOrDefault(item => item.InstanceId == instanceId)
                ?? throw new ArgumentException("no pending event '" + instanceId + "'", nameof(instanceId));
            EventChoice choice =
                instance.Definition.Choices.FirstOrDefault(item => item.ChoiceId == choiceId)
                ?? throw new ArgumentException("no choice '" + choiceId + "'", nameof(choiceId));
            _pending.Remove(instance);
            FollowUp? next = choice.Outcome.FollowUp;
            if (next != null)
            {
                _due.Add(new DueFollowUp(tick + next.Delay, next.EventId, instance.ScopeId));
            }

            ChoiceGrant grant = _resolver.Apply(instance, choice, tick);
            return new EventResolution(instance, grant.Stocks).WithStockRatios(grant.StockRatios);
        }

        public void Dismiss(string instanceId)
        {
            _pending.RemoveAll(item => item.InstanceId == instanceId);
        }

        public IReadOnlyList<Modifier> ModifiersFor(string scopeId, long tick)
        {
            return _ledger.For(scopeId, tick);
        }

        public void Expire(long tick)
        {
            _ledger.Expire(tick);
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _ledger = forks.Fork(_ledger);
            _cooldowns = forks.Fork(_cooldowns);
            _resolver = forks.Fork(_resolver);
            _pending = forks.Copy(_pending, list => list.ToList());
            _due = forks.Copy(_due, list => list.ToList());
        }

        private List<DueFollowUp> TakeDue(long tick)
        {
            List<DueFollowUp> ready = _due.Where(due => due.Tick <= tick).ToList();
            _due.RemoveAll(due => due.Tick <= tick);
            return ready;
        }

        private List<EventInstance> SpawnTriggered(IEventState state, long tick)
        {
            var raised = new List<EventInstance>();
            foreach (EventDefinition definition in _catalog.Definitions)
            {
                IOrderedEnumerable<string> scopes = state
                    .ScopeIds(definition.Scope)
                    .OrderBy(id => id, StringComparer.Ordinal);
                foreach (string scopeId in scopes.Where(id => CanSpawn(definition, state, id, tick)))
                {
                    raised.Add(Open(definition, scopeId, tick));
                }
            }

            return raised;
        }

        private bool CanSpawn(EventDefinition definition, IEventState state, string scopeId, long tick)
        {
            bool isCooling = _cooldowns.IsCooling(definition.Family, scopeId, tick, definition.Trigger.Cooldown);
            bool isFull = _pending.Count(item => item.ScopeId == scopeId) >= _catalog.Tuning.MaxPending;
            if (isCooling || isFull || HasPending(definition, scopeId) || !Rolls(definition, scopeId, tick))
            {
                return false;
            }

            return definition.Trigger.Holds(state, scopeId);
        }

        private bool Rolls(EventDefinition definition, string scopeId, long tick)
        {
            SeededRandom random = EventInstancer.Stream(_seed, definition.EventId, scopeId, tick);
            return random.NextDouble() < definition.Trigger.Weight;
        }

        private bool HasPending(EventDefinition definition, string scopeId)
        {
            return _pending.Any(item => item.ScopeId == scopeId && item.Definition.EventId == definition.EventId);
        }

        private EventInstance Open(EventDefinition definition, string scopeId, long tick)
        {
            EventInstance instance = EventInstancer.Open(definition, scopeId, tick, _seed);
            _pending.Add(instance);
            _cooldowns.Mark(definition.Family, scopeId, tick);
            return instance;
        }
    }
}
