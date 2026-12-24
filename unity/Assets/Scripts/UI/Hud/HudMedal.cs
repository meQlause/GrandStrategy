using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class HudMedal
    {
        public static Image Add(Transform parent, string icon, float size)
        {
            Image medal = LeverArt.Piece(parent, "medali");
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            float half = size / 2f;
            UiPlace.Set(medal.rectTransform, left, new Vector4(0f, -half, size, half));
            Image face = LeverArt.Icon(medal.transform, icon, UiPalette.Bronze);
            float inset = size * 0.22f;
            var whole = new Vector4(0f, 0f, 1f, 1f);
            UiPlace.Set(face.rectTransform, whole, new Vector4(inset, inset, -inset, -inset));
            return medal;
        }

        public static Button Button(Transform parent, string name, string icon, Action onTap)
        {
            Button button = LeverArt.Hit(parent, name, onTap);
            Image medal = Add(button.transform, icon, 36f);
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(medal.rectTransform, middle, new Vector4(-18f, -18f, 18f, 18f));
            return button;
        }
    }
}
