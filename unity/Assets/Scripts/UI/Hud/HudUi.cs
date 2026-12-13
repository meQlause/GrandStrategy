using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class HudUi
    {
        public static Color Col(string hex) => HudStyle.Current.Of(hex);

        public static Text Txt(Transform parent, string text, int size, string colorHex, bool isBold = false)
        {
            Text label = UiFactory.Label(parent, "Txt", text, size, TextAnchor.MiddleLeft, Col(colorHex));
            label.fontStyle = isBold ? FontStyle.Bold : FontStyle.Normal;
            label.raycastTarget = false;
            return label;
        }

        public static LayoutElement Size(GameObject target, float width, float height, float flexW = 0f)
        {
            LayoutElement element = target.GetComponent<LayoutElement>() ?? target.AddComponent<LayoutElement>();
            element.preferredWidth = width;
            element.preferredHeight = height;
            element.flexibleWidth = flexW;
            return element;
        }

        public static HorizontalLayoutGroup Row(GameObject target, float spacing, int pad)
        {
            HorizontalLayoutGroup group = target.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(pad, pad, pad, pad);
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = true;
            group.childAlignment = TextAnchor.MiddleLeft;
            return group;
        }

        public static VerticalLayoutGroup Column(GameObject target, float spacing, int pad)
        {
            VerticalLayoutGroup group = target.AddComponent<VerticalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(pad, pad, pad, pad);
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return group;
        }

        public static RectTransform Block(Transform parent, string name, string fillHex, string borderHex = null)
        {
            Color fill = Col(fillHex);
            return borderHex == null
                ? UiFactory.Panel(parent, name, fill)
                : UiFactory.BorderedPanel(parent, name, fill, Col(borderHex));
        }

        public static void Anchor(RectTransform rect, float minX, float minY, float maxX, float maxY)
        {
            rect.anchorMin = new Vector2(minX, minY);
            rect.anchorMax = new Vector2(maxX, maxY);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static Button Tap(RectTransform block)
        {
            Button button = block.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            return button;
        }

        public static void Clear(Transform parent)
        {
            for (int index = parent.childCount - 1; index >= 0; index--)
            {
                Object.Destroy(parent.GetChild(index).gameObject);
            }
        }
    }
}
