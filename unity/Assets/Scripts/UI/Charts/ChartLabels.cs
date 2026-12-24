using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ChartLabels
    {
        private const float Size = 12f;
        private const float Gap = 13f;
        private const int Dashes = 28;

        public static void Grid(RectTransform plot, ChartScale scale, ChartSpec spec)
        {
            for (double value = scale.Low; value <= scale.High + scale.Step * 0.5; value += scale.Step)
            {
                float height = spec.Unit == ChartUnit.Rank ? 1f - scale.Height(value) : scale.Height(value);
                var line = new Vector4(0f, height, 1f, height);
                UiFrame.AddRule(plot, line, new Vector4(0f, -0.4f, 0f, 0.4f), ChartColors.Grid);
                var box = new Vector4(-40f, -8f, -5f, 8f);
                string caption = ChartFormat.Value(spec.Unit, value);
                Muted(SectionKit.Area(plot, "Tick", new Vector4(0f, height, 0f, height), box), caption).alignment =
                    TextAnchor.MiddleRight;
            }

            Marker(plot, scale, spec);
        }

        public static void Times(RectTransform plot, ChartScale scale, ChartSpec spec)
        {
            long span = scale.LastTime - scale.FirstTime;
            int count = (int)Math.Min(3, span);
            for (int index = 0; index <= count; index++)
            {
                long time = scale.FirstTime + (count == 0 ? span : span * index / count);
                float across = scale.Across(time);
                float shift = Anchor(index, count) == TextAnchor.MiddleLeft ? 40f : 0f;
                shift = Anchor(index, count) == TextAnchor.MiddleRight ? -40f : shift;
                var box = new Vector4(shift - 40f, -17f, shift + 40f, -2f);
                string caption = spec.IsWeekly ? Ago(scale.LastTime - time) : time.ToString();
                RectTransform area = SectionKit.Area(plot, "Time", new Vector4(across, 0f, across, 0f), box);
                Muted(area, caption).alignment = Anchor(index, count);
            }
        }

        public static void Ends(RectTransform plot, ChartScale scale, ChartSpec spec, IReadOnlyList<ChartSeries> series)
        {
            float tall = Mathf.Max(spec.Height - 26f, 1f);
            float used = float.MaxValue;
            var ordered = series
                .Where(line => line.Points.Count > 0)
                .OrderByDescending(line => Level(scale, spec, line.Last));
            foreach (ChartSeries item in ordered)
            {
                float wanted = Level(scale, spec, item.Last) * tall;
                used = Mathf.Min(wanted, used - Gap);
                float right = ChartFormat.IsMoney(spec.Unit) ? 50f : 40f;
                var box = new Vector4(5f, used - 8f, right, used + 8f);
                RectTransform area = SectionKit.Area(plot, "End", new Vector4(1f, 0f, 1f, 0f), box);
                Text text = SectionKit.Write(area, ChartFormat.Value(spec.Unit, item.Last), Size);
                text.font = UiFactory.FontOf(UiFontRole.Strong);
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        }

        private static float Level(ChartScale scale, ChartSpec spec, double value) =>
            spec.Unit == ChartUnit.Rank ? 1f - scale.Height(value) : scale.Height(value);

        private static TextAnchor Anchor(int index, int count)
        {
            if (index == 0 && count > 0)
            {
                return TextAnchor.MiddleLeft;
            }

            return index == count ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
        }

        private static string Ago(long weeks) => weeks <= 0 ? "kini" : weeks + " mgg lalu";

        private static void Marker(RectTransform plot, ChartScale scale, ChartSpec spec)
        {
            if (!spec.Marker.HasValue)
            {
                return;
            }

            float height = scale.Height(spec.Marker.Value);
            for (int index = 0; index < Dashes; index++)
            {
                var dash = new Vector4(index / (float)Dashes, height, (index + 0.6f) / Dashes, height);
                UiFrame.AddRule(plot, dash, new Vector4(0f, -0.6f, 0f, 0.6f), UiPalette.Bad);
            }

            var box = new Vector4(-200f, 1f, 0f, 16f);
            RectTransform area = SectionKit.Area(plot, "Marker", new Vector4(1f, height, 1f, height), box);
            Muted(area, spec.MarkerText).alignment = TextAnchor.MiddleRight;
        }

        private static Text Muted(RectTransform area, string caption)
        {
            Text text = SectionKit.Write(area, caption, Size);
            text.color = UiPalette.Muted;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text;
        }
    }
}
