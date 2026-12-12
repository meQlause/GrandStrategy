using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class TerrainMaterialDef
    {
        public string id;
        public int driver;
        public float up0 = -1f;
        public float up1 = -0.5f;
        public float dn0 = 1000f;
        public float dn1 = 1001f;
        public float gain = 1f;
        public float latUp0 = -1f;
        public float latUp1 = -0.5f;
        public float latDn0 = 1000f;
        public float latDn1 = 1001f;
        public float slopeUp0 = -1f;
        public float slopeUp1 = -0.5f;
        public float slopeDn0 = 1000f;
        public float slopeDn1 = 1001f;
        public float tiling = 1f;
        public float style = -1f;
        public float noiseScale;
        public float noiseAmp;
        public Color colorMul = Color.white;
    }

    [Serializable]
    public sealed class SeaSettings
    {
        public int highQualityLevel;
        public float shelfUnits;
        public float shelfOpacity;
        public Color sandColor;
        public float sandNoiseScale;
        public float waveScale;
        public float waveSpeed;
        public float waveStrength;
        public float swellScale;
        public float swellStrength;
        public float glintPower;
        public float glintStrength;
        public Color skyColor;
        public float fresnelStrength;
        public float foamWidthUnits;
        public float foamWobbleUnits;
        public float foamSpeed;
        public float foamStrength;
        public Color foamColor;
    }

    [Serializable]
    public sealed class TerrainHdSettings
    {
        private const string RootEnvironment = "GS_HD_ROOT";
        private const string RootArgument = "-gs-hd-root";

        public int bundledMaxLevel;
        public int maxLevel;
        public string externalRoot;
        public float texelPixelRatio;
        public float farBlendStart;
        public float farBlendEnd;
        public int cacheMaxTiles;
        public int maxConcurrentLoads;
        public int evictIdleFrames;
        public float tintStrength;
        public float tintLumaStrength;
        public float tintLumaReference;
        public float tintChromaMin;
        public float tintChromaMax;
        public float saturation;
        public float exposure;
        public float aoStrength;
        public float detailNormalStrength;
        public float heightBlendScale;
        public float heightBlendDepth;
        public int variantTaps;
        public float variantSharpness;
        public float variantNoiseScale;
        public int maxBlendedMaterials;
        public float borderPixels;
        public float selectedBorderPixels;
        public float riverPixels;
        public float lakeOpacity;
        public float selectedTint;
        public float politicalFillFar;
        public float politicalFillNear;
        public float politicalFadeNear;
        public float politicalFadeFar;
        public float politicalLumaMin;
        public float politicalLumaMax;
        public float politicalBandPixels;
        public float politicalBandStrength;
        public float politicalLineAlpha;
        public float politicalSelectedAlpha;
        public float borderSmoothTexels;
        public float weightSmoothTexels;
        public float weightWarpTexels;
        public float sideIdTexels;
        public Color politicalLineColor;
        public Color politicalSelectedColor;
        public float coastRangePixels;
        public float unitsPerKitRepeat;
        public float edgeNoiseScale;
        public float edgeNoiseAmp;
        public float detailScale;
        public float detailAmount;
        public float heightLandLiftY;
        public float heightLandTopM;
        public float heightLandExponent;
        public float heightSeaShallowY;
        public float heightSeaDeepY;
        public float seaDepthRangeM;
        public Color seaShallow;
        public Color seaMid;
        public Color seaDeep;
        public float seaMidAt;
        public float seaDeepAt;
        public float foamNoiseScale;
        public float coastSdfRangeUnits;
        public float beachRampUnits;
        public float beachSlope;
        public float coastFlatCells;
        public float beachSandUnits;
        public float beachSandStrength;
        public float beachWetUnits;
        public float beachWetStrength;
        public int seamBlendCells;
        public SeaSettings sea;
        public TerrainStyleSettings style;
        public float seaFrameExtent;
        public float seaFrameFade;
        public TerrainMaterialDef[] materials;

        public static TerrainHdSettings Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Map/terrain_hd");
            var settings = JsonUtility.FromJson<TerrainHdSettings>(asset.text);
            string root = Environment.GetEnvironmentVariable(RootEnvironment);
            string[] args = Environment.GetCommandLineArgs();
            int flag = Array.IndexOf(args, RootArgument);
            settings.externalRoot =
                flag >= 0 && flag + 1 < args.Length ? args[flag + 1] : root ?? settings.externalRoot;
            return settings;
        }
    }
}
