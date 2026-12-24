using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ActionRow
    {
        private const float Height = 47f;

        public static void Add(RectTransform column, ActionSpec spec, string name = "")
        {
            RectTransform block = SectionKit.Block(column, "Action_" + spec.Title, Height);
            Button row = LeverArt.Hit(block, name.Length > 0 ? name : "Act_" + spec.Title, spec.Run);
            UiFactory.Stretch(row.GetComponent<RectTransform>());
            Image face = row.GetComponent<Image>();
            UiSkin.Sliced(face, spec.IsLocked ? "baris_aksi_mati" : "baris_aksi");
            row.interactable = !spec.IsLocked;
            Medal(row.transform, spec);
            Color tone = spec.IsLocked ? UiPalette.Muted : UiPalette.Text;
            float right = spec.Cost.Length > 0 ? -70f : -8f;
            float low = spec.Line.Length > 0 || spec.Lock.Length > 0 ? 21f : 4f;
            float high = low > 4f ? -3f : -4f;
            Text title = Line(row.transform, spec.Title, 14f, new Vector4(50f, low, right, high));
            title.font = UiFactory.FontOf(UiFontRole.Strong);
            title.color = tone;
            string under = spec.Lock.Length > 0 ? spec.Lock : spec.Line;
            Line(row.transform, under, 12f, new Vector4(50f, 4f, right, -24f)).color = UiPalette.Muted;
            if (spec.Cost.Length > 0)
            {
                Cost(row.transform, spec.Cost);
            }
        }

        private static void Medal(Transform row, ActionSpec spec)
        {
            Image medal = LeverArt.Piece(row, "medali");
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(medal.rectTransform, left, new Vector4(8f, -17f, 42f, 17f));
            string name = spec.IsLocked ? "terkunci" : spec.Icon;
            Image icon = LeverArt.Icon(medal.transform, name, UiPalette.Bronze);
            var whole = new Vector4(0f, 0f, 1f, 1f);
            UiPlace.Set(icon.rectTransform, whole, new Vector4(8f, 8f, -8f, -8f));
        }

        private static Text Line(Transform row, string value, float size, Vector4 box)
        {
            Text text = LeverArt.Write(row, value, size, box);
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            text.resizeTextForBestFit = true;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static void Cost(Transform row, string value)
        {
            var right = new Vector4(1f, 0f, 1f, 1f);
            RectTransform area = SectionKit.Area(row, "Cost", right, new Vector4(-70f, 0f, -10f, 0f));
            Text text = SectionKit.Write(area, value, 14f, TextAnchor.MiddleRight);
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.color = UiPalette.BronzeLight;
        }
    }
}
