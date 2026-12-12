namespace GS.Core
{
    public sealed class WarMove
    {
        public WarMove(WarMoveKind kind, string targetId, PeaceTerms terms)
        {
            Kind = kind;
            TargetId = targetId;
            Terms = terms;
        }

        public WarMoveKind Kind { get; }

        public string TargetId { get; }

        public PeaceTerms Terms { get; }
    }
}
