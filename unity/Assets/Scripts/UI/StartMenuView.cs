using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class StartMenuView
    {
        private const float Width = 720f;
        private const float Height = 364f;
        private const float CellGap = 6f;
        private const float Margin = 22f;

        public StartMenuView(Transform parent, int columns)
        {
            Root = BuildCanvas(parent);
            RectTransform back = UiFactory.Panel(Root.transform, "Bg", UiPalette.Well);
            UiFactory.Stretch(back);
            RectTransform card = UiFactory.BorderedPanel(back, "Card", UiPalette.Panel);
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(card, middle, new Vector4(-Width / 2f, -Height / 2f, Width / 2f, Height / 2f));
            BuildTexts(card);
            Seed = Button(card, "SeedBtn", new Vector4(410f, 52f, 534f, 88f));
            Scale = Button(card, "ScaleBtn", new Vector4(542f, 52f, Width - Margin, 88f));
            Search = BuildSearch(card);
            List = BuildList(card, columns);
            float low = Height - 62f;
            Start = Button(card, "StartBtn", new Vector4(Margin, low, 402f, Height - 18f), "Mulai kampanye");
            Continue = Button(
                card,
                "ContinueBtn",
                new Vector4(410f, low, Width - Margin, Height - 18f),
                "Lanjutkan simpanan"
            );
        }

        public GameObject Root { get; }

        public Text Picked { get; private set; }

        public Button Seed { get; }

        public Button Scale { get; }

        public InputField Search { get; }

        public RectTransform List { get; }

        public Button Start { get; }

        public Button Continue { get; }

        private static GameObject BuildCanvas(Transform parent)
        {
            var canvasObject = new GameObject(
                "StartMenuCanvas",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster)
            );
            canvasObject.transform.SetParent(parent, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvasObject;
        }

        private static void Place(RectTransform rect, Vector4 box)
        {
            var corner = new Vector4(0f, 1f, 0f, 1f);
            UiPlace.Set(rect, corner, new Vector4(box.x, -box.w, box.z, -box.y));
        }

        private static Button Button(RectTransform card, string name, Vector4 box, string caption = "")
        {
            Button button = UiFactory.ActionButton(card, name, caption, null, null, null, UiMetrics.Font(14f));
            Place(button.GetComponent<RectTransform>(), box);
            return button;
        }

        private void BuildTexts(RectTransform card)
        {
            Text title = UiFactory.Heading(card, "Title", "GRAND STRATEGY · DUNIA TAHUN 2000", UiMetrics.Font(20f));
            title.alignment = TextAnchor.MiddleCenter;
            Place(title.rectTransform, new Vector4(Margin, 12f, Width - Margin, 44f));
            Picked = UiFactory.Label(card, "Picked", string.Empty, UiMetrics.Font(14f));
            Place(Picked.rectTransform, new Vector4(Margin, 52f, 402f, 88f));
        }

        private static InputField BuildSearch(RectTransform card)
        {
            RectTransform well = UiFactory.Panel(card, "SearchBg", UiPalette.Well);
            Place(well, new Vector4(Margin, 96f, Width - Margin, 132f));
            InputField input = well.gameObject.AddComponent<InputField>();
            Text text = LeverArt.Write(well, string.Empty, 14f, new Vector4(10f, 0f, -10f, 0f));
            text.supportRichText = false;
            input.textComponent = text;
            Text hint = LeverArt.Write(well, "Cari negara lain", 14f, new Vector4(10f, 0f, -10f, 0f));
            hint.color = UiPalette.Muted;
            input.placeholder = hint;
            return input;
        }

        private static RectTransform BuildList(RectTransform card, int columns)
        {
            RectTransform list = UiFactory.Panel(card, "CountryList", Color.clear);
            Place(list, new Vector4(Margin, 140f, Width - Margin, Height - 70f));
            var grid = list.gameObject.AddComponent<GridLayoutGroup>();
            float width = (Width - (Margin * 2f) - (CellGap * (columns - 1))) / columns;
            grid.cellSize = new Vector2(UiMetrics.Units(width), UiMetrics.Units(44f));
            grid.spacing = new Vector2(UiMetrics.Units(CellGap), UiMetrics.Units(CellGap));
            return list;
        }
    }
}
