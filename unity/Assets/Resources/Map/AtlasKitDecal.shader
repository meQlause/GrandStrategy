Shader "GrandStrategy/AtlasKitDecal"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.05, 0.1, 0.05, 1)
        _Strength ("Strength", Range(0, 1)) = 0.6
        _Softness ("Edge Softness", Range(0.05, 1)) = 0.5
        _EdgeNoise ("Edge Noise", Range(0, 1)) = 0.3
        _NoiseScale ("Noise Scale", Float) = 6
        _Lift ("Lift", Float) = 0.004
        _PadInner ("Pad Inner", Range(0, 1)) = 0.6
        _ShoreFade ("Shore Fade", Float) = 0.015
        _SeaCut ("Sea Cut Height", Float) = 0.03
        _UrbanSlice ("Urban Slice", Float) = 42
        _UrbanTiling ("Urban Tiling", Float) = 1.5
        _CoverMask ("Cover Mask", Vector) = (1, 1, 0, 0)
        _CoverRange ("Cover Low High", Vector) = (0.1, 0.6, 1, 0)
        [NoScaleOffset] _LcTex ("Land Cover", 2D) = "black" {}
        _Shape ("Corner Exponent", Float) = 2
        [Toggle(_KIT_FOREST)] _IsForest ("Forest Mode", Float) = 0
        [Toggle(_KIT_SITE)] _IsSite ("Site Mode", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+50" }

        Pass
        {
            Name "KitDecal"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -2, -2

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma require 2darray
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _KIT_FOREST _KIT_SITE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"

            TEXTURE2D(_LcTex); SAMPLER(sampler_LcTex);
            TEXTURE2D(_PropHeightTex); SAMPLER(sampler_PropHeightTex);
            TEXTURE2D(_AtlasMacroTex); SAMPLER(sampler_AtlasMacroTex);
            TEXTURE2D_ARRAY(_KitAlbedo); SAMPLER(sampler_KitAlbedo);
            TEXTURE2D(_CoastSdfTex); SAMPLER(sampler_CoastSdfTex);
            float4 _PropHeightMap;
            float4 _SeaCoast;
            float4 _TerrTint;
            float4 _TerrLook;

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Strength;
                float _Softness;
                float _EdgeNoise;
                float _NoiseScale;
                float _Lift;
                float _PadInner;
                float _ShoreFade;
                float _SeaCut;
                float _UrbanSlice;
                float _UrbanTiling;
                float _Shape;
                float4 _CoverMask;
                float4 _CoverRange;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 local : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 ws = TransformObjectToWorld(input.positionOS.xyz);
                float2 uv = ws.xz * _PropHeightMap.xy + 0.5;
                uv = (uv * _PropHeightMap.zw + 0.5) / (_PropHeightMap.zw + 1.0);
                float ground = SAMPLE_TEXTURE2D_LOD(_PropHeightTex, sampler_PropHeightTex, uv, 0).r;
            #if defined(_KIT_SITE)
                float2 edge = pow(abs(input.positionOS.xz) + 1e-4, _Shape);
                float rim = pow(edge.x + edge.y, 1.0 / _Shape);
                output.local = float3(input.positionOS.xz, 1.0);
                ws.y = lerp(GetObjectToWorldMatrix()._m13, ground, smoothstep(_PadInner, 1.0, rim)) + _Lift;
            #else
                output.local = float3(input.positionOS.xz, ground >= _SeaCut ? 1.0 : 0.0);
                ws.y = ground + _Lift;
            #endif
                output.positionWS = ws;
                output.positionCS = TransformWorldToHClip(ws);
                return output;
            }

            float Coverage(float2 xz, float2 local)
            {
            #if defined(_KIT_FOREST)
                float2 uv = xz * _PropHeightMap.xy + 0.5;
                float4 lc = SAMPLE_TEXTURE2D_LOD(_LcTex, sampler_LcTex, uv, 0);
                float cover = saturate((dot(lc, _CoverMask) - _CoverRange.x) / max(_CoverRange.y - _CoverRange.x, 0.001));
                float noise = ValueNoise(xz * _NoiseScale);
                return saturate(cover * (1.0 - _EdgeNoise * (1.0 - noise)));
            #elif defined(_KIT_SITE)
                float noise = ValueNoise(xz * _NoiseScale) * 0.65 + ValueNoise(xz * _NoiseScale * 2.7) * 0.35;
                float2 edge = pow(abs(local) + 1e-4, _Shape);
                float dist = pow(edge.x + edge.y, 1.0 / _Shape) + (noise - 0.5) * _EdgeNoise;
                return 1.0 - smoothstep(1.0 - _Softness, 1.0, dist);
            #else
                float noise = ValueNoise(xz * _NoiseScale);
                float dist = length(local) + (noise - 0.5) * _EdgeNoise;
                float falloff = 1.0 - smoothstep(1.0 - _Softness, 1.0, dist);
                return falloff * falloff;
            #endif
            }

            float3 GroundColor(float2 xz, float2 uv)
            {
            #if defined(_KIT_FOREST)
                return _Tint.rgb * SAMPLE_TEXTURE2D(_AtlasMacroTex, sampler_AtlasMacroTex, uv).rgb * 1.6;
            #elif defined(_KIT_SITE)
                return _Tint.rgb;
            #else
                float2 p = xz / max(_TerrTint.w, 0.0001) * _UrbanTiling;
                float3 urban = SAMPLE_TEXTURE2D_ARRAY(_KitAlbedo, sampler_KitAlbedo, p, _UrbanSlice).rgb;
                return urban * _Tint.rgb * 2.0;
            #endif
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.positionWS.xz * _PropHeightMap.xy + 0.5;
                float alpha = _Strength * Coverage(input.positionWS.xz, input.local.xy) * input.local.z;
            #if defined(_KIT_SITE)
                float shore = (SAMPLE_TEXTURE2D(_CoastSdfTex, sampler_CoastSdfTex, uv).r * 2.0 - 1.0) * _SeaCoast.x;
                alpha *= smoothstep(0.0, _ShoreFade, shore);
            #endif
                float3 col = AtlasSaturate(GroundColor(input.positionWS.xz, uv) * _TerrLook.y, _TerrLook.x);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
