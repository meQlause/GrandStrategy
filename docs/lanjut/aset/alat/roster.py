"""roster.py -> tri table for every map model, all gens, budgets"""
import json,subprocess,re,collections
R='/home/user/grandstrategy/unity/Assets/Resources/Map/Shapes'
U="mbt_gen3 ifv apc_wheeled spg mlrs sam_mobile truck_logistics recon_light infantry_squad fighter strike transport_air awacs heli_attack heli_transport uav_male frigate destroyer carrier submarine corvette_patrol amphibious_ship landing_craft army_base air_base naval_base missile_silo sam_site radar_station supply_depot field_fort missile_ballistic missile_cruise missile_hypersonic missile_sam bomber mil_drone_swarm".split()
al={}
import glob
for f in glob.glob(R+'/*.json'):
    for k in json.load(open(f)): al[k]=f.split('/')[-1]
C=[k for k,f in al.items() if (f in('civ_energy.json','civ_hubs.json','civ_industry.json','civ_traffic.json','bio_map.json','soc_sites.json')) or k in('part_wind_tower','part_wind_rotor','part_gantry_crane')]
if __name__=='__main__':
    B=[2600,900,300]
    J=[dict(name=f'{s}_{g}_{l}',shape=s,seed=7,lod=l,budget=B[l],**{'in':{'gen':g}}) for s in U+[c for c in C if not c.startswith("c_")] for g in range(7) for l in (0,1,2)]
    json.dump(J,open('jobR.json','w'))
    o=subprocess.run(['./build/out/forge',R,'jobR.json','w_mil/t'],capture_output=True,text=True).stdout
    c=dict(re.findall(r'(\S+) tris (\d+)',o));ms=[float(x) for x in re.findall(r'([\d.]+) ms',o)]
    print([l for l in o.splitlines() if 'FAIL' in l][:5]);print('ms avg',sum(ms)/len(ms),'max',sorted(ms)[-6:])
    for s in U+C:
        v=[[int(c.get(f'{s}_{g}_{l}',-1)) for l in (0,1,2)] for g in range(7)]
        w=[max(x[l] for x in v) for l in (0,1,2)]
        if w[0]>2600 or w[1]>1000 or w[2]>420: print(f'{s:20}',w,al[s])
