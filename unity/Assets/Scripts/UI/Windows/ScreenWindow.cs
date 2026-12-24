using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ScreenWindow
    {
        private const float BarHeight = 46f;
        private const float TabRow = 33f;

        private RectTransform _body;
        private ScrollRect _leftScroll;
        private ScrollRect _rightScroll;

        private static float HeadHeight => UiMetrics.IsWide ? BarHeight + TabRow : BarHeight;

        private static float FootHeight => UiMetrics.IsWide ? 56f : 48f;

        public ScreenWindow(Transform parent)
        {
            Root = UiFactory.Panel(parent, "ScreenWindow", UiPalette.Panel);
            WindowPlace.Main(Root);
            Fade.Attach(Root);
            UiFrame.AddGloss(Root);
            Head = new WindowHead(BuildBand("Head", 1f, new Vector4(0f, -BarHeight, 0f, 0f)));
            BuildColumns();
            AddRules();
            Foot = new WindowFoot(BuildBand("Foot", 0f, new Vector4(0f, 0f, 0f, FootHeight)));
            UiFrame.AddBorder(Root);
            HideFoot();
            Frame = UiWindow.Attach(Root, null);
        }

        public UiWindow Frame { get; }

        public RectTransform Root { get; }

        public WindowHead Head { get; }

        public WindowFoot Foot { get; }

        public RectTransform Left { get; private set; }

        public RectTransform Right { get; private set; }

        public void ShowFoot(string message, string note = "")
        {
            Foot.Root.SetActive(true);
            Foot.Say(message, note);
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

        private static void Tighten(RectTransform column)
        {
            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = UiMetrics.Units(4f);
        }

        private void AddRules()
        {
            var head = new Vector4(6f, -HeadHeight, -6f, 2f - HeadHeight);
            UiFrame.AddRule(Root, new Vector4(0f, 1f, 1f, 1f), head, UiPalette.BronzeFill);
            var middle = new Vector4(0.5f, 0f, 0.5f, 1f);
            UiFrame.AddRule(_body, middle, new Vector4(-1f, 0f, 0f, 0f), UiPalette.Edge);
            UiFrame.AddRule(_body, middle, new Vector4(0f, 0f, 1f, 0f), UiPalette.Line);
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
            UiPlace.Set(left, new Vector4(0f, 0f, 0.5f, 1f), new Vector4(18f, 12f, -14f, -6f));
            Tighten(Left);
            Right = UiFactory.ScrollBox(_body, "Right", Color.clear, out _rightScroll);
            Tighten(Right);
            var right = _rightScroll.GetComponent<RectTransform>();
            UiPlace.Set(right, new Vector4(0.5f, 0f, 1f, 1f), new Vector4(14f, 12f, -18f, -6f));
        }
    }
}
