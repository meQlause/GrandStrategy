using UnityEngine;

namespace GS.Unity.UI
{
    internal static class UiMetrics
    {
        private const float PhoneWidth = 880f;
        private const float PhoneHeight = 406f;
        private const float CanvasWidth = 1920f;
        private const float CanvasHeight = 1080f;
        private const float SmallestFont = 12f;

        public static float Scale
        {
            get
            {
                float canvas = Mathf.Sqrt(Screen.width / CanvasWidth * (Screen.height / CanvasHeight));
                Rect area = Screen.safeArea;
                return Mathf.Min(area.width / canvas / PhoneWidth, area.height / canvas / PhoneHeight);
            }
        }

        public static float Units(float design) => design * Scale;

        public static int Font(float design) => Mathf.RoundToInt(Units(Mathf.Max(design, SmallestFont)));
    }
}
