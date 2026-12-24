using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class LeverEffects
    {
        private const string Waiting = "…";

        private static readonly string[] Metrics =
        {
            HudMetricIds.Stability,
            HudMetricIds.Satisfaction,
            HudMetricIds.Trust,
            HudMetricIds.DebtLoad,
        };

        public static string[] ForLevel(SectionContext context, string target, int level) =>
            Read(context, new Dictionary<string, int> { { target, level } });

        public static string[] Read(SectionContext context, IReadOnlyDictionary<string, int> changes)
        {
            bool isKnown = context.Session.Forecasts.TryRead(changes, out PolicyProjection projection);
            return Metrics.Select(metric => isKnown ? Effect(projection, metric) : Waiting).ToArray();
        }

        public static string Cost(SectionContext context, IReadOnlyDictionary<string, int> changes) =>
            context.Sim.Player.PreviewPolicy(context.Player, changes).TotalCost.ToString("0.0", ChartFormat.Culture);

        private static string Effect(PolicyProjection projection, string metric)
        {
            if (projection == null || !projection.Changed.TryGetValue(metric, out double after))
            {
                return "·";
            }

            double delta = (after - projection.Baseline[metric]) * 100.0;
            double size = Math.Abs(delta);
            return size < 0.005
                ? "·"
                : (delta > 0.0 ? "+" : "−") + size.ToString(size < 0.05 ? "0.00" : "0.0", ChartFormat.Culture);
        }
    }
}
