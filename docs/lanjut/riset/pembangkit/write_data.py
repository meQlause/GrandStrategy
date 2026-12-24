import collections
import json,sys,re
from build_fam import *
from export_ids import BR
START=dict(
 reaktor='usa jpn fra deu gbr rus kor can swe esp bel che ukr chn cze svk hun bgr fin arg bra mex zaf ind pak ltu arm rou svn nld twn',
 rel='chn ind pol cze hun rus ukr rou bgr zaf bra tur egy tha mex blr kaz',
 kereta_cepat='jpn fra deu ita esp bel swe gbr',
 pelabuhan='sgp chn kor mys egy ind bra zaf are lka pan twn tha idn',
 pesawat_sipil='usa fra deu gbr esp rus bra can ita nld',
 komputasi='usa jpn gbr deu fra kor can swe fin nld isr twn irl sgp',
 genomik='usa gbr jpn fra deu can chn che swe',
 navigasi='usa rus',
 cip='usa jpn kor twn deu nld fra ita gbr isr irl sgp mys chn',
 gurun='sau are kwt qat bhr omn isr lby mlt cyp esp aus jor egy dza',
 transgenik='usa can arg chn aus bra zaf ind',
 pencakar='chn mys tha idn bra pan phl zaf tur rus',
 tank='usa rus gbr fra deu isr chn kor ukr ind ita jpn pak irn egy tur pol zaf swe che prk srb yug sau sgp cze rou aut blr hrv',
 armada='usa rus gbr fra chn jpn ind ita deu kor twn tur grc esp bra aus nld can prk idn tha pak egy arg chl per sgp mys',
 selam='usa rus gbr fra chn jpn deu ita kor swe nld ind tur grc aus bra arg chl per pak egy isr esp idn prk nor dnk zaf ukr twn can prt sgp col ecu ven dza irn pol',
 kapal_induk='usa rus gbr fra ind ita esp tha bra',
 selam_nuklir='usa rus gbr fra chn',
 jet='usa rus gbr fra deu ita swe isr chn ind jpn kor twn pak egy tur grc ukr pol esp sau sgp tha idn ven mex bra zaf irn syr prk vnm mys nld bel nor dnk',
 pembom='usa rus chn',rudal='usa rus chn fra isr gbr ind prk irn ukr kor',drone='usa isr rus gbr fra deu zaf ind chn ita tur swe',
 nuklir='usa rus gbr fra chn ind pak isr',nuklir5='usa rus gbr fra chn',mirv='usa rus gbr fra',
 intel='usa rus gbr fra chn isr deu ind',satelit='usa rus fra chn jpn isr ind deu ita gbr esp can bra idn aus kor sau',
 roket='usa rus fra chn jpn ind ukr isr',stasiun='usa rus jpn can fra deu ita',kampus='chn ind bra mex tur zaf idn tha egy pak irn ukr rus phl vnm cub')
SHORT=dict(energi='Energi',angkutan='Transportasi',komputasi='Komputasi, AI',telekomunikasi='Telekomunikasi',medis='Kedokteran',genetika='Genetika',industri='Industri',pangan='Pangan',lingkungan='Lingkungan',konstruksi='Kota',darat='Militer darat',laut='Militer laut',udara='Militer udara',strategis='Nuklir',siber='Siber, intelijen',antariksa='Luar angkasa',ekonomi='Tata ekonomi',sosial='Sosial',eksotis='Eksotis')
ids=set(c['id'] for c in json.load(open('/home/user/grandstrategy/data/world2000/countries.json')))
for k,v in START.items():
    miss=[x for x in v.split() if x not in ids]; 
    if miss: print('no country',k,miss)
    START[k]=[x for x in v.split() if x in ids]
def start(s):
    out={}
    if s=='-': return None
    for p in s.split():
        if p=='*': out['income']=0
        elif p[0]=='@': out['group']=p[1:]
        else: out['income']=int(p)
    return out
def J(o): return json.dumps(o,ensure_ascii=False)
def ref(n): return 'keluarga_'+n[2:] if n.startswith('F:') else n
def needs(x): return [[ref(n) for n in g] for g in x]
def effs(x): return [dict(channel=e[0],points=e[1],axis=e[2]-1) for e in x]
MIL={'darat','laut','udara','strategis'}; SOFT={'sosial','ekonomi','telekomunikasi','siber','komputasi'}
DRAW=[('stabil',r'privasi|otoriter|bias|timpang|hoaks|elitis|kontrovers|protes|sengketa|manipul|pengawas|konflik|budaya|politik|skandal|sensor|eksklusif|merata|kesenjangan|legitim|sipil|identitas|kaya|etika|keengganan|kebebasan|hukum|penolakan|ketimpangan|paternal|represi|hak AI|adil|paranoid|dominasi|kesepian|sosial|relokasi|terkendali'),
 ('mati',r'risiko|insiden|bahaya|bocor|radiasi|penyakit|efek samping|resisten|invasif|beracun|reaksi|berbahaya|kontaminasi|kekebalan|korban|tak terduga|gempa|luar target|terbalik|sebar|kerusakan'),
 ('kontra',r'peretas|siber|gagal|sabotase|dibajak|disusupi|terlacak|celah|rentan|asat|sasaran|target|embargo|bergantung|ketergantungan|rapuh|terdeteksi|rawan|disadap|dilacak|dihancurkan|terbuka|jejak|chip|terkunci|jangkar'),
 ('listrik',r'energi|boros|listrik|haus|daya|pendingin|baterai|kehilangan'),
 ('tani',r'lahan|\bair\b|tanah|pangan|ekolog|hayati|benih|hewan|nelayan|biomassa|gula'),
 ('emisi',r'polusi|emisi|karbon|puing|limbah|lingkungan|berisik|bahan bakar|gas'),
 ('adaptasi',r'cuaca|badai|musim|ekstrem|geograf|topograf'),
 ('dagang',r'mahal|biaya|ongkos|modal|infrastruktur|besar|baja|langka|pasok|kapasitas|kecil|sedikit|skala|raksasa|cepat aus|umur|rusak|beban|inflasi|proyek'),
 ('riset',r'lambat|lama\b|kaku|rumit|kompleks|sulit|tertinggal|matang|sederhana|dangkal|opak|kurang rinci|diprogram|data')]
MILDRAW={'dagang':'produksi','riset':'produksi','listrik':'suplai','tani':'suplai','emisi':'suplai','mati':'korban','adaptasi':'suplai'}
TURN=collections.Counter()
def turn(key,options):
    TURN[key]+=1; return options[(TURN[key]-1)%len(options)]
def drawback(b,lane,loss,used):
    ch=next((c for c,p in DRAW if re.search(p,loss.lower())),None)
    if b in MIL:
        ch=MILDRAW.get(ch,ch) if ch else 'suplai'
        if lane=='drone' and ch in('kontra','produksi') : ch='dronetahan' if ch=='kontra' else 'produksi'
        alt=['suplai','pabrik','stabil','listrik','kontra']
    else:
        ch=ch or ('stabil' if b in SOFT else 'dagang'); alt=turn('a',[['pabrik','listrik'],['stabil','bocor'],['listrik','hidup'],['riset','pabrik']])+['dagang','stabil','kontra'] if b not in SOFT else turn('b',[['stabil','pabrik'],['hidup','emisi'],['pabrik','stabil']])+['dagang','kontra','riset']
    if ch=='produksi': ch=turn('p',['pabrik','listrik','produksi','pabrik','dagang','listrik','pabrik'])
    if ch=='suplai': ch=turn('s',['suplai','emisi','listrik'])
    if ch=='kontra': ch=turn('k',['kontra','stabil','kontra','bocor','kontra'] if b not in MIL else ['kontra','korban','kontra'])
    if ch=='dagang' and b in('energi','industri','komputasi','telekomunikasi','antariksa','eksotis','siber'): ch=turn('d',['dagang','pabrik','hidup'])
    if ch=='dagang' and b not in MIL: ch=dict(angkutan=turn('i',['infra','dagang']),medis='sehat',genetika='riset',pangan='hidup',lingkungan='infra',konstruksi='hidup',ekonomi=turn('e',['bocor','pabrik','stabil']),sosial='didik').get(b,ch)
    if ch in used: ch=next(a for a in alt+['hidup','emisi','mati','adaptasi'] if a not in used)
    return ch
def draws(o):
    used={e['channel'] for e in o['effects']}; tot=sum(e['points'] for e in o['effects']); seen=set()
    for d in o['directions']:
        c=drawback(o['branch'],o['lane'],d['loss'],used|seen); seen.add(c)
        d['drawback']=dict(channel=c,points=-round(max(1,tot*.27)*2)/2)
    return o
L=['{','  "startGroups": {']+[f'    {J(k)}: {J(v)}'+(',' if i<len(START)-1 else '') for i,(k,v) in enumerate(START.items())]+['  },','  "branches": [']
L+=[f'    {J(dict(id=b[0],name=b[1],short=SHORT[b[0]],lanes=[dict(id=l[0],name=l[1]) for l in b[2]],**({'opensAt':2300} if b[0]=='eksotis' else {})))}'+(',' if i<len(BR)-1 else '') for i,b in enumerate(BR)]+['  ],','  "technologies": [']
rows=[]
for t in tree:
    o=dict(id=t['id'],name=t['name'],branch=t['branch'],lane=t['lane'],year=t['year'])
    s=start(t['start']); 
    if s: o['start']=s
    if t['needs']: o['needs']=needs(t['needs'])
    o['axes']=t['axes']; o['directions']=t['directions']; o['effects']=effs(t['effects'])
    if t['visible']: o['visible']=True
    rows.append('    '+J(draws(o)))
L+=[r+(',' if i<len(rows)-1 else '') for i,r in enumerate(rows)]+['  ],','  "families": [']
rows=[]
for f in fams:
    o=dict(id='keluarga_'+f['id'],name=f['name'],branch=f['branch'],lane=f['lane'])
    if f['needs']: o['needs']=needs(f['needs'])
    o['names']=[dict(id=slug(n),name=n,**({'risky':True} if n in f['risky'] else {})) for n in f['names']]
    o['axes']=f['axes']; o['directions']=f['directions']; o['effects']=effs(f['effects'])
    if f['visible']: o['visible']=True
    rows.append('    '+J(draws(o)))
L+=[r+(',' if i<len(rows)-1 else '') for i,r in enumerate(rows)]+['  ]','}']
txt='\n'.join(L)+'\n'
for a,b in {'"UAV pengintai"':'"Drone pengintai"','"UAV bersenjata"':'"Drone bersenjata"','"Pembunuh"':'"Pemburu"'}.items(): assert a in txt,a; txt=txt.replace(a,b)
d=json.loads(txt)
open('technologies.json','w',encoding='utf-8').write(txt)
allid={t['id'] for t in d['technologies']}|{f['id'] for f in d['families']}
for t in d['technologies']+d['families']:
    for g in t.get('needs',[]):
        for n in g: assert n in allid,(t['id'],n)
        if t['id'] in g: print('self',t['id'])
print(len(txt),len(d['technologies']),len(d['families']),[f['name'] for f in d['families'] for n in f['names'] if n.get('risky')])
