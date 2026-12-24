Shader "GrandStrategy/AtlasWarBanner"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        LOD 100

        Pass
        {
            Name "WarBanner"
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
                float4 color : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 shape : TEXCOORD0;
                float4 color : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformWorldToHClip(input.positionOS.xyz);
                output.shape = input.shape;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                if (input.shape.w > 0.5)
                {
                    float shine = 0.45 + 0.8 * (1.0 - abs(input.shape.x - 0.4));
                    return half4(AtlasToWorking(float3(0.8, 0.6, 0.33) * shine), 1.0);
                }

                float2 place = input.shape.xy;
                float2 edge = min(place, 1.0 - place) * float2(1.6, 1.0);
                float3 gold = float3(0.95, 0.8, 0.5);
                float3 col = lerp(gold, input.color.rgb, smoothstep(0.045, 0.06, min(edge.x, edge.y)));
                float2 middle = (place - 0.5) * float2(1.6, 1.0);
                float reach = length(middle);
                col = lerp(col, gold, smoothstep(0.215, 0.2, reach) * smoothstep(0.155, 0.17, reach));
                float star = 0.1 + 0.045 * cos(atan2(middle.y, middle.x) * 5.0 - 1.57);
                col = lerp(col, float3(0.98, 0.9, 0.7), smoothstep(star + 0.01, star - 0.01, reach));
                return half4(AtlasToWorking(saturate(col * (0.86 + 0.3 * input.shape.z))), 1.0);
            }
            ENDHLSL
        }
    }
}
