namespace GS.Core
{
    public sealed class GrowthShocks
    {
        public GrowthShocks(double war, double crisis, double min, double max)
        {
            War = war;
            Crisis = crisis;
            Min = min;
            Max = max;
        }

        public double War { get; }

        public double Crisis { get; }

        public double Min { get; }

        public double Max { get; }
    }
}
