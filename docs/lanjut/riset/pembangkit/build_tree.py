import re,json,difflib,collections,sys
from check import D,cat
from parse import fam
CLEAN=lambda s: re.sub(r'\s*\((?:AI sempit, level 1|level \d[^)]*|aditif|otomatis penuh|senolitik dan peremajaan|biomanufaktur|jaringan tahan jeda|loyal wingman|kota mandiri bertingkat|MIRV|vactrain|eVTOL)\)','',s).strip()
def short(n):
    m={'Tabung hampa':'Kereta tabung hampa','Pembelajaran mesin dan data besar':'Pembelajaran mesin','Pasangan tak berawak':'Pendamping nirawak','Cetak 3D':'Cetak 3D','Kota terapung dan pesisir adaptif':'Kota terapung','Terowongan dan jembatan bentang sangat panjang':'Jembatan dan terowongan raksasa'}
    return m.get(n,n)
names={}   # clean catalogue name -> id
recs=collections.OrderedDict()
for b,(a,rs) in D.items():
    for r,c in zip(rs,cat[b]):
        names[CLEAN(c[0])]=r[0]
        recs[r[0]]=dict(row=r,cat=c,branch=a[0])
ALIAS={'Penyeimbang atmosfer':'F:atmosfer_terraforming_dasar','Propulsi fusi':'F:propulsi_lanjut','Energi dari antimateri':'F:energi_antimateri_eksotis','Stasiun orbital besar':'stasiun_orbital','Vaksin mRNA':'vaksin_mrna','Biosekuriti':'biosekuriti','AI generatif':'ai_generatif','Agen otonom':'agen_otonom','Tank generasi 3':'tank_generasi_3','Genomik':'genomik','Material komposit':'serat_karbon','Fisi generasi IV':'fisi_generasi_4','Manufaktur aditif logam':'aditif_logam','Cetak 3D':'cetak_3d','Fusi komersial':'fusi_komersial','Kimia dan material maju':'kimia_maju','Arkologi':'arkologi','Kota terapung':'kota_terapung','Pengeditan germline':'sunting_embrio','Perpanjangan hidup':'perpanjangan_hidup','AGI':'agi','Superintelijen':'superintelijen','Pabrik lampu mati':'pabrik_lampu_mati','Material cerdas':'material_cerdas','Pabrik sel':'pabrik_sel','Internet antarplanet':'internet_antarplanet','Realitas campuran':'realitas_campuran','Jaringan 5G':'jaringan_5g','Jaringan 6G':'jaringan_6g','Kendaraan otonom':'kendaraan_otonom','Wearable':'perangkat_sandang','Kapal siluman':'kapal_siluman','Armada otonom':'armada_otonom','Sensor dasar laut':'sensor_dasar_laut','Ranjau laut':'ranjau_laut','Kawanan darat':'kawanan_darat','Prostetik cerdas':'prostetik_cerdas','Penyimpanan jangka panjang':'penyimpanan_panjang','Pemantauan iklim':'pemantauan_iklim','Modifikasi cuaca':'modifikasi_cuaca','Daur ulang plastik':'daur_ulang_plastik','Platform sosial':'media_sosial','Kembaran digital':'kembaran_digital','Terapi gen':'terapi_gen','Sel buatan':'sel_buatan','Pembersihan puing':'pembersihan_orbit','Pertahanan rudal berlapis luar angkasa':'perisai_orbit','Roket guna ulang':'roket_guna_ulang','Pangkalan Mars':'pangkalan_mars','Pangkalan Bulan':'pangkalan_bulan','Identitas digital nasional':'identitas_digital','Pesawat hipersonik sipil':'hipersonik_sipil','Bangunan tahan banjir dan iklim ekstrem':'bangunan_tahan_iklim','E-government':'pemerintahan_elektronik','Pertanian vertikal':'tani_vertikal','Misi Mars':'misi_mars','Restorasi ekosistem dan hutan':'restorasi_hutan','Komputasi kuantum terukur':'kuantum_terukur','Agen otonom dan robotika cerdas':'agen_otonom','Manajemen beban':'kendaraan_ke_jaringan','Deepfake dan deteksi':'deteksi_deepfake'}
famid={}
def slug(s):
    s=re.sub(r'\([^)]*\)','',s).lower().replace('-','_'); s=re.sub(r'[^a-z0-9_ ]','',s); 
    w=[x for x in s.split() if x not in('dan','dari','yang','untuk')]
    return '_'.join(w)
for s,c in fam: famid[c[0]]=slug(c[0])
famid['Material cerdas']='material_cerdas_lanjut'; famid['Pangan sintetis']='pangan_sintetis_lanjut'
bad=[]
def find(token,who):
    t=token.replace('‡','').strip(); t=re.sub(r'\s*\((?:Energi|Industri|Komputasi|Telekomunikasi|Transportasi|Kedokteran|Genetika|Luar angkasa|Air|Pertanian|Konstruksi|Militer udara|Militer laut|Militer darat|Siber|Ekonomi|Sosial|Eksotis|level 5)\)','',t).strip().rstrip('.')
    t2=CLEAN(t)
    if t2 in names: return names[t2]
    if t2 in famid: return 'F:'+famid[t2]
    if t2 in ALIAS: return ALIAS[t2]
    m=difflib.get_close_matches(t2,list(names)+list(famid),1,0.72)
    if m: 
        r=names.get(m[0]) or 'F:'+famid[m[0]]; bad.append((who,'~',t2,'->',m[0])); return r
    pre=[n for n in list(names)+list(famid) if n.lower().startswith(t2.lower())]
    if pre: return names.get(pre[0]) or 'F:'+famid[pre[0]]
    bad.append((who,'MISSING',t2)); return None
def prereqs(cell,who):
    cell=cell.strip()
    if cell in('–','-',''): return []
    out=[]
    for part in re.split(r'[,;]\s*(?![^()]*\))',cell):
        alts=[find(x,who) for x in part.split(' atau ')]
        alts=[x for x in alts if x]
        if alts: out.append(alts)
    return out
def fixeffects(eff,dirs):
    need=sorted({int(d[1]) for d in dirs}|{int(d[3]) for d in dirs})
    have=collections.Counter(e[2] for e in eff)
    for ax in need:
        if ax in have: continue
        spare=[e for e in eff if e[2] not in need] or [e for e in eff if have[e[2]]>1]
        if spare: spare[-1][2]=ax; have=collections.Counter(e[2] for e in eff)
        else: eff.append([eff[0][0],1,ax]); have[ax]+=1
    return eff
def directions(cell,dirs):
    out=[]
    for t,d in zip(cell.split(' / '),dirs):
        m=re.match(r'(.+?) \((.+)\)$',t.strip()); n,body=(m[1],m[2]) if m else (t,'')
        g,_,l=body.partition(';')
        w=[1,1,1]; w[int(d[1])-1]=1.4; w[int(d[3])-1]=0.65
        out.append(dict(id=slug(n)[:32],name=n,gain=g.strip(),loss=l.strip(),weights=w))
    return out
tree=[]
for i,(tid,x) in enumerate(recs.items()):
    r,c=x['row'],x['cat']
    dirs=r[5].split(',')
    eff=[[m[1],int(m[2]),int(m[3])] for m in (re.match(r'([a-z]+)(\d)@(\d)$',e) for e in r[4].split())]
    eff=fixeffects(eff,dirs)
    tree.append(dict(id=tid,name=short(CLEAN(c[0])),branch=x['branch'],lane=r[1],year=int(r[2]),start=r[3],needs=prereqs(c[2],tid),axes=[a.strip() for a in c[3].split('·')],directions=directions(c[4],dirs),effects=eff,text=c[5],visible=r[6]=='v'))
byid={t['id']:t for t in tree}
byid['perlindungan_prajurit']['needs']=[['infanteri_modern'],['serat_karbon']]
byid['hulu_ledak_fisi']['needs']=[['pengayaan_uranium']]
byid['habitat_tertutup']['needs']=[['stasiun_orbital'],['tani_vertikal']]

if __name__=='__main__':
    for b in bad: print(b)
    for t in tree:
        for g in t['needs']:
            for n in g:
                if n.startswith('F:'): print('FAMREF',t['id'],n); continue
                if min(byid[z]['year'] for z in g)>t['year']: print('ORDER',t['id'],t['year'],n,byid[n]['year'])
    # lane chain info
    L=collections.defaultdict(list)
    for t in tree: L[(t['branch'],t['lane'])].append(t)
    print({k:len(v) for k,v in L.items()})
