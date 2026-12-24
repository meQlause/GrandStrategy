using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class KenapaContent
    {
        private static readonly Dictionary<string, (int Screen, int Tab)> Levers = new Dictionary<string, (int, int)>
        {
            { "stabilitas", (0, 1) },
            { "kepuasan", (0, 1) },
            { "output", (1, 0) },
            { "anggaran", (1, 0) },
            { "kepercayaan", (1, 1) },
            { "modal_politik", (0, 2) },
            { GrowthRow.Topic, (1, 0) },
        };

        public static (int Screen, int Tab) LeverPlace(string indicator) =>
            Levers.TryGetValue(indicator, out var place) ? place : (0, 0);

        public static (ChartUnit Unit, (string Metric, string Label)[] Lines) Chart(SectionContext context, string id)
        {
            switch (id)
            {
                case "kepuasan":
                    var groups = context.Snapshot?.Society.Satisfaction.Keys;
                    var lines = new List<(string, string)>();
                    foreach (string group in groups ?? new List<string>())
                    {
                        lines.Add((ChartKeys.Satisfaction(group), ChartData.Name(group)));
                    }

                    return (ChartUnit.Percent, lines.ToArray());
                case GrowthRow.Topic:
                case "output":
                    return (ChartUnit.Dollar, new[] { (ChartKeys.Output, "Output") });
                case "anggaran":
                    return (
                        ChartUnit.Dollar,
                        new[] { (ChartKeys.Revenue, "Pendapatan"), (ChartKeys.Spending, "Belanja") }
                    );
                case "kepercayaan":
                    return (ChartUnit.Percent, new[] { (ChartKeys.Trust, "Kepercayaan") });
                case "modal_politik":
                    return (ChartUnit.Number, new[] { (ChartKeys.Capital, "Modal politik") });
                default:
                    return (ChartUnit.Percent, new[] { (ChartKeys.Stability, "Stabilitas") });
            }
        }
    }
}
