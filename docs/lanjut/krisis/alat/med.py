import csv,sys
t=sys.argv[1]; step=int(sys.argv[2]); cols=sys.argv[3].split(',') if len(sys.argv)>3 else 'stab,war,crisis,rasio_utang,cadangan_amunisi,cadangan_energi,cadangan_pangan,kapasitas_kesehatan,kepuasan_terendah,kerusakan_provinsi,suhu_global,muka_laut,tingkat_otomasi,inflasi,hubungan_terburuk'.split(',')
D={}
for r in csv.DictReader(open(__import__('os').path.expanduser('~')+f'/work/runs/{t}.csv')):
    y=int(r['year'])
    if y%step==0: D.setdefault(y,[]).append(r)
print('year '+' '.join(f'{c[:17]:>17}' for c in cols))
for y in sorted(D):
    o=[]
    for c in cols:
        v=sorted(float(r[c]) for r in D[y]); n=len(v)
        o.append('/'.join(f'{v[min(n-1,int(q*n))]:.3g}' for q in (.1,.5,.9)) if c not in('war','crisis') else f'{sum(v):.0f}/{n}')
    print(y,' '.join(f'{x:>17}' for x in o))
