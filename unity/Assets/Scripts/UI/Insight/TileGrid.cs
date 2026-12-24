using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TileGrid
    {
        private const int Across = 4;
        private const float Gap = 5f;

        private readonly Dictionary<string, (Image Face, Image Icon, Text Name)> _tiles =
            new Dictionary<string, (Image, Image, Text)>();

        public TileGrid(RectTransform column, IReadOnlyList<string> ids, Action<string> onPick)
        {
            int rows = (ids.Count + Across - 1) / Across;
            RectTransform block = SectionKit.Block(column, "Tiles", rows * (Height + Gap));
            for (int index = 0; index < ids.Count; index++)
            {
                string id = ids[index];
                Button tile = LeverArt.Hit(block, "Tile_" + id, () => onPick(id));
                float top = -(index / Across) * (Height + Gap);
                float left = (index % Across) / (float)Across;
                var slot = new Vector4(left, 1f, left + (1f / Across), 1f);
                float inset = Gap * 0.5f;
                bool isLast = index % Across == Across - 1;
                UiPlace.Set(
                    tile.GetComponent<RectTransform>(),
                    slot,
                    new Vector4(index % Across == 0 ? 0f : inset, top - Height, isLast ? 0f : -inset, top)
                );
                _tiles[id] = Face(tile, id);
            }
        }

        private static float Height => UiMetrics.IsWide ? 56f : 60f;

        public void Show(string chosen)
        {
            foreach (KeyValuePair<string, (Image Face, Image Icon, Text Name)> tile in _tiles)
            {
                bool isChosen = tile.Key == chosen;
                UiSkin.Sliced(tile.Value.Face, isChosen ? "ceruk_pilih" : "ceruk");
                tile.Value.Icon.color = isChosen ? UiPalette.BronzeLight : UiPalette.Bronze;
                tile.Value.Name.color = isChosen ? UiPalette.BronzeLight : UiPalette.Text;
            }
        }

        private static (Image Face, Image Icon, Text Name) Face(Button tile, string id)
        {
            Image icon = LeverArt.Icon(tile.transform, InsightRules.IconOf(id), UiPalette.Bronze);
            var top = new Vector4(0.5f, 1f, 0.5f, 1f);
            UiPlace.Set(icon.rectTransform, top, new Vector4(-11f, -32f, 11f, -10f));
            RectTransform strip = SectionKit.Area(
                tile.transform,
                "Name",
                new Vector4(0f, 0f, 1f, 0f),
                new Vector4(0f, 5f, 0f, 22f)
            );
            Text name = SectionKit.Write(strip, InsightRules.NameOf(id), 12.5f, TextAnchor.MiddleCenter);
            name.font = UiFactory.FontOf(UiFontRole.Label);
            name.horizontalOverflow = HorizontalWrapMode.Overflow;
            return (tile.GetComponent<Image>(), icon, name);
        }
    }
}
