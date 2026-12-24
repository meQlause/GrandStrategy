from PIL import Image, ImageDraw, ImageFont
B='/home/user/grandstrategy/unity/Assets/Resources/UI/Baja/'
SPR=3.75
class Kit:
    def __init__(s,w,h,k,bg):
        s.k=k; s.im=Image.new('RGBA',(round(w*k),round(h*k)),bg); s.d=ImageDraw.Draw(s.im); s.c={}; s.clipbox=None
    def P(s,v): return round(v*s.k)
    def load(s,n):
        if n not in s.c: s.c[n]=Image.open(B+n+'.png').convert('RGBA')
        return s.c[n]
    def paste(s,im,x,y):
        x,y=int(x),int(y)
        if s.clipbox:
            a,b,c,d=s.clipbox; l=max(0,a-x);t=max(0,b-y);r=min(im.width,c-x);m=min(im.height,d-y)
            if r<=l or m<=t: return
            im=im.crop((l,t,r,m)); x+=l;y+=t
        s.im.alpha_composite(im,(max(0,x),max(0,y)),(max(0,-x),max(0,-y)))
        s.d=ImageDraw.Draw(s.im)
    def clip(s,x=None,y=0,w=0,h=0): s.clipbox=None if x is None else (s.P(x),s.P(y),s.P(x+w),s.P(y+h))
    def nine(s,n,x,y,w,h,b,scale=1,fill=True):
        im=s.load(n); b=b if isinstance(b,tuple) else (b,)*4 # kiri bawah kanan atas
        W,H=s.P(x+w)-s.P(x),s.P(y+h)-s.P(y); f=s.k/SPR*scale
        l,bt,r,t=[max(0,round(v*f)) for v in b]; out=Image.new('RGBA',(W,H))
        sx=[0,b[0],im.width-b[2],im.width]; sy=[0,b[3],im.height-b[1],im.height]; dx=[0,l,W-r,W]; dy=[0,t,H-bt,H]
        for i in range(3):
            for j in range(3):
                if i==1 and j==1 and not fill: continue
                q=(sx[i],sy[j],sx[i+1],sy[j+1]); z=(dx[i+1]-dx[i],dy[j+1]-dy[j])
                if min(q[2]-q[0],q[3]-q[1],*z)<=0: continue
                out.paste(im.crop(q).resize(z,Image.LANCZOS),(dx[i],dy[j]))
        s.paste(out,s.P(x),s.P(y))
    def img(s,n,x,y,w,h,col=None,op=1):
        im=s.load(n).resize((max(1,s.P(w)),max(1,s.P(h))),Image.LANCZOS)
        if col or op<1:
            a=im.getchannel('A').point(lambda v:int(v*op)); 
            if col: im=Image.new('RGBA',im.size,col)
            im=im.copy(); im.putalpha(a)
        s.paste(im,s.P(x),s.P(y))
    def tile(s,n,x,y,w,h,size=273):
        t=s.load(n).resize((s.P(size),)*2,Image.LANCZOS); o=Image.new('RGBA',(s.P(w),s.P(h)))
        for i in range(0,o.width,t.width):
            for j in range(0,o.height,t.height): o.paste(t,(i,j))
        s.paste(o,s.P(x),s.P(y))
    def rect(s,x,y,w,h,fill=None,line=None,lw=1,r=0,op=1):
        W,H=s.P(x+w)-s.P(x),s.P(y+h)-s.P(y)
        if W<=0 or H<=0: return
        o=Image.new('RGBA',(W,H)); d=ImageDraw.Draw(o)
        d.rounded_rectangle((0,0,W-1,H-1),s.P(r),fill=fill,outline=line,width=max(1,round(lw*s.k)) if line else 0)
        if op<1: o.putalpha(o.getchannel('A').point(lambda v:int(v*op)))
        s.paste(o,s.P(x),s.P(y))
    def grad(s,x,y,w,h,a,b,op=1):
        W,H=s.P(x+w)-s.P(x),s.P(y+h)-s.P(y); g=Image.linear_gradient('L').resize((W,H))
        o=Image.composite(Image.new('RGBA',(W,H),b),Image.new('RGBA',(W,H),a),g)
        if op<1:o.putalpha(int(255*op))
        s.paste(o,s.P(x),s.P(y))
    F={'J':'Archivo-Judul','H':'Archivo-Subjudul','5':'ArchivoNarrow-500','6':'ArchivoNarrow-600','7':'ArchivoNarrow-700'}
    def font(s,f,z):
        q=(f,z)
        if q not in s.c: s.c[q]=ImageFont.truetype(B+'Huruf/'+s.F[f]+'.ttf',round(z*s.k))
        return s.c[q]
    def tw(s,t,f,z): return s.font(f,z).getlength(t)/s.k
    def text(s,x,y,t,f='5',z=13,col='#ece8df',al='l',mw=None,op=1): # y = tengah baris
        if mw:
            if s.tw(t,f,z)>mw:
                while t and s.tw(t+'…',f,z)>mw: t=t[:-1]
                t=t.rstrip()+'…'
        w=s.tw(t,f,z); x=x-(w if al=='r' else w/2 if al=='c' else 0)
        o=Image.new('RGBA',(round(w*s.k)+8,round(z*1.7*s.k))); d=ImageDraw.Draw(o); d.text((2,o.height/2),t,font=s.font(f,z),fill=col,anchor='lm')
        if op<1:o.putalpha(o.getchannel('A').point(lambda v:int(v*op)))
        s.paste(o,round(x*s.k)-2,round(y*s.k-o.height/2)); return w
    def wrap(s,t,f,z,w,n=9):
        L=[];c=''
        for p in t.split():
            if c and s.tw(c+' '+p,f,z)>w: L.append(c);c=p
            else: c=(c+' '+p).strip()
        L.append(c)
        if len(L)>n:
            L=L[:n]
            while s.tw(L[-1]+'…',f,z)>w: L[-1]=L[-1][:-1]
            L[-1]+='…'
        return L
    def line(s,pts,col,w,op=1,dash=False):
        q=[(p[0]*s.k,p[1]*s.k) for p in pts]; wd=max(1,round(w*s.k))
        for a,b in zip(q,q[1:]):
            if a==b: continue
            x0,x1=sorted((a[0],b[0]));y0,y1=sorted((a[1],b[1]))
            segs=[(x0,y0,x1,y1)]
            if dash:
                st=3*s.k; L=max(x1-x0,y1-y0); hor=x1-x0>=y1-y0; segs=[]; p=0
                while p<L: 
                    e=min(L,p+st); segs.append((x0+p,y0,x0+e,y1) if hor else (x0,y0+p,x1,y0+e)); p+=2*st
            for g in segs:
                W,H=int(g[2]-g[0])+wd,int(g[3]-g[1])+wd
                s.paste(Image.new('RGBA',(W,H),col),g[0]-wd/2,g[1]-wd/2)
