import math

from uk_region_kit import arch_row, awnings, bands, fins, grove, lawn, mark, minaret, panes, tank, trim
from uk_region_west import rise
from uk_shapes import dome, onion, sheet, solid, turned, wrap


def mena(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park":
        lawn(model, spot, (room * 0.92, room * 0.92), rng, 8, room * 0.34, "palm")
        sheet(model, (east, north, base + 0.14), (room * 0.6, room * 0.12), "glass")
        sheet(model, (east, north, base + 0.2), (room * 0.12, room * 0.6), "glass")
    elif role == "hall":
        mosque(model, spot, room, tier)
    elif role == "crown":
        supertall(model, spot, room, 168)
    elif role == "tall":
        height = rise(tier, 13, 30, 66) * rng.uniform(0.85, 1.2)
        if not model.sparse:
            solid(model, spot, (room * 0.84, room * 0.84, height * 0.2))
        size = (room * 0.42, room * 0.42, height)
        place = (east + room * 0.12, north + room * 0.1, base + (0 if model.sparse else height * 0.2))
        if tier == "large":
            solid(model, place, size, "glass", 0, 0.76)
            cap = (place[0], place[1], place[2] + height)
            if model.want(1):
                solid(model, cap, (size[0] * 0.78, size[1] * 0.78, 2), "paint")
            solid(model, cap, (size[0] * 0.3, size[1] * 0.3, height * 0.14), "paint", 0, 0.3)
            if model.want(1) and model.thrift < 3:
                for side in (-1, 1):
                    for turn in (0, 1):
                        shift = (side * size[0] * 0.45, 0) if turn else (0, side * size[1] * 0.45)
                        slim = (1.6, size[1] * 0.26, height) if turn else (size[0] * 0.26, 1.6, height)
                        solid(model, (place[0] + shift[0], place[1] + shift[1], place[2]), slim, "paint")
        else:
            solid(model, place, size)
            bands(model, place, size, int(height / 4), 3, "rubber", 0.4)
            fins(model, place, size, 4)
            crenel(model, (place[0], place[1], place[2] + height), size)
        grove(model, [(east - room * 0.36, north - room * 0.36)], room * 0.34, rng, "palm")
    else:
        medina(model, spot, room, tier, rng)


def crenel(model, spot, size):
    if model.want(1):
        solid(model, spot, (size[0] * 1.06, size[1] * 1.06, 1), "canvas")
    solid(model, spot, (size[0] * 0.4, size[1] * 0.4, size[0] * 0.24), "paint")


def medina(model, spot, room, tier, rng):
    east, north, base = spot
    unit = rise(tier, 4.4, 6, 9.5)
    grid = 3 if model.want(1) and model.thrift < 4 else 2
    step = room * 0.96 / grid
    swing = rng.randrange(3)
    for row in range(grid):
        for column in range(grid):
            place = (east + (column - (grid - 1) / 2) * step, north + (row - (grid - 1) / 2) * step, base)
            if (
                (row, column) == (0, 1)
                and (grid == 3 or model.sparse)
                or (row > column and model.sparse and model.thrift > 3)
            ):
                grove(model, [(place[0], place[1])], room * 0.34, rng, "palm")
                continue
            floors = 1 + (row * 5 + column * 3 + swing) % 3
            size = (
                step * (0.9 + 0.05 * ((row + column * 2) % 3)),
                step * (0.88 + 0.05 * ((row * 2 + column) % 3)),
                unit * (0.7 + 0.42 * floors),
            )
            solid(model, place, size, "paint" if (row + column) % 3 else "canvas")
            top = (place[0], place[1], base + size[2])
            parapet(model, top, size)
            if floors == 3 and model.thrift < (6 if model.want(1) else 2):
                dome(model, (top[0], top[1], top[2]), step * 0.3, "steel_bare", 0.9)
            elif floors == 2 and model.thrift < (4 if model.want(1) else 1):
                shift = step * 0.2
                solid(
                    model,
                    (top[0] + shift, top[1] + shift, top[2]),
                    (size[0] * 0.44, size[1] * 0.44, unit * 0.6),
                    "paint",
                )
            holes(model, place, size)


def parapet(model, spot, size):
    mark(model, (spot[0], spot[1], spot[2] - 0.02), (size[0] - 1.2, size[1] - 1.2), "steel_bare")
    trim(model, (spot[0], spot[1], spot[2] - 1), (size[0] + 0.2, size[1] + 0.2, 1), "canvas")


def holes(model, spot, size):
    for index in (-1, 0, 1):
        for level in (0.3, 0.66):
            high = spot[2] + level * size[2]
            panes(
                model,
                (spot[0] + index * size[0] * 0.28, spot[1], high),
                (size[0] * 0.12, size[1], size[2] * 0.17),
                "rubber",
            )
            panes(
                model,
                (spot[0], spot[1] + index * size[1] * 0.28, high),
                (size[1] * 0.12, size[0], size[2] * 0.17),
                "rubber",
                True,
            )


def mosque(model, spot, room, tier):
    east, north, base = spot
    solid(model, spot, (room * 0.94, room * 0.94, 0.8), "steel_bare")
    hall = (room * 0.58, room * 0.56, room * 0.24)
    place = (east + room * 0.12, north, base + 0.8)
    solid(model, place, hall)
    arch_row(model, (place[0], place[1], place[2] + 0.2), hall[:2] + (hall[2] * 0.6,), 6, "glass")
    if model.want(1):
        trim(
            model,
            (place[0], place[1], place[2] + hall[2] * 0.86),
            (hall[0] + 0.2, hall[1] + 0.2, hall[2] * 0.14),
            "glass",
        )
    drum = (place[0], place[1], place[2] + hall[2])
    turned(model, drum, [(room * 0.19, 0), (room * 0.19, room * 0.07)], "paint")
    dome(model, (drum[0], drum[1], drum[2] + room * 0.07), room * 0.2, "glass", 1.1)
    solid(
        model,
        (drum[0], drum[1], drum[2] + room * 0.28),
        (room * 0.025, room * 0.025, room * 0.1),
        "steel_bare",
        0,
        0.3,
        True,
    )
    if model.want(1) and model.thrift < 3:
        for pos, lat in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            dome(model, (place[0] + pos * room * 0.2, place[1] + lat * room * 0.2, drum[2]), room * 0.065, "glass", 1.1)
        for side in (-1, 1):
            solid(
                model,
                (east - room * 0.31, north + side * room * 0.26, base + 0.8),
                (room * 0.28, room * 0.05, room * 0.1),
                "paint",
            )
        solid(model, (east - room * 0.44, north, base + 0.8), (room * 0.05, room * 0.57, room * 0.1), "paint")
    ends = (
        [(-0.42, -0.4), (-0.42, 0.4)] if tier != "large" else [(-0.42, -0.4), (-0.42, 0.4), (0.43, -0.4), (0.43, 0.4)]
    )
    for pos, lat in ends[: 1 if tier == "small" else 2 if model.sparse else 4]:
        minaret(model, (east + pos * room, north + lat * room, base), room * rise(tier, 0.86, 0.9, 0.95), "glass")


def supertall(model, spot, room, height):
    east, north, base = spot
    count = (6 if model.want(2) else 4) if model.want(1) else 2
    for index in range(3):
        angle = math.tau * index / 3 + 0.4
        reach = room * 0.17
        for step in range(count):
            ratio = (step + index / 3) / count
            top = height * (0.24 + 0.56 * (step + 1 + index / 3) / (count + 1))
            shift = reach * (1.35 - 1.1 * ratio)
            wide = room * (0.27 - 0.13 * ratio)
            low = 0 if step == 0 else height * (0.24 + 0.56 * (step + index / 3) / (count + 1))
            place = (east + shift * math.cos(angle), north + shift * math.sin(angle), base + low)
            solid(model, place, (wide, wide, top - low), "glass", angle)
            if model.want(2):
                solid(model, (place[0], place[1], base + top - 1), (wide * 1.06, wide * 1.06, 1.6), "paint", angle)
            else:
                trim(model, (place[0], place[1], base + top - 3), (wide + 0.2, wide + 0.2, 3), "paint", angle)
    solid(model, spot, (room * 0.24, room * 0.24, height * 0.84), "paint", 0.4, 0.5)
    solid(model, (east, north, base + height * 0.82), (room * 0.08, room * 0.08, height * 0.26), "steel_bare", 0.4, 0.1)
    turned(model, spot, [(room * 0.45, 0), (room * 0.42, 5)], "paint")


def south(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park":
        lawn(model, spot, (room, room), rng, 5, room * 0.42)
        awnings(model, (east, north - room * 0.32, base), (room * 0.86, room * 0.2), 6)
    elif role == "hall":
        bazaar(model, spot, room, tier, rng)
    elif role == "crown":
        drum(model, spot, room, 104)
    elif role == "tall":
        height = rise(tier, 13, 27, 56) * rng.uniform(0.85, 1.15)
        size = (room * 0.44, room * 0.4, height)
        place = (east + room * 0.2, north + room * 0.2, base)
        solid(model, place, size, "steel_bare")
        bands(model, place, size, max(3, int(height / 4.4)), 3, "canvas" if rng.random() < 0.5 else "glass", 0.45)
        rooftop(model, (place[0], place[1], base + height), size, rng)
        stack(model, spot, room, tier, rng, ((-1, -1), (0, -1), (1, -1), (-1, 0), (-1, 1)))
    else:
        cells = tuple((a, b) for b in (-1, 0, 1) for a in (-1, 0, 1))
        stack(model, spot, room, tier, rng, cells)


def stack(model, spot, room, tier, rng, cells):
    east, north, base = spot
    unit = rise(tier, 3.4, 4.6, 7.2)
    shades = ("paint", "canvas", "glass", "paint", "steel_bare", "rubber")
    step = room * 0.325
    offset = rng.randrange(6)
    if not model.want(1):
        step = room * 0.49
        limit = 2 if model.thrift > 3 else 3
        cells = [(-0.5, -0.5), (0.5, -0.5), (-0.5, 0.5), (0.5, 0.5)][
            : 4 if len(cells) > 5 and not model.sparse else limit
        ]
    for index, (pos, lat) in enumerate(cells):
        floors = 1 + (index * 7 + offset) % 3
        size = (step * 0.94, step * 0.94, unit * (0.6 + 0.62 * floors))
        place = (east + pos * step, north + lat * step, base)
        solid(model, place, size, shades[(index * 5 + offset) % 6])
        trim(model, (place[0], place[1], base + size[2] - 0.9), (size[0] + 0.2, size[1] + 0.2, 0.9), "paint")
        if model.want(1):
            for floor in range(floors):
                level = base + unit * (0.3 + 0.62 * floor)
                trim(model, (place[0], place[1], level), (size[0] + 0.2, size[1] + 0.2, unit * 0.26), "metal_dark")
        rooftop(model, (place[0], place[1], base + size[2]), size, rng, index)


def rooftop(model, spot, size, rng, index=0):
    if index % 2 == 0 and model.want(1) and model.thrift < 5:
        shade = "glass" if index % 4 else "metal_dark"
        tank(model, (spot[0] - size[0] * 0.22, spot[1] + size[1] * 0.2, spot[2]), size[0] * 0.17, size[0] * 0.22, shade)
    if model.want(1) and index % 3 != 1 and model.thrift < 3:
        solid(
            model,
            (spot[0] + size[0] * 0.2, spot[1] - size[1] * 0.16, spot[2]),
            (size[0] * 0.4, size[1] * 0.4, size[0] * 0.24),
            "paint",
        )


def bazaar(model, spot, room, tier, rng):
    east, north, base = spot
    sheet(model, (east, north, base + 0.06), (room * 0.98, room * 0.98), "steel_bare")
    hall = (room * 0.9, room * 0.3, room * 0.2)
    place = (east, north + room * 0.3, base)
    solid(model, place, hall, "canvas")
    arch_row(model, place, (hall[0], hall[1], hall[2] * 0.7), 9, "paint")
    top = (east, place[1], base + hall[2])
    if model.want(1):
        solid(model, top, (hall[0] + 1, hall[1] + 1, 0.8), "paint")
    for side in (-1, 1) if model.want(1) else ():
        onion(model, (east + side * room * 0.38, place[1], top[2] + 0.8), room * 0.075, "glass")
    clock = room * rise(tier, 0.78, 0.86, 0.95)
    solid(model, place, (room * 0.17, room * 0.17, clock), "canvas")
    if model.want(1):
        wrap(model, (east, place[1], base + clock * 0.76), (room * 0.18, room * 0.18, clock * 0.13), "paint")
    onion(model, (east, place[1], base + clock), room * 0.1, "glass")
    awnings(model, (east, north - room * 0.08, base), (room * 0.92, room * 0.18), 7)
    awnings(model, (east, north - room * 0.36, base), (room * 0.92, room * 0.18), 6)


def drum(model, spot, room, height):
    east, north, base = spot
    solid(model, spot, (room * 0.86, room * 0.86, height * 0.09), "canvas")
    turned(model, spot, [(room * 0.22, 0), (room * 0.22, height)], "paint")
    count = 9 if model.want(2) else 4 if model.want(1) else 0
    for index in range(count):
        level = base + height * (0.14 + 0.8 * index / count)
        turned(model, (east, north, level), [(room * 0.226, 0), (room * 0.226, height * 0.45 / count)], "glass")
    turned(
        model,
        (east, north, base + height),
        [(room * 0.24, 0), (room * 0.36, height * 0.07), (room * 0.36, height * 0.1), (0, height * 0.13)],
        "canvas",
    )
    solid(model, (east, north, base + height * 1.12), (2, 2, height * 0.14), "metal_dark")
    if not model.sparse:
        solid(
            model,
            (east - room * 0.28, north + room * 0.28, base + height * 0.09),
            (room * 0.24, room * 0.24, height * 0.3),
            "glass",
        )
