import re,os,sys,json,subprocess,glob,itertools,tempfile
A='/home/user/grandstrategy/unity/Assets'
OUT='/root/work/preview/shaders/out'; os.makedirs(OUT,exist_ok=True)
CORE='''
#define TEXTURE2D(n) Texture2D n
#define TEXTURE2D_ARRAY(n) Texture2DArray n
#define SAMPLER(n) SamplerState n
#define SAMPLE_TEXTURE2D(t,s,c) t.Sample(s,c)
#define SAMPLE_TEXTURE2D_LOD(t,s,c,l) t.SampleLevel(s,c,l)
#define SAMPLE_TEXTURE2D_BIAS(t,s,c,l) t.SampleBias(s,c,l)
#define SAMPLE_TEXTURE2D_GRAD(t,s,c,x,y) t.SampleGrad(s,c,x,y)
#define SAMPLE_TEXTURE2D_ARRAY(t,s,c,i) t.Sample(s,float3((c),(i)))
#define SAMPLE_TEXTURE2D_ARRAY_LOD(t,s,c,i,l) t.SampleLevel(s,float3((c),(i)),l)
#define SAMPLE_TEXTURE2D_ARRAY_GRAD(t,s,c,i,x,y) t.SampleGrad(s,float3((c),(i)),x,y)
#define LOAD_TEXTURE2D(t,c) t.Load(int3(c,0))
#define CBUFFER_START(n) cbuffer n {
#define CBUFFER_END };
#define UNITY_VERTEX_INPUT_INSTANCE_ID
#define UNITY_SETUP_INSTANCE_ID(x)
#define UNITY_TRANSFER_INSTANCE_ID(a,b)
#define half float
#define half2 float2
#define half3 float3
#define half4 float4
float4x4 unity_ObjectToWorld;
float4x4 unity_MatrixVP;
float4 _WorldSpaceCameraPos4;
#define _WorldSpaceCameraPos _WorldSpaceCameraPos4.xyz
float4 _ScreenParams; float4 _Time; float4 _ZBufferParams;
float4x4 GetObjectToWorldMatrix(){return unity_ObjectToWorld;}
float4x4 GetWorldToHClipMatrix(){return unity_MatrixVP;}
#define UNITY_MATRIX_VP unity_MatrixVP
#define UNITY_MATRIX_M unity_ObjectToWorld
float3 TransformObjectToWorld(float3 p){return mul(unity_ObjectToWorld,float4(p,1)).xyz;}
float4 TransformWorldToHClip(float3 p){return mul(unity_MatrixVP,float4(p,1));}
float4 TransformObjectToHClip(float3 p){return TransformWorldToHClip(TransformObjectToWorld(p));}
float3 TransformObjectToWorldNormal(float3 n){return normalize(mul((float3x3)unity_ObjectToWorld,n));}
float3 TransformObjectToWorldDir(float3 n){return normalize(mul((float3x3)unity_ObjectToWorld,n));}
float GetOddNegativeScale(){return 1.0;}
float3 GetCameraPositionWS(){return _WorldSpaceCameraPos;}
'''
COLOR='''
#ifndef S_COLOR
#define S_COLOR
float3 FastLinearToSRGB(float3 c){return saturate(1.055*pow(max(abs(c),1e-6),0.416666667)-0.055);}
float3 FastSRGBToLinear(float3 c){return c*(c*(c*0.305306011+0.682171111)+0.012522878);}
#endif
'''
CG='''
#define tex2Dlod(t,c) t.SampleLevel(sampler##t,(c).xy,(c).w)
#define tex2D(t,c) t.Sample(sampler##t,(c).xy)
struct appdata_img{float4 vertex:POSITION;float2 texcoord:TEXCOORD0;};
float4 UnityObjectToClipPos(float4 p){return float4(p.xy*2-1,0,1);}
'''
def inc(src):
    def r(m):
        p=m.group(1)
        if p.endswith('ShaderLibrary/Core.hlsl'): return CORE
        if p.endswith('ShaderLibrary/Color.hlsl'): return COLOR
        if p=='UnityCG.cginc': return CG
        if p.startswith('Assets/'): return inc(open(A+p[6:],encoding='utf-8-sig').read())
        raise Exception(p)
    return re.sub(r'#include\s+"([^"]+)"',r,src)
def run(c,**k):
    p=subprocess.run(c,capture_output=True,text=True,**k)
    if p.returncode: raise Exception(' '.join(c)+'\n'+p.stdout[-3000:]+p.stderr[-1500:])
    return p.stdout
def props(t):
    d={}
    m=re.search(r'Properties\s*\{(.*?)\n    \}',t,re.S)
    if not m: return d
    for l in m.group(1).split('\n'):
        g=re.search(r'(_\w+)\s*\("[^"]*",\s*([\w ]+(?:\([^)]*\))?)\)\s*=\s*(.*)',l)
        if not g: continue
        n,ty,v=g.group(1),g.group(2).strip(),g.group(3).strip()
        if ty.startswith(('Range','Float','Int')): d[n]=['f',float(v)]
        elif ty in('Color','Vector'): d[n]=[('g' if '[Gamma]' in l else 'c') if ty=='Color' else 'v']+[float(x) for x in v.strip('()').split(',')]
        elif ty.startswith('2D'): d[n]=['t',re.search(r'"(\w*)"',v).group(1)]
    return d
def one(path):
    t=open(path,encoding='utf-8-sig').read(); name=os.path.basename(path)[:-7]
    m=re.search(r'(HLSLPROGRAM|CGPROGRAM)(.*?)(ENDHLSL|ENDCG)',t,re.S); src=m.group(2)
    st=t[:m.start()]
    def S(k,d):
        g=re.findall(r'\b'+k+r'\s+([^\n]+)',st); return g[-1].strip() if g else d
    info=dict(name=name,props=props(t),zwrite=S('ZWrite','On').split()[0],ztest=re.sub(r'\s.*','',S('ZTest','LEqual')),cull=re.sub(r'\s.*','',S('Cull','Back')),blend=S('Blend',''),offset=S('Offset',''),variants=[])
    q=re.search(r'"Queue"\s*=\s*"(\w+)([+-]\d+)?"',t); base=dict(Geometry=2000,Transparent=3000,Background=1000,AlphaTest=2450,Overlay=4000)
    info['queue']=base[q.group(1)]+int(q.group(2) or 0) if q else 2000
    keys=[]
    for l in re.findall(r'#pragma\s+(?:multi_compile|shader_feature)\w*[ \t]+(.*)',src):
        if l.strip(): keys.append([x for x in l.split()])
    src=re.sub(r'#pragma[^\n]*','',src)
    src=re.sub(r'sampler2D(?:_float|_half)?\s+(\w+);',r'Texture2D \1; SamplerState sampler\1;',src)
    full=inc(src)
    at=re.search(r'struct\s+(Attributes|appdata_img)\s*\{(.*?)\}',full,re.S).group(2)
    info['attrs']=re.findall(r':\s*(\w+)\s*;',at)
    for combo in itertools.product(*keys) if keys else [()]:
        ks=sorted(k for k in combo if k!='_')
        code=''.join(f'#define {k} 1\n' for k in ks)+full
        v={'keys':ks}
        for stage,ent in(('vert','vert'),('frag','frag')):
            b=f'/tmp/sh_{name}_{"_".join(ks)}_{stage}'
            open(b+'.hlsl','w').write(code)
            run(['glslangValidator','-D','-V','--target-env','vulkan1.0','--amb','--aml','-e',ent,'-S',stage,'-o',b+'.spv',b+'.hlsl'])
            g=run(['spirv-cross',b+'.spv','--version','450','--no-es'])
            v[stage]=re.sub(r'layout\(binding = \d+, (\w+)\)',r'layout(\1)',re.sub(r'layout\(binding = \d+\) uniform sampler',r'uniform sampler',g))
            r=json.loads(run(['spirv-cross',b+'.spv','--reflect']))
            u=[]
            for x in r.get('ubos',[]):
                u.append(dict(name=x['name'],size=x['block_size'],members=[dict(n=mm['name'],t=mm['type'],o=mm['offset'],a=(mm.get('array') or [0])[0],s=mm.get('array_stride',0)) for mm in r['types'][x['type']]['members']]))
            v[stage+'_ubo']=u; v[stage+'_tex']=[x['name'] for x in r.get('separate_images',[])]
        info['variants'].append(v)
    json.dump(info,open(f'{OUT}/{name}.json','w'))
    return name
skip={'AtlasKitLit','AtlasKitDecal'}
from concurrent.futures import ThreadPoolExecutor
fs=[f for f in glob.glob(A+'/Resources/Map/*.shader') if os.path.basename(f)[:-7] not in skip and (len(sys.argv)<2 or os.path.basename(f)[:-7] in sys.argv[1:])]
def safe(f):
    try: return 'ok '+one(f)
    except Exception as e: return 'FAIL '+f+' '+str(e)[:1800]
with ThreadPoolExecutor(4) as ex:
    for r in ex.map(safe,fs): print(r)
