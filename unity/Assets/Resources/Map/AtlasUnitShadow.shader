Shader "GrandStrategy/AtlasUnitShadow"
{
    Properties
    {
        _Alpha ("Alpha", Range(0, 1)) = 0.55
        _Lift ("Lift", Float) = 0.0004
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        LOD 100

        Pass
        {
            Name "UnitShadow"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasPropHeight.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Alpha;
                float _Lift;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                float3 ws = SnapToGround(TransformObjectToWorld(input.positionOS.xyz));
                ws.y += _Lift;
                output.positionCS = TransformWorldToHClip(ws);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float dist = length(input.uv * 2.0 - 1.0);
                float soft = 1.0 - smoothstep(0.25, 1.0, dist);
                return half4(0.0, 0.02, 0.05, soft * soft * _Alpha);
            }
            ENDHLSL
        }
    }
}
