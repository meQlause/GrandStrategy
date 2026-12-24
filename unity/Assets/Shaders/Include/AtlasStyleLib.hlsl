#ifndef ATLAS_STYLE_LIB_INCLUDED
#define ATLAS_STYLE_LIB_INCLUDED

float4 _StyleBiome[8];
float4 _StyleFieldColor[6];
float4 _StyleRoof[4];
float4 _StyleLandA;
float4 _StyleRock;
float4 _StyleFieldA;
float4 _StyleFieldB;
float4 _StyleFieldC;
float4 _StyleFieldMean;
float4 _StyleForestA;
float4 _StyleForestB;
float _StyleForestCell;
float4 _StyleFloor;
float4 _StyleDot;
float4 _StyleCanopyShadow;
float4 _StyleShadeA;
float4 _StyleLight;
float4 _StyleDark;
float4 _StyleUrbanA;
float4 _StyleUrbanB;
float _CityNear;
float4 _StyleStreet;
float4 _StyleFade;
float4 _StyleWater;

float PixelSize(float2 wp)
{
    return max(fwidth(wp.x) + fwidth(wp.y), 0.00001) * 0.5;
}

float SampleBuiltBlur(float2 tileUv)
{
    return SAMPLE_TEXTURE2D_LOD(_TileInk, sampler_TileInk, tileUv, _StyleWater.w).a;
}

float WrapHash(float2 cell, float seed)
{
    return Hash21(fmod(cell, 211.0) + seed);
}

float3 BiomeColor(float4 lc0, float4 lc1)
{
    float weights[8] = { lc0.x, lc0.y, lc0.z, lc0.w, lc1.x, lc1.y, lc1.z, lc1.w };
    float3 sum = 0;
    float total = 0.001;
    [unroll] for (int i = 0; i < 8; i++)
    {
        sum += weights[i] * _StyleBiome[i].rgb;
        total += weights[i];
    }

    return lerp(sum / total, _StyleBiome[3].rgb, 1.0 - saturate(total * 2.0));
}

float3 LandBase(float3 biome, float3 tint, float slope, float2 wp)
{
    float3 tintNorm = tint * (dot(biome, 0.3333) / (dot(tint, 0.3333) + 0.02));
    float3 col = lerp(biome, saturate(tintNorm), _StyleLandA.x);
    col = lerp(col, _StyleRock.rgb, smoothstep(_StyleLandA.z, _StyleLandA.w, slope) * _StyleRock.a);
    return col * (1.0 + _StyleLandA.y * (ValueNoise(wp * _StyleFade.z) - 0.5));
}

float FadeFor(float cellWorld, float pixel)
{
    return smoothstep(_StyleFade.x, _StyleFade.y, cellWorld / pixel);
}

float3 StyleFields(float3 col, float2 wp, float strength, float pixel)
{
    float2 noise = float2(ValueNoise(wp * _StyleFieldC.w), ValueNoise(wp * _StyleFieldC.w + 17.3));
    float2 warped = wp + (noise - 0.5) * _StyleFieldB.w;
    float2 block = floor(warped / _StyleFieldB.z);
    float2 local = Rotate2(warped - block * _StyleFieldB.z, WrapHash(block, 7.0) * 3.14159);
    float row = floor(local.y / _StyleFieldB.y);
    float2 cellUv = float2(local.x / _StyleFieldB.x + 0.5 * fmod(abs(row), 2.0), local.y / _StyleFieldB.y);
    float2 cell = floor(cellUv) + block * float2(131.0, 977.0);
    float2 edge = abs(frac(cellUv) - 0.5) * _StyleFieldB.xy;
    float2 halfSize = _StyleFieldB.xy * 0.5;
    float2 hedge = smoothstep(halfSize - pixel * 1.4, halfSize - pixel * 0.3, edge);
    float fade = FadeFor(_StyleFieldB.y, pixel);
    float pick = WrapHash(cell, 11.0);
    float3 patch = lerp(_StyleFieldMean.rgb, _StyleFieldColor[min((int)(pick * 6.0), 5)].rgb, fade);
    patch = lerp(patch, col, lerp(_StyleFade.w, _StyleFieldA.w, fade));
    float detailed = step(WrapHash(cell, 12.0), strength) * smoothstep(0.05, 0.25, strength);
    float covered = lerp(strength, detailed, fade);
    col = lerp(col, patch, covered * _StyleFieldA.z);
    return lerp(col, _StyleFieldC.rgb, max(hedge.x, hedge.y) * covered * fade * _StyleFieldA.x);
}

float ForestCover(float forest, float2 wp)
{
    float noise = ValueNoise(wp * _StyleForestB.w) - 0.5;
    return smoothstep(_StyleForestB.x, _StyleForestB.y, forest + noise * _StyleForestB.z);
}

float3 StyleForest(float3 col, float2 wp, float forest, float pixel)
{
    float cell = _StyleForestCell;
    float2 grid = wp / cell;
    float2 id = floor(grid);
    float2 jitter = 0.3 + 0.4 * float2(WrapHash(id, 3.0), WrapHash(id, 5.0));
    float2 local = frac(grid) - jitter;
    float radius = 0.36 + 0.1 * WrapHash(id, 9.0);
    float soft = pixel / cell;
    float present = step(WrapHash(id, 13.0), forest * 1.15);
    float dotMask = (1.0 - smoothstep(radius - soft, radius + soft * 0.4, length(local))) * present;
    float shade = (1.0 - smoothstep(radius - soft, radius + soft * 0.4, length(local - float2(-_StyleForestA.y, _StyleForestA.y)))) * present;
    float fade = FadeFor(cell, pixel);
    col = lerp(col, _StyleFloor.rgb, ForestCover(forest, wp) * _StyleForestA.w);
    float dotCover = lerp(forest * 0.5, dotMask, fade);
    col = lerp(col, _StyleCanopyShadow.rgb, saturate(shade - dotMask) * 0.8 * fade);
    return lerp(col, _StyleDot.rgb, dotCover * _StyleForestA.z);
}

float3 StyleForestFlat(float3 col, float forest)
{
    col = lerp(col, _StyleFloor.rgb, smoothstep(_StyleForestB.x, _StyleForestB.y, forest) * _StyleForestA.w);
    return lerp(col, _StyleDot.rgb, forest * 0.5 * _StyleForestA.z);
}

float3 StyleUrban(float3 col, float2 wp, float built, float pixel)
{
    float town = smoothstep(_StyleUrbanA.w, _StyleUrbanB.x, built);
    float core = smoothstep(_StyleUrbanB.x, _StyleUrbanB.y, built);
    float cell = _StyleUrbanA.y;
    float2 grid = wp / cell;
    float2 id = floor(grid);
    float2 gap = abs(frac(grid) - 0.5);
    float street = smoothstep(0.28, 0.42, max(gap.x, gap.y));
    float fade = FadeFor(cell, pixel);
    float3 roof = _StyleRoof[min((int)(WrapHash(id, 21.0) * 4.0), 3)].rgb;
    roof = lerp(roof, _StyleStreet.rgb, street);
    float chance = step(WrapHash(id, 22.0), 0.35 + 0.65 * core);
    float cover = lerp(town * _StyleUrbanA.z, town * chance, fade) * (1.0 - _CityNear);
    col = lerp(col, _StyleStreet.rgb, town * _StyleUrbanA.x);
    return lerp(col, lerp(_StyleRoof[0].rgb, roof, fade), cover);
}

float3 StyleRelief(float3 col, float3 normal, float ao)
{
    float3 sun = normalize(_LightDir.xyz);
    float shade = (dot(normal, sun) - sun.y) * _StyleShadeA.x;
    col = lerp(col, _StyleLight.rgb, saturate(shade) * _StyleShadeA.z);
    col = lerp(col, col * _StyleDark.rgb * 1.3, saturate(-shade) * _StyleShadeA.w);
    return col * (_StyleShadeA.y + (1.0 - _StyleShadeA.y) * ao);
}

#endif
