import math

from uk_geo import loft, prism_xy
from uk_shapes import place, solid


def aircraft(model, spot, size, yaw=0.0, tail="canvas", fine=None):
    fine = model.want(1) if fine is None else fine
    half = size / 2
    wing = [
        (0.12, 0.08),
        (-0.1, 0.5),
        (-0.18, 0.5),
        (-0.1, 0.08),
        (-0.1, -0.08),
        (-0.18, -0.5),
        (-0.1, -0.5),
        (0.12, -0.08),
    ]
    fin = [(-0.36, 0.05), (-0.44, 0.19), (-0.5, 0.19), (-0.47, 0.05), (-0.47, -0.05), (-0.5, -0.19), (-0.44, -0.19)]
    fin.append((-0.36, -0.05))
    for outline, high in ((wing, 0.07), (fin, 0.1)):
        points = [(pos * size, lat * size, high * size) for pos, lat in outline]
        faces = [tuple(range(len(points)))] if not fine else None
        if faces:
            model.add((place(points, spot, yaw), faces), "paint")
        else:
            rings = [place(points, spot, yaw), place([(a, b, c + size * 0.02) for a, b, c in points], spot, yaw)]
            model.add(loft(rings), "paint")
    if not fine:
        hull = [
            (half, 0, 0.08 * size),
            (0.4 * size, 0.05 * size, 0),
            (-half, 0, 0.1 * size),
            (0.4 * size, -0.05 * size, 0),
        ]
        hull.append((0.2 * size, 0, 0.14 * size))
        model.add((place(hull, spot, yaw), [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]), "paint")
    else:
        rings = []
        for station, radius in ((0.5, 0.012), (0.42, 0.044), (-0.25, 0.05), (-0.5, 0.014)):
            ring = []
            for index in range(6):
                angle = math.tau * index / 6
                ring.append(
                    (station * size, radius * size * math.cos(angle), (0.085 + radius * math.sin(angle)) * size)
                )
            rings.append(place(ring, spot, yaw))
        model.add(loft(rings), "paint")
    points = [(-0.33, 0.12), (-0.5, 0.3), (-0.43, 0.3), (-0.24, 0.12)]
    edge = 0.012 * size
    rings = [place([(pos * size, lat, high * size) for pos, high in points], spot, yaw) for lat in (-edge, edge)]
    model.add(loft(rings) if fine else (rings[0] + rings[1], [(0, 1, 2, 3), (7, 6, 5, 4)]), tail)
    if fine and model.want(2):
        for side in (-1, 1):
            center = place([(0.02 * size, side * 0.2 * size, 0.05 * size)], spot, yaw)[0]
            model.panel(center, (0.11 * size, 0.045 * size, 0.045 * size), "metal_dark", rot=(0, 0, yaw))


def lorry(model, spot, size, yaw=0.0, cargo="canvas"):
    front = place([(size * 0.38, 0, 0)], spot, yaw)[0]
    back = place([(-size * 0.12, 0, size * 0.05)], spot, yaw)[0]
    solid(model, front, (size * 0.22, size * 0.24, size * 0.26), "paint", yaw)
    solid(model, back, (size * 0.72, size * 0.26, size * 0.3), cargo, yaw)


def boat(model, spot, size, yaw=0.0, hull="glass", cabin="paint"):
    beam = size * 0.14
    outline = [(-0.5, -beam), (0.2, -beam), (0.5, 0), (0.2, beam), (-0.5, beam)]
    low = [(pos * size * 0.92, lat * 0.75, 0) for pos, lat in outline]
    high = [(pos * size, lat, size * (0.12 + 0.05 * max(pos, 0))) for pos, lat in outline]
    model.add(loft([place(low, spot, yaw), place(high, spot, yaw)]), hull)
    deck = [(pos * size * 0.9, lat * 0.78, size * (0.125 + 0.05 * max(pos, 0))) for pos, lat in outline]
    if model.want(1):
        model.add((place(deck, spot, yaw), [tuple(range(5))]), "steel_bare")
    house = place([(-size * 0.2, 0, size * 0.12)], spot, yaw)[0]
    solid(model, house, (size * 0.24, beam * 1.2, size * 0.17), cabin, yaw, 0.9)
    if model.want(2):
        top = (house[0], house[1], house[2] + size * 0.17)
        solid(model, top, (size * 0.28, beam * 1.4, size * 0.03), "canvas", yaw)
        mast = place([(size * 0.12, 0, size * 0.12)], spot, yaw)[0]
        model.rod(mast, (mast[0], mast[1], mast[2] + size * 0.42), size * 0.014, "metal_dark", True)
        tip = place([(size * 0.4, 0, size * 0.42)], spot, yaw)[0]
        model.rod((mast[0], mast[1], mast[2] + size * 0.05), tip, size * 0.011, "metal_dark", True)


def slab(model, outline, base, top, material):
    model.add(prism_xy(outline, base, top), material)
