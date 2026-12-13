using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class UnitLodConfig
    {
        public float lod0Pixels;
        public float lod1Pixels;
        public float lod2Pixels;
        public float referenceHeight;
        public float tokenWidthPixels;
    }

    [Serializable]
    public sealed class UnitEraConfig
    {
        public string id = string.Empty;
        public MapCondition[] requires = Array.Empty<MapCondition>();
        public string[] colors = Array.Empty<string>();
        public float[] roughness = Array.Empty<float>();
        public float[] metallic = Array.Empty<float>();
        public float[] emit = Array.Empty<float>();
        public float macroVar;
    }

    [Serializable]
    public sealed class UnitRimConfig
    {
        public string color = "#FFFFFF";
        public float power;
        public float strength;
    }

    [Serializable]
    public sealed class UnitShadowConfig
    {
        public float alpha;
        public float scaleX;
        public float scaleZ;
        public float widthRatio;
        public float offsetX;
        public float offsetZ;
        public float lift;
    }

    [Serializable]
    public sealed class UnitTokenConfig
    {
        public string stroke = "#000000";
        public string symbol = "#FFFFFF";
        public float lift;
    }

    [Serializable]
    public sealed class UnitModelConfig
    {
        public string id = string.Empty;
        public float length;
        public float yawOffset;
    }

    [Serializable]
    public sealed class UnitImportConfig
    {
        public int[] maxTextureSize = Array.Empty<int>();
        public int astcBlock;
        public int anisoLevel;
        public int meshCompression;
    }
}
