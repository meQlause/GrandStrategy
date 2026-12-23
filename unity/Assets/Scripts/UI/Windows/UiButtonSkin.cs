using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class UiButtonSkin
    {
        private const string Normal = "tombol";
        private const string Primary = "tombol_utama";

        public static void Apply(Button button, bool isPrimary)
        {
            string name = isPrimary ? Primary : Normal;
            var image = button.GetComponent<Image>();
            UiSkin.Sliced(image, name);
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                pressedSprite = UiSkin.Load(name + "_tekan"),
                disabledSprite = UiSkin.Load(name + "_mati"),
            };
        }

        public static void Bare(Button button)
        {
            var image = button.GetComponent<Image>();
            image.sprite = null;
            image.color = Color.clear;
            button.transition = Selectable.Transition.None;
        }

        public static void SetChosen(Button button, bool isChosen)
        {
            UiSkin.Sliced(button.GetComponent<Image>(), isChosen ? Normal + "_tekan" : Normal);
        }
    }
}
