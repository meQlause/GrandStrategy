import json,csv
from build_fam import *
out='./keluar/'; import os; os.makedirs(out,exist_ok=True)
BR=[(a[0],a[1],[x.split(':') for x in a[2].split(',')]) for a,_ in D.values()]+[(EXO.split('|')[0],EXO.split('|')[1],[x.split(':') for x in EXO.split('|')[2].split(',')])]
lane_name={(b[0],l[0]):l[1] for b in BR for l in b[2]}; bname={b[0]:b[1] for b in BR}
rows=[]; seen={}
order={}
for t in sorted(tree,key=lambda t:t['year']):
    k=(t['branch'],t['lane']); order[k]=order.get(k,0)+1; t['level']=order[k]
for t in tree:
    rows.append([t['id'],t['name'],t['branch'],bname[t['branch']],t['lane'],lane_name[(t['branch'],t['lane'])],t['level'],t['year'],'tetap','','ya' if t['visible'] else 'tidak',' / '.join(d['id'] for d in t['directions'])])
for f in fams:
    for i,n in enumerate(f['names']):
        rows.append([slug(n),n,f['branch'],bname[f['branch']],f['lane'],lane_name[(f['branch'],f['lane'])],'','2100-2500','keluarga',f['id'],'ya' if f['visible'] else 'tidak',' / '.join(d['id'] for d in f['directions'])])
c=collections.Counter(r[0] for r in rows); print([x for x,n in c.items() if n>1])
with open(out+'daftar-teknologi.csv','w',newline='',encoding='utf-8') as fh:
    w=csv.writer(fh); w.writerow('id nama cabang nama_cabang lajur nama_lajur tingkat_di_lajur tahun jenis keluarga terlihat_di_peta arah_rancangan'.split()); w.writerows(rows)
print(len(rows))
