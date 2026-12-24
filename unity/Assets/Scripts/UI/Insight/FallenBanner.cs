using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class FallenBanner
    {
        private const float Height = 92f;

        public static void Add(RectTransform column, string title, string line)
        {
            RectTransform block = SectionKit.Block(column, "Fallen", Height);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 6f, 0f, 0f));
            UiFrame.AddRule(well, new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 0f, 4f, 0f), UiPalette.Bad);
            Image icon = LeverArt.Icon(well, "peringatan", UiPalette.Bad);
            UiPlace.Set(icon.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(22f, -23f, 68f, 23f));
            Text head = LeverArt.Write(well, title, 20f, new Vector4(88f, 42f, -12f, -8f));
            head.font = UiFactory.FontOf(UiFontRole.Title);
            head.color = UiPalette.Bad;
            Text body = LeverArt.Write(well, line, 13f, new Vector4(88f, 6f, -12f, -42f));
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
        }
    }
}
