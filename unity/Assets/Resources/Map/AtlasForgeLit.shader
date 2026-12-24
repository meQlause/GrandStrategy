Shader "GrandStrategy/AtlasForgeLit"
{
    Properties
    {
        [NoScaleOffset] _EraTex ("Palette", 2D) = "gray" {}
        [Gamma] _Team ("Team", Color) = (0.5, 0.5, 0.5, 1)
        [Gamma] _CamoA ("Second Paint", Color) = (0.3, 0.3, 0.3, 1)
        [Gamma] _CamoB ("Third Paint", Color) = (0.2, 0.2, 0.2, 1)
        [Gamma] _RimColor ("Rim Color", Color) = (1, 0.95, 0.87, 1)
        _Camo ("Pattern, Size, Strength, Seed", Vector) = (0, 1, 0, 0)
        _Look ("Edge, AO, Rim Strength, Rim Power", Vector) = (0.25, 0.85, 0.18, 3)
        _Ground ("Ground: Origin, Fixed, Drape", Float) = 0
        _Burn ("Burnt", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        LOD 150

        Pass
        {
            Name "ForgeForward"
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

            TEXTURE2D(_EraTex); SAMPLER(sampler_EraTex);
            float4 _LightDir;

            CBUFFER_START(UnityPerMaterial)
                float4 _Team;
                float4 _CamoA;
                float4 _CamoB;
                float4 _RimColor;
                float4 _Camo;
                float4 _Look;
                float _Ground;
                float _Burn;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 marks : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 paintAt : TEXCOORD2;
                float4 marks : TEXCOORD3;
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

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 ws = TransformObjectToWorld(input.positionOS.xyz);
#if !defined(_UNIT_FREE)
                ws = PlaceOnGround(ws);
#endif
                output.positionWS = ws;
                output.positionCS = TransformWorldToHClip(ws);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.paintAt = input.positionOS.xyz / max(_Camo.y, 0.001) + _Camo.w;
                output.marks = input.marks;
                return output;
            }

            float Speck(float3 cell)
            {
                float3 mixed = frac(cell * 0.1031);
                mixed += dot(mixed, mixed.zyx + 31.32);
                return frac((mixed.x + mixed.y) * mixed.z);
            }

            float Cloud(float3 at)
            {
                float3 cell = floor(at);
                float3 part = frac(at);
                part = part * part * (3.0 - 2.0 * part);
                float2 next = float2(0.0, 1.0);
                float4 low = float4(Speck(cell), Speck(cell + next.yxx), Speck(cell + next.xyx), Speck(cell + next.yyx));
                float4 high = float4(Speck(cell + next.xxy), Speck(cell + next.yxy), Speck(cell + next.xyy), Speck(cell + 1.0));
                float4 level = lerp(low, high, part.z);
                float2 row = lerp(level.xz, level.yw, part.x);
                return lerp(row.x, row.y, part.y);
            }

            float Fold(float at)
            {
                return abs(frac(at) - 0.5) * 2.0;
            }

            float2 Shards(float3 at)
            {
                float first = Fold(dot(at, float3(0.45, 0.23, 0.31))) + Fold(dot(at, float3(-0.27, 0.40, 0.52)));
                float second = Fold(dot(at, float3(0.33, 0.30, -0.47))) + Fold(dot(at, float3(0.58, -0.35, 0.20)));
                return first * float2(0.5, 0.0) + second * float2(0.0, 0.5);
            }

            float3 Painted(float3 base, float3 at)
            {
                if (_Camo.x < 0.5)
                {
                    return base;
                }

                float2 field;
                float2 limit = float2(0.56, 0.62);
                if (_Camo.x > 3.5)
                {
                    field = Shards(at);
                    limit = float2(0.55, 0.64);
                }
                else
                {
                    float3 spot = at * 1.4;
                    if (_Camo.x > 2.5)
                    {
                        spot = floor(at / 0.17) * 0.24;
                    }
                    else if (_Camo.x > 1.5)
                    {
                        spot = float3(dot(at, float3(1.0, 0.2, 0.35)) * 2.6, at.y * 0.8, at.z * 0.6);
                    }
                    field = float2(Cloud(spot), Cloud(spot + 17.3));
                }

                base = lerp(base, AtlasToWorking(_CamoA.rgb), step(limit.x, field.x) * _Camo.z);
                return lerp(base, AtlasToWorking(_CamoB.rgb), step(limit.y, field.y) * _Camo.z);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float slot = floor(input.marks.r * 255.0 / 32.0 + 0.25);
                float column = (slot + 0.5) / 8.0;
                float3 base = AtlasToWorking(SAMPLE_TEXTURE2D(_EraTex, sampler_EraTex, float2(column, 0.25)).rgb);
                float3 rme = SAMPLE_TEXTURE2D(_EraTex, sampler_EraTex, float2(column, 0.75)).rgb;
                float3 col = slot < 0.5 ? Painted(base, input.paintAt) : base;
                col = lerp(col, float3(0.52, 0.49, 0.40), saturate(input.marks.b) * _Look.x);
                col = lerp(col, AtlasToWorking(_Team.rgb), step(0.5, input.marks.g));
                float shade = input.marks.a;
                float ao = lerp(1.0, shade, _Look.y);
                float rough = lerp(rme.x, 0.95, _Burn);
                float metal = rme.y * (1.0 - _Burn);
                col = lerp(col, float3(0.012, 0.010, 0.009), _Burn);

                float3 n = normalize(input.normalWS);
                float3 sun = normalize(_LightDir.xyz);
                float3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                float ndl = saturate(dot(n, sun));
                float3 ambient = lerp(float3(0.20, 0.21, 0.19), float3(0.48, 0.55, 0.64), n.y * 0.5 + 0.5);
                float3 diffuse = col * (1.0 - metal) * (ambient * ao + ndl * float3(1.0, 0.96, 0.88) * lerp(1.0, ao, 0.35));
                float spec = pow(saturate(dot(n, normalize(sun + view))), lerp(220.0, 10.0, rough)) * (1.0 - rough);
                float3 specColor = lerp(float3(0.04, 0.04, 0.04), col, metal);
                float rim = pow(1.0 - saturate(dot(n, view)), _Look.w) * _Look.z;
                float3 lit = diffuse + specColor * spec * (0.4 + 0.6 * ndl) + col * metal * ambient * 0.5;
                lit += base * rme.z * 4.0 * (1.0 - _Burn) + AtlasToWorking(_RimColor.rgb) * rim;
                return half4(lit, 1.0);
            }
            ENDHLSL
        }
    }
}
