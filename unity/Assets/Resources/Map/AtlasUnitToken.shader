Shader "GrandStrategy/AtlasUnitToken"
{
    Properties
    {
        [NoScaleOffset] _TokenTex ("Token Channels", 2D) = "black" {}
        [Gamma] _Team ("Team", Color) = (0.5, 0.5, 0.5, 1)
        [Gamma] _Stroke ("Stroke", Color) = (0.09, 0.13, 0.18, 1)
        [Gamma] _Symbol ("Symbol", Color) = (1, 1, 1, 1)
        _Lift ("Lift", Float) = 0.01
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Name "UnitToken"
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
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasPropHeight.hlsl"

            TEXTURE2D(_TokenTex); SAMPLER(sampler_TokenTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Team;
                float4 _Stroke;
                float4 _Symbol;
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
                float4 tex = SAMPLE_TEXTURE2D(_TokenTex, sampler_TokenTex, input.uv);
                float alpha = saturate(tex.r + tex.g + tex.b);
                float3 col = tex.r * _Team.rgb + tex.g * _Symbol.rgb + tex.b * _Stroke.rgb;
                clip(alpha - 0.02);
                return half4(AtlasToWorking(col / max(alpha, 0.001)), alpha);
            }
            ENDHLSL
        }
    }
}
