namespace GS.Data
{
    public sealed class IntegrationPolicyRule
    {
        public static IntegrationPolicyRule Default { get; } =
            new IntegrationPolicyRule
            {
                PolicyId = "standar",
                OutputFactor = 1.0,
                RateScale = 1.0,
                DecayScale = 1.0,
                GarrisonScale = 1.0,
            };

        public string PolicyId { get; internal set; } = string.Empty;

        public double CapitalCost { get; internal set; }

        public double CapitalUpkeep { get; internal set; }

        public double OutputFactor { get; internal set; } = 1.0;

        public double RateScale { get; internal set; } = 1.0;

        public double DecayScale { get; internal set; } = 1.0;

        public double SecessionBonus { get; internal set; }

        public double IntegrationRate { get; internal set; }

        public double GarrisonScale { get; internal set; } = 1.0;

        public double MoneyCost { get; internal set; }

        public double ReputationDrain { get; internal set; }
    }
}
