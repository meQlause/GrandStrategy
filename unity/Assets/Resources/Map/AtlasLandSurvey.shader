Shader "Hidden/GrandStrategy/AtlasLandSurvey"
{
    Properties
    {
        _CoverA ("Land Cover A", 2D) = "black" {}
        _CoverB ("Land Cover B", 2D) = "black" {}
        _Shade ("Tint", 2D) = "black" {}
        _Terrain ("Slope And Coast", 2D) = "black" {}
        _Ink ("Rivers, Lakes, Built", 2D) = "black" {}
        _ClimateTex ("Climate", 2D) = "black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"

            sampler2D _CoverA;
            sampler2D _CoverB;
            sampler2D _Terrain;
            sampler2D _Ink;
            sampler2D _ClimateTex;
            float4 _Ink_TexelSize;
            float4 _SurveyA;
            float4 _SurveyB;
            float4 _SurveyC;
            float _SurveyCrop;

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
                float4 cover = 0;
                float4 rest = 0;
                float slope = 0;
                float lake = 0;
                float built = 0;
                float river = 1;
                float coast = 1;
                [unroll] for (int tap = 0; tap < 4; tap++)
                {
                    float2 uv = i.uv + (float2(tap % 2, tap / 2) - 0.5) * _Ink_TexelSize.xy;
                    float4 ink = tex2Dlod(_Ink, float4(uv, 0, 0));
                    float4 land = tex2Dlod(_Terrain, float4(uv, 0, 0));
                    cover += tex2Dlod(_CoverA, float4(uv, 0, 0)) * 0.25;
                    rest += tex2Dlod(_CoverB, float4(uv, 0, 0)) * 0.25;
                    slope += land.b * 0.25;
                    lake += ink.b * 0.25;
                    built = max(built, ink.a);
                    river = min(river, ink.g);
                    coast = min(coast, land.a);
                }

                float lat = tex2Dlod(_ClimateTex, float4(i.uv, 0, 0)).a * 90.0;
                float harsh = max(smoothstep(_SurveyA.x, _SurveyA.y, slope), smoothstep(_SurveyA.z, _SurveyA.w, rest.b));
                harsh = max(harsh, _SurveyB.x * smoothstep(0.3, 0.9, rest.g));
                harsh = max(harsh, step(_SurveyB.z, lake));
                harsh = max(harsh, _SurveyB.w * smoothstep(_SurveyC.x, _SurveyC.y, lat));
                harsh = max(harsh, _SurveyB.y * rest.a);
                float appeal = _SurveyC.z * (1.0 - smoothstep(0.5, 1.0, coast));
                appeal += _SurveyC.w * (1.0 - smoothstep(0.1, 0.9, river)) + _SurveyCrop * cover.b;
                return float4(built, harsh, saturate(appeal), 1.0);
            }
            ENDCG
        }
    }
}
