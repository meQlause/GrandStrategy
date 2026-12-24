using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class LeverArt
    {
        public static Image Icon(Transform parent, string name, Color tone)
        {
            Image image = UiFactory.Panel(parent, "Icon", Color.white).GetComponent<Image>();
            UiSkin.Simple(image, "Ikon/" + name);
            image.color = tone;
            image.raycastTarget = false;
            image.preserveAspect = true;
            return image;
        }

        public static Image Piece(Transform parent, string sprite)
        {
            Image image = UiFactory.Panel(parent, sprite, Color.white).GetComponent<Image>();
            if (sprite.StartsWith("takik_", StringComparison.Ordinal) && sprite != "takik_penanda")
            {
                UiSkin.Sliced(image, sprite);
            }
            else
            {
                UiSkin.Simple(image, sprite);
            }

            image.raycastTarget = false;
            return image;
        }

        public static Button Hit(Transform parent, string name, Action onPick)
        {
            Button button = UiFactory.ActionButton(parent, name, string.Empty, onPick);
            UiButtonSkin.Bare(button);
            return button;
        }

        public static Text Write(Transform parent, string value, float size, Vector4 box)
        {
            var whole = new Vector4(0f, 0f, 1f, 1f);
            RectTransform area = SectionKit.Area(parent, "Label", whole, box);
            return SectionKit.Write(area, value, size);
        }
    }
}
