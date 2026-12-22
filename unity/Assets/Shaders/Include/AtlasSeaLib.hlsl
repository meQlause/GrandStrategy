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

float3 SeaNormal(float2 xz, float time, float2 current)
{
    float2 wind = float2(0.018, 0.011) * time;
    float2 swellUV = xz * _SeaWave.w + wind * float2(-0.31, 0.42);
    float2 swell = SAMPLE_TEXTURE2D(_WaterNormalTex, sampler_WaterNormalTex, swellUV).rg * 2.0 - 1.0;
    float2 rippleUV = xz * _SeaWave.x + wind + swell * 0.046 + current * 0.018;
    float2 ripple = SAMPLE_TEXTURE2D(_WaterNormalTex, sampler_WaterNormalTex, rippleUV).rg * 2.0 - 1.0;
    float2 tilt = ripple * 0.73 + swell * _SeaSwell.x + current;
    return normalize(float3(tilt.x * _SeaWave.z, 1.0, tilt.y * _SeaWave.z));
}

float2 SeaCurrent(float2 xz, float time)
{
    float2 phase = float2(dot(xz, float2(0.63, 1.0)), dot(xz, float2(-0.86, 0.37)));
    phase = phase * (_SeaWave.w * 64.0) + time * float2(0.27, -0.19);
    float2 wave = sin(phase + 0.55 * sin(phase.yx));
    return float2(0.63, 1.0) * wave.x * 0.024 + float2(-0.86, 0.37) * wave.y * 0.018;
}

float SeaFoamMask(float shore, float noise, float time)
{
    float width = max(_SeaFoam.x, 0.00001);
    float phase = time * _SeaFoam.z + noise * 5.0;
    float swash = 0.5 + 0.5 * sin(phase);
    float distanceToEdge = max(0.0, shore + (noise - 0.5) * _SeaFoam.y) / width;
    float front = 0.36 + 0.62 * swash;
    float wash = 1.0 - smoothstep(0.0, front, distanceToEdge);
    float breaker = 1.0 - smoothstep(0.02, 0.32, abs(distanceToEdge - front));
    float patches = smoothstep(0.22, 0.78, noise);
    float coverage = wash * (0.28 + 0.48 * patches) + breaker * patches * swash;
    return saturate(coverage * _SeaFoamColor.a);
}

float3 SeaSurface(float3 normalWS, float3 sun, float2 shoreDepth, float noise)
{
    float depth = shoreDepth.y;
    float shelf = 1.0 - smoothstep(0.0, _SeaShelf.x, shoreDepth.x);
    float sandbar = (noise - 0.5) * _SeaSand.a * shelf;
    float3 shallows = lerp(_SeaShallow.rgb, _SeaSand.rgb, saturate(1.0 - _SeaShelf.y + sandbar));
    float3 water = lerp(SeaDepthColor(depth), shallows, shelf);
    float3 light = _SeaSky.rgb * saturate(normalWS.z * 1.6 + normalWS.x * 0.55);
    float shoal = 1.0 - smoothstep(0.0, _SeaRamp.x, depth);
    float caustics = smoothstep(0.35, 0.78, noise) * shoal * (1.0 - shelf);
    float diffuse = 0.84 + 0.2 * saturate(dot(normalWS, sun)) + 0.065 * caustics;
    return water * diffuse + light * _SeaSwell.w * 0.42;
}

float3 ShadeSea(float3 positionWS, float3 lightDir, float2 shoreDepth)
{
    float time = _Time.y * _SeaWave.y;
    float2 current = SeaCurrent(positionWS.xz, time);
    float3 normalWS = SeaNormal(positionWS.xz, time, current);
    float2 foamUV = positionWS.xz * _SeaFoam.w + time * float2(0.012, -0.009) + current;
    float noise = SAMPLE_TEXTURE2D(_FoamNoiseTex, sampler_FoamNoiseTex, foamUV).r;
    float3 sun = normalize(lightDir);
    float3 viewDir = normalize(_WorldSpaceCameraPos - positionWS);
    float3 water = SeaSurface(normalWS, sun, shoreDepth, noise);
    float facing = 1.0 - saturate(dot(normalWS, viewDir));
    water += _SeaSky.rgb * facing * facing * facing * _SeaSwell.w;
    float alignment = saturate(dot(normalWS, normalize(sun + viewDir)));
    float highlight = pow(alignment, _SeaSwell.y);
    float halo = pow(alignment, _SeaSwell.y * 0.14);
    float offshore = smoothstep(0.0, _SeaShelf.x, shoreDepth.x);
    water += float3(1.0, 0.98, 0.92) * (highlight + 0.18 * halo) * _SeaSwell.z * offshore;
    return lerp(water, _SeaFoamColor.rgb, SeaFoamMask(shoreDepth.x, noise, time));
}

float3 SeaShoreColor(float depth)
{
    float3 shallows = lerp(_SeaSand.rgb, SeaDepthColor(depth), _SeaShelf.y);
    return lerp(shallows, _SeaFoamColor.rgb, 0.45 * _SeaFoamColor.a);
}

#endif
