using System.Collections.Generic;
using GS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class LeverTableRow
    {
        private const float Height = 44f;

        private static readonly float[] Edges = { 0f, 0.25f, 0.45f, 0.56f, 0.66f, 0.75f, 0.85f, 0.92f, 1f };

        public static void Head(RectTransform column)
        {
            string[] heads = { "Tuas", "Tingkat", "", "Stabilitas", "Kepuasan", "Kepercayaan", "Utang", "Biaya" };
            RectTransform block = SectionKit.Block(column, "Head", 24f);
            for (int index = 0; index < heads.Length; index++)
            {
                Cell(block, index, heads[index]).color = UiPalette.Muted;
            }
        }

        public static void Add(RectTransform column, SectionContext context, string target)
        {
            if (!context.Draft.TryRange(target, out LeverRange range))
            {
                return;
            }

            RectTransform row = SectionKit.Block(column, "Lever_" + target, Height);
            Title(row, target);
            var slot = new Vector4(Edges[1], 0f, Edges[2], 1f);
            NotchTrack.Add(SectionKit.Area(row, "Notches", slot, Vector4.zero), context, target, range);
            Cell(row, 2, "  " + LeverNames.Level(range, context.Draft.Shown(target)));
            Effects(row, context, target, range);
            SectionKit.Divider(row);
        }

        private static void Title(RectTransform row, string target)
        {
            Image icon = LeverArt.Icon(row, LeverNames.Icon(target), UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(2f, -8f, 18f, 8f));
            var slot = new Vector4(0f, 0f, Edges[1], 1f);
            RectTransform area = SectionKit.Area(row, "Name", slot, new Vector4(24f, 0f, 0f, 0f));
            SectionKit.Write(area, LeverNames.Label(target), 12.5f).font = UiFactory.FontOf(UiFontRole.Label);
        }

        private static void Effects(RectTransform row, SectionContext context, string target, LeverRange range)
        {
            int shown = context.Draft.Shown(target);
            bool isStaged = shown != context.Draft.Current(target);
            int level = isStaged ? shown : Mathf.Min(shown + 1, range.Levels.Count - 1);
            if (level == context.Draft.Current(target))
            {
                return;
            }

            string[] cells = LeverEffects.ForLevel(context, target, level);
            Color tone = isStaged ? UiPalette.Text : UiPalette.Muted;
            for (int index = 0; index < cells.Length; index++)
            {
                Cell(row, index + 3, cells[index]).color = tone;
            }

            var change = new Dictionary<string, int> { { target, level } };
            Cell(row, 7, LeverEffects.Cost(context, change)).color = tone;
        }

        private static Text Cell(RectTransform row, int column, string value)
        {
            var slot = new Vector4(Edges[column], 0f, Edges[column + 1], 1f);
            RectTransform area = SectionKit.Area(row, "Cell", slot, Vector4.zero);
            return SectionKit.Write(area, value, 12.5f);
        }
    }
}
