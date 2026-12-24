using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ShareGrid
    {
        private const int Across = 3;
        private const float Height = 28f;

        private readonly RectTransform _column;
        private readonly int _place;
        private readonly Dictionary<string, Text> _values = new Dictionary<string, Text>();

        public ShareGrid(RectTransform column)
        {
            _column = column;
            _place = column.childCount;
        }

        public void Show(IReadOnlyDictionary<string, double> shares)
        {
            if (_values.Count == 0)
            {
                Build(shares);
            }

            foreach (KeyValuePair<string, double> item in shares)
            {
                _values[item.Key].text = ChartFormat.Value(ChartUnit.Percent, item.Value);
            }
        }

        private void Build(IReadOnlyDictionary<string, double> shares)
        {
            RectTransform block = null;
            int index = 0;
            foreach (string id in shares.Keys)
            {
                int spot = index % Across;
                if (spot == 0)
                {
                    block = SectionKit.Block(_column, "Shares", Height);
                    block.SetSiblingIndex(_place + (index / Across));
                    SectionKit.Divider(block);
                }

                var slot = new Vector4(spot / (float)Across, 0f, (spot + 1f) / Across, 1f);
                _values[id] = Cell(SectionKit.Area(block, "Share", slot, Vector4.zero), id);
                index++;
            }
        }

        private static Text Cell(RectTransform area, string id)
        {
            Image icon = LeverArt.Icon(area, InsightRules.IconOf(id), UiPalette.Bronze);
            UiPlace.Set(icon.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(0f, -8f, 16f, 8f));
            Text name = LeverArt.Write(area, InsightRules.NameOf(id), 12f, new Vector4(21f, 0f, -36f, 0f));
            name.color = UiPalette.Muted;
            name.horizontalOverflow = HorizontalWrapMode.Overflow;
            Text value = LeverArt.Write(area, string.Empty, 13f, new Vector4(0f, 0f, -10f, 0f));
            value.alignment = TextAnchor.MiddleRight;
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            return value;
        }
    }
}
