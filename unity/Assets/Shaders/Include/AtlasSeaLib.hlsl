#ifndef ATLAS_SEA_LIB_INCLUDED
#define ATLAS_SEA_LIB_INCLUDED

TEXTURE2D(_SeaDepthTex); SAMPLER(sampler_SeaDepthTex);
TEXTURE2D(_CoastSdfTex); SAMPLER(sampler_CoastSdfTex);
TEXTURE2D(_WaterNormalTex); SAMPLER(sampler_WaterNormalTex);
TEXTURE2D(_FoamNoiseTex); SAMPLER(sampler_FoamNoiseTex);

float4 _SeaShallow;
float4 _SeaMid;
float4 _SeaDeep;
float4 _SeaRamp;
float4 _SeaCoast;
float4 _SeaShelf;
float4 _SeaSand;
float4 _SeaWave;
float4 _SeaSwell;
float4 _SeaSky;
float4 _SeaFoam;
float4 _SeaFoamColor;

float SeaDepth(float2 uv)
{
    return SAMPLE_TEXTURE2D(_SeaDepthTex, sampler_SeaDepthTex, uv).r;
}

float3 SeaDepthColor(float depth)
{
    float3 near = lerp(_SeaShallow.rgb, _SeaMid.rgb, smoothstep(0.0, _SeaRamp.x, depth));
    return lerp(near, _SeaDeep.rgb, smoothstep(_SeaRamp.x, _SeaRamp.y, depth));
}

float LandCoverage(float coastPx)
{
    return saturate(coastPx / max(fwidth(coastPx), 0.00001) + 0.5);
}

float CoastUnits(float coastPx, float rangePx, float unitsPerPx, float2 uv)
{
    float tile = coastPx * unitsPerPx;
    float world = (SAMPLE_TEXTURE2D_LOD(_CoastSdfTex, sampler_CoastSdfTex, uv, 0).r * 2.0 - 1.0) * _SeaCoast.x;
    float saturated = smoothstep(0.55, 0.92, abs(coastPx) / rangePx);
    return lerp(tile, world, saturated);
}

float3 SeaNormal(float2 xz, float t)
{
    float2 wp = xz * _SeaWave.x;
    float3 n1 = AtlasUnpackSimpleNormal(SAMPLE_TEXTURE2D(_WaterNormalTex, sampler_WaterNormalTex, wp + float2(t * 0.018, t * 0.011)).rgb);
    float2 tilt = n1.xz;
#if !defined(_SEA_LOW)
    float3 n2 = AtlasUnpackSimpleNormal(SAMPLE_TEXTURE2D(_WaterNormalTex, sampler_WaterNormalTex, wp * 1.55 + float2(-t * 0.013, t * 0.016)).rgb);
    float3 n3 = AtlasUnpackSimpleNormal(SAMPLE_TEXTURE2D(_WaterNormalTex, sampler_WaterNormalTex, xz * _SeaWave.w + float2(t * 0.004, -t * 0.003)).rgb);
    tilt = (n1.xz + n2.xz) * 0.5 + n3.xz * _SeaSwell.x;
#endif
    return normalize(float3(tilt.x * _SeaWave.z, 1.0, tilt.y * _SeaWave.z));
}

float SeaFoamMask(float shoreUnits, float2 xz, float t)
{
    float width = _SeaFoam.x;
    float noise = 0.5;
#if !defined(_SEA_LOW)
    noise = SAMPLE_TEXTURE2D(_FoamNoiseTex, sampler_FoamNoiseTex, xz * _SeaFoam.w + float2(t * 0.012, -t * 0.009)).r;
#endif
    float swash = 0.5 + 0.5 * sin(t * _SeaFoam.z + noise * 6.2831);
    float edge = shoreUnits + (noise - 0.5) * _SeaFoam.y + (swash - 0.5) * width * 0.6;
    float band = 1.0 - smoothstep(width * 0.15, width, edge);
    return band * (0.65 + 0.35 * noise) * _SeaFoamColor.a;
}

float3 ShadeSea(float3 positionWS, float3 lightDir, float2 shoreDepth)
{
    float t = _Time.y * _SeaWave.y;
    float3 wn = SeaNormal(positionWS.xz, t);
    float3 sun = normalize(lightDir);
    float3 viewDir = normalize(_WorldSpaceCameraPos - positionWS);
    float3 halfVec = normalize(sun + viewDir);
    float3 water = SeaDepthColor(shoreDepth.y) * (0.88 + 0.2 * saturate(dot(wn, sun)));
    float shelf = 1.0 - smoothstep(0.0, _SeaShelf.x, shoreDepth.x);
    float3 sand = _SeaSand.rgb;
#if !defined(_SEA_LOW)
    float sandNoise = SAMPLE_TEXTURE2D(_FoamNoiseTex, sampler_FoamNoiseTex, positionWS.xz * _SeaShelf.z).r;
    sand *= 1.0 + (sandNoise - 0.5) * _SeaSand.a;
#endif
    float3 col = lerp(water, lerp(sand * 0.9 + water * 0.1, water, _SeaShelf.y), shelf);
    float fresnel = pow(1.0 - saturate(dot(wn, viewDir)), 3.0);
    col += _SeaSky.rgb * fresnel * _SeaSwell.w;
    col += float3(1.0, 0.98, 0.92) * pow(saturate(dot(wn, halfVec)), _SeaSwell.y) * _SeaSwell.z;
    return lerp(col, _SeaFoamColor.rgb, SeaFoamMask(shoreDepth.x, positionWS.xz, t));
}

float3 SeaShoreColor(float depth)
{
    float3 water = SeaDepthColor(depth);
    float3 col = lerp(_SeaSand.rgb * 0.9 + water * 0.1, water, _SeaShelf.y);
    return lerp(col, _SeaFoamColor.rgb, 0.8 * _SeaFoamColor.a);
}

#endif
