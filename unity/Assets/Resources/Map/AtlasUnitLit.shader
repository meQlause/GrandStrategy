Shader "GrandStrategy/AtlasUnitLit"
{
    Properties
    {
        [NoScaleOffset] _MaskTex ("Mask", 2D) = "black" {}
        [NoScaleOffset] _NormalTex ("Normal", 2D) = "bump" {}
        [NoScaleOffset] _AoTex ("AO", 2D) = "white" {}
        [NoScaleOffset] _MatIdTex ("Material Id", 2D) = "black" {}
        [NoScaleOffset] _EraTex ("Era Palette", 2D) = "gray" {}
        [Gamma] _Team ("Team", Color) = (0.5, 0.5, 0.5, 1)
        [Gamma] _Dust ("Dust", Color) = (0.55, 0.48, 0.37, 1)
        [Gamma] _RimColor ("Rim Color", Color) = (1, 0.95, 0.87, 1)
        _Look ("Team Primary, Team Tint, AO, Edge Highlight", Vector) = (1, 0.05, 0.85, 0.22)
        _Wear ("Wear, Dirt, Macro Variation, Rim Power", Vector) = (0.45, 0.5, 0.16, 3)
        _RimStrength ("Rim Strength", Float) = 0.18
        _Ground ("Ground: Origin, Fixed, Drape", Float) = 0
        _Scatter ("Scatter: None, City, Forest", Float) = 0
        _Growth ("City Growth", Range(0, 1.1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        LOD 150

        Pass
        {
            Name "UnitForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _UNIT_FREE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasPropHeight.hlsl"
            #include "Assets/Shaders/Include/AtlasLandUseLib.hlsl"

            TEXTURE2D(_MaskTex); SAMPLER(sampler_MaskTex);
            TEXTURE2D(_NormalTex); SAMPLER(sampler_NormalTex);
            TEXTURE2D(_AoTex); SAMPLER(sampler_AoTex);
            TEXTURE2D(_MatIdTex); SAMPLER(sampler_MatIdTex);
            TEXTURE2D(_EraTex); SAMPLER(sampler_EraTex);
            float4 _LightDir;
            TEXTURE2D(_LcTex); SAMPLER(sampler_LcTex);
            TEXTURE2D(_CoastSdfTex); SAMPLER(sampler_CoastSdfTex);
            TEXTURE2D(_AtlasMacroTex); SAMPLER(sampler_AtlasMacroTex);
            TEXTURE2D(_IdTex); SAMPLER(sampler_IdTex);
            TEXTURE2D(_PaletteTex); SAMPLER(sampler_PaletteTex);
            float4 _SeaCoast;
            float4 _TerrLook;
            float4 _PolFill;
            float4 _PolShade;
            float _PolMode;
            float _ScatterShore;
            float _ScatterKeep;

            CBUFFER_START(UnityPerMaterial)
                float4 _Team;
                float4 _Dust;
                float4 _RimColor;
                float4 _Look;
                float4 _Wear;
                float _RimStrength;
                float _Ground;
                float _Scatter;
                float _Growth;
                float _Soft;
                float _SeaCut;
                float _RegionTint;
                float4 _CoverMask;
                float4 _CoverRange;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                float3 anchor : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 tangentWS : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
            };

            float3 PlaceOnGround(float3 ws)
            {
                float3 placed = ws;
                if (_Ground < 0.5)
                {
                    placed = SnapToGround(ws);
                }
                else if (_Ground > 1.5)
                {
                    placed.y += PropGroundHeight(ws.xz) - GetObjectToWorldMatrix()._m13;
                }
                return placed;
            }

            float Reveal(float2 xz, float ground, float threshold)
            {
                float2 uv = xz * _PropHeightMap.xy + 0.5;
                float amount = _Growth;
                bool onLand = ground >= _SeaCut;
                if (_Scatter > 1.5)
                {
                    float4 lc = SAMPLE_TEXTURE2D_LOD(_LcTex, sampler_LcTex, uv, 0);
                    float span = max(_CoverRange.y - _CoverRange.x, 0.001);
                    amount = saturate((dot(lc, _CoverMask) - _CoverRange.x) / span) * _ScatterKeep;
                    amount *= ForestLeft(LandUseAt(uv), xz);
                    float shore = SAMPLE_TEXTURE2D_LOD(_CoastSdfTex, sampler_CoastSdfTex, uv, 0).r * 2.0 - 1.0;
                    onLand = shore * _SeaCoast.x >= _ScatterShore;
                }
                return onLand ? saturate((amount - threshold) / max(_Soft, 0.001)) : 0.0;
            }

            float3 Scattered(float3 ws, float3 anchor, out float shown)
            {
                float3 center = TransformObjectToWorld(float3(anchor.y, 0.0, anchor.z));
                float ground = PropGroundHeight(center.xz);
                float reveal = Reveal(center.xz, ground, anchor.x);
                shown = reveal > 0.02 ? 1.0 : 0.0;
                ws.y = ground + (ws.y - GetObjectToWorldMatrix()._m13) * sqrt(reveal);
                return ws;
            }

            float3 MapTint(float3 col, float3 positionWS)
            {
                float2 uv = positionWS.xz * _PropHeightMap.xy + 0.5;
                float3 macro = SAMPLE_TEXTURE2D(_AtlasMacroTex, sampler_AtlasMacroTex, uv).rgb;
                float3 chroma = macro / max(dot(macro, float3(0.299, 0.587, 0.114)), 0.05);
                col = lerp(col, col * chroma, _RegionTint);
                float2 enc = SAMPLE_TEXTURE2D_LOD(_IdTex, sampler_IdTex, uv, 0).rg;
                float idx = AtlasDecodeId(enc);
                if (idx >= 0.5 && _PolMode >= 0.5)
                {
                    float2 spot = float2((idx + 0.5) / 256.0, 0.5);
                    float3 pal = SAMPLE_TEXTURE2D_LOD(_PaletteTex, sampler_PaletteTex, spot, 0).rgb;
                    float fade = smoothstep(_PolFill.z, _PolFill.w, distance(_WorldSpaceCameraPos, positionWS));
                    float luma = dot(col, float3(0.299, 0.587, 0.114));
                    float ratio = luma / max(dot(pal, float3(0.299, 0.587, 0.114)), 0.02);
                    col = lerp(col, pal * clamp(ratio, _PolShade.x, _PolShade.y), lerp(_PolFill.y, _PolFill.x, fade));
                }
                return AtlasSaturate(col * _TerrLook.y, _TerrLook.x);
            }

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 ws = TransformObjectToWorld(input.positionOS.xyz);
                float shown = 1.0;
                if (_Scatter > 0.5)
                {
                    ws = Scattered(ws, input.anchor, shown);
                }
                else
                {
#if !defined(_UNIT_FREE)
                    ws = PlaceOnGround(ws);
#endif
                }
                output.positionWS = ws;
                output.positionCS = shown > 0.5 ? TransformWorldToHClip(ws) : float4(0, 0, 0, 0);
                output.uv = input.uv;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.tangentWS = float4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w * GetOddNegativeScale());
                return output;
            }

            float Blotch(float2 uv)
            {
                float2 p = uv * 24.0;
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float2 i = floor(p);
                float a = frac(sin(dot(i, float2(12.9898, 78.233))) * 43758.5453);
                float b = frac(sin(dot(i + float2(1, 0), float2(12.9898, 78.233))) * 43758.5453);
                float c = frac(sin(dot(i + float2(0, 1), float2(12.9898, 78.233))) * 43758.5453);
                float d = frac(sin(dot(i + float2(1, 1), float2(12.9898, 78.233))) * 43758.5453);
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float3 Albedo(float2 uv, float4 mask, float2 eraUv)
            {
                float3 base = AtlasToWorking(SAMPLE_TEXTURE2D(_EraTex, sampler_EraTex, eraUv).rgb);
                float3 steel = AtlasToWorking(SAMPLE_TEXTURE2D(_EraTex, sampler_EraTex, float2(3.5 / 8.0, 0.25)).rgb);
                float3 col = base * ((1.0 - _Wear.z) + Blotch(uv) * _Wear.z * 2.0);
                float3 team = AtlasToWorking(_Team.rgb);
                col = lerp(col, team, saturate(mask.g * _Look.y));
                col = lerp(col, team, saturate(mask.r * _Look.x));
                float chipFrom = (1.0 - _Wear.x) * 0.7;
                float chip = saturate((mask.b - chipFrom) / 0.15);
                col = lerp(col, steel, saturate(mask.b * _Look.w));
                col = lerp(col, steel, chip);
                float grime = saturate(mask.a * _Wear.y * 0.85);
                col = lerp(col, AtlasToWorking(_Dust.rgb), grime);
                return col;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float4 mask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, input.uv);
                float matId = SAMPLE_TEXTURE2D(_MatIdTex, sampler_MatIdTex, input.uv).r;
                float matIndex = min(floor(matId * 8.0), 6.0);
                float2 eraUv = float2((matIndex + 0.5) / 8.0, 0.25);
                float3 rm = SAMPLE_TEXTURE2D(_EraTex, sampler_EraTex, float2(eraUv.x, 0.75)).rgb;
                float ao = SAMPLE_TEXTURE2D(_AoTex, sampler_AoTex, input.uv).r;
                float3 col = Albedo(input.uv, mask, eraUv);
                col *= lerp(1.0, ao, _Look.z);

                float3 nTs = SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, input.uv).rgb * 2.0 - 1.0;
                float3 nGeo = normalize(input.normalWS);
                float3 bitangent = cross(nGeo, input.tangentWS.xyz) * input.tangentWS.w;
                float3 n = normalize(nTs.x * input.tangentWS.xyz + nTs.y * bitangent + nTs.z * nGeo);
                float3 sun = normalize(_LightDir.xyz);
                float3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                float rough = lerp(rm.x, 0.95, saturate(mask.a * _Wear.y));
                float metal = rm.y;
                float ndl = saturate(dot(n, sun));
                float3 ambient = lerp(float3(0.20, 0.21, 0.19), float3(0.48, 0.55, 0.64), n.y * 0.5 + 0.5);
                float3 diffuse = col * (1.0 - metal) * (ambient * ao + ndl * float3(1.0, 0.96, 0.88));
                float spec = pow(saturate(dot(n, normalize(sun + view))), lerp(220.0, 10.0, rough)) * (1.0 - rough);
                float3 specColor = lerp(float3(0.04, 0.04, 0.04), col, metal);
                float rim = pow(1.0 - saturate(dot(nGeo, view)), _Wear.w) * _RimStrength;
                float3 lit = diffuse + specColor * spec * (0.4 + 0.6 * ndl) + col * metal * ambient * 0.5;
                lit += col * rm.z * 4.0 + AtlasToWorking(_RimColor.rgb) * rim;
                if (_Scatter > 0.5)
                {
                    lit = MapTint(lit, input.positionWS);
                }
                return half4(lit, 1.0);
            }
            ENDHLSL
        }
    }
}
