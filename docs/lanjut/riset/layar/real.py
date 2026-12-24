import json,sys,os
from kit import Kit
D=json.load(open('/root/work/tree/technologies.json'))
CREAM,MUTED,GOLD,BR,GOOD,BAD,BLUE='#ece8df','#b3b2ad','#e6c48c','#c49c60','#8fcf7a','#f08a72','#4f93d6'
ICON=dict(energi='energi',angkutan='kargo',komputasi='cip',telekomunikasi='propaganda',medis='kesehatan',genetika='benih',industri='barang_industri',pangan='pangan',lingkungan='iklim',konstruksi='rumah',darat='darat',laut='armada',udara='pesawat',strategis='nuklir',siber='intelijen',antariksa='dunia',ekonomi='ekonomi',sosial='pendidikan',eksotis='riset')
LIC={'energi/nuklir':'nuklir','energi/jaringan':'energi','energi/terbarukan':'iklim','komputasi/ai':'program_ai','udara/rudal':'rudal','udara/pertahanan':'pertahanan','udara/drone':'sasaran','udara/pertahanan_udara':'pertahanan','udara/angkut':'kargo'}
CH=dict(tani=('Hasil panen',.6),tambang=('Hasil tambang',.6),listrik=('Produksi listrik',.6),pabrik=('Hasil pabrik',.4),cip=('Produksi cip',1.2),data=('Kapasitas komputasi',1.2),didik=('Hasil anggaran sekolah',1.5),sehat=('Hasil anggaran kesehatan',1.5),infra=('Hasil anggaran jalan',1.5),mati=('Kematian',-.6),bocor=('Kebocoran anggaran',-1.2),stabil=('Stabilitas',.3),hidup=('Taraf hidup',.5),riset=('Laju riset',.7),emisi=('Emisi',-1),adaptasi=('Tahan iklim',1.5),bangun=('Laju bangun ulang',2),dagang=('Nilai dagang',.8),darat=('Kekuatan darat',2),laut=('Kekuatan laut',2.5),udara=('Kekuatan udara',2.5),tangkis=('Tangkisan udara',2.5),suplai=('Kebutuhan pasokan',-1.5),korban=('Korban prajurit sendiri',-2),drone=('Daya serang drone',4),antidrone=('Penangkal drone',5),dronetahan=('Drone lolos dari pengacau',4),intel=('Peluang operasi intel',1.5),kontra=('Kebal operasi intel',1.5),produksi=('Produksi militer',2),gentar=('Daya gentar',4),nuklir=('Daya hulu ledak',6),amunisi=('Produksi amunisi',2),rudal=('Daya rudal',4))
def fmt(x): return ('+' if x>0 else '−')+(f'{abs(x):.1f}'.replace('.',',').replace(',0',''))+'%'
def rnd(s):
    h=2166136261
    for c in s.encode(): h=((h^c)*16777619)&0xffffffff
    h^=h>>15; h=h*2246822519&0xffffffff; h^=h>>13
    return h%1000/1000
def world():
    T=[dict(t) for t in D['technologies']]; byf={}
    for f in D['families']:
        if rnd('hidup'+f['id'])<.17: byf[f['id']]=None; continue
        st=2300+rnd('m'+f['id'])*60 if f['branch']=='eksotis' else 2100+rnd('mulai'+f['id'])*150
        ns=sorted(f['names'],key=lambda a:rnd(a['id'])); byf[f['id']]=ns[0]['id']; prev=None
        for i,n in enumerate(ns):
            T.append(dict(id=n['id'],name=n['name'],branch=f['branch'],lane=f['lane'],year=round(min(2495,st+i*(30+60*rnd('j'+n['id'])))),needs=[[prev]] if prev else f.get('needs',[]),axes=f['axes'],directions=f['directions'],effects=f['effects'],gen=1)); prev=n['id']
    for t in T:
        g=[[byf.get(n,n) for n in a] for a in t.get('needs',[])]; t['needs']=[[n for n in a if n] for a in g]; t['needs']=[a for a in t['needs'] if a]
    return T
def board(path):
    global D
    B=json.load(open(path)); st=json.load(open('/home/user/grandstrategy/data/world2000/technologies.json'))
    raw={b['id']:b for b in st['branches']}; bs=B['branches']
    D=dict(branches=[dict(id=b['BranchId'],name=b['Name'],short=b['ShortName'],lanes=[dict(id=l['id'],name=l['name']) for l in raw[b['BranchId']]['lanes']]) for b in bs])
    ids=[n['id'] for n in B['nodes']]; T=[]
    for n in B['nodes']:
        b=bs[n['Branch']]; S=n['status']
        T.append(dict(id=n['id'],name=n['Name'],branch=b['BranchId'],lane=raw[b['BranchId']]['lanes'][n['Lane']]['id'],year=n['Year'],needs=[[ids[k] for k in g] for g in n['needs']],done=S in('Known','DeadEnd'),open=S in('Open','Active'),now=S=='Active',p=n['progress'],fog=S=='Fogged',designs=n['designs'],design=n['design'],left=n['left'],dead=S=='DeadEnd'))
    return T,{b['BranchId']:b['focus'] for b in bs},B['year']
def screen(out,path,W=880,H=406,k=2400/880,br='udara',pick=None,mode='pohon',goal=None,arah=0,at=None,frac=.5,EM=None):
    global D
    T,EM0,yr=board(path); EM0.update(EM or {}); em=lambda b:EM0[b]; EN=['Rendah','Normal','Utama']; year=int(yr); lag={}
    by={t['id']:t for t in T}; cur={t['branch']:t for t in T if t['now']}
    if at=='kini': at=cur[br]['id']
    if pick=='kini': pick=cur[br]['id']
    near=lambda t: not t['fog']
    icon=lambda t: LIC.get(t['branch']+'/'+t['lane'],ICON[t['branch']])
    K=Kit(W,H,k,'#0a5aa8'); wide=W>1000; bot=56 if wide else 52
    x0,y0,ww,wh=(12,70,W-24,H-bot-82) if wide else (0,0,W,H-bot)
    if wide:
        K.grad(0,0,W,H,'#0b5fb0','#0a4f98'); K.tile('bahan_baja',0,0,W,56); K.rect(0,53,W,3,'#b98a48'); K.text(100,28,'Indonesia','J',19)
    K.tile('bahan_baja',x0,y0,ww,wh); K.img('kilau_panel',x0,y0,ww,120)
    medal=lambda x,y,s,i,c=BR,op=1: (K.img('medali',x,y,s,s,op=op),K.img('Ikon/'+i,x+s*.22,y+s*.22,s*.56,s*.56,c,op))
    def notch(x,y,n,s=1,w=26,h=16):
        for i in range(3): K.nine('takik_isi' if i<=n else 'takik_kosong',x+i*(w+2),y,w,h,(28,0,28,0),.7)
    # kepala
    medal(x0+12,y0+7,36,'riset'); a=K.text(x0+54,y0+25,'Pohon riset','J',17)
    bx=x0+54+a+14; K.nine('tombol_tekan' if mode=='semua' else 'tombol',bx,y0+9,112,33,24); K.text(bx+56,y0+25,'Semua cabang','7',13.5,GOLD if mode=='semua' else CREAM,'c')
    B0=[b for b in D['branches'] if b['id']!='eksotis' or year>2290]; bb=next(b for b in D['branches'] if b['id']==br)
    hx=bx+128
    if mode=='pohon':
        K.img('Ikon/'+ICON[br],hx,y0+15,20,20,GOLD); a=K.text(hx+27,y0+25,bb['name'],'H',15,GOLD); hx+=27+a+18
        a=K.text(hx,y0+25,'Fokus','5',13.5,MUTED); notch(hx+a+8,y0+16,em(br),w=32,h=19); K.text(hx+a+118,y0+25,EN[em(br)],'7',13.5)
    else: K.text(hx,y0+25,'Peneliti tetap sama banyak, takik hanya membagi waktu mereka.','5',13.5,MUTED)
    K.img('Ikon/tutup',x0+ww-34,y0+16,18,18,'#ffffff')
    K.rect(x0+6,y0+47,ww-12,2,'#b98a48')
    ty=y0+52; bh=wh-52-9
    if mode=='pohon':
        rw=176 if wide else 150; dw=(306 if wide else 262) if pick else 0; rh=33 if wide else 35
        n=int(bh//rh); idx=[b['id'] for b in B0].index(br); off=max(0,min(len(B0)-n,idx-n//2))
        K.clip(x0+8,ty,rw,bh)
        for i,b in enumerate(B0[off:off+n+1]):
            A=[t for t in T if t['branch']==b['id']]; d=sum(t['done'] for t in A)/len(A); y=ty+i*rh; on=b['id']==br
            if on: K.rect(x0+8,y,rw,rh,'#4a3d28')
            K.img('Ikon/'+ICON[b['id']],x0+15,y+7,18,18,GOLD if em(b['id'])==2 else '#7d6a4b' if em(b['id'])==0 else BR)
            K.text(x0+40,y+13,b['short'],'6',13.5,'#ffffff' if on else CREAM,mw=rw-56)
            if em(b['id'])==2: K.img('panah_naik',x0+rw-7,y+9,9,9,GOLD)
            K.rect(x0+40,y+rh-9,rw-42,3,'#0b0d0e'); K.rect(x0+40,y+rh-9,(rw-42)*d,3,BR)
            K.rect(x0+8,y+rh-1,rw,1,'#0b0d0e',op=.6)
        K.clip(); K.rect(x0+rw+10,ty-3,1,bh+4,'#0b0d0e'); K.rect(x0+rw+11,ty-3,1,bh+4,'#45494c')
        cx=x0+rw+12; cw=ww-(cx-x0)-10-(dw+4 if dw else 0); L=sorted([t for t in T if t['branch']==br],key=lambda t:0); lanes=[l['id'] for l in bb['lanes']]
        pos={};last={};top=0
        for t in L:
            c=max(last.get(t['lane'],-1)+1,top-2)
            for g in t['needs']:
                for m in g:
                    if m in pos: c=max(c,pos[m][0]+1)
            top=max(top,c); pos[t['id']]=(c,lanes.index(t['lane'])); last[t['lane']]=c
        rr=min(130 if wide else 66,bh/len(lanes)); nw,nh=138,38;  sx=nw+24; scroll=(pos[at][0]*sx-(cw-nw)*frac if at else 0); scroll=max(0,min(scroll,max(p[0] for p in pos.values())*sx+nw+16-cw)); X=lambda c:cx+8-scroll+c*sx; Y=lambda r:ty+r*rr+(rr-nh-15)/2+15
        K.clip(cx,ty-2,cw,bh+2)
        for t in L:
            c,r=pos[t['id']]; x,y=X(c),Y(r)
            for g in t['needs']:
                for m in g:
                    if m in pos:
                        a=pos[m]; col=BR if t['done'] else '#b98a48' if by[m]['done'] else '#55595c'; mx=x-12
                        K.line([(X(a[0])+nw,Y(a[1])+nh/2),(mx,Y(a[1])+nh/2),(mx,y+nh/2),(x,y+nh/2)],col,1.8 if by[m]['done'] else 1.2,dash=not near(t))
        for i,l in enumerate(bb['lanes']):
            w=K.tw(l['name'],'6',12.5); K.text(cx+8,Y(i)-8,l['name'],'6',12.5,'#a3a19b')
        for t in L:
            c,r=pos[t['id']]; x,y=X(c),Y(r)
            if x>cx+cw or x+nw<cx: continue
            fog=not near(t); st='done' if t['done'] else 'now' if t['now'] else 'open' if t['open'] else 'fog' if fog else 'lock'
            ln,a,b,op=dict(done=(BR,'#54462c','#352a19',1),now=(BLUE,'#24405a','#192836',1),open=('#a08a62','#2a2d2f','#1d2022',1),lock=('#4a4e51','#212427','#1a1d1f',.75),fog=('#3a3e41','#1b1e20','#17191b',.6))[st]
            K.grad(x,y,nw,nh,a,b); K.rect(x,y,nw,nh,None,ln,1.6 if st=='now' else 1.1)
            K.img('medali',x+4,y+4,30,30,op=op)
            if fog: K.text(x+19,y+19,'?','J',14,MUTED,'c',op=.8)
            else: K.img('Ikon/'+icon(t),x+11,y+11,16,16,'#ffe2a8' if st=='done' else '#a9d2ff' if st=='now' else BR,.6 if st=='lock' else 1)
            LL=K.wrap('Belum terbayang' if fog else t['name'],'6',12.5,nw-44,2)
            for i,z in enumerate(LL): K.text(x+39,y+nh/2+(i-(len(LL)-1)/2)*13.5,z,'6',12.5,'#f8ead0' if st=='done' else CREAM if st in('now','open') else MUTED,op=1 if st!='fog' else .6)
            if st=='now': K.rect(x+1.5,y+nh-5,nw-3,3.5,'#0b0d0e'); K.rect(x+1.5,y+nh-5,(nw-3)*t['p'],3.5,BLUE)
            if t['id']==goal: K.img('permata_isi',x+nw-9,y-7,16,16)
            if t['id']==pick: K.rect(x-3,y-3,nw+6,nh+6,None,'#ffe2a8',2,2)
        K.clip()
        if pick:
            t=by[pick]; px=x0+ww-10-dw; K.nine('ceruk',px,ty-1,dw,bh+3,52,.55); ix=px+11; iw=dw-22; y=ty+8
            medal(ix-2,y,42,icon(t),'#ffe2a8'); K.text(ix+47,y+13,t['name'],'H',15.5,GOLD,mw=iw-46)
            K.text(ix+47,y+31,'Sudah dikuasai' if t['done'] else f"Sedang diteliti, {round(t['p']*100)}%" if t['now'] else 'Siap diteliti' if t['open'] else 'Terkunci','5',13,MUTED); y+=48
            if t['needs']:
                x=ix
                a=K.text(x,y+8,'Butuh','5',12.5,MUTED); x+=a+6
                for g in t['needs']:
                    for i,m in enumerate(g):
                        q=by[m]; nm=q['name']; w=min(K.tw(nm,'6',12.5)+14,iw-40)
                        if i: x+=K.text(x,y+8,'atau','5',12.5,MUTED)+5
                        if x+w>ix+iw: x=ix; y+=20
                        K.rect(x,y,w,17,'#2b2e31','#b98a48' if q['done'] else '#55595c',1,2); K.text(x+7,y+8.5,nm,'6',12.5,GOLD if q['done'] else MUTED,mw=w-10); x+=w+5
                y+=23
            K.text(ix,y+7,'Pilih rancangan' if not t['done'] else 'Rancangan terpasang','6',12.5,MUTED); y+=17
            for i,dd in enumerate(t['designs']):
                if t['done'] and i!=t['design']: continue
                on=i==t['design'] if t['done'] else i==arah
                g=dd['gains']; hh=21+len(g)*14.5+15+4
                K.rect(ix-1,y,iw+2,hh,'#4a3d28' if on else '#24272a',BR if on else '#45494c',1.2,2); K.text(ix+7,y+11,dd['Name'],'7',14); K.img('permata_isi' if on else 'permata_kosong',ix+iw-20,y+3,15,15)
                yy=y+28
                for q in g: K.text(ix+7,yy,q['Name'],'5',13); K.text(ix+iw-7,yy,fmt(q['Change']*100),'7',13.5,GOOD if q['IsGood'] else BAD,'r'); yy+=14.5
                z=dd['Gain']+', tetapi '+dd['Loss']; z=z[0].upper()+z[1:]; sz=12
                while K.tw(z,'5',sz)>iw-14 and sz>8: sz-=.5
                K.text(ix+7,yy+1,z,'5',sz,MUTED); y+=hh+4
            by_=ty+bh-36
            if not t['done'] and y<=by_+4: K.nine('tombol_utama',ix-1,by_,iw+2,32,24); K.text(ix+iw/2,by_+15.5,'Jadikan tujuan','7',14,'#ffffff','c')
            elif not t['done']: print(out,'panel penuh',y-by_)
    else:
        cols=3; cw=(ww-28)/cols; rows=-(-len(B0)//cols); rh=min(84 if wide else 60,bh/rows)
        for i,b in enumerate(B0):
            c=cur.get(b['id']); x=x0+14+(i//rows)*cw; y=ty+(i%rows)*rh; medal(x,y+(rh-36)/2-2,36,ICON[b['id']],GOLD if em(b['id'])==2 else BR); m=y+rh/2-2; w=cw-16
            K.text(x+44,m-13,b['name'],'7',14.5); LL=K.wrap(c['name'] if c else 'Menunggu cabang lain','5',12,w-44-92,2); [K.text(x+44,m+(4 if len(LL)==1 else -.5)+i2*11.5,z,'5',12 if len(LL)==1 else 11.5,MUTED) for i2,z in enumerate(LL)]
            K.rect(x+44,m+18,w-44-92,3.5,'#0b0d0e'); 
            if c: K.rect(x+44,m+18,(w-136)*c['p'],3.5,BLUE)
            notch(x+w-84,m-14,em(b['id']),w=26,h=18); K.text(x+w-43,m+13,EN[em(b['id'])],'6',13,GOLD if em(b['id'])==2 else MUTED,'c')
            if (i+1)%rows: K.rect(x,y+rh-2,w,1,'#0b0d0e',op=.6); K.rect(x,y+rh-1,w,1,'#ffffff',op=.07)
    K.nine('bingkai_jendela',x0-7,y0-7,ww+14,wh+14,120,1,False)
    # bilah bawah
    K.tile('bahan_baja',0,H-bot,W,bot); K.rect(0,H-bot,W,3,'#b98a48'); x=8; cy=H-bot/2+1
    for nm in ['negara','ekonomi','militer','riset','dunia']:
        w=K.tw(nm.capitalize(),'H',14)+48
        if nm=='riset': K.rect(x,H-bot+3,w,bot-3,'#4a3d28'); K.rect(x,H-bot+3,w,2,GOLD)
        medal(x+5,cy-16,32,nm,GOLD if nm=='riset' else BR); K.text(x+42,cy,nm.capitalize(),'H',14,GOLD if nm=='riset' else CREAM); x+=w+(18 if wide else 4)
    K.text(W-16,cy-8,str(year),'H',16,al='r'); K.text(W-16,cy+10,'12 Maret','5',13,MUTED,'r')
    K.im.convert('RGB').save(out,quality=92)
