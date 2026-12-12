namespace GS.Core
{
    public sealed class RelationCause
    {
        public RelationCause(string kind, string actorId, double amount)
        {
            Kind = kind;
            ActorId = actorId;
            Amount = amount;
        }

        public string Kind { get; }

        public string ActorId { get; }

        public double Amount { get; }
    }
}
