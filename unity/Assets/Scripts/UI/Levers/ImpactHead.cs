using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ImpactHead
    {
        public static void Add(RectTransform column, string target)
        {
            if (!UiMetrics.IsWide)
            {
                SectionKit.Note(column, LeverNames.Describe(target));
                return;
            }

            RectTransform block = SectionKit.Block(column, "ImpactHead", 46f);
            Image medal = HudMedal.Add(block, LeverNames.Icon(target), 38f);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(medal.rectTransform, left, new Vector4(2f, -19f, 40f, 19f));
            Text title = LeverArt.Write(block, LeverNames.Label(target), 15f, new Vector4(50f, 20f, 0f, -2f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            LeverArt.Write(block, LeverNames.Describe(target), 12f, new Vector4(50f, 2f, 0f, -24f)).color =
                UiPalette.Muted;
        }
    }
}
