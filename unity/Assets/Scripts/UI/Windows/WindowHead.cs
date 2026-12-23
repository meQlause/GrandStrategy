using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WindowHead
    {
        private const float TabsLeft = 236f;
        private const float TabsRight = -250f;

        private readonly Image _medalIcon;
        private readonly Text _title;
        private readonly Text _subtitle;
        private readonly Image _switch;
        private readonly Text _switchText;

        public WindowHead(RectTransform head)
        {
            _medalIcon = BuildMedal(head);
            _title = BuildText(head, 16f, new Vector4(58f, 20f, 232f, -2f));
            _title.font = UiFactory.FontOf(UiFontRole.Title);
            _title.resizeTextMaxSize = _title.fontSize;
            _title.resizeTextMinSize = UiMetrics.Font(12f);
            _title.resizeTextForBestFit = true;
            _subtitle = BuildText(head, 12f, new Vector4(58f, 3f, 232f, -26f));
            _subtitle.color = UiPalette.Muted;
            Tabs = new WindowTabs(head);
            UiPlace.Set(Tabs.View, new Vector4(0f, 0f, 1f, 1f), new Vector4(TabsLeft, 0f, TabsRight, -4f));
            Why = BuildButton(head, "?", new Vector4(-244f, 1f, -200f, -1f));
            Automation = BuildButton(head, string.Empty, new Vector4(-196f, 5f, -60f, -5f));
            _switchText = Automation.GetComponentInChildren<Text>();
            _switch = BuildSwitch(Automation.transform);
            Close = BuildButton(head, string.Empty, new Vector4(-56f, 1f, -12f, -1f));
            AddIcon(Close.transform, "Ikon/tutup", 18f);
        }

        public WindowTabs Tabs { get; }

        public Button Why { get; }

        public Button Automation { get; }

        public Button Close { get; }

        public void Show(int screen, string title, string subtitle)
        {
            UiSkin.Simple(_medalIcon, ScreenCatalog.IconOf(screen));
            _medalIcon.color = UiPalette.Bronze;
            _title.text = title;
            _subtitle.text = subtitle;
            Automation.gameObject.SetActive(screen != ScreenCatalog.World);
        }

        public void ShowAutomation(bool isAutomated)
        {
            UiSkin.Simple(_switch, isAutomated ? "sakelar_hidup" : "sakelar_mati");
            _switchText.text = isAutomated ? "Penasihat jalan" : "Kamu pegang";
        }

        private static Image BuildMedal(RectTransform head)
        {
            Image medal = AddIcon(head, "medali", 36f);
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(16f, -18f, 52f, 18f));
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
            UiPlace.Set(image.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(6f, -8f, 39f, 8f));
            Text label = button.GetComponentInChildren<Text>();
            UiPlace.Set(label.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(40f, 0f, -4f, 0f));
            return image;
        }

        private static Text BuildText(RectTransform head, float size, Vector4 box)
        {
            Text text = UiFactory.Label(head, "Text", string.Empty, UiMetrics.Font(size));
            UiPlace.Set(text.rectTransform, new Vector4(0f, 0f, 0f, 1f), box);
            return text;
        }

        private static Button BuildButton(RectTransform head, string caption, Vector4 box)
        {
            Button button = UiFactory.ActionButton(head, "Head", caption, null, null, null, UiMetrics.Font(14.5f));
            UiPlace.Set(button.GetComponent<RectTransform>(), new Vector4(1f, 0f, 1f, 1f), box);
            return button;
        }
    }
}
