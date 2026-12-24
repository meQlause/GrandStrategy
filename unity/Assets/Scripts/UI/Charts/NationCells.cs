using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class NationCells
    {
        public static void Fill(RectTransform area, NationColumn column, string id, double peak)
        {
            double value = column.Read(id);
            float share = (float)(Math.Abs(value) / peak);
            bool isRelation = column.Cell == NationCell.Relation;
            Vector2 span = isRelation
                ? (value >= 0.0 ? new Vector2(0.5f, 0.5f + share * 0.5f) : new Vector2(0.5f - share * 0.5f, 0.5f))
                : new Vector2(0f, share);
            Color tone = ChartColors.Pick(value >= 0.0 ? 0 : 1);
            BarRows.Bar(area, new Vector4(0f, 0.5f, 0.55f, 0.5f), span, tone);
            var right = new Vector4(0.55f, 0f, 1f, 1f);
            RectTransform number = SectionKit.Area(area, "Number", right, Vector4.zero);
            string caption = isRelation
                ? value.ToString("+0.##;−0.##;0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))
                : ChartFormat.Value(column.Unit, value);
            Text text = SectionKit.Write(number, caption, 12f, TextAnchor.MiddleRight);
            text.font = UiFactory.FontOf(UiFontRole.Strong);
        }

        public static void Spark(RectTransform area, SectionContext context, string id, string metric)
        {
            var points = context.Sim.Chart(id, metric);
            var line = new GameObject("Spark", typeof(RectTransform), typeof(SparklineGraphic));
            line.transform.SetParent(area, false);
            UiFactory.Stretch(line.GetComponent<RectTransform>(), UiMetrics.Units(4f), UiMetrics.Units(10f));
            var graphic = line.GetComponent<SparklineGraphic>();
            graphic.raycastTarget = false;
            double[] values = points.Select(point => point.Value).ToArray();
            graphic.SetValues(values, UiMetrics.Units(1.4f), UiPalette.Bronze);
        }
    }
}
