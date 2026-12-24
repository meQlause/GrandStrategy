using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudBottomBar
    {
        private static readonly string[] Names = { "Negara", "Ekonomi", "Militer", "Riset", "Dunia" };

        private readonly Button[] _faces = new Button[Names.Length];
        private readonly Image[] _marks = new Image[Names.Length];

        public static string NameOf(int index) => Names[index];

        public static int Count => Names.Length;

        public void Build(Transform root, Action<int> onPick, Action onCompare, Action onLevers)
        {
            HudStyle style = HudStyle.Current;
            RectTransform bar = HudUi.Block(root, "BottomBar", style.colors.panel);
            HudUi.Anchor(bar, 0.004f, 0.004f, 0.996f, style.sizes.bottomBarMaxY);
            HudUi.Row(bar.gameObject, 8f, 8).childForceExpandWidth = true;
            float minHeight = UiTouchSettings.Current.minTouchHeight;
            for (int index = 0; index < Names.Length; index++)
            {
                int picked = index;
                _faces[index] = UiFactory.ActionButton(
                    bar,
                    "Nav_" + Names[index],
                    Names[index],
                    () => onPick(picked),
                    null,
                    null,
                    style.sizes.navFont
                );
                Transform face = _faces[index].transform;
                HudUi.Size(face.gameObject, 0f, minHeight, 1f);
                RectTransform mark = UiFactory.Panel(face, "Mark", Color.clear);
                HudUi.Anchor(mark, 0f, 0f, 1f, 0.1f);
                _marks[index] = mark.GetComponent<Image>();
            }

            Tool(bar, "AllLevers", "semua_tuas", onLevers);
            Tool(bar, "Compare", "bandingkan", onCompare);
        }

        private static void Tool(RectTransform bar, string name, string icon, Action onClick)
        {
            Button button = UiFactory.ActionButton(bar, name, string.Empty, onClick);
            float side = UiTouchSettings.Current.minTouchHeight;
            HudUi.Size(button.gameObject, side, side);
            Image image = UiFactory.Panel(button.transform, "Icon", Color.white).GetComponent<Image>();
            UiSkin.Simple(image, "Ikon/" + icon);
            image.color = UiPalette.Bronze;
            image.raycastTarget = false;
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(image.rectTransform, middle, new Vector4(-11f, -11f, 11f, 11f));
        }

        public void SetActive(int active)
        {
            HudStyle style = HudStyle.Current;
            for (int index = 0; index < _faces.Length; index++)
            {
                bool isOn = index == active;
                UiFactory.SetButtonActive(_faces[index], isOn);
                _marks[index].color = isOn ? style.Of(style.colors.bronzeLight) : Color.clear;
            }
        }
    }
}
