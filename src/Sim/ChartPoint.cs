namespace GS.Sim
{
    public sealed class ChartPoint
    {
        public ChartPoint(long time, double value)
        {
            Time = time;
            Value = value;
        }

        public long Time { get; }

        public double Value { get; }
    }
}
