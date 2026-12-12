import math

import numpy as np

from ck_parts import box, frustum, gable, hip, mat, merge, shift
from ck_shapes import rotated, tint
from ck_city import pick
from ck_trees import clump, tree

HOUSE = {"ground_shade": 0.7, "overhang": 1.12, "roof_pitch": 0.55}


def field_patch(center, size, yaw, col, rows, row_col):
    base = mat(box((0, 0, 0), size[0], size[1], 0.0003, col), "plain")
    lines = [box((0, -size[1] / 2 + (k + 0.5) * size[1] / rows, 0.0003), size[0] * 0.96, size[1] / rows * 0.35, 0.00008, row_col)
             for k in range(rows)]
    return shift(rotated(merge([base] + lines), "z", yaw), center)


def paddies(pal, rng, size=0.12, terraced=False):
    parts = []
    cells = 7
    step = size / cells
    for i in range(cells):
        for j in range(cells):
            col = pal["paddy"][rng.integers(len(pal["paddy"]))]
            z = (i * 0.0012 + rng.uniform(0, 0.0003)) if terraced else 0.0
            cx, cy = -size / 2 + (i + 0.5) * step + rng.normal(0, step * 0.05), -size / 2 + (j + 0.5) * step
            parts.append(box((cx, cy, z), step * 0.94, step * 0.92, 0.0004, col))
            parts.append(box((cx, cy - step * 0.47, z), step * 0.96, step * 0.05, 0.0007, pal["dike"]))
    return merge(parts)


def farmland(pal, rng, size=0.16, large=False):
    parts = []
    cells = 4 if large else 6
    step = size / cells
    for i in range(cells):
        for j in range(cells):
            col = pal["crops"][rng.integers(len(pal["crops"]))]
            row_col = tint(col, 0.82)
            yaw = rng.choice([0.0, math.pi / 2])
            parts.append(field_patch((-size / 2 + (i + 0.5) * step, -size / 2 + (j + 0.5) * step, 0), (step * 0.95, step * 0.95), yaw,
                                     col, 10 if large else 6, row_col))
    hedges = [box((x, 0, 0.0003), 0.0012, size, 0.0016, pal["hedge"]) for x in np.linspace(-size / 2, size / 2, cells + 1)]
    farm = shift(barn(pal), (step * 0.2, step * 0.2, 0.0003))
    return merge(parts + ([] if large else hedges) + [farm])


def barn(pal):
    shed = mat(box((0, 0, 0), 0.008, 0.005, 0.004, pal["barn_red"]), "facade")
    roof = mat(gable((0, 0, 0.004), 0.0088, 0.0056, 0.0025, pal["roof_metal"]), "roof_tile")
    silo = mat(frustum((0.007, 0, 0), 0.0016, 0.0016, 0.008, 10, pal["steel_light"]), "paint")
    return merge([shed, roof, silo])


def village_house(pal, rng, region):
    wall = pal[pick(rng, region["walls"])]
    roof = pal[pick(rng, region["roofs"])]
    sx, sy = rng.uniform(0.0045, 0.007), rng.uniform(0.004, 0.0055)
    sz = rng.uniform(0.0028, 0.0042)
    body = mat(box((0, 0, 0), sx, sy, sz, wall), "facade")
    top = (gable if rng.uniform() < 0.6 else hip)((0, 0, sz), sx * 1.12, sy * 1.12, min(sx, sy) * 0.55, roof)
    return merge([body, mat(top, "roof_tile")])


def village(pal, rng, region, houses=40, radius=0.05):
    parts = [mat(box((0, 0, 0), radius * 2.2, 0.0028, 0.0002, pal["road"]), "asphalt")]
    placed = []
    while len(placed) < houses:
        r = radius * math.sqrt(rng.uniform()) ** 1.3
        a = rng.uniform(0, 2 * math.pi)
        p = (r * math.cos(a) * 1.4, r * math.sin(a) * 0.8)
        if abs(p[1]) < 0.003 or any(math.hypot(p[0] - q[0], p[1] - q[1]) < 0.0085 for q in placed):
            continue
        placed.append(p)
        house = rotated(village_house(pal, rng, region), "z", rng.choice([0, math.pi / 2]) + rng.normal(0, 0.08))
        parts.append(shift(house, (p[0], p[1], 0.0002)))
    green = region.get("green", {"kinds": ["broadleaf", "conifer"], "weights": [0.7, 0.3]})
    spec = {"radius": radius * 1.2, "count": 30, "gap": 0.006, "height": 0.009, "kinds": green["kinds"], "weights": green["weights"]}
    parts.append(clump(spec, pal["trees"], rng, "high"))
    return merge(parts)


def greenhouses(pal, rng, size=0.12):
    parts = [box((0, 0, 0), size, size * 0.8, 0.0003, pal["dry_ground"])]
    for i in range(10):
        for j in range(3):
            x, y = -size * 0.45 + i * size * 0.1, -size * 0.3 + j * size * 0.28
            house = merge([box((x, y, 0.0003), size * 0.085, size * 0.24, 0.0022, pal["greenhouse"]),
                           gable((x, y, 0.0025), size * 0.085, size * 0.24, 0.0014, pal["greenhouse"])])
            parts.append(mat(house, "glass"))
    return merge(parts)


def vertical_farm(pal, rng):
    core = mat(box((0, 0, 0), 0.014, 0.014, 0.05, pal["glass_light"]), "glass")
    terraces = [box((0, 0, 0.005 + k * 0.006), 0.017, 0.017, 0.0012, pal["paddy"][k % len(pal["paddy"])]) for k in range(8)]
    return merge([core] + terraces)


def aquaculture(pal, rng, size=0.1):
    parts = []
    for i in range(5):
        for j in range(4):
            x, y = -size / 2 + (i + 0.5) * size / 5, -size / 2 + (j + 0.5) * size / 4
            parts.append(box((x, y, 0), size / 5 * 0.9, size / 4 * 0.88, 0.0002, pal["pond"][rng.integers(len(pal["pond"]))]))
            parts.append(box((x, y - size / 8 * 0.94, 0), size / 5, size * 0.008, 0.0008, pal["dike"]))
    return merge(parts)


def plantation(pal, rng, size=0.1):
    parts = [box((0, 0, 0), size, size, 0.0003, pal["plantation_ground"])]
    for i in range(12):
        for j in range(12):
            x, y = -size / 2 + (i + 0.5) * size / 12, -size / 2 + (j + 0.5 + 0.5 * (i % 2)) * size / 12
            parts.append(shift(tree("palm", 0.007 * rng.uniform(0.85, 1.1), pal["trees"], rng, "low"), (x, y, 0.0003)))
    return merge(parts)
