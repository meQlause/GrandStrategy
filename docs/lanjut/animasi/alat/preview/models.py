import bpy,sys,os,struct,numpy as np,glob
R='/home/user/grandstrategy/unity/Assets/Resources/'; O='/root/work/preview/models/'; os.makedirs(O,exist_ok=True)
fs=sorted(glob.glob(R+'Models/**/*.fbx',recursive=True)); i,n=int(sys.argv[1]),int(sys.argv[2])
for f in fs[i::n]:
    o=O+os.path.relpath(f,R)[:-4].replace('/','__')+'.bin'
    if os.path.exists(o): continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    try: bpy.ops.import_scene.fbx(filepath=f)
    except Exception as e: print(f,e); continue
    V=[];I=[];b=0
    for ob in bpy.context.scene.objects:
        if ob.type!='MESH': continue
        m=ob.data; m.calc_loop_triangles()
        if not m.uv_layers: m.uv_layers.new()
        try: m.calc_tangents()
        except Exception as e: pass
        nl=len(m.loops); vi=np.empty(nl,int); m.loops.foreach_get('vertex_index',vi)
        co=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',co); co=co.reshape(-1,3)
        no=np.empty(nl*3,np.float32); m.corner_normals.foreach_get('vector',no); no=no.reshape(-1,3)
        ta=np.zeros(nl*3,np.float32); si=np.ones(nl,np.float32)
        try: m.loops.foreach_get('tangent',ta); m.loops.foreach_get('bitangent_sign',si)
        except Exception: pass
        ta=ta.reshape(-1,3); uv=np.empty(nl*2,np.float32); m.uv_layers[0].data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
        M=np.array(ob.matrix_world); N=np.linalg.inv(M[:3,:3]).T
        c=(co[vi]@M[:3,:3].T)+M[:3,3]; no=no@N.T; no/=np.maximum(np.linalg.norm(no,axis=1,keepdims=True),1e-9); ta=ta@M[:3,:3].T; ta/=np.maximum(np.linalg.norm(ta,axis=1,keepdims=True),1e-9)
        k=lambda a:np.stack([-a[:,0],a[:,2],-a[:,1]],1)
        A=np.concatenate([k(c),k(no),k(ta),-si[:,None],uv],1).astype(np.float32)
        t=np.empty(len(m.loop_triangles)*3,int); m.loop_triangles.foreach_get('loops',t)
        U,inv=np.unique(A.round(6),axis=0,return_inverse=True); t=inv.reshape(-1)[t].reshape(-1,3)
        if np.linalg.det(M[:3,:3])>0: t=t[:,[0,2,1]]
        V.append(U.astype(np.float32)); I.append(t+b); b+=len(U)
    if not V: continue
    V=np.concatenate(V); I=np.concatenate(I).astype(np.int32)
    open(o,'wb').write(struct.pack('ii',len(V),I.size)+V.tobytes()+I.tobytes())
