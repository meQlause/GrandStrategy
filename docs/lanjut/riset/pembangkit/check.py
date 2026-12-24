import re,collections
from parse import tech
D=collections.OrderedDict(); cur=None
for l in open('tech.dsl',encoding='utf-8'):
    l=l.rstrip('\n')
    if l.startswith('#'):
        num,rest=l[1:].split(' ',1); cur=int(num); a=rest.split('|'); D[cur]=(a,[]); continue
    if l.strip(): D[cur][1].append(l.split('|'))
cat=collections.OrderedDict()
for s,c in tech: cat.setdefault(s[1],[]).append(c)
ids=[r[0] for a,rs in D.values() for r in rs]
if __name__=='__main__':
    dup=[x for x,n in collections.Counter(ids).items() if n>1]; print('dup',dup,len(ids))
    ch=collections.Counter(); chl=collections.Counter()
    for b,(a,rs) in D.items():
        lanes=[x.split(':')[0] for x in a[2].split(',')]
        assert len(rs)==len(cat[b]),(b,len(rs),len(cat[b]))
        for r,c in zip(rs,cat[b]):
            assert len(r)==7,r
            assert r[1] in lanes,r
            nd=len(c[4].split(' / ')); 
            if len(r[5].split(','))!=nd: print('DIRS',r[0],nd,c[4])
            axn=len(c[3].split('·')); assert axn==3,(c[0],c[3])
            eff=[re.match(r'([a-z]+)(\d)@(\d)$',e) for e in r[4].split()]
            assert all(eff),r
            for e in eff: ch[e[1]]+=int(e[2])
            ax={e[3] for e in eff}
            for d in r[5].split(','):
                m=re.match(r'\+(\d)-(\d)$',d); assert m,r
            # non dominated: each direction must gain and lose something
            for d in r[5].split(','):
                if not(d[1] in ax and d[3] in ax): print('NOEFFECT',r[0],r[4],d)
            dec=int(c[1][:4]); 
            if dec>2000 and not dec<=int(r[2])<dec+10: print('YEAR',r[0],c[1],r[2])
    print(ch)
