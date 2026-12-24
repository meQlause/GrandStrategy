using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class FootEffects
    {
        private const float Left = -470f;
        private const float Width = 68f;

        private static readonly string[] Names = { "Stabilitas", "Kepuasan", "Kepercayaan", "Utang" };

        private readonly RectTransform _area;
        private readonly Text[] _values = new Text[Names.Length];

        public FootEffects(RectTransform foot)
        {
            var right = new Vector4(1f, 0f, 1f, 1f);
            var box = new Vector4(Left, 0f, Left + (Width * Names.Length), 0f);
            _area = SectionKit.Area(foot, "Effects", right, box);
            for (int index = 0; index < Names.Length; index++)
            {
                var slot = new Vector4(index / 4f, 0f, (index + 1) / 4f, 1f);
                Text head = Cell(_area, slot, new Vector4(0f, 24f, 0f, -4f));
                head.text = Names[index];
                head.color = UiPalette.Muted;
                _values[index] = Cell(_area, slot, new Vector4(0f, 6f, 0f, -24f));
                _values[index].font = UiFactory.FontOf(UiFontRole.Strong);
            }
        }

        public void Show(string[] values)
        {
            _area.gameObject.SetActive(values.Length == Names.Length);
            for (int index = 0; index < values.Length && index < _values.Length; index++)
            {
                _values[index].color = UiPalette.Text;
                EffectText.Show(_values[index], values[index], index == Names.Length - 1);
            }
        }

        private static Text Cell(RectTransform area, Vector4 slot, Vector4 box)
        {
            RectTransform cell = SectionKit.Area(area, "Cell", slot, box);
            return SectionKit.Write(cell, string.Empty, 12f, TextAnchor.MiddleCenter);
        }
    }
}
