using System;

namespace GS.Core
{
    public sealed class PactOffer
    {
        public PactOffer(string proposerId, string targetId, PactKind kind, int expiresYear)
        {
            ProposerId = proposerId ?? throw new ArgumentNullException(nameof(proposerId));
            TargetId = targetId ?? throw new ArgumentNullException(nameof(targetId));
            Kind = kind;
            ExpiresYear = expiresYear;
            OfferId = ProposerId + ">" + TargetId + ":" + Kind;
        }

        public string OfferId { get; private set; }

        public string ProposerId { get; }

        public string TargetId { get; }

        public PactKind Kind { get; }

        public int ExpiresYear { get; }

        public PactOffer WithId(string id)
        {
            return new PactOffer(ProposerId, TargetId, Kind, ExpiresYear) { OfferId = id };
        }
    }
}
