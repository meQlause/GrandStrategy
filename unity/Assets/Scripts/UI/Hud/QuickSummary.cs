using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class QuickSummary
    {
        private readonly GameObject _root;
        private readonly Text _body;

        public QuickSummary(Transform parent)
        {
            HudStyle style = HudStyle.Current;
            RectTransform blocker = UiFactory.Panel(parent, "SummaryBlocker", new Color(0f, 0f, 0f, 0.01f));
            UiFactory.Stretch(blocker);
            HudUi.Tap(blocker).onClick.AddListener(Hide);
            RectTransform card = HudUi.Block(blocker, "SummaryCard", style.colors.selected);
            UiSkin.Sliced(card.GetComponent<Image>(), "keterangan");
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(style.sizes.summaryWidth, style.sizes.summaryHeight);
            _body = HudUi.Txt(card, string.Empty, style.sizes.bodyFont, style.colors.text);
            _body.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Stretch(_body.rectTransform, 14f, 10f);
            _root = blocker.gameObject;
            _root.SetActive(false);
        }

        public bool IsOpen => _root.activeSelf;

        public void Show(string text)
        {
            _body.text = text;
            _root.transform.SetAsLastSibling();
            _root.SetActive(true);
        }

        public void Hide()
        {
            _root.SetActive(false);
        }
    }
}
