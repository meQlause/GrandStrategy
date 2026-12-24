import json,math,sys
from PIL import Image,ImageDraw,ImageFont
F='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf';O='/tmp/'
Y=['2000','2070','2250','2500']
def pic(g,out,cols,rows,title,ncol,gap=(1.16,.92),pitch=42,groups=None):
    """groups: list of (first row, col labels)"""
    im=Image.open(f'/tmp/{g}.png').convert('RGB');W,H=im.size;s=W/(ncol*gap[0]*10);n=len(rows);sp=math.sin(math.radians(pitch))
    ry=lambda r:H/2+(r-(n-1)/2)*gap[1]*10*sp*s
    cx=lambda c:W/2+(c-(ncol-1)/2)*gap[0]*10*s
    L=104;top=ry(0)-150;bot=min(H,ry(n-1)+110);T=92
    c=Image.new('RGB',(W+L,int(bot-top)+T),'#1d2124');c.paste(im.crop((0,int(top),W,int(bot))),(L,T));d=ImageDraw.Draw(c)
    f=ImageFont.truetype(F,30);d.text((18,8),title,font=f,fill='#e6c48c')
    def tag(t,x,y,size,box=False):
        f=ImageFont.truetype(F,size);w=d.textlength(t,font=f)
        if box: d.rounded_rectangle([x-w/2-8,y-4,x+w/2+8,y+size+6],6,fill='#1d2124')
        d.text((x-w/2,y),t,font=f,fill='#f2ece0')
    for r0,labs in (groups or [(0,cols)]):
        for i,t in enumerate(labs): tag(t,L+cx(i),(T-30) if r0==0 else ry(r0)-top+T-88,17,r0>0)
    for r,t in enumerate(rows): tag(t,L/2,ry(r)-top+T-14,20 if len(t)<7 else 15)
    c.save(O+out,quality=90);print(out,c.size)
