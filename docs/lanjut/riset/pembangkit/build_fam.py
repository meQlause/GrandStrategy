import re,json,collections
from parse import fam
from build_tree import *
EXO='eksotis|Eksotis 2300+|fisika:Fisika baru,hayat:Kehidupan baru,langit:Antarbintang,warisan:Warisan peradaban'
F=collections.OrderedDict(); cur=None
for l in open('fam.dsl',encoding='utf-8'):
    l=l.rstrip('\n')
    if l.startswith('#'): cur=int(l[1:]); F[cur]=[]; continue
    if l.strip(): F[cur].append(l.split('|'))
fc=collections.OrderedDict()
for s,c in fam: fc.setdefault(s[1],[]).append(c)
def clean(n): return re.sub(r'\s*\([^)]*\)','',n).strip()
AUTOD={2:['+1-2','+2-1'],3:['+1-2','+2-3','+3-1']}
fams=[]
used=collections.Counter(t['name'] for t in tree)
for b,rows in F.items():
    br,lanes=(D[b][0][0],D[b][0][2]) if b in D else (EXO.split('|')[0],EXO.split('|')[2])
    ln=[x.split(':')[0] for x in lanes.split(',')]
    assert len(rows)==len(fc[b]),(b,len(rows),len(fc[b]))
    for r,c in zip(rows,fc[b]):
        assert r[0] in ln,(b,r)
        eff=[[m[1],int(m[2]),int(m[3])] for m in (re.match(r'([a-z]+)(\d)@(\d)$',e) for e in r[1].split())]
        axes=[a.strip() for a in c[1].split('·')]; assert len(axes)==3,c[1]
        nd=len(c[2].split(' / ')); ax=[e[2] for e in eff]
        # choose two axes with effects
        u=sorted(set(ax),key=ax.index); 
        dirs=[f'+{u[0]}-{u[1]}',f'+{u[1]}-{u[0]}'] if nd==2 else AUTOD[3]
        eff=fixeffects(eff,dirs)
        nm=[clean(x) for x in c[3].rstrip('.').split(';')]+[r[2]]
        dead=[clean(x) for x in c[3].split(';') if 'buntu' in x]
        out=[]
        for n in nm:
            n=n[0].upper()+n[1:]
            for extra in (' lanjut',' besar',' baru'):
                if used[n] or slug(n) in byid: n=re.sub(' lanjut$| besar$','',n)+extra
            used[n]+=1; out.append(n)
        fams.append(dict(id=famid[c[0]],name=clean(c[0]),branch=br,lane=r[0],needs=prereqs(c[4],c[0]) ,axes=axes,directions=directions(c[2],dirs),effects=eff,names=out,risky=[n for n in out if clean(n) in dead],visible=r[3]=='v'))
if __name__=='__main__':
    for b in bad: print(b)
    print(len(fams),sum(len(f['names']) for f in fams)); print([n for n,k in used.items() if k>1])
    ids=[f['id'] for f in fams]; print([x for x in ids if x in byid], [x for x,n in collections.Counter(ids).items() if n>1])
    fi={f['id']:f for f in fams}
    # cycles
    def dfs(i,st):
        for g in fi[i]['needs']:
            for n in g:
                if n.startswith('F:'):
                    k=n[2:]
                    if k in st: print('CYCLE',st,k); continue
                    dfs(k,st+[k])
    for i in ids: dfs(i,[i])
