namespace GS.Research
{
    public sealed class GainRange
    {
        public GainRange(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public double Min { get; }

        public double Max { get; }
    }
}
