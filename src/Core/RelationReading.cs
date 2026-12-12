namespace GS.Core
{
    public sealed class RelationReading
    {
        public RelationReading(double value, string band, double before, RelationCause? cause)
        {
            Value = value;
            Band = band;
            Before = before;
            Cause = cause;
        }

        public double Value { get; }

        public string Band { get; }

        public double Before { get; }

        public RelationCause? Cause { get; }
    }
}
