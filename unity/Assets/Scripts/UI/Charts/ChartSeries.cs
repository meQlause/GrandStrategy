using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal sealed class ChartSeries
    {
        public ChartSeries(string label, IReadOnlyList<ChartPoint> points)
        {
            Label = label;
            Points = points.ToList();
        }

        public string Label { get; }

        public IReadOnlyList<ChartPoint> Points { get; }

        public ChartSeries Times(double scale) =>
            new ChartSeries(Label, Points.Select(point => new ChartPoint(point.Time, point.Value * scale)).ToList());

        public double Last => Points.Count > 0 ? Points[Points.Count - 1].Value : 0.0;

        public double Change => Points.Count > 1 ? Last - Points[Points.Count - 2].Value : 0.0;
    }
}
