namespace GS.Land
{
    public sealed class SpreadRules
    {
        public int ProtectedFrom { get; set; }

        public double HarshCost { get; set; }

        public double AppealGain { get; set; }

        public double Roughness { get; set; }

        public int RoughCells { get; set; }

        public int BuiltFrom { get; set; }

        public double BuiltDelay { get; set; }

        public double MaxCost { get; set; }

        public int TownSpacing { get; set; }

        public double TownGap { get; set; }

        public double TownFirst { get; set; }

        public double TownSpan { get; set; }

        public double TownJitter { get; set; }

        public double[] CityDelays { get; set; } = System.Array.Empty<double>();
    }
}
