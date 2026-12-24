"""glshot.py <name>.json -> /tmp/<name>_gl.png : draws forge bins with the REAL AtlasForgeLit shader (glslang+spirv-cross+moderngl)"""
import subprocess,json,sys,os,re,math,numpy as np,moderngl
from PIL import Image
exec(open(os.path.expanduser('~/work/aset/inc.py')).read())
src=open('/tmp/f.hlsl').read()
src=src.replace('min16float4','float4').replace('return half4(lit, 1.0);','return float4(pow(saturate(lit),1.0/2.2),1.0);').replace('FastSRGBToLinear(float3 c){return c;}','FastSRGBToLinear(float3 c){return pow(max(c,0),2.2);}').replace('float _Burn;','float _Burn; float4 pad0;')
open('/tmp/g.hlsl','w').write(src)
T={}
for e,st in(('vert','vert'),('frag','frag')):
    r=subprocess.run(['glslangValidator','-D','-e',e,'-S',st,'-V','-D_UNIT_FREE','--auto-map-bindings','--auto-map-locations','/tmp/g.hlsl','-o',f'/tmp/{e}.spv'],capture_output=True,text=True)
    r2=subprocess.run(['spirv-cross',f'/tmp/{e}.spv','--version','330','--no-es','--no-420pack-extension','--combined-samplers-inherit-bindings'],capture_output=True,text=True);T[e]=r2.stdout or print(r.stdout[-500:],r2.stderr[-500:])
# match varying names
T['vert']=re.sub(r'\b_entryPointOutput_(\w+)\b',r'v_\1',T['vert']);T['frag']=re.sub(r'\binput_(\w+)\b',r'v_\1',T['frag'])
c=moderngl.create_standalone_context(backend='egl');p=c.program(vertex_shader=T['vert'],fragment_shader=T['frag'])
if '-v' in sys.argv: print([(k,type(p[k]).__name__) for k in p])
W=os.path.expanduser('~/work/aset/');sc=json.load(open(W+sys.argv[1]));rw,rh=sc['res'];S=2
cam=sc['cam'];pi=math.radians(cam['pitch']);o=cam['ortho'];at=np.array([cam['at'][0],cam['at'][2],cam['at'][1]],float)
fw=np.array([0,-math.sin(pi),math.cos(pi)]);rt=np.array([1,0,0.]);up=np.cross(fw,rt);up=np.array([0,math.cos(pi),math.sin(pi)])
eye=at-fw*300
V=np.eye(4);V[0,:3]=rt*2/o;V[1,:3]=up*2/o*rw/rh;V[2,:3]=fw/600;V[0,3]=-V[0,:3]@at;V[1,3]=-V[1,:3]@at;V[2,3]=-(fw@eye)/600*1-0.0
V[2,:3]*=2;V[2,3]=-(fw@eye)/300-1
hx=lambda h:[int(h[i:i+2],16)/255 for i in(1,3,5)]+[1]
fb=c.framebuffer([c.texture((rw*S,rh*S),4)],c.depth_renderbuffer((rw*S,rh*S)));fb.use();c.enable(moderngl.DEPTH_TEST|moderngl.CULL_FACE);c.front_face='cw';fb.clear(.42,.5,.33,1)
def setu(n,v):
    for k in p:
        if k==n or k.endswith('.'+n) or k.endswith('_'+n) and '.' not in k: p[k].value=v;return
blocks={k:p[k] for k in p if type(p[k]).__name__=='UniformBlock'}
def ubo(vals):
    for name,b in blocks.items():
        pass
def texs(P):
    a=np.zeros((2,8,4),np.uint8)
    for i in range(8):
        a[0,i]=[int(x*255) for x in hx(P['colors'][i])];a[1,i]=[int(P['rough'][i]*255),int(P['metal'][i]*255),int((P['emit']/4 if i==6 else 0)*255),255]
    t=c.texture((8,2),4,a.tobytes());t.filter=(moderngl.NEAREST,)*2;return t
print(list(blocks), [k for k in p])
buf={}
for it in sc['items']:
    n=W+'bin/'+it['bin'];f=open(n+'.bin','rb');nv,ni=np.fromfile(f,np.int32,2);A=np.fromfile(f,np.float32,nv*10).reshape(-1,10);I=np.fromfile(f,np.int32,ni).reshape(-1,3)[:,[0,2,1]]
    P=json.load(open(n+'.json'));C=P['camo2'];pos=A[:,[0,2,1]];nor=A[:,[3,5,4]];mk=np.stack([A[:,6]*32/255,A[:,7],A[:,8],A[:,9]],1)
    d=np.hstack([pos,nor,mk]).astype('f4');ext=np.ptp(pos,axis=0).max();s=it['fit']/max(np.ptp(pos[:,0]),np.ptp(pos[:,2]),np.ptp(pos[:,1]));y=math.radians(it['rot'][2]);cy,sy=math.cos(y),math.sin(y)
    R=np.array([[cy,0,-sy],[0,1,0],[sy,0,cy]])*s;mid=(pos.min(0)+pos.max(0))/2;M=np.eye(4);M[:3,:3]=R;q=np.array([it['pos'][0],it['pos'][2],it['pos'][1]])-R@np.array([mid[0],pos[:,1].min(),mid[2]]);M[:3,3]=q
    L=np.array([-.45,.8,-.55]);L/=np.linalg.norm(L)
    glob=dict(M=M,VP=V,_WorldSpaceCameraPos=eye,_LightDir=[*L,0],_Team=hx(it['team']),_CamoA=hx(C['second']),_CamoB=hx(C['third']),_RimColor=[1,.957,.87,1],_Camo=[C['pattern'],C['size'],C['strength'],C['seed']],_Look=[P['edge'],.85,.18,3],_Ground=1.,_Burn=float(it.get('burn',0)))
    pk=lambda *a:np.concatenate([np.pad(np.asarray(x,'f4').ravel(),(0,(-np.asarray(x).size)%4)) for x in a]).astype('f4').tobytes()
    g=pk(M.T,V.T,eye,[1,1,1,1],glob['_LightDir']);u=pk(glob['_Team'],glob['_CamoA'],glob['_CamoB'],glob['_RimColor'],glob['_Camo'],glob['_Look'],[1.,glob['_Burn'],0,0],[0,0,0,0])
    for nme,dat in(('_Global',g),('UnityPerMaterial',u)): 
        p[nme].binding=0 if nme=='_Global' else 1;c.buffer(dat+b'\0'*64).bind_to_uniform_block(p[nme].binding)
    p['SPIRV_Cross_Combined_EraTexsampler_EraTex'].value=0
    texs(P).use(0)
    at_=[k for k in p if type(p[k]).__name__=='Attribute'];nm=lambda w:next(k for k in at_ if w in k.lower())
    va=c.vertex_array(p,[(c.buffer(d.tobytes()),'3f 3f 4f',nm('position'),nm('normal'),nm('marks'))],c.buffer(I.astype('i4').tobytes()));va.render()
im=Image.frombytes('RGBA',(rw*S,rh*S),fb.read(components=4)).transpose(Image.FLIP_TOP_BOTTOM).convert('RGB').resize((rw,rh),Image.LANCZOS);im.save(f'/tmp/{sys.argv[1][:-5]}_gl.png');print(im.size)
