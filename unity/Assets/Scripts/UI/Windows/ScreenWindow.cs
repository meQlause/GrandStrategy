using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ScreenWindow
    {
        private const float HeadHeight = 46f;
        private const float FootHeight = 48f;

        private RectTransform _body;
        private ScrollRect _leftScroll;
        private ScrollRect _rightScroll;

        public ScreenWindow(Transform parent)
        {
            Root = UiFactory.Panel(parent, "ScreenWindow", UiPalette.Panel);
            HudUi.Anchor(Root, 0f, HudStyle.Current.sizes.bottomBarMaxY, 1f, 1f);
            UiFrame.AddGloss(Root);
            Head = new WindowHead(BuildBand("Head", 1f, new Vector4(0f, -HeadHeight, 0f, 0f)));
            BuildColumns();
            Foot = new WindowFoot(BuildBand("Foot", 0f, new Vector4(0f, 0f, 0f, FootHeight)));
            UiFrame.AddBorder(Root);
            HideFoot();
        }

        public RectTransform Root { get; }

        public WindowHead Head { get; }

        public WindowFoot Foot { get; }

        public RectTransform Left { get; private set; }

        public RectTransform Right { get; private set; }

        public void ShowFoot(string message)
        {
            Foot.Root.SetActive(true);
            Foot.Say(message);
            UiPlace.Set(_body, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, FootHeight, 0f, -HeadHeight));
        }

        public void HideFoot()
        {
            Foot.Root.SetActive(false);
            UiPlace.Set(_body, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 0f, 0f, -HeadHeight));
        }

        public void Rewind()
        {
            _leftScroll.verticalNormalizedPosition = 1f;
            _rightScroll.verticalNormalizedPosition = 1f;
        }

        private RectTransform BuildBand(string name, float edge, Vector4 box)
        {
            RectTransform band = UiFactory.Panel(Root, name, Color.clear);
            UiPlace.Set(band, new Vector4(0f, edge, 1f, edge), box);
            return band;
        }

        private void BuildColumns()
        {
            _body = UiFactory.Panel(Root, "Body", Color.clear);
            Left = UiFactory.ScrollBox(_body, "Left", Color.clear, out _leftScroll);
            var left = _leftScroll.GetComponent<RectTransform>();
            UiPlace.Set(left, new Vector4(0f, 0f, 0.5f, 1f), new Vector4(18f, 12f, -14f, 0f));
            Right = UiFactory.ScrollBox(_body, "Right", Color.clear, out _rightScroll);
            var right = _rightScroll.GetComponent<RectTransform>();
            UiPlace.Set(right, new Vector4(0.5f, 0f, 1f, 1f), new Vector4(14f, 12f, -18f, 0f));
        }
    }
}
