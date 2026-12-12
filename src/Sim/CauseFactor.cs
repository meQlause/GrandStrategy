namespace GS.Sim
{
    public sealed class CauseFactor
    {
        public CauseFactor(string label, double value, double impact, string detail)
        {
            Label = label;
            Value = value;
            Impact = impact;
            Detail = detail;
        }

        public string Label { get; }

        public double Value { get; }

        public double Impact { get; }

        public string Detail { get; }
    }
}
