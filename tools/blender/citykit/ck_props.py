import zlib

import numpy as np

import ck_air
import ck_energy
import ck_industry
import ck_military
import ck_rural
import ck_hubs
import ck_network
import ck_ships
import ck_vehicles
from ck_kit import convert

CATALOG = {
    "veh_car": (lambda p, r: ck_vehicles.car(p, None, r), "path"),
    "veh_truck": (ck_vehicles.truck, "path"),
    "veh_bus": (lambda p, r: ck_vehicles.bus(p), "path"),
    "train_freight": (lambda p, r: ck_vehicles.freight_train(p, r, 8), "path"),
    "train_electric": (lambda p, r: ck_vehicles.train(p, "electric", 6), "path"),
    "train_highspeed": (lambda p, r: ck_vehicles.train(p, "highspeed", 8), "path"),
    "train_maglev": (lambda p, r: ck_vehicles.train(p, "maglev", 6), "path"),
    "pod_vactrain": (lambda p, r: ck_vehicles.vac_pod(p), "path"),
    "ship_container": (ck_ships.container_ship, "path"),
    "ship_tanker": (lambda p, r: ck_ships.tanker(p), "path"),
    "ship_bulk": (lambda p, r: ck_ships.bulk_carrier(p), "path"),
    "ship_ferry": (lambda p, r: ck_ships.ferry(p), "path"),
    "ship_fishing": (lambda p, r: ck_ships.fishing_boat(p), "path"),
    "ship_warship": (lambda p, r: ck_ships.warship(p), "path"),
    "plane_narrow": (lambda p, r: ck_air.airliner(p), "flight"),
    "plane_wide": (lambda p, r: ck_air.airliner(p, 0.042, 4, True), "flight"),
    "plane_turboprop": (lambda p, r: ck_air.turboprop(p), "flight"),
    "plane_supersonic": (lambda p, r: ck_air.delta_jet(p), "flight"),
    "air_evtol": (lambda p, r: ck_air.evtol(p), "flight"),
    "air_drone": (lambda p, r: ck_air.drone(p), "flight"),
    "net_road": (lambda p, r: ck_network.road_segment(p), "segment"),
    "net_highway": (lambda p, r: ck_network.highway_segment(p), "segment"),
    "net_rail": (lambda p, r: ck_network.rail_segment(p), "segment"),
    "net_rail_highspeed": (lambda p, r: ck_network.hsr_segment(p), "segment"),
    "net_maglev": (lambda p, r: ck_network.maglev_segment(p), "segment"),
    "net_vactrain": (lambda p, r: ck_network.vactrain_segment(p), "segment"),
    "net_bridge": (lambda p, r: ck_network.bridge_segment(p), "segment"),
    "hub_port_container": (ck_hubs.container_port, "static"),
    "hub_port_oil": (ck_hubs.oil_terminal, "static"),
    "hub_harbour_fishing": (ck_hubs.fishing_harbour, "static"),
    "hub_airport_regional": (lambda p, r: ck_hubs.airport(p, r, False), "static"),
    "hub_airport_hub": (lambda p, r: ck_hubs.airport(p, r, True), "static"),
    "part_gantry_crane": (lambda p, r: ck_hubs.gantry_crane(p), "slide"),
    "energy_coal": (ck_energy.coal_plant, "static"),
    "energy_gas": (ck_energy.gas_plant, "static"),
    "energy_nuclear": (ck_energy.nuclear_plant, "static"),
    "energy_dam": (ck_energy.dam, "static"),
    "energy_wind_farm": (ck_energy.wind_farm, "static"),
    "energy_wind_offshore": (lambda p, r: ck_energy.wind_farm(p, r, True), "static"),
    "energy_solar": (ck_energy.solar_farm, "static"),
    "energy_geothermal": (ck_energy.geothermal_plant, "static"),
    "energy_fusion": (ck_energy.fusion_plant, "static"),
    "net_hvdc": (lambda p, r: ck_energy.hvdc_line(p), "segment"),
    "part_wind_tower": (lambda p, r: ck_energy.wind_tower(p), "static"),
    "part_wind_rotor": (lambda p, r: ck_energy.wind_rotor(p), "spin"),
    "ind_factory": (ck_industry.factory, "static"),
    "ind_chip_fab": (ck_industry.chip_fab, "static"),
    "ind_refinery": (ck_industry.refinery, "static"),
    "ind_steel_mill": (ck_industry.steel_mill, "static"),
    "ind_open_pit": (ck_industry.open_pit, "static"),
    "ind_mine_shaft": (ck_industry.mine_headframe, "static"),
    "rural_paddy": (ck_rural.paddies, "static"),
    "rural_paddy_terraced": (lambda p, r: ck_rural.paddies(p, r, 0.12, True), "static"),
    "rural_farmland": (ck_rural.farmland, "static"),
    "rural_farmland_large": (lambda p, r: ck_rural.farmland(p, r, 0.2, True), "static"),
    "rural_greenhouses": (ck_rural.greenhouses, "static"),
    "rural_vertical_farm": (ck_rural.vertical_farm, "static"),
    "rural_aquaculture": (ck_rural.aquaculture, "static"),
    "rural_plantation": (ck_rural.plantation, "static"),
    "mil_tank": (lambda p, r: ck_military.tank(p), "path"),
    "mil_tank_future": (lambda p, r: ck_military.tank(p, "future"), "path"),
    "mil_artillery": (lambda p, r: ck_military.artillery(p), "path"),
    "mil_infantry": (ck_military.infantry_squad, "path"),
    "mil_sam": (lambda p, r: ck_military.sam_launcher(p), "static"),
    "mil_radar": (lambda p, r: ck_military.radar(p), "static"),
    "mil_army_base": (ck_military.army_base, "static"),
    "mil_air_base": (ck_military.air_base, "static"),
    "mil_naval_base": (ck_military.naval_base, "static"),
    "mil_silo": (ck_military.missile_silo, "static"),
    "mil_drone_swarm": (ck_military.drone_swarm, "flight"),
}


def region_catalog(cfg):
    return {f"rural_village_{name}": ((lambda reg: lambda p, r: ck_rural.village(p, r, reg))(region), "static")
            for name, region in cfg["regions"].items()}


def prop_palette(cfg):
    return convert({**cfg["palette"], **cfg["props_palette"]})


COLOR_MATS = {"asphalt": 7, "taxiway": 7, "concrete_light": 8, "quay_edge": 8, "apron": 8, "glass_dark": 9,
              "glass_light": 9}


def material_pass(part, pal):
    part.mat = np.full(len(part.v), 10.0)
    for key, mat_id in COLOR_MATS.items():
        hit = np.all(np.abs(part.col - pal[key]) < 1e-4, axis=1)
        part.mat[hit] = mat_id
    return part


def prop_assets(cfg):
    pal = prop_palette(cfg)
    pal["trains"] = cfg["trains"]
    for name, (builder, anim) in {**CATALOG, **region_catalog(cfg)}.items():
        rng = np.random.default_rng((cfg["seed"] * 31 + zlib.crc32(name.encode())) % (2 ** 32))
        yield name, material_pass(builder(pal, rng), pal), anim
