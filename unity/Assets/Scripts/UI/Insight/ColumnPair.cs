using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ColumnPair
    {
        private const float Gap = 28f;
        private const float Spacing = 4f;

        public ColumnPair(RectTransform column)
        {
            if (!UiMetrics.IsWide)
            {
                Left = Half(column);
                Right = Half(column);
                return;
            }

            RectTransform row = UiFactory.Panel(column, "Pair", Color.clear);
            row.GetComponent<Image>().raycastTarget = false;
            HudUi.Row(row.gameObject, UiMetrics.Units(Gap), 0);
            Left = Half(row);
            Right = Half(row);
        }

        public RectTransform Left { get; }

        public RectTransform Right { get; }

        private static RectTransform Half(RectTransform parent)
        {
            RectTransform half = UiFactory.Panel(parent, "Half", Color.clear);
            half.GetComponent<Image>().raycastTarget = false;
            HudUi.Column(half.gameObject, UiMetrics.Units(Spacing), 0);
            HudUi.Size(half.gameObject, 0f, -1f, 1f);
            return half;
        }
    }
}
