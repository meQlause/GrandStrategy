namespace GS.Core
{
    public sealed class PeaceOffer
    {
        public PeaceOffer(string proposerId, string targetId, PeaceTerms terms)
        {
            ProposerId = proposerId;
            TargetId = targetId;
            Terms = terms;
        }

        public string ProposerId { get; }

        public string TargetId { get; }

        public PeaceTerms Terms { get; }
    }
}
