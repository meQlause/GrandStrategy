Shader "GrandStrategy/AtlasWarFx"
{
    Properties
    {
        [NoScaleOffset] _NoiseTex ("Noise", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
        LOD 100

        Pass
        {
            Name "WarFx"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shaders/Include/AtlasCommon.hlsl"

            TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 disc : TEXCOORD0;
                float4 color : TEXCOORD1;
                float4 state : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 disc : TEXCOORD0;
                float4 color : TEXCOORD1;
                float4 state : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformWorldToHClip(input.positionOS.xyz);
                output.disc = input.disc;
                output.color = float4(AtlasToWorking(input.color.rgb), input.color.a);
                output.state = input.state;
                return output;
            }

            float Cloud(float2 disc, float age, float seed)
            {
                float2 coarse = disc * 0.17 + float2(seed * 7.3, seed * 3.1) + age * 0.05;
                float2 fine = disc * 0.45 + float2(seed * 2.7, seed * 9.1) - age * 0.08;
                return SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, coarse).r * 0.65
                    + SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, fine).r * 0.35;
            }

            float4 Light(float kind, float2 disc, float4 color)
            {
                float gap = length(disc);
                float flash = (exp(-gap * gap * 7.0) * 0.7 + exp(-gap * gap * 50.0) * 1.2) * (1.0 - smoothstep(0.75, 1.0, gap));
                float streak = (1.0 - disc.y * disc.y) * smoothstep(-1.0, 1.0, disc.x);
                float ring = smoothstep(0.62, 0.9, gap) * (1.0 - smoothstep(0.92, 1.0, gap));
                float glow = kind < 2.5 ? flash : kind < 3.5 ? streak : ring;
                return float4(color.rgb * glow * color.a, kind > 3.5 ? ring * color.a * 0.35 : 0.0);
            }

            float4 Fire(float body, float age, float alpha)
            {
                float hot = body * (1.0 - age);
                float3 flame = lerp(float3(0.787, 0.022, 0.0015), float3(1.0, 0.477, 0.033), smoothstep(0.15, 0.6, hot));
                flame = lerp(flame, float3(1.0, 0.93, 0.6), smoothstep(0.6, 0.95, hot));
                float heat = smoothstep(0.0, 0.45, hot * (1.2 - age * 0.7));
                float cover = body * alpha;
                return float4(lerp(float3(0.008, 0.006, 0.005), flame, heat) * cover, cover * lerp(1.0, 0.55, heat));
            }

            half4 frag(Varyings input) : SV_Target
            {
                float kind = floor(input.state.x + 0.5);
                if (kind > 1.5 && kind < 4.5)
                {
                    return Light(kind, input.disc, input.color);
                }

                float gap = length(input.disc);
                float cloud = Cloud(input.disc, input.state.y, input.state.z);
                if (kind > 5.5)
                {
                    float foam = (1.0 - smoothstep(0.2, 1.0, gap)) * smoothstep(0.35, 0.7, cloud) * input.color.a;
                    return half4(input.color.rgb * foam, foam);
                }

                float body = 1.0 - smoothstep(0.25, 1.0, gap + (0.5 - cloud) * 0.95);
                if (kind > 0.5 && kind < 1.5)
                {
                    return Fire(body, input.state.y, input.color.a);
                }

                float light = 0.4 + 0.7 * saturate((input.disc.x * -0.45 + input.disc.y * 0.75) * 0.6 + cloud - 0.4);
                float cover = body * input.color.a;
                return half4(input.color.rgb * light * cover, cover);
            }
            ENDHLSL
        }
    }
}
