using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class MapModeDef
    {
        public string id = string.Empty;
        public string label = string.Empty;
        public string hint = string.Empty;
        public bool countryFill;
        public float tintStrength;
        public bool hasLegend;
        public bool normalize;
        public int classes;
        public string peopleStock = string.Empty;
        public string capitalStock = string.Empty;
        public string lowLabel = string.Empty;
        public string highLabel = string.Empty;
        public Color lowColor = Color.gray;
        public Color highColor = Color.gray;
        public bool hasMid;
        public Color midColor = Color.gray;
        public bool hasSelf;
        public Color selfColor = Color.white;

        public Color Ramp(float position)
        {
            if (!hasMid)
            {
                return Color.Lerp(lowColor, highColor, position);
            }

            return position < 0.5f
                ? Color.Lerp(lowColor, midColor, position * 2f)
                : Color.Lerp(midColor, highColor, (position - 0.5f) * 2f);
        }
    }
}
