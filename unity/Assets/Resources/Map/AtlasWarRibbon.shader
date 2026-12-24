Shader "GrandStrategy/AtlasWarRibbon"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" }
        LOD 100

        Pass
        {
            Name "WarRibbon"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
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
                float4 color : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 closer = input.positionOS.xyz + normalize(_WorldSpaceCameraPos - input.positionOS.xyz) * 0.07;
                float4 raised = TransformWorldToHClip(closer);
                output.positionCS = TransformWorldToHClip(input.positionOS.xyz);
                output.positionCS.z = raised.z / raised.w * output.positionCS.w;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(AtlasToWorking(input.color.rgb), input.color.a);
            }
            ENDHLSL
        }
    }
}
