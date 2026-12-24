import json,os
W='@HOME@/work/aset/'
T=['#c0392b','#2c6fbb','#d9a520','#2e8b57','#7b3fa0','#e07b28','#1f9aa8','#b03a6a']
def grid(name,cells,cols,res,pitch=42,yaw=-38,ground='#93a266',samples=8,gap=(1.16,.92),rough=.95,aspect=None):
    """cells: list of dict(shape,gen,country?,pal?,z?,fit?,in?,float?) placed row by row; None = empty"""
    J=[];I=[]
    for n,c in enumerate(cells):
        if not c: continue
        r,q=divmod(n,cols);b=f'{name}_{n}'
        j=dict(name=b,shape=c['shape'],seed=c.get('seed',7),budget=c.get('budget',2600),**{'in':dict(c.get('in',{}),gen=c['gen'])})
        if c.get('country'): j['country']=c['country']
        J.append(j);I.append(dict(bin=b,pos=[q*gap[0]*10,-r*gap[1]*10,c.get('z',0)],rot=[0,0,c.get('yaw',yaw)],pal='own' if c.get('country') else c.get('pal','civ'),team=c.get('team',T[r%8]),fit=c.get('fit',9.6),tall=c.get('tall',1),float=c.get('float',0)))
    json.dump(J,open(W+f'{name}.jobs.json','w'));rows=(len(cells)+cols-1)//cols
    cx=(cols-1)*gap[0]*5;cy=-(rows-1)*gap[1]*5
    json.dump(dict(res=res,out=f'/tmp/{name}.png',samples=samples,items=I,cam={'pitch':pitch,'at':[cx,cy,1.5],'ortho':cols*gap[0]*10,'dist':300},ground=ground,groundRough=rough),open(W+f'{name}.json','w'))
