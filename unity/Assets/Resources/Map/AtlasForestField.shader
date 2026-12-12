Shader "Hidden/GrandStrategy/AtlasForestField"
{
    Properties
    {
        _Lc0Tex ("Land Cover A", 2D) = "black" {}
        _ClimateTex ("Climate", 2D) = "black" {}
        _Mip ("Source Mip", Float) = 2
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _Lc0Tex;
            sampler2D _ClimateTex;
            float _Mip;

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(appdata_img v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float4 lc = tex2Dlod(_Lc0Tex, float4(i.uv, 0, _Mip));
                float4 climate = tex2Dlod(_ClimateTex, float4(i.uv, 0, 0));
                float forest = saturate(lc.r + lc.g);
                float needle = lc.g / max(lc.r + lc.g, 0.001);
                float zone = climate.g * 0.5 + climate.b;
                return float4(forest, needle, lc.b, zone);
            }
            ENDCG
        }
    }
}
