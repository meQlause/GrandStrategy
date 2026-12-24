using UnityEngine;

namespace GS.Unity.UI
{
    internal static class ChartColors
    {
        private static readonly string[] Series = { "#4f93d6", "#d9772f", "#2fa58a", "#b06bc4", "#b8922a" };

        public static int Count => Series.Length;

        public static Color Pick(int index) => HudStyle.Current.Of(Series[index % Series.Length]);

        public static Color Grid => new Color(1f, 1f, 1f, 0.09f);
    }
}
