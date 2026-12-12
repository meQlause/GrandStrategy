import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from preview_citykit import render_sheet, script_args

SHEETS = {
    "vehicles": ([("veh_car", (0, -0.03)), ("veh_truck", (0.02, -0.03)), ("veh_bus", (0.04, -0.03)),
                  ("train_freight", (0.05, 0.0)), ("train_electric", (0.05, 0.015)), ("train_highspeed", (0.07, 0.03)),
                  ("train_maglev", (0.05, 0.045)), ("pod_vactrain", (-0.03, -0.03))],
                 {"target": (0.0, 0.01, 0.0), "distance": 0.22, "pitch": 40, "yaw": 20, "lens": 50}),
    "ships": ([("ship_container", (0, 0)), ("ship_tanker", (0, 0.03)), ("ship_bulk", (0, 0.06)), ("ship_ferry", (0.08, 0.0)),
               ("ship_fishing", (0.08, 0.03)), ("ship_warship", (0.08, 0.06))],
              {"target": (0.04, 0.03, 0.0), "distance": 0.28, "pitch": 42, "yaw": 15, "lens": 50}),
    "planes": ([("plane_narrow", (0, 0)), ("plane_wide", (0.06, 0)), ("plane_turboprop", (0, 0.045)),
                ("plane_supersonic", (0.06, 0.05)), ("air_evtol", (0.11, 0.0)), ("air_drone", (0.11, 0.03))],
               {"target": (0.05, 0.025, 0.0), "distance": 0.26, "pitch": 48, "yaw": 15, "lens": 50}),
    "networks": ([("net_road", (0, -0.06)), ("net_highway", (0, -0.04)), ("net_rail", (0, -0.015)),
                  ("net_rail_highspeed", (0, 0.0)), ("net_maglev", (0, 0.018)), ("net_vactrain", (0, 0.036)),
                  ("net_bridge", (0, 0.058))],
                 {"target": (0.0, 0.0, 0.0), "distance": 0.24, "pitch": 40, "yaw": 25, "lens": 50}),
    "port_container": ([("hub_port_container", (0, 0))],
                       {"target": (0.0, 0.02, 0.0), "distance": 0.55, "pitch": 45, "yaw": 20, "lens": 50}),
    "port_oil_fishing": ([("hub_port_oil", (-0.1, 0)), ("hub_harbour_fishing", (0.1, 0))],
                         {"target": (0.0, 0.02, 0.0), "distance": 0.45, "pitch": 45, "yaw": 15, "lens": 50}),
    "airport_hub": ([("hub_airport_hub", (0, 0))],
                    {"target": (0.0, 0.0, 0.0), "distance": 0.55, "pitch": 50, "yaw": 15, "lens": 50}),
    "energy_thermal": ([("energy_coal", (-0.1, 0.0)), ("energy_nuclear", (0.1, 0.0))],
                       {"target": (0.0, 0.0, 0.01), "distance": 0.5, "pitch": 38, "yaw": 20, "lens": 50}),
    "energy_renewable": ([("energy_wind_farm", (-0.08, 0.07)), ("energy_solar", (0.08, 0.07)), ("energy_dam", (-0.08, -0.08)),
                          ("energy_geothermal", (0.06, -0.06)), ("energy_gas", (0.16, -0.06))],
                         {"target": (0.03, 0.0, 0.0), "distance": 0.55, "pitch": 42, "yaw": 15, "lens": 50}),
    "energy_future": ([("energy_fusion", (-0.08, 0)), ("energy_wind_offshore", (0.08, 0)), ("net_hvdc", (0.0, -0.09))],
                      {"target": (0.0, -0.02, 0.01), "distance": 0.45, "pitch": 40, "yaw": 15, "lens": 50}),
    "industry": ([("ind_factory", (-0.11, 0.06)), ("ind_chip_fab", (0.02, 0.06)), ("ind_refinery", (0.15, 0.06)),
                  ("ind_steel_mill", (-0.1, -0.07)), ("ind_mine_shaft", (0.02, -0.07))],
                 {"target": (0.02, 0.0, 0.0), "distance": 0.55, "pitch": 42, "yaw": 15, "lens": 50}),
    "mine_pit": ([("ind_open_pit", (0, 0))], {"target": (0.0, 0.0, -0.005), "distance": 0.35, "pitch": 45, "yaw": 20, "lens": 50}),
    "rural_fields": ([("rural_paddy", (-0.13, 0.08)), ("rural_paddy_terraced", (0.0, 0.08)), ("rural_aquaculture", (0.13, 0.08)),
                      ("rural_farmland", (-0.1, -0.08)), ("rural_farmland_large", (0.09, -0.08))],
                     {"target": (0.0, 0.0, 0.0), "distance": 0.6, "pitch": 50, "yaw": 15, "lens": 50}),
    "rural_villages": ([("rural_village_nusantara", (-0.14, 0.07)), ("rural_village_europe", (0.0, 0.07)),
                        ("rural_village_mena", (0.14, 0.07)), ("rural_village_east_asia", (-0.14, -0.07)),
                        ("rural_village_americas", (0.0, -0.07)), ("rural_village_south", (0.14, -0.07))],
                       {"target": (0.0, 0.0, 0.0), "distance": 0.55, "pitch": 45, "yaw": 15, "lens": 50}),
    "rural_modern": ([("rural_greenhouses", (-0.08, 0)), ("rural_plantation", (0.06, 0)), ("rural_vertical_farm", (0.14, 0))],
                     {"target": (0.02, 0.0, 0.0), "distance": 0.4, "pitch": 42, "yaw": 15, "lens": 50}),
    "village_close": ([("rural_village_nusantara", (0, 0))], {"target": (0.0, 0.0, 0.0), "distance": 0.16, "pitch": 40, "yaw": 25, "lens": 50}),
    "military_bases": ([("mil_army_base", (-0.1, 0.06)), ("mil_naval_base", (0.11, 0.06)), ("mil_air_base", (0.0, -0.07)),
                        ("mil_silo", (0.19, -0.06))],
                       {"target": (0.02, 0.0, 0.0), "distance": 0.55, "pitch": 45, "yaw": 15, "lens": 50}),
    "military_units": ([("mil_tank", (0, 0)), ("mil_tank_future", (0.014, 0)), ("mil_artillery", (0.028, 0)), ("mil_infantry", (0, 0.012)),
                        ("mil_sam", (0.014, 0.012)), ("mil_radar", (0.03, 0.014)), ("mil_drone_swarm", (0.015, -0.02))],
                       {"target": (0.015, 0.0, 0.0), "distance": 0.09, "pitch": 40, "yaw": 20, "lens": 50}),
}


def main():
    fbx_dir, out_dir = script_args()[:2]
    os.makedirs(out_dir, exist_ok=True)
    for sheet, (items, view) in SHEETS.items():
        render_sheet(fbx_dir, os.path.join(out_dir, f"props_{sheet}.png"), items, view)


if __name__ == "__main__":
    main()
