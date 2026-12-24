import bpy,sys,json,math,time,os
import numpy as np
from mathutils import Vector,Euler
spec=json.load(open(sys.argv[1])); D=spec.get('bins',os.path.expanduser('~/work/aset/bin/'))
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
lin=lambda c:((c/255)/12.92 if c<=10 else ((c/255+.055)/1.055)**2.4)
hx=lambda h:tuple(lin(int(h[i:i+2],16)) for i in (1,3,5))+(1,)
PAL=json.load(open(os.path.expanduser('~/work/aset/palettes.json')))
def material(it):
    p=json.load(open(D+it['bin']+'.json')) if it.get('pal')=='own' else PAL[it.get('pal','2000')]; m=bpy.data.materials.new('m'); 
    try: m.use_nodes=True
    except Exception: pass
    nt=m.node_tree;N=nt.nodes;L=nt.links.new;b=N['Principled BSDF']
    def attr(n): a=N.new('ShaderNodeAttribute');a.attribute_name=n;return a.outputs['Fac']
    def math_(op,x,y=None,z=None):
        q=N.new('ShaderNodeMath');q.operation=op
        for i,v in enumerate((x,y,z)):
            if v is None: continue
            if isinstance(v,(int,float)): q.inputs[i].default_value=v
            else: L(v,q.inputs[i])
        return q.outputs[0]
    def mix(f,x,y,mode='MIX'):
        q=N.new('ShaderNodeMix');q.data_type='RGBA';q.blend_type=mode
        if isinstance(f,(int,float)): q.inputs[0].default_value=f
        else: L(f,q.inputs[0])
        for i,v in ((6,x),(7,y)):
            if isinstance(v,tuple): q.inputs[i].default_value=v
            else: L(v,q.inputs[i])
        return q.outputs[2]
    slot,team,edge,shade=[attr(n) for n in ('slot','team','edge','shade')]
    camo=it.get('camo'); base=hx(p['colors'][0])
    if camo:
        tc=N.new('ShaderNodeTexCoord');mp=N.new('ShaderNodeMapping');L(tc.outputs['Object'],mp.inputs[0]);s=camo.get('scale',.7);mp.inputs['Scale'].default_value=(s*camo.get('stretch',1),s,s);mp.inputs['Location'].default_value=(camo.get('seed',0)*3.1,0,0)
        base=hx(camo['colors'][0])
        for i,c in enumerate(camo['colors'][1:]):
            nz=N.new('ShaderNodeTexNoise');nz.inputs['Detail'].default_value=1;nz.inputs['Scale'].default_value=1;mp2=N.new('ShaderNodeVectorMath');mp2.operation='ADD';L(mp.outputs[0],mp2.inputs[0]);mp2.inputs[1].default_value=(7.3*i,3.1*i,1.7*i)
            v=mp2.outputs[0]
            if camo.get('digital'):
                sn=N.new('ShaderNodeVectorMath');sn.operation='SNAP';L(v,sn.inputs[0]);sn.inputs[1].default_value=(.16,)*3;v=sn.outputs[0]
            L(v,nz.inputs['Vector']);f=math_('GREATER_THAN',nz.outputs['Fac'],.56-.02*i);base=mix(f,base,hx(c))
    k=p.get('camo2')
    if k and k['pattern']:
        tc=N.new('ShaderNodeTexCoord');sep=N.new('ShaderNodeSeparateXYZ');L(tc.outputs['Object'],sep.inputs[0]);X,Y,Zz=[math_('ADD',math_('DIVIDE',sep.outputs[i],k['size']),k['seed']) for i in range(3)]
        def noise(x,y,z,o):
            c=N.new('ShaderNodeCombineXYZ');[L(math_('ADD',v,o),c.inputs[i]) for i,v in enumerate((x,y,z))];nz=N.new('ShaderNodeTexNoise');nz.inputs['Detail'].default_value=0;nz.inputs['Scale'].default_value=1;L(c.outputs[0],nz.inputs['Vector']);return nz.outputs['Fac']
        tri=lambda x:math_('MULTIPLY',math_('ABSOLUTE',math_('SUBTRACT',math_('FRACT',x),.5)),2)
        dot=lambda a,b,c:math_('ADD',math_('ADD',math_('MULTIPLY',X,a),math_('MULTIPLY',Y,b)),math_('MULTIPLY',Zz,c))
        pt=k['pattern']
        if pt==2: x2=[math_('MULTIPLY',dot(1,.35,.2),2.1),math_('MULTIPLY',dot(-.35,1,0),.45),math_('MULTIPLY',Zz,.6)]
        elif pt==3: x2=[math_('MULTIPLY',math_('SNAP',v,.17),1.15) for v in (X,Y,Zz)]
        else: x2=[X,Y,Zz]
        if pt==4: n1=math_('MULTIPLY',math_('ADD',tri(dot(.45,.31,.23)),tri(dot(-.27,.52,.4))),.5);n2=math_('MULTIPLY',math_('ADD',tri(dot(.33,-.47,.3)),tri(dot(.58,.2,-.35))),.5);t1,t2=.55,.64
        else: n1=noise(*x2,0);n2=noise(*x2,17.3);t1,t2=.54,.58
        s_=k['strength'];base=mix(math_('MULTIPLY',math_('GREATER_THAN',n1,t1),s_),base,hx(k['second']));base=mix(math_('MULTIPLY',math_('GREATER_THAN',n2,t2),s_),base,hx(k['third']))
    col=base
    rough=p['rough'][0];metal=p['metal'][0];em=0
    for i in range(1,8):
        is_=math_('COMPARE',slot,i,.3); col=mix(is_,col,hx(p['colors'][i])); 
        rough=math_('ADD',math_('MULTIPLY',is_,p['rough'][i]),math_('MULTIPLY',math_('SUBTRACT',1,is_),rough)); metal=math_('ADD',math_('MULTIPLY',is_,p['metal'][i]),math_('MULTIPLY',math_('SUBTRACT',1,is_),metal))
    col=mix(math_('MULTIPLY',edge,p.get('edge',.22)),col,(.75,.73,.66,1))
    col=mix(team,col,hx(it.get('team','#c0392b')))
    dirt=math_('MULTIPLY',math_('SUBTRACT',1,shade),p.get('dirt',.35)); 
    cc=N.new('ShaderNodeCombineColor'); a=math_('ADD',math_('MULTIPLY',shade,.75),.25); [L(a,cc.inputs[i]) for i in range(3)]
    col=mix(1.0,col,cc.outputs[0],'MULTIPLY')
    L(col,b.inputs['Base Color']);L(rough,b.inputs['Roughness']);L(metal,b.inputs['Metallic']);b.inputs['Specular IOR Level'].default_value=.4
    is6=math_('COMPARE',slot,6,.3);L(math_('MULTIPLY',is6,p['emit']),b.inputs['Emission Strength']);b.inputs['Emission Color'].default_value=hx(p['colors'][6])
    return m
def load(n):
    f=open(D+n+'.bin','rb');nv,ni=np.fromfile(f,np.int32,2);V=np.fromfile(f,np.float32,nv*10).reshape(-1,10);T=np.fromfile(f,np.int32,ni).reshape(-1,3)
    me=bpy.data.meshes.new(n);me.vertices.add(nv);me.vertices.foreach_set('co',V[:,:3].ravel());me.loops.add(ni);me.loops.foreach_set('vertex_index',T.ravel());me.polygons.add(len(T));me.polygons.foreach_set('loop_start',np.arange(0,ni,3,dtype=np.int32));me.update(calc_edges=True);me.polygons.foreach_set('use_smooth',np.ones(len(T),bool));me.normals_split_custom_set(V[T.ravel(),3:6].tolist())
    for i,k in enumerate(('slot','team','edge','shade')):
        a=me.attributes.new(name=k,type='FLOAT',domain='POINT');a.data.foreach_set('value',V[:,6+i])
    return me,V
cells=0
bg=spec.get('ground','#9aa06a')
for it in spec['items']:
    me,V=load(it['bin']);me.materials.append(material(it));o=bpy.data.objects.new(it['bin'],me);sc.collection.objects.link(o)
    o.location=it.get('pos',(0,0,0));o.rotation_euler=[math.radians(a) for a in it.get('rot',(0,0,0))];s=it.get('scale',1)
    if 'fit' in it: s=it['fit']/max(np.ptp(V[:,0]),np.ptp(V[:,1]),np.ptp(V[:,2])*it.get('tall',1));mid=(V[:,:3].min(0)+V[:,:3].max(0))/2;R=Euler(o.rotation_euler).to_matrix();c_=R@Vector((mid[0]*s,mid[1]*s,0));o.location=(o.location[0]-c_[0],o.location[1]-c_[1],o.location[2]-(0 if it.get('float') else V[:,2].min()*s))
    o.scale=(s,s,s)
if bg:
    me=bpy.data.meshes.new('g');S=5000;me.from_pydata([(-S,-S,0),(S,-S,0),(S,S,0),(-S,S,0)],[],[(0,1,2,3)]);m=bpy.data.materials.new('g');
    try:m.use_nodes=True
    except Exception:pass
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=hx(bg);m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=spec.get('groundRough',.95);me.materials.append(m);sc.collection.objects.link(bpy.data.objects.new('g',me))
c=spec['cam'];cam=bpy.data.cameras.new('c');co=bpy.data.objects.new('c',cam);sc.collection.objects.link(co);sc.camera=co
co.rotation_euler=(math.radians(90-c['pitch']),0,math.radians(c.get('yaw',0)));tgt=Vector(c.get('at',(0,0,0)));back=co.rotation_euler.to_matrix()@Vector((0,0,1))
if 'ortho' in c: cam.type='ORTHO';cam.ortho_scale=c['ortho'];co.location=tgt+back*c.get('dist',300);cam.clip_end=2000
else: cam.angle=math.radians(c.get('fov',30));co.location=tgt+back*c['dist'];cam.clip_end=5000
l=bpy.data.lights.new('s','SUN');l.energy=spec.get('sun',3.6);l.angle=.03;l.color=(1,.95,.86);lo=bpy.data.objects.new('s',l);lo.rotation_euler=Vector(spec.get('sunDir',(-.45,-.55,.8))).to_track_quat('Z','Y').to_euler();sc.collection.objects.link(lo)
w=bpy.data.worlds.new('w');sc.world=w
try:w.use_nodes=True
except Exception:pass
nt=w.node_tree;bgN=nt.nodes['Background'];tc=nt.nodes.new('ShaderNodeTexCoord');se=nt.nodes.new('ShaderNodeSeparateXYZ');cr=nt.nodes.new('ShaderNodeValToRGB');nt.links.new(tc.outputs['Generated'],se.inputs[0]);nt.links.new(se.outputs[2],cr.inputs[0]);cr.color_ramp.elements[0].color=(.62,.66,.66,1);cr.color_ramp.elements[1].color=(.25,.42,.75,1);nt.links.new(cr.outputs[0],bgN.inputs[0]);bgN.inputs[1].default_value=spec.get('sky',.75)
sc.render.engine='CYCLES';sc.cycles.samples=spec.get('samples',24);sc.cycles.use_denoising=True;sc.cycles.max_bounces=4;sc.render.resolution_x,sc.render.resolution_y=spec['res'];sc.view_settings.view_transform='Standard';sc.view_settings.look='None';sc.render.filepath=spec['out'];sc.render.film_transparent=bg is None
bpy.ops.render.render(write_still=True)
