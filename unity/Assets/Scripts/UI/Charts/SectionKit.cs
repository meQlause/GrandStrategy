using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class SectionKit
    {
        private const float HeadingSize = 14.5f;
        private const float HeadingHeight = 28f;

        public static RectTransform Block(RectTransform column, string name, float height)
        {
            RectTransform block = UiFactory.Panel(column, name, Color.clear);
            block.GetComponent<Image>().raycastTarget = false;
            HudUi.Size(block.gameObject, -1f, UiMetrics.Units(height));
            return block;
        }

        public static RectTransform Well(Transform parent, Vector4 anchors, Vector4 box)
        {
            RectTransform well = UiFactory.Panel(parent, "Well", UiPalette.Well);
            UiPlace.Set(well, anchors, box);
            return well;
        }

        public static RectTransform Area(Transform parent, string name, Vector4 anchors, Vector4 box)
        {
            RectTransform area = UiFactory.Panel(parent, name, Color.clear);
            area.GetComponent<Image>().raycastTarget = false;
            UiPlace.Set(area, anchors, box);
            return area;
        }

        public static Text Write(RectTransform area, string value, float size, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = UiFactory.Label(area, "Text", value, UiMetrics.Font(size), align);
            UiFactory.Stretch(text.rectTransform);
            text.raycastTarget = false;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        public static Text Heading(RectTransform column, string caption)
        {
            RectTransform block = Block(column, "Heading", HeadingHeight);
            Text title = Write(block, caption, HeadingSize);
            title.font = UiFactory.FontOf(UiFontRole.Heading);
            title.color = UiPalette.BronzeLight;
            float taken = title.preferredWidth / UiMetrics.Scale + 8f;
            var rule = new Vector4(0f, 0.5f, 1f, 0.5f);
            UiFrame.AddRule(block, rule, new Vector4(taken, -0.5f, 0f, 0.5f), UiPalette.Line);
            return title;
        }

        public static Text Note(RectTransform column, string message)
        {
            RectTransform block = Block(column, "Note", 34f);
            Text text = Write(block, message, 12f, TextAnchor.UpperLeft);
            text.color = UiPalette.Muted;
            return text;
        }

        public static void Divider(RectTransform block)
        {
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            UiFrame.AddRule(block, bottom, new Vector4(0f, 0f, 0f, 0.7f), new Color(0f, 0f, 0f, 0.5f));
            UiFrame.AddRule(block, bottom, new Vector4(0f, -0.7f, 0f, 0f), new Color(1f, 1f, 1f, 0.07f));
        }
    }
}
