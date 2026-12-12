import math

import numpy as np

from ck_parts import Part, box, frustum, merge, shift
from ck_shapes import nose_cone, rotated, tube_x


def wing(root_x, span, chords, sweep, z, col):
    root, tip = chords
    verts = []
    for side in (1, -1):
        verts += [(root_x + root / 2, 0, z), (root_x - root / 2, 0, z),
                  (root_x - root / 2 - sweep, side * span, z), (root_x + tip - root / 2 - sweep, side * span, z)]
    tris = [(0, 1, 2), (0, 2, 3), (4, 6, 5), (4, 7, 6)]
    tris += [(a, c, b) for a, b, c in tris]
    return Part(verts, tris, False, col, 0.0)


def fin(x, height, chord, z, col):
    verts = [(x + chord / 2, 0, z), (x - chord / 2, 0, z), (x - chord / 2 - chord * 0.3, 0, z + height),
             (x - chord * 0.1, 0, z + height)]
    tris = [(0, 1, 2), (0, 2, 3), (0, 2, 1), (0, 3, 2)]
    return Part(verts, tris, False, col, 0.0)


def airliner(pal, length=0.03, engines=2, wide=False):
    r = length * (0.06 if wide else 0.045)
    body = tube_x((0, 0, r), r, length * 0.78, 12, pal["plane_white"], cap=False)
    nose = nose_cone((length * 0.39, 0, r), r, length * 0.12, 12, pal["plane_white"])
    tail = rotated(nose_cone((length * 0.39, 0, r), r, length * 0.14, 12, pal["plane_white"]), "z", math.pi)
    wings = wing(length * 0.02, length * 0.5, (length * 0.2, length * 0.07), length * 0.12, r * 0.7, pal["plane_grey"])
    stab = wing(-length * 0.4, length * 0.17, (length * 0.08, length * 0.04), length * 0.05, r * 1.2, pal["plane_grey"])
    tailfin = fin(-length * 0.41, length * 0.16, length * 0.1, r * 1.6, pal["plane_tail"])
    parts = [body, nose, tail, wings, stab, tailfin]
    for k in range(engines):
        y = length * (0.16 + 0.12 * (k // 2)) * (1 if k % 2 == 0 else -1)
        parts.append(tube_x((length * 0.06, y, r * 0.2), r * 0.45, length * 0.09, 10, pal["plane_grey"]))
    return merge(parts)


def turboprop(pal, length=0.02):
    plane = airliner(pal, length, 0)
    r = length * 0.045
    props = []
    for side in (1, -1):
        y = side * length * 0.17
        props.append(tube_x((length * 0.07, y, r * 0.75), r * 0.35, length * 0.12, 8, pal["plane_grey"]))
        props.append(rotated(frustum((0, 0, 0), length * 0.06, length * 0.06, 0.0001, 12, pal["prop_blur"]), "y", math.pi / 2))
        props[-1] = shift(props[-1], (length * 0.135, y, r * 0.75))
    return merge([plane] + props)


def delta_jet(pal, length=0.034):
    r = length * 0.035
    body = tube_x((0, 0, r), r, length * 0.7, 12, pal["plane_white"], cap=False)
    nose = nose_cone((length * 0.35, 0, r), r, length * 0.28, 12, pal["plane_white"])
    wings = wing(-length * 0.12, length * 0.2, (length * 0.42, length * 0.02), length * 0.2, r * 0.6, pal["plane_grey"])
    tailfin = fin(-length * 0.32, length * 0.1, length * 0.12, r * 1.6, pal["plane_tail"])
    return merge([body, nose, wings, tailfin])


def evtol(pal, size=0.006):
    pod = merge([tube_x((0, 0, size * 0.2), size * 0.16, size * 0.6, 10, pal["plane_white"]),
                 nose_cone((size * 0.3, 0, size * 0.2), size * 0.16, size * 0.2, 10, pal["glass_dark"])])
    rotors = []
    for dx, dy in ((0.35, 0.4), (0.35, -0.4), (-0.35, 0.4), (-0.35, -0.4)):
        rotors.append(frustum((dx * size, dy * size, size * 0.34), size * 0.2, size * 0.2, 0.0001, 12, pal["prop_blur"]))
        rotors.append(box((dx * size * 0.5, dy * size * 0.5, size * 0.3), abs(dx) * size, size * 0.04, size * 0.03, pal["plane_grey"]))
    return merge([pod] + rotors)


def drone(pal, size=0.003):
    arms = [rotated(box((0, 0, size * 0.2), size * 1.2, size * 0.08, size * 0.06, pal["plane_grey"]), "z", a)
            for a in (math.pi / 4, -math.pi / 4)]
    rotors = [frustum((math.cos(a) * size * 0.6, math.sin(a) * size * 0.6, size * 0.26), size * 0.25, size * 0.25,
                      0.0001, 10, pal["prop_blur"]) for a in np.arange(4) * math.pi / 2 + math.pi / 4]
    return merge(arms + rotors + [box((0, 0, size * 0.12), size * 0.3, size * 0.3, size * 0.16, pal["car_paints"][0])])
