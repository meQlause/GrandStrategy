import csv,sys,statistics as S
f=sys.argv[1]; ys=sys.argv[2].split(',')
r=list(csv.DictReader(open(f)))
ks="debtr rev spend int aging def trust stab living col elderly corr reserve ai level growth capr unpaid".split()
for y in ys:
  a=[x for x in r if x['year']==y]
  if not a: continue
  for c in ('0','1'):
    b=[x for x in a if x['crisis']==c]
    if b: print(y,'crisis' if c=='1' else 'ok    ',len(b),'popshare %.2f'%(sum(float(x['pop']) for x in b)/sum(float(x['pop']) for x in a)),' '.join('%s %.3g'%(k,S.median(float(x[k]) for x in b)) for k in ks), 'outshare %.2f'%(sum(float(x['out']) for x in b)/sum(float(x['out']) for x in a)))
