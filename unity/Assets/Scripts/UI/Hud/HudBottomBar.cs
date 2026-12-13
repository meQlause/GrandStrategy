using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudBottomBar
    {
        private static readonly string[] Names = { "Negara", "Ekonomi", "Militer", "Riset", "Dunia" };

        private readonly Image[] _faces = new Image[Names.Length];
        private readonly Image[] _marks = new Image[Names.Length];

        public static string NameOf(int index) => Names[index];

        public static int Count => Names.Length;

        public void Build(Transform root, Action<int> onPick)
        {
            HudStyle style = HudStyle.Current;
            RectTransform bar = HudUi.Block(root, "BottomBar", style.colors.ink);
            HudUi.Anchor(bar, 0.004f, 0.004f, 0.996f, style.sizes.bottomBarMaxY);
            HudUi.Row(bar.gameObject, 8f, 8).childForceExpandWidth = true;
            float minHeight = UiTouchSettings.Current.minTouchHeight;
            for (int index = 0; index < Names.Length; index++)
            {
                int picked = index;
                RectTransform face = HudUi.Block(bar, "Nav_" + Names[index], style.colors.paper);
                HudUi.Size(face.gameObject, 0f, minHeight, 1f);
                HudUi.Tap(face).onClick.AddListener(() => onPick(picked));
                _faces[index] = face.GetComponent<Image>();
                Text label = HudUi.Txt(face, Names[index], style.sizes.navFont, style.colors.text, true);
                label.alignment = TextAnchor.MiddleCenter;
                UiFactory.Stretch(label.rectTransform);
                RectTransform mark = UiFactory.Panel(face, "Mark", Color.clear);
                HudUi.Anchor(mark, 0f, 0f, 1f, 0.1f);
                _marks[index] = mark.GetComponent<Image>();
            }
        }

        public void SetActive(int active)
        {
            HudStyle style = HudStyle.Current;
            for (int index = 0; index < _faces.Length; index++)
            {
                bool isOn = index == active;
                _faces[index].color = style.Of(isOn ? style.colors.navActive : style.colors.paper);
                _marks[index].color = isOn ? style.Of(style.colors.accent) : Color.clear;
            }
        }
    }
}
