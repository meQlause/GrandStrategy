import json,os,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
W=os.path.expanduser('~/work/aset/');J=json.load(open(W+sys.argv[1]));out=sys.argv[2];cols=int(sys.argv[3]);labels=len(sys.argv)>4
R='/home/user/grandstrategy/unity/Assets/Resources/UI/Baja/'
cell=150 if labels else 120;h=170 if labels else 120
rows=(len(J)+cols-1)//cols;im=Image.new('RGB',(cols*cell,rows*h),'#2b2e31');d=ImageDraw.Draw(im);med=Image.open(R+'medali.png').resize((108,108),Image.LANCZOS)
f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',11) if os.path.exists('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf') else None
for i,j in enumerate(J):
    n=j['logo'][0];a=np.fromfile(W+'bin/'+j['name']+'.rgba',np.uint8).reshape(n,n,4)[::-1];l=Image.fromarray(a,'RGBA')
    x=i%cols*cell+cell//2;y=i//cols*h+58;im.paste(med,(x-54,y-54),med);l=l.resize((82,82),Image.LANCZOS);im.paste(l,(x-41,y-41),l)
    if labels:
        t=j.get('label',j['name']);wds=t.split();ln='';yy=y+58
        for w in wds+[None]:
            if w is None or d.textlength(ln+' '+w,font=f)>cell-8:
                d.text((x-d.textlength(ln,font=f)/2,yy),ln,fill='#ece8df',font=f);yy+=14;ln=w or ''
            else: ln=(ln+' '+w).strip()
im.save(out)
