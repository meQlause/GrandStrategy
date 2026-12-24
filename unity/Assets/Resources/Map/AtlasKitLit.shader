Shader "GrandStrategy/AtlasKitLit"
{
    Properties
    {
        _Growth ("City Growth", Range(0, 1.1)) = 1
        _Soft ("Reveal Softness", Range(0.001, 0.5)) = 0.08
        _AoHeight ("AO Height", Float) = 0.15
        _AoMin ("AO Floor", Range(0, 1)) = 0.72
        _SnapSize ("Ground Snap", Float) = 0.02
        _SeaCut ("Sea Cut Height", Float) = 0.03
        _ShoreMin ("Shore Min Distance", Float) = 0.02
        _BaseFade ("Ground Fade Height", Float) = 0
        _BaseDark ("Base Darkening", Range(0, 1)) = 0.6
        _RegionTint ("Regional Tint", Range(0, 1)) = 0.5
        _DetailTiling ("Detail Tiling", Float) = 6
        _DetailStrength ("Detail Strength", Range(0, 1)) = 0.6
        _DetailNormal ("Detail Normal Strength", Range(0, 1)) = 0.4
        _CoverMask ("Cover Mask", Vector) = (1, 1, 0, 0)
        _CoverRange ("Cover Low High Keep", Vector) = (0.1, 0.6, 1, 0)
        [NoScaleOffset] _LcTex ("Land Cover", 2D) = "black" {}
        [Toggle(_KIT_FOREST)] _IsForest ("Forest Mode", Float) = 0
        [Toggle(_KIT_FREE)] _IsFree ("Free Height Mode", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 150

        Pass
        {
            Name "KitForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma require 2darray
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _KIT_FOREST
            #pragma multi_compile_local _ _KIT_DETAIL
            #pragma multi_compile_local _ _KIT_FREE
            #pragma multi_compile_local _ _KIT_PAD
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasLandUseLib.hlsl"

            TEXTURE2D(_LcTex); SAMPLER(sampler_LcTex);
            TEXTURE2D(_CoastSdfTex); SAMPLER(sampler_CoastSdfTex);
            float4 _SeaCoast;
            TEXTURE2D(_PropHeightTex); SAMPLER(sampler_PropHeightTex);
            TEXTURE2D(_AtlasMacroTex); SAMPLER(sampler_AtlasMacroTex);
            TEXTURE2D(_IdTex); SAMPLER(sampler_IdTex);
            TEXTURE2D(_PaletteTex); SAMPLER(sampler_PaletteTex);
            TEXTURE2D_ARRAY(_PropDetailAlbedo); SAMPLER(sampler_PropDetailAlbedo);
            TEXTURE2D_ARRAY(_PropDetailNormal); SAMPLER(sampler_PropDetailNormal);
            float4 _PropHeightMap;
            float4 _LightDir;
            float4 _TerrLook;
            float4 _PolFill;
            float4 _PolShade;
            float _PolMode;
            float _PropDetailStrength[16];

            CBUFFER_START(UnityPerMaterial)
                float _Growth;
                float _Soft;
                float _AoHeight;
                float _AoMin;
                float _SnapSize;
                float _SeaCut;
                float _ShoreMin;
                float _BaseFade;
                float _BaseDark;
                float _RegionTint;
                float _DetailTiling;
                float _DetailStrength;
                float _DetailNormal;
                float4 _CoverMask;
                float4 _CoverRange;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 albedo : TEXCOORD1;
                float4 extra : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
                float3 objPos : TEXCOORD4;
                float3 objNormal : TEXCOORD5;
                float3 axisX : TEXCOORD6;
                float3 axisY : TEXCOORD7;
                float3 axisZ : TEXCOORD8;
            };

            float HeightAt(float2 xz)
            {
                float2 uv = xz * _PropHeightMap.xy + 0.5;
                uv = (uv * _PropHeightMap.zw + 0.5) / (_PropHeightMap.zw + 1.0);
                return SAMPLE_TEXTURE2D_LOD(_PropHeightTex, sampler_PropHeightTex, uv, 0).r;
            }

            float GroundHeight(float2 xz)
            {
                float lowest = HeightAt(xz);
                if (_SnapSize > 0.0)
                {
                    float reach = _SnapSize * 0.5;
                    lowest = min(lowest, HeightAt(xz + float2(reach, reach)));
                    lowest = min(lowest, HeightAt(xz + float2(-reach, reach)));
                    lowest = min(lowest, HeightAt(xz + float2(reach, -reach)));
                    lowest = min(lowest, HeightAt(xz + float2(-reach, -reach)));
                }
                return lowest;
            }

            float ShoreUnits(float2 xz)
            {
                float2 uv = xz * _PropHeightMap.xy + 0.5;
                return (SAMPLE_TEXTURE2D_LOD(_CoastSdfTex, sampler_CoastSdfTex, uv, 0).r * 2.0 - 1.0) * _SeaCoast.x;
            }

            float RevealAmount(float2 xz)
            {
            #if defined(_KIT_FOREST)
                float2 uv = xz * _PropHeightMap.xy + 0.5;
                float4 lc = SAMPLE_TEXTURE2D_LOD(_LcTex, sampler_LcTex, uv, 0);
                float cover = saturate((dot(lc, _CoverMask) - _CoverRange.x) / max(_CoverRange.y - _CoverRange.x, 0.001));
                cover *= ForestLeft(LandUseAt(uv), xz);
                return cover * _CoverRange.z;
            #else
                return _Growth;
            #endif
            }

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 ws = TransformObjectToWorld(input.positionOS.xyz);
                float originY = GetObjectToWorldMatrix()._m13;
                float2 cell = _SnapSize > 0.0 ? (floor(ws.xz / _SnapSize) + 0.5) * _SnapSize : ws.xz;
                float ground = GroundHeight(cell);
                float reveal = saturate((RevealAmount(cell) - input.color.a) / _Soft + 0.0001);
                #if defined(_KIT_FOREST)
                bool onLand = ShoreUnits(cell) >= _ShoreMin;
            #else
                bool onLand = ground >= _SeaCut;
            #endif
                float visible = (onLand && reveal > 0.02) ? 1.0 : 0.0;
                float rise = (ws.y - originY) * sqrt(reveal);
            #if defined(_KIT_PAD)
                visible = reveal > 0.02 ? 1.0 : 0.0;
                ground = originY;
            #endif
            #if defined(_KIT_FREE)
                visible = 1.0;
                rise = ws.y - originY;
                ground = originY;
            #endif
                ws.y = ground + rise;
                output.positionCS = visible > 0.5 ? TransformWorldToHClip(ws) : float4(0, 0, 0, 0);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.albedo = input.color.rgb;
                output.extra = float4(input.positionOS.y, rise, floor(input.uv.x * 16.0), 0);
                output.positionWS = ws;
                output.objPos = input.positionOS.xyz;
                output.objNormal = input.normalOS;
                output.axisX = TransformObjectToWorldDir(float3(1, 0, 0), false);
                output.axisY = TransformObjectToWorldDir(float3(0, 1, 0), false);
                output.axisZ = TransformObjectToWorldDir(float3(0, 0, 1), false);
                return output;
            }

            float3 DetailAlbedo(Varyings input, float3 col, inout float3 normalWS)
            {
            #if defined(_KIT_DETAIL)
                float3 a = abs(input.objNormal);
                bool isTop = a.y > max(a.x, a.z);
                bool isSideX = !isTop && a.x > a.z;
                float2 p = isTop ? input.objPos.xz : (isSideX ? input.objPos.zy : input.objPos.xy);
                p *= _DetailTiling;
                int id = (int)clamp(input.extra.z, 0.0, 15.0);
                float mod = SAMPLE_TEXTURE2D_ARRAY(_PropDetailAlbedo, sampler_PropDetailAlbedo, p, id).r;
                float3 t = SAMPLE_TEXTURE2D_ARRAY(_PropDetailNormal, sampler_PropDetailNormal, p, id).rgb * 2.0 - 1.0;
                float3 delta = isTop ? float3(t.x, 0, t.y) : (isSideX ? float3(0, t.y, t.x) : float3(t.x, t.y, 0));
                float3 world = input.axisX * delta.x + input.axisY * delta.y + input.axisZ * delta.z;
                normalWS = normalize(normalWS + world * _DetailNormal);
                col *= lerp(1.0, mod * 2.0, _PropDetailStrength[id] * _DetailStrength);
            #endif
                return col;
            }

            float3 PoliticalFill(float3 col, float2 uv, float camDist)
            {
                float2 enc = SAMPLE_TEXTURE2D_LOD(_IdTex, sampler_IdTex, uv, 0).rg;
                float idx = AtlasDecodeId(enc);
                if (idx < 0.5 || _PolMode < 0.5)
                {
                    return col;
                }
                float3 pal = SAMPLE_TEXTURE2D_LOD(_PaletteTex, sampler_PaletteTex, float2((idx + 0.5) / 256.0, 0.5), 0).rgb;
                float fade = smoothstep(_PolFill.z, _PolFill.w, camDist);
                float luma = dot(col, float3(0.299, 0.587, 0.114));
                float ratio = clamp(luma / max(dot(pal, float3(0.299, 0.587, 0.114)), 0.02), _PolShade.x, _PolShade.y);
                return lerp(col, pal * ratio, lerp(_PolFill.y, _PolFill.x, fade));
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float2 uv = input.positionWS.xz * _PropHeightMap.xy + 0.5;
                float3 macro = SAMPLE_TEXTURE2D(_AtlasMacroTex, sampler_AtlasMacroTex, uv).rgb;
                float3 col = DetailAlbedo(input, AtlasToWorking(input.albedo), normalWS);
                float3 chroma = macro / max(dot(macro, float3(0.299, 0.587, 0.114)), 0.05);
                col = lerp(col, col * chroma, _RegionTint);
                float lift = saturate(input.extra.y / max(_BaseFade, 0.0001));
                float baseMix = _BaseFade > 0.0 ? smoothstep(0.0, 1.0, lift) : 1.0;
                col *= lerp(_BaseDark, 1.0, baseMix);
                col = lerp(macro * 0.8, col, baseMix);
                float ndl = saturate(dot(normalWS, normalize(_LightDir.xyz)));
                float ao = lerp(_AoMin, 1.0, saturate(input.extra.x / max(_AoHeight, 0.0001)));
                col *= (0.68 + 0.38 * ndl) * ao;
                col = PoliticalFill(col, uv, distance(_WorldSpaceCameraPos, input.positionWS));
                col = AtlasSaturate(col * _TerrLook.y, _TerrLook.x);
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
