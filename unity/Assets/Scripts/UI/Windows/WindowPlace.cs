using UnityEngine;

namespace GS.Unity.UI
{
    internal static class WindowPlace
    {
        private const float Top = 78f;
        private const float MainLeft = 12f;
        private const float MainWidth = 796f;
        private const float MainHeight = 664f;
        private const float SideLeft = 820f;
        private const float SideWidth = 372f;
        private const float SideHeight = 664f;
        private const float PhoneSide = 352f;

        public static void Main(RectTransform root)
        {
            if (UiMetrics.IsWide)
            {
                Fixed(root, new Vector4(MainLeft, Top, MainWidth, MainHeight));
                return;
            }

            var whole = new Vector4(0f, 0f, 1f, 1f);
            UiPlace.Set(root, whole, new Vector4(0f, UiMetrics.BottomBarHeight, 0f, 0f));
        }

        public static void Whole(RectTransform root)
        {
            float foot = UiMetrics.IsWide ? UiMetrics.BottomBarHeight + MainLeft : UiMetrics.BottomBarHeight;
            float edge = UiMetrics.IsWide ? MainLeft : 0f;
            float head = UiMetrics.IsWide ? Top : 0f;
            UiPlace.Set(root, new Vector4(0f, 0f, 1f, 1f), new Vector4(edge, foot, -edge, -head));
        }

        public static void Side(RectTransform root)
        {
            if (UiMetrics.IsWide)
            {
                Fixed(root, new Vector4(SideLeft, Top, SideWidth, SideHeight));
                return;
            }

            var right = new Vector4(1f, 0f, 1f, 1f);
            UiPlace.Set(root, right, new Vector4(-PhoneSide, UiMetrics.BottomBarHeight, 0f, 0f));
        }

        private static void Fixed(RectTransform root, Vector4 box)
        {
            var corner = new Vector4(0f, 1f, 0f, 1f);
            UiPlace.Set(root, corner, new Vector4(box.x, -box.y - box.w, box.x + box.z, -box.y));
        }
    }
}
