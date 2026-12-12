#ifndef ATLAS_PROP_HEIGHT_INCLUDED
#define ATLAS_PROP_HEIGHT_INCLUDED

TEXTURE2D(_PropHeightTex); SAMPLER(sampler_PropHeightTex);
float4 _PropHeightMap;

float PropGroundHeight(float2 xz)
{
    float2 uv = xz * _PropHeightMap.xy + 0.5;
    uv = (uv * _PropHeightMap.zw + 0.5) / (_PropHeightMap.zw + 1.0);
    return SAMPLE_TEXTURE2D_LOD(_PropHeightTex, sampler_PropHeightTex, uv, 0).r;
}

float3 SnapToGround(float3 positionWS)
{
    float4x4 model = GetObjectToWorldMatrix();
    float3 origin = float3(model._m03, model._m13, model._m23);
    positionWS.y = PropGroundHeight(origin.xz) + positionWS.y - origin.y;
    return positionWS;
}

#endif
