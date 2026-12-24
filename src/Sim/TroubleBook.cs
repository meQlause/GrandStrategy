using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed class TroubleBook : Forkable
    {
        private readonly EventTuning _tuning;
        private List<TroubleReading> _active = new List<TroubleReading>();

        public TroubleBook(EventTuning tuning)
        {
            _tuning = tuning;
        }

        public IReadOnlyList<TroubleReading> Active => _active.ToList();

        public void Open(
            EventInstance instance,
            EventRecord record,
            (double Severity, IReadOnlyList<string> Countries) reach
        )
        {
            _active.Add(
                new TroubleReading(instance.InstanceId, record)
                {
                    StartWeek = instance.Draw.Tick,
                    Severity = reach.Severity,
                    CountryIds = reach.Countries,
                }
            );
        }

        public void Settle(string instanceId, EventChoice? choice, long week)
        {
            int index = _active.FindIndex(item => item.InstanceId == instanceId);
            if (index >= 0)
            {
                string choiceId = choice?.ChoiceId ?? string.Empty;
                _active[index] = _active[index].Settled(choiceId, week, week + Aftermath(choice));
            }
        }

        public void Expire(long week) => _active.RemoveAll(item => item.EndWeek <= week);

        internal static double Gravity(EventInstance instance, IEventState state)
        {
            ProceduralSpec? spec = instance.Definition.Procedural;
            if (spec != null)
            {
                return spec.MaxMagnitude > 0.0 ? Math.Min(1.0, instance.Draw.Magnitude / spec.MaxMagnitude) : 1.0;
            }

            return instance
                .Definition.Trigger.Conditions.Select(item => Excess(item, state.Read(instance.ScopeId, item.Metric)))
                .DefaultIfEmpty(1.0)
                .Max();
        }

        protected override void Rewire(ForkMap map)
        {
            _active = map.Copy(_active, list => list.ToList());
        }

        private static double Excess(EventCondition condition, double value)
        {
            double limit = Math.Abs(condition.Threshold);
            double beyond = condition.IsAbove ? value - condition.Threshold : condition.Threshold - value;
            return Math.Max(0.0, Math.Min(1.0, limit > 0.0 ? beyond / limit : beyond));
        }

        private long Aftermath(EventChoice? choice)
        {
            IEnumerable<string> harms =
                choice?.Outcome.Effects.Where(item => item.Multiplier < 1.0).Select(item => item.DurationId)
                ?? Enumerable.Empty<string>();
            List<long> spans = harms.Select(id => _tuning.Durations[id]).Where(IsPassing).Select(Ticks).ToList();
            return spans.Count > 0 ? spans.Max() : Shortest();
        }

        private long Shortest() => _tuning.Durations.Values.Where(IsPassing).Select(Ticks).DefaultIfEmpty(1).Min();

        private static bool IsPassing(DurationClass duration) => duration.Shape != DurationShape.Permanent;

        private static long Ticks(DurationClass duration) => duration.Ticks;
    }
}
