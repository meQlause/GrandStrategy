using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class NewBadge
    {
        public static void Add(Transform parent, float left)
        {
            var anchor = new Vector4(0f, 0.5f, 0f, 0.5f);
            RectTransform plate = SectionKit.Area(parent, "New", anchor, new Vector4(left, -8f, left + 34f, 8f));
            plate.GetComponent<Image>().color = UiPalette.BronzeLight;
            Text text = SectionKit.Write(plate, "Baru", 12f, TextAnchor.MiddleCenter);
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.color = UiPalette.Edge;
        }
    }
}
