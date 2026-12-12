import math

import numpy as np

from ck_parts import merge, shift
from ck_trees import tagged, tree


def torus_scatter(size, gap, rng, tries=30):
    cell = gap / math.sqrt(2)
    n = int(math.ceil(size / cell))
    grid = -np.ones((n, n), int)
    points = []
    for _ in range(int(size * size / (gap * gap) * tries)):
        p = rng.uniform(0, size, 2)
        gx, gy = int(p[0] / cell) % n, int(p[1] / cell) % n
        if near_any(points, grid, (gx, gy), p, (size, gap, n)):
            continue
        grid[gx, gy] = len(points)
        points.append(p)
    return np.asarray(points) - size / 2


def near_any(points, grid, cell, p, dims):
    size, gap, n = dims
    for dx in range(-2, 3):
        for dy in range(-2, 3):
            k = grid[(cell[0] + dx) % n, (cell[1] + dy) % n]
            if k >= 0:
                d = np.abs(points[k] - p)
                d = np.minimum(d, size - d)
                if d @ d < gap * gap:
                    return True
    return False


def periodic_field(rng, size, waves=5):
    kx = rng.integers(1, 4, waves)
    ky = rng.integers(-3, 4, waves)
    ph = rng.uniform(0, 2 * math.pi, waves)
    return lambda p: float(np.mean(np.sin(2 * math.pi * (kx * p[0] + ky * p[1]) / size + ph)))


def forest_tile(spec, pal, seed, detail):
    rng = np.random.default_rng(seed)
    points = torus_scatter(spec["tile"], spec["gap"], rng)
    tall, mix = periodic_field(rng, spec["tile"]), periodic_field(rng, spec["tile"])
    weights = np.asarray(spec["weights"], float)
    parts = []
    for p in points:
        h = spec["height"] * (1 + spec["height_var"] * tall(p)) * rng.uniform(0.82, 1.12)
        w = weights * np.exp(spec["mix_var"] * mix(p) * np.linspace(1, -1, len(weights)))
        kind = spec["kinds"][rng.choice(len(weights), p=w / w.sum())]
        rank = rng.uniform()
        parts.append(tagged(shift(tree(kind, h, pal, rng, detail), (p[0], p[1], 0)), rank))
    return merge(parts)
