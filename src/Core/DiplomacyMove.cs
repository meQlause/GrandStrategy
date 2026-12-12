using System;

namespace GS.Core
{
    public sealed class DiplomacyMove
    {
        public DiplomacyMove(DiplomacyMoveKind kind, string targetId, string? extraId = null)
        {
            Kind = kind;
            TargetId = targetId ?? throw new ArgumentNullException(nameof(targetId));
            ExtraId = extraId;
        }

        public DiplomacyMoveKind Kind { get; }

        public string TargetId { get; }

        public string? ExtraId { get; }
    }
}
