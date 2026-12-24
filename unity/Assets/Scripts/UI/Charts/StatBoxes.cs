using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class StatBoxes
    {
        private const float Height = 58f;
        private const float Gap = 6f;

        public static void Add(RectTransform column, IReadOnlyList<BarValue> boxes)
        {
            RectTransform block = SectionKit.Block(column, "Stats", Height);
            for (int index = 0; index < boxes.Count; index++)
            {
                var anchors = new Vector4(index / (float)boxes.Count, 0f, (index + 1f) / boxes.Count, 1f);
                var box = new Vector4(
                    index == 0 ? 0f : Gap * 0.5f,
                    8f,
                    index == boxes.Count - 1 ? 0f : -Gap * 0.5f,
                    0f
                );
                Fill(SectionKit.Well(block, anchors, box), boxes[index]);
            }
        }

        private static void Fill(RectTransform well, BarValue stat)
        {
            var full = new Vector4(0f, 0f, 1f, 1f);
            RectTransform top = SectionKit.Area(well, "Name", full, new Vector4(9f, 26f, -4f, -4f));
            Text name = SectionKit.Write(top, stat.Name, 12f);
            name.color = UiPalette.Muted;
            name.horizontalOverflow = HorizontalWrapMode.Overflow;
            RectTransform bottom = SectionKit.Area(well, "Value", full, new Vector4(9f, 5f, -4f, -20f));
            Text value = SectionKit.Write(bottom, ChartFormat.Value(stat.Unit, stat.Value), 19f);
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            value.horizontalOverflow = HorizontalWrapMode.Overflow;
            if (stat.Change.HasValue && System.Math.Abs(stat.Change.Value) > 0.00001)
            {
                bool isWide = stat.Unit == ChartUnit.DollarLong;
                Change(isWide ? top : bottom, stat, (isWide ? name : value).preferredWidth / UiMetrics.Scale);
            }
        }

        private static void Change(RectTransform bottom, BarValue stat, float taken)
        {
            double change = stat.Change.Value;
            var full = new Vector4(0f, 0f, 1f, 1f);
            RectTransform area = SectionKit.Area(bottom, "Change", full, new Vector4(taken + 18f, -1f, 0f, -1f));
            Text text = SectionKit.Write(area, ChartFormat.Magnitude(Compact(stat.Unit), change), 12f);
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.color = HudNumbers.Tone(change, stat.IsInverse);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Mark(area, change, text.color);
        }

        private static ChartUnit Compact(ChartUnit unit) => unit == ChartUnit.DollarLong ? ChartUnit.Dollar : unit;

        private static void Mark(RectTransform area, double change, Color tone)
        {
            RectTransform arrow = SectionKit.Area(
                area,
                "Arrow",
                new Vector4(0f, 0.5f, 0f, 0.5f),
                new Vector4(-10f, -4f, -2f, 4f)
            );
            var image = arrow.GetComponent<Image>();
            UiSkin.Simple(image, change > 0.0 ? "panah_naik" : "panah_turun");
            image.color = tone;
        }
    }
}
