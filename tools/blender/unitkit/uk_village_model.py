import math
import random

from uk_region_kit import cottage, grove, mark, pagoda_roof, panes, steeple, tank, trim
from uk_region_east import joglo
from uk_shapes import between, dome, gable, hip, place, sheet, solid, turned

LOTS = [(-28, 13), (-10, 14), (10, 13), (28, 14), (-28, -13), (-9, -14), (11, -13), (28, -14)]


def village(model):
    rng = random.Random(model.spec["seed"])
    model.floor = 0.0
    road = "metal_dark" if model.spec["region"] == "east_asia" else "rubber"
    solid(model, (0, 0, 0), (82, 4.6, 0.3), road)
    solid(model, (0.6, 0, 0), (4, 47, 0.26), road)
    BUILDERS[model.spec["region"]](model, rng)


def yard(model, spot, size, material="sensor", yaw=0.0):
    points = [
        (-0.5, -0.42),
        (-0.4, -0.5),
        (0.42, -0.5),
        (0.5, -0.4),
        (0.5, 0.42),
        (0.4, 0.5),
        (-0.42, 0.5),
        (-0.5, 0.4),
    ]
    points = [(pos * size[0], lat * size[1], 0) for pos, lat in points]
    model.add((place(points, spot, yaw), [tuple(range(8))]), material)


def crops(model, spot, size, rows, shades, yaw=0.0):
    solid(model, spot, (size[0], size[1], 0.24), shades[0], yaw)
    for index in range(rows):
        lat = size[1] * ((index + 0.5) / rows - 0.5)
        center = place([(0, lat, 0.24)], spot, yaw)[0]
        if model.want(1) and model.thrift < 3:
            solid(model, center, (size[0] * 0.94, size[1] / rows * 0.55, 0.5), shades[1], yaw)
        else:
            sheet(model, (center[0], center[1], 0.32), (size[0] * 0.94, size[1] / rows * 0.55), shades[1], yaw)


def americas(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (2, 7):
            continue
        yard(model, (east, north, 0.12), (15, 15))
        yaw = 0 if index % 2 else math.pi
        cottage(model, (east, north, 0), (10.6, 6, 3.6), "canvas", yaw, 0.38)
        wing = (east + (3.4 if index % 2 else -3.4), north - 3.2 * (1 if north > 0 else -1), 0)
        cottage(model, wing, (5.4, 5, 3.4), "canvas", math.pi / 2, 0.4)
        if model.want(1):
            solid(model, (east, north + 3.4 * (-1 if north > 0 else 1), 2.8), (9, 1.6, 0.3), "steel_bare")
    barn(model, (10.5, 13.5, 0))
    for lane in (0, 1):
        turned(model, (20 + lane * 4.4, 17, 0), [(1.9, 0), (1.9, 10 - lane * 2), (0, 12.4 - lane * 2)], "steel_bare")
    windpump(model, (18.5, 7.4, 0))
    crops(model, (29, -14, 0), (17, 15), 6, ("rubber", "metal_dark"))
    grove(model, [(-18.6, 19), (-18.8, -18.6), (1, -19.4), (19.4, -8)], 9, rng)


def barn(model, spot):
    east, north, _ = spot
    solid(model, spot, (12, 9, 4.6), "glass")
    points = []
    for side in (-1, 1):
        points += [(side * 6.4, lat, high) for lat, high in ((-5, 4.4), (-3.4, 7.4), (0, 9), (3.4, 7.4), (5, 4.4))]
    points = place(points, spot)
    faces = [(index, index + 1, index + 6, index + 5) for index in range(4)]
    model.add((points, faces), "metal_dark")
    model.add((points, [(0, 4, 3, 2, 1), (5, 6, 7, 8, 9)]), "glass")
    panes(model, spot, (3.4, 12.6, 3.6), "paint", True)


def windpump(model, spot):
    east, north, _ = spot
    if model.want(1):
        for pos, lat in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            between(
                model,
                (east + pos * 1.3, north + lat * 1.3, 0),
                (east + pos * 0.2, north + lat * 0.2, 10),
                (0.22, 0.22),
                "steel_bare",
            )
        for turn in range(4):
            model.panel((east - 0.5, north, 10.4), (0.14, 4.4, 0.7), "steel_bare", rot=(turn * math.pi / 4, 0, 0))
        model.panel((east + 1.2, north, 10.4), (2, 0.14, 1), "canvas")


def east_asia(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (1, 7):
            continue
        flip = 1 if north > 0 else -1
        yard(model, (east, north, 0.12), (16.4, 16.4), "steel_bare")
        main = (east, north + flip * 4.2, 0)
        solid(model, main, (12, 5, 3.4), "paint")
        pagoda_roof(model, (main[0], main[1], 3.3), (14.6, 7.8, 3.2), "canvas", 0.9, 0.8)
        trim(model, (main[0], main[1], 0.8), (12.2, 5.2, 1.7), "rubber")
        if model.want(1) or index % 2:
            side = (east + (5 if index % 2 else -5), north - flip * 2.4, 0)
            solid(model, side, (4, 6.6, 2.8), "paint")
            pagoda_roof(model, (side[0], side[1], 2.7), (8.4, 6, 2.4), "canvas", 0.8, 0.8, math.pi / 2)
        if model.want(1) and model.thrift < 4:
            solid(model, (east, north - flip * 7.6, 0), (15.2, 0.5, 1.7), "paint")
            solid(model, (east + 7.6, north, 0), (0.5, 15, 1.7), "paint")
            solid(model, (east - 7.6, north, 0), (0.5, 15, 1.7), "paint")
            panes(model, (east, north - flip * 7.6, 0), (2.4, 0.6, 1.7), "rubber")
    shrine_gate(model, (-10, 14, 0))
    for lane in range(3 if model.want(1) else 2):
        solid(model, (22 + lane * 6.4, -14, 0), (5.8, 16, 0.4 + 0.3 * lane), "sensor")
        sheet(model, (22 + lane * 6.4, -14, 0.5 + 0.3 * lane), (4.8, 15), "glass")
    grove(model, [(-19, 19), (0.4, 20), (19.4, 18), (-18.6, -19), (1.4, -19.6)], 8.5, rng)


def shrine_gate(model, spot):
    east, north, _ = spot
    yard(model, (east, north, 0.12), (16, 17))
    solid(model, (east, north + 3, 0), (9, 7, 0.8), "steel_bare")
    solid(model, (east, north + 3, 0.8), (7, 5, 3), "rubber")
    pagoda_roof(model, (east, north + 3, 3.7), (11.4, 9, 2.4), "canvas", 1.2, 0.7)
    solid(model, (east, north + 3, 5.4), (4.6, 3.2, 1.8), "rubber")
    pagoda_roof(model, (east, north + 3, 7), (8, 6.6, 3), "canvas", 1.2, 0.6)
    if model.want(1):
        for side in (-1, 1):
            solid(model, (east + side * 2.4, north - 6, 0), (0.6, 0.6, 4.6), "rubber")
        solid(model, (east, north - 6, 4.4), (7, 0.8, 0.6), "rubber")
        solid(model, (east, north - 6, 3.4), (5.6, 0.6, 0.4), "rubber")


def europe(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (1, 7):
            continue
        yard(model, (east, north, 0.12), (15.6, 15.6))
        yaw = (0, math.pi / 2, 0.2, -0.2)[index % 4]
        shade = "metal_dark" if index == 5 else "canvas"
        cottage(model, (east, north, 0), (10, 6.4, 4.4), shade, yaw, 0.82)
        if model.want(1) and model.thrift < 4:
            chimney = place([(3, 1.2, 4)], (east, north, 0), yaw)[0]
            solid(model, chimney, (1, 1, 5.4), "steel_bare")
            shed = place([(-5.8, 3.8, 0)], (east, north, 0), yaw)[0]
            cottage(model, shed, (4.6, 4, 2.6), "canvas", yaw, 0.7)
    church(model, (-10.6, 13, 0))
    crops(model, (29, -14, 0), (18, 16), 5, ("sensor", "glass"))
    grove(model, [(-19, 20), (0.4, 19), (19, 19.4), (-18.8, -19), (1, -19.8), (19, -20)], 9, rng)


def church(model, spot):
    east, north, _ = spot
    yard(model, (east, north, 0.12), (17.4, 17), "steel_bare")
    solid(model, (east + 2.4, north, 0), (11, 6.4, 6), "paint")
    gable(model, (east + 2.4, north, 6), (11.8, 7.6, 5.4), "canvas")
    for index in range(-1, 2):
        panes(model, (east + 2.6 + index * 3, north, 1.6), (1, 6.4, 3), "glass")
    steeple(model, (east - 5, north, 0), 4.4, 13, "metal_dark")


def mena(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (1, 6):
            continue
        yard(model, (east, north, 0.12), (16.8, 16.8), "steel_bare")
        flip = 1 if north > 0 else -1
        parts = [((-3.6, 3.4), (8.6, 8, 5.4)), ((4.4, 3.8), (7, 7, 3.8)), ((-4.6, -4), (6, 6.6, 3.4))]
        for item, ((pos, lat), size) in enumerate(parts if model.want(1) else parts[:2]):
            mirror = -1 if index % 2 else 1
            here = (east + pos * mirror, north + lat * flip, 0)
            solid(model, here, size, "canvas" if (index + item) % 3 == 0 else "paint")
            trim(model, (here[0], here[1], size[2] - 0.7), (size[0] + 0.2, size[1] + 0.2, 0.7), "paint")
            mark(model, (here[0], here[1], size[2]), (size[0] - 1.2, size[1] - 1.2), "steel_bare")
            for shift in (-0.25, 0.25):
                panes(model, (here[0] + shift * size[0], here[1], size[2] * 0.45), (1, size[1], 1.2), "rubber")
                panes(model, (here[0], here[1] + shift * size[1], size[2] * 0.45), (1, size[0], 1.2), "rubber", True)
            if item == 0:
                if index % 2:
                    dome(model, (here[0], here[1], size[2]), 2.6, "paint", 0.85)
                else:
                    solid(model, (here[0] + 1.6, here[1], size[2]), (3, 3.4, 2.4), "paint")
        if model.want(1) and model.thrift < 4:
            solid(model, (east, north - flip * 7.8, 0), (15.6, 0.6, 1.8), "canvas")
            solid(model, (east + 7.8, north - flip * 2, 0), (0.6, 11.6, 1.8), "canvas")
    small_mosque(model, (-10, 13.6, 0))
    crops(model, (11, -14, 0), (16, 15), 4, ("rubber", "sensor"))
    palms = [(-19, 5), (1, 20), (19.4, 19), (-18.4, -19), (5, -9), (12, -18), (17, -12), (-1, 8)]
    grove(model, palms, 9.4, rng, "palm")


def small_mosque(model, spot):
    east, north, _ = spot
    solid(model, spot, (17, 17, 0.5), "steel_bare")
    solid(model, (east + 1.6, north + 1, 0.5), (10.4, 10, 5), "paint")
    for index in (-1, 0, 1):
        panes(model, (east + 1.6 + index * 3, north + 1, 0.7), (1.6, 10, 3.2), "glass")
        panes(model, (east + 1.6, north + 1 + index * 3, 0.7), (1.6, 10.4, 3.2), "glass", True)
    turned(model, (east + 1.6, north + 1, 5.5), [(3.6, 0), (3.6, 1.2)], "paint")
    dome(model, (east + 1.6, north + 1, 6.7), 3.8, "glass", 1.05)
    turned(model, (east - 6, north - 5.6, 0.5), [(1.3, 0), (1, 13)], "paint")
    turned(
        model,
        (east - 6, north - 5.6, 13),
        [(1.7, 0), (1.7, 0.8), (0.9, 1), (0.9, 2.6), (0, 4.6)] if model.want(1) else [(1.6, 0), (0, 3.6)],
        "glass",
    )


def nusantara(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (2, 7):
            continue
        yard(model, (east, north, 0.12), (15.8, 15.8))
        yaw = (0, 0.12, -0.1, 0)[index % 4]
        base = 1.7
        size = (10.2, 7.4, 3)
        if index % 3 == 1:
            solid(model, (east, north, 0), (10.6, 9.4, 3.2), "paint", yaw)
            joglo(model, (east, north, 3.1), (13, 12, 6.4))
            trim(model, (east, north, 0.9), (10.8, 9.6, 1.4), "rubber", yaw)
        else:
            stilts(model, (east, north, 0), size, base, yaw)
            saddle(model, (east, north, base + size[2]), (13.4, 9.4, 5.2), yaw)
    surau(model, (10.6, 13.4, 0))
    for lane in range(4 if model.want(1) else 2):
        step = 4.4 if model.want(1) else 8.8
        north = -20.4 + step * (lane + 0.5)
        solid(model, (28.6, north, 0), (19 - lane, step, 0.4 + 0.45 * lane), "rubber")
        sheet(model, (28.6, north, 0.5 + 0.45 * lane), (17.6 - lane, step - 0.8), "sensor" if lane % 2 else "glass")
    palms = [(-19, 19), (0.8, 20.4), (19.2, 19), (-18.6, -19), (2, -20), (-37, 5), (19, 5), (-19, -5.4), (18, -21)]
    grove(model, palms, 11, rng, "palm")


def stilts(model, spot, size, base, yaw):
    if model.want(1):
        for pos in (-0.42, 0, 0.42) if model.want(2) else (-0.42, 0.42):
            for lat in (-0.4, 0.4):
                here = place([(pos * size[0], lat * size[1], 0)], spot, yaw)[0]
                solid(model, here, (0.6, 0.6, base), "rubber", yaw)
    else:
        solid(model, spot, (size[0] * 0.8, size[1] * 0.7, base), "rubber", yaw)
    solid(model, (spot[0], spot[1], base), size, "paint", yaw)
    trim(model, (spot[0], spot[1], base + 0.9), (size[0] + 0.2, size[1] + 0.2, 1.2), "rubber", yaw)
    if model.want(1):
        step = place([(0, -size[1] / 2 - 1, 0)], spot, yaw)[0]
        solid(model, step, (2, 2, base * 0.6), "steel_bare", yaw)


def saddle(model, spot, size, yaw):
    width, depth, high = size
    count = 4 if model.want(1) else 2
    points = []
    for index in range(count + 1):
        ratio = index / count * 2 - 1
        lift = ratio * ratio
        run = ratio * width / 2
        peak = ratio * width * (0.5 + 0.09 * lift)
        points += [(run * 0.94, -depth / 2, 0), (peak, 0, high * (0.72 + 0.42 * lift)), (run * 0.94, depth / 2, 0)]
    faces = []
    for index in range(count):
        here, there = index * 3, index * 3 + 3
        faces += [(here, there, there + 1, here + 1), (here + 1, there + 1, there + 2, here + 2)]
    placed = place(points, spot, yaw)
    model.add((placed, faces), "canvas")
    last = count * 3
    model.add((placed, [(0, 1, 2), (last, last + 2, last + 1), (0, 2, last + 2, last)]), "steel_bare")


def surau(model, spot):
    east, north, _ = spot
    yard(model, (east, north, 0.12), (16.6, 16.6), "steel_bare")
    solid(model, spot, (9.4, 9.4, 3.8), "paint")
    trim(model, (east, north, 1), (9.6, 9.6, 1.8), "glass")
    for index, (width, high) in enumerate(((12.6, 3.6), (8.2, 3.2), (4.2, 3.4))):
        hip(model, (east, north, 3.7 + index * 2.3), (width, width, high), "canvas", 0, 0)
    solid(model, (east, north, 11.4), (0.5, 0.5, 1.8), "steel_bare", 0, 0.3, True)
    solid(model, (east - 6.4, north - 6, 0), (1.8, 1.8, 9), "paint")
    hip(model, (east - 6.4, north - 6, 9), (3.4, 3.4, 2.6), "canvas", 0, 0)


def south(model, rng):
    for index, (east, north) in enumerate(LOTS):
        if index in (2, 4):
            continue
        yard(model, (east, north, 0.12), (15.6, 15.6), "steel_bare" if index % 2 else "sensor")
        flip = 1 if north > 0 else -1
        if index % 2 == 0:
            for item, (pos, lat, size) in enumerate(((-3.8, 2.6, 3.7), (3.8, 3.4, 3.2), (0.6, -4, 2.9))):
                rondavel(model, (east + pos, north + lat * flip, 0), size)
        else:
            shade = ("glass", "metal_dark")[index // 2 % 2]
            solid(model, (east - 1.4, north + flip * 1.4, 0), (10.6, 7.4, 4.2), shade)
            trim(model, (east - 1.4, north + flip * 1.4, 3.4), (10.8, 7.6, 0.8), "paint")
            mark(model, (east - 1.4, north + flip * 1.4, 4.2), (9.4, 6.2), "steel_bare")
            panes(model, (east - 1.4, north + flip * 1.4, 0), (1.8, 7.4, 2.6), "rubber")
            for side in (-1, 1):
                panes(model, (east - 1.4 + side * 3.4, north + flip * 1.4, 1.4), (1.6, 7.4, 1.4), "paint")
            solid(model, (east + 1.4, north + flip * 1.4, 4.2), (4.6, 5, 2.8), "paint")
            solid(model, (east - 1.4, north - flip * 3.6, 2.5), (10, 2.8, 0.3), "canvas")
            if model.want(1):
                tank(model, (east - 4.6, north + flip * 2.6, 4.2), 1.2, 1.7, "rubber")
    bazaar(model, (11, 13, 0))
    crops(model, (-28.4, -14, 0), (17, 16), 5, ("rubber", "sensor"))
    grove(model, [(1, 20)], 15, rng)
    grove(model, [(-19, 19), (19.6, 20), (-18, -20), (1.4, -19.4), (19, -20)], 8.6, rng)
    if model.want(1):
        turned(model, (3.8, 5.2, 0), [(1.5, 0), (1.5, 1.1)], "steel_bare")


def rondavel(model, spot, radius):
    turned(model, spot, [(radius * 0.8, 0), (radius * 0.8, 2.7)], "paint")
    turned(
        model,
        (spot[0], spot[1], 2.4),
        (
            [(radius * 1.16, 0), (radius * 0.5, radius * 0.72), (0, radius * 1.24)]
            if model.want(1)
            else [(radius * 1.16, 0), (0, radius * 1.2)]
        ),
        "canvas",
    )
    if model.want(1):
        solid(model, (spot[0], spot[1] - radius * 0.8, 0), (1.3, 0.4, 2.1), "rubber")


def bazaar(model, spot):
    east, north, _ = spot
    yard(model, (east, north, 0.12), (17, 17), "steel_bare")
    shades = ("canvas", "glass", "metal_dark", "paint")
    for row in range(2):
        for column in range(4 if model.want(1) else 2):
            wide = 3.7 if model.want(1) else 7.4
            here = (east - 8 + wide * (column + 0.6), north - 3.6 + row * 7.6, 1.9)
            hip(model, here, (wide * 0.9, 5, 1.7), shades[(row + column) % 4], 0, 0)
            if model.want(1):
                solid(model, (here[0], here[1], 0.1), (wide * 0.6, 3, 1), "rubber")


BUILDERS = {
    "americas": americas,
    "east_asia": east_asia,
    "europe": europe,
    "mena": mena,
    "nusantara": nusantara,
    "south": south,
}
