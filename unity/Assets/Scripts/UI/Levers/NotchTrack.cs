using GS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class NotchTrack
    {
        private const float FillSeconds = 0.1f;

        public static void Add(RectTransform track, SectionContext context, string target, LeverRange range)
        {
            int current = context.Draft.Current(target);
            int shown = context.Draft.Shown(target);
            float share = 1f / range.Levels.Count;
            for (int index = 0; index < range.Levels.Count; index++)
            {
                Button hit = Slot(track, context, target, index);
                var slot = new Vector4(index * share, 0f, (index + 1) * share, 1f);
                UiPlace.Set(hit.GetComponent<RectTransform>(), slot, Vector4.zero);
                Image notch = LeverArt.Piece(hit.transform, Sprite(index, current, shown));
                var middle = new Vector4(0f, 0.5f, 1f, 0.5f);
                float half = UiMetrics.IsWide ? 8.4f : 11.2f;
                UiPlace.Set(notch.rectTransform, middle, new Vector4(1f, -half, -1f, half));
                if (UiMetrics.IsWide)
                {
                    notch.pixelsPerUnitMultiplier = 5f / UiMetrics.Scale;
                }

                notch.color = hit.interactable ? notch.color : UiPalette.Muted;
                if (index == shown && shown != current)
                {
                    Fill(notch);
                }

                if (index == current)
                {
                    Marker(hit.transform);
                }
            }
        }

        private static Button Slot(RectTransform track, SectionContext context, string target, int index)
        {
            Button hit = LeverArt.Hit(track, "Opt_" + index, () => context.Draft.Pick(target, index));
            hit.interactable = !context.Draft.IsLocked(target, index);
            return hit;
        }

        private static void Fill(Image notch)
        {
            if (Fade.IsEnabled)
            {
                notch.canvasRenderer.SetAlpha(0f);
                notch.CrossFadeAlpha(1f, FillSeconds, true);
            }
        }

        private static void Marker(Transform slot)
        {
            Image mark = LeverArt.Piece(slot, "takik_penanda");
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(mark.rectTransform, middle, new Vector4(-5f, -20f, 5f, -13f));
        }

        private static string Sprite(int index, int current, int shown)
        {
            if (index <= current && index <= shown)
            {
                return "takik_isi";
            }

            if (index <= shown)
            {
                return "takik_naik";
            }

            return index <= current ? "takik_turun" : "takik_kosong";
        }
    }
}
