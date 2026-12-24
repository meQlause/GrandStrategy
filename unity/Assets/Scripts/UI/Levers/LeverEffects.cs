using System;
using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class LeverEffects
    {
        private static readonly string[] Metrics =
        {
            HudMetricIds.Stability,
            HudMetricIds.Satisfaction,
            HudMetricIds.Trust,
            HudMetricIds.DebtLoad,
        };

        private static readonly Dictionary<string, string[]> Cache = new Dictionary<string, string[]>();

        private static Simulation _owner;
        private static long _week = -1;

        public static string[] ForLevel(SectionContext context, string target, int level)
        {
            if (_owner != context.Sim || _week != context.Sim.CurrentWeek)
            {
                Cache.Clear();
                _owner = context.Sim;
                _week = context.Sim.CurrentWeek;
            }

            string key = $"{target}:{level}";
            if (!Cache.TryGetValue(key, out string[] cells))
            {
                cells = Read(context, new Dictionary<string, int> { { target, level } });
                Cache[key] = cells;
            }

            return cells;
        }

        public static string[] Read(SectionContext context, IReadOnlyDictionary<string, int> changes)
        {
            PolicyProjection projection = context.Sim.Player.Hud.ProjectInForce(changes);
            var cells = new string[Metrics.Length];
            for (int index = 0; index < Metrics.Length; index++)
            {
                cells[index] = Effect(projection, Metrics[index]);
            }

            return cells;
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
