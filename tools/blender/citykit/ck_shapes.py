import math

import numpy as np

from ck_parts import MAT, Part, box, ellipsoid, frustum, mat, merge, shift


def rotated(part, axis, angle):
    c, s = math.cos(angle), math.sin(angle)
    i, j = {"x": (1, 2), "y": (2, 0), "z": (0, 1)}[axis]
    v = part.v.copy()
    a, b = v[:, i].copy(), v[:, j].copy()
    v[:, i], v[:, j] = a * c - b * s, a * s + b * c
    out = Part(v, part.t, False, part.col, part.kind)
    out.smooth = part.smooth
    out.mat = part.mat.copy()
    return out


def tube_x(center, radius, length, seg, col, cap=True):
    body = frustum((0, 0, -length / 2), radius, radius, length, seg, col, cap=cap)
    return shift(rotated(body, "y", math.pi / 2), center)


def slab(center, sx, sy, sz, col):
    return box((center[0], center[1], center[2]), sx, sy, sz, col)


def tagged_kind(part, value):
    part.kind = np.full(len(part.v), float(value))
    return part


def tint(col, factor):
    return np.clip(np.asarray(col) * factor, 0, 1)


def nose_cone(center, radius, length, seg, col):
    cone = frustum((0, 0, 0), radius, radius * 0.08, length, seg, col)
    return shift(rotated(cone, "y", math.pi / 2), center)


def blob(center, radii, col, seg=10, rings=6):
    return ellipsoid(center, radii, seg, rings, col)


def row(part, count, step, axis=0):
    offs = np.zeros(3)
    parts = []
    for k in range(count):
        offs[axis] = (k - (count - 1) / 2) * step
        parts.append(shift(part, tuple(offs)))
    return merge(parts)
