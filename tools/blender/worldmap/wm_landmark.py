import math

import numpy as np

from wm_geo import blade, box, ellipsoid, frustum, hip, instance, merge, rotate_z, torus, wall


def pick(rng, items):
    return str(items[int(rng.integers(len(items)))])


def span(rng, bounds):
    return float(rng.uniform(bounds[0], bounds[1]))


def resolve(cfg, style, tech, seed):
    rng = np.random.default_rng(seed)
    st, tc = cfg["styles"][style], cfg["tech"][str(tech)]
    ornaments = list(dict.fromkeys(pick(rng, st["ornaments"]) for _ in range(tc["ornaments"] * 2)))[: tc["ornaments"]]
    return {"seed": seed, "style": style, "tech": tech, "base": pick(rng, st["bases"]), "body": pick(rng, st["bodies"]), "crown": pick(rng, st["crowns"]),
            "ornaments": ornaments, "height": span(rng, st["height"]) * tc["scale"], "taper": span(rng, st["taper"]), "symmetry": int(pick(rng, st["symmetry"])),
            "tiers": int(rng.integers(tc["tiers"][0], tc["tiers"][1] + 1)), "twist": span(rng, st["twist"])}


def base_stepped(spec, c):
    parts, z, size = [], 0.0, 1.0
    for _ in range(spec["tiers"]):
        parts.append(box((0, 0, z), size, size, 0.045, c["stone"]))
        z, size = z + 0.045, size * 0.84
    return merge(parts), z, size * 0.5


def base_round(spec, c):
    return merge([frustum((0, 0, 0), 0.5, 0.44, 0.06, 24, c["stone"]), frustum((0, 0, 0.06), 0.46, 0.46, 0.02, 24, c["trim"])]), 0.08, 0.4


def base_terraced(spec, c):
    parts, z, r = [], 0.0, 0.5
    for _ in range(spec["tiers"]):
        parts.append(frustum((0, 0, z), r, r * 0.92, 0.05, 20, c["stone"]))
        for k in range(10):
            a = k * math.pi / 5
            parts.append(ellipsoid((r * 0.86 * math.cos(a), r * 0.86 * math.sin(a), z + 0.06), (0.05, 0.05, 0.035), 6, 4, c["green"]))
        z, r = z + 0.05, r * 0.82
    return merge(parts), z, r * 0.9


BASES = {"stepped": base_stepped, "round": base_round, "terraced": base_terraced}


def body_tower(spec, c, z, r, h):
    b = r * 0.55
    return merge([frustum((0, 0, z), b, b * (1 - spec["taper"]), h, 16, c["body"], 1.0, power=4.0)]), z + h, b


def body_spire(spec, c, z, r, h):
    b = r * 0.4
    parts = [frustum((0, 0, z), b, 0.015, h * 1.15, 12, c["body"], 1.0)]
    parts += [frustum((0, 0, z + h * f), b * (1 - f) + 0.03, b * (1 - f) + 0.03, 0.02, 12, c["trim"]) for f in (0.2, 0.45, 0.7)]
    return merge(parts), z + h * 1.15, b


def body_dome(spec, c, z, r, h):
    b = r * 0.8
    return merge([frustum((0, 0, z), b, b, h * 0.25, 20, c["body"], 1.0), ellipsoid((0, 0, z + h * 0.25), (b, b, h * 0.6), 20, 8, c["roof"])]), z + h * 0.85, b


def body_pyramid(spec, c, z, r, h):
    parts, n = [], spec["tiers"] + 3
    for i in range(n):
        size = 2 * r * 0.95 * (1 - i / (n + 1))
        parts.append(box((0, 0, z + h * i / n), size, size, h / n, c["body"] if i % 2 else c["stone"], 1.0))
    return merge(parts), z + h, r * 0.3


def body_twisted(spec, c, z, r, h):
    parts, n = [], 10
    for i in range(n):
        t = i / n
        size = r * 0.55 * (1 - spec["taper"] * t)
        slice_ = frustum((0, 0, z + h * t), size, size * 0.98, h / n, 4, c["body"], 1.0, power=4.0)
        parts.append(rotate_z(slice_, spec["twist"] * t + math.pi / 4))
    return merge(parts), z + h, r * 0.3


def body_ring(spec, c, z, r, h):
    major = min(h * 0.45, r * 1.4)
    parts = [torus((0, 0, z + major * 0.6), major, 0.045, 28, 8, 2 * math.pi, c["body"], 1.0), torus((0, 0, z + major * 0.6), major * 0.7, 0.03, 24, 6, 2 * math.pi, c["trim"]),
             frustum((0, 0, z), 0.06, 0.04, major * 0.6, 8, c["trim"])]
    return merge(parts), z + major * 2.0, r * 0.25


def body_arch(spec, c, z, r, h):
    span_r = r * 0.8
    pillars = [frustum((s * span_r, 0, z), 0.07, 0.06, h * 0.45, 8, c["body"], 1.0, power=4.0) for s in (-1, 1)]
    arch = torus((0, 0, z + h * 0.45), span_r, 0.06, 20, 8, math.pi, c["body"], 1.0)
    return merge(pillars + [arch]), z + h * 0.45 + span_r, r * 0.3


def body_meru(spec, c, z, r, h):
    parts, n = [frustum((0, 0, z), r * 0.35, r * 0.33, h * 0.18, 8, c["body"], 1.0, power=4.0)], spec["tiers"] + 3
    z += h * 0.18
    for i in range(n):
        size = 2 * r * 0.95 * (1 - i / (n + 1) * 0.85)
        step = h * 0.82 / n
        parts += [box((0, 0, z), size * 0.55, size * 0.55, step * 0.5, c["body"], 1.0), hip((0, 0, z + step * 0.35), size * 1.1, size * 1.1, step * 0.7, c["roof"])]
        z += step
    return merge(parts), z, r * 0.25


def body_dam(spec, c, z, r, h):
    angles = np.linspace(-1.0, 1.0, 14)
    pts = np.stack([r * 1.4 * np.sin(angles), -r * 0.6 * np.cos(angles) + r * 0.6, np.full(14, z)], -1)
    parts = [wall(pts, 0.1, h * 0.55, c["body"], 1.0)]
    for p, a in zip(pts[1::2], angles[1::2]):
        parts.append(instance(box((0, 0, 0), 1, 1, 1, c["trim"]), [(p[0], p[1] + 0.09, z)], np.array([0.0]), (0.04, 0.16, h * 0.45)))
    return merge(parts), z + h * 0.55, r * 0.25


BODIES = {"tower": body_tower, "spire": body_spire, "dome": body_dome, "pyramid": body_pyramid, "twisted": body_twisted, "ring": body_ring, "arch": body_arch,
          "meru": body_meru, "dam": body_dam}


def crown_needle(spec, c, z, r):
    return frustum((0, 0, z), 0.03, 0.004, 0.3, 6, c["trim"])


def crown_orb(spec, c, z, r):
    return merge([frustum((0, 0, z), 0.025, 0.015, 0.1, 6, c["trim"]), ellipsoid((0, 0, z + 0.2), (0.1, 0.1, 0.1), 12, 7, c["accent"], 2.0)])


def crown_bowl(spec, c, z, r):
    return merge([frustum((0, 0, z), 0.04, 0.2, 0.12, 16, c["trim"]), ellipsoid((0, 0, z + 0.12), (0.12, 0.12, 0.1), 10, 6, c["accent"], 2.0)])


def crown_wings(spec, c, z, r):
    n = max(3, spec["symmetry"] // 2)
    return merge([blade((0, 0, z), k * 2 * math.pi / n, 0.34, 0.09, -0.35, 3, c["accent"]) for k in range(n)] + [frustum((0, 0, z), 0.03, 0.02, 0.08, 6, c["trim"])])


def crown_beacon(spec, c, z, r):
    return merge([frustum((0, 0, z), 0.06, 0.025, 0.1, 8, c["trim"]), ellipsoid((0, 0, z + 0.14), (0.06, 0.06, 0.07), 8, 5, c["accent"], 2.0)])


CROWNS = {"needle": crown_needle, "orb": crown_orb, "bowl": crown_bowl, "wings": crown_wings, "beacon": crown_beacon}


def orn_ribs(spec, c, z0, z1, r):
    return [frustum((0, 0, z0 + (z1 - z0) * f), r * (1 - spec["taper"] * f) + 0.02, r * (1 - spec["taper"] * f) + 0.02, 0.02, 16, c["trim"], power=4.0) for f in (0.2, 0.4, 0.6, 0.8)]


def orn_balconies(spec, c, z0, z1, r):
    return [frustum((0, 0, z0 + (z1 - z0) * f), r * (1 - spec["taper"] * f) + 0.08, r * (1 - spec["taper"] * f) + 0.07, 0.015, 16, c["stone"]) for f in (0.3, 0.6, 0.9)]


def orn_gardens(spec, c, z0, z1, r):
    out = []
    for f in (0.3, 0.6, 0.9):
        rad = r * (1 - spec["taper"] * f) + 0.08
        out += [ellipsoid((rad * math.cos(k * math.pi / 4), rad * math.sin(k * math.pi / 4), z0 + (z1 - z0) * f + 0.03), (0.045, 0.045, 0.035), 6, 4, c["green"]) for k in range(8)]
    return out


def orn_buttresses(spec, c, z0, z1, r):
    n = spec["symmetry"]
    ang = np.arange(n) * 2 * math.pi / n
    pos = np.stack([np.cos(ang) * (r + 0.03), np.sin(ang) * (r + 0.03), np.full(n, z0)], -1)
    scale = np.tile([0.1, 0.03, (z1 - z0) * 0.6], (n, 1))
    return [instance(box((0, 0, 0), 1, 1, 1, c["trim"]), pos, ang, scale)]


ORNAMENTS = {"ribs": orn_ribs, "balconies": orn_balconies, "gardens": orn_gardens, "buttresses": orn_buttresses}


def build(spec, colors):
    c = colors[spec["style"]][str(spec["tech"])]
    base, z, r = BASES[spec["base"]](spec, c)
    body, top, radius = BODIES[spec["body"]](spec, c, z, r, spec["height"] * 0.62)
    parts = [base, body, CROWNS[spec["crown"]](spec, c, top, radius)]
    for name in spec["ornaments"]:
        parts += ORNAMENTS[name](spec, c, z, top, radius)
    return merge(parts)
