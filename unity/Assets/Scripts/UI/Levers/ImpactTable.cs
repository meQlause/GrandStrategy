using System;
using System.Collections.Generic;
using GS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ImpactTable
    {
        private const float RowHeight = 30f;

        private static readonly string[] Heads =
        {
            "Tingkat",
            "Stabilitas",
            "Kepuasan",
            "Kepercayaan",
            "Utang",
            "Biaya",
        };

        public static void Add(RectTransform column, SectionContext context, string target)
        {
            if (!context.Draft.TryRange(target, out LeverRange range))
            {
                return;
            }

            ImpactHead.Add(column, target);
            Row(column, Heads, null);
            for (int level = 0; level < range.Levels.Count; level++)
            {
                int picked = level;
                string[] cells = Cells(context, target, range, level);
                Button row = Row(column, cells, () => context.Draft.Pick(target, picked));
                if (level == context.Draft.Shown(target))
                {
                    EffectText.Mark((RectTransform)row.transform.parent);
                }
            }
        }

        private static string[] Cells(SectionContext context, string target, LeverRange range, int level)
        {
            var cells = new[] { LeverNames.Level(range, level), "·", "·", "·", "·", "sekarang" };
            if (level != context.Draft.Current(target))
            {
                LeverEffects.ForLevel(context, target, level).CopyTo(cells, 1);
                var change = new Dictionary<string, int> { { target, level } };
                bool isLocked = context.Draft.IsLocked(target, level);
                cells[cells.Length - 1] = isLocked ? "terkunci" : LeverEffects.Cost(context, change) + " MP";
            }

            return cells;
        }

        private static Button Row(RectTransform column, string[] cells, Action onPick)
        {
            RectTransform block = SectionKit.Block(column, "ImpactRow", RowHeight);
            Button hit = LeverArt.Hit(block, "Pick", onPick);
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
            float left = 0f;
            for (int index = 0; index < cells.Length; index++)
            {
                float width =
                    index == 0 ? 0.23f
                    : index == 3 ? 0.19f
                    : 0.145f;
                var slot = new Vector4(left, 0f, left + width, 1f);
                RectTransform area = SectionKit.Area(hit.transform, "Cell", slot, Vector4.zero);
                Text text = SectionKit.Write(area, cells[index], 12f);
                text.color = onPick == null ? UiPalette.Muted : UiPalette.Text;
                text.resizeTextMaxSize = text.fontSize;
                text.resizeTextMinSize = text.fontSize - 3;
                text.resizeTextForBestFit = true;
                text.verticalOverflow = VerticalWrapMode.Truncate;
                if (onPick != null && index > 0 && index < cells.Length - 1)
                {
                    EffectText.Show(text, cells[index], index == cells.Length - 2);
                }
                left += width;
            }

            SectionKit.Divider(block);
            return hit;
        }
    }
}
