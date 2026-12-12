import math

import numpy as np

from wm_geo import ribbon


def outline(rng, radius, wobble):
    phases = rng.uniform(0, 2 * math.pi, 4)
    amps = wobble * np.array([0.5, 0.3, 0.2, 0.12])
    return lambda ang: radius * (1 + sum(a * np.sin((k + 2) * ang + p) for k, (a, p) in enumerate(zip(amps, phases))))


def arterials(rng, edge, count, bend):
    roads = []
    base = rng.uniform(0, 2 * math.pi)
    for k in range(count):
        ang = base + k * 2 * math.pi / count + rng.uniform(-0.25, 0.25)
        t = np.linspace(0, 1, 14)
        reach = float(edge(ang)) * 1.08
        curve = ang + bend * np.sin(t * math.pi * rng.uniform(0.6, 1.4)) * rng.choice([-1, 1])
        roads.append(np.stack([np.cos(curve) * t * reach, np.sin(curve) * t * reach], -1))
    return roads


def ring_road(edge, share):
    ang = np.linspace(0, 2 * math.pi, 48)
    r = edge(ang) * share
    return np.stack([np.cos(ang) * r, np.sin(ang) * r], -1)


def segment_distance(points, line):
    a, b = line[:-1], line[1:]
    d = b - a
    rel = points[:, None, :] - a[None]
    t = np.clip((rel * d[None]).sum(-1) / np.maximum((d * d).sum(-1), 1e-12)[None], 0, 1)
    gap = rel - t[..., None] * d[None]
    return np.sqrt((gap ** 2).sum(-1)).min(1)


def districts(rng, radius, count, order):
    seeds = rng.uniform(-radius, radius, (count, 2))
    seeds[0] = (0, 0)
    yaws = rng.uniform(0, math.pi / 2, count) * order + rng.uniform(0, math.pi / 2)
    return seeds, yaws


def lot_grid(radius, spacing, yaw):
    n = int(radius * 1.5 / spacing) + 1
    i, j = np.meshgrid(np.arange(-n, n + 1), np.arange(-n, n + 1))
    c, s = math.cos(yaw), math.sin(yaw)
    x, y = (i * c - j * s) * spacing, (i * s + j * c) * spacing
    return np.stack([x.ravel(), y.ravel()], -1), np.stack([i.ravel(), j.ravel()], -1)


def street_mask(ij, block, rng):
    off = rng.integers(0, block, 2)
    return ((ij[:, 0] + off[0]) % block != 0) & ((ij[:, 1] + off[1]) % block != 0)


def wave_field(rng, scale, waves=6):
    dirs = rng.uniform(0, 2 * math.pi, waves)
    freqs = rng.uniform(0.6, 1.6, waves) / scale
    phases = rng.uniform(0, 2 * math.pi, waves)
    def field(p):
        proj = p[0] * np.cos(dirs) + p[1] * np.sin(dirs)
        return float(np.mean(np.sin(proj * freqs * 2 * math.pi + phases)))
    return field


def lots(rng, spec, roads):
    edge = outline(rng, spec["radius"], spec["wobble"])
    seeds, yaws = districts(rng, spec["radius"], spec["districts"], spec["grid_order"])
    found = []
    for k, (seed, yaw) in enumerate(zip(seeds, yaws)):
        pts, ij = lot_grid(spec["radius"], spec["spacing"], yaw)
        pts = pts + rng.uniform(-0.5, 0.5, 2) * spec["spacing"]
        owner = np.argmin(((pts[:, None] - seeds[None]) ** 2).sum(-1), 1)
        r = np.hypot(pts[:, 0], pts[:, 1])
        keep = (owner == k) & (r < edge(np.arctan2(pts[:, 1], pts[:, 0]))) & street_mask(ij, spec["block"], rng)
        pts = pts[keep]
        clear = np.min([segment_distance(pts, line) for line in roads], 0) > spec["road_clear"]
        found += [(p, yaw) for p in pts[clear]]
    return found, edge


def density_at(p, spec, field):
    r = math.hypot(p[0], p[1]) / spec["radius"]
    return math.exp(-r * r * spec["falloff"]) + spec["patchiness"] * field(p)


def road_parts(roads, widths, col):
    parts = []
    for line, width in zip(roads, widths):
        pts = np.column_stack([line, np.full(len(line), 0.0012)])
        road = ribbon(pts, width, col, 0.0)
        road.mat = np.full(len(road.v), 7.0)
        parts.append(road)
    return parts
