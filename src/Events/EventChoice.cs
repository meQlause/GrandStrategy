namespace GS.Events
{
    public sealed class EventChoice
    {
        public EventChoice(string id, string name, EventOutcome outcome)
        {
            ChoiceId = id;
            Name = name;
            Outcome = outcome;
        }

        public string ChoiceId { get; }

        public string Name { get; }

        public EventOutcome Outcome { get; }
    }
}
