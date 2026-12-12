namespace GS.Core
{
    public sealed class WorldPriceRule
    {
        public WorldPriceRule(double sensitivity, double smoothing, double floor, double ceiling)
        {
            Sensitivity = sensitivity;
            Smoothing = smoothing;
            Floor = floor;
            Ceiling = ceiling;
        }

        public double Sensitivity { get; }

        public double Smoothing { get; }

        public double Floor { get; }

        public double Ceiling { get; }
    }
}
