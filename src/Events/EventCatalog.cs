using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Events
{
    public sealed class EventCatalog
    {
        private readonly Dictionary<string, EventDefinition> _byId;

        public EventCatalog(EventTuning tuning, IReadOnlyList<EventDefinition> definitions)
        {
            Tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            Definitions = definitions ?? throw new ArgumentNullException(nameof(definitions));
            _byId = definitions.ToDictionary(definition => definition.EventId);
        }

        public EventTuning Tuning { get; }

        public IReadOnlyList<EventDefinition> Definitions { get; }

        public EventDefinition Get(string eventId)
        {
            return _byId[eventId];
        }
    }
}
