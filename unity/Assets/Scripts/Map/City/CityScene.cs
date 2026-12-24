namespace GS.Unity.Map
{
    internal sealed class CityScene
    {
        public float Level { get; set; }
        public float Stage { get; set; }
        public float Limit { get; set; }
        public float Clear { get; set; }
        public float Ruin { get; set; }
        public float SeaLevel { get; set; }
        public int FarmTier { get; set; }
        public int RailTier { get; set; }
        public string Style { get; set; } = string.Empty;

        public float Inside(float cost) => Limit <= 0f ? -1f : 1f - (cost / Limit);

        public bool IsSame(CityScene other, float slack)
        {
            return System.Math.Abs(Level - other.Level) < slack
                && System.Math.Abs(Stage - other.Stage) < slack
                && System.Math.Abs(Limit - other.Limit) < slack * Limit
                && System.Math.Abs(Clear - other.Clear) < slack * Clear
                && System.Math.Abs(Ruin - other.Ruin) < slack
                && FarmTier == other.FarmTier
                && RailTier == other.RailTier
                && Style == other.Style;
        }
    }
}
