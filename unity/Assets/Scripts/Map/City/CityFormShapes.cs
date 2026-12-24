using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class CityColorConfig
    {
        public string name = string.Empty;
        public string[] hex = Array.Empty<string>();
    }

    [Serializable]
    public sealed class CityStyleConfig
    {
        public string name = string.Empty;
        public string[] uses = Array.Empty<string>();
        public string houses = string.Empty;
        public CityColorConfig[] colors = Array.Empty<CityColorConfig>();
    }

    [Serializable]
    public sealed class CityShapeConfig
    {
        public string role = string.Empty;
        public string style = string.Empty;
        public int stageFrom;
        public int stageTo = 9;
        public float weight = 1f;
        public bool isLite;
        public CityPartConfig[] parts = Array.Empty<CityPartConfig>();
    }

    [Serializable]
    public sealed class CityPartConfig
    {
        public string form = "prism";
        public float atX;
        public float atY;
        public float wide = 1f;
        public float deep = 1f;
        public float low;
        public float high = 1f;
        public float lift;
        public float rise;
        public int sides = 4;
        public float cut;
        public float turn;
        public float twist;
        public int steps = 1;
        public float taper;
        public float bend = 1f;
        public float gap;
        public float scale = 1f;
        public int copies = 1;
        public float spread;
        public float phase;
        public float vary;
        public float rollFrom;
        public float rollTo = 1f;
        public bool isSunk;
        public string[] side = Array.Empty<string>();
        public string[] top = Array.Empty<string>();
        public string[] skins = Array.Empty<string>();
        public float[] radii = Array.Empty<float>();
        public float[] heights = Array.Empty<float>();
    }
}
