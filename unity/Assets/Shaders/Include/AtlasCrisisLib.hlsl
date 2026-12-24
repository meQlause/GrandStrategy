#ifndef ATLAS_CRISIS_LIB_INCLUDED
#define ATLAS_CRISIS_LIB_INCLUDED

float4 _CrisisZones[8];
float4 _CrisisTones[8];
float4 _CrisisLook;
float4 _CrisisView;

float CrisisHash(float2 cell)
{
    float3 mix3 = frac(float3(cell.xyx) * 0.1031);
    mix3 += dot(mix3, mix3.yzx + 33.33);
    return frac((mix3.x + mix3.y) * mix3.z);
}

float CrisisNoise(float2 spot)
{
    float2 cell = floor(spot);
    float2 part = frac(spot);
    part = part * part * (3.0 - 2.0 * part);
    float low = lerp(CrisisHash(cell), CrisisHash(cell + float2(1.0, 0.0)), part.x);
    float high = lerp(CrisisHash(cell + float2(0.0, 1.0)), CrisisHash(cell + float2(1.0, 1.0)), part.x);
    return lerp(low, high, part.y);
}

float CrisisLuma(float3 col)
{
    return dot(col, float3(0.299, 0.587, 0.114));
}

float CrisisWet(float4 zone, float power, float2 wp, float gap, float3 site)
{
    float swell = (CrisisNoise(wp * 13.0) - 0.5) * 0.09 + (CrisisNoise(wp * 41.0) - 0.5) * 0.03;
    swell += sin(_CrisisView.w * 0.9 + wp.x * 9.0 + wp.y * 5.0) * 0.006;
    float inland = site.x + site.y * 5.0 + swell;
    float tide = 1.0 - smoothstep(-0.025, 0.025, inland - power * 0.24);
    float pool = 1.0 - smoothstep(-0.05, 0.05, gap + swell * 2.6 + site.y * 6.0 - power * 0.82);
    return zone.w < -2.5 ? tide * (1.0 - smoothstep(0.75, 1.0, gap)) : pool;
}

float4 CrisisTone(float2 wp, float index, float3 site, out float2 bare, out float wet)
{
    float4 tone = float4(0.0, 0.0, 0.0, 0.0);
    bare = float2(0.0, 0.0);
    wet = 0.0;
    if (_CrisisView.x < 0.5)
    {
        return tone;
    }

    [loop] for (int slot = 0; slot < 8; slot++)
    {
        if (slot >= (int)_CrisisView.x)
        {
            break;
        }

        float4 zone = _CrisisZones[slot];
        float gap = distance(wp, zone.xy) / max(zone.z, 0.001);
        if (gap > 1.3)
        {
            continue;
        }

        if (zone.w < -1.5)
        {
            wet = max(wet, CrisisWet(zone, _CrisisTones[slot].x, wp, gap, site));
            continue;
        }

        if (zone.w < 0.0)
        {
            float trodden = (CrisisNoise(wp * 2.6 / zone.z) - 0.5) * 0.34 + (CrisisNoise(wp * 9.0 / zone.z) - 0.5) * 0.14;
            bare = max(bare, _CrisisTones[slot].xy * (1.0 - smoothstep(0.9, 1.0, gap + trodden)));
            continue;
        }

        float ragged = (CrisisNoise(wp * 5.0) * 0.65 + CrisisNoise(wp * 17.0) * 0.35 - 0.5) * _CrisisLook.w;
        float inside = (1.0 - smoothstep(1.0 - _CrisisLook.w, 1.0, gap + ragged)) * step(abs(index - zone.w), 0.5);
        tone = max(tone, _CrisisTones[slot] * inside);
    }

    return tone;
}

float CrisisCracks(float2 wp)
{
    float2 grid = wp / max(_CrisisView.y, 0.0001);
    float2 cell = floor(grid);
    float2 part = frac(grid);
    float nearest = 8.0;
    float second = 8.0;
    [unroll] for (int row = -1; row <= 1; row++)
    {
        [unroll] for (int col = -1; col <= 1; col++)
        {
            float2 step2 = float2(col, row);
            float2 seed = float2(CrisisHash(cell + step2), CrisisHash(cell + step2 + 57.0));
            float gap = distance(part, step2 + seed);
            second = gap < nearest ? nearest : min(second, gap);
            nearest = min(nearest, gap);
        }
    }

    return 1.0 - smoothstep(0.02, 0.14, second - nearest);
}

float3 CrisisNight(float3 col, float night)
{
    float3 dusk = col * float3(0.2, 0.27, 0.46) + float3(0.004, 0.007, 0.016);
    return lerp(col, dusk, night * _CrisisLook.x);
}

float CrisisPower(float2 wp)
{
    float2 turned = float2(wp.x * 0.83 - wp.y * 0.56, wp.x * 0.56 + wp.y * 0.83);
    float2 block = floor(turned / _CrisisLook.y);
    float phase = CrisisHash(block);
    float beat = frac(_CrisisLook.z + phase);
    return smoothstep(0.0, 0.02, beat) * (1.0 - smoothstep(0.60, 0.62, beat));
}

float3 CrisisFlood(float3 col, float2 wp, float wet)
{
    float2 drift = _CrisisView.w * float2(0.021, 0.009);
    float2 along = float2(wp.x * 0.94 + wp.y * 0.34, wp.y * 0.94 - wp.x * 0.34);
    float first = CrisisNoise(along * float2(38.0, 120.0) + drift * 60.0);
    float second = CrisisNoise(along * float2(17.0, 52.0) - drift * 35.0);
    float ripple = smoothstep(0.72, 0.95, first * 0.55 + second * 0.6);
    float3 water = lerp(float3(0.17, 0.19, 0.12), float3(0.075, 0.21, 0.25), smoothstep(0.4, 1.0, wet));
    water = lerp(water, col, 0.1) * (0.9 + 0.2 * second) + ripple * float3(0.13, 0.18, 0.18);
    float rim = smoothstep(0.08, 0.4, wet) * (1.0 - smoothstep(0.45, 0.85, wet));
    return lerp(col, water, smoothstep(0.1, 0.5, wet)) + rim * float3(0.34, 0.36, 0.33);
}

float3 CrisisGround(float3 col, float3 positionWS, float coast, float index)
{
    float2 wp = positionWS.xz;
    float2 bare;
    float wet;
    float4 tone = CrisisTone(wp, index, float3(coast, max(positionWS.y, 0.0), 0.0), bare, wet);
    if (dot(tone, tone) + bare.x + wet <= 0.0)
    {
        return col;
    }

    float grit = CrisisNoise(wp * 60.0) * 0.5 + CrisisNoise(wp * 170.0) * 0.5;
    col = lerp(col, lerp(float3(0.42, 0.35, 0.26), float3(0.2, 0.105, 0.05), bare.y) * (0.75 + 0.5 * grit), bare.x);
    float luma = CrisisLuma(col);
    float2 turned = float2(wp.x * 0.8 - wp.y * 0.6, wp.x * 0.6 + wp.y * 0.8);
    float patchy = CrisisNoise(wp * 7.0) * 0.45 + CrisisNoise(turned * 19.0) * 0.33 + CrisisNoise(wp * 53.0) * 0.22;
    float3 straw = lerp(float3(0.62, 0.42, 0.17), float3(0.40, 0.23, 0.10), smoothstep(0.45, 0.8, patchy));
    float dry = tone.x * (0.62 + 0.38 * patchy);
    col = lerp(col, straw * clamp(luma / 0.3, 0.6, 1.5), dry);
    if (tone.x > 0.02)
    {
        float close = 1.0 - smoothstep(4.0, 9.0, _CrisisView.z);
        col *= 1.0 - CrisisCracks(wp) * 0.5 * tone.x * close * smoothstep(0.3, 0.6, patchy);
    }

    col = lerp(col, lerp(luma.xxx, float3(0.55, 0.57, 0.52), 0.35), tone.z * 0.7);
    float burnt = tone.w * smoothstep(0.38, 0.62, patchy);
    float ember = pow(saturate(CrisisNoise(wp * 150.0 + _CrisisView.w * 0.4)), 14.0) * smoothstep(0.45, 0.6, patchy);
    col = lerp(col, float3(0.035, 0.026, 0.02), burnt * 0.86) + float3(2.4, 0.6, 0.08) * ember * tone.w * 0.22;
    return CrisisNight(CrisisFlood(col, wp, wet), tone.y);
}

float3 CrisisTown(float3 col, float pane, float3 positionWS, float3 site, float index)
{
    float2 wp = positionWS.xz;
    float2 bare;
    float wet;
    float4 tone = CrisisTone(wp, index, site, bare, wet);
    if (dot(tone, tone) + wet <= 0.0)
    {
        return col;
    }

    float luma = CrisisLuma(col);
    col = lerp(col, luma * float3(1.12, 0.96, 0.72), tone.x * 0.35);
    col = lerp(col, luma * float3(0.97, 1.0, 0.98), tone.z * 0.5);
    col = lerp(col, col * 0.3, tone.w * smoothstep(0.4, 0.65, CrisisNoise(wp * 40.0)));
    col = lerp(col, CrisisFlood(col, wp, wet), step(site.z, 0.0052));
    float lamp = tone.y * _CrisisLook.x * CrisisPower(wp);
    float3 warm = float3(1.0, 0.62, 0.22) * (pane * 1.9 + (col * 1.5 + 0.05) * step(col.g, col.r * 1.12));
    return CrisisNight(col, tone.y) + warm * lamp;
}

#endif
