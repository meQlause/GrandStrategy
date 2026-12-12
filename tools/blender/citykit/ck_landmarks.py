import math

import numpy as np

from ck_parts import box, ellipsoid, frustum, gable, mat, merge, rotate_z, shaded_box, shift


def mosque(scale, pal):
    s = scale
    parts = [shaded_box((s, s, s * 0.32), pal["wall_white"], 0.7),
             ellipsoid((0, 0, s * 0.32), (s * 0.36, s * 0.36, s * 0.34), 12, 6, pal["dome"]),
             frustum((0, 0, s * 0.64), s * 0.02, s * 0.002, s * 0.12, 5, pal["gold"])]
    for k in range(4):
        a = math.pi / 4 + k * math.pi / 2
        x, y = math.cos(a) * s * 0.62, math.sin(a) * s * 0.62
        parts.append(frustum((x, y, 0), s * 0.05, s * 0.04, s * 0.9, 6, pal["wall_white"]))
        parts.append(frustum((x, y, s * 0.9), s * 0.055, s * 0.002, s * 0.16, 6, pal["dome"]))
    return merge(parts)


def church(scale, pal):
    s = scale
    nave = merge([shaded_box((s * 1.2, s * 0.45, s * 0.35), pal["wall_stone"], 0.7),
                  mat(gable((0, 0, s * 0.35), s * 1.24, s * 0.5, s * 0.22, pal["roof_slate"]), "roof_tile")])
    tower = merge([shaded_box((s * 0.3, s * 0.3, s * 0.85), pal["wall_stone"], 0.7),
                   frustum((0, 0, s * 0.85), s * 0.2, s * 0.002, s * 0.6, 4, pal["roof_slate"], power=1.0)])
    return merge([nave, shift(tower, (-s * 0.72, 0, 0))])


def pagoda(scale, pal):
    s = scale
    parts, z = [], 0.0
    for k in range(5):
        w = s * (0.7 - k * 0.1)
        parts.append(shaded_box((w * 0.7, w * 0.7, s * 0.16), pal["wall_red"], 0.75))
        parts[-1] = shift(parts[-1], (0, 0, z))
        z += s * 0.16
        parts.append(frustum((0, 0, z), w * 0.75, w * 0.38, s * 0.08, 4, pal["roof_dark"], power=1.0))
        z += s * 0.04
    parts.append(frustum((0, 0, z), s * 0.03, s * 0.002, s * 0.3, 5, pal["gold"]))
    return merge(parts)


def skyscraper(scale, pal, rng):
    s = scale
    h = s * rng.uniform(2.2, 3.0)
    parts = [shaded_box((s * 0.5, s * 0.5, h * 0.55), pal["glass"], 0.6, "glass")]
    parts.append(shift(shaded_box((s * 0.4, s * 0.4, h * 0.3), pal["glass_light"], 1.0, "glass"), (0, 0, h * 0.55)))
    parts.append(shift(shaded_box((s * 0.28, s * 0.28, h * 0.15), pal["glass"], 1.0, "glass"), (0, 0, h * 0.85)))
    parts.append(frustum((0, 0, h), s * 0.03, s * 0.004, h * 0.16, 5, pal["steel"]))
    return merge(parts)


def stadium(scale, pal):
    s = scale
    ring = mat(frustum((0, 0, 0), s * 0.46, s * 0.7, s * 0.16, 20, pal["concrete"], cap=False, power=2.4), "concrete")
    pitch = frustum((0, 0, 0.0005), s * 0.42, s * 0.42, s * 0.02, 20, pal["pitch"], power=2.4)
    return merge([ring, pitch])


def arcology(scale, pal, rng):
    s = scale
    h = s * rng.uniform(3.2, 4.0)
    tiers = []
    for k in range(6):
        f = k / 6
        r0, r1 = s * (0.55 - 0.4 * f), s * (0.55 - 0.4 * (f + 1 / 6))
        tier = frustum((0, 0, h * f), r0, r1, h / 6, 16, pal["glass_light"] if k % 2 else pal["glass"])
        tiers.append(mat(tier, "glass"))
        tiers.append(mat(frustum((0, 0, h * (f + 1 / 6)), r1 * 1.12, r1 * 1.12, h * 0.008, 16, pal["roof_green"]), "leaf"))
    tiers.append(frustum((0, 0, h), s * 0.04, s * 0.004, h * 0.2, 6, pal["steel"]))
    return merge(tiers)


def landmark(kind, scale, pal, rng):
    if kind == "arcology":
        return arcology(scale, pal, rng)
    if kind == "mosque":
        return mosque(scale, pal)
    if kind == "church":
        return church(scale, pal)
    if kind == "pagoda":
        return pagoda(scale, pal)
    if kind == "stadium":
        return stadium(scale, pal)
    return skyscraper(scale, pal, rng)
