using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class MeterRow
    {
        private const float Size = 13f;
        private const float BarFrom = 0.4f;
        private const float BarTo = 0.61f;
        private const float WordFrom = 0.74f;

        private readonly RectTransform _fill;
        private readonly RectTransform _mark;
        private readonly Text _value;
        private readonly Text _word;

        public MeterRow(RectTransform column, string icon, string name)
        {
            Root = SectionKit.Block(column, "Meter_" + name, Height);
            SectionKit.Divider(Root);
            Image image = LeverArt.Icon(Root, icon, UiPalette.Bronze);
            var middle = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(image.rectTransform, middle, new Vector4(0f, -8f, 16f, 8f));
            RectTransform label = Cell(0f, BarFrom);
            label.offsetMin = new Vector2(UiMetrics.Units(23f), 0f);
            SectionKit.Write(label, name, Size);
            RectTransform track = UiFactory.Panel(Root, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            UiPlace.Set(track, new Vector4(BarFrom, 0.5f, BarTo, 0.5f), new Vector4(0f, -4.5f, 0f, 4.5f));
            _fill = UiFactory.Panel(track, "Fill", Color.white);
            UiSkin.Sliced(_fill.GetComponent<Image>(), "batang_isi");
            _mark = SectionKit.Area(track, "Mark", new Vector4(0f, 0f, 0f, 1f), new Vector4(-0.75f, -3f, 0.75f, 3f));
            _mark.gameObject.SetActive(false);
            _value = SectionKit.Write(Cell(BarTo, WordFrom), string.Empty, Size, TextAnchor.MiddleRight);
            _value.font = UiFactory.FontOf(UiFontRole.Strong);
            _word = SectionKit.Write(Cell(WordFrom, 1f), string.Empty, 12f, TextAnchor.MiddleRight);
            _word.color = UiPalette.Muted;
            _word.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        public static float Height => UiMetrics.IsWide ? 26f : 30f;

        public RectTransform Root { get; }

        public void Show(double share, string word) =>
            Show(share, (ChartFormat.Value(ChartUnit.Percent, share), word), ChartColors.Pick(0));

        public void Show(double share, (string Value, string Word) caption, Color tone)
        {
            HudUi.Anchor(_fill, 0f, 0f, Mathf.Clamp01((float)share), 1f);
            _fill.GetComponent<Image>().color = tone;
            _value.text = caption.Value;
            _word.text = caption.Word;
        }

        public void Mark(double share)
        {
            _mark.gameObject.SetActive(share > 0.0);
            float spot = Mathf.Clamp01((float)share);
            _mark.anchorMin = new Vector2(spot, 0f);
            _mark.anchorMax = new Vector2(spot, 1f);
            _mark.GetComponent<Image>().color = UiPalette.Bad;
        }

        private RectTransform Cell(float from, float upTo) =>
            SectionKit.Area(Root, "Cell", new Vector4(from, 0f, upTo, 1f), Vector4.zero);
    }
}
