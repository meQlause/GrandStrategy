import csv,json,sys,math
inc=json.load(open('/home/user/grandstrategy/data/world2000/growth.json'))['start']['income']
real={'idn':3.7,'vnm':5.2,'chn':7.5,'ind':5.0,'jpn':.8,'usa':1.3,'kor':3.0,'rus':3.0,'nga':2.1,'deu':1.1,'gbr':.9,'bra':1.1,'fra':.7}
gdp={'usa':17,'chn':11,'idn':.815}
for f in sys.argv[1:]:
  r=[x for x in csv.DictReader(open(f'out/{f}.c.csv'))]
  o=[]
  for y in ('2025','2050'):
    d={x['id']:x for x in r if x['year']==y}
    if not d: continue
    n=int(y)-2000
    o.append(y+' W %.0fT pop %.2fB '%(sum(float(x['usd']) for x in d.values())/1e12,sum(float(x['pop']) for x in d.values())*3e-5)+' '.join('%s %.1f%s'%(k,100*(math.log(float(d[k]['usd'])/float(d[k]['pop'])/30000/inc[k])/n),('/%.1f'%real[k]) if y=='2025' else '') for k in real if k in d)+' | usa %.1fT chn %.1fT idn %.2fT'%tuple(float(d[k]['usd'])/1e12 for k in('usa','chn','idn')))
  print(f); print('\n'.join(o))
