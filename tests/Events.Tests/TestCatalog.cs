using System.Collections.Generic;
using System.Linq;
using GS.Events;

namespace GS.Tests.Events
{
    internal static class TestCatalog
    {
        public const string Metric = "heat";

        public static readonly string[] Pool = { "alpha", "beta", "gamma" };

        public static EventTuning Tuning(int maxPending)
        {
            var durations = new[]
            {
                new DurationClass("short", DurationShape.Fixed, 10),
                new DurationClass("fade", DurationShape.Fading, 10),
                new DurationClass("forever", DurationShape.Permanent, 0),
            };
            return new EventTuning(durations.ToDictionary(item => item.DurationId), maxPending);
        }

        public static EventChoice Choice(string id, string duration, FollowUp? next)
        {
            var effects = new List<EffectSpec> { new EffectSpec("farm", 1.5, 2.0, duration) };
            var stock = new Dictionary<string, double> { { "money", -10.0 } };
            return new EventChoice(id, id, new EventOutcome(effects, stock, next));
        }

        public static EventDefinition Event(string id, EventScope scope, double weight, long cooldown)
        {
            return Build(id, scope, new EventTrigger(Above(1.0), weight, cooldown), null);
        }

        public static EventDefinition Procedural(string id, double weight)
        {
            var spec = new ProceduralSpec(Pool, 0.5, 2.0);
            return Build(id, EventScope.Province, new EventTrigger(Above(1.0), weight, 0), spec);
        }

        public static EventDefinition Chained(string id, string nextId, long delay)
        {
            var choices = new List<EventChoice>
            {
                Choice("go", "short", new FollowUp(nextId, delay)),
                Choice("stay", "short", null),
            };
            var header = new EventHeader(id, id, EventScope.Country);
            return new EventDefinition(header, new EventTrigger(Above(1.0), 1.0, 0), choices, null);
        }

        public static EventCatalog Make(int maxPending, params EventDefinition[] definitions)
        {
            return new EventCatalog(Tuning(maxPending), definitions);
        }

        private static EventDefinition Build(string id, EventScope scope, EventTrigger trigger, ProceduralSpec? spec)
        {
            var choices = new List<EventChoice> { Choice("a", "short", null), Choice("b", "fade", null) };
            return new EventDefinition(new EventHeader(id, id, scope), trigger, choices, spec);
        }

        private static List<EventCondition> Above(double value)
        {
            return new List<EventCondition> { new EventCondition(Metric, true, value) };
        }
    }
}
