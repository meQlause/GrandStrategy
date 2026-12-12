import math

import numpy as np

from ck_parts import ellipsoid, frustum, mat, merge, shift
from wm_geo import blade

SEGMENTS = {"high": (8, 5, 7), "low": (6, 3, 4)}


def jitter_color(col, rng, amount):
    tone = np.asarray(col) * rng.uniform(1 - amount, 1 + amount)
    hue = rng.uniform(-amount, amount) * np.array([0.6, -0.2, 0.4])
    return np.clip(tone * (1 + hue), 0, 1)


def crown_shade(part, z0, z1, low, high):
    t = np.clip((part.v[:, 2] - z0) / max(z1 - z0, 1e-9), 0, 1)
    part.col *= (low + (high - low) * t)[:, None]
    return part


def lumpy(part, center, amount, seed):
    rng = np.random.default_rng(seed)
    rel = part.v - np.asarray(center)
    dirs = rng.normal(size=(3, 3))
    wave = sum(np.sin(rel @ d * 9.0 + rng.uniform(0, 6)) for d in dirs) / 3
    part.v = np.asarray(center) + rel * (1 + amount * wave)[:, None]
    return part


def broadleaf(h, pal, rng, detail):
    seg, rings, _ = SEGMENTS[detail]
    leaf = jitter_color(pal["leaf"][rng.integers(len(pal["leaf"]))], rng, 0.14)
    seed = int(rng.integers(1 << 30))
    lobes = [((0, 0, h * 0.6), (h * 0.36, h * 0.36, h * 0.3))]
    if detail == "high":
        lobes += [((h * 0.16, h * 0.08, h * 0.7), (h * 0.22, h * 0.22, h * 0.2)),
                  ((-h * 0.14, -h * 0.1, h * 0.68), (h * 0.22, h * 0.22, h * 0.2))]
    crowns = [lumpy(ellipsoid(c, r, seg, rings, leaf), c, 0.12 if detail == "high" else 0.0, seed + k)
              for k, (c, r) in enumerate(lobes)]
    crown = mat(crown_shade(merge(crowns), h * 0.3, h * 0.95, 0.55, 1.2), "leaf")
    trunk = mat(frustum((0, 0, 0), h * 0.06, h * 0.04, h * 0.42, 5 if detail == "high" else 4, pal["trunk"]), "bark")
    return merge([trunk, crown])


def conifer(h, pal, rng, detail):
    seg = 9 if detail == "high" else 6
    tiers = 4 if detail == "high" else 2
    leaf = jitter_color(pal["needle"][rng.integers(len(pal["needle"]))], rng, 0.12)
    parts = [mat(frustum((0, 0, 0), h * 0.04, h * 0.03, h * 0.16, 4, pal["trunk"]), "bark")]
    for k in range(tiers):
        t = k / tiers
        z = h * (0.1 + 0.62 * t)
        tier = frustum((0, 0, z), h * 0.27 * (1 - 0.55 * t), h * 0.015, h * (0.9 - z / h), seg, leaf)
        parts.append(mat(crown_shade(tier, z, h, 0.6, 1.15), "leaf"))
    return merge(parts)


def palm(h, pal, rng, detail):
    fronds, steps = (9, 4) if detail == "high" else (6, 2)
    frond = jitter_color(pal["frond"][rng.integers(len(pal["frond"]))], rng, 0.12)
    lean = rng.uniform(-0.12, 0.12) * h
    trunk = frustum((0, 0, 0), h * 0.035, h * 0.03, h * 0.82, 5 if detail == "high" else 4, pal["trunk_pale"])
    trunk.v[:, 0] += lean * (trunk.v[:, 2] / (h * 0.82)) ** 2
    top = (lean, 0, h * 0.82)
    turns = rng.uniform(0, 0.6, 9)[:fronds]
    leaves = [blade(top, k * 2 * math.pi / fronds + turns[k], h * 0.38, h * 0.13, 0.9, steps, frond)
              for k in range(fronds)]
    return merge([mat(trunk, "bark")] + [mat(crown_shade(f, h * 0.55, h * 0.95, 0.65, 1.15), "leaf") for f in leaves])


TREE_KINDS = {"broadleaf": broadleaf, "conifer": conifer, "palm": palm}


def tree(kind, h, pal, rng, detail="low"):
    return TREE_KINDS[kind](h, pal, rng, detail)


def tagged(part, value):
    part.kind = np.full(len(part.v), float(value))
    return part


def scatter(radius, count, min_gap, rng):
    points = []
    tries = 0
    while len(points) < count and tries < count * 40:
        tries += 1
        r = radius * math.sqrt(rng.uniform(0, 1))
        a = rng.uniform(0, 2 * math.pi)
        p = (r * math.cos(a), r * math.sin(a))
        if all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > min_gap * min_gap for q in points):
            points.append(p)
    return points


def clump(spec, pal, rng, detail="low"):
    parts = []
    for x, y in scatter(spec["radius"], spec["count"], spec["gap"], rng):
        h = spec["height"] * rng.uniform(0.7, 1.15) * (1 - 0.35 * math.hypot(x, y) / spec["radius"])
        kind = rng.choice(spec["kinds"], p=spec["weights"])
        parts.append(shift(tree(kind, h, pal, rng, detail), (x, y, 0)))
    return merge(parts)
