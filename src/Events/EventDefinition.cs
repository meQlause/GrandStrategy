using Choices = System.Collections.Generic.IReadOnlyList<GS.Events.EventChoice>;

namespace GS.Events
{
    public sealed class EventDefinition
    {
        public EventDefinition(EventHeader header, EventTrigger trigger, Choices choices, ProceduralSpec? procedural)
        {
            Header = header;
            Trigger = trigger;
            Choices = choices;
            Procedural = procedural;
        }

        public EventHeader Header { get; }

        public EventTrigger Trigger { get; }

        public Choices Choices { get; }

        public ProceduralSpec? Procedural { get; }

        public string EventId => Header.EventId;

        public string Family => Header.Family;

        public EventScope Scope => Header.Scope;
    }
}
