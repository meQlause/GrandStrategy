import subprocess
for f in subprocess.check_output(['git','diff','--name-only','data'],text=True).split():
    old=subprocess.check_output(['git','show','HEAD:'+f]); new=open(f,'rb').read()
    n=new.replace(b'\r\n',b'\n')
    if b'\r\n' in old: n=n.replace(b'\n',b'\r\n')
    n=n.rstrip(b'\r\n')+(b'\r\n' if old.endswith(b'\r\n') else b'\n' if old.endswith(b'\n') else b'')
    open(f,'wb').write(n)
