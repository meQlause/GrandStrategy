"""looks.py <workdir> <cabang> <out.png> [cols] [idfilter]  -> labelled logo sheet of TechLooks/<cabang>.json (branch, lanes, every tech of that branch in the csv)
Missing techs are listed on stdout."""
import json,os,sys,csv,subprocess,zlib,numpy as np
from PIL import Image,ImageDraw,ImageFont
W,cab,out=sys.argv[1:4];cols=int(sys.argv[4]) if len(sys.argv)>4 else 10;flt=sys.argv[5] if len(sys.argv)>5 else ''
os.makedirs(W,exist_ok=True);R='/home/user/grandstrategy/unity/Assets/Resources/'
L=json.load(open(R+f'Map/TechLooks/{cab}.json'))
rows=[x for x in csv.DictReader(open('@HOME@/work/aset/daftar-teknologi.csv')) if x['cabang']==cab]
items=[('_branch','CABANG '+rows[0]['nama_cabang'],L.get('branch'))]
seen=set()
for x in rows:
    if x['lajur'] not in seen: seen.add(x['lajur']);items.append(('_lane_'+x['lajur'],'LAJUR '+x['nama_lajur'],L.get('lanes',{}).get(x['lajur'])))
items+=[(x['id'],x['nama'],L['looks'].get(x['id'])) for x in rows]
print('MISSING',[i for i,_,l in items if not l]);known={i for i,_,_ in items};print('UNKNOWN',[k for k in L['looks'] if k not in known])
J=[]
for i,n,l in items:
    if l and (flt in i or flt in l['shape']): J.append(dict(name=i,label=n,shape=l['shape'],seed=l.get('seed',zlib.crc32(i.encode())%9973),lod=1,logo=[128,l.get('yaw',-40),l.get('pitch',30),l.get('squash',1)],**{'in':l.get('in',{})}))
json.dump(J,open(W+'/looks_jobs.json','w'))
p=subprocess.run([os.path.expanduser('~/work/aset/build/out/forge'),R+'Map/Shapes',W+'/looks_jobs.json',W+'/bin'],capture_output=True,text=True);print(p.stderr[-500:],'\n'.join(q for q in p.stdout.splitlines() if 'BAD' in q or 'FAIL' in q))
cell,h=118,142;im=Image.new('RGB',(cols*cell,(len(J)+cols-1)//cols*h),'#2b2e31');d=ImageDraw.Draw(im);med=Image.open(R+'UI/Baja/medali.png').resize((96,96),Image.LANCZOS);f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',10)
for k,j in enumerate(J):
    x=k%cols*cell+cell//2;y=k//cols*h+50;im.paste(med,(x-48,y-48),med)
    try: a=np.fromfile(W+'/bin/'+j['name']+'.rgba',np.uint8).reshape(128,128,4)[::-1]
    except Exception: continue
    l=Image.fromarray(a,'RGBA').resize((72,72),Image.LANCZOS);im.paste(l,(x-36,y-36),l);ln='';yy=y+50
    for w in j['label'].split()+[None]:
        if w is None or d.textlength(ln+' '+w,font=f)>cell-6: d.text((x-d.textlength(ln,font=f)/2,yy),ln,fill='#ece8df',font=f);yy+=12;ln=w or ''
        else: ln=(ln+' '+w).strip()
im.save(out);print(len(J),'logos',im.size)
