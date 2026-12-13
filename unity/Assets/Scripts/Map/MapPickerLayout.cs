using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class MapPickerLayout
    {
        public float rowHeight = 64f;
        public float width = 360f;
        public float legendHeight = 130f;
        public int fontSize = 22;
        public int legendFontSize = 17;
        public float safeMargin = 24f;
    }
}
