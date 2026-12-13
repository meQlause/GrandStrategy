import math

import uk_geo
from uk_structure_bases import air_base, army_base, naval_base, supply_depot
from uk_structure_buildings import cabin, hall, perimeter


def missile_silo(model, size):
    perimeter(model, size, 0.4)
    cabin(model, (-18, 11, 0.4), (11, 16, 5), True)
    hall(model, (-18, -11, 0.4), (11, 15, 4))
    model.rod((7, 0, 0.4), (7, 0, 1.7), 15, "canvas", tip=13)
    model.rod((7, 0, 1.7), (7, 0, 2), 11, "rubber")
    model.rod((7, 0, 2), (7, 0, 2.6), 10)
    model.panel((7, 0, 2.62), (0.35, 20, 0.1), "metal_dark")
    if model.want(1):
        for side in (-1, 1):
            model.panel((7 + side * 5, 0, 2.65), (3.5, 10, 0.12), team=True)
        for step in range(12):
            angle = step * math.pi / 6
            center = (7 + 12 * math.cos(angle), 12 * math.sin(angle), 1.75)
            model.panel(center, (1.1, 3.8, 0.19), "steel_bare", rot=(0, 0, angle))


def sam_site(model, size):
    perimeter(model, size, 0.4)
    cabin(model, (-22, 16, 0.4), (15, 20, 7), True)
    hall(model, (-22, -14, 0.4), (15, 20, 6))
    for north in (-15, 15):
        model.rod((10, north, 0.4), (10, north, 1.2), 13, "canvas")
        model.rod((10, north, 1.2), (10, north, 2.85), 5, "metal_dark")
        if model.want(1):
            for step in range(8):
                angle = step * math.pi / 4
                center = (10 + 12 * math.cos(angle), north + 12 * math.sin(angle), 1.42)
                model.panel(center, (1.6, 6, 1.1), "steel_bare", rot=(0, 0, angle))
    for north in (-15, 15):
        model.part("launcher" if north > 0 else "launcher_2", (10, north, 2.85))
        model.panel((10, north, 4), (7, 5, 3), "paint")
        for side in (-1, 1):
            center = (10, north + side * 1.75, 6)
            model.panel(center, (10, 3.25, 3), "metal_dark", rot=(0, -0.45, 0))
            if model.want(1):
                model.panel((10, north + side * 1.75, 7.73), (3, 3, 0.15), team=True, rot=(0, -0.45, 0))


def radar_station(model, size):
    perimeter(model, size, 0.4)
    cabin(model, (-20, 12, 0.4), (14, 16, 7), True)
    hall(model, (-20, -10, 0.4), (14, 16, 6))
    model.rod((8, 0, 0.4), (8, 0, 9), 9, "canvas", tip=6)
    model.rod((8, 0, 9), (8, 0, 14), 4, "metal_dark")
    model.part("radar_dish", (8, 0, 14))
    profile = [(0, 3), (3, 9), (7, 14), (7.5, 14), (3.8, 9), (0.85, 3)]
    model.add(uk_geo.lathe((8, 0, 14), (0.8, 0, 0.6), profile, model.seg() * 2), "steel_bare")
    if model.want(1):
        model.rod((8, 0, 14), (16, 0, 20), 0.55, "metal_dark")
        for index in range(3):
            angle = index * math.tau / 3
            edge = (13.9 - 8.3 * math.cos(angle), 13.8 * math.sin(angle), 18.4 + 11 * math.cos(angle))
            model.rod(edge, (16, 0, 20), 0.19, "paint", True)


def field_fort(model, size):
    cabin(model, (-17, 0, 0.4), (12, 11, 3), True)
    for side in (-1, 1):
        for half in (-1, 1):
            east = half * 11
            north = side * (10 + half * 2)
            profile = [(north - 3, 0.4), (north - 1, 2.2), (north + 1, 2.2), (north + 3, 0.4)]
            ends = (east - 11, east + 11)
            model.add(uk_geo.loft([[(end, pos, top) for pos, top in profile] for end in ends]), "canvas")
            model.panel((east, north - side * 3, 0.48), (22, 1.75, 0.16), "rubber")
            if model.want(1):
                for step in range(-4, 5):
                    model.panel((east + step * 2.45, north, 2.48), (2.35, 1.25, 0.6))
            if model.want(2):
                for step in range(-8, 9):
                    model.panel((east + step * 1.28, north - side * 3, 0.61), (1.12, 1.62, 0.15), "metal_dark")
                    model.panel((east + step * 1.28, north, 2.96), (1.18, 1.1, 0.42), "canvas")
        model.panel((side * (size[0] / 2 - 2), side * 6, 1.4), (3, 8, 2), "canvas")


BUILDERS = {
    "army_base": army_base,
    "air_base": air_base,
    "naval_base": naval_base,
    "supply_depot": supply_depot,
    "missile_silo": missile_silo,
    "sam_site": sam_site,
    "radar_station": radar_station,
    "field_fort": field_fort,
}


def build(model):
    size = (model.spec["length"], model.spec["width"])
    if model.name != "naval_base":
        model.panel((0, 0, 0.2), (*size, 0.4), "steel_bare")
    BUILDERS[model.name](model, size)
