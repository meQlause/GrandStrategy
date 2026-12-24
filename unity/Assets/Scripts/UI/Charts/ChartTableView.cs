using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ChartTableView
    {
        private const float RowHeight = 17f;

        public static void Build(RectTransform well, ChartSpec spec, IReadOnlyList<ChartSeries> series)
        {
            var times = series.SelectMany(item => item.Points).Select(point => point.Time).Distinct();
            var rows = times.OrderByDescending(time => time).Take((int)(spec.Height / RowHeight) - 1).ToList();
            Row(well, 0, spec.IsWeekly ? "Minggu" : "Tahun", series.Select(item => item.Label));
            for (int index = 0; index < rows.Count; index++)
            {
                long time = rows[index];
                var cells = series.Select(item => Cell(item, time, spec.Unit));
                Row(well, index + 1, time.ToString(), cells);
            }
        }

        private static string Cell(ChartSeries series, long time, ChartUnit unit)
        {
            var found = series.Points.Where(point => point.Time == time).ToList();
            return found.Count > 0 ? ChartFormat.Value(unit, found[0].Value) : "·";
        }

        private static void Row(RectTransform well, int index, string first, IEnumerable<string> cells)
        {
            var values = new[] { first }.Concat(cells).ToList();
            for (int column = 0; column < values.Count; column++)
            {
                var anchors = new Vector4(column / (float)values.Count, 1f, (column + 1f) / values.Count, 1f);
                var box = new Vector4(6f, -(index + 1) * RowHeight - 3f, -6f, -index * RowHeight - 3f);
                TextAnchor align = column == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
                Text text = SectionKit.Write(SectionKit.Area(well, "Cell", anchors, box), values[column], 12f, align);
                text.color = index == 0 ? UiPalette.Muted : UiPalette.Text;
            }
        }
    }
}
