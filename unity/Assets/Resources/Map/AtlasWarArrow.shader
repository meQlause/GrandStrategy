Shader "GrandStrategy/AtlasWarArrow"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        LOD 100

        Pass
        {
            Name "WarArrow"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 shape : TEXCOORD0;
                float4 size : TEXCOORD1;
                float4 color : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 shape : TEXCOORD0;
                float4 size : TEXCOORD1;
                float4 color : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.shape = input.shape;
                output.size = input.size;
                output.color = input.color;
                return output;
            }

            float3 Body(float3 team, float2 place, float chevron, float edge)
            {
                float3 col = team * lerp(0.72, 1.12, place.x) * (1.0 - 0.13 * place.y);
                col = lerp(col, min(team * 1.5 + 0.18, 1.0), chevron * 0.55);
                col *= 1.0 + 0.18 * (1.0 - smoothstep(0.0, 0.4, abs(place.y)));
                return lerp(col, float3(0.98, 0.86, 0.6), edge * 0.95);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float along = input.shape.x * input.size.x;
                float left = input.size.x - along;
                float width = input.size.y;
                float pixel = input.size.w / width;
                float isHead = step(left, input.size.z);
                float body = 0.52 * lerp(0.42, 1.0, smoothstep(0.0, 1.0, along / max(input.size.x - input.size.z, 0.01)));
                float inside = lerp(body, left / input.size.z, isHead) - abs(input.shape.y);
                float cover = smoothstep(0.0, pixel * 1.2, inside);
                clip(cover - 0.002);
                float tail = smoothstep(0.02, 0.2, input.shape.x);
                if (input.shape.w > 1.5)
                {
                    float shade = 0.42 * smoothstep(0.0, 0.35, inside) * smoothstep(0.0, 0.12, input.shape.x);
                    return half4(0.0, 0.004, 0.01, input.color.a * shade);
                }

                float rim = inside * lerp(1.0, 0.82, isHead);
                float phase = frac(along / (width * 1.5) - input.shape.z + abs(input.shape.y) * 0.55);
                float chevron = smoothstep(0.0, 0.08, phase) * (1.0 - smoothstep(0.36, 0.5, phase));
                float gold = 1.0 - smoothstep(pixel * 2.2, pixel * 3.6, rim);
                float dark = 1.0 - smoothstep(pixel * 0.9, pixel * 1.7, rim);
                float3 col = lerp(Body(input.color.rgb, input.shape.xy, chevron, gold), float3(0.09, 0.07, 0.05), dark);
                float gaps = smoothstep(0.0, 0.06, phase) * (1.0 - smoothstep(0.62, 0.7, phase));
                float dash = input.shape.w > 0.5 ? lerp(gaps, 1.0, isHead) : 1.0;
                return half4(AtlasToWorking(saturate(col)), input.color.a * cover * tail * dash * 0.94);
            }
            ENDHLSL
        }
    }
}
