namespace GS.Core
{
    public sealed class AnnexationRules
    {
        public AnnexationRules(AnnexReputation reputation, AnnexDiplomacy diplomacy, AnnexStability stability)
        {
            Reputation = reputation;
            Diplomacy = diplomacy;
            Stability = stability;
            IsActive = true;
        }

        private AnnexationRules()
        {
            Reputation = AnnexReputation.None;
            Diplomacy = AnnexDiplomacy.None;
            Stability = AnnexStability.None;
        }

        public static AnnexationRules None { get; } = new AnnexationRules();

        public bool IsActive { get; }

        public AnnexReputation Reputation { get; }

        public AnnexDiplomacy Diplomacy { get; }

        public AnnexStability Stability { get; }
    }
}
