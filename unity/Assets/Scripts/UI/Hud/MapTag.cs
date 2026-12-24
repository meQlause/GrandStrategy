using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class MapTag
    {
        public RectTransform Rect { get; set; }

        public Vector3 World { get; set; }

        public Vector2 Shift { get; set; }
    }
}
