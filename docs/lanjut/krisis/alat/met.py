import csv,sys
# quantiles across countries of each event metric for given years
t=sys.argv[1]; yrs=sys.argv[2].split(','); R=[r for r in csv.DictReader(open(__import__('os').path.expanduser('~')+f'/work/runs/{t}.csv')) if r['year'] in yrs]
cols=[c for c in R[0] if c not in('year','id','pop','edu','output','usd')]
for c in cols:
    print(c)
    for y in yrs:
        v=sorted(float(r[c]) for r in R if r['year']==y)
        n=len(v)
        if n: print('   ',y,' '.join(f'{v[min(n-1,int(q*n))]:9.4g}' for q in (0,.02,.05,.1,.25,.5,.75,.9,.95,.98,.999)))
