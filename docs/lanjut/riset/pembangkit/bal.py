import json,collections
d=json.load(open('technologies.json')); g=collections.Counter();b=collections.Counter()
for t in d['technologies']+d['families']:
    k=len(t.get('names',[1])); n=len(t['directions'])
    for x in t['directions']:
        for e in t['effects']: g[e['channel']]+=k*e['points']*x['weights'][e['axis']]/n
        b[x['drawback']['channel']]+=k*x['drawback']['points']/n
        assert x['drawback']['channel'] not in {e['channel'] for e in t['effects']},t['id']
    assert len({x['drawback']['channel'] for x in t['directions']})==len(t['directions']),t['id']
print(sorted(((round(-b[c]/max(1,g[c]),2),c,round(g[c]),round(b[c])) for c in set(g)|set(b)),reverse=True))
