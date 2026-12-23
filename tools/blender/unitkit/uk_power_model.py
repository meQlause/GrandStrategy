import math

from uk_geo import prism_xy
from uk_shapes import ball, between, dome, heap, ring, sheet, solid, turned, wrap


def hall(model, spot, size, band="glass"):
    east, north, base = spot
    width, depth, height = size
    solid(model, spot, size)
    solid(model, (east, north, base + height), (width + 1.6, depth + 1.6, 1.6), "canvas")
    if model.want(1):
        wrap(model, (east, north, base + height * 0.62), (width + 0.6, depth + 0.6, height * 0.17), band)
    if model.want(2):
        for index in range(-3, 4):
            solid(model, (east + index * width / 7.6, north, base + height + 1.6), (4, depth * 0.5, 1.5), "metal_dark")
        for index in range(-3, 4):
            solid(model, (east + index * width / 7.6, north - depth / 2, base), (6, 1, height * 0.36), "metal_dark")


def stack(model, spot, height, radius):
    east, north, base = spot
    count = 5 if model.want(1) else 3
    for index in range(count):
        low, top = height * (0.5 + 0.5 * index / count), height * (0.5 + 0.5 * (index + 1) / count)
        wide = radius * (1 - 0.4 * low / height), radius * (1 - 0.4 * top / height)
        turned(model, (east, north, base), [(wide[0], low), (wide[1], top)], "paint" if index % 2 else "canvas")
    turned(model, spot, [(radius, 0), (radius * 0.8, height * 0.5)], "steel_bare")
    if model.want(1):
        turned(model, (east, north, base + height), [(radius * 0.46, 0), (radius * 0.46, 0.4)], "rubber")


def coal(model):
    sheet(model, (0, 0, 0.6), (224, 152), "steel_bare")
    hall(model, (-38, -46, 0), (128, 34, 27))
    for east in (-74, -18):
        solid(model, (east, 3, 0), (40, 38, 66), "metal_dark")
        solid(model, (east, 3, 66), (26, 24, 8), "paint")
        if model.want(1):
            for level in (18, 34, 50):
                wrap(model, (east, 3, level), (41, 39, 3.4), "steel_bare")
        if model.want(2):
            for side in (-1, 1):
                for lat in (-10, 3, 16):
                    solid(model, (east + side * 20.5, lat, 0), (2.4, 2.4, 65.4), "paint")
        solid(model, (east, 36, 0), (34, 18, 26), "paint")
        between(model, (east, 22, 50), (east, 46, 24), (8, 8), "steel_bare")
        stack(model, (east, 60, 0), 128, 8)
    yard(model)


def yard(model):
    sheet(model, (68, 18, 1), (84, 108), "rubber")
    for index, size in enumerate(((74, 30, 19), (74, 30, 15), (56, 26, 12))):
        heap(model, (68 - index * 3, 52 - index * 34, 1), size, "rubber")
    between(model, (34, 66, 4), (34, -10, 4), (6, 5), "metal_dark")
    between(model, (34, 3, 6), (4, 3, 61), (6, 6), "canvas")
    if model.want(1):
        for lat in (35, 1):
            between(model, (34, lat, 7), (88, lat, 26), (4, 3), "canvas")
            solid(model, (40, lat, 0), (9, 11, 13), "paint")
    if model.want(2):
        for step in range(5):
            east = 29 - step * 5.4
            model.panel((east, 3, 3 + step * 5), (1.4, 5, 8 + step * 10), "steel_bare")
        for index in range(9):
            solid(model, (32 + index * 9.2, -56, 1), (8, 5, 5.4), "metal_dark" if index % 3 else "canvas")
        for side in (-1, 1):
            solid(model, (66, -56 + side * 1.6, 0.8), (92, 0.7, 0.7), "steel_bare")


def gas(model):
    sheet(model, (0, 0, 0.6), (224, 152), "steel_bare")
    for east in (-84, -38, 8):
        solid(model, (east, -46, 0), (32, 46, 17), "canvas")
        solid(model, (east, -46, 17), (24, 12, 5), "paint")
        solid(model, (east, -9, 0), (24, 32, 34))
        turned(model, (east, 14, 0), [(5.4, 0), (5, 58)], "paint")
        if model.want(1):
            turned(model, (east, 14, 45), [(5.7, 0), (5.7, 5)], "canvas")
            turned(model, (east, 14, 58), [(3.8, 0), (3.8, 0.3)], "rubber")
            for level in (9, 18, 27):
                wrap(model, (east, -9, level), (25, 33, 2), "metal_dark")
            wrap(model, (east, -46, 7), (32.6, 46.6, 4), "glass")
        if model.want(2):
            for side in (-1, 1):
                for lat in range(-60, -30, 9):
                    solid(model, (east + side * 8, lat, 17), (5, 5, 2.4), "metal_dark")
                model.rod((east + side * 9, -26, 24), (east + side * 9, 8, 38), 1.5, "steel_bare", True)
    condenser(model)
    for north in (-48, -8):
        ball(model, (78, north, 21), 17, "paint", None if model.want(1) else 9)
        if model.want(1):
            solid(model, (78, north, 0), (17, 17, 8), "metal_dark")
        if model.want(1):
            turned(model, (78, north, 19.6), [(17.4, 0), (17.4, 2.8)], "canvas")
        if model.want(2):
            for index in range(8):
                angle = math.tau * index / 8
                spot = (78 + 14.5 * math.cos(angle), north + 14.5 * math.sin(angle))
                model.rod((*spot, 0), (*spot, 18), 0.9, "steel_bare", True)
    if model.want(1):
        for lat in (-71, -67):
            model.rod((-104, lat, 4), (78, lat, 4), 1.3, "canvas", True)


def condenser(model):
    solid(model, (-28, 52, 20), (152, 36, 9), "metal_dark")
    for index in range(4):
        for side in (-1, 1):
            model.panel((-94 + index * 44, 52 + side * 15, 10), (4, 4, 20), "steel_bare")
    columns = 7 if model.want(1) else 5
    for index in range(columns):
        for side in (-1, 1) if model.want(1) else (0,):
            east = -28 + 148 * ((index + 0.5) / columns - 0.5)
            spot = (east, 52 + side * 9, 29)
            wide = 7.4 if model.want(1) else 11
            turned(model, spot, [(wide, 0), (wide, 4)], "paint")
            if model.want(1):
                turned(model, (*spot[:2], 33), [(6.2, 0), (6.2, 0.3)], "rubber")
            if model.want(2):
                for turn in range(3):
                    model.panel((*spot[:2], 33.6), (12, 1.3, 0.4), "steel_bare", rot=(0, 0, turn * math.pi / 3))


def fusion(model):
    count = (12, 20, 40, 48)[model.level["detail"]]
    turned(model, (0, 8, 0), [(96, 0), (93, 5)], "steel_bare", count)
    turned(model, (0, 8, 5), [(74, 0), (70, 9)], "metal_dark", count)
    turned(model, (0, 8, 14), [(48, 0), (46, 15), (40, 22)], "paint", count)
    ring(model, (0, 8, 26), 55, 10.5, "glass")
    dome(model, (0, 8, 34), 34, "paint", 0.82, count // 2)
    turned(model, (0, 8, 58), [(9, 0), (7, 9)], "glass")
    for index in range(8):
        angle = math.tau * (index + 0.5) / 8
        spot = (66 * math.cos(angle), 8 + 66 * math.sin(angle), 5)
        solid(model, spot, (22, 9, 38), "paint", angle, 0.7)
        if model.want(1):
            outer = (84 * math.cos(angle), 8 + 84 * math.sin(angle), 5)
            solid(model, outer, (13, 17, 15), "paint", angle)
            wrap(model, (outer[0], outer[1], 12), (13.5, 17.5, 3), "glass", angle)
        if model.want(2):
            inner = (55 * math.cos(angle), 8 + 55 * math.sin(angle), 36)
            solid(model, inner, (26, 5, 3), "canvas", angle)
    if model.want(1):
        for index in range(16):
            angle = math.tau * index / 16
            spot = (30 * math.cos(angle), 8 + 30 * math.sin(angle), 42)
            solid(model, spot, (9, 2, 5), "canvas" if index % 2 else "metal_dark", angle)
    solid(model, (0, -92, 0), (120, 28, 20))
    solid(model, (0, -92, 20), (122, 30, 2), "metal_dark")
    if model.want(1):
        wrap(model, (0, -92, 7), (120.8, 28.8, 7), "glass")
    if model.want(2):
        for index in range(-4, 5):
            solid(model, (index * 12, -92, 22), (7, 18, 3), "steel_bare")


def geothermal(model):
    outline = [(-108, -52), (-60, -74), (12, -70), (70, -76), (110, -44), (104, 18), (112, 56), (52, 74), (-24, 68)]
    outline += [(-84, 76), (-112, 34)]
    model.add(prism_xy(outline, 0, 1.4), "sensor")
    sheet(model, (44, -34, 1.8), (112, 58), "steel_bare")
    hall(model, (28, -44, 1), (70, 26, 20))
    fans(model)
    wells = ((-78, 40), (-30, 48), (-84, -14), (34, 44))
    for index, (east, north) in enumerate(wells):
        sheet(model, (east, north, 1.9), (34, 26), "rubber", index * 0.3)
        model.rod((east - 9, north, 8), (east + 9, north, 8), 4.2, "steel_bare")
        turned(model, (east + 11, north + 8, 1.4), [(3.4, 0), (3.4, 17), (0, 20)], "paint")
        if model.want(1):
            solid(model, (east - 10, north + 8, 1.4), (6, 6, 7), "canvas")
        if model.want(2):
            for side in (-1, 1):
                solid(model, (east + side * 6, north, 1.4), (2, 7, 4), "metal_dark")
    pipes(model, wells)
    for east, north, size in ((70, 40, 17), (92, 22, 10)):
        turned(model, (east, north, 1.4), [(size * 1.35, 0), (size, 2.2)], "rubber", None, 0.8)
        turned(model, (east, north, 3.4), [(size * 0.86, 0), (size * 0.86, 0.5)], "glass", None, 0.8)


def fans(model):
    solid(model, (88, -44, 1), (30, 54, 14), "paint")
    if model.want(1):
        wrap(model, (88, -44, 3), (31, 55, 6), "metal_dark")
    for index in range(-2, 3):
        for side in (-1, 1) if model.want(1) else (0,):
            spot = (88 + side * 7.4, -44 + index * 10.6, 15)
            turned(model, spot, [(5, 0), (4.4, 5)], "canvas")
            if model.want(1):
                turned(model, (*spot[:2], 20), [(3.8, 0), (3.8, 0.3)], "rubber")


def pipes(model, wells):
    for index, (east, north) in enumerate(wells):
        lane = -16 + index * 3.4
        middle = -10 if east < -40 else east + 14
        route = [(east + 9, north, 7), (middle, north, 7), (middle, lane, 7), (28 + index * 4, lane, 7)]
        route.append((28 + index * 4, -31, 7))
        if not model.want(1):
            low = [(run, lat, 6.4 + 0.2 * ((step + index) % 3)) for step, (run, lat, _) in enumerate(route)]
            for start, end in zip(low[1:3], low[2:4]):
                span = (abs(end[0] - start[0]) + 3, abs(end[1] - start[1]) + 3)
                sheet(model, ((start[0] + end[0]) / 2, (start[1] + end[1]) / 2, end[2]), span, "steel_bare")
            sheet(model, ((low[0][0] + low[1][0]) / 2, north, low[1][2]), (abs(low[0][0] - low[1][0]), 3), "steel_bare")
            continue
        for start, end in zip(route, route[1:]):
            model.rod(start, end, 1.7, "steel_bare", True)
        if model.want(2):
            for start, end in zip(route, route[1:]):
                span = math.dist(start, end)
                for step in range(int(span // 13)):
                    ratio = (step + 0.5) * 13 / span
                    spot = [a + (b - a) * ratio for a, b in zip(start, end)]
                    solid(model, (spot[0], spot[1], 1.4), (1.6, 1.6, 5), "canvas")


def solar(model):
    sheet(model, (0, 0, 0.3), (180, 128), "sensor")
    sheet(model, (0, -2, 0.7), (7, 116), "rubber")
    sheet(model, (0, 52, 0.9), (172, 7), "rubber")
    for side in (-1, 1):
        for index in range(8):
            table(model, (side * 45.5, -56 + index * 12.6), 76)
    solid(model, (62, 58, 0), (26, 9, 8), "paint")
    solid(model, (62, 58, 8), (28, 11, 1), "canvas")
    for east in (-30, -8, 14):
        solid(model, (east, 58, 0), (11, 7, 6.5), "steel_bare")
        if model.want(1):
            solid(model, (east, 58, 6.5), (7, 4, 2.4), "metal_dark")
    if model.want(2):
        for east in (-76, -64, -52):
            model.rod((east, 58, 0), (east, 58, 13), 0.7, "metal_dark", True)
            solid(model, (east, 58, 0), (6, 5, 3.4), "canvas")
        model.rod((-78, 58, 12), (-50, 58, 12), 0.5, "steel_bare", True)


def table(model, center, span):
    east, north = center
    if not model.want(1):
        model.panel((east, north, 3.4), (span, 8.6, 0.7), "glass", rot=(0.38, 0, 0))
        return
    model.panel((east, north, 3), (span + 0.8, 9.4, 0.5), "steel_bare", rot=(0.38, 0, 0))
    count = 7 if model.want(2) else 3
    width = span / count
    for index in range(count):
        shift = (index + 0.5 - count / 2) * width
        model.panel((east + shift, north, 3.4), (width - 0.9, 8.4, 0.5), "glass", rot=(0.38, 0, 0))
    if model.want(2):
        for shift in (-0.32, 0, 0.32):
            solid(model, (east + shift * span, north, 0.3), (1, 1, 2.6), "metal_dark")


def pylon(model):
    legs = 4.6
    for east in (-1, 1):
        for north in (-1, 1):
            between(model, (east * legs, north * legs, 0), (east * 0.9, north * 0.9, 45), (1.1, 1.1), "metal_dark")
    solid(model, (0, 0, 45), (1.8, 1.8, 7), "metal_dark", 0, 0.3)
    for height, reach in ((32, 13), (43, 10)):
        for side in (-1, 1):
            between(model, (0, side, height), (0, side * reach, height + 1.4), (1.6, 1.5), "steel_bare")
            if model.want(1):
                between(model, (0, side, height + 4), (0, side * reach, height + 1.6), (0.7, 0.7), "metal_dark")
                spot = (0, side * (reach - 0.6))
                model.rod((*spot, height - 3.4), (*spot, height + 1), 0.55, "canvas", True)
            wires(model, side * (reach - 0.6), height - 3 if model.want(1) else height)
    if model.want(1):
        levels = (0, 13, 24, 33, 40) if model.want(2) else (0, 18, 32)
        for low, top in zip(levels, levels[1:]):
            wide, slim = (legs - (legs - 0.9) * level / 45 for level in (low, top))
            for side in (-1, 1):
                for turn in (-1, 1) if model.want(2) else (1,):
                    between(
                        model,
                        (-turn * wide, side * wide, low),
                        (turn * slim, side * slim, top),
                        (0.6, 0.6),
                        "metal_dark",
                    )
                    between(
                        model,
                        (side * wide, -turn * wide, low),
                        (side * slim, turn * slim, top),
                        (0.6, 0.6),
                        "metal_dark",
                    )


def wires(model, lat, height):
    count = (2, 4, 9, 12)[model.level["detail"]]
    for side in (-1, 1):
        points = [
            (side * 90 * index / count, lat, height - 11 * math.sin(math.pi / 2 * index / count))
            for index in range(count + 1)
        ]
        for start, end in zip(points, points[1:]):
            between(model, start, end, (0.5, 0.5), "metal_dark")
