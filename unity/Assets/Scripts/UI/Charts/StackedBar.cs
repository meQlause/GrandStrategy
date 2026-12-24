using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class StackedBar
    {
        public static void Add(RectTransform column, IReadOnlyList<BarValue> parts)
        {
            RectTransform block = SectionKit.Block(column, "Stack", 40f);
            float start = 0f;
            for (int index = 0; index < parts.Count; index++)
            {
                RectTransform piece = UiFactory.Panel(block, "Piece", Color.white);
                var image = piece.GetComponent<Image>();
                image.color = ChartColors.Pick(index);
                var anchors = new Vector4(start, 1f, start + parts[index].Fill, 1f);
                UiPlace.Set(piece, anchors, new Vector4(0.5f, -16f, -0.5f, -2f));
                start += parts[index].Fill;
                Legend(block, index, parts);
            }
        }

        private static void Legend(RectTransform block, int index, IReadOnlyList<BarValue> parts)
        {
            float width = 1f / parts.Count;
            var mark = new Vector4(index * width, 0f, index * width, 0f);
            RectTransform swatch = UiFactory.Panel(block, "Swatch", Color.white);
            swatch.GetComponent<Image>().color = ChartColors.Pick(index);
            UiPlace.Set(swatch, mark, new Vector4(0f, 7f, 10f, 17f));
            var anchors = new Vector4(index * width, 0f, (index + 1) * width, 0f);
            RectTransform area = SectionKit.Area(block, "Name", anchors, new Vector4(14f, 3f, 0f, 21f));
            string caption = parts[index].Name + " " + ChartFormat.Value(ChartUnit.Percent, parts[index].Value);
            SectionKit.Write(area, caption, 12f).color = UiPalette.Muted;
        }
    }
}
