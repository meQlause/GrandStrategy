using UnityEngine;

namespace GS.Unity.Map
{
    public static class SeaShaderParams
    {
        private const string LowKeyword = "_SEA_LOW";

        public static void Apply(TerrainHdSettings s)
        {
            SeaSettings sea = s.sea;
            PushWater(s, sea);
            PushWaves(s, sea);
            SetQuality(sea);
        }

        private static void PushWater(TerrainHdSettings s, SeaSettings sea)
        {
            Shader.SetGlobalVector("_SeaShallow", TerrainShaderParams.ToLinear(s.seaShallow));
            Shader.SetGlobalVector("_SeaMid", TerrainShaderParams.ToLinear(s.seaMid));
            Shader.SetGlobalVector("_SeaDeep", TerrainShaderParams.ToLinear(s.seaDeep));
            Shader.SetGlobalVector("_SeaRamp", new Vector4(s.seaMidAt, s.seaDeepAt, 0f, 0f));
            Shader.SetGlobalVector(
                "_SeaExtra",
                new Vector4(WorldMap25D.MapWidth, WorldMap25D.MapHeight, s.seaFrameFade, 0f)
            );
            Shader.SetGlobalVector(
                "_SeaCoast",
                new Vector4(s.coastSdfRangeUnits, s.beachSandUnits, s.beachSandStrength, s.beachWetUnits)
            );
            Shader.SetGlobalVector(
                "_SeaShelf",
                new Vector4(sea.shelfUnits, sea.shelfOpacity, sea.sandNoiseScale, s.beachWetStrength)
            );
            Vector4 sand = TerrainShaderParams.ToLinear(sea.sandColor);
            Shader.SetGlobalVector("_SeaSand", new Vector4(sand.x, sand.y, sand.z, sea.sandColor.a));
        }

        private static void PushWaves(TerrainHdSettings s, SeaSettings sea)
        {
            Shader.SetGlobalVector(
                "_SeaWave",
                new Vector4(sea.waveScale, sea.waveSpeed, sea.waveStrength, sea.swellScale)
            );
            Shader.SetGlobalVector(
                "_SeaSwell",
                new Vector4(sea.swellStrength, sea.glintPower, sea.glintStrength, sea.fresnelStrength)
            );
            Shader.SetGlobalVector("_SeaSky", TerrainShaderParams.ToLinear(sea.skyColor));
            Shader.SetGlobalVector(
                "_SeaFoam",
                new Vector4(sea.foamWidthUnits, sea.foamWobbleUnits, sea.foamSpeed, s.foamNoiseScale)
            );
            Vector4 foam = TerrainShaderParams.ToLinear(sea.foamColor);
            Shader.SetGlobalVector("_SeaFoamColor", new Vector4(foam.x, foam.y, foam.z, sea.foamStrength));
        }

        private static void SetQuality(SeaSettings sea)
        {
            if (Application.isMobilePlatform || QualitySettings.GetQualityLevel() < sea.highQualityLevel)
            {
                Shader.EnableKeyword(LowKeyword);
                return;
            }

            Shader.DisableKeyword(LowKeyword);
        }
    }
}
