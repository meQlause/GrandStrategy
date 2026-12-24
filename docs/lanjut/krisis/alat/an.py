import csv,sys,collections as C
def load(t):
    return list(csv.DictReader(open(__import__('os').path.expanduser('~')+f'/work/runs/{t}.ev.csv')))
if __name__=='__main__':
    bins=[int(x) for x in sys.argv[1].split(',')]
    for t in sys.argv[2:]:
        e=load(t); last=max(int(r['year']) for r in e)
        bb=[b for b in bins if b<=last]+[last+1]
        n=C.defaultdict(lambda:[0]*(len(bb)-1))
        for r in e:
            y=int(r['year'])
            for i in range(len(bb)-1):
                if bb[i]<=y<bb[i+1]: n[r['event']][i]+=1; n['SEMUA'][i]+=1
        print(t,'events per year'); print(' '*26+' '.join(f'{b:>6}' for b in bb[:-1]))
        for k in sorted(n): print(f'{k:26}'+' '.join(f'{v/(bb[i+1]-bb[i]):6.2f}' for i,v in enumerate(n[k])))
