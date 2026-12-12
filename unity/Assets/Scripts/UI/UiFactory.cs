using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public static class UiFactory
    {
        public static readonly Color PaperDark = new Color(0.91f, 0.85f, 0.72f, 0.96f);
        public static readonly Color PaperPanel = new Color(0.965f, 0.925f, 0.824f, 0.96f);
        public static readonly Color BorderInk = new Color(0.227f, 0.176f, 0.122f, 0.88f);
        public static readonly Color AccentGold = new Color(0.647f, 0.125f, 0.110f, 1f);
        public static readonly Color AccentGood = new Color(0.231f, 0.420f, 0.227f, 1f);
        public static readonly Color ButtonBg = new Color(0.953f, 0.902f, 0.776f, 0.98f);
        public static readonly Color ButtonActive = new Color(0.227f, 0.176f, 0.122f, 1f);
        public static readonly Color TextLight = new Color(0.165f, 0.125f, 0.086f, 1f);
        public static readonly Color TextOnDark = new Color(0.965f, 0.925f, 0.824f, 1f);
        public static readonly Color TextMuted = new Color(0.420f, 0.353f, 0.267f, 1f);

        private static Font _font;

        public static Font DefaultFont()
        {
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return _font;
        }

        public static RectTransform Panel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        public static RectTransform BorderedPanel(Transform parent, string name, Color color, Color? border = null)
        {
            RectTransform rt = Panel(parent, name, color);
            Outline outline = rt.gameObject.AddComponent<Outline>();
            outline.effectColor = border ?? BorderInk;
            outline.effectDistance = new Vector2(2f, -2f);
            return rt;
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
            ui.font = DefaultFont();
            ui.text = text;
            ui.fontSize = size;
            ui.color = color ?? TextLight;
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
            int fontSize = 18,
            string iconName = null
        )
        {
            Color fill = bg ?? ButtonBg;
            bool isDarkFill = fill.r * 0.299f + fill.g * 0.587f + fill.b * 0.114f < 0.45f;
            RectTransform rt = BorderedPanel(parent, name, fill, BorderInk);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            Sprite sp = !string.IsNullOrEmpty(iconName) ? Resources.Load<Sprite>("UI/" + iconName) : null;
            if (sp != null)
            {
                var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
                h.padding = new RectOffset(8, 8, 4, 4);
                h.spacing = 6f;
                h.childAlignment = TextAnchor.MiddleCenter;
                h.childControlWidth = true;
                h.childControlHeight = true;
                h.childForceExpandWidth = false;
                h.childForceExpandHeight = false;

                var icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(rt, false);
                var img = icGo.GetComponent<Image>();
                img.sprite = sp;
                img.preserveAspect = true;
                var ile = icGo.AddComponent<LayoutElement>();
                ile.preferredWidth = 34f;
                ile.preferredHeight = 34f;

                Text lbl = Label(
                    rt,
                    "Label",
                    caption,
                    fontSize,
                    TextAnchor.MiddleLeft,
                    fg ?? (isDarkFill ? TextOnDark : TextLight)
                );
                lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                return btn;
            }

            Text plainLbl = Label(
                rt,
                "Label",
                caption,
                fontSize,
                TextAnchor.MiddleCenter,
                fg ?? (isDarkFill ? TextOnDark : TextLight)
            );
            Stretch(plainLbl.rectTransform, 6f, 3f);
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

            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.color = active ? ButtonActive : ButtonBg;
            }

            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                txt.color = active ? TextOnDark : TextLight;
            }
        }

        public static void Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }
    }
}
