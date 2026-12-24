import re,json
R='/home/user/grandstrategy/docs/catalog/'
def rows(path):
    sec=None; out=[]
    for line in open(path,encoding='utf-8'):
        m=re.match(r'### (\d)\.(\d+) (.+)',line)
        if m: sec=(int(m[1]),int(m[2]),m[3].strip()); continue
        if line.startswith('## '): sec=None
        if sec and line.startswith('|') and not line.startswith('|---') :
            c=[x.strip() for x in line.strip().strip('|').split('|')]
            if c[0] in('Teknologi','Keluarga'): continue
            out.append((sec,c))
    return out
allr=rows(R+'09a-katalog-teknologi.md')+rows(R+'09b-katalog-teknologi.md')
tech=[r for r in allr if r[0][0]==3]; fam=[r for r in allr if r[0][0]==4]
if __name__=='__main__':
    last=None
    for s,c in tech:
        if s!=last: print('\n##',s[1],s[2]); last=s; n=0
        n+=1; print(n,c[0],'~',c[1][:6],end=' | ')
    last=None
    print('\nFAM',len(fam),'TECH',len(tech))
    for s,c in fam:
        if s!=last: print('\n##',s[1],s[2]); last=s
        print(c[0],len(c[3].split(';')),end=' | ')
