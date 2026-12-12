namespace GS.Core
{
    public sealed class PushFactor
    {
        public PushFactor(string key, GradedBand band, double weight)
        {
            Key = key;
            Band = band;
            Weight = weight;
        }

        public string Key { get; }

        public GradedBand Band { get; }

        public double Weight { get; }
    }
}
