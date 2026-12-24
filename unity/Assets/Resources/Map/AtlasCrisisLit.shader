Shader "GrandStrategy/AtlasCrisisLit"
{
    Properties
    {
        [Gamma] _TeamColor ("Team", Color) = (0.82, 0.18, 0.14, 1)
        _Cloth ("Cloth: Waves, Speed, Reach, Dip", Vector) = (5.5, 5, 0.13, 0.05)
        _Blink ("Lamp: Rate, Bright, Dim, Rim", Vector) = (1.7, 2.6, 0.35, 0.22)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+2" }
        LOD 150

        Pass
        {
            Name "CrisisForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"

            float4 _LightDir;
            float4 _TerrLook;
            float _CrisisClock;

            CBUFFER_START(UnityPerMaterial)
                float4 _TeamColor;
                float4 _Cloth;
                float4 _Blink;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float2 cloth : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 color : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float glow : TEXCOORD3;
            };

            float Lamp(float3 color, float2 origin)
            {
                float shift = step(color.r, color.b) * 0.5 + frac(dot(origin, float2(37.7, 91.3)));
                return frac(_CrisisClock * _Blink.x + shift) < 0.5 ? _Blink.y : _Blink.z;
            }

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float kind = floor(input.color.a * 255.0 + 0.5);
                float4x4 model = GetObjectToWorldMatrix();
                float2 origin = float2(model._m03, model._m23);
                float isCloth = step(1.5, kind) * step(kind, 3.5);
                float isTeam = step(0.5, kind) * step(kind, 1.5) + step(2.5, kind) * step(kind, 3.5);
                float isLamp = step(3.5, kind);
                float wave = input.cloth.x * _Cloth.x - _CrisisClock * _Cloth.y + origin.x * 40.0;
                float3 local = input.positionOS.xyz;
                local.z += isCloth * sin(wave) * input.cloth.x * _Cloth.z;
                local.y += isCloth * (cos(wave * 0.7) - 1.0) * input.cloth.x * _Cloth.w;
                output.positionWS = TransformObjectToWorld(local);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                float3 lean = float3(isCloth * cos(wave) * 0.5, 0.0, 0.0);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS + lean);
                float3 team = _TeamColor.rgb * (0.85 + 0.15 * input.color.rgb);
                output.color = AtlasToWorking(lerp(input.color.rgb, team, isTeam));
                output.glow = isLamp * lerp(Lamp(input.color.rgb, origin), 1.5, step(4.5, kind));
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS);
                float3 sun = normalize(_LightDir.xyz);
                float3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                float ndl = saturate(dot(normal, sun));
                float3 ambient = lerp(float3(0.34, 0.35, 0.36), float3(0.58, 0.63, 0.7), normal.y * 0.5 + 0.5);
                float3 lit = input.color * (ambient + ndl * float3(1.0, 0.96, 0.88));
                lit += pow(1.0 - saturate(dot(normal, view)), 3.0) * _Blink.w * input.color;
                lit = lerp(lit, input.color * input.glow, step(0.01, input.glow));
                return half4(AtlasSaturate(lit * _TerrLook.y, _TerrLook.x), 1.0);
            }
            ENDHLSL
        }
    }
}
