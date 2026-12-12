Shader "GrandStrategy/AtlasOcean3D"
{
    Properties
    {
        [NoScaleOffset] _TileTerrain ("Normal Slope Coast", 2D) = "gray" {}
        _TileXform ("Tile Transform", Vector) = (1, 1, 0, 0)
        _LightDir ("Sun Direction", Vector) = (0.42, 0.82, -0.38, 0)
        _SeaFrame ("Frame Mode", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 200

        Pass
        {
            Name "AtlasForward"
            Tags { "LightMode"="UniversalForward" }
            Offset 1, 1

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile _ _SEA_LOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"
            #include "Assets/Shaders/Include/AtlasSeaLib.hlsl"

            TEXTURE2D(_TileTerrain); SAMPLER(sampler_TileTerrain);

            float4 _TerrMix;
            float4 _TerrLook;
            float4 _SeaExtra;

            CBUFFER_START(UnityPerMaterial)
                float4 _TileXform;
                float4 _TileTerrain_TexelSize;
                float4 _LightDir;
                float _SeaFrame;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 tuv = input.uv * _TileXform.xy + _TileXform.zw;
                float coastPx = (SAMPLE_TEXTURE2D(_TileTerrain, sampler_TileTerrain, tuv).a * 2.0 - 1.0) * _TerrMix.z;
                coastPx = lerp(coastPx, -_TerrMix.z, _SeaFrame);

                float unitsPerPx = _SeaExtra.x / max(_TileTerrain_TexelSize.z * _TileXform.x, 1.0);
                float shore = -CoastUnits(coastPx, _TerrMix.z, unitsPerPx, input.uv);
                float2 outside = max(abs(input.uv - 0.5) * _SeaExtra.xy - _SeaExtra.xy * 0.5, 0.0);
                float frame = _SeaFrame * smoothstep(0.0, _SeaExtra.z, length(outside));
                float depth = lerp(SeaDepth(input.uv), 1.0, frame);
                float3 col = ShadeSea(input.positionWS, _LightDir.xyz, float2(max(shore, 0.0), depth));
                return half4(AtlasSaturate(col * _TerrLook.y, _TerrLook.x), 1.0);
            }
            ENDHLSL
        }
    }
}
