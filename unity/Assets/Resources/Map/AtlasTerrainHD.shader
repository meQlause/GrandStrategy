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

            TEXTURE2D(_TileLc0); SAMPLER(sampler_TileLc0);
            TEXTURE2D(_TileLc1); SAMPLER(sampler_TileLc1);
            TEXTURE2D(_TileShade); SAMPLER(sampler_TileShade);
            TEXTURE2D(_TileTerrain); SAMPLER(sampler_TileTerrain);
            TEXTURE2D(_TileInk); SAMPLER(sampler_TileInk);

            TEXTURE2D(_AtlasMacroTex); SAMPLER(sampler_AtlasMacroTex);
            TEXTURE2D(_IdTex); SAMPLER(sampler_IdTex);
            TEXTURE2D(_PaletteTex); SAMPLER(sampler_PaletteTex);
            TEXTURE2D(_ClimateTex); SAMPLER(sampler_ClimateTex);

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

            float3 nearColor(Varyings input, float2 tuv, float4 terrain, float builtUp, out float3 normalWS)
            {
                float2 wp = input.positionWS.xz;
                float4 lc0;
                float4 lc1;
                SampleLandCover(tuv, wp, lc0, lc1);
                float4 climate = SAMPLE_TEXTURE2D(_ClimateTex, sampler_ClimateTex, input.uv);
                float2 slopeBuilt = float2(terrain.b, builtUp);
                float w[16];
                [unroll] for (int m = 0; m < 16; m++)
                {
                    w[m] = MaterialWeight(m, lc0, lc1, slopeBuilt, climate.a * 90.0, climate.rgb, wp);
                }

                int idx[3];
                float val[3];
                [unroll] for (int k = 0; k < 3; k++)
                {
                    int best = 0;
                    [unroll] for (int j = 1; j < 16; j++)
                    {
                        best = w[j] > w[best] ? j : best;
                    }
                    idx[k] = best;
                    val[k] = k < _TerrMix.y ? w[best] : 0.0;
                    w[best] = -1.0;
                }

                float total = max(val[0] + val[1] + val[2], 0.0001);
                float2 p = wp / max(_TerrTint.w, 0.0001);
                float2 dx = ddx(p);
                float2 dy = ddy(p);
                float3 vw = VariantWeights(wp);
                float4 ah[3];
                float score[3];
                float top = 0.0;
                [unroll] for (int a = 0; a < 3; a++)
                {
                    float2 pa = p * _MatD[idx[a]].x;
                    ah[a] = 0.0;
                    score[a] = 0.0;
                    if (val[a] > 0.0)
                    {
                        ah[a] = FetchKitAlbedo(idx[a], pa, dx * _MatD[idx[a]].x, dy * _MatD[idx[a]].x, vw);
                        ah[a].rgb *= _MatF[idx[a]].rgb;
                        score[a] = val[a] / total + ah[a].a * _TerrBlend.x;
                    }
                    top = max(top, score[a]);
                }

                float3 albedo = 0;
                float3 detail = 0;
                float fsum = 0.0001;
                float fw[3];
                [unroll] for (int b = 0; b < 3; b++)
                {
                    fw[b] = val[b] > 0.0 ? max(score[b] - (top - _TerrBlend.y), 0.0) : 0.0;
                    fsum += fw[b];
                }

                [unroll] for (int c = 0; c < 3; c++)
                {
                    float f = fw[c] / fsum;
                    albedo += ah[c].rgb * f;
                    float2 pc = p * _MatD[idx[c]].x;
                    if (f > 0.03)
                    {
                        detail += f * FetchKitNormal(idx[c], pc, dx * _MatD[idx[c]].x, dy * _MatD[idx[c]].x, vw);
                    }
                }

                float2 pd = p * _TerrExtra.z;
                float4 fine = SAMPLE_TEXTURE2D_ARRAY_GRAD(_KitAlbedo, sampler_KitAlbedo, pd, idx[0] * 3, dx * _TerrExtra.z, dy * _TerrExtra.z);
                float meanLuma = max(dot(ah[0].rgb, LumaWeights), 0.02);
                albedo *= lerp(1.0, clamp(dot(fine.rgb, LumaWeights) / meanLuma, 0.5, 1.8), _TerrExtra.w);
                float3 nT = tileNormal(terrain.rg);
                float3 nd = detail * _TerrLook.w;
                normalWS = normalize(float3(nT.x + nd.x, nT.y, nT.z + nd.y));
                return albedo;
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
                float farMix = smoothstep(_TerrFar.x, _TerrFar.y, camDist);

                float3 macro = SAMPLE_TEXTURE2D(_AtlasMacroTex, sampler_AtlasMacroTex, uv).rgb;
                float3 n = tileNormal(terrain.rg);
                float3 col = macro;
                float ao = 1.0;
                if (farMix < 0.999)
                {
                    float3 nearN;
                    float3 nearCol = nearColor(input, tuv, terrain, ink.a, nearN);
                    nearCol = ApplyRegionalTint(nearCol, shadeTex.rgb);
                    col = lerp(nearCol, macro, farMix);
                    n = normalize(lerp(nearN, n, farMix));
                    ao = lerp(1.0, shadeTex.a, _TerrLook.z * (1.0 - farMix));
                }

                float flatness = 1.0 - smoothstep(0.3, 0.7, terrain.b);
                float sand = (1.0 - smoothstep(0.0, _SeaCoast.y, coastUnits)) * flatness * _SeaCoast.z;
                col = lerp(col, _SeaSand.rgb, sand * landCov * (1.0 - 0.5 * farMix));
                col *= 1.0 - _SeaShelf.w * (1.0 - smoothstep(0.0, _SeaCoast.w, coastUnits));

                float lakeCov = LandCoverage((ink.b * 2.0 - 1.0) * _TerrMix.z);
                float riverCov = InkCoverage(ink.g * _TerrMix.z, _TerrLines.z) * landCov;
                float3 waterCol = AtlasToWorking(float3(0.20, 0.45, 0.58));
                col = lerp(col, waterCol, max(lakeCov * _TerrLines.w, riverCov * 0.85));

                float ndl = saturate(dot(n, normalize(_LightDir.xyz)));
                float shade = (0.68 + 0.38 * ndl) * ao;
                col = col * shade;

                float idx = sampleId(uv);
                float rawSigned = (ink.r * 2.0 - 1.0) * _TerrMix.z;
                float3 field = float3(_TerrMix.z, 0.0, 0.0);
                float2 sideIds = float2(idx, idx);
                float texelRate = TexelsPerPixel(tuv);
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
