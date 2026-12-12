using GS.Core;

namespace GS.Events
{
    internal static class EventInstancer
    {
        public static EventInstance Open(EventDefinition definition, string scopeId, long tick, long seed)
        {
            string id = definition.EventId + "@" + scopeId + "#" + tick;
            return new EventInstance(id, definition, scopeId, Draw(definition, scopeId, tick, seed));
        }

        public static SeededRandom Stream(long seed, string eventId, string scopeId, long tick)
        {
            return SeededRandom.Split(seed, StableKey.Hash(eventId), StableKey.Hash(scopeId), tick);
        }

        private static EventDraw Draw(EventDefinition definition, string scopeId, long tick, long seed)
        {
            ProceduralSpec? spec = definition.Procedural;
            if (spec == null)
            {
                return new EventDraw(definition.EventId, 1.0, tick);
            }

            SeededRandom random = Stream(seed, definition.EventId + "/draw", scopeId, tick);
            int index = (int)(random.NextDouble() * spec.Names.Count);
            return new EventDraw(spec.Names[index], random.NextRange(spec.MinMagnitude, spec.MaxMagnitude), tick);
        }
    }
}
