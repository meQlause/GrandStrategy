using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public static class UiFactory
    {
        private const string FontFolder = "UI/Baja/Huruf/";

        public static Font FontOf(UiFontRole role) => Resources.Load<Font>(FontFolder + FontName(role));

        public static RectTransform Panel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            UiSkin.Fill(go.GetComponent<Image>(), color);
            return go.GetComponent<RectTransform>();
        }

        public static RectTransform BorderedPanel(Transform parent, string name, Color color)
        {
            RectTransform rt = Panel(parent, name, color);
            if (color == UiPalette.Panel)
            {
                UiFrame.Add(rt);
            }

            return rt;
        }

        public static Text Heading(Transform parent, string name, string text, int size)
        {
            Text heading = Label(parent, name, text, size, TextAnchor.MiddleLeft, UiPalette.BronzeLight);
            heading.font = FontOf(UiFontRole.Heading);
            return heading;
        }

        public static Text Label(
            Transform parent,
            string name,
            string text,
            int size,
            TextAnchor align = TextAnchor.MiddleLeft,
            Color? color = null
        )
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var ui = go.GetComponent<Text>();
            ui.font = FontOf(UiFontRole.Body);
            ui.text = text;
            ui.fontSize = size;
            ui.color = color ?? UiPalette.Text;
            ui.alignment = align;
            ui.horizontalOverflow = HorizontalWrapMode.Wrap;
            ui.verticalOverflow = VerticalWrapMode.Truncate;
            return ui;
        }

        public static Button ActionButton(
            Transform parent,
            string name,
            string caption,
            Action onClick,
            Color? bg = null,
            Color? fg = null,
            int fontSize = 18
        )
        {
            RectTransform rt = Panel(parent, name, Color.white);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(UiSound.Click);
            btn.onClick.AddListener(() => onClick?.Invoke());
            UiButtonSkin.Apply(btn, bg == UiPalette.Accent);
            Text label = Label(rt, "Label", caption, fontSize, TextAnchor.MiddleCenter, fg ?? UiPalette.Text);
            label.font = FontOf(UiFontRole.Strong);
            Stretch(label.rectTransform, 6f, 3f);
            return btn;
        }

        public static Button CloseButton(
            Transform parent,
            string name,
            string caption,
            Action onClick,
            Color? bg = null,
            Color? fg = null,
            int fontSize = 18
        )
        {
            Button button = ActionButton(parent, name, caption, onClick, bg, fg, fontSize);
            UiTouchSettings.Current.Widen(button.targetGraphic);
            return button;
        }

        public static Image Icon(Transform parent, string name, string iconName)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = Resources.Load<Sprite>("UI/" + iconName);
            img.preserveAspect = true;
            img.enabled = img.sprite != null;
            return img;
        }

        public static RectTransform ScrollBox(Transform parent, string name, Color bg, out ScrollRect scrollRect)
        {
            RectTransform root = Panel(parent, name, bg);
            root.gameObject.AddComponent<RectMask2D>();
            scrollRect = root.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 28f;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(root, false);
            RectTransform content = contentGo.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var v = contentGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(8, 8, 8, 8);
            v.spacing = 8f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            scrollRect.viewport = root;
            scrollRect.content = content;
            return content;
        }

        public static void SetButtonActive(Button btn, bool active)
        {
            if (btn == null)
            {
                return;
            }

            UiButtonSkin.SetChosen(btn, active);
            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                txt.color = active ? UiPalette.BronzeLight : UiPalette.Text;
            }
        }

        public static void Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static string FontName(UiFontRole role)
        {
            switch (role)
            {
                case UiFontRole.Title:
                    return "Archivo-Judul";
                case UiFontRole.Heading:
                    return "Archivo-Subjudul";
                case UiFontRole.Label:
                    return "ArchivoNarrow-600";
                case UiFontRole.Strong:
                    return "ArchivoNarrow-700";
                default:
                    return "ArchivoNarrow-500";
            }
        }
    }
}
