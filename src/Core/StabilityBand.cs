namespace GS.Core
{
    public sealed class StabilityBand
    {
        public StabilityBand(string name, double minimum)
        {
            Name = name;
            Minimum = minimum;
        }

        public string Name { get; }

        public double Minimum { get; }
    }
}
