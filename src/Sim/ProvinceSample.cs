namespace GS.Sim
{
    internal sealed class ProvinceSample
    {
        public string ProvinceId { get; internal set; } = string.Empty;

        public string CountryId { get; internal set; } = string.Empty;

        public string FocusId { get; internal set; } = string.Empty;

        public double Health { get; internal set; }

        public double Output { get; internal set; }

        public bool IsOccupied { get; internal set; }

        public bool IsAnnexed { get; internal set; }

        public double Population { get; internal set; }

        public double LocalShare { get; internal set; }

        public double InitialShare { get; internal set; }

        public double AverageOutput { get; internal set; }

        public double InflowShare { get; internal set; }

        public double Income { get; internal set; }

        public double Education { get; internal set; }

        public double CulturalMismatch { get; internal set; }

        public bool IsAtWar { get; internal set; }

        public string PolicyId { get; internal set; } = string.Empty;
    }
}
