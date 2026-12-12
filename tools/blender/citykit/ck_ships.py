import numpy as np

from ck_parts import Part, box, frustum, merge, shift
from ck_shapes import tint, tube_x


def hull(length, beam, depth, bottom, top):
    hl, hb = length / 2, beam / 2
    deck = [(-hl, -hb), (hl * 0.62, -hb), (hl, 0), (hl * 0.62, hb), (-hl, hb)]
    keel = [(x * 0.94, y * 0.7) for x, y in deck]
    verts = [(x, y, depth) for x, y in deck] + [(x, y, 0.0) for x, y in keel]
    n = len(deck)
    tris = [(0, 1, 4), (1, 3, 4), (1, 2, 3)]
    for k in range(n):
        a, b = k, (k + 1) % n
        tris += [(a, n + a, n + b), (a, n + b, b)]
    part = Part(verts, tris, False, top, 0.0)
    part.col[n:] = bottom
    return part


def container_stacks(length, beam, z, pal, rng):
    parts = []
    cols = int(length / 0.0065)
    for i in range(cols):
        for j in range(3):
            h = rng.integers(2, 5)
            col = pal["container_colors"][rng.integers(len(pal["container_colors"]))]
            x = -length / 2 + (i + 0.5) * length / cols
            parts.append(box((x, (j - 1) * beam / 3.2, z), length / cols * 0.92, beam / 3.4, 0.0016 * h, col))
    return merge(parts)


def superstructure(x, beam, height, pal):
    return merge([box((x, 0, 0), beam * 0.35, beam * 0.92, height, pal["ship_white"]),
                  box((x, 0, height * 0.75), beam * 0.37, beam * 0.94, height * 0.12, pal["glass_dark"]),
                  frustum((x - beam * 0.25, 0, 0), beam * 0.08, beam * 0.07, height * 1.2, 8, pal["funnel"])])


def container_ship(pal, rng, length=0.09):
    beam, depth = length * 0.15, length * 0.06
    base = hull(length, beam, depth, pal["hull_red"], pal["hull_dark"])
    deck = shift(container_stacks(length * 0.62, beam, 0, pal, rng), (length * 0.06, 0, depth))
    top = shift(superstructure(-length * 0.4, beam, depth * 1.6, pal), (0, 0, depth))
    return merge([base, deck, top])


def tanker(pal, length=0.085):
    beam, depth = length * 0.17, length * 0.06
    base = hull(length, beam, depth, pal["hull_red"], pal["hull_dark"])
    pipes = [box((x, 0, depth), 0.001, beam * 0.6, 0.0008, pal["deck_pipe"]) for x in np.linspace(-0.28, 0.32, 9) * length]
    walk = box((0, 0, depth), length * 0.7, 0.0012, 0.0006, pal["deck_pipe"])
    top = shift(superstructure(-length * 0.42, beam, depth * 1.4, pal), (0, 0, depth))
    return merge([base, walk, top] + pipes)


def bulk_carrier(pal, length=0.08):
    beam, depth = length * 0.16, length * 0.06
    base = hull(length, beam, depth, pal["hull_red"], pal["hull_blue"])
    hatches = [box((x, 0, depth), length * 0.08, beam * 0.7, 0.0012, pal["hatch"]) for x in np.linspace(-0.25, 0.3, 6) * length]
    top = shift(superstructure(-length * 0.41, beam, depth * 1.5, pal), (0, 0, depth))
    return merge([base, top] + hatches)


def ferry(pal, length=0.05):
    beam, depth = length * 0.2, length * 0.05
    base = hull(length, beam, depth, pal["hull_blue"], pal["ship_white"])
    decks = [box((-length * 0.05, 0, depth + k * depth * 0.6), length * (0.7 - 0.12 * k), beam * 0.9, depth * 0.6,
                 pal["ship_white"] if k % 2 == 0 else pal["glass_dark"]) for k in range(4)]
    return merge([base] + decks + [frustum((-length * 0.15, 0, depth * 3.2), beam * 0.1, beam * 0.08, depth, 8, pal["funnel"])])


def fishing_boat(pal, length=0.016):
    beam, depth = length * 0.3, length * 0.12
    base = hull(length, beam, depth, pal["hull_red"], pal["boat_blue"])
    cabin = box((-length * 0.15, 0, depth), length * 0.25, beam * 0.6, depth * 1.2, pal["ship_white"])
    mast = frustum((length * 0.1, 0, depth), 0.0002, 0.0001, length * 0.4, 4, pal["deck_pipe"])
    return merge([base, cabin, mast])


def warship(pal, length=0.06):
    beam, depth = length * 0.12, length * 0.06
    base = hull(length, beam, depth, pal["navy_grey"], pal["navy_grey"])
    tower = box((-length * 0.05, 0, depth), length * 0.22, beam * 0.7, depth * 1.6, tint(pal["navy_grey"], 1.1))
    mast = frustum((-length * 0.05, 0, depth * 2.6), beam * 0.08, beam * 0.02, depth * 1.4, 6, pal["navy_grey"])
    gun = box((length * 0.3, 0, depth), length * 0.06, beam * 0.3, depth * 0.4, tint(pal["navy_grey"], 0.85))
    return merge([base, tower, mast, gun])
