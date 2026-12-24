using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class FactBoxes
    {
        private const float Height = 66f;
        private const float Gap = 3f;

        private readonly Text[] _values;
        private readonly Text[] _notes;

        public FactBoxes(RectTransform column, params string[] names)
        {
            RectTransform block = SectionKit.Block(column, "Facts", Height);
            _values = new Text[names.Length];
            _notes = new Text[names.Length];
            for (int index = 0; index < names.Length; index++)
            {
                var slot = new Vector4(index / (float)names.Length, 0f, (index + 1f) / names.Length, 1f);
                float left = index == 0 ? 0f : Gap;
                float right = index == names.Length - 1 ? 0f : -Gap;
                RectTransform well = SectionKit.Well(block, slot, new Vector4(left, 4f, right, 0f));
                Line(well, 12f, new Vector4(9f, 41f, -5f, -5f)).text = names[index];
                _values[index] = Line(well, 18f, new Vector4(9f, 20f, -5f, -19f));
                _values[index].font = UiFactory.FontOf(UiFontRole.Strong);
                _values[index].color = UiPalette.Text;
                _notes[index] = Line(well, 12f, new Vector4(9f, 5f, -5f, -41f));
            }
        }

        public void Show(int index, string value, string note) => Show(index, (value, note), UiPalette.Text);

        public void Show(int index, (string Value, string Note) caption, Color tone)
        {
            _values[index].text = caption.Value;
            _values[index].color = tone;
            _notes[index].text = caption.Note;
        }

        private static Text Line(RectTransform well, float size, Vector4 box)
        {
            Text text = LeverArt.Write(well, string.Empty, size, box);
            text.color = UiPalette.Muted;
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            text.resizeTextForBestFit = true;
            return text;
        }
    }
}
