using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class BarRows
    {
        private const float RowHeight = 27f;
        private const float Size = 13f;

        public static void Share(RectTransform column, BarValue row)
        {
            RectTransform block = Row(column, row.Name);
            Bar(block, new Vector4(0.41f, 0.5f, 0.71f, 0.5f), new Vector2(0f, row.Fill), ChartColors.Pick(0));
            Text value = Cell(block, new Vector2(0.73f, 0.86f), ChartFormat.Value(row.Unit, row.Value));
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            string moved = row.Change.HasValue ? ChartFormat.Magnitude(row.Unit, row.Change.Value) : "0";
            if (moved != "0" && moved != "$0")
            {
                Delta(block, new Vector2(0.86f, 1f), row);
            }
        }

        public static void Diverge(RectTransform column, BarValue row)
        {
            RectTransform block = Row(column, row.Name);
            float half = Mathf.Clamp01(Mathf.Abs(row.Fill)) * 0.5f;
            Vector2 span = row.Fill >= 0f ? new Vector2(0.5f, 0.5f + half) : new Vector2(0.5f - half, 0.5f);
            Color tone = ChartColors.Pick(row.Fill >= 0f ? 0 : 1);
            Bar(block, new Vector4(0.41f, 0.5f, 0.79f, 0.5f), span, tone);
            var centre = new Vector4(0.6f, 0.5f, 0.6f, 0.5f);
            UiFrame.AddRule(block, centre, new Vector4(-0.5f, -6f, 0.5f, 6f), UiPalette.BronzeFill);
            Text value = Cell(block, new Vector2(0.8f, 1f), ChartFormat.Signed(row.Unit, row.Value));
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            value.color = HudNumbers.Tone(row.Value, row.IsInverse);
        }

        public static void Bar(RectTransform block, Vector4 anchors, Vector2 span, Color tone)
        {
            RectTransform track = UiFactory.Panel(block, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            UiPlace.Set(track, anchors, new Vector4(0f, -4.5f, 0f, 4.5f));
            RectTransform fill = UiFactory.Panel(track, "Fill", Color.white);
            var image = fill.GetComponent<Image>();
            UiSkin.Sliced(image, "batang_isi");
            image.color = tone;
            HudUi.Anchor(fill, Mathf.Clamp01(span.x), 0f, Mathf.Clamp01(span.y), 1f);
        }

        private static RectTransform Row(RectTransform column, string name)
        {
            RectTransform block = SectionKit.Block(column, "Row", RowHeight);
            SectionKit.Divider(block);
            Text label = Cell(block, new Vector2(0f, 0.4f), name);
            label.alignment = TextAnchor.MiddleLeft;
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextMinSize = UiMetrics.Font(12f) - 2;
            label.resizeTextForBestFit = true;
            return block;
        }

        private static Text Cell(RectTransform block, Vector2 across, string value)
        {
            var anchors = new Vector4(across.x, 0f, across.y, 1f);
            RectTransform area = SectionKit.Area(block, "Cell", anchors, Vector4.zero);
            return SectionKit.Write(area, value, Size, TextAnchor.MiddleRight);
        }

        private static void Delta(RectTransform block, Vector2 across, BarValue row)
        {
            double change = row.Change.Value;
            Text text = Cell(block, across, ChartFormat.Magnitude(row.Unit, change));
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.color = HudNumbers.Tone(change, row.IsInverse);
            HudNumbers.ShowArrow(HudNumbers.AttachArrow(text), change, text.color);
        }
    }
}
