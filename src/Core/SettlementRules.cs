namespace GS.Core
{
    public sealed class SettlementRules
    {
        public SettlementRules(int truceYears, int defeatsToAnnex, double influence, PostwarRules occupation)
        {
            TruceYears = truceYears;
            DefeatsToAnnex = defeatsToAnnex;
            Influence = influence;
            Occupation = occupation;
            IsActive = true;
        }

        private SettlementRules()
        {
            Occupation = PostwarRules.None;
        }

        public static SettlementRules None { get; } = new SettlementRules();

        public bool IsActive { get; }

        public int TruceYears { get; }

        public int DefeatsToAnnex { get; }

        public double Influence { get; }

        public PostwarRules Occupation { get; }
    }
}
