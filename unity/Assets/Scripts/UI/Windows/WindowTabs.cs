using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WindowTabs
    {
        private const float TabPadding = 24f;
        private const float TabSpacing = 3f;
        private const float FontSize = 14f;

        private readonly RectTransform _strip;
        private readonly ScrollRect _scroll;

        public WindowTabs(Transform parent)
        {
            RectTransform view = UiFactory.Panel(parent, "Tabs", Color.clear);
            view.gameObject.AddComponent<RectMask2D>();
            _scroll = view.gameObject.AddComponent<ScrollRect>();
            _scroll.vertical = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _strip = new GameObject("Strip", typeof(RectTransform)).GetComponent<RectTransform>();
            _strip.SetParent(view, false);
            SetUpStrip();
            _scroll.content = _strip;
            View = view;
        }

        public RectTransform View { get; }

        public void Show(int screen, int chosen, Action<int> onPick)
        {
            HudUi.Clear(_strip);
            for (int index = 0; index < ScreenCatalog.TabsOf(screen).Count; index++)
            {
                int picked = index;
                Add(ScreenCatalog.TabsOf(screen)[index], index == chosen, () => onPick(picked));
            }
        }

        public void Rewind() => _scroll.horizontalNormalizedPosition = 0f;

        private void SetUpStrip()
        {
            _strip.anchorMin = Vector2.zero;
            _strip.anchorMax = new Vector2(0f, 1f);
            _strip.pivot = new Vector2(0f, 0.5f);
            _strip.sizeDelta = Vector2.zero;
            HorizontalLayoutGroup row = HudUi.Row(_strip.gameObject, UiMetrics.Units(TabSpacing), 0);
            row.childAlignment = TextAnchor.LowerLeft;
            var fitter = _strip.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private void Add(string caption, bool isChosen, Action onClick)
        {
            RectTransform tab = UiFactory.Panel(_strip, "Tab", Color.white);
            UiSkin.Sliced(tab.GetComponent<Image>(), isChosen ? "tab_pilih" : "tab");
            Button button = tab.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => UiSound.Cue("jendela:tab"));
            button.onClick.AddListener(() => onClick());
            Color color = isChosen ? UiPalette.Text : UiPalette.Muted;
            Text label = UiFactory.Label(
                tab,
                "Label",
                caption,
                UiMetrics.Font(FontSize),
                TextAnchor.MiddleCenter,
                color
            );
            label.font = UiFactory.FontOf(UiFontRole.Label);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            UiFactory.Stretch(label.rectTransform);
            HudUi.Size(tab.gameObject, label.preferredWidth + UiMetrics.Units(TabPadding), 0f);
        }
    }
}
