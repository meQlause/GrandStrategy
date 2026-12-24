Shader "GrandStrategy/AtlasTerrainHD"
{
    Properties
    {
        [NoScaleOffset] _TileLc0 ("Land Cover A", 2D) = "black" {}
        [NoScaleOffset] _TileLc1 ("Land Cover B", 2D) = "black" {}
        [NoScaleOffset] _TileShade ("Tint And AO", 2D) = "white" {}
        [NoScaleOffset] _TileTerrain ("Normal Slope Coast", 2D) = "gray" {}
        [NoScaleOffset] _TileInk ("Ink", 2D) = "white" {}
        _TileXform ("Tile Transform", Vector) = (1, 1, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "AtlasForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma require 2darray
            #pragma multi_compile _ _SEA_LOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasSeaLib.hlsl"
            #include "Assets/Shaders/Include/AtlasTerrainLib.hlsl"
            #include "Assets/Shaders/Include/AtlasLandUseLib.hlsl"

            TEXTURE2D(_TileLc0); SAMPLER(sampler_TileLc0);
            TEXTURE2D(_TileLc1); SAMPLER(sampler_TileLc1);
            TEXTURE2D(_TileShade); SAMPLER(sampler_TileShade);
            TEXTURE2D(_TileTerrain); SAMPLER(sampler_TileTerrain);
            TEXTURE2D(_TileInk); SAMPLER(sampler_TileInk);

            TEXTURE2D(_IdTex); SAMPLER(sampler_IdTex);
            TEXTURE2D(_PaletteTex); SAMPLER(sampler_PaletteTex);

            float4 _IdTexelSize;
            float _TintStrength;
            float _SelectedIndex;
            float4 _LightDir;
            float4 _SeaExtra;
            float _TerrSelectTint;

            CBUFFER_START(UnityPerMaterial)
                float4 _TileXform;
                float4 _TileTerrain_TexelSize;
            CBUFFER_END

            #include "Assets/Shaders/Include/AtlasPoliticalLib.hlsl"
            #include "Assets/Shaders/Include/AtlasStyleLib.hlsl"
            #include "Assets/Shaders/Include/AtlasVillageLib.hlsl"
            #include "Assets/Shaders/Include/AtlasWarLib.hlsl"
            #include "Assets/Shaders/Include/AtlasCrisisLib.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                return output;
            }

            float3 tileNormal(float2 enc)
            {
                float2 xy = enc * 2.0 - 1.0;
                return float3(xy.x, sqrt(max(0.0, 1.0 - dot(xy, xy))), xy.y);
            }

            float3 styleColor(Varyings input, float2 tuv, float4 terrain, float4 shadeTex, float builtUp)
            {
                float2 wp = input.positionWS.xz;
                float pixel = PixelSize(wp);
                float4 lc0;
                float4 lc1;
                SampleLandCover(tuv, wp, lc0, lc1);
                float4 land = LandUseAt(input.uv);
                float left = ForestLeft(land, wp);
                lc0.z = saturate(lc0.z + (lc0.x + lc0.y) * (1.0 - left) * _LandLook.z);
                lc0.xy *= left;
                builtUp = max(builtUp, land.r);
                float3 col = LandBase(BiomeColor(lc0, lc1), AtlasToDisplay(shadeTex.rgb), terrain.b, wp);
                float influence = max(saturate(SampleBuiltBlur(tuv) * _StyleStreet.w), land.g);
                float crop = lc0.z * (_StyleFieldA.y + _StyleFieldMean.w * influence);
                col = StyleFields(col, wp, saturate(crop * 1.3), pixel);
                float forest = saturate((lc0.x + lc0.y) * 1.2) * (1.0 - _StyleForestA.x * influence);
                float settle = saturate(lc0.z + influence) * (1.0 - saturate(forest * 1.5));
#if defined(_SEA_LOW)
                col = StyleForestFlat(col, forest);
#else
                col = StyleClumps(StyleVillage(col, wp, settle, pixel), wp, settle, pixel);
                col = StyleForest(col, wp, forest, pixel);
#endif
                col = StyleRelief(col, tileNormal(terrain.rg), lerp(1.0, shadeTex.a, _TerrLook.z));
                return AtlasToWorking(StyleUrban(col, wp, builtUp, pixel));
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float2 tuv = uv * _TileXform.xy + _TileXform.zw;
                float4 terrain = SAMPLE_TEXTURE2D(_TileTerrain, sampler_TileTerrain, tuv);
                float4 ink = SAMPLE_TEXTURE2D(_TileInk, sampler_TileInk, tuv);
                float4 shadeTex = SAMPLE_TEXTURE2D(_TileShade, sampler_TileShade, tuv);
                float coastPx = (terrain.a * 2.0 - 1.0) * _TerrMix.z;
                float landCov = LandCoverage(coastPx);
                clip(landCov - 0.02);
                float unitsPerPx = _SeaExtra.x / max(_TileTerrain_TexelSize.z * _TileXform.x, 1.0);
                float coastUnits = CoastUnits(coastPx, _TerrMix.z, unitsPerPx, uv);

                float camDist = distance(_WorldSpaceCameraPos, input.positionWS);
                float3 col = styleColor(input, tuv, terrain, shadeTex, ink.a);

                float flatness = 1.0 - smoothstep(0.3, 0.7, terrain.b);
                float sand = (1.0 - smoothstep(0.0, _SeaCoast.y, coastUnits)) * flatness * _SeaCoast.z;
                col = lerp(col, _SeaSand.rgb, sand * landCov);
                col *= 1.0 - _SeaShelf.w * (1.0 - smoothstep(0.0, _SeaCoast.w, coastUnits));

                float lakeCov = LandCoverage((ink.b * 2.0 - 1.0) * _TerrMix.z);
                float riverCov = InkCoverage(ink.g * _TerrMix.z, _TerrLines.z) * landCov;
                float3 waterCol = lerp(_StyleWater.rgb, _SeaShallow.rgb, saturate(lakeCov));
                col = lerp(col, waterCol, max(lakeCov * _TerrLines.w, riverCov * 0.85));

                float idx = sampleId(uv);
                float rawSigned = (ink.r * 2.0 - 1.0) * _TerrMix.z;
                float3 field = float3(_TerrMix.z, 0.0, 0.0);
                float2 sideIds = float2(idx, idx);
                float texelRate = TexelsPerPixel(tuv);
                float2 warField = WarField(uv);
                if (idx > 0.5 && landCov > 0.25 && abs(rawSigned) < _TerrMix.z - 1.0)
                {
                    field = BorderField(tuv);
                    sideIds = SideIds(uv, field);
                    float own = field.x >= 0.0 ? sideIds.x : sideIds.y;
                    idx = own > 0.5 ? own : idx;
                }

                if (idx > 0.5 && landCov > 0.25)
                {
                    float4 pal = SAMPLE_TEXTURE2D_LOD(_PaletteTex, sampler_PaletteTex, float2((idx + 0.5) / 256.0, 0.5), 0);
                    float3 gold = _PolSelected.rgb;
                    float tint = step(0.001, _TintStrength) * _TintStrength * pal.a * landCov;
                    col = lerp(col, pal.rgb * (0.64 + 0.36 * col), tint);
                    col = _PolMode > 0.5 ? CountryFill(col, pal.rgb, camDist, landCov) : col;
                    col = lerp(col, gold, abs(idx - _SelectedIndex) < 0.5 ? _TerrSelectTint : 0.0);
                    col = WarGround(col, uv, input.positionWS.xz, warField, idx);
                    col = CrisisGround(col, input.positionWS, coastUnits, idx);
                    float isSelectedEdge = _SelectedIndex > 0.5 && any(abs(sideIds - _SelectedIndex) < 0.5) ? 1.0 : 0.0;
                    col = CountryBorder(col, pal.rgb, float2(field.x, texelRate), isSelectedEdge);
                }

                col = lerp(SeaShoreColor(SeaDepth(uv)), col, landCov);
                col = AtlasSaturate(col * _TerrLook.y, _TerrLook.x);
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
