import math
import random

from uk_geo import cyl, lathe, loft
from uk_sample_green import forest, paddy, tree


def build(model):
    builders = {
        "city_europe_medium": city,
        "energy_nuclear": plant,
        "rural_paddy": paddy,
        "forest_temperate_v0": forest,
    }
    if model.name in ("airport_hub", "port_container", "hub_airport_hub", "hub_port_container"):
        from uk_hub_model import build as hub

        hub(model)
    else:
        builders[model.name](model)


def city(model):
    rng = random.Random(model.spec["seed"])
    model.panel((0, 0, 0.08), (105, 93, 0.16), "metal_dark")
    for block in model.spec["blocks"]:
        house(model, block, rng)
    model.panel((4, 8, 0.179), (20, 22, 0.098), "steel_bare")
    model.rod((5, 8, 0.219), (5, 8, 1.061), 4, "steel_bare")
    model.rod((5, 8, 1.03), (5, 8, 1.16), 3.33, "glass")
    if model.want(1):
        for pos, lat in [(-27, 17), (18, 15), (28, -18), (-28, -19)]:
            tree(model, (pos, lat, rng.uniform(9, 12)), False, random.Random(pos))
        model.panel((5, 8, 2.53), (1.617, 1.617, 3.1))
    if model.want(2):
        for index in range(-5, 6):
            model.panel((index * 8, -22.5, 0.172), (3, 0.214, 0.036), "paint")
        for pos in (-34, 3, 27):
            model.panel((pos, -19.4, 0.864), (4.53, 1.83, 1.4), "glass")


def house(model, block, rng):
    pos, lat, run, span, high = block
    model.panel((pos, lat, 0.5 * high), (run, span, high))
    eaves = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
    ridge = max(1, abs(run - span) * 0.5)
    top = high + min(run, span) * 0.245
    rings = [
        [
            (pos + along * (run * 0.5 + 0.581), lat + across * (span * 0.5 + 0.581), high - 0.09)
            for along, across in eaves
        ],
        [
            (pos + along * (ridge if run > span else 0.32), lat + across * (ridge if run <= span else 0.32), top)
            for along, across in eaves
        ],
    ]
    material = "canvas" if rng.random() < 0.8 else "metal_dark"
    model.add(loft(rings), material)
    if model.want(1):
        for side in (-1, 1):
            facade(model, block, side)
        model.panel((pos + 0.116 * run, lat - 0.126 * span, top - 1), (1.49, 1.42, 4), "steel_bare")
    if model.want(2):
        model.panel((pos, lat - span * 0.5, 1.66), (2.8, 0.49, 3.33), "rubber")
        model.panel((pos, lat - span * 0.5, 3.7), (3.7, 1.08, 0.65), "paint", True)
        model.panel((pos, lat, high - 0.47), (run + 0.58, span + 0.58, 0.47), "steel_bare")


def facade(model, block, side):
    pos, lat, run, span, high = block
    if model.want(2):
        for level in range(3):
            altitude = high * (0.33 + 0.231 * level)
            for index in range(3):
                model.panel(
                    (pos + (index - 1) * 0.288 * run, lat + side * 0.5 * span, altitude),
                    (0.173 * run, 0.218, 1.99),
                    "glass",
                )
            for index in (-1, 1):
                model.panel(
                    (pos + side * 0.5 * run, lat + index * 0.222 * span, altitude), (0.219, 0.223 * span, 1.99), "glass"
                )
    else:
        model.panel((pos, lat + side * 0.5 * span, 0.611 * high), (0.755 * run, 0.218, 2.25), "glass")
        model.panel((pos + side * 0.5 * run, lat, 0.611 * high), (0.219, 0.695 * span, 2.25), "glass")


def plant(model):
    model.panel((0, 0, 0.34), (317, 239, 0.68), "steel_bare")
    for side in (-1, 1):
        tower(model, side * 78, 52)
        dome(model, side * 91, -72)
    model.panel((0, -66, 16.66), (111, 74, 32))
    model.panel((0, -66, 33.5), (115, 77, 2.59), "canvas")
    model.panel((0, -16, 0.73), (306, 8, 0.228), "metal_dark")
    if model.want(1):
        for index in range(-2, 3):
            model.panel((index * 21, -66, 35), (11, 70, 2.27), "steel_bare")
            model.panel((index * 21, -102.9, 16.63), (13, 0.682, 18), "glass")
        model.panel((0, -103, 29.67), (111, 0.989, 2.69), "paint", True)
    if model.want(2):
        for side in (-1, 1):
            for row in range(4):
                model.panel((side * 135, -91 + row * 20, 5.17), (21, 14, 9), "metal_dark")
                model.panel((side * 135, -91 + row * 20, 10.06), (23, 16, 1.39), "canvas")


def tower(model, pos, lat):
    radius = model.spec["tower_radius"]
    high = model.spec["tower_height"]
    count = (6, 12, 24, 40)[model.level["detail"]]
    profile = [(0, 1), (0.25, 0.78), (0.55, 0.624), (0.77, 0.58), (1, 0.615), (1, 0.558), (0.76, 0.525), (0.28, 0.752)]
    if not model.want(1):
        profile = [(0, 1), (0.67, 0.58), (1, 0.615), (1, 0.558), (0.73, 0.521)]
    origin = (pos, lat, 0.66)
    model.add(lathe(origin, (0, 0, 1), [(alt * high, span * radius) for alt, span in profile], count))
    model.add(cyl((pos, lat, 0.76 * high), (pos, lat, 0.79 * high), radius * 0.541, count), "metal_dark")
    if model.want(1):
        stripe = [(0.936 * high, radius * 0.619), (0.978 * high, radius * 0.625)]
        verts, faces = lathe(origin, (0, 0, 1), stripe, count)
        model.add((verts, faces[:-2]), "canvas", 1)
    if model.want(2):
        for index in range(20):
            angle = math.tau * index / 20
            offset = (pos + radius * 0.94 * math.cos(angle), lat + radius * 0.94 * math.sin(angle), 6.87)
            model.panel(offset, (5.74, 6.91, 12.5), "metal_dark", rot=(0, 0, angle))


def dome(model, pos, lat):
    count = (6, 10, 20, 32)[model.level["detail"]]
    profile = [(0, 25), (29, 25), (41, 21), (49, 13), (53, 0.81)]
    model.add(lathe((pos, lat, 0.63), (0, 0, 1), profile, count))
    if model.want(1):
        model.add(cyl((pos, lat, 25), (pos, lat, 28), 25.64, count), "canvas")
    if model.want(2):
        for index in range(12):
            angle = math.tau * index / 12
            model.panel((pos + 25 * math.cos(angle), lat + 25 * math.sin(angle), 12.9), (2, 2, 24.7), "steel_bare")
