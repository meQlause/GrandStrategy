using GS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class GemTable
    {
        private const float NameShare = 0.34f;

        private static float RowHeight => UiMetrics.IsWide ? 33f : 44f;

        private static float Gem => UiMetrics.IsWide ? 21f : 25f;

        public static void Add(RectTransform column, SectionContext context, string prefix, string[] goods)
        {
            var known = System.Array.FindAll(goods, good => context.Draft.TryRange(prefix + good, out _));
            if (known.Length == 0)
            {
                return;
            }

            context.Draft.TryRange(prefix + known[0], out LeverRange first);
            Head(column, first);
            foreach (string good in known)
            {
                Row(column, context, prefix + good, good);
            }
        }

        private static void Head(RectTransform column, LeverRange range)
        {
            RectTransform block = SectionKit.Block(column, "GemHead", 24f);
            float share = (1f - NameShare) / range.Levels.Count;
            for (int index = 0; index < range.Levels.Count; index++)
            {
                var slot = new Vector4(NameShare + (index * share), 0f, NameShare + ((index + 1) * share), 1f);
                RectTransform area = SectionKit.Area(block, "Head", slot, Vector4.zero);
                string caption = LeverNames.Level(range, index);
                Text text = SectionKit.Write(area, caption, 12f, TextAnchor.MiddleCenter);
                text.color = UiPalette.Muted;
            }
        }

        private static void Row(RectTransform column, SectionContext context, string target, string good)
        {
            context.Draft.TryRange(target, out LeverRange range);
            RectTransform block = SectionKit.Block(column, "Lever_" + target, RowHeight);
            Image icon = LeverArt.Icon(block, good, UiPalette.Bronze);
            UiPlace.Set(icon.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(2f, -9f, 20f, 9f));
            var name = new Vector4(0f, 0f, NameShare, 1f);
            RectTransform area = SectionKit.Area(block, "Name", name, new Vector4(28f, 0f, 0f, 0f));
            SectionKit.Write(area, ChartData.Name(good), 14f).font = UiFactory.FontOf(UiFontRole.Label);
            float share = (1f - NameShare) / range.Levels.Count;
            for (int index = 0; index < range.Levels.Count; index++)
            {
                int picked = index;
                Button hit = LeverArt.Hit(block, "Opt_" + index, () => context.Draft.Pick(target, picked));
                var slot = new Vector4(NameShare + (index * share), 0f, NameShare + ((index + 1) * share), 1f);
                UiPlace.Set(hit.GetComponent<RectTransform>(), slot, Vector4.zero);
                Stone(hit.transform, Sprite(index, context.Draft.Current(target), context.Draft.Shown(target)));
            }

            SectionKit.Divider(block);
        }

        private static void Stone(Transform slot, string sprite)
        {
            Image stone = LeverArt.Piece(slot, sprite);
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            float half = Gem / 2f;
            UiPlace.Set(stone.rectTransform, middle, new Vector4(-half, -half, half, half));
        }

        private static string Sprite(int index, int current, int shown)
        {
            if (index == shown)
            {
                return shown == current ? "permata_isi" : "permata_ubah";
            }

            return index == current ? "permata_asal" : "permata_kosong";
        }
    }
}
