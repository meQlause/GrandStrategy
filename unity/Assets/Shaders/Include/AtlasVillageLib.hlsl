#ifndef ATLAS_VILLAGE_LIB_INCLUDED
#define ATLAS_VILLAGE_LIB_INCLUDED

float4 _StyleVillageA;
float4 _StyleVillageB;
float4 _StyleVillageC;
float _StyleClumpChance;

float3 StyleVillage(float3 col, float2 wp, float settle, float pixel)
{
    float cell = _StyleVillageA.x;
    float2 grid = wp / cell;
    float2 id = floor(grid);
    float2 centre = 0.25 + 0.5 * float2(WrapHash(id, 31.0), WrapHash(id, 33.0));
    float radius = cell * _StyleVillageA.z * (0.6 + 0.4 * WrapHash(id, 35.0));
    float present = step(WrapHash(id, 37.0), settle * _StyleVillageA.y);
    float reach = length((frac(grid) - centre) * cell);
    float inside = (1.0 - smoothstep(radius * 0.6, radius, reach)) * present;
    float houseCell = _StyleVillageB.x;
    float2 houseGrid = wp / houseCell;
    float2 houseId = floor(houseGrid);
    float2 gap = abs(frac(houseGrid) - 0.5);
    float house = (1.0 - smoothstep(0.3, 0.42, max(gap.x, gap.y))) * step(WrapHash(houseId, 41.0), _StyleVillageB.y);
    float3 roof = _StyleRoof[min((int)(WrapHash(houseId, 43.0) * 4.0), 3)].rgb;
    float fade = FadeFor(houseCell, pixel);
    col = lerp(col, _StyleVillageC.rgb, inside * _StyleVillageC.w);
    float3 tone = lerp(_StyleVillageC.rgb * 0.9, roof, fade);
    return lerp(col, tone, inside * lerp(_StyleVillageB.z, house, fade));
}

float3 StyleClumps(float3 col, float2 wp, float settle, float pixel)
{
    float cell = _StyleVillageA.w;
    float2 grid = wp / cell;
    float2 id = floor(grid);
    float2 jitter = 0.25 + 0.5 * float2(WrapHash(id, 51.0), WrapHash(id, 53.0));
    float2 local = frac(grid) - jitter;
    float radius = _StyleVillageB.w * (0.7 + 0.5 * WrapHash(id, 55.0));
    float soft = pixel / cell;
    float present = step(WrapHash(id, 57.0), settle * _StyleClumpChance);
    float fade = FadeFor(cell, pixel);
    float2 sun = float2(-_StyleForestA.y, _StyleForestA.y);
    float shade = (1.0 - smoothstep(radius - soft, radius + soft, length(local - sun))) * present;
    float crown = (1.0 - smoothstep(radius - soft, radius + soft, length(local))) * present;
    col = lerp(col, _StyleCanopyShadow.rgb, saturate(shade - crown) * 0.8 * fade);
    return lerp(col, _StyleDot.rgb, crown * fade * _StyleForestA.z);
}

#endif
