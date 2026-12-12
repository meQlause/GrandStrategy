using System.Collections.Generic;

namespace GS.Actors
{
    public sealed class CandidateLabel
    {
        public CandidateLabel(CandidateKind kind, string subject, double direction, IReadOnlyList<LeverMove> moves)
        {
            Kind = kind;
            Subject = subject;
            Direction = direction;
            Moves = moves;
        }

        public CandidateKind Kind { get; }

        public string Subject { get; }

        public double Direction { get; }

        public IReadOnlyList<LeverMove> Moves { get; }
    }
}
