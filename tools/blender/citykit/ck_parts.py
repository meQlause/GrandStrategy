import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "worldmap"))

from wm_geo import Part, box, ellipsoid, frustum, gable, hip, merge, rotate_z, shift


MAT = {"plain": 0, "facade": 1, "window": 2, "roof_tile": 3, "roof_flat": 4, "leaf": 5, "bark": 6,
       "asphalt": 7, "concrete": 8, "glass": 9, "paint": 10}


def mat(part, name):
    part.mat = np.full(len(part.v), float(MAT[name]))
    return part


def shaded_box(size, col, ground_shade, kind="facade"):
    part = box((0, 0, 0), size[0], size[1], size[2], col)
    low = part.v[:, 2] < 1e-9
    part.col[low] = np.asarray(col) * ground_shade
    return mat(part, kind)


def side_quads(a, b, bands):
    verts, tris, cols, mats = [], [], [], []
    for z0, z1, col, kind in bands:
        n = len(verts)
        verts += [(a[0], a[1], z0), (b[0], b[1], z0), (b[0], b[1], z1), (a[0], a[1], z1)]
        tris += [(n, n + 1, n + 2), (n, n + 2, n + 3)]
        cols += [col] * 4
        mats += [MAT[kind]] * 4
    return verts, tris, cols, mats


def floor_bands(height, wall, window, style):
    floors = max(1, int(round(height / style["floor_h"])))
    fh = height / floors
    bands = []
    for f in range(floors):
        z0 = f * fh
        ao = style["ground_shade"] + (1 - style["ground_shade"]) * min(1.0, (z0 + fh) / max(height, 1e-6) * 1.6)
        sill = z0 + fh * (1 - style["window_share"])
        tone = np.asarray(wall) * ao
        glass = (np.asarray(window) * 0.6 + np.asarray(wall) * 0.4) * ao
        bands += [(z0, sill, tone, "facade"), (sill, z0 + fh, glass, "window")]
    if bands:
        bands.append((height - fh * 0.15, height, np.asarray(wall), "facade"))
    return bands


def facade_box(size, wall, window, style):
    sx, sy, sz = size
    hx, hy = sx / 2, sy / 2
    corners = [(-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)]
    bands = floor_bands(sz, wall, window, style)
    verts, tris, cols, mats = [], [], [], []
    for k in range(4):
        v, t, c, m = side_quads(corners[k], corners[(k + 1) % 4], bands)
        tris += [(i + len(verts), j + len(verts), q + len(verts)) for i, j, q in t]
        verts += v
        cols += c
        mats += m
    sides = Part(verts, tris, False, np.asarray(cols), 0.0)
    sides.mat = np.asarray(mats, float)
    top = mat(box((0, 0, sz - 1e-5), sx, sy, 1e-5, wall), "roof_flat")
    return merge([sides, top])


def body(size, wall, style):
    if style.get("detail", "low") == "high" and size[2] > style["floor_h"] * 0.8:
        return facade_box(size, wall, style["window"], style)
    return shaded_box(size, wall, style["ground_shade"])


def placed(part, pos, yaw):
    return shift(rotate_z(part, yaw), (pos[0], pos[1], 0.0))


def pitched_house(size, wall, roof, style):
    sx, sy, sz = size
    walls = body((sx, sy, sz), wall, style)
    over = style["overhang"]
    rise = min(sx, sy) * style["roof_pitch"]
    if style["roof"] == "gable":
        top = gable((0, 0, sz), sx * over, sy * over, rise, roof)
    else:
        top = hip((0, 0, sz), sx * over, sy * over, rise, roof)
    return merge([walls, mat(top, "roof_tile")])


def flat_block(size, wall, roof, style):
    sx, sy, sz = size
    walls = body((sx, sy, sz), wall, style)
    cap = mat(box((0, 0, sz), sx * 1.02, sy * 1.02, sz * 0.04 + 0.001, roof), "roof_flat")
    parts = [walls, cap]
    if style.get("detail", "low") == "high":
        parts += roof_clutter(sx, sy, sz + sz * 0.04 + 0.001, roof)
    return merge(parts)


def roof_clutter(sx, sy, z, roof):
    dark = np.asarray(roof) * 0.78
    return [mat(box((sx * 0.2, -sy * 0.15, z), sx * 0.26, sy * 0.24, 0.0035, dark), "concrete"),
            mat(box((-sx * 0.22, sy * 0.18, z), sx * 0.12, sy * 0.12, 0.0025, np.asarray(roof) * 1.1), "concrete"),
            mat(frustum((-sx * 0.2, -sy * 0.22, z), sx * 0.07, sx * 0.07, 0.004, 8, dark), "concrete")]


def courtyard_block(size, wall, roof, style):
    sx, sy, sz = size
    wing = min(sx, sy) * 0.3
    pieces = []
    for dx, dy, wx, wy in ((0, (sy - wing) / 2, sx, wing), (0, -(sy - wing) / 2, sx, wing),
                           ((sx - wing) / 2, 0, wing, sy - 2 * wing), (-(sx - wing) / 2, 0, wing, sy - 2 * wing)):
        piece = pitched_house((wx, wy, sz), wall, roof, {**style, "roof": "gable"})
        if wx < wy:
            piece = rotate_z(pitched_house((wy, wx, sz), wall, roof, {**style, "roof": "gable"}), math.pi / 2)
        pieces.append(shift(piece, (dx, dy, 0)))
    return merge(pieces)


def tower(size, wall, roof, style):
    sx, sy, sz = size
    tiers = [(1.0, 0.62), (0.82, 0.26), (0.62, 0.12)]
    parts, z = [], 0.0
    for scale, share in tiers:
        h = sz * share
        parts.append(shift(body((sx * scale, sy * scale, h), wall, style), (0, 0, z)))
        z += h
    parts.append(mat(box((0, 0, z), sx * 0.5, sy * 0.5, sz * 0.02 + 0.001, roof), "roof_flat"))
    parts.append(mat(frustum((0, 0, z), sx * 0.04, sx * 0.01, sz * 0.12, 5, roof), "concrete"))
    return merge(parts)


def slab(size, wall, roof, style):
    sx, sy, sz = size
    walls = body((sx, sy * 0.45, sz), wall, style)
    cap = mat(box((0, 0, sz), sx * 1.02, sy * 0.47, sz * 0.03 + 0.001, roof), "roof_flat")
    return merge([walls, cap])


def warehouse(size, wall, roof, style):
    sx, sy, sz = size
    walls = shaded_box((sx, sy, sz * 0.6), wall, style["ground_shade"])
    tooth = mat(rotate_z(gable((0, 0, sz * 0.6), sy, sx / 4, sz * 0.25, roof), math.pi / 2), "roof_flat")
    teeth = [shift(tooth, (-sx / 2 + sx * (k + 0.5) / 4, 0, 0)) for k in range(4)]
    return merge([walls] + teeth)
