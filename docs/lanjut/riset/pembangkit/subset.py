import json,re,sys
W='data/world2000/';S='data/world2000_subset/'
rd=lambda p:open(p,newline='').read()
def wr(p,s): json.loads(s); open(p,'w',newline='').write(s)
w=rd(W+'research.json').replace('\r\n','\n'); s=rd(S+'research.json').replace('\r\n','\n')
k=s.find(',\n  "tree": {')
if k>=0: s=s[:k]+'\n}\n'
i=w.index(',\n  "tree": {'); s=s.rstrip(); assert s.endswith('\n}'); s=s[:-2]+w[i:]
wr(S+'research.json',s.replace('\n','\r\n'))
open(S+'technologies.json','w',newline='').write(rd(W+'technologies.json'))
def block(n,pat,anchor_before):
    crlf='\r\n' in rd(S+n); src=rd(W+n).replace('\r\n','\n'); dst=rd(S+n).replace('\r\n','\n')
    m=re.search(pat,src,re.S); b=m.group(0)
    old=re.search(pat,dst,re.S)
    if old: dst=dst.replace(old.group(0),b)
    else:
        assert dst.count(anchor_before)==1,(n,dst.count(anchor_before)); dst=dst.replace(anchor_before,b+anchor_before)
    wr(S+n,dst.replace('\n','\r\n') if crlf else dst)
block('stocks.json',r'  \{\n    "id": "drone",.*?\n  \},\n','  {\n    "id": "hulu_ledak",\n')
block('recipes.json',r'  \{\n    "id": "drone",.*?\n  \},\n','  {\n    "id": "hulu_ledak",\n')
block('rankings.json',r'      "drone": [\d.]+,\n','      "hulu_ledak": ')
block('war.json',r'  "drones": \{.*?\n  \},\n','  "nuclear": {\n')
block('war.json',r'      "drone",\n','      "hulu_ledak"\n    ],\n    "levels"')
t=rd(S+'countries.json'); nl='\r\n' if '\r\n' in t else '\n'; out=[];cur=None
rows=[l for l in t.split(nl) if not re.match(r'^\s+"drone": ',l)]
for at,l in enumerate(rows):
    m=re.match(r'^    "id": "(\w+)"',l)
    if m: cur=m.group(1)
    if re.match(r'^\s+"drone": ',l): continue
    out.append(l)
    m=re.match(r'^(\s+)"rudal": ([\d.]+)(,?)$',l)
    if m and 'pabrik_cip' in rows[at+1]: out[-1]=l if m[3] else l+','; out.append(f'{m[1]}"drone": {round(1.6*float(m[2]),2)}{m[3]}')
wr(S+'countries.json',nl.join(out))
