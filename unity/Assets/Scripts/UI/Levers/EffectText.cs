using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class EffectText
    {
        public static void Show(Text text, string value, bool isInverse)
        {
            bool isUp = value.StartsWith("+", System.StringComparison.Ordinal);
            bool isDown = value.Length > 1 && (value[0] == '-' || value[0] == '−');
            if (!isUp && !isDown)
            {
                text.text = value;
                return;
            }

            text.text = (isUp ? "▲ " : "▼ ") + value.Substring(1);
            HudColors colors = HudStyle.Current.colors;
            text.color = HudStyle.Current.Of(isUp != isInverse ? colors.good : colors.bad);
        }

        public static void Mark(RectTransform row)
        {
            RectTransform back = SectionKit.Area(row, "Chosen", new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            back.GetComponent<Image>().color = UiPalette.Selected;
            back.SetAsFirstSibling();
            var left = new Vector4(0f, 0f, 0f, 1f);
            UiFrame.AddRule(back, left, new Vector4(0f, 0f, 3f, 0f), UiPalette.BronzeLight);
        }
    }
}
