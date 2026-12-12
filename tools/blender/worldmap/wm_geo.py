import math

import numpy as np


STATS = {"instances": 0}


class Part:
    def __init__(self, v, t, smooth, col, kind):
        self.v = np.asarray(v, float).reshape(-1, 3)
        self.t = np.asarray(t, np.int64).reshape(-1, 3)
        self.smooth = np.full(len(self.t), bool(smooth))
        self.col = np.broadcast_to(np.asarray(col, float), (len(self.v), 3)).copy()
        self.kind = np.broadcast_to(np.asarray(kind, float), (len(self.v),)).copy()
        self.mat = np.zeros(len(self.v))

    @property
    def tris(self):
        return len(self.t)


def merge(parts):
    parts = [p for p in parts if p.tris]
    offsets = np.cumsum([0] + [len(p.v) for p in parts[:-1]])
    merged = Part(np.vstack([p.v for p in parts]), np.vstack([p.t + o for p, o in zip(parts, offsets)]), False, 0, 0)
    merged.smooth = np.concatenate([p.smooth for p in parts])
    merged.col = np.vstack([p.col for p in parts])
    merged.kind = np.concatenate([p.kind for p in parts])
    merged.mat = np.concatenate([getattr(p, "mat", np.zeros(len(p.v))) for p in parts])
    return merged


def shift(part, offset):
    moved = Part(part.v + np.asarray(offset, float), part.t, False, part.col, part.kind)
    moved.smooth = part.smooth
    moved.mat = part.mat.copy()
    return moved


def ellipsoid(center, radii, seg, rings, col, kind=0.0):
    lat = np.linspace(0, math.pi, rings + 1)[1:-1]
    ang = np.linspace(0, 2 * math.pi, seg, endpoint=False)
    la, an = np.meshgrid(lat, ang, indexing="ij")
    ring = np.stack([radii[0] * np.sin(la) * np.cos(an), radii[1] * np.sin(la) * np.sin(an), radii[2] * np.cos(la)], -1)
    verts = np.vstack([[0, 0, radii[2]], ring.reshape(-1, 3), [0, 0, -radii[2]]]) + np.asarray(center, float)
    idx = lambda i, j: 1 + i * seg + j % seg
    last = len(verts) - 1
    tris = [(0, idx(0, j), idx(0, j + 1)) for j in range(seg)]
    for i in range(rings - 2):
        for j in range(seg):
            a, b, c, d = idx(i, j), idx(i + 1, j), idx(i + 1, j + 1), idx(i, j + 1)
            tris += [(a, b, c), (a, c, d)]
    tris += [(last, idx(rings - 2, j + 1), idx(rings - 2, j)) for j in range(seg)]
    return Part(verts, tris, True, col, kind)


def frustum(base, r0, r1, h, seg, col, kind=0.0, cap=True, power=2.0):
    ang = np.linspace(0, 2 * math.pi, seg, endpoint=False)
    curve = lambda f: np.sign(f(ang)) * np.abs(f(ang)) ** (2.0 / power)
    ring = lambda r, z: np.stack([r * curve(np.cos), r * curve(np.sin), np.full(seg, z)], -1)
    base = np.asarray(base, float)
    side = Part(np.vstack([ring(r0, 0), ring(r1, h)]) + base, [(j, (j + 1) % seg, seg + (j + 1) % seg) for j in range(seg)]
                + [(j, seg + (j + 1) % seg, seg + j) for j in range(seg)], True, col, kind)
    if not cap or r1 <= 0:
        return side
    top = Part(np.vstack([ring(r1, h) + base, base + [0, 0, h]]), [(seg, j, (j + 1) % seg) for j in range(seg)], False, col, kind)
    return merge([side, top])


def box(base, sx, sy, sz, col, kind=0.0):
    hx, hy = sx / 2, sy / 2
    corners = [(-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)]
    verts = [(x, y, 0) for x, y in corners] + [(x, y, sz) for x, y in corners]
    tris = [(4, 5, 6), (4, 6, 7), (0, 1, 5), (0, 5, 4), (1, 2, 6), (1, 6, 5), (2, 3, 7), (2, 7, 6), (3, 0, 4), (3, 4, 7)]
    return Part(np.asarray(verts, float) + np.asarray(base, float), tris, False, col, kind)


def gable(base, sx, sy, h, col, kind=0.0):
    hx, hy = sx / 2, sy / 2
    verts = [(-hx, -hy, 0), (hx, -hy, 0), (hx, hy, 0), (-hx, hy, 0), (-hx, 0, h), (hx, 0, h)]
    tris = [(0, 1, 5), (0, 5, 4), (2, 3, 4), (2, 4, 5), (3, 0, 4), (1, 2, 5)]
    return Part(np.asarray(verts, float) + np.asarray(base, float), tris, False, col, kind)


def disc(center, radius, seg, col, kind_center, kind_edge=0.0):
    ang = np.linspace(0, 2 * math.pi, seg, endpoint=False)
    ring = np.stack([radius * np.cos(ang), radius * np.sin(ang), np.zeros(seg)], -1)
    part = Part(np.vstack([[0, 0, 0], ring]) + np.asarray(center, float), [(0, 1 + j, 1 + (j + 1) % seg) for j in range(seg)], False, col, kind_edge)
    part.kind[0] = kind_center
    return part


def blade(base, yaw, length, width, droop, segs, col):
    base = np.asarray(base, float)
    d = np.array([math.cos(yaw), math.sin(yaw), 0.0])
    side = np.array([-d[1], d[0], 0.0])
    verts = []
    for s in range(segs + 1):
        t = s / segs
        c = base + d * length * t + np.array([0, 0, length * (0.45 * t - droop * t * t)])
        w = width * (1 - t * 0.85) / 2
        verts += [c - side * w, c + side * w]
    tris = []
    for s in range(segs):
        a = 2 * s
        tris += [(a, a + 2, a + 3), (a, a + 3, a + 1)]
    return Part(verts, tris, False, col, 0.0)


def instance(part, pos, yaw, scale, tint=None):
    k = len(pos)
    STATS["instances"] += k
    cs, sn = np.cos(yaw)[:, None], np.sin(yaw)[:, None]
    v = part.v[None] * np.asarray(scale, float).reshape(k, 1, 3) if np.ndim(scale) else part.v[None] * scale
    x, y = v[..., 0] * cs - v[..., 1] * sn, v[..., 0] * sn + v[..., 1] * cs
    verts = np.stack([x, y, v[..., 2]], -1) + np.asarray(pos, float)[:, None, :]
    n = len(part.v)
    out = Part(verts.reshape(-1, 3), (part.t[None] + (np.arange(k) * n)[:, None, None]).reshape(-1, 3), False, 0, 0)
    colors = part.col[None] * (np.asarray(tint, float)[:, None, :] if tint is not None else 1.0)
    out.col = np.broadcast_to(colors, (k, n, 3)).reshape(-1, 3).copy()
    out.kind = np.tile(part.kind, k)
    out.smooth = np.tile(part.smooth, k)
    out.mat = np.tile(part.mat, k)
    return out


def hip(base, sx, sy, h, col, kind=0.0):
    hx, hy = sx / 2, sy / 2
    verts = [(-hx, -hy, 0), (hx, -hy, 0), (hx, hy, 0), (-hx, hy, 0), (0, 0, h)]
    return Part(np.asarray(verts, float) + np.asarray(base, float), [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)], False, col, kind)


def ribbon(points, width, col, kind):
    p = np.asarray(points, float)
    d = np.gradient(p[:, :2], axis=0)
    d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-9)
    perp = np.stack([-d[:, 1], d[:, 0], np.zeros(len(p))], -1) * width / 2
    verts = np.stack([p + perp, p - perp], 1).reshape(-1, 3)
    tris = [t for s in range(len(p) - 1) for t in ((2 * s, 2 * s + 1, 2 * s + 3), (2 * s, 2 * s + 3, 2 * s + 2))]
    return Part(verts, tris, False, col, kind)


def wall(points, width, height, col, kind=0.0):
    p = np.asarray(points, float)
    seg = p[1:] - p[:-1]
    mid = (p[1:] + p[:-1]) / 2
    length = np.hypot(seg[:, 0], seg[:, 1])
    scale = np.stack([length * 1.05, np.full(len(seg), width), np.full(len(seg), height)], -1)
    return instance(box((0, 0, 0), 1, 1, 1, col, kind), mid, np.arctan2(seg[:, 1], seg[:, 0]), scale)


def rotate_z(part, angle):
    c, s = math.cos(angle), math.sin(angle)
    v = part.v
    turned = Part(np.stack([v[:, 0] * c - v[:, 1] * s, v[:, 0] * s + v[:, 1] * c, v[:, 2]], -1), part.t, False, part.col, part.kind)
    turned.smooth = part.smooth
    turned.mat = part.mat.copy()
    return turned


def torus(center, major, minor, seg, tube, arc, col, kind=0.0):
    closed = arc >= 2 * math.pi - 1e-6
    a = np.linspace(0, arc, seg, endpoint=not closed)
    b = np.linspace(0, 2 * math.pi, tube, endpoint=False)
    aa, bb = np.meshgrid(a, b, indexing="ij")
    ring = major + minor * np.cos(bb)
    verts = np.stack([ring * np.cos(aa), minor * np.sin(bb), ring * np.sin(aa)], -1).reshape(-1, 3) + np.asarray(center, float)
    last = seg if closed else seg - 1
    tris = []
    for i in range(last):
        i2 = (i + 1) % seg
        for j in range(tube):
            j2 = (j + 1) % tube
            p, q, r, s = i * tube + j, i2 * tube + j, i2 * tube + j2, i * tube + j2
            tris += [(p, q, r), (p, r, s)]
    return Part(verts, tris, True, col, kind)
