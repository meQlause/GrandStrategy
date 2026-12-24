import subprocess,re,json,collections,os,sys
os.chdir('/home/user/grandstrategy')
fs=subprocess.run(['git','ls-files','unity/Assets'],capture_output=True,text=True).stdout.split('\n'); S=set(fs); g=collections.defaultdict(list)
for f in fs:
    if f.endswith('.meta'):
        m=re.search(r'guid: (\w+)',open(f,errors='replace').read()); g[m and m.group(1)].append(f)
        b=f[:-5]
        if b not in S and not any(x.startswith(b+'/') for x in ()) and not os.path.exists(b): print('orphan meta',f) if 'Plugins/GS' not in f and 'StreamingAssets' not in f else None
    elif f and f+'.meta' not in S: print('no meta',f)
print('dup guid',[v for v in g.values() if len(v)>1]); print('metas',sum(map(len,g.values())))
for f in subprocess.run(['git','ls-files','*.json'],capture_output=True,text=True).stdout.split():
    try: json.load(open(f,encoding='utf-8-sig'))
    except Exception as e: print('bad json',f,e)
u=set(re.findall(r'"([a-z_-]+\.json)"',open('unity/Assets/Scripts/Sim/AndroidDataUnpacker.cs').read())); c=set(re.findall(r'= "([a-z_-]+\.json)"',open('src/Data/ContentFiles.cs').read()))|{'events.json'}
print('unpacker missing',c-u,'extra',u-c)
for d in ('world2000','world2000_subset'):
    have=set(os.listdir('data/'+d)); print(d,'unpacked but absent',u-have,'no meta',[f for f in have if not os.path.exists(f'unity/Assets/StreamingAssets/data_{d}/{f}.meta')])
base=sys.argv[1] if len(sys.argv)>1 else 'ef76f57'
for f in subprocess.run(['git','diff','--name-only','--diff-filter=AM',base,'--','src','tests','unity/Assets/Scripts'],capture_output=True,text=True).stdout.split():
    if not f.endswith('.cs'): continue
    L=open(f,encoding='utf-8-sig').read().splitlines()
    if len(L)>200: print('LONG FILE',f,len(L))
    for i,l in enumerate(L,1):
        if len(l)>120: print('LONG LINE',f,i,len(l))
        if re.search(r'(^|\s)//|/\*',l): print('COMMENT',f,i,l.strip()[:60])
