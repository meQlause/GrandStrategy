namespace GS.Core
{
    public sealed class SettlementRules
    {
        public SettlementRules(int truceYears, int defeatsToAnnex, double influence, ReparationRules reparations)
        {
            TruceYears = truceYears;
            DefeatsToAnnex = defeatsToAnnex;
            Influence = influence;
            Reparations = reparations;
            IsActive = true;
        }

        private SettlementRules()
        {
            Reparations = ReparationRules.None;
        }

        public static SettlementRules None { get; } = new SettlementRules();

        public bool IsActive { get; }

        public int TruceYears { get; }

        public int DefeatsToAnnex { get; }

        public double Influence { get; }

        public ReparationRules Reparations { get; }
    }
}
