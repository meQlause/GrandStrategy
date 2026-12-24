from nat import grid
import sys
K=['idn','usa','jpn','rus','sau','nga','deu','bra']
c=lambda s,g,n='idn',**k:dict(shape=s,gen=g,country=n,**k)
G=[0,2,4,6]
A=[]
for i,n in enumerate(['idn','usa','jpn','rus','sau','nga']): A+=[c('mbt_gen3',0,n),c('mbt_gen3',2,n),c('mbt_gen3',5,n),c('fighter',0,n,z=3),c('fighter',2,n,z=3),c('fighter',5,n,z=3),c('frigate',0,n),c('frigate',5,n)]
grid('g1',A,8,[1900,1150])
L='ifv apc_wheeled recon_light spg mlrs sam_mobile truck_logistics infantry_squad'.split()
grid('g2',[c(s,g,K[i%8]) for g in G for i,s in enumerate(L)],8,[1900,820])
R='strike bomber transport_air awacs heli_attack heli_transport uav_male mil_drone_swarm'.split()
grid('g3',[c(s,g,K[(i+2)%8],z=3) for k,g in enumerate(G) for i,s in enumerate(R)],8,[1900,900],ground='#8fa27a')
S='corvette_patrol frigate destroyer carrier amphibious_ship landing_craft submarine'.split()
grid('g4',[c(s,g,K[(i*3+1)%8]) for g in G for i,s in enumerate(S)],7,[1900,900],ground='#2f86b8',rough=.35)
C='veh_car veh_truck veh_bus train_electric train_highspeed train_maglev train_freight ship_container ship_tanker ship_ferry plane_narrow plane_wide air_evtol'.split()
def civ(s,g,**k): return dict(shape=s,gen=g,country='idn',z=3 if s.startswith(('plane','air_')) else 0,**k)
grid('g5',[civ(s,g) for g in G for s in C[:7]]+[civ(s,g) for g in G for s in C[7:]+['air_drone']],7,[1900,1750],ground='#9aa79a')
E='energy_coal energy_gas energy_nuclear energy_fusion energy_solar energy_dam energy_geothermal ind_factory ind_chip_fab ind_refinery ind_steel_mill ind_open_pit rural_greenhouses rural_vertical_farm'.split()
grid('g6',[civ(s,g) for g in [0,3,6] for s in E[:7]]+[civ(s,g) for g in [0,3,6] for s in E[7:]],7,[1900,1500],ground='#8fa27a')
H='hub_port_container hub_port_oil hub_airport_hub hub_airport_regional army_base air_base naval_base'.split()
grid('g7',[civ(s,g) for g in [0,2,4,6] for s in H],7,[1900,1000],ground='#8fa27a')
M='missile_ballistic missile_cruise missile_hypersonic missile_sam missile_silo sam_site radar_station field_fort supply_depot'.split()
grid('g8',[c(s,g,K[i%8]) for k,g in enumerate(G) for i,s in enumerate(M)],9,[1900,760])
