import subprocess,sys
R='/home/user/grandstrategy/'
base=sys.argv[1] if len(sys.argv)>1 else 'HEAD'
for f in subprocess.check_output(['git','diff','--name-only',base],cwd=R,text=True).split('\n'):
    if not f: continue
    try: old=subprocess.check_output(['git','show',f'{base}:{f}'],cwd=R,stderr=subprocess.DEVNULL)
    except Exception: continue
    try: new=open(R+f,'rb').read()
    except FileNotFoundError: continue
    if b'\0' in old: continue
    crlf=old.count(b'\r\n')*2>old.count(b'\n') and old.count(b'\n')>0
    fixed=new.replace(b'\r\n',b'\n'); fixed=fixed.replace(b'\n',b'\r\n') if crlf else fixed
    if fixed!=new and old.count(b'\r\n') in (0,old.count(b'\n')): open(R+f,'wb').write(fixed); print('eol',f)
