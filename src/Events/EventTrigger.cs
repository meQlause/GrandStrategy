using System.Collections.Generic;
using System.Linq;

namespace GS.Events
{
    public sealed class EventTrigger
    {
        public EventTrigger(IReadOnlyList<EventCondition> conditions, double weight, long cooldown)
        {
            Conditions = conditions;
            Weight = weight;
            Cooldown = cooldown;
        }

        public IReadOnlyList<EventCondition> Conditions { get; }

        public double Weight { get; }

        public long Cooldown { get; }

        public bool Holds(IEventState state, string scopeId)
        {
            return Conditions.All(condition => condition.Holds(state, scopeId));
        }

        public double Chance(IEventState state, string scopeId)
        {
            return Conditions.Aggregate(Weight, (chance, item) => chance * item.Severity(state, scopeId));
        }
    }
}
