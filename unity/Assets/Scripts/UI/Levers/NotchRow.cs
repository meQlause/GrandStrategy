using GS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class NotchRow
    {
        private static float Height => UiMetrics.IsWide ? 33f : 44f;

        private static float NotchWidth => UiMetrics.IsWide ? 106f : 172f;

        private const float NameWidth = 76f;

        public static void Add(RectTransform column, SectionContext context, string target)
        {
            if (!context.Draft.TryRange(target, out LeverRange range))
            {
                return;
            }

            RectTransform row = SectionKit.Block(column, "Lever_" + target, Height);
            float width = range.Levels.Count > 2 ? NotchWidth : NotchWidth * 0.55f;
            Title(row, context, target, width);
            Notches(row, context, target, width);
            Text level = LeverArt.Write(row, LeverNames.Level(range, context.Draft.Shown(target)), 13f, Vector4.zero);
            var right = new Vector4(1f, 0f, 1f, 1f);
            UiPlace.Set((RectTransform)level.transform.parent, right, new Vector4(-NameWidth, 0f, -2f, 0f));
            level.alignment = TextAnchor.MiddleRight;
            level.font = UiFactory.FontOf(UiFontRole.Strong);
            SectionKit.Divider(row);
            if (!UiMetrics.IsWide && context.Draft.Opened == target)
            {
                EffectText.Mark(row);
            }
            bool isPinned = UiMetrics.IsWide && !target.StartsWith("sanction:", System.StringComparison.Ordinal);
            if (!isPinned && context.Draft.Opened == target)
            {
                ImpactTable.Add(column, context, target);
            }
        }

        private static void Title(RectTransform row, SectionContext context, string target, float width)
        {
            Button name = LeverArt.Hit(row, "Name", () => context.Draft.Toggle(target));
            var whole = new Vector4(0f, 0f, 1f, 1f);
            float taken = width + NameWidth + 8f;
            UiPlace.Set(name.GetComponent<RectTransform>(), whole, new Vector4(0f, 0f, -taken, 0f));
            Image icon = LeverArt.Icon(name.transform, LeverNames.Icon(target), UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(2f, -9f, 20f, 9f));
            Text label = LeverArt.Write(name.transform, LeverNames.Label(target), 14f, new Vector4(28f, 0f, 0f, 0f));
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.font = UiFactory.FontOf(UiFontRole.Label);
            if (target == "tax:corporate")
            {
                NewBadge.Add(name.transform, 34f + (label.preferredWidth / UiMetrics.Scale));
            }
        }

        private static void Notches(RectTransform row, SectionContext context, string target, float width)
        {
            var right = new Vector4(1f, 0f, 1f, 1f);
            context.Draft.TryRange(target, out LeverRange range);
            var box = new Vector4(-width - NameWidth - 4f, 0f, -NameWidth - 4f, 0f);
            RectTransform track = SectionKit.Area(row, "Notches", right, box);
            NotchTrack.Add(track, context, target, range);
        }
    }
}
