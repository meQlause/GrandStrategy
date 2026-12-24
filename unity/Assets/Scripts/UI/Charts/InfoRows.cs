using UnityEngine;

namespace GS.Unity.UI
{
    internal static class InfoRows
    {
        public static void Add(RectTransform column, string name, string value)
        {
            RectTransform block = SectionKit.Block(column, "Info", 27f);
            SectionKit.Divider(block);
            RectTransform left = SectionKit.Area(block, "Name", new Vector4(0f, 0f, 0.4f, 1f), Vector4.zero);
            SectionKit.Write(left, name, 13f).color = UiPalette.Muted;
            RectTransform right = SectionKit.Area(block, "Value", new Vector4(0.4f, 0f, 1f, 1f), Vector4.zero);
            var text = SectionKit.Write(right, value, 13f, TextAnchor.MiddleRight);
            text.font = UiFactory.FontOf(UiFontRole.Label);
        }
    }
}
