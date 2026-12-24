using GS.Core;

namespace GS.Sim
{
    public sealed class EventRecord : Forkable
    {
        public EventRecord(string countryId, string scopeId, string eventId, string label)
        {
            CountryId = countryId;
            ScopeId = scopeId;
            EventId = eventId;
            Label = label;
        }

        public string CountryId { get; }

        public string ScopeId { get; }

        public string EventId { get; }

        public string Label { get; }

        public string ChoiceName { get; internal set; } = string.Empty;

        public bool IsIgnored => ChoiceName.Length == 0;
    }
}
