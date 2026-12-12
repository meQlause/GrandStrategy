using System;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class StyleBiomeColors
    {
        public string broadleaf;
        public string needle;
        public string crop;
        public string grass;
        public string shrub;
        public string bare;
        public string snow;
        public string wetland;
    }

    [Serializable]
    public sealed class StyleFieldSettings
    {
        public string[] colors;
        public string hedge;
        public float hedgeAmount;
        public float baseStrength;
        public float cityBoost;
        public float amount;
        public float blendBase;
        public float farBlend;
        public float cellWidth;
        public float cellHeight;
        public float blockSize;
        public float warpAmount;
        public float warpFrequency;
    }

    [Serializable]
    public sealed class StyleForestSettings
    {
        public string floor;
        public string dot;
        public string shadow;
        public float thinByCity;
        public float cellSize;
        public float dotAmount;
        public float floorAmount;
        public float shadowOffset;
        public float floorFrom;
        public float floorTo;
        public float edgeNoise;
        public float edgeNoiseScale;
    }

    [Serializable]
    public sealed class StyleVillageSettings
    {
        public string ground;
        public float groundAmount;
        public float cell;
        public float chance;
        public float radius;
        public float houseCell;
        public float houseFill;
        public float farFill;
        public float clumpCell;
        public float clumpChance;
        public float clumpRadius;
    }

    [Serializable]
    public sealed class StyleShadeSettings
    {
        public string light;
        public string dark;
        public float gain;
        public float aoFloor;
        public float lightAmount;
        public float darkAmount;
    }

    [Serializable]
    public sealed class StyleUrbanSettings
    {
        public string[] roofs;
        public string street;
        public float groundAmount;
        public float cellSize;
        public float roofAmount;
        public float townFrom;
        public float coreFrom;
        public float coreTo;
        public float influenceGain;
        public float influenceLod;
    }
}
