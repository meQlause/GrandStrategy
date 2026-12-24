namespace GS.Unity.UI
{
    internal sealed class BarValue
    {
        public BarValue(string name, double value, float fill)
        {
            Name = name;
            Value = value;
            Fill = fill;
        }

        public string Name { get; }

        public double Value { get; }

        public float Fill { get; }

        public double? Change { get; set; }

        public ChartUnit Unit { get; set; } = ChartUnit.Number;

        public bool IsInverse { get; set; }
    }
}
