using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class SheetWindow
    {
        private const float HeadHeight = 46f;
        private const float FootHeight = 48f;

        private readonly RectTransform _root;
        private readonly Image _icon;
        private readonly Text _title;
        private readonly ScrollRect _scroll;

        public SheetWindow(Transform parent, bool isSide)
        {
            _root = UiFactory.Panel(parent, "SheetWindow", UiPalette.Panel);
            if (isSide)
            {
                WindowPlace.Side(_root);
            }
            else
            {
                WindowPlace.Main(_root);
            }

            Fade.Attach(_root);
            UiFrame.AddGloss(_root);
            _icon = BuildMedal();
            _title = BuildTitle();
            Body = UiFactory.ScrollBox(_root, "Body", Color.clear, out _scroll);
            var area = _scroll.GetComponent<RectTransform>();
            UiPlace.Set(area, new Vector4(0f, 0f, 1f, 1f), new Vector4(15f, 10f, -15f, -HeadHeight - 6f));
            Tighten(Body);
            var rule = new Vector4(6f, -HeadHeight, -6f, 2f - HeadHeight);
            UiFrame.AddRule(_root, new Vector4(0f, 1f, 1f, 1f), rule, UiPalette.BronzeFill);
            BuildClose();
            UiFrame.AddBorder(_root);
            UiWindow.Attach(_root, Hide);
            _root.gameObject.SetActive(false);
        }

        public RectTransform Body { get; }

        public Action Closed { get; set; }

        public WindowFoot AddFoot()
        {
            RectTransform foot = UiFactory.Panel(_root, "Foot", UiPalette.Panel);
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            UiPlace.Set(foot, bottom, new Vector4(3f, 3f, -3f, FootHeight));
            PlaceBody(FootHeight + 4f);
            return new WindowFoot(foot);
        }

        public void ShowFoot(WindowFoot foot, bool isShown)
        {
            foot.Root.SetActive(isShown);
            PlaceBody(isShown ? FootHeight + 4f : 10f);
        }

        public bool IsOpen => _root.gameObject.activeSelf;

        public void Open(string icon, string title)
        {
            if (!IsOpen)
            {
                UiSound.Cue("jendela:buka");
            }

            UiSkin.Simple(_icon, "Ikon/" + icon);
            _icon.color = UiPalette.Bronze;
            _title.text = title;
            _root.gameObject.SetActive(true);
            _root.SetAsLastSibling();
        }

        public void Clear() => HudUi.Clear(Body);

        public void Rewind() => _scroll.verticalNormalizedPosition = 1f;

        public void Hide()
        {
            if (!IsOpen)
            {
                return;
            }

            UiSound.Cue("jendela:tutup");
            _root.gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void PlaceBody(float low)
        {
            var area = _scroll.GetComponent<RectTransform>();
            var box = new Vector4(15f, low, -15f, -HeadHeight - 6f);
            UiPlace.Set(area, new Vector4(0f, 0f, 1f, 1f), box);
        }

        private static void Tighten(RectTransform column)
        {
            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = UiMetrics.Units(4f);
        }

        private Image BuildMedal()
        {
            Image medal = UiFactory.Panel(_root, "Medal", Color.white).GetComponent<Image>();
            UiSkin.Simple(medal, "medali");
            var corner = new Vector4(0f, 1f, 0f, 1f);
            UiPlace.Set(medal.rectTransform, corner, new Vector4(10f, -41f, 46f, -5f));
            Image icon = UiFactory.Panel(medal.transform, "Icon", Color.white).GetComponent<Image>();
            UiPlace.Set(icon.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(8f, 8f, -8f, -8f));
            return icon;
        }

        private Text BuildTitle()
        {
            Text title = UiFactory.Label(_root, "Title", string.Empty, UiMetrics.Font(16f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            var top = new Vector4(0f, 1f, 1f, 1f);
            UiPlace.Set(title.rectTransform, top, new Vector4(52f, -HeadHeight, -48f, 0f));
            title.verticalOverflow = VerticalWrapMode.Overflow;
            title.resizeTextMaxSize = title.fontSize;
            title.resizeTextMinSize = UiMetrics.Font(12f);
            title.resizeTextForBestFit = true;
            return title;
        }

        private void BuildClose()
        {
            Button close = UiFactory.ActionButton(_root, "CloseSheet", string.Empty, Hide);
            UiButtonSkin.Bare(close);
            var corner = new Vector4(1f, 1f, 1f, 1f);
            UiPlace.Set(close.GetComponent<RectTransform>(), corner, new Vector4(-50f, -45f, -6f, -1f));
            Image cross = UiFactory.Panel(close.transform, "Icon", Color.white).GetComponent<Image>();
            UiSkin.Simple(cross, "Ikon/tutup");
            cross.raycastTarget = false;
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(cross.rectTransform, middle, new Vector4(-9f, -9f, 9f, 9f));
        }
    }
}
