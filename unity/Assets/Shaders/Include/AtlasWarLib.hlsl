#ifndef ATLAS_WAR_LIB_INCLUDED
#define ATLAS_WAR_LIB_INCLUDED

TEXTURE2D(_WarFieldTex); SAMPLER(sampler_WarFieldTex);
TEXTURE2D(_WarCodeTex); SAMPLER(sampler_WarCodeTex);

float4 _WarFronts[16];
float4 _WarWaves[4];
float4 _WarLook;
float4 _WarGlow;

float2 WarField(float2 uv)
{
    if (_WarGlow.w < 0.5)
    {
        return float2(0.0, 0.0);
    }

    float value = SAMPLE_TEXTURE2D_LOD(_WarFieldTex, sampler_WarFieldTex, uv, 0).r;
    return float2(value, max(fwidth(value), 0.00001));
}

float3 WarPalette(float index)
{
    return SAMPLE_TEXTURE2D_LOD(_PaletteTex, sampler_PaletteTex, float2((index + 0.5) / 256.0, 0.5), 0).rgb;
}

float3 WarTint(float3 col, float3 pal, float2 wp, float isSettled)
{
    float ratio = clamp(dot(col, LumaWeights) / max(dot(pal, LumaWeights), 0.02), 0.55, 1.5);
    float spacing = exp2(floor(log2(max(_WarLook.x, 0.0001))));
    float phase = (wp.x + wp.y) / spacing * 0.7071 + _WarLook.y;
    float soft = _WarGlow.z / spacing * 0.7;
    float stripe = smoothstep(0.27 - soft, 0.27 + soft, abs(frac(phase) - 0.5));
    float3 solid = lerp(col, pal * ratio * 1.12, isSettled > 0.5 ? _WarLook.w : _WarLook.z);
    float3 faint = lerp(col, solid, 0.22);
    return lerp(solid, lerp(faint, solid, isSettled), stripe);
}

float3 WarFront(float3 col, float distPx, float4 front, float2 wp)
{
    float reach = distPx * _WarGlow.z;
    float belt = exp(-reach * reach / 0.0121);
    float grain = ValueNoise(wp * 28.0) * 0.6 + ValueNoise(wp * 75.0) * 0.4;
    col = lerp(col, float3(0.045, 0.032, 0.024), front.z * belt * smoothstep(0.35, 0.72, grain) * front.w);
    float ember = pow(saturate(ValueNoise(wp * 40.0 + _WarGlow.y * 0.35)), 5.0) * ValueNoise(wp * 9.0 - _WarGlow.y * 0.5);
    col += float3(3.2, 0.9, 0.12) * ember * front.z * exp(-reach * reach / 0.0056) * front.y * 1.6 * _WarGlow.x;
    float halo = exp(-abs(reach) / (_WarGlow.z * 7.0 + 0.012));
    float flicker = 0.8 + 0.2 * sin(_WarGlow.y * 5.0 + wp.x * 3.0);
    return col + float3(1.0, 0.27, 0.05) * halo * front.z * (0.22 + 0.35 * front.y) * flicker * _WarGlow.x;
}

float3 WarWave(float3 col, float3 pal, float2 wp)
{
    [unroll] for (int index = 0; index < 4; index++)
    {
        float4 wave = _WarWaves[index];
        float gap = distance(wp, wave.xy) - wave.z;
        float width = max(wave.z * 0.06, _WarGlow.z * 10.0);
        float crest = exp(-gap * gap / (width * width));
        float trail = step(gap, 0.0) * smoothstep(-max(wave.z, 0.001), 0.0, gap);
        col += (float3(1.0, 0.75, 0.35) * crest * 1.1 + pal * trail * 0.5) * wave.w;
    }

    return col;
}

float3 WarGround(float3 col, float2 uv, float2 wp, float2 field, float index)
{
    if (_WarGlow.w < 0.5)
    {
        return col;
    }

    float4 code = floor(SAMPLE_TEXTURE2D_LOD(_WarCodeTex, sampler_WarCodeTex, uv, 0) * 255.0 + 0.5);
    if (code.a < 0.5 || abs(code.b - index) > 0.5)
    {
        return col;
    }

    float isFront = step(code.a, 200.0);
    float isQuiet = step(31.5, code.a) * isFront;
    float4 front = _WarFronts[(int)min(code.a - 32.0 * isQuiet, 15.0)] * isFront;
    front.z *= 1.0 - isQuiet;
    float isTaken = isFront > 0.5 ? step(field.x, front.x) : 1.0;
    float holder = isTaken > 0.5 ? code.r : code.g;
    float3 pal = WarPalette(holder);
    if (abs(holder - index) > 0.5)
    {
        col = WarTint(col, pal, wp, abs(code.a - 254.0) < 0.5 ? 1.0 : 0.0);
    }

    col = isFront > 0.5 ? WarFront(col, (field.x - front.x) / field.y, front, wp) : col;
    return isTaken > 0.5 ? WarWave(col, pal, wp) : col;
}

#endif
