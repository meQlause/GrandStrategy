#ifndef ATLAS_TERRAIN_LIB_INCLUDED
#define ATLAS_TERRAIN_LIB_INCLUDED

TEXTURE2D_ARRAY(_KitAlbedo); SAMPLER(sampler_KitAlbedo);
TEXTURE2D_ARRAY(_KitNormal); SAMPLER(sampler_KitNormal);

float4 _TerrFar;
float4 _TerrTint;
float4 _TerrLook;
float4 _TerrBlend;
float4 _TerrMix;
float4 _TerrLines;
float4 _TerrExtra;
float4 _MatA[16];
float4 _MatB[16];
float4 _MatC[16];
float4 _MatD[16];
float4 _MatE[16];
float4 _MatF[16];

static const float3 LumaWeights = float3(0.2126, 0.7152, 0.0722);

float Hash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float ValueNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = Hash21(cell);
    float b = Hash21(cell + float2(1, 0));
    float c = Hash21(cell + float2(0, 1));
    float d = Hash21(cell + float2(1, 1));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float2 Rotate2(float2 p, float angle)
{
    float s = sin(angle);
    float c = cos(angle);
    return float2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float Band(float x, float4 r)
{
    return smoothstep(r.x, r.y, x) * (1.0 - smoothstep(r.z, r.w, x));
}

float DriverValue(int driver, float4 lc0, float4 lc1, float2 slopeBuilt)
{
    if (driver < 4) return lc0[driver];
    if (driver < 8) return lc1[driver - 4];
    return driver == 8 ? slopeBuilt.x : slopeBuilt.y;
}

float MaterialWeight(int m, float4 lc0, float4 lc1, float2 slopeBuilt, float lat, float3 style, float2 wp)
{
    float4 a = _MatA[m];
    float4 d = _MatD[m];
    float4 e = _MatE[m];
    float v = DriverValue((int)a.x, lc0, lc1, slopeBuilt);
    v += (ValueNoise(wp * _TerrExtra.x + m * 5.7) - 0.5) * _TerrExtra.y;
    float w = smoothstep(a.y, a.z, v) * (1.0 - smoothstep(e.x, e.y, v)) * a.w;
    w *= Band(lat, _MatB[m]) * Band(slopeBuilt.x, _MatC[m]);
    w *= d.y >= 0.0 ? style[(int)d.y] : 1.0;
    return w * lerp(1.0, ValueNoise(wp * d.z + m * 17.3), d.w);
}

float3 VariantWeights(float2 wp)
{
    float s = _TerrMix.x;
    float3 n = float3(ValueNoise(wp * s), ValueNoise(wp * s + 17.1), ValueNoise(wp * s + 41.7));
    float3 w = pow(n + 0.05, _TerrBlend.w);
    return w / (w.x + w.y + w.z);
}

float2 VariantUv(float2 p, int t)
{
    return Rotate2(p, t * 0.9) * (1.0 + 0.17 * t) + t * 0.371;
}

float4 FetchKitAlbedo(int m, float2 p, float2 dx, float2 dy, float3 vw)
{
    float4 acc = 0;
    float total = 0;
    [unroll] for (int t = 0; t < 3; t++)
    {
        float w = t < _TerrBlend.z ? vw[t] : 0.0;
        if (w > 0.02)
        {
            float k = 1.0 + 0.17 * t;
            float2 gx = Rotate2(dx, t * 0.9) * k;
            float2 gy = Rotate2(dy, t * 0.9) * k;
            acc += w * SAMPLE_TEXTURE2D_ARRAY_GRAD(_KitAlbedo, sampler_KitAlbedo, VariantUv(p, t), m * 3 + t, gx, gy);
            total += w;
        }
    }
    return acc / max(total, 0.0001);
}

float3 FetchKitNormal(int m, float2 p, float2 dx, float2 dy, float3 vw)
{
    float3 acc = 0;
    float total = 0;
    [unroll] for (int t = 0; t < 3; t++)
    {
        float w = t < _TerrBlend.z ? vw[t] : 0.0;
        if (w > 0.02)
        {
            float k = 1.0 + 0.17 * t;
            float2 gx = Rotate2(dx, t * 0.9) * k;
            float2 gy = Rotate2(dy, t * 0.9) * k;
            float3 raw = SAMPLE_TEXTURE2D_ARRAY_GRAD(_KitNormal, sampler_KitNormal, VariantUv(p, t), m * 3 + t, gx, gy).rgb;
            float3 n = raw * 2.0 - 1.0;
            acc += w * float3(Rotate2(n.xy, -t * 0.9), n.z);
            total += w;
        }
    }
    return acc / max(total, 0.0001);
}

float3 ApplyRegionalTint(float3 col, float3 tintLinear)
{
    float lumTint = dot(tintLinear, LumaWeights);
    float3 chroma = clamp(tintLinear / max(lumTint, 0.003), _TerrTint.y, _TerrTint.z);
    float lumCol = dot(col, LumaWeights);
    float3 kitChroma = col / max(lumCol, 0.001);
    float3 mixed = lumCol * lerp(kitChroma, chroma, _TerrFar.z);
    float lumaRatio = clamp((lumTint + 0.03) / (_TerrTint.x + 0.03), 0.5, 1.8);
    return mixed * lerp(1.0, lumaRatio, _TerrFar.w);
}

float InkCoverage(float signedPx, float widthPx)
{
    float pixelDistance = abs(signedPx) / max(fwidth(signedPx), 0.00001);
    float halfW = widthPx * 0.5;
    return 1.0 - smoothstep(halfW - 0.5, halfW + 0.5, pixelDistance);
}

#endif
