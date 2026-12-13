#ifndef ATLAS_POLITICAL_LIB_INCLUDED
#define ATLAS_POLITICAL_LIB_INCLUDED

float _PolMode;
float4 _PolFill;
float4 _PolShade;
float4 _PolLineColor;
float4 _PolSoften;
float4 _PolSelected;
float4 _PolBorder;

float sampleId(float2 uv)
{
    return AtlasDecodeId(SAMPLE_TEXTURE2D_LOD(_IdTex, sampler_IdTex, uv, 0).rg);
}

float TexelBorder(float2 tileUv)
{
    return (SAMPLE_TEXTURE2D_LOD(_TileInk, sampler_TileInk, tileUv, 0).r * 2.0 - 1.0) * _TerrMix.z;
}

float2 InkTexel()
{
    uint width;
    uint height;
    _TileInk.GetDimensions(width, height);
    return 1.0 / float2(width, height);
}

float FixedBilinear(float2 tileUv, float2 texel)
{
    float2 p = tileUv / texel - 0.5;
    float2 baseCell = floor(p);
    float2 f = p - baseCell;
    float2 origin = (baseCell + 0.5) * texel;
    float4 v = float4(
        TexelBorder(origin),
        TexelBorder(origin + float2(texel.x, 0)),
        TexelBorder(origin + float2(0, texel.y)),
        TexelBorder(origin + texel));
    float nearest = v.x;
    nearest = abs(v.y) < abs(nearest) ? v.y : nearest;
    nearest = abs(v.z) < abs(nearest) ? v.z : nearest;
    nearest = abs(v.w) < abs(nearest) ? v.w : nearest;
    float side = nearest >= 0.0 ? 1.0 : -1.0;
    v = lerp(v, side * abs(v), step(_TerrMix.z - 1.0, abs(v)));
    return lerp(lerp(v.x, v.y, f.x), lerp(v.z, v.w, f.x), f.y);
}

float3 BorderField(float2 tileUv)
{
    float2 texel = InkTexel();
    float2 o = texel * _PolSoften.x;
    float a = FixedBilinear(tileUv + o, texel);
    float b = FixedBilinear(tileUv + float2(o.x, -o.y), texel);
    float c = FixedBilinear(tileUv + float2(-o.x, o.y), texel);
    float d = FixedBilinear(tileUv - o, texel);
    return float3((a + b + c + d) * 0.25, a + b - c - d, a + c - b - d);
}

void SampleLandCover(float2 tileUv, float2 worldPos, out float4 lc0, out float4 lc1)
{
    float2 texel = InkTexel();
    float2 warp = (float2(ValueNoise(worldPos * _TerrExtra.x), ValueNoise(worldPos * _TerrExtra.x + 31.7)) - 0.5);
    float2 centre = tileUv + warp * texel * _PolSoften.z;
    float2 o = texel * _PolSoften.y;
    lc0 = 0;
    lc1 = 0;
    [unroll] for (int i = 0; i < 4; i++)
    {
        float2 dir = float2((i & 1) * 2 - 1, (i >> 1) * 2 - 1);
        lc0 += SAMPLE_TEXTURE2D(_TileLc0, sampler_TileLc0, centre + dir * o) * 0.25;
        lc1 += SAMPLE_TEXTURE2D(_TileLc1, sampler_TileLc1, centre + dir * o) * 0.25;
    }
}

float3 CountryFill(float3 col, float3 pal, float camDist, float coverage)
{
    float fade = smoothstep(_PolFill.z, _PolFill.w, camDist);
    float strength = lerp(_PolFill.y, _PolFill.x, fade) * coverage;
    float ratio = clamp(dot(col, LumaWeights) / max(dot(pal, LumaWeights), 0.02), _PolShade.x, _PolShade.y);
    return lerp(col, pal * ratio, strength);
}

float TexelsPerPixel(float2 tileUv)
{
    float2 rate = fwidth(tileUv) / InkTexel();
    return max((rate.x + rate.y) * 0.5, 0.00001);
}

float3 CountryBorder(float3 col, float3 pal, float2 signedAndRate, float selected)
{
    float fw = signedAndRate.y;
    float distPx = abs(signedAndRate.x) / fw;
    float rangePx = _TerrMix.z / fw;
    float bandWidth = min(_PolShade.z, rangePx * 0.9);
    float band = saturate(1.0 - distPx / max(bandWidth, 0.001));
    col = lerp(col, pal, band * band * _PolShade.w * _PolMode);
    float halfWidth = lerp(_TerrLines.x, _TerrLines.y, selected) * 0.5;
    float coverage = 1.0 - smoothstep(halfWidth - 0.5, halfWidth + 0.5, distPx);
    float3 baseLine = lerp(_PolLineColor.rgb, pal * _PolBorder.x, _PolMode);
    float3 lineColor = lerp(baseLine, _PolSelected.rgb, selected);
    return lerp(col, lineColor, coverage * lerp(_PolLineColor.a, _PolSelected.a, selected));
}

float2 SideIds(float2 uv, float3 field)
{
    float2 step = normalize(field.yz + 0.00001) * _IdTexelSize.xy * _PolSoften.w;
    return float2(sampleId(uv + step), sampleId(uv - step));
}

#endif
