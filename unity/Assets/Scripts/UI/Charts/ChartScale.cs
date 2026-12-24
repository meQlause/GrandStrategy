using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Unity.UI
{
    internal sealed class ChartScale
    {
        private const int Lines = 4;

        private ChartScale(double low, double high, double step)
        {
            Low = low;
            High = high;
            Step = step;
        }

        public double Low { get; }

        public double High { get; }

        public double Step { get; }

        public long FirstTime { get; private set; }

        public long LastTime { get; private set; }

        public static ChartScale Fit(IReadOnlyList<ChartSeries> series, double? marker)
        {
            var values = series.SelectMany(item => item.Points).Select(point => point.Value).ToList();
            if (marker.HasValue)
            {
                values.Add(marker.Value);
            }

            double low = values.Count > 0 ? values.Min() : 0.0;
            double high = values.Count > 0 ? values.Max() : 1.0;
            double step = Nice(Math.Max(high - low, Math.Abs(high) * 0.1 + 1e-6) / Lines);
            double floor = Math.Floor(low / step) * step;
            double ceiling = Math.Max(Math.Ceiling(high / step) * step, floor + step);
            var scale = new ChartScale(floor, ceiling, step);
            var times = series.SelectMany(item => item.Points).Select(point => point.Time).ToList();
            scale.FirstTime = times.Count > 0 ? times.Min() : 0;
            scale.LastTime = times.Count > 0 ? times.Max() : 0;
            return scale;
        }

        public float Height(double value) => (float)((value - Low) / (High - Low));

        public float Across(long time) =>
            LastTime == FirstTime ? 1f : (float)(time - FirstTime) / (LastTime - FirstTime);

        private static double Nice(double raw)
        {
            double power = Math.Pow(10.0, Math.Floor(Math.Log10(raw)));
            double unit = raw / power;
            double round =
                unit <= 1.0 ? 1.0
                : unit <= 2.0 ? 2.0
                : unit <= 5.0 ? 5.0
                : 10.0;
            return round * power;
        }
    }
}
