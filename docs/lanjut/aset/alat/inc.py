import re,os
s=open('/home/user/grandstrategy/unity/Assets/Resources/Map/AtlasForgeLit.shader').read()
h=s[s.index('HLSLPROGRAM')+11:s.index('ENDHLSL')]
R='/home/user/grandstrategy/unity/Assets/Shaders/Include/'
stub='''#define CBUFFER_START(n) cbuffer n {
#define CBUFFER_END };
#define TEXTURE2D(n) Texture2D n
#define SAMPLER(n) SamplerState n
#define SAMPLE_TEXTURE2D(t,s,u) t.Sample(s,u)
#define SAMPLE_TEXTURE2D_LOD(t,s,u,l) t.SampleLevel(s,u,l)
#define UNITY_VERTEX_INPUT_INSTANCE_ID uint instanceID : SV_InstanceID;
#define UNITY_SETUP_INSTANCE_ID(i)
#define half4 min16float4
float4x4 M; float4x4 VP; float3 _WorldSpaceCameraPos;
float4x4 GetObjectToWorldMatrix(){return M;}
float3 TransformObjectToWorld(float3 p){return mul(M,float4(p,1)).xyz;}
float3 TransformObjectToWorldNormal(float3 p){return normalize(mul((float3x3)M,p));}
float4 TransformWorldToHClip(float3 p){return mul(VP,float4(p,1));}
float3 FastLinearToSRGB(float3 c){return c;} float3 FastSRGBToLinear(float3 c){return c;}
'''
h=re.sub(r'#include "Packages[^\n]*','',h)
for n in ('AtlasCommon.hlsl','AtlasPropHeight.hlsl'):
    h=h.replace('#include "Assets/Shaders/Include/%s"'%n,re.sub(r'#include "Packages[^\n]*','',open(R+n).read()))
h=re.sub(r'#pragma[^\n]*','',h)
open('/tmp/f.hlsl','w').write(stub+h)
