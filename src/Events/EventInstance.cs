namespace GS.Events
{
    public sealed class EventInstance
    {
        public EventInstance(string id, EventDefinition definition, string scopeId, EventDraw draw)
        {
            InstanceId = id;
            Definition = definition;
            ScopeId = scopeId;
            Draw = draw;
        }

        public string InstanceId { get; }

        public EventDefinition Definition { get; }

        public string ScopeId { get; }

        public EventDraw Draw { get; }
    }
}
