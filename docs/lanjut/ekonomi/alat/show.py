import csv,sys
f=sys.argv[1]; st=int(sys.argv[2]) if len(sys.argv)>2 else 20
r=list(csv.DictReader(open(f))); r=[x for x in r if x.get('secess')]
ks=(sys.argv[3] if len(sys.argv)>3 else "year n out const usd usdpc pop working elderly crisis debt_ratio_med unpaid wars stab trust cap_out living col food co2 temp sea price_energi price_mineral reserve deficit aging growth_med top1share sec_ms").split()
print(' '.join(k[:7].rjust(7) for k in ks))
for x in r:
  if int(x['year'])%st==0 or x is r[-1]: print(' '.join(('%.3g'%float(x[k]) if k not in('year','sec_ms') else x[k][:7]).rjust(7) for k in ks))
