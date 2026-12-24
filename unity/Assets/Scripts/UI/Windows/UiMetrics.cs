using System;
using System.Linq;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class UiMetrics
    {
        private const float CanvasWidth = 1920f;
        private const float CanvasHeight = 1080f;
        private const float SmallestFont = 12f;
        private const float WideFromDp = 600f;
        private const float DpiBase = 160f;
        private const float DesktopDpi = 96f;

        private static bool? _wide;

        public static bool IsWide => _wide ??= Detect();

        public static float TopBarHeight => IsWide ? 56f : 46f;

        public static float BottomBarHeight => IsWide ? 56f : 52f;

        public static float Scale
        {
            get
            {
                float canvas = Mathf.Sqrt(Screen.width / CanvasWidth * (Screen.height / CanvasHeight));
                Rect area = Screen.safeArea;
                var design = IsWide ? new Vector2(1440f, 810f) : new Vector2(880f, 406f);
                return Mathf.Min(area.width / canvas / design.x, area.height / canvas / design.y);
            }
        }

        public static float Units(float design) => design * Scale;

        public static int Font(float design) => Mathf.RoundToInt(Units(Mathf.Max(design, SmallestFont)));

        private static bool Detect()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (args.Contains("-ui-phone"))
            {
                return false;
            }

            float dpi = Screen.dpi > 0f ? Screen.dpi : DesktopDpi;
            return args.Contains("-ui-wide") || Screen.height * DpiBase / dpi >= WideFromDp;
        }
    }
}
