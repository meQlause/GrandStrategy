using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class ChartStack
    {
        public static IReadOnlyList<ChartSeries> Sum(IReadOnlyList<ChartSeries> series)
        {
            var totals = new Dictionary<long, double>();
            var stacked = new List<ChartSeries>();
            foreach (ChartSeries item in series)
            {
                var points = item.Points.Select(point =>
                {
                    totals[point.Time] = (totals.TryGetValue(point.Time, out double below) ? below : 0.0) + point.Value;
                    return new ChartPoint(point.Time, totals[point.Time]);
                });
                stacked.Add(new ChartSeries(item.Label, points.ToList()));
            }

            return stacked;
        }
    }
}
