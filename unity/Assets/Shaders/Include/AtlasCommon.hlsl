#ifndef ATLAS_COMMON_INCLUDED
#define ATLAS_COMMON_INCLUDED
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

float3 AtlasToDisplay(float3 linearColor)
{
#ifdef UNITY_COLORSPACE_GAMMA
    return linearColor;
#else
    return FastLinearToSRGB(linearColor);
#endif
}

float3 AtlasToWorking(float3 displayColor)
{
#ifdef UNITY_COLORSPACE_GAMMA
    return displayColor;
#else
    return FastSRGBToLinear(saturate(displayColor));
#endif
}

float3 AtlasSaturate(float3 color, float amount)
{
    float luma = dot(color, float3(0.299, 0.587, 0.114));
    return saturate(lerp(luma.xxx, color, amount));
}

float AtlasDecodeId(float2 encoded)
{
    return floor(encoded.r * 255.0 + 0.5) + floor(encoded.g * 255.0 + 0.5) * 256.0;
}

float3 AtlasUnpackSimpleNormal(float3 encoded)
{
    return normalize(float3(encoded.r * 2.0 - 1.0, encoded.b, encoded.g * 2.0 - 1.0));
}

#endif
