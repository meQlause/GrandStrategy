using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class CollapseSteps
    {
        private const float Height = 46f;

        private static readonly string[] Names =
        {
            "Gaji menunggak",
            "Daerah bergolak",
            "Ambang pecah",
            "Perang saudara",
        };

        private readonly Image[] _dots = new Image[Names.Length];
        private readonly Text[] _names = new Text[Names.Length];
        private readonly RectTransform _fill;

        public CollapseSteps(RectTransform column)
        {
            RectTransform block = SectionKit.Block(column, "Steps", Height);
            float half = 0.5f / Names.Length;
            RectTransform track = UiFactory.Panel(block, "Track", UiPalette.Edge);
            UiPlace.Set(track, new Vector4(half, 1f, 1f - half, 1f), new Vector4(0f, -15f, 0f, -12f));
            _fill = UiFactory.Panel(track, "Fill", UiPalette.Bad);
            for (int index = 0; index < Names.Length; index++)
            {
                float spot = (index + 0.5f) / Names.Length;
                _dots[index] = LeverArt.Piece(block, "permata_kosong");
                var top = new Vector4(spot, 1f, spot, 1f);
                UiPlace.Set(_dots[index].rectTransform, top, new Vector4(-10f, -24f, 10f, -4f));
                var slot = new Vector4(index / (float)Names.Length, 0f, (index + 1f) / Names.Length, 0f);
                RectTransform area = SectionKit.Area(block, "Name", slot, new Vector4(0f, 2f, 0f, 20f));
                _names[index] = SectionKit.Write(area, Names[index], 12f, TextAnchor.MiddleCenter);
                _names[index].horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        }

        public void Show(int reached)
        {
            float share = Mathf.Clamp01((reached - 1f) / (Names.Length - 1f));
            HudUi.Anchor(_fill, 0f, 0f, share, 1f);
            for (int index = 0; index < Names.Length; index++)
            {
                bool isPast = index < reached;
                UiSkin.Simple(_dots[index], isPast ? "permata_isi" : "permata_kosong");
                _dots[index].color = isPast ? UiPalette.Bad : Color.white;
                _names[index].color = index == reached - 1 ? UiPalette.Text : UiPalette.Muted;
            }
        }
    }
}
