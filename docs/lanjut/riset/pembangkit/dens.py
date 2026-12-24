import json,sys
def layout(d,b):
    nodes=[n for n in d['nodes'] if n['Branch']==b]; L=len(d['branches'][b]['lanes']); ends=[0]*L; front=0; cell={}
    for n in nodes:
        c=max(ends[n['Lane']],front-2)
        for g in n['needs']:
            for k in g:
                if k in cell: c=max(c,cell[k][0]+1)
        cell[n['Index']]=(c,n['Lane']); ends[n['Lane']]=c+1; front=max(front,c)
    return nodes,cell,front+1
if __name__=='__main__':
    d=json.load(open(sys.argv[1])); 
    for y in map(int,sys.argv[2:]):
        out=[]
        for b,br in enumerate(d['branches']):
            nodes,cell,w=layout(d,b)
            # viewport 4 columns centred at first node with year>=y
            t=next((n for n in nodes if n['Year']>=y),None)
            if not t: out.append((br['BranchId'][:8],0)); continue
            c0=max(0,cell[t['Index']][0]-1); vis=[n for n in nodes if c0<=cell[n['Index']][0]<c0+4]
            clear=[n for n in vis if n['Year']<=y+45]
            out.append((br['BranchId'][:8],len(vis),len(clear),len(br['lanes'])))
        print(y,out)
    print([ (br['BranchId'],layout(d,b)[2],len(layout(d,b)[0])) for b,br in enumerate(d['branches'])])
