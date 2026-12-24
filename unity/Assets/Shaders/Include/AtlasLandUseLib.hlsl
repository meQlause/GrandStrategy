#ifndef ATLAS_LAND_USE_LIB_INCLUDED
#define ATLAS_LAND_USE_LIB_INCLUDED

TEXTURE2D(_LandUseTex); SAMPLER(sampler_LandUseTex);
float _LandUseOn;
float4 _LandLook;

float LandHash(float2 cell)
{
    float2 p = frac(fmod(cell, 211.0) * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float LandNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float low = lerp(LandHash(cell), LandHash(cell + float2(1, 0)), f.x);
    float high = lerp(LandHash(cell + float2(0, 1)), LandHash(cell + float2(1, 1)), f.x);
    return lerp(low, high, f.y);
}

float4 LandUseAt(float2 mapUv)
{
    return SAMPLE_TEXTURE2D_LOD(_LandUseTex, sampler_LandUseTex, mapUv, 0) * _LandUseOn;
}

float ForestLeft(float4 land, float2 wp)
{
    float park = smoothstep(0.5, 0.9, LandNoise(wp * _LandLook.y)) * _LandLook.x * (1.0 - land.a);
    return 1.0 - land.b * (1.0 - park);
}

#endif
