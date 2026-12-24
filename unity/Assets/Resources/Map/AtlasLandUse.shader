Shader "Hidden/GrandStrategy/AtlasLandUse"
{
    Properties
    {
        _OrderTex ("Growth Order", 2D) = "white" {}
        _SeatTex ("Province Seat", 2D) = "black" {}
        _LimitTex ("Province Limits", 2D) = "black" {}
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

            sampler2D _OrderTex;
            sampler2D _SeatTex;
            sampler2D_float _LimitTex;
            float4 _LandGrid;
            float4 _LandSoft;
            float4 _LandLevels;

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

            float hash21(float2 cell)
            {
                float2 p = frac(fmod(cell, 211.0) * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float low = lerp(hash21(cell), hash21(cell + float2(1, 0)), f.x);
                float high = lerp(hash21(cell + float2(0, 1)), hash21(cell + float2(1, 1)), f.x);
                return lerp(low, high, f.y);
            }

            float seatAt(float2 uv)
            {
                return round(tex2Dlod(_SeatTex, float4(uv, 0, 0)).r * 65535.0);
            }

            float4 limitAt(float seat, float row)
            {
                return tex2Dlod(_LimitTex, float4((seat + 0.5) / _LandGrid.z, row, 0, 0));
            }

            float4 frag(Varyings i) : SV_Target
            {
                float own = seatAt(i.uv);
                float order = tex2Dlod(_OrderTex, float4(i.uv, 0, 0)).r;
                if (own < 0.5 || order > 0.999)
                {
                    return 0;
                }

                float4 limits = 0;
                float ruin = 0;
                float total = 0;
                [unroll] for (int tap = 0; tap < 9; tap++)
                {
                    float2 shift = float2(tap % 3 - 1, tap / 3 - 1) * _LandGrid.w / _LandGrid.xy;
                    float seat = seatAt(i.uv + shift);
                    float weight = step(0.5, seat);
                    limits += limitAt(seat, 0.25) * weight;
                    ruin += limitAt(seat, 0.75).r * weight;
                    total += weight;
                }

                limits /= total;
                ruin /= total;
                float2 wp = (i.uv - 0.5) * float2(200.0, 100.0) + 100.0;
                float rough = noise(wp * _LandSoft.z * 2.0) - 0.5 + 0.5 * (noise(wp * _LandSoft.z * 5.0) - 0.5);
                float place = order + _LandSoft.y * rough * saturate(order * 40.0);
                float soft = _LandSoft.x;
                float edge = smoothstep(-soft * 0.5, soft * 0.5, limits.y - place);
                float inside = saturate((limits.y - place) / max(limits.y, 0.0001));
                float core = smoothstep(-soft, soft, limits.x - place) * step(0.0001, limits.x);
                float urban = edge * lerp(_LandLevels.x, _LandLevels.y, inside) + _LandLevels.z * core;
                float suburb = smoothstep(-soft, soft, limits.z - place);
                float clearing = smoothstep(-soft * 2.0, soft * 2.0, limits.w - place);
                return float4(saturate(urban) * (1.0 - _LandLevels.w * ruin), suburb, clearing, core);
            }
            ENDCG
        }
    }
}
