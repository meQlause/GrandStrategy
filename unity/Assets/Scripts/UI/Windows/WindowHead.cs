using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WindowHead
    {
        private const float TitleLeft = 52f;
        private const float TitleLimit = 220f;
        private const float TitleGap = 11f;
        private const float TabsTop = -4f;
        private const float BeforeSwitch = -184f;
        private const float BeforeWhy = -232f;
        private const float BeforeClose = -56f;

        private readonly Image _medalIcon;
        private readonly Text _title;
        private readonly Image _switch;
        private readonly Text _switchText;

        public WindowHead(RectTransform head)
        {
            _medalIcon = BuildMedal(head);
            _title = BuildTitle(head);
            Tabs = new WindowTabs(head);
            Why = BuildButton(head, "?", new Vector4(-228f, 5f, -192f, -5f));
            Automation = BuildButton(head, string.Empty, new Vector4(-178f, 1f, -56f, -1f));
            UiButtonSkin.Bare(Automation);
            _switchText = BuildSwitchText(Automation);
            _switch = BuildSwitch(Automation.transform);
            Close = BuildButton(head, string.Empty, new Vector4(-50f, 1f, -6f, -1f));
            UiButtonSkin.Bare(Close);
            AddIcon(Close.transform, "Ikon/tutup", 18f);
        }

        public WindowTabs Tabs { get; }

        public Button Why { get; }

        public Button Automation { get; }

        public Button Close { get; }

        public void Show(int screen, string title, bool isForeign)
        {
            UiSkin.Simple(_medalIcon, ScreenCatalog.IconOf(screen));
            _medalIcon.color = UiPalette.Bronze;
            _title.text = title;
            bool hasSwitch = screen != ScreenCatalog.World;
            Automation.gameObject.SetActive(hasSwitch);
            Why.gameObject.SetActive(isForeign);
            float right = hasSwitch ? (isForeign ? BeforeWhy : BeforeSwitch) : BeforeClose;
            PlaceTitleAndTabs(right);
        }

        private void PlaceTitleAndTabs(float right)
        {
            float width = Mathf.Min(_title.preferredWidth / UiMetrics.Scale + 1f, TitleLimit);
            UiPlace.Set(
                _title.rectTransform,
                new Vector4(0f, 0f, 0f, 1f),
                new Vector4(TitleLeft, 0f, TitleLeft + width, 0f)
            );
            var box = new Vector4(TitleLeft + width + TitleGap, 0f, right, TabsTop);
            if (UiMetrics.IsWide)
            {
                var below = new Vector4(0f, 0f, 1f, 0f);
                UiPlace.Set(Tabs.View, below, new Vector4(16f, -33f, -16f, -2f));
                return;
            }

            UiPlace.Set(Tabs.View, new Vector4(0f, 0f, 1f, 1f), box);
        }

        public void ShowAutomation(bool isAutomated)
        {
            UiSkin.Simple(_switch, isAutomated ? "sakelar_hidup" : "sakelar_mati");
            _switchText.text = isAutomated ? "Penasihat jalan" : "Kamu pegang";
        }

        private static Image BuildMedal(RectTransform head)
        {
            Image medal = AddIcon(head, "medali", 36f);
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(10f, -18f, 46f, 18f));
            return AddIcon(medal.transform, ScreenCatalog.IconOf(0), 20f);
        }

        private static Image AddIcon(Transform parent, string name, float size)
        {
            Image icon = UiFactory.Panel(parent, "Icon", Color.white).GetComponent<Image>();
            UiSkin.Simple(icon, name);
            icon.raycastTarget = false;
            icon.rectTransform.sizeDelta = Vector2.one * UiMetrics.Units(size);
            return icon;
        }

        private static Image BuildSwitch(Transform button)
        {
            Image image = AddIcon(button, "sakelar_mati", 0f);
            UiPlace.Set(image.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(0f, -6.5f, 26f, 6.5f));
            return image;
        }

        private static Text BuildTitle(RectTransform head)
        {
            Text title = UiFactory.Label(head, "Title", string.Empty, UiMetrics.Font(16f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            title.resizeTextMaxSize = title.fontSize;
            title.resizeTextMinSize = UiMetrics.Font(12f);
            title.resizeTextForBestFit = true;
            return title;
        }

        private static Text BuildSwitchText(Button button)
        {
            Text label = button.GetComponentInChildren<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            label.color = UiPalette.Muted;
            label.font = UiFactory.FontOf(UiFontRole.Body);
            label.fontSize = UiMetrics.Font(13f);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            UiPlace.Set(label.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(34f, 0f, 0f, 0f));
            return label;
        }

        private static Button BuildButton(RectTransform head, string caption, Vector4 box)
        {
            Button button = UiFactory.ActionButton(head, "Head", caption, null, null, null, UiMetrics.Font(14.5f));
            UiPlace.Set(button.GetComponent<RectTransform>(), new Vector4(1f, 0f, 1f, 1f), box);
            return button;
        }
    }
}
