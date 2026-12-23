using UnityEngine;

namespace GS.Unity.UI
{
    internal static class UiPlace
    {
        public static void Set(RectTransform rect, Vector4 anchors, Vector4 design)
        {
            rect.anchorMin = new Vector2(anchors.x, anchors.y);
            rect.anchorMax = new Vector2(anchors.z, anchors.w);
            rect.offsetMin = new Vector2(UiMetrics.Units(design.x), UiMetrics.Units(design.y));
            rect.offsetMax = new Vector2(UiMetrics.Units(design.z), UiMetrics.Units(design.w));
        }
    }
}
