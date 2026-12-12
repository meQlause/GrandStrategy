import math

import numpy as np

from wm_geo import Part, blade, box, ellipsoid, frustum, gable, hip, merge, shift


def broadleaf(pc):
    parts = [frustum((0, 0, 0), 0.05, 0.032, 0.42, 6, pc["trunk"])]
    crowns = [((0, 0, 0.6), (0.3, 0.3, 0.24), "leaf_dark"), ((0.15, 0.07, 0.5), (0.2, 0.2, 0.18), "leaf_mid"),
              ((-0.13, -0.09, 0.52), (0.21, 0.21, 0.18), "leaf_mid"), ((0.02, -0.02, 0.8), (0.19, 0.19, 0.15), "leaf_light")]
    for centre, radii, tone in crowns:
        parts.append(ellipsoid(centre, radii, 8, 5, pc[tone]))
    return merge(parts)


def conifer(pc):
    parts = [frustum((0, 0, 0), 0.04, 0.03, 0.2, 6, pc["trunk"])]
    for i, (r, h) in enumerate([(0.3, 0.42), (0.23, 0.38), (0.16, 0.34)]):
        parts.append(frustum((0, 0, 0.12 + i * 0.26), r, 0.03, h, 8, pc["pine_dark" if i < 2 else "pine_light"]))
    return merge(parts)


def palm(pc):
    parts = []
    for i in range(4):
        lean = 0.025 * i * i
        parts.append(frustum((lean, 0, i * 0.17), 0.038 - 0.004 * i, 0.034 - 0.004 * i, 0.19, 6, pc["trunk_pale"], cap=False))
    top = (0.025 * 16, 0, 0.7)
    for k in range(7):
        parts.append(blade(top, k * 2 * math.pi / 7, 0.38, 0.12, 0.9, 3, pc["frond"]))
    parts.append(ellipsoid((top[0], 0, top[2] - 0.02), (0.05, 0.05, 0.04), 6, 4, pc["trunk"]))
    return merge(parts)


def house(pc):
    return merge([box((0, 0, 0), 1, 1, 0.55, pc["wall_warm"], 1.0), hip((0, 0, 0.55), 1.22, 1.22, 0.45, pc["roof_tile"])])


def block(pc):
    return merge([frustum((0, 0, 0), 0.5, 0.5, 0.94, 20, pc["wall_cool"], 1.0, power=5.0), frustum((0, 0, 0.94), 0.54, 0.52, 0.06, 20, pc["roof_flat"], power=5.0)])


def tower(pc):
    return merge([frustum((0, 0, 0), 0.5, 0.4, 0.82, 16, pc["glass"], 1.0, power=3.0), ellipsoid((0, 0, 0.82), (0.4, 0.4, 0.1), 12, 4, pc["roof_flat"]),
                  frustum((0, 0, 0.9), 0.03, 0.01, 0.1, 5, pc["roof_flat"])])


def spire(pc):
    return merge([frustum((0, 0, 0), 0.5, 0.34, 0.25, 16, pc["glass"], 1.0, power=3.0), frustum((0, 0, 0.25), 0.4, 0.24, 0.25, 16, pc["glass"], 1.0, power=3.0),
                  frustum((0, 0, 0.5), 0.3, 0.14, 0.22, 12, pc["glass"], 1.0), frustum((0, 0, 0.25), 0.44, 0.44, 0.025, 16, pc["roof_flat"]),
                  frustum((0, 0, 0.5), 0.34, 0.34, 0.025, 16, pc["roof_flat"]), frustum((0, 0, 0.72), 0.045, 0.004, 0.28, 6, pc["roof_flat"])])


def building_set(pc):
    return [house(pc), block(pc), tower(pc), spire(pc)]


def smoke(pc, base, puffs, r0, growth, rise, drift, seed):
    rng = np.random.default_rng(seed)
    parts = []
    for i in range(puffs):
        t = i / max(puffs - 1, 1)
        r = r0 * (1 + growth * i) * rng.uniform(0.7, 1.15)
        c = (base[0] + drift[0] * i * rise + math.sin(i * 0.9 + seed) * r0 * 3.0 * t, base[1] + drift[1] * i * rise + math.cos(i * 0.7) * r0 * 2.0 * t,
             base[2] + rise * i)
        parts.append(ellipsoid(c, (r * 1.25, r, r * 0.6), 8, 5, pc["smoke"], 3.0))
    return merge(parts)


def monas(pc):
    parts = [box((0, 0, 0), 1.0, 1.0, 0.05, pc["stone_light"]), box((0, 0, 0.05), 0.62, 0.62, 0.1, pc["stone_light"]),
             frustum((0, 0, 0.15), 0.07, 0.035, 0.7, 8, pc["marble"]), box((0, 0, 0.62), 0.14, 0.14, 0.04, pc["marble"]),
             ellipsoid((0, 0, 0.9), (0.04, 0.04, 0.09), 8, 5, pc["gold"], 2.0)]
    return merge(parts)


def borobudur(pc):
    parts, z = [], 0.0
    for i, (size, h) in enumerate([(1.0, 0.05), (0.88, 0.05), (0.76, 0.05), (0.64, 0.05), (0.52, 0.05)]):
        parts.append(box((0, 0, z), size, size, h, pc["stone_dark" if i % 2 else "stone"]))
        z += h
    for r in (0.24, 0.18, 0.12):
        parts.append(frustum((0, 0, z), r, r * 0.95, 0.04, 16, pc["stone"]))
        z += 0.04
        for k in range(int(r * 60)):
            a = k * 2 * math.pi / int(r * 60)
            parts.append(ellipsoid((r * 0.8 * math.cos(a), r * 0.8 * math.sin(a), z + 0.02), (0.022, 0.022, 0.03), 6, 4, pc["stone_light"]))
    parts += [ellipsoid((0, 0, z + 0.07), (0.08, 0.08, 0.09), 10, 5, pc["stone_light"]), frustum((0, 0, z + 0.15), 0.015, 0.002, 0.07, 5, pc["gold"], 2.0)]
    return merge(parts)


def crane(pc):
    return merge([box((0, 0, 0), 0.02, 0.18, 0.02, pc["crane"]), box((0.08, 0, 0), 0.02, 0.18, 0.02, pc["crane"]),
                  box((0, 0, 0.18), 0.1, 0.18, 0.02, pc["crane"]), box((-0.03, 0.1, 0.19), 0.18, 0.04, 0.015, pc["crane"])])


def ship(pc, tone):
    hull = Part([(-0.5, -0.1, 0), (0.35, -0.1, 0), (0.35, 0.1, 0), (-0.5, 0.1, 0), (-0.55, -0.12, 0.1), (0.3, -0.14, 0.1), (0.3, 0.14, 0.1),
                 (-0.55, 0.12, 0.1), (0.6, 0, 0.1)], [(0, 1, 5), (0, 5, 4), (1, 8, 5), (1, 2, 8), (2, 3, 7), (2, 7, 6), (3, 0, 4), (3, 4, 7), (2, 6, 8), (5, 8, 6)], False, pc[tone], 0.0)
    return merge([hull, box((-0.35, 0, 0.1), 0.18, 0.16, 0.16, pc["wall_cool"], 1.0), box((0, 0, 0.1), 0.5, 0.2, 0.06, pc["container"])])


def harbour(pc, piers):
    width = 0.45 * piers + 0.3
    parts = [box((0, 0, 0), width, 0.7, 0.02, pc["quay"])]
    offsets = [(k - (piers - 1) / 2) * 0.45 for k in range(piers)]
    for x in offsets:
        parts.append(box((x, 0.85, 0), 0.12, 1.0, 0.03, pc["quay"]))
        parts.append(shift(crane(pc), (x - 0.12, 0.45, 0.02)))
    for k in range(piers * 4):
        tone = ["container", "container_b", "container_c", "container_d"][k % 4]
        parts.append(box((-width / 2 + 0.15 + 0.13 * (k % int(width / 0.13 - 1)), -0.15 + 0.2 * (k // int(width / 0.13 - 1)), 0.02), 0.11, 0.17, 0.05 + 0.03 * (k % 3), pc[tone]))
    for x, tone in zip(offsets[::2], ["container_b", "container_c", "container", "container_d", "container_b"]):
        parts.append(shift(ship(pc, tone), (x + 0.22, 1.05, 0.0)))
    return merge(parts)


def factory(pc):
    parts = [box((0, 0, 0), 1.0, 0.5, 0.14, pc["wall_cool"], 1.0), gable((0, 0, 0.14), 1.0, 0.5, 0.08, pc["roof_flat"]),
             box((0.2, 0.5, 0), 0.5, 0.35, 0.1, pc["wall_warm"], 1.0)]
    for x in (-0.3, 0.0):
        parts.append(frustum((x, -0.38, 0), 0.05, 0.035, 0.55, 8, pc["brick"]))
        parts.append(frustum((x, -0.38, 0.55), 0.05, 0.05, 0.02, 8, pc["roof_flat"]))
    return merge(parts)


def monas_icon(pc):
    return merge([box((0, 0, 0), 0.6, 0.6, 0.05, pc["stone_light"]), frustum((0, 0, 0.05), 0.09, 0.02, 0.95, 8, pc["marble"])])


def borobudur_icon(pc):
    return merge([box((0, 0, 0), 1.0, 1.0, 0.12, pc["stone"]), box((0, 0, 0.12), 0.62, 0.62, 0.12, pc["stone_dark"]), frustum((0, 0, 0.24), 0.2, 0.05, 0.2, 10, pc["stone_light"])])


def factory_icon(pc):
    return merge([box((0, 0, 0), 1.0, 0.5, 0.16, pc["wall_cool"]), frustum((-0.3, -0.3, 0), 0.06, 0.04, 0.55, 6, pc["brick"])])


def harbour_icon(pc):
    return merge([box((0, 0, 0), 1.0, 0.5, 0.03, pc["quay"]), box((0, 0.7, 0), 0.12, 0.9, 0.03, pc["quay"])])
