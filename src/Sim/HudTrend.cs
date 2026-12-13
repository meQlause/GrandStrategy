using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    public sealed class HudTrend
    {
        private HudTrend(double latest, double delta, IReadOnlyList<double> samples)
        {
            Latest = latest;
            Delta = delta;
            Samples = samples;
        }

        public double Latest { get; }

        public double Delta { get; }

        public IReadOnlyList<double> Samples { get; }

        public static HudTrend From(IReadOnlyList<double> series, int months)
        {
            IReadOnlyList<double> checkedSeries = series ?? throw new ArgumentNullException(nameof(series));
            if (checkedSeries.Count == 0)
            {
                return new HudTrend(0.0, 0.0, Array.Empty<double>());
            }

            int count = Math.Min(checkedSeries.Count, Math.Max(2, months + 1));
            double[] window = checkedSeries.Skip(checkedSeries.Count - count).ToArray();
            return new HudTrend(window[window.Length - 1], window[window.Length - 1] - window[0], window);
        }
    }
}
