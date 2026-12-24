namespace GS.Sim
{
    public sealed class ProvinceLandReading
    {
        public string ProvinceId { get; internal set; } = string.Empty;

        public string OwnerId { get; internal set; } = string.Empty;

        public double Development { get; internal set; }

        public double LastDevelopment { get; internal set; }

        public double Footprint { get; internal set; }

        public double LastFootprint { get; internal set; }

        public double Ruin { get; internal set; }

        public double LastRuin { get; internal set; }

        public double Stage { get; internal set; }

        public double LastStage { get; internal set; }

        internal ProvinceLandReading Copy() => (ProvinceLandReading)MemberwiseClone();
    }
}
