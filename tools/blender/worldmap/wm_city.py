import math

import numpy as np

from wm_field import smoothstep
from wm_geo import instance, merge
from wm_props import building_set


def city_table(cfg, proj, shot, world):
    table = {}
    for city in cfg["cities"]:
        x, y = proj.xy(city["lon"], city["lat"])
        table[city["name"]] = (x, y, shot["city_radius"][city["size"]] * world["scales"][city["name"]])
    return table


def segment_distance_sq(X, Y, a, b):
    dx, dy = b[0] - a[0], b[1] - a[1]
    t = np.clip(((X - a[0]) * dx + (Y - a[1]) * dy) / (dx * dx + dy * dy), 0, 1)
    return (X - a[0] - t * dx) ** 2 + (Y - a[1] - t * dy) ** 2


def urban_density(hf, table, shot, world):
    X, Y = np.meshgrid(hf.x, hf.y)
    total = np.zeros_like(X)
    for x, y, radius in table.values():
        total += np.exp(-1.8 * ((X - x) ** 2 + (Y - y) ** 2) / radius ** 2)
    for link in world["corridors"]:
        a, b = table[link["a"]], table[link["b"]]
        width = shot["corridor_width"] * link["width"]
        total += link["strength"] * np.exp(-2.0 * segment_distance_sq(X, Y, a, b) / width ** 2)
    suit = smoothstep(2, 8, hf.elev) * smoothstep(1100, 700, hf.elev) * smoothstep(260, 90, hf.grad)
    return np.clip(total, 0, 1) * suit


def apply_state(hf, cfg, proj, shot, world):
    hf.urban = urban_density(hf, city_table(cfg, proj, shot, world), shot, world)
    upland = smoothstep(400, 800, hf.elev)
    hf.forest = np.clip(hf.forest * (1 + (world["upland_cover"] - 1) * upland), 0, 1)
    hf.forest *= 1 - world["lowland_loss"] * smoothstep(450, 120, hf.elev)
    hf.forest *= 1 - np.clip(hf.urban * 1.6, 0, 1)
    hf.farm *= 1 - np.clip(hf.urban * 1.4, 0, 1)


def lattice(hf, cell, yaw):
    extent = math.hypot(hf.x[-1] - hf.x[0], hf.y[-1] - hf.y[0])
    n = int(extent / cell / 2) + 1
    i, j = np.meshgrid(np.arange(-n, n), np.arange(-n, n))
    cx, cy = (hf.x[0] + hf.x[-1]) / 2, (hf.y[0] + hf.y[-1]) / 2
    c, s = math.cos(yaw), math.sin(yaw)
    x = cx + (i * c - j * s) * cell
    y = cy + (i * s + j * c) * cell
    inside = (x > hf.x[0]) & (x < hf.x[-1]) & (y > hf.y[0]) & (y < hf.y[-1])
    return x[inside], y[inside], i[inside], j[inside]


def building_kinds(u, rng, allowed):
    kind = np.where(u > 0.45, 1, 0)
    if 2 in allowed:
        kind = np.where(u > 0.7, 2, kind)
    if 3 in allowed:
        kind = np.where((u > 0.62) & (rng.random(len(u)) < 0.55), 3, kind)
    return kind


def building_parts(hf, rng, pc, shot, world):
    cell = shot["city_cell"]
    x, y, i, j = lattice(hf, cell, 0.35)
    street = (i % shot["street_every"] == 0) | (j % shot["street_every"] == 0)
    u = hf.sample(hf.urban, x, y)
    keep = ~street & (u > 0.14) & (rng.random(len(x)) < np.clip(0.4 + u * 1.2, 0, 1))
    x, y, u = x[keep], y[keep], u[keep]
    x, y = x + rng.uniform(-0.08, 0.08, len(x)) * cell, y + rng.uniform(-0.08, 0.08, len(x)) * cell
    kind = building_kinds(u, rng, world["kinds"])
    foot = cell * rng.uniform(0.62, 0.8, (len(x), 2))
    low = foot[:, 0] * rng.uniform(0.6, 0.95, len(x))
    mid = (shot["block_height"][0] + (shot["block_height"][1] - shot["block_height"][0]) * u ** 1.3 * rng.uniform(0.5, 1.0, len(x))) * world["core_height"] ** 0.6
    high = shot["tower_height"] * world["core_height"] * u * rng.uniform(0.55, 1.0, len(x))
    height = np.select([kind == 0, kind == 1], [low, mid], high)
    base = np.stack([x, y, hf.z_at(x, y) - 0.2 * cell], -1)
    yaw = rng.uniform(-0.06, 0.06, len(x)) + 0.35
    tint = rng.uniform(0.82, 1.15, (len(x), 3))
    out = []
    for code, template in enumerate(building_set(pc)):
        sel = kind == code
        if sel.any():
            scale = np.stack([foot[sel, 0], foot[sel, 1], height[sel] + 0.2 * cell], -1)
            out.append(instance(template, base[sel], yaw[sel], scale, tint[sel]))
    return out
