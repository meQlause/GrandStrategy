Shader "GrandStrategy/AtlasCityLit"
{
    Properties
    {
        [Gamma] _PaneColor ("Window", Color) = (0.24, 0.33, 0.42, 1)
        [Gamma] _BandColor ("Glass Band", Color) = (0.95, 0.98, 0.99, 1)
        _Shade ("Contact Shade: Floor, Gain, Glass Shine, Glow", Vector) = (0.6, 26, 0.35, 0.9)
        _TintShare ("Political Tint Near", Range(0, 1)) = 0.35
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        LOD 150

        Pass
        {
            Name "CityForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasPropHeight.hlsl"
            #include "Assets/Shaders/Include/AtlasCrisisLib.hlsl"

            TEXTURE2D(_IdTex); SAMPLER(sampler_IdTex);
            TEXTURE2D(_PaletteTex); SAMPLER(sampler_PaletteTex);
            TEXTURE2D(_CoastSdfTex); SAMPLER(sampler_CoastSdfTex);
            float4 _SeaCoast;
            float4 _LightDir;
            float4 _TerrLook;
            float4 _PolFill;
            float4 _PolShade;
            float _PolMode;
            float _CityClock;
            float4 _CityLook;

            CBUFFER_START(UnityPerMaterial)
                float4 _PaneColor;
                float4 _BandColor;
                float4 _Shade;
                float _TintShare;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 normalOS : NORMAL;
                float4 color : COLOR;
                float2 wall : TEXCOORD0;
                float2 growth : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 color : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float2 wall : TEXCOORD3;
                nointerpolation float skin : TEXCOORD4;
            };

            float RiseOf(float stamp)
            {
                float part = saturate((_CityClock - stamp) / max(_CityLook.x, 0.01));
                float rest = 1.0 - part;
                return stamp > 0.0 ? 1.0 - rest * rest * rest : 1.0;
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float3 ws = input.positionOS;
                float above = max(ws.y - input.growth.y, 0.0);
                ws.y -= above * (1.0 - RiseOf(input.growth.x));
                output.positionWS = ws;
                output.positionCS = TransformWorldToHClip(ws);
                output.normalWS = input.normalOS.xyz * 2.0 - 1.0;
                output.color = input.color.rgb;
                output.wall = input.wall;
                output.skin = floor(input.color.a * 255.0 + 0.5);
                return output;
            }

            float Pattern(float value, float from, float width)
            {
                float soft = width + 0.0001;
                return smoothstep(from - soft, from + soft, value);
            }

            float3 Skinned(float3 col, float2 wall, float skin, float2 pixel)
            {
                float cell = _CityLook.y;
                float2 grid = wall / cell;
                float2 part = frac(grid);
                float2 soft = pixel / cell;
                float clear = 1.0 - smoothstep(0.35, 0.9, max(soft.x, soft.y));
                float paneU = Pattern(part.x, 0.36, soft.x) * (1.0 - Pattern(part.x, 0.96, soft.x));
                float paneV = Pattern(part.y, 0.38, soft.y) * (1.0 - Pattern(part.y, 0.96, soft.y));
                float band = 1.0 - Pattern(frac(grid.y * 0.8), 0.22, soft.y);
                float stripe = 1.0 - Pattern(frac(grid.x * 1.2), 0.3, soft.x);
                float isWindow = step(0.5, skin) * step(skin, 1.5);
                float isGlass = step(1.5, skin) * step(skin, 2.5);
                float isFarm = step(3.5, skin);
                col = lerp(col, _PaneColor.rgb, isWindow * lerp(0.3, paneU * paneV * 0.8, clear));
                col = lerp(col, _BandColor.rgb, isGlass * lerp(0.12, band * 0.55, clear));
                return lerp(col, _BandColor.rgb, isFarm * lerp(0.18, stripe * 0.6, clear));
            }

            float3 MapTint(float3 col, float3 positionWS, float idx)
            {
                if (idx >= 0.5 && _PolMode >= 0.5)
                {
                    float2 spot = float2((idx + 0.5) / 256.0, 0.5);
                    float3 pal = SAMPLE_TEXTURE2D_LOD(_PaletteTex, sampler_PaletteTex, spot, 0).rgb;
                    float fade = smoothstep(_PolFill.z, _PolFill.w, distance(_WorldSpaceCameraPos, positionWS));
                    float luma = dot(col, float3(0.299, 0.587, 0.114));
                    float ratio = luma / max(dot(pal, float3(0.299, 0.587, 0.114)), 0.02);
                    float amount = lerp(_PolFill.y, _PolFill.x, fade) * _TintShare;
                    col = lerp(col, pal * clamp(ratio, _PolShade.x, _PolShade.y), amount);
                }
                return AtlasSaturate(col * _TerrLook.y, _TerrLook.x);
            }

            float3 CrisisSite(float3 positionWS, float2 uv)
            {
                if (_CrisisView.x < 0.5)
                {
                    return float3(0.0, 0.0, 0.0);
                }

                float ground = PropGroundHeight(positionWS.xz);
                float coast = (SAMPLE_TEXTURE2D_LOD(_CoastSdfTex, sampler_CoastSdfTex, uv, 0).r * 2.0 - 1.0) * _SeaCoast.x;
                return float3(coast, max(ground, 0.0), positionWS.y - ground);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 pixel = fwidth(input.wall);
                float3 col = AtlasToWorking(Skinned(input.color, input.wall, input.skin, pixel));
                float3 normal = normalize(input.normalWS);
                float3 sun = normalize(_LightDir.xyz);
                float3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                float ndl = saturate(dot(normal, sun));
                float3 ambient = lerp(float3(0.30, 0.31, 0.31), float3(0.50, 0.55, 0.62), normal.y * 0.5 + 0.5);
                float contact = saturate(_Shade.x + input.wall.y * _Shade.y);
                float3 lit = col * (ambient * contact + ndl * float3(1.0, 0.96, 0.88) * lerp(contact, 1.0, 0.5));
                float isGlass = step(1.5, input.skin) * step(input.skin, 2.5);
                float shine = pow(saturate(dot(normal, normalize(sun + view))), 24.0) * _Shade.z;
                float edge = pow(1.0 - saturate(dot(normal, view)), 3.0) * 0.25;
                lit += isGlass * (shine + edge) * float3(0.85, 0.95, 1.0);
                float isGlow = step(2.5, input.skin) * step(input.skin, 3.5);
                lit = lerp(lit, col * (1.0 + _Shade.w), isGlow);
                float2 uv = input.positionWS.xz * _PropHeightMap.xy + 0.5;
                float idx = AtlasDecodeId(SAMPLE_TEXTURE2D_LOD(_IdTex, sampler_IdTex, uv, 0).rg);
                float isLit = step(0.5, input.skin) * step(input.skin, 3.5) * (1.0 - saturate(normal.y * 4.0));
                float2 cell = frac(input.wall / _CityLook.y);
                float pane = isLit * (0.35 + 0.65 * step(0.45, cell.x) * step(0.4, cell.y));
                lit = MapTint(lit, input.positionWS, idx);
                float3 site = CrisisSite(input.positionWS, uv);
                return half4(CrisisTown(lit, pane, input.positionWS, site, idx), 1.0);
            }
            ENDHLSL
        }
    }
}
