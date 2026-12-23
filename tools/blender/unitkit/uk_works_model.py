import math

from uk_geo import loft
from uk_props import lorry
from uk_shapes import between, heap, place, sheet, solid, turned, wrap


def ground(model, material="steel_bare"):
    solid(model, (0, 0, 0), (190, 142, 2.4), material)


def sawtooth(model, spot, size, teeth):
    east, north, base = spot
    width, depth, height = size
    solid(model, spot, size)
    pitch = width / teeth
    rise = min(pitch * 0.52, 9)
    for index in range(teeth):
        left = east - width / 2 + index * pitch
        points = [(left, -depth / 2, 0), (left + pitch, -depth / 2, 0), (left + pitch, -depth / 2, rise)]
        points += [(run, depth / 2, high) for run, _, high in points]
        placed = [(run, north + lat, base + height + high) for run, lat, high in points]
        model.add((placed, [(0, 2, 5, 3)]), "canvas")
        model.add((placed, [(1, 2, 5, 4)]), "glass")
        model.add((placed, [(0, 1, 2), (3, 5, 4)]), "paint")


def factory(model):
    ground(model)
    teeth = 5 if model.want(1) else 3
    for east in (-47, 47):
        sawtooth(model, (east, 20, 2.4), (88, 84, 20), teeth)
        if model.want(1):
            wrap(model, (east, 20, 9), (88.8, 84.8, 6), "glass")
        if model.want(2):
            for index in range(-5, 6):
                for side in (-1, 1):
                    solid(model, (east + index * 8.4, 20 + side * 42, 2.4), (2.2, 1.6, 18.6), "paint")
            for index in range(-4, 5):
                solid(model, (east * 1.94, 20 + index * 9.6, 2.4), (1.8, 2.2, 18.6), "paint")
    for index, east in enumerate((-22, 0, 22)):
        chimney(model, (east, 66, 2.4), 62 + 6 * (index == 1), 4.6)
    solid(model, (-34, -52, 2.4), (74, 24, 17))
    solid(model, (-34, -52, 19.4), (76, 26, 1.6), "canvas")
    if model.want(1):
        for level in (6, 12.4):
            wrap(model, (-34, -52, level), (74.8, 24.8, 3), "glass")
        sheet(model, (48, -48, 2.8), (82, 34), "rubber")
    tower(model, (80, -56, 2.4))
    for index in range(5 if model.want(1) else 3):
        lorry(model, (18 + index * 11.6, -42, 2.9), 14, math.pi / 2, "canvas" if index % 2 else "metal_dark")


def chimney(model, spot, height, radius):
    east, north, base = spot
    turned(model, spot, [(radius, 0), (radius * 0.72, height)], "paint")
    turned(
        model, (east, north, base + height * 0.88), [(radius * 0.86, 0), (radius * 0.84, height * 0.07)], "steel_bare"
    )
    if model.want(1):
        turned(model, (east, north, base + height), [(radius * 0.55, 0), (radius * 0.55, 0.3)], "rubber")
        turned(model, spot, [(radius * 1.5, 0), (radius * 1.3, 7)], "paint")


def tower(model, spot):
    east, north, base = spot
    turned(model, (east, north, base + 24), [(5, 0), (8, 4), (8, 14), (0, 19)], "canvas")
    if model.want(1):
        for side in (-1, 1):
            for turn in (-1, 1):
                between(
                    model,
                    (east + side * 6, north + turn * 6, base),
                    (east + side * 4, north + turn * 4, base + 26),
                    (1.2, 1.2),
                    "metal_dark",
                )
    else:
        solid(model, spot, (6, 6, 24), "metal_dark")


def chip(model):
    ground(model, "sensor")
    solid(model, (-20, 12, 2.4), (138, 96, 24))
    solid(model, (-20, 12, 26.4), (132, 90, 3), "steel_bare")
    wrap(model, (-20, 12, 19), (138.8, 96.8, 3.4), "glass")
    if model.want(1):
        wrap(model, (-20, 12, 5), (138.8, 96.8, 2.4), "canvas")
    rows, columns = (4, 8) if model.want(2) else (3, 5) if model.want(1) else (2, 3)
    for row in range(rows):
        for column in range(columns):
            east = -20 + 118 * ((column + 0.5) / columns - 0.5)
            north = 12 + 76 * ((row + 0.5) / rows - 0.5)
            width = 118 / columns * 0.62
            solid(model, (east, north, 29.4), (width, 9, 5), "paint")
            if model.want(1):
                solid(model, (east, north, 34.4), (width * 0.7, 6, 0.6), "metal_dark")
        if model.want(1):
            north = 12 + 76 * ((row + 0.5) / rows - 0.5) + 7
            model.rod((-78, north, 31), (38, north, 31), 1.5, "canvas", True)
    for index in range(4):
        spot = (62 + (index % 2) * 17, 40 + (index // 2) * 16, 2.4)
        turned(model, spot, [(5.6, 0), (5.6, 27 - 6 * (index // 2)), (0, 31 - 6 * (index // 2))], "paint")
        if model.want(1):
            turned(model, (*spot[:2], 11), [(5.9, 0), (5.9, 2)], "canvas")
    solid(model, (71, -6, 2.4), (30, 46, 14), "steel_bare")
    if model.want(1):
        for side in (-1, 1):
            for step in range(3):
                spot = (71 + side * 7, -20 + step * 14, 16.4)
                turned(model, spot, [(5.6, 0), (4.8, 5)], "paint")
                turned(model, (*spot[:2], 21.4), [(4, 0), (4, 0.3)], "rubber")
    lobby(model)


def lobby(model):
    count = 4 if not model.want(1) else 9
    front, back = [], []
    for index in range(count + 1):
        ratio = index / count - 0.5
        front.append((-20 + ratio * 104, -58 - 7 * math.cos(ratio * math.pi)))
        back.append((-20 + ratio * 104, -40))
    outline = front + back[::-1]
    for low, top, material, grow in ((2.4, 13, "glass", 1), (13, 15, "paint", 1.03)):
        ring = [(-20 + (east + 20) * grow, -48 + (north + 48) * grow) for east, north in outline]
        model.add(loft([[(*spot, low) for spot in ring], [(*spot, top) for spot in ring]]), material)
    sheet(model, (68, -50, 2.8), (46, 34), "rubber")
    if model.want(2):
        for row in range(3):
            for column in range(7):
                if (row * 5 + column * 3) % 7 == 1:
                    continue
                shade = ("paint", "canvas", "glass", "steel_bare")[(row + column * 2) % 4]
                solid(model, (50 + column * 6, -61 + row * 11, 2.8), (3, 6, 2.2), shade)


def refinery(model):
    ground(model)
    for index, (east, north, radius) in enumerate(((-68, -40, 23), (-16, -40, 23), (30, -46, 17), (70, -46, 17))):
        store(model, (east, north, 2.4), radius, index)
    columns = [(-78, 14, 42, 6), (-60, 14, 66, 5), (-42, 14, 82, 7), (-20, 14, 54, 5), (-2, 14, 72, 6)]
    for east, north, height, radius in columns:
        column(model, (east, north, 2.4), height, radius)
    solid(model, (34, 22, 2.4), (34, 26, 24))
    solid(model, (34, 22, 26.4), (26, 18, 7), "metal_dark", 0, 0.6)
    turned(model, (34, 22, 33), [(4.4, 0), (3.6, 34)], "canvas")
    if model.want(1):
        for level in (8, 16):
            wrap(model, (34, 22, level), (35, 27, 2.6), "canvas")
    flare(model, (80, 50, 2.4))
    for side, high in ((38, 17), (45, 17)) if model.want(1) else ((41, 16),):
        model.rod((-88, side, high), (62, side, high), 1.7 if model.want(1) else 3, "canvas", True)
    if model.want(1):
        for index in range(8):
            east = -84 + index * 20
            for north in (36, 47):
                solid(model, (east, north, 2.4), (1.6, 1.6, 17), "metal_dark")
            solid(model, (east, 41.5, 13.6), (1.6, 12, 1.6), "metal_dark")
        for north in (-13, -9):
            model.rod((-86, north, 6), (86, north, 6), 1.4, "steel_bare", True)
        for index in range(5):
            east = columns[index][0]
            model.rod((east, 14, 14), (east, 38, 17), 1.3, "canvas", True)
    if model.want(2):
        for index in range(6):
            turned(model, (-78 + index * 17, 60, 2.4), [(4.6, 0), (4.6, 9), (0, 12)], "paint")
        for index in range(5):
            model.rod((-80 + index * 18, -2, 5.6), (-68 + index * 18, -2, 5.6), 3, "steel_bare")


def store(model, spot, radius, index):
    turned(model, spot, [(radius, 0), (radius, 17), (0, 20.4)], "paint", None if model.want(1) else 9)
    if model.want(1):
        turned(
            model,
            (spot[0], spot[1], 15.6),
            [(radius + 0.4, 0), (radius + 0.4, 2.4)],
            "canvas" if index % 2 else "glass",
        )


def column(model, spot, height, radius):
    turned(model, spot, [(radius, 0), (radius, height), (radius * 0.4, height + 4)], "paint")
    if model.want(1):
        for index in range(1, 4 if model.want(2) else 3):
            level = height * index / (3.6 if model.want(2) else 3)
            turned(model, (spot[0], spot[1], level), [(radius + 2.2, 0), (radius + 2.2, 1.7)], "metal_dark")
        turned(model, spot, [(radius + 1, 0), (radius + 1, 6)], "metal_dark")
    if model.want(2):
        lane = spot[0] + radius + 1.4
        model.rod((lane, spot[1], 3), (lane, spot[1], height), 0.9, "canvas", True)


def flare(model, spot):
    east, north, base = spot
    model.rod((east, north, base), (east, north, base + 88), 1.7, "metal_dark", True)
    profile = [(1.4, 88), (4.4, 94), (3, 101), (0, 110)]
    count = model.seg(True)
    rings = [
        [
            (east + run * math.cos(math.tau * i / count), north + run * math.sin(math.tau * i / count), base + high)
            for i in range(count)
        ]
        for run, high in profile[:-1]
    ]
    rings.append(
        [
            (east + 0.05 * math.cos(math.tau * i / count), north + 0.05 * math.sin(math.tau * i / count), base + 110)
            for i in range(count)
        ]
    )
    model.add(loft(rings, cap=False), "canvas", 1.0)
    if model.want(1):
        for index in range(3):
            angle = math.tau * index / 3
            start = (east + 9 * math.cos(angle), north + 9 * math.sin(angle), base)
            between(model, start, (east, north, base + 60), (0.9, 0.9), "metal_dark")


def steel(model):
    ground(model)
    for index, (north, depth, height) in enumerate(((-53, 26, 22), (-25, 28, 28))):
        solid(model, (-6, north, 2.4), (168, depth, height))
        ridge(model, (-6, north, 2.4 + height), (170, depth + 1), 5)
        if model.want(1):
            solid(model, (-6, north, 6.4 + height), (150, 5, 4), "metal_dark")
            wrap(model, (-6, north, 2.4 + height * 0.62), (168.8, depth + 0.8, 3.4), "glass")
        if model.want(2):
            for step in range(-7, 8):
                for side in (-1, 1):
                    solid(model, (-6 + step * 11.6, north + side * depth / 2, 2.4), (2, 1.4, height), "steel_bare")
    for step in range(7 if model.want(1) else 3):
        gap = 24 if model.want(1) else 56
        solid(model, (-78 + step * gap, -68.6, 2.4), (15, 3.4, 3.4), "canvas", 0, 1, True)
    for east in (-58, -4):
        furnace(model, (east, 26, 2.4))
    for index in range(3):
        turned(model, (30 + index * 13, 24, 2.4), [(5.6, 0), (5.6, 34), (0, 40)], "steel_bare")
        if model.want(1):
            turned(model, (30 + index * 13, 24, 26), [(6, 0), (6, 2.4)], "canvas")
    turned(model, (76, 24, 2.4), [(6, 0), (4.4, 92)], "canvas")
    if model.want(1):
        turned(model, (76, 24, 84), [(5, 0), (4.8, 5)], "steel_bare")
    heap(model, (44, 54, 2.4), (62, 24, 14), "rubber")
    heap(model, (-34, 60, 2.4), (74, 18, 9), "metal_dark")


def ridge(model, spot, size, rise):
    width, depth = size
    half, deep = width / 2, depth / 2
    points = [(-half, -deep, 0), (half, -deep, 0), (half, deep, 0), (-half, deep, 0), (-half, 0, rise), (half, 0, rise)]
    placed = place(points, spot)
    model.add((placed, [(0, 1, 5, 4), (2, 3, 4, 5)]), "rubber")
    model.add((placed, [(1, 2, 5), (3, 0, 4)]), "paint")


def furnace(model, spot):
    east, north, base = spot
    turned(model, spot, [(15, 0), (15, 10)], "steel_bare")
    turned(model, (east, north, 12), [(10, 0), (15, 14), (10, 40), (7.4, 52), (3, 58)], "canvas")
    if model.want(1):
        for level, radius in ((26, 16.4), (40, 14), (54, 11)):
            turned(model, (east, north, level), [(radius, 0), (radius, 2)], "metal_dark")
        turned(model, (east, north, 15), [(12.6, 0), (12.9, 1.8)], "canvas")
        for side in (-1, 1):
            model.rod((east + side * 5, north, 62), (east + side * 5, north, 78), 1.8, "steel_bare", True)
            between(model, (east + side * 5, north, 77), (east, north + 14, 70), (3, 3), "steel_bare")
    between(model, (east + 26, north + 18, 4), (east + 3, north + 2, 74), (7, 5), "metal_dark")
    if model.want(2):
        for index in range(12):
            angle = math.tau * index / 12
            start = (east + 17 * math.cos(angle), north + 17 * math.sin(angle), base)
            model.rod(start, (start[0], start[1], 28), 0.9, "metal_dark", True)


def contour(count, radius, high, center):
    ring = []
    for index in range(count):
        angle = index * math.tau / count
        scale = radius * (1 + 0.06 * math.cos(angle * 3) + 0.05 * math.sin(angle * 5))
        ring.append((center[0] + scale * math.cos(angle), center[1] + scale * 0.8 * math.sin(angle), high))
    return ring


def band(model, count, center, low, high, material):
    rings = [contour(count, low[0], low[1], center), contour(count, high[0], high[1], center)]
    model.add(loft(rings, cap=False), material)


def pit(model):
    count = (11, 18, 36, 40)[model.level["detail"]]
    center = (-22, 0)
    steps = 5 if model.want(1) else 3
    model.add((contour(count, 12.4, 1.1, center), [tuple(range(count))]), "glass")
    inner, outer, top = 13, 76, 14
    run, rise = (outer - inner) / steps, (top - 1) / steps
    shades = ("rubber", "canvas", "paint", "canvas", "paint") if model.want(1) else ("rubber", "canvas", "paint")
    for step in range(steps):
        start = (inner + step * run, 1 + step * rise)
        wall = (start[0] + run * 0.32, start[1] + rise)
        band(model, count, center, start, wall, "rubber" if step == 0 else "metal_dark")
        band(model, count, center, wall, (inner + (step + 1) * run, wall[1]), shades[step])
    band(model, count, center, (outer, top), (outer + 6, top - 0.6), "sensor")
    band(model, count, center, (outer + 6, top - 0.6), (outer + 26, 0), "sensor")
    haul(model, center, steps, inner, run, rise)
    solid(model, (88, -28, 0), (54, 84, 1.6), "steel_bare", 0, 0.98)
    crusher(model)


def haul(model, center, steps, inner, run, rise):
    if not model.want(1):
        return
    spots = []
    for index in range(steps * 5 + 1):
        ratio = index / 5
        angle = 4.2 + index * 0.24
        radius = inner + ratio * run + run * 0.2
        ring = radius * (1 + 0.06 * math.cos(angle * 3) + 0.05 * math.sin(angle * 5))
        spots.append((center[0] + ring * math.cos(angle), center[1] + ring * 0.8 * math.sin(angle), 1.8 + ratio * rise))
    for index in range(0, len(spots) - 1):
        between(model, spots[index], spots[index + 1], (7, 1), "steel_bare")
    picks = (3, 8, 12, 17, 22) if model.want(2) else (8, 17)
    for index in picks:
        if index < len(spots) - 1:
            here, there = spots[index], spots[index + 1]
            yaw = math.atan2(there[1] - here[1], there[0] - here[0])
            truck = (here[0], here[1], here[2] + 0.8)
            solid(model, truck, (8.5, 5, 3), "canvas", yaw, 1, True)
            solid(model, (truck[0], truck[1], truck[2] + 3), (6.5, 5.4, 2.4), "metal_dark", yaw)


def crusher(model):
    solid(model, (92, -52, 1.6), (24, 22, 27))
    solid(model, (92, -52, 28.6), (26, 24, 1.6), "canvas")
    solid(model, (76, -22, 1.6), (17, 17, 15), "paint")
    between(model, (78, -28, 14), (90, -46, 25), (4, 4), "canvas")
    between(model, (58, 0, 13), (74, -18, 14), (4, 4), "canvas")
    turned(model, (98, -8, 1.6), [(15, 0), (8, 10), (0, 18)], "rubber")
    between(model, (78, -20, 15), (97, -9, 23), (3.6, 3.6), "canvas")
    if model.want(1):
        wrap(model, (92, -52, 9), (24.8, 22.8, 4), "glass")
        wrap(model, (92, -52, 19), (24.8, 22.8, 3), "metal_dark")
        for index in range(3):
            turned(model, (72 + index * 9, -62, 1.6), [(3.6, 0), (3.6, 10), (0, 12)], "steel_bare")


def shaft(model):
    ground(model)
    solid(model, (-58, 34, 2.4), (62, 56, 20))
    solid(model, (-58, 34, 22.4), (64, 58, 1.8), "canvas")
    solid(model, (-60, -40, 2.4), (52, 34, 28))
    ridge(model, (-60, -40, 30.4), (54, 35), 8)
    if model.want(1):
        for level in (7, 14):
            wrap(model, (-58, 34, level), (62.8, 56.8, 3.4), "glass")
        wrap(model, (-60, -40, 20), (52.8, 34.8, 4), "glass")
    headframe(model, (4, 8, 2.4))
    solid(model, (4, 8, 2.4), (24, 24, 15), "paint")
    solid(model, (4, 8, 17.4), (26, 26, 1.6), "canvas")
    solid(model, (4, 52, 2.4), (26, 22, 14), "paint")
    solid(model, (4, 52, 16.4), (28, 24, 1.6), "canvas")
    heap(model, (62, 36, 2.4), (52, 46, 26), "rubber")
    between(model, (14, 14, 14), (58, 34, 32), (5, 5), "canvas")
    heap(model, (60, -38, 2.4), (62, 32, 13), "rubber")
    between(model, (14, 2, 14), (52, -30, 19), (5, 5), "canvas")
    if model.want(1):
        for ratio in (0.4, 0.75):
            solid(model, (14 + 44 * ratio, 14 + 20 * ratio, 2.4), (2, 3, 10 + 17 * ratio), "metal_dark")
        for north in (-62, -58):
            solid(model, (0, north, 2.4), (184, 1, 0.8), "metal_dark")
    if model.want(2):
        for index in range(11):
            solid(model, (-62 + index * 12, -60, 3), (10, 6, 6.4), "metal_dark" if index % 4 else "canvas")


def headframe(model, spot):
    east, north, base = spot
    for side in (-1, 1):
        between(model, (east + side * 9, north - 8, base), (east + side * 4, north - 3, 74), (2.6, 2.6), "metal_dark")
        between(
            model, (east + side * 9, north + 44, base + 12), (east + side * 4, north + 4, 74), (3.2, 3), "metal_dark"
        )
        between(model, (east + side * 9, north + 8, base), (east + side * 4, north + 3, 74), (2.6, 2.6), "metal_dark")
        model.rod((east + side * 3.4, north, 78), (east + side * 6, north, 78), 12, "canvas")
        if model.want(1):
            for turn in (-1, 1):
                model.rod(
                    (east + side * 4.7 + turn * 1.8, north, 78),
                    (east + side * 4.7 + turn * 1.4, north, 78),
                    9,
                    "steel_bare",
                )
                model.rod(
                    (east + side * 4.7 + turn * 2.4, north, 78),
                    (east + side * 4.7 + turn * 1.6, north, 78),
                    2.6,
                    "metal_dark",
                    True,
                )
    solid(model, (east, north, 66), (17, 15, 2), "metal_dark")
    if model.want(1):
        for index in range(5 if model.want(2) else 3):
            level = 26 + index * (8 if model.want(2) else 14)
            wide = 18 - level * 0.13
            solid(model, (east, north, level), (wide, wide, 1.2), "steel_bare")
        for index in range(4 if model.want(2) else 2):
            ratio = (index + 1) / (5 if model.want(2) else 3)
            solid(
                model, (east, north + 44 - 40 * ratio, base + 12 + 60 * ratio), (17 - 9 * ratio, 1.4, 1.4), "steel_bare"
            )
