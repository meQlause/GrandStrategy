import json
P='/home/user/grandstrategy/data/world2000/research.json'
r=json.load(open(P,encoding='utf-8'))
MILR=['armada','pesawat','pertahanan_udara','rudal','drone']
def ch(id,name,targets,per,most,least=None,**k):
    o=dict(id=id,name=name,targets=targets,perPoint=per,most=most,least=most/3 if least is None else least); o['least']=round(o['least'],3); o.update(k); return o
S=dict(fromStart=True); R=dict(reversed=True)
C=[ch('pabrik','Hasil pabrik',['pabrik'],.006,.9,**S),ch('tambang','Hasil tambang',['tambang'],.014,.8,**S),ch('listrik','Produksi listrik',['pembangkit'],.008,.9,**S),ch('tani','Hasil panen',['pertanian'],.009,.9,**S),
ch('cip','Produksi cip',['pabrik_cip'],.02,1.2,**S),ch('data','Kapasitas komputasi',['pusat_data'],.02,1.2,**S),
ch('didik','Hasil anggaran sekolah',['pendidikan'],.012,.6,**S),ch('sehat','Hasil anggaran kesehatan',['kesehatan'],.012,.6,**S),ch('infra','Hasil anggaran jalan',['infrastruktur'],.015,.5,**S),
ch('mati','Angka kematian',['mortalitas'],.004,.18,**S,**R),ch('bocor','Kebocoran anggaran',['kebocoran'],.012,.5,**S,**R),ch('stabil','Stabilitas',['stabilitas'],.0015,.08,**S),ch('hidup','Taraf hidup',['standar_hidup'],.004,.35,**S),
ch('riset','Laju riset',['riset_kecepatan'],.007,.6,**S),ch('emisi','Emisi',['emisi'],.01,.75,**S,**R),ch('adaptasi','Kerugian iklim',['tahan_iklim'],.02,.7,**S,**R),ch('bangun','Laju bangun ulang',['rekonstruksi'],.04,.8,**S),ch('dagang','Modal usaha',['investasi_modal'],.004,.6,.35,**S),
ch('darat','Kekuatan darat',['taktis_darat'],.015,1.0),ch('laut','Kekuatan laut',['taktis_laut'],.02,1.0),ch('udara','Kekuatan udara',['taktis_udara'],.02,1.0),ch('tangkis','Tangkisan udara',['tangkisan'],.02,1.0),
ch('suplai','Kebutuhan pasokan',['kebutuhan_pasokan'],.012,.4,**R),ch('korban','Korban prajurit sendiri',['korban_prajurit'],.012,.5,**R),
ch('drone','Daya serang drone',['drone_serang'],.05,2.0,gates='drone'),ch('dronetahan','Drone lolos dari pengacau',['drone_tahan'],.06,1.0,.6),ch('antidrone','Penangkal drone',['drone_tangkal'],.06,2.5),
ch('intel','Peluang operasi intelijen',['intel_serang'],.012,.5),ch('kontra','Perlindungan rahasia',['intel_tahan'],.008,.5),ch('produksi','Produksi militer',MILR,.02,.6,**S),ch('amunisi','Produksi amunisi',['amunisi'],.03,.5,**S),
ch('nuklir','Daya hulu ledak',['daya_nuklir'],.05,1.5),ch('gentar','Daya gentar',['gentar'],.05,1.5),ch('rudal','Daya rudal',['daya_rudal'],.05,1.0)]
def L(line,*steps): return [dict(tech=t,line=line,tier=n,styles=s) for t,n,s in steps]
bs,cp,jh=['berat','seimbang'],['cepat','berat'],['jauh','berat']
LINES=L('transportasi',('jalan_tol',1,[]))+L('kereta_api',('jalan_tol',1,[]),('kereta_listrik',2,[]),('kereta_cepat',3,['penumpang_cepat','murah_merata']),('kereta_maglev',4,['penumpang_cepat','murah_merata']),('vactrain',5,['penumpang_cepat','kargo_berat']))\
+L('reaktor',('fisi_generasi_3',1,['besar','aman']),('tenaga_angin',1,[]),('surya_fotovoltaik',2,[]),('reaktor_modular',2,['aman','besar']),('fusi_komersial',3,['besar','aman']))\
+L('nuklir_hulu_ledak',('hulu_ledak_fisi',1,bs),('hulu_ledak_termonuklir',3,bs),('hulu_ledak_majemuk',4,jh),('luncur_hipersonik',4,cp))\
+L('rudal',('rudal_jelajah',1,jh),('rudal_jarak_menengah',2,jh),('balistik_taktis',2,cp),('rudal_antarbenua',3,jh),('rudal_hipersonik',4,cp))\
+L('pertanian',('mekanisasi_pupuk',2,['panen_besar','seimbang']),('irigasi_tetes',3,['hemat_air','tahan_kering']),('tani_presisi',3,['panen_besar','hemat_air']),('tanaman_transgenik',4,['panen_besar','tahan_kering']),('tanaman_tahan_iklim',4,['tahan_kering','panen_besar']))\
+L('kedokteran',('vaksinasi_massal',2,['layanan_luas','hemat_biaya']),('obat_generik',2,['hemat_biaya','layanan_luas']),('bedah_robotik',3,['unggul_klinis']),('pencitraan_medis',3,['unggul_klinis','layanan_luas']),('terapi_gen',4,['unggul_klinis','hemat_biaya']))\
+L('kecerdasan_buatan',('pembelajaran_mesin',1,[]),('ai_generatif',2,['aman','akselerasi']),('agen_otonom',3,['aman','akselerasi']),('agi',4,['aman','akselerasi']),('superintelijen',5,['aman','akselerasi']))
N=dict(energi=dict(energi=2,pabrik=.5),angkutan=dict(pabrik=.8,pantai=.4),komputasi=dict(kaya=1.4),telekomunikasi=dict(kaya=.8,gejolak=.6),medis=dict(kesehatan=1.6),genetika=dict(kesehatan=.6,kaya=.8),industri=dict(pabrik=1.2),pangan=dict(pangan=2),lingkungan=dict(iklim=2),konstruksi=dict(iklim=1,pabrik=.5),
darat=dict(ancaman=1.5,perang=.8),laut=dict(ancaman=.8,pantai=.8),udara=dict(ancaman=1.2,perang=.5),strategis=dict(ancaman=.8,nuklir=1.2),siber=dict(ancaman=.6,kaya=.8),antariksa=dict(kaya=1.2,nuklir=.3),ekonomi=dict(korupsi=2.5),sosial=dict(gejolak=2,pendidikan=.8),eksotis=dict(kaya=1))
r['tree']=dict(pace=dict(reference=2500,exponent=.36,horizon=18,spreadDiscount=.75,maxBank=3,minCost=.9,maxCost=20,wander=8,luck=.25,leapChance=.04,leapFactor=.35),
 future=dict(aliveShare=.9,firstYear=2100,lastYear=2495,startSpan=250,startBend=1.5,shortStep=30,longStep=80,deadChance=.04,riskyChance=.6,driftFrom=2035,drift=6),
 focus=dict(weights=[.4,1,2.5],reviewYears=8,picks=3,taste=.8,habit=.25,needs=N),channels=C,lines=LINES)
def dump(o):
    t=r.pop('tree'); s=json.dumps(r,ensure_ascii=False,indent=2); r['tree']=t; J=lambda x:json.dumps(x,ensure_ascii=False)
    b=',\n  "tree": {\n    "pace": '+J(t['pace'])+',\n    "future": '+J(t['future'])+',\n    "focus": {\n'
    f=t['focus']; b+=''.join(f'      {J(k)}: {J(f[k])},\n' for k in f if k!='needs')+'      "needs": {\n'+',\n'.join(f'        {J(k)}: {J(v)}' for k,v in f['needs'].items())+'\n      }\n    },\n'
    b+='    "channels": [\n'+',\n'.join('      '+J(x) for x in t['channels'])+'\n    ],\n    "lines": [\n'+',\n'.join('      '+J(x) for x in t['lines'])+'\n    ]\n  }\n}\n'
    return s.rstrip()[:-1].rstrip()+b
s=dump(r); json.loads(s); open(P,'w',encoding='utf-8',newline='').write(s.replace('\n','\r\n'))
