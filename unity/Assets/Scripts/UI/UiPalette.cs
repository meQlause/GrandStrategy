using UnityEngine;

namespace GS.Unity.UI
{
    public static class UiPalette
    {
        public static Color Panel => Parse(Colors.panel);
        public static Color Well => Parse(Colors.well);
        public static Color Text => Parse(Colors.text);
        public static Color Muted => Parse(Colors.muted);
        public static Color Line => Parse(Colors.line);
        public static Color Edge => Parse(Colors.edge);
        public static Color Selected => Parse(Colors.selected);
        public static Color BronzeFill => Parse(Colors.bronzeFill);
        public static Color Good => Parse(Colors.good);
        public static Color Bad => Parse(Colors.bad);
        public static Color Accent => Parse(Colors.accent);
        public static Color Bronze => Parse(Colors.bronze);
        public static Color BronzeLight => Parse(Colors.bronzeLight);

        private static HudColors Colors => HudStyle.Current.colors;

        private static Color Parse(string hex) => HudStyle.Current.Of(hex);
    }
}
