using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class UiFrame
    {
        private const float ShadowOutset = 17f;
        private const float BorderOutset = 7f;
        private const float GlossHeight = 120f;

        public static void Add(RectTransform panel)
        {
            AddShadow(panel);
            AddGloss(panel);
            AddBorder(panel);
        }

        public static void AddShadow(RectTransform panel)
        {
            Image shadow = Layer(panel, "Shadow", ShadowOutset);
            UiSkin.Sliced(shadow, "bayangan");
            shadow.fillCenter = false;
        }

        public static void AddGloss(RectTransform panel)
        {
            Image gloss = Layer(panel, "Gloss", 0f);
            UiSkin.Simple(gloss, "kilau_panel");
            gloss.rectTransform.anchorMin = new Vector2(0f, 1f);
            gloss.rectTransform.offsetMin = new Vector2(0f, -UiMetrics.Units(GlossHeight));
        }

        public static void AddFootGloss(RectTransform foot) => UiSkin.Simple(Layer(foot, "Gloss", 0f), "kilau_kaki");

        public static void AddRule(RectTransform panel, Vector4 anchors, Vector4 box, Color color)
        {
            Image rule = Layer(panel, "Rule", 0f);
            rule.color = color;
            UiPlace.Set(rule.rectTransform, anchors, box);
        }

        public static void AddBorder(RectTransform panel)
        {
            Image border = Layer(panel, "Border", BorderOutset);
            UiSkin.Sliced(border, "bingkai_jendela");
            border.fillCenter = false;
        }

        private static Image Layer(RectTransform panel, string name, float outset)
        {
            var layer = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            layer.transform.SetParent(panel, false);
            layer.GetComponent<LayoutElement>().ignoreLayout = true;
            var image = layer.GetComponent<Image>();
            image.raycastTarget = false;
            UiFactory.Stretch(image.rectTransform, -UiMetrics.Units(outset), -UiMetrics.Units(outset));
            return image;
        }
    }
}
