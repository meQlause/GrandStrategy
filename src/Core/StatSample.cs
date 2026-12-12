namespace GS.Core
{
    public sealed class StatSample
    {
        public StatSample(long week, double value)
        {
            Week = week;
            Value = value;
        }

        public long Week { get; }

        public double Value { get; }
    }
}
