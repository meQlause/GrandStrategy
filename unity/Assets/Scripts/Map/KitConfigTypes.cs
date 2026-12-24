using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class KitStyleEntry
    {
        public string name = string.Empty;
        public string[] countries = Array.Empty<string>();
    }

    [Serializable]
    public sealed class KitScaleLevel
    {
        public float maxZoom;
        public float scale = 1f;
        public float keep = 1f;
        public float lod0Distance;
    }

    [Serializable]
    public sealed class KitProfile
    {
        public string name = string.Empty;
        public int maxTiles;
        public int maxCities;
        public float lod0Scale = 1f;
        public float keepScale = 1f;
    }

    [Serializable]
    public sealed class KitDecalConfig
    {
        public Color tint = Color.white;
        public float strength = 0.6f;
        public float softness = 0.5f;
        public float edgeNoise = 0.3f;
        public float noiseScale = 6f;
        public int grid = 8;
        public float lift = 0.004f;
        public float tiling = 1.5f;
        public float slice = 42f;
    }

    [Serializable]
    public sealed class KitDetailConfig
    {
        public float tiling = 6f;
        public float strength = 0.6f;
        public float normal = 0.4f;
        public float[] strengthById = new float[0];
    }

    [Serializable]
    public sealed class ScatterConfig
    {
        public float blockSize;
        public int[] cityRings = Array.Empty<int>();
        public int clumpsPerSide;
        public float clumpJitter;
    }

    [Serializable]
    public sealed class CityKitConfig
    {
        public string defaultStyle = string.Empty;
        public KitStyleEntry[] styles = Array.Empty<KitStyleEntry>();
        public string[] tierModels = Array.Empty<string>();
        public float[] tierBaseGrowth = Array.Empty<float>();
        public float populationExponent;
        public float growthMin;
        public float growthMax = 1f;
        public float warGrowthPenalty;
        public float softness = 0.08f;
        public float snapKit;
        public float aoHeightKit;
        public float lod0Screen = 0.3f;
        public float lod1Screen = 0.02f;
        public float patchRadiusFactor = 1f;
        public float regionTint = 0.5f;
        public KitDecalConfig decal = new KitDecalConfig();
        public float[] tierRadiusKit = Array.Empty<float>();
        public string populationStock = string.Empty;
        public KitScaleLevel[] levels = Array.Empty<KitScaleLevel>();
    }

    [Serializable]
    public sealed class ForestKitConfig
    {
        public float tileKit = 0.5f;
        public float minForest;
        public float minCrop;
        public float needleBoreal = 0.5f;
        public float coverLow;
        public float coverHigh = 1f;
        public float softness = 0.1f;
        public float snapKit;
        public float aoHeightKit;
        public float baseFadeKit;
        public float baseDark = 0.6f;
        public float regionTint = 0.5f;
        public int fieldWidth = 800;
        public int fieldHeight = 400;
        public float fieldMip = 2f;
        public string[] tropical = Array.Empty<string>();
        public string[] temperate = Array.Empty<string>();
        public string[] boreal = Array.Empty<string>();
        public string[] plantation = Array.Empty<string>();
        public KitScaleLevel[] levels = Array.Empty<KitScaleLevel>();
        public KitProfile[] profiles = Array.Empty<KitProfile>();
        public float coverage = 0.3f;
        public float scaleStep = 1.25f;
        public float canopyCell = 0.021f;
        public float fadeFromZoom = 0.3f;
        public float fadeToZoom = 0.48f;
        public float coastProbe = 0.35f;
        public float shoreUnits = 0.02f;
    }
}
