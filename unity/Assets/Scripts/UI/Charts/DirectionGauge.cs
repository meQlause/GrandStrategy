using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class DirectionGauge
    {
        public static void Add(RectTransform column, double direction)
        {
            RectTransform block = SectionKit.Block(column, "Gauge", 46f);
            var across = new Vector4(0f, 1f, 1f, 1f);
            RectTransform track = UiFactory.Panel(block, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            UiPlace.Set(track, across, new Vector4(4f, -22f, -4f, -13f));
            float spot = Mathf.Clamp01((float)direction);
            RectTransform pointer = UiFactory.Panel(track, "Pointer", Color.white);
            UiSkin.Simple(pointer.GetComponent<Image>(), "penunjuk");
            UiPlace.Set(pointer, new Vector4(spot, 0.5f, spot, 0.5f), new Vector4(-4f, -9f, 4f, 9f));
            Caption(block, "Demokratis", TextAnchor.MiddleLeft);
            Caption(block, "Otoriter", TextAnchor.MiddleRight);
        }

        private static void Caption(RectTransform block, string value, TextAnchor align)
        {
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            RectTransform area = SectionKit.Area(block, "Caption", bottom, new Vector4(0f, 2f, 0f, 20f));
            SectionKit.Write(area, value, 12f, align).color = UiPalette.Muted;
        }
    }
}
