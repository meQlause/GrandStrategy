using System.Collections.Generic;
using GS.Events;

namespace GS.Tests.Sim
{
    internal static class EventFixtures
    {
        public static EventCatalog Catalog(string metric, double weight, long cooldown)
        {
            var short10 = new DurationClass("short", DurationShape.Fixed, 10);
            var tuning = new EventTuning(new Dictionary<string, DurationClass> { { "short", short10 } }, 2);
            var effects = new List<EffectSpec> { new EffectSpec("pabrik", 0.5, 0.0, "short") };
            var boost = new Dictionary<string, double> { { "pangan", 500000.0 } };
            var none = new Dictionary<string, double>();
            var choices = new List<EventChoice>
            {
                new EventChoice("boost", "Boost", new EventOutcome(effects, boost, null)),
                new EventChoice("idle", "Idle", new EventOutcome(new List<EffectSpec>(), none, null)),
            };
            var conditions = new List<EventCondition> { new EventCondition(metric, true, 0.0) };
            var header = new EventHeader("probe", "probe", EventScope.Country);
            var trigger = new EventTrigger(conditions, weight, cooldown);
            var definition = new EventDefinition(header, trigger, choices, null);
            return new EventCatalog(tuning, new List<EventDefinition> { definition });
        }

        public static EventCatalog CostlyCatalog(string metric, double weight, long cooldown)
        {
            var short10 = new DurationClass("short", DurationShape.Fixed, 10);
            var tuning = new EventTuning(new Dictionary<string, DurationClass> { { "short", short10 } }, 2);
            var heavyEffects = new List<EffectSpec> { new EffectSpec("pabrik", 0.6, 0.0, "short") };
            var lightEffects = new List<EffectSpec> { new EffectSpec("pabrik", 0.95, 0.0, "short") };
            var none = new Dictionary<string, double>();
            var choices = new List<EventChoice>
            {
                new EventChoice("berat", "Berat", new EventOutcome(heavyEffects, none, null)),
                new EventChoice("ringan", "Ringan", new EventOutcome(lightEffects, none, null)),
            };
            var conditions = new List<EventCondition> { new EventCondition(metric, true, 0.0) };
            var header = new EventHeader("costly", "costly", EventScope.Country);
            var trigger = new EventTrigger(conditions, weight, cooldown);
            var definition = new EventDefinition(header, trigger, choices, null);
            return new EventCatalog(tuning, new List<EventDefinition> { definition });
        }
    }
}
