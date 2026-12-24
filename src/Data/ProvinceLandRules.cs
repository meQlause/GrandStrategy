namespace GS.Data
{
    public sealed class ProvinceLandRules
    {
        public static ProvinceLandRules None { get; } = new ProvinceLandRules();

        public bool IsActive { get; internal set; }

        public double IncomeLow { get; internal set; } = 1.0;

        public double IncomeHigh { get; internal set; } = 2.0;

        public double IncomeWeight { get; internal set; }

        public double EducationWeight { get; internal set; }

        public double HealthWeight { get; internal set; }

        public double TownShareLow { get; internal set; }

        public double TownShareHigh { get; internal set; }

        public double SpaceGain { get; internal set; }

        public double GrowPace { get; internal set; }

        public double FadePace { get; internal set; }

        public CityStageRules Stage { get; internal set; } = new CityStageRules();

        public string RuinStock { get; internal set; } = string.Empty;
    }
}
