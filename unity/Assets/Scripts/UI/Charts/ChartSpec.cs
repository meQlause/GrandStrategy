namespace GS.Unity.UI
{
    internal sealed class ChartSpec
    {
        public ChartSpec(string title, ChartUnit unit)
        {
            Title = title;
            Unit = unit;
        }

        public string Title { get; }

        public ChartUnit Unit { get; }

        public float Height { get; set; } = 108f;

        public double? Marker { get; set; }

        public string MarkerText { get; set; } = string.Empty;

        public bool IsWeekly { get; set; }

        public bool IsStacked { get; set; }
    }
}
