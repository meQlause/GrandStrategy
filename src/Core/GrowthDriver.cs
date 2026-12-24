namespace GS.Core
{
    public sealed class GrowthDriver
    {
        public GrowthDriver(string driverId, double weight, double half)
        {
            DriverId = driverId;
            Weight = weight;
            Half = half;
        }

        public string DriverId { get; }

        public double Weight { get; }

        public double Half { get; }

        public double Score(double value) => value > 0.0 ? value / (value + Half) : 0.0;
    }
}
